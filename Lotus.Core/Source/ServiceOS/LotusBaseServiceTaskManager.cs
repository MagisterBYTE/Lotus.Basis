using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

#if UNITY_2017_1_OR_NEWER
using UnityEngine;
#endif

namespace Lotus.Core
{
    /** \addtogroup CoreServiceOS
	*@{*/
    /// <summary>
    /// Данные о прогрессе выполнения фоновой задачи.
    /// </summary>
    public readonly struct TaskProgressInfo
    {
        #region Fields
        /// <summary>
        /// Процент выполнения (0–100).
        /// </summary>
        public readonly int Percent;

        /// <summary>
        /// Объект состояния или сообщение о прогрессе.
        /// </summary>
        public readonly object? State;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует данные о прогрессе выполнения.
        /// </summary>
        /// <param name="percent">Процент выполнения (0–100).</param>
        /// <param name="state">Объект состояния.</param>
        public TaskProgressInfo(int percent, object? state = null)
        {
            Percent = percent;
            State = state;
        }
        #endregion
    }

    /// <summary>
    /// Дескриптор запущенной фоновой задачи с поддержкой отмены и ожидания завершения.
    /// </summary>
    public sealed class ManagedTaskHandle : IDisposable
    {
        #region Fields
        private readonly CancellationTokenSource _cts;
        private int _disposed;
        #endregion

        #region Properties
        /// <summary>
        /// Уникальный идентификатор управляемой задачи.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Необязательное имя/метка задачи.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Экземпляр <see cref="System.Threading.Tasks.Task"/>, представляющий фоновую операцию.
        /// </summary>
        public Task Task { get; }

        /// <summary>
        /// Токен отмены, связанный с данной задачей.
        /// </summary>
        public CancellationToken Token => _cts.Token;

        /// <summary>
        /// Признак того, что был запрошен отказ от выполнения задачи.
        /// </summary>
        public bool IsCancellationRequested => _cts.IsCancellationRequested;

