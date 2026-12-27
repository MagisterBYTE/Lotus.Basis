using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Threading;

namespace Lotus.Core
{
    /**
     * \defgroup CoreServiceOS Подсистема сервисов OS
     * \ingroup Core
     * \brief Подсистема вспомогательных сервисов обеспечивает дополнительную рабочую функциональность, связанную с 
        платформо-зависимыми реализациями и особенностями отдельных системных элементов.
     * \details Сюда входит работа с диалоговыми окнами открытия/закрытия файла, объекта реализующего выполнения задачи 
        в отдельном потоке и работа с реестром Windows.
     * @{
     */
    /// <summary>
    /// Контекст выполнения фоновой задачи для изоляции делегатов и предотвращения утечек памяти.
    /// </summary>
    internal sealed class BackgroundTaskContext
    {
        /// <summary>
        /// Функция выполнения задачи.
        /// </summary>
        public Func<BackgroundWorker, object?>? ComputeFunc { get; set; }

        /// <summary>
        /// Делегат для информирования о ходе выполнения задачи.
        /// </summary>
        public Action<int, object?>? OnProgress { get; set; }

        /// <summary>
        /// Делегат для информирования об окончании задачи.
        /// </summary>
        public Action<object?>? OnCompleted { get; set; }

        /// <summary>
        /// Делегат для информирования об отмене задачи.
        /// </summary>
        public Action? OnCancelled { get; set; }

        /// <summary>
        /// Делегат для обработки ошибок выполнения задачи.
        /// </summary>
        public Action<Exception>? OnError { get; set; }
    }

    /// <summary>
    /// Диспетчер для выполнения задачи/метода в отдельном потоке на основе <see cref="BackgroundWorker"/>.
    /// </summary>
    /// <remarks>
    /// Обеспечивает безопасный запуск фоновых операций, изоляцию контекста задачи, поддержку отмены,
    /// возврат результата и автоматическую очистку ссылок на делегаты после завершения.
    /// </remarks>
    public static class XBackgroundManager
    {
        #region Fields
        private static readonly object _syncLock = new object();
        private static readonly ConcurrentDictionary<BackgroundWorker, BackgroundTaskContext> _contexts =
            new ConcurrentDictionary<BackgroundWorker, BackgroundTaskContext>();

        private static BackgroundWorker? _default;
        private static Action? _onCompute;
        private static Action<int, object?>? _onProgress;
        private static Action<object?>? _onCompleted;
        private static readonly BackgroundWorkerSyncContext _backgroundWorkerSyncContext = new BackgroundWorkerSyncContext();
        #endregion

        #region Properties
        /// <summary>
        /// Диспетчер по умолчанию для выполнения задачи в отдельном потоке.
        /// </summary>
        public static BackgroundWorker Default
        {
            get
            {
                if (_default == null)
                {
                    lock (_syncLock)
                    {
                        if (_default == null)
                        {
                            _default = CreateWorker();
                        }
                    }
                }
                return _default;
            }
        }

        /// <summary>
        /// Признак того, что диспетчер по умолчанию в данный момент выполняет фоновую операцию.
        /// </summary>
        public static bool IsBusy => _default != null && _default.IsBusy;

        /// <summary>
        /// Основной делегат для выполнения задачи (устаревший способ, 
        /// рекомендуется передавать делегат в Run.
        /// </summary>
        public static Action? OnCompute
        {
            get => _onCompute;
            set => _onCompute = value;
        }

        /// <summary>
        /// Делегат для информирования о ходе выполнения задачи. Аргумент — процент выполнения и объект состояния.
        /// </summary>
        public static Action<int, object?>? OnProgress
        {
            get => _onProgress;
            set => _onProgress = value;
        }

        /// <summary>
        /// Делегат для информирования об окончании задачи. Аргумент — результат выполнения задачи.
        /// </summary>
        public static Action<object?>? OnCompleted
        {
            get => _onCompleted;
            set => _onCompleted = value;
        }
        #endregion

        #region Private helpers
        /// <summary>
        /// Создание нового диспетчера фоновой задачи.
        /// </summary>
        /// <returns>Диспетчер фоновой задачи.</returns>
        private static BackgroundWorker CreateWorker()
        {
            var worker = new BackgroundWorker
            {
                WorkerReportsProgress = true,
                WorkerSupportsCancellation = true
            };
            worker.DoWork += OnBackgroundWorkerDoWork;
            worker.ProgressChanged += OnBackgroundWorkerProgressWork;
            worker.RunWorkerCompleted += OnBackgroundWorkerRunWorkerCompleted;
            return worker;
        }

        /// <summary>
        /// Получение диспетчера фоновой задачи.
        /// </summary>
        /// <param name="allowParallel">Если true, создаётся изолированный <see cref="BackgroundWorker"/> для параллельного запуска.</param>
        /// <returns>Диспетчер фоновой задачи.</returns>
        private static BackgroundWorker ResolveWorker(bool allowParallel)
        {
            if (allowParallel)
            {
                return CreateWorker();
            }

            var worker = Default;
            if (worker.IsBusy)
            {
                throw new InvalidOperationException(
                    "Диспетчер XBackgroundManager.Default уже выполняет задачу. Используйте allowParallel = true или дождитесь завершения.");
            }
            return worker;
        }

        /// <summary>
        /// Запускает <see cref="BackgroundWorker"/> с гарантией порядка событий прогресса и завершения.
        /// </summary>
        /// <param name="worker">Диспетчер фоновой задачи.</param>
        /// <param name="context">Контекст текущей задачи.</param>
        /// <remarks>
        /// <see cref="BackgroundWorker"/> сохраняет <see cref="SynchronizationContext"/> в момент
        /// <see cref="BackgroundWorker.RunWorkerAsync(object)"/>. Если контекста нет, прогресс и завершение
        /// ставятся в пул потоков без порядка: обработчик завершения может отписаться и освободить worker
        /// раньше, чем будут доставлены уже отправленные события прогресса.
        /// </remarks>
        private static void StartWorker(BackgroundWorker worker, BackgroundTaskContext context)
        {
            var previousContext = SynchronizationContext.Current;
            if (previousContext != null)
            {
                worker.RunWorkerAsync(context);
                return;
            }

            SynchronizationContext.SetSynchronizationContext(_backgroundWorkerSyncContext);
            try
            {
                worker.RunWorkerAsync(context);
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(null);
            }
        }

        /// <summary>
        /// Последовательный контекст синхронизации для фоновых событий при отсутствии текущего контекста.
        /// </summary>
        private sealed class BackgroundWorkerSyncContext : SynchronizationContext
        {
            private readonly ConcurrentQueue<(SendOrPostCallback Callback, object? State)> _queue =
                new ConcurrentQueue<(SendOrPostCallback, object?)>();
            private int _pumping;

            /// <inheritdoc/>
            public override void Post(SendOrPostCallback d, object? state)
            {
                _queue.Enqueue((d, state));
                TryPump();
            }

            /// <inheritdoc/>
            public override void Send(SendOrPostCallback d, object? state)
            {
                d(state);
            }

            private void TryPump()
            {
                if (Interlocked.CompareExchange(ref _pumping, 1, 0) != 0)
                {
                    return;
                }

                ThreadPool.QueueUserWorkItem(_ => PumpQueue());
            }