        /// <summary>
        /// Признак того, что задача ещё выполняется.
        /// </summary>
        public bool IsRunning => !Task.IsCompleted;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует дескриптор запущенной фоновой задачи.
        /// </summary>
        /// <param name="id">Уникальный идентификатор задачи.</param>
        /// <param name="name">Имя задачи.</param>
        /// <param name="task">Задача.</param>
        /// <param name="cts">Токен отмены.</param>
        internal ManagedTaskHandle(Guid id, string name, Task task, CancellationTokenSource cts)
        {
            Id = id;
            Name = name;
            Task = task;
            _cts = cts;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Запрашивает отмену выполнения задачи.
        /// </summary>
        public void Cancel()
        {
            if (Volatile.Read(ref _disposed) == 0 && !_cts.IsCancellationRequested)
            {
                try
                {
                    _cts.Cancel();
                }
                catch (ObjectDisposedException)
                {
                }
            }
        }

        /// <summary>
        /// Освобождает ресурсы <see cref="CancellationTokenSource"/>.
        /// </summary>
        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0)
            {
                _cts.Dispose();
            }
        }
        #endregion
    }

    /// <summary>
    /// Современный диспетчер для выполнения асинхронных и фоновых задач на основе <see cref="Task"/>,
    /// <see cref="CancellationToken"/> и <see cref="IProgress{T}"/>.
    /// </summary>
    /// <remarks>
    /// Поддерживает параллельное выполнение множества задач, безопасный маршалинг прогресса и коллбэков 
    /// в главный поток (WPF, Avalonia, Unity), централизованную отмену и логирование через <see cref="XLogger"/>.
    /// </remarks>
    public static class XTaskManager
    {
        #region Fields
        private static readonly ConcurrentDictionary<Guid, ManagedTaskHandle> _activeTasks =
            new ConcurrentDictionary<Guid, ManagedTaskHandle>();

        private static SynchronizationContext _mainContext;
        #endregion

        #region Properties
        /// <summary>
        /// Количество выполняющихся в данный момент управляемых задач.
        /// </summary>
        public static int ActiveCount => _activeTasks.Count;

        /// <summary>
        /// Признак наличия хотя бы одной выполняющейся задачи.
        /// </summary>
        public static bool HasActiveTasks => !_activeTasks.IsEmpty;

        /// <summary>
        /// Захваченный контекст синхронизации главного (UI / Unity) потока.
        /// </summary>
        public static SynchronizationContext MainContext
        {
            get => _mainContext ?? SynchronizationContext.Current!;
            set => _mainContext = value;
        }
        #endregion

        #region Unity lifecycle
#if UNITY_2017_1_OR_NEWER
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        /// <summary>
        /// Инициализирует диспетчер задач при загрузке сцены в Unity.
        /// </summary>
        private static void InitializeOnUnityLoad()
        {
            _mainContext = SynchronizationContext.Current;
            Application.quitting -= OnUnityApplicationQuitting;
            Application.quitting += OnUnityApplicationQuitting;
        }

        /// <summary>
        /// Обработчик события завершения приложения в Unity.
        /// </summary>
        private static void OnUnityApplicationQuitting()
        {
            CancelAll();
        }
#endif
        #endregion

        #region Private helpers
        /// <summary>
        /// Определяет контекст для вызова коллбэков в зависимости от параметра.
        /// </summary>
        /// <param name="marshalCallbacksToCapturedContext">Если true, коллбэки вызываются в захваченном контексте.</param>
        /// <returns>Контекст для вызова коллбэков.</returns>
        private static SynchronizationContext ResolveCallbackContext(bool marshalCallbacksToCapturedContext)
        {
            if (!marshalCallbacksToCapturedContext)
            {
                return null;
            }

            return SynchronizationContext.Current ?? _mainContext;
        }

        /// <summary>
        /// Посылает действие в контекст синхронизации.
        /// </summary>
        /// <param name="context">Контекст синхронизации.</param>
        /// <param name="action">Действие для выполнения.</param>
        private static void PostToContext(SynchronizationContext context, Action action)
        {
            if (action == null)
            {
                return;
            }

            if (context != null && SynchronizationContext.Current != context)
            {
                context.Post(state => ((Action)state).Invoke(), action);
            }
            else
            {
                action.Invoke();
            }
        }

        /// <summary>
        /// Создает адаптер для прогресса выполнения задачи.
        /// </summary>
        /// <param name="onProgress">Делегат для информирования о прогрессе выполнения задачи.</param>
        /// <param name="callbackContext">Контекст для вызова коллбэков.</param>
        /// <returns>Адаптер для прогресса выполнения задачи.</returns>
        private static IProgress<TaskProgressInfo> CreateProgressAdapter(
            Action<int, object> onProgress,
            SynchronizationContext callbackContext)
        {
            return new CallbackProgress(info =>
            {
                if (onProgress != null)
                {
                    PostToContext(callbackContext, () => onProgress(info.Percent, info.State));
                }
                else if (info.State is LogMessage message)
                {
                    XLogger.Log(message);
                }
            });
        }

        /// <summary>
        /// Адаптер для прогресса выполнения задачи.
        /// </summary>
        private sealed class CallbackProgress : IProgress<TaskProgressInfo>
        {
            #region Fields
            private readonly Action<TaskProgressInfo> _handler;
            #endregion

            #region Constructors
            /// <summary>
            /// Инициализирует адаптер для прогресса выполнения задачи.
            /// </summary>
            /// <param name="handler">Делегат для информирования о прогрессе выполнения задачи.</param>
            public CallbackProgress(Action<TaskProgressInfo> handler)
            {
                _handler = handler;
            }
            #endregion

            #region Main methods
            /// <summary>
            /// Информирует о прогрессе выполнения задачи.
            /// </summary>
            /// <param name="value">Информация о прогрессе выполнения задачи.</param>
            public void Report(TaskProgressInfo value)
            {
                _handler?.Invoke(value);
            }
            #endregion
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Явно захватывает текущий <see cref="SynchronizationContext"/> в качестве контекста главного потока.
        /// </summary>
        public static void CaptureMainContext()
        {
            if (SynchronizationContext.Current != null)
            {
                _mainContext = SynchronizationContext.Current;
            }
        }

        /// <summary>
        /// Запускает фоновую задачу без возвращаемого значения.
        /// </summary>
        /// <param name="onCompute">Делегат фоновой работы, принимающий токен отмены и индикатор прогресса.</param>
        /// <param name="onCompleted">Коллбэк успешного завершения задачи.</param>
        /// <param name="onProgress">Коллбэк прогресса выполнения.</param>
        /// <param name="onCancelled">Коллбэк отмены задачи.</param>
        /// <param name="onError">Коллбэк необработанного исключения (по умолчанию пишется в <see cref="XLogger"/>).</param>
        /// <param name="externalToken">Внешний токен отмены для связывания с задачей.</param>
        /// <param name="name">Необязательное имя задачи для отладки.</param>
        /// <param name="marshalCallbacksToCurrentContext">Если true, коллбэки завершения/прогресса вызываются в контексте потока запуска (или главного потока).</param>
        /// <returns>Дескриптор запущенной задачи <see cref="ManagedTaskHandle"/>.</returns>
        public static ManagedTaskHandle Run(
            Action<CancellationToken, IProgress<TaskProgressInfo>> onCompute,
            Action? onCompleted = null,
            Action<int, object> onProgress = null,
            Action? onCancelled = null,
            Action<Exception> onError = null,
            CancellationToken externalToken = default(CancellationToken),
            string name = null,
            bool marshalCallbacksToCurrentContext = true)
        {
            if (onCompute == null) throw new ArgumentNullException(nameof(onCompute));

            return Run<object>(
                (token, progress) =>
                {
                    onCompute(token, progress);
                    return null;
                },
                onCompleted: onCompleted != null ? (Action<object>)(_ => onCompleted()) : null,
                onProgress: onProgress,
                onCancelled: onCancelled,
                onError: onError,
                externalToken: externalToken,
                name: name,
                marshalCallbacksToCurrentContext: marshalCallbacksToCurrentContext);
        }

        /// <summary>
        /// Запускает фоновую задачу, возвращающую результат типа <typeparamref name="TResult"/>.
        /// </summary>
        /// <typeparam name="TResult">Тип результата задачи.</typeparam>
        /// <param name="onCompute">Функция фоновой работы, принимающая токен отмены и индикатор прогресса.</param>
        /// <param name="onCompleted">Коллбэк успешного завершения, принимающий результат <typeparamref name="TResult"/>.</param>
        /// <param name="onProgress">Коллбэк прогресса выполнения.</param>
        /// <param name="onCancelled">Коллбэк отмены задачи.</param>
        /// <param name="onError">Коллбэк необработанного исключения (по умолчанию пишется в <see cref="XLogger"/>).</param>
        /// <param name="externalToken">Внешний токен отмены для связывания с задачей.</param>
        /// <param name="name">Необязательное имя задачи для отладки.</param>
        /// <param name="marshalCallbacksToCurrentContext">Если true, коллбэки завершения/прогресса вызываются в контексте потока запуска (или главного потока).</param>
        /// <returns>Дескриптор запущенной задачи <see cref="ManagedTaskHandle"/>.</returns>
        public static ManagedTaskHandle Run<TResult>(
            Func<CancellationToken, IProgress<TaskProgressInfo>, TResult> onCompute,
            Action<TResult> onCompleted = null,
            Action<int, object> onProgress = null,
            Action onCancelled = null,
            Action<Exception> onError = null,
            CancellationToken externalToken = default(CancellationToken),
            string name = null,
            bool marshalCallbacksToCurrentContext = true)
        {
            if (onCompute == null) throw new ArgumentNullException(nameof(onCompute));

            var taskId = Guid.NewGuid();
            var cts = externalToken.CanBeCanceled
                ? CancellationTokenSource.CreateLinkedTokenSource(externalToken)
                : new CancellationTokenSource();

            var token = cts.Token;
            var callbackContext = ResolveCallbackContext(marshalCallbacksToCurrentContext);
            var progress = CreateProgressAdapter(onProgress, callbackContext);

            var task = Task.Run(() =>
            {
                try
                {
                    token.ThrowIfCancellationRequested();
                    var result = onCompute(token, progress);
                    token.ThrowIfCancellationRequested();

                    if (onCompleted != null)
                    {
                        PostToContext(callbackContext, () => onCompleted(result));
                    }
                }
                catch (OperationCanceledException)
                {
                    if (onCancelled != null)
                    {
                        PostToContext(callbackContext, onCancelled);
                    }
                }
                catch (Exception ex)
                {
                    if (onError != null)
                    {
                        PostToContext(callbackContext, () => onError(ex));
                    }
                    else
                    {
                        XLogger.LogException(ex);
                    }
                }
                finally
                {
                    ManagedTaskHandle removed;
                    if (_activeTasks.TryRemove(taskId, out removed))
                    {
                        removed.Dispose();
                    }
                    else
                    {
                        cts.Dispose();
                    }
                }
            }, token);

            var handle = new ManagedTaskHandle(taskId, name, task, cts);
            _activeTasks[taskId] = handle;

            if (task.IsCompleted)
            {
                ManagedTaskHandle removed;
                if (_activeTasks.TryRemove(taskId, out removed))
                {
                    removed.Dispose();
                }
            }

            return handle;
        }

        /// <summary>
        /// Асинхронно запускает и ожидает выполнение фоновой задачи с поддержкой отмены и прогресса.
        /// </summary>
        /// <typeparam name="TResult">Тип результата задачи.</typeparam>
        /// <param name="onCompute">Функция фоновой работы.</param>
        /// <param name="onProgress">Коллбэк прогресса выполнения.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <param name="name">Необязательное имя задачи.</param>
        /// <returns>Задача <see cref="Task{TResult}"/> с результатом выполнения.</returns>
        public static async Task<TResult> RunAsync<TResult>(
            Func<CancellationToken, IProgress<TaskProgressInfo>, TResult> onCompute,
            Action<int, object> onProgress = null,
            CancellationToken cancellationToken = default(CancellationToken),
            string name = null)
        {
            if (onCompute == null) throw new ArgumentNullException(nameof(onCompute));

            var taskId = Guid.NewGuid();
            var cts = cancellationToken.CanBeCanceled
                ? CancellationTokenSource.CreateLinkedTokenSource(cancellationToken)
                : new CancellationTokenSource();

            var token = cts.Token;
            var callbackContext = ResolveCallbackContext(true);
            var progress = CreateProgressAdapter(onProgress, callbackContext);

            var task = Task.Run(() =>
            {
                token.ThrowIfCancellationRequested();
                var result = onCompute(token, progress);
                token.ThrowIfCancellationRequested();
                return result;
            }, token);

            var handle = new ManagedTaskHandle(taskId, name, task, cts);
            _activeTasks[taskId] = handle;

            try
            {
                return await task.ConfigureAwait(false);
            }
            finally
            {
                ManagedTaskHandle removed;
                if (_activeTasks.TryRemove(taskId, out removed))
                {
                    removed.Dispose();
                }
                else
                {
                    cts.Dispose();
                }
            }
        }

        /// <summary>
        /// Отменяет конкретную задачу по её идентификатору.
        /// </summary>
        /// <param name="taskId">Идентификатор задачи.</param>
        /// <returns>True, если задача найдена и отправлен запрос отмены.</returns>
        public static bool Cancel(Guid taskId)
        {
            ManagedTaskHandle handle;
            if (_activeTasks.TryGetValue(taskId, out handle))
            {
                handle.Cancel();
                return true;
            }
            return false;
        }

        /// <summary>
        /// Запрашивает отмену всех активных управляемых задач.
        /// </summary>
        public static void CancelAll()
        {
            foreach (var pair in _activeTasks)
            {
                pair.Value.Cancel();
            }
        }

        /// <summary>
        /// Ожидает завершения всех активных задач в данный момент.
        /// </summary>
        /// <param name="timeoutMilliseconds">Таймаут ожидания в миллисекундах (-1 для бесконечного ожидания).</param>
        /// <returns>True, если все задачи завершились до истечения таймаута.</returns>
        public static bool WaitAll(int timeoutMilliseconds = -1)
        {
            var snapshot = _activeTasks.Values;
            if (snapshot.Count == 0)
            {
                return true;
            }

            var tasks = new Task[snapshot.Count];
            var index = 0;
            foreach (var handle in snapshot)
            {
                if (index < tasks.Length)
                {
                    tasks[index++] = handle.Task;
                }
            }

            if (index == 0)
            {
                return true;
            }

            if (index < tasks.Length)
            {
                Array.Resize(ref tasks, index);
            }

            try
            {
                return Task.WaitAll(tasks, timeoutMilliseconds);
            }
            catch (AggregateException)
            {
                return true;
            }
        }
        #endregion
    }

    /// <summary>
    /// Статический класс, реализующий методы расширения для <see cref="IProgress{TaskProgressInfo}"/>.
    /// </summary>
    public static class XTaskProgressExtension
    {
        #region Private helpers
        /// <summary>
        /// Оповещение о прогрессе с пользовательским объектом состояния.
        /// </summary>
        /// <param name="progress">Объект прогресса.</param>
        /// <param name="percent">Процент выполнения (0–100).</param>
        /// <param name="moduleName">Имя модуля/подсистемы.</param>
        /// <param name="payload">Объект информации.</param>
        /// <param name="logType">Тип логирования.</param>
        private static void ReportLogInternal(
            this IProgress<TaskProgressInfo> progress,
            int percent,
            string moduleName,
            object payload,
            TLogType logType)
        {
            if (progress == null)
            {
                return;
            }

            var text = payload != null ? payload.ToString() ?? string.Empty : $"Percent: {percent}";
            var message = string.IsNullOrEmpty(moduleName)
                ? new LogMessage(text, logType)
                : new LogMessage(moduleName, text, logType);

            progress.Report(new TaskProgressInfo(percent, message));
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Оповещение о прогрессе с пользовательским объектом состояния.
        /// </summary>
        /// <param name="progress">Объект прогресса.</param>
        /// <param name="percent">Процент выполнения (0–100).</param>
        /// <param name="state">Объект состояния.</param>
        public static void Report(this IProgress<TaskProgressInfo> progress, int percent, object state = null)
        {
            if (progress != null)
            {
                progress.Report(new TaskProgressInfo(percent, state));
            }
        }

        /// <summary>
        /// Оповещение о простой информации из отдельного потока.
        /// </summary>
        /// <param name="progress">Объект прогресса.</param>
        /// <param name="percent">Процент выполнения (0–100).</param>
        /// <param name="info">Объект информации.</param>
        public static void ReportProgressLogInfo(this IProgress<TaskProgressInfo> progress, int percent, object info)
        {
            progress.ReportLogInternal(percent, null, info, TLogType.Info);
        }

        /// <summary>
        /// Оповещение о простой информации из отдельного потока.
        /// </summary>
        /// <param name="progress">Объект прогресса.</param>
        /// <param name="percent">Процент выполнения (0–100).</param>
        /// <param name="moduleName">Имя модуля/подсистемы.</param>
        /// <param name="info">Объект информации.</param>
        public static void ReportProgressLogInfo(
            this IProgress<TaskProgressInfo> progress,
            int percent,
            string moduleName,
            object info)
        {
            progress.ReportLogInternal(percent, moduleName, info, TLogType.Info);
        }

        /// <summary>
        /// Оповещение об ошибке из отдельного потока.
        /// </summary>
        /// <param name="progress">Объект прогресса.</param>
        /// <param name="percent">Процент выполнения (0–100).</param>
        /// <param name="error">Объект ошибки.</param>
        public static void ReportProgressLogError(this IProgress<TaskProgressInfo> progress, int percent, object error)
        {
            progress.ReportLogInternal(percent, null, error, TLogType.Error);
        }

        /// <summary>
        /// Оповещение об ошибке из отдельного потока.
        /// </summary>
        /// <param name="progress">Объект прогресса.</param>
        /// <param name="percent">Процент выполнения (0–100).</param>
        /// <param name="moduleName">Имя модуля/подсистемы.</param>
        /// <param name="error">Объект ошибки.</param>
        public static void ReportProgressLogError(
            this IProgress<TaskProgressInfo> progress,
            int percent,
            string moduleName,
            object error)
        {
            progress.ReportLogInternal(percent, moduleName, error, TLogType.Error);
        }
        #endregion
    }
    /**@}*/
}