            private void PumpQueue()
            {
                try
                {
                    while (_queue.TryDequeue(out var item))
                    {
                        item.Callback(item.State);
                    }
                }
                finally
                {
                    Interlocked.Exchange(ref _pumping, 0);
                    if (!_queue.IsEmpty)
                    {
                        TryPump();
                    }
                }
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Запуск выполнения задачи без возвращаемого значения.
        /// </summary>
        /// <param name="onCompute">Основной делегат для выполнения задачи.</param>
        /// <param name="onCompleted">Делегат для информирования об окончании задачи.</param>
        /// <param name="allowParallel">Если true, создаётся изолированный <see cref="BackgroundWorker"/> для параллельного запуска.</param>
        /// <returns>Экземпляр <see cref="BackgroundWorker"/>, выполняющий задачу.</returns>
        public static BackgroundWorker Run(
            Action onCompute,
            Action<object?>? onCompleted = null,
            bool allowParallel = false)
        {
            if (onCompute == null) throw new ArgumentNullException(nameof(onCompute));

            return Run(
                _ =>
                {
                    onCompute();
                    return null;
                },
                onProgress: null,
                onCompleted: onCompleted,
                allowParallel: allowParallel);
        }

        /// <summary>
        /// Запуск выполнения задачи с отслеживанием прогресса.
        /// </summary>
        /// <param name="onCompute">Основной делегат для выполнения задачи.</param>
        /// <param name="onProgress">Делегат для информирования о ходе выполнения задачи.</param>
        /// <param name="onCompleted">Делегат для информирования об окончании задачи.</param>
        /// <param name="allowParallel">Если true, создаётся изолированный <see cref="BackgroundWorker"/> для параллельного запуска.</param>
        /// <returns>Экземпляр <see cref="BackgroundWorker"/>, выполняющий задачу.</returns>
        public static BackgroundWorker Run(
            Action onCompute,
            Action<int, object?>? onProgress,
            Action<object?>? onCompleted,
            bool allowParallel = false)
        {
            if (onCompute == null) throw new ArgumentNullException(nameof(onCompute));

            return Run(
                _ =>
                {
                    onCompute();
                    return null;
                },
                onProgress: onProgress,
                onCompleted: onCompleted,
                allowParallel: allowParallel);
        }

        /// <summary>
        /// Запуск выполнения задачи с доступом к <see cref="BackgroundWorker"/> (для отмены и прогресса) и возвратом результата.
        /// </summary>
        /// <param name="onCompute">Функция выполнения задачи, принимающая текущий <see cref="BackgroundWorker"/> и возвращающая результат.</param>
        /// <param name="onProgress">Делегат для информирования о ходе выполнения задачи.</param>
        /// <param name="onCompleted">Делегат для информирования об окончании задачи (получает результат из <paramref name="onCompute"/>).</param>
        /// <param name="onCancelled">Делегат, вызываемый при отмене задачи.</param>
        /// <param name="onError">Делегат обработки необработанного исключения (если не задан, исключение пишется в <see cref="XLogger"/>).</param>
        /// <param name="allowParallel">Если true, создаётся изолированный <see cref="BackgroundWorker"/> для параллельного запуска.</param>
        /// <returns>Экземпляр <see cref="BackgroundWorker"/>, выполняющий задачу.</returns>
        public static BackgroundWorker Run(
            Func<BackgroundWorker, object?> onCompute,
            Action<int, object?>? onProgress = null,
            Action<object?>? onCompleted = null,
            Action? onCancelled = null,
            Action<Exception>? onError = null,
            bool allowParallel = false)
        {
            if (onCompute == null) throw new ArgumentNullException(nameof(onCompute));

            var worker = ResolveWorker(allowParallel);

            var context = new BackgroundTaskContext
            {
                ComputeFunc = onCompute,
                OnProgress = onProgress,
                OnCompleted = onCompleted,
                OnCancelled = onCancelled,
                OnError = onError
            };

            _contexts[worker] = context;

            if (!allowParallel)
            {
                _onProgress = onProgress;
                _onCompleted = onCompleted;
            }

            StartWorker(worker, context);
            return worker;
        }

        /// <summary>
        /// Информирование о ходе выполнения задачи через диспетчер по умолчанию.
        /// </summary>
        /// <param name="percent">Процент выполнения (0–100).</param>
        /// <param name="userState">Объект состояния.</param>
        public static void ReportProgress(int percent, object? userState = null)
        {
            var worker = _default;
            if (worker != null && worker.IsBusy && worker.WorkerReportsProgress)
            {
                worker.ReportProgress(percent, userState);
            }
        }

        /// <summary>
        /// Запрос отмены текущей фоновой операции диспетчера по умолчанию.
        /// </summary>
        public static void CancelAsync()
        {
            var worker = _default;
            if (worker != null && worker.IsBusy && worker.WorkerSupportsCancellation)
            {
                worker.CancelAsync();
            }
        }
        #endregion

        #region Event handler methods 
        /// <summary>
        /// Основной метод для выполнения задачи в фоновом потоке.
        /// </summary>
        /// <param name="sender">Отправитель события.</param>
        /// <param name="args">Аргументы события.</param>
        private static void OnBackgroundWorkerDoWork(object? sender, DoWorkEventArgs args)
        {
            var worker = sender as BackgroundWorker;
            if (args.Argument is BackgroundTaskContext context && context.ComputeFunc != null && worker != null)
            {
                args.Result = context.ComputeFunc(worker);
                if (worker.CancellationPending)
                {
                    args.Cancel = true;
                }
            }
            else
            {
                _onCompute?.Invoke();
                if (worker != null && worker.CancellationPending)
                {
                    args.Cancel = true;
                }
            }
        }

        /// <summary>
        /// Информирование о процессе выполнения задачи.
        /// </summary>
        /// <param name="sender">Отправитель события.</param>
        /// <param name="args">Аргументы события.</param>
        private static void OnBackgroundWorkerProgressWork(object? sender, ProgressChangedEventArgs args)
        {
            Action<int, object?>? handler = null;

            if (sender is BackgroundWorker worker && _contexts.TryGetValue(worker, out var context))
            {
                handler = context.OnProgress;
            }
            else
            {
                handler = _onProgress;
            }

            if (handler != null)
            {
                handler(args.ProgressPercentage, args.UserState);
            }
            else if (args.UserState is LogMessage message)
            {
                XLogger.Log(message);
            }
        }

        /// <summary>
        /// Окончание выполнения задачи и очистка ссылок на делегаты.
        /// </summary>
        /// <param name="sender">Отправитель события.</param>
        /// <param name="args">Аргументы события.</param>
        private static void OnBackgroundWorkerRunWorkerCompleted(object? sender, RunWorkerCompletedEventArgs args)
        {
            var worker = sender as BackgroundWorker;
            var isDefault = ReferenceEquals(worker, _default);

            BackgroundTaskContext? context = null;
            if (worker != null)
            {
                _contexts.TryRemove(worker, out context);
            }

            var onCompleted = context != null ? context.OnCompleted : _onCompleted;
            var onCancelled = context?.OnCancelled;
            var onError = context?.OnError;

            if (isDefault)
            {
                _onCompute = null;
                _onProgress = null;
                _onCompleted = null;
            }
            else if (worker != null)
            {
                worker.DoWork -= OnBackgroundWorkerDoWork;
                worker.ProgressChanged -= OnBackgroundWorkerProgressWork;
                worker.RunWorkerCompleted -= OnBackgroundWorkerRunWorkerCompleted;
                worker.Dispose();
            }

            if (args.Error != null)
            {
                if (onError != null)
                {
                    onError(args.Error);
                }
                else
                {
                    XLogger.LogException(args.Error);
                }
            }
            else if (args.Cancelled)
            {
                onCancelled?.Invoke();
            }
            else
            {
                onCompleted?.Invoke(args.Result);
            }
        }
        #endregion
    }

    /// <summary>
    /// Статический класс, реализующий методы расширения <see cref="BackgroundWorker"/>.
    /// </summary>
    public static class XBackgroundWorkerExtension
    {
        #region Private helpers
        /// <summary>
        /// Оповещение о простой информации из отдельного потока.
        /// </summary>
        /// <param name="backgroundWorker">Диспетчер отдельного потока.</param>
        /// <param name="percent">Процент выполнения.</param>
        /// <param name="moduleName">Имя модуля/подсистемы.</param>
        /// <param name="payload">Объект информации.</param>
        /// <param name="logType">Тип логирования.</param>
        private static void ReportProgressLogInternal(
            this BackgroundWorker? backgroundWorker,
            int percent,
            string? moduleName,
            object? payload,
            TLogType logType)
        {
            if (backgroundWorker == null || !backgroundWorker.WorkerReportsProgress)
            {
                return;
            }

            var text = payload != null ? payload.ToString() ?? string.Empty : $"Percent: {percent}";
            var message = string.IsNullOrEmpty(moduleName)
                ? new LogMessage(text, logType)
                : new LogMessage(moduleName!, text, logType);

            backgroundWorker.ReportProgress(percent, message);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Оповещение о простой информации из отдельного потока.
        /// </summary>
        /// <param name="backgroundWorker">Диспетчер отдельного потока.</param>
        /// <param name="percent">Процент выполнения.</param>
        /// <param name="info">Объект информации.</param>
        public static void ReportProgressLogInfo(this BackgroundWorker? backgroundWorker, int percent, object? info)
        {
            backgroundWorker.ReportProgressLogInternal(percent, null, info, TLogType.Info);
        }

        /// <summary>
        /// Оповещение о простой информации из отдельного потока.
        /// </summary>
        /// <param name="backgroundWorker">Диспетчер отдельного потока.</param>
        /// <param name="percent">Процент выполнения.</param>
        /// <param name="moduleName">Имя модуля/подсистемы.</param>
        /// <param name="info">Объект информации.</param>
        public static void ReportProgressLogInfo(
            this BackgroundWorker? backgroundWorker,
            int percent,
            string moduleName,
            object? info)
        {
            backgroundWorker.ReportProgressLogInternal(percent, moduleName, info, TLogType.Info);
        }

        /// <summary>
        /// Оповещение об ошибке из отдельного потока.
        /// </summary>
        /// <param name="backgroundWorker">Диспетчер отдельного потока.</param>
        /// <param name="percent">Процент выполнения.</param>
        /// <param name="error">Объект ошибки.</param>
        public static void ReportProgressLogError(this BackgroundWorker? backgroundWorker, int percent, object? error)
        {
            backgroundWorker.ReportProgressLogInternal(percent, null, error, TLogType.Error);
        }

        /// <summary>
        /// Оповещение об ошибке из отдельного потока.
        /// </summary>
        /// <param name="backgroundWorker">Диспетчер отдельного потока.</param>
        /// <param name="percent">Процент выполнения.</param>
        /// <param name="moduleName">Имя модуля/подсистемы.</param>
        /// <param name="error">Объект ошибки.</param>
        public static void ReportProgressLogError(
            this BackgroundWorker? backgroundWorker,
            int percent,
            string moduleName,
            object? error)
        {
            backgroundWorker.ReportProgressLogInternal(percent, moduleName, error, TLogType.Error);
        }
        #endregion
    }
    /**@}*/
}