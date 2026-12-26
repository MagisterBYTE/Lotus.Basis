using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lotus.Core
{
    /** \addtogroup CoreTask
    *@{*/
    /// <summary>
    /// Базовый абстрактный класс для упрощения создания пользовательских задач.
    /// </summary>
    public abstract class TaskBase : ILotusTaskInfo
    {
        #region Fields
        protected internal bool _isTaskCompleted;
        protected internal float _taskPercentCompletion;
        #endregion

        #region Properties
        /// <summary>
        /// Статус завершения задачи.
        /// </summary>
        public bool IsTaskCompleted
        {
            get { return _isTaskCompleted; }
        }

        /// <summary>
        /// Процент выполнения задачи (от 0.0 до 100.0).
        /// </summary>
        public float TaskPercentCompletion
        {
            get { return _taskPercentCompletion; }
        }
        #endregion

        #region ILotusTask methods
        /// <summary>
        /// Запуск выполнения задачи.
        /// </summary>
        public virtual void RunTask()
        {
            _isTaskCompleted = false;
            _taskPercentCompletion = 0.0f;
            OnRun();
        }

        /// <summary>
        /// Выполнение одного шага/кадра задачи.
        /// </summary>
        public virtual void ExecuteTask()
        {
            if (_isTaskCompleted)
            {
                return;
            }

            OnExecute();
        }

        /// <summary>
        /// Принудительная остановка выполнения задачи.
        /// </summary>
        public virtual void StopTask()
        {
            _isTaskCompleted = false;
            OnStop();
        }

        /// <summary>
        /// Переустановка данных задачи.
        /// </summary>
        public virtual void ResetTask()
        {
            _isTaskCompleted = false;
            _taskPercentCompletion = 0.0f;
            OnReset();
        }
        #endregion

        #region Protected methods
        /// <summary>
        /// Завершает задачу и устанавливает прогресс на 100%.
        /// </summary>
        protected void Complete()
        {
            _taskPercentCompletion = 100.0f;
            _isTaskCompleted = true;
        }

        /// <summary>
        /// Вызывается при запуске задачи.
        /// </summary>
        protected virtual void OnRun()
        {
        }

        /// <summary>
        /// Вызывается на каждом шаге выполнения задачи.
        /// </summary>
        protected abstract void OnExecute();

        /// <summary>
        /// Вызывается при принудительной остановке задачи.
        /// </summary>
        protected virtual void OnStop()
        {
        }

        /// <summary>
        /// Вызывается при сбросе состояния задачи.
        /// </summary>
        protected virtual void OnReset()
        {
        }
        #endregion
    }

    /// <summary>
    /// Однократная задача-действие, выполняющая переданный делегат и сразу завершающаяся.
    /// </summary>
    public class ActionTask : TaskBase
    {
        #region Fields
        private readonly Action _action;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует задачу указанным действием.
        /// </summary>
        /// <param name="action">Выполняемый делегат.</param>
        public ActionTask(Action action)
        {
            _action = action ?? throw new ArgumentNullException(nameof(action));
        }
        #endregion

        #region Protected methods
        /// <inheritdoc/>
        protected override void OnExecute()
        {
            _action.Invoke();
            Complete();
        }
        #endregion
    }

    /// <summary>
    /// Задача задержки на заданное время в секундах с отслеживанием прогресса.
    /// </summary>
    public class DelayTask : TaskBase
    {
        #region Fields
        private float _duration;
        private float _elapsed;
        private readonly Func<float>? _deltaTimeProvider;
        #endregion

        #region Properties
        /// <summary>
        /// Длительность задержки в секундах.
        /// </summary>
        public float Duration
        {
            get { return _duration; }
            set { _duration = value > 0.0f ? value : 0.0f; }
        }

        /// <summary>
        /// Прошедшее время в секундах.
        /// </summary>
        public float Elapsed
        {
            get { return _elapsed; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует задачу задержки.
        /// </summary>
        /// <param name="duration">Длительность задержки в секундах.</param>
        /// <param name="deltaTimeProvider">Необязательный источник deltaTime (по умолчанию используется UnityEngine.Time.deltaTime).</param>
        public DelayTask(float duration, Func<float>? deltaTimeProvider = null)
        {
            _duration = duration > 0.0f ? duration : 0.0f;
            _deltaTimeProvider = deltaTimeProvider;
        }
        #endregion

        #region Protected methods
        /// <inheritdoc/>
        protected override void OnRun()
        {
            _elapsed = 0.0f;
            if (_duration <= 0.0f)
            {
                Complete();
            }
        }

        /// <inheritdoc/>
        protected override void OnExecute()
        {
            if (_duration <= 0.0f)
            {
                Complete();
                return;
            }

            var dt = _deltaTimeProvider != null
                ? _deltaTimeProvider.Invoke()
#if UNITY_2017_1_OR_NEWER
                : UnityEngine.Time.deltaTime;
#else
                : 0.0f;
#endif

            _elapsed += dt;
            if (_elapsed >= _duration)
            {
                Complete();
            }
            else
            {
                _taskPercentCompletion = (_elapsed / _duration) * 100.0f;
            }
        }

        /// <inheritdoc/>
        protected override void OnReset()
        {
            _elapsed = 0.0f;
        }
        #endregion
    }

    /// <summary>
    /// Задача ожидания выполнения условия (предиката) с необязательным таймаутом.
    /// </summary>
    public class ConditionTask : TaskBase
    {
        #region Fields
        private readonly Func<bool> _predicate;
        private readonly float _timeout;
        private readonly Func<float>? _deltaTimeProvider;
        private float _elapsed;
        private bool _isTimedOut;
        #endregion

        #region Properties
        /// <summary>
        /// Признак того, что задача завершилась по истечении таймаута, а не по условию.
        /// </summary>
        public bool IsTimedOut
        {
            get { return _isTimedOut; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует задачу ожидания условия.
        /// </summary>
        /// <param name="predicate">Условие завершения задачи (возвращает true, когда условие выполнено).</param>
        /// <param name="timeout">Максимальное время ожидания в секундах (0 — без ограничения).</param>
        /// <param name="deltaTimeProvider">Необязательный источник deltaTime.</param>
        public ConditionTask(Func<bool> predicate, float timeout = 0.0f, Func<float>? deltaTimeProvider = null)
        {
            _predicate = predicate ?? throw new ArgumentNullException(nameof(predicate));
            _timeout = timeout > 0.0f ? timeout : 0.0f;
            _deltaTimeProvider = deltaTimeProvider;
        }
        #endregion

        #region Protected methods
        /// <inheritdoc/>
        protected override void OnRun()
        {
            _elapsed = 0.0f;
            _isTimedOut = false;
            if (_predicate.Invoke())
            {
                Complete();
            }
        }

        /// <inheritdoc/>
        protected override void OnExecute()
        {
            if (_predicate.Invoke())
            {
                Complete();
                return;
            }

            if (_timeout > 0.0f)
            {
                var dt = _deltaTimeProvider != null
                    ? _deltaTimeProvider.Invoke()
#if UNITY_2017_1_OR_NEWER
                    : UnityEngine.Time.deltaTime;
#else
                    : 0.0f;
#endif
                _elapsed += dt;
                _taskPercentCompletion = Math.Min(99.0f, (_elapsed / _timeout) * 100.0f);

                if (_elapsed >= _timeout)
                {
                    _isTimedOut = true;
                    Complete();
                }
            }
        }

        /// <inheritdoc/>
        protected override void OnReset()
        {
            _elapsed = 0.0f;
            _isTimedOut = false;
        }
        #endregion
    }

    /// <summary>
    /// Задача-адаптер для отслеживания асинхронного <see cref="System.Threading.Tasks.Task"/> внутри покадрового исполнителя.
    /// </summary>
    public class AsyncTaskAdapter : TaskBase
    {
        #region Fields
        private readonly Func<Task> _taskFactory;
        private Task? _runningTask;
        #endregion

        #region Properties
        /// <summary>
        /// Экземпляр отслеживаемой асинхронной задачи.
        /// </summary>
        public Task? RunningTask
        {
            get { return _runningTask; }
        }

        /// <summary>
        /// Исключение, возникшее при выполнении задачи (если она завершилась с ошибкой).
        /// </summary>
        public Exception? Exception
        {
            get { return _runningTask?.Exception?.InnerException ?? _runningTask?.Exception; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует адаптер для уже созданной задачи.
        /// </summary>
        /// <param name="task">Асинхронная задача.</param>
        public AsyncTaskAdapter(Task task)
        {
            if (task == null) throw new ArgumentNullException(nameof(task));
            _taskFactory = () => task;
        }

        /// <summary>
        /// Инициализирует адаптер с фабрикой запуска задачи при вызове <see cref="TaskBase.RunTask"/>.
        /// </summary>
        /// <param name="taskFactory">Фабрика создания и запуска <see cref="System.Threading.Tasks.Task"/>.</param>
        public AsyncTaskAdapter(Func<Task> taskFactory)
        {
            _taskFactory = taskFactory ?? throw new ArgumentNullException(nameof(taskFactory));
        }
        #endregion

        #region Protected methods
        /// <inheritdoc/>
        protected override void OnRun()
        {
            _runningTask = _taskFactory.Invoke();
            if (_runningTask != null && _runningTask.IsCompleted)
            {
                Complete();
            }
        }

        /// <inheritdoc/>
        protected override void OnExecute()
        {
            if (_runningTask == null)
            {
                Complete();
                return;
            }

            if (_runningTask.IsCompleted)
            {
                if (_runningTask.IsFaulted && _runningTask.Exception != null)
                {
                    XLogger.LogException(_runningTask.Exception);
                }
                Complete();
            }
        }

        /// <inheritdoc/>
        protected override void OnReset()
        {
            _runningTask = null;
        }
        #endregion
    }

    /// <summary>
    /// Задача плавной интерполяции значения <see cref="float"/> с использованием функций плавности <see cref="XEasing"/>.
    /// </summary>
    public class TweenFloatTask : TaskBase
    {
        #region Fields
        private float _startValue;
        private float _endValue;
        private float _duration;
        private TEasingType _easingType;
        private readonly Action<float> _onValueChanged;
        private readonly Func<float>? _deltaTimeProvider;
        private float _elapsed;
        private float _currentValue;
        #endregion

        #region Properties
        /// <summary>
        /// Начальное значение.
        /// </summary>
        public float StartValue
        {
            get { return _startValue; }
            set { _startValue = value; }
        }

        /// <summary>
        /// Конечное значение.
        /// </summary>
        public float EndValue
        {
            get { return _endValue; }
            set { _endValue = value; }
        }

        /// <summary>
        /// Длительность анимации в секундах.
        /// </summary>
        public float Duration
        {
            get { return _duration; }
            set { _duration = value > 0.0f ? value : 0.0f; }
        }

        /// <summary>
        /// Тип функции плавности.
        /// </summary>
        public TEasingType EasingType
        {
            get { return _easingType; }
            set { _easingType = value; }
        }

        /// <summary>
        /// Текущее интерполированное значение.
        /// </summary>
        public float CurrentValue
        {
            get { return _currentValue; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует задачу плавного изменения значения <see cref="float"/>.
        /// </summary>
        /// <param name="startValue">Начальное значение.</param>
        /// <param name="endValue">Конечное значение.</param>
        /// <param name="duration">Длительность в секундах.</param>
        /// <param name="onValueChanged">Коллбэк обновления значения на каждом шаге.</param>
        /// <param name="easingType">Функция плавности из <see cref="XEasing"/>.</param>
        /// <param name="deltaTimeProvider">Необязательный источник deltaTime (по умолчанию UnityEngine.Time.deltaTime).</param>
        public TweenFloatTask(
            float startValue,
            float endValue,
            float duration,
            Action<float> onValueChanged,
            TEasingType easingType = TEasingType.Linear,
            Func<float>? deltaTimeProvider = null)
        {
            _startValue = startValue;
            _endValue = endValue;
            _duration = duration > 0.0f ? duration : 0.0f;
            _onValueChanged = onValueChanged ?? throw new ArgumentNullException(nameof(onValueChanged));
            _easingType = easingType;
            _deltaTimeProvider = deltaTimeProvider;
            _currentValue = startValue;
        }
        #endregion

        #region Private helpers
        /// <summary>
        /// Вычисление значения функции плавности.
        /// </summary>
        /// <param name="normalizedTime">Нормализованное время (0–1).</param>
        /// <returns>Вычисленное значение.</returns>
        private float EvaluateEasing(float normalizedTime)
        {
            switch (_easingType)
            {
                case TEasingType.BounceIn:
                    return XEasing.BounceIn(_startValue, _endValue, normalizedTime);
                case TEasingType.BounceOut:
                    return XEasing.BounceOut(_startValue, _endValue, normalizedTime);
                case TEasingType.BounceInOut:
                    return XEasing.BounceInOut(_startValue, _endValue, normalizedTime);
                default:
                    return XEasing.Interpolation(_startValue, _endValue, normalizedTime, _easingType);
            }
        }
        #endregion

        #region Protected methods
        /// <inheritdoc/>
        protected override void OnRun()
        {
            _elapsed = 0.0f;
            _currentValue = _startValue;
            _onValueChanged.Invoke(_currentValue);

            if (_duration <= 0.0f)
            {
                _currentValue = _endValue;
                _onValueChanged.Invoke(_currentValue);
                Complete();
            }
        }

        /// <inheritdoc/>
        protected override void OnExecute()
        {
            if (_duration <= 0.0f)
            {
                _currentValue = _endValue;
                _onValueChanged.Invoke(_currentValue);
                Complete();
                return;
            }

            var dt = _deltaTimeProvider != null
                ? _deltaTimeProvider.Invoke()
#if UNITY_2017_1_OR_NEWER
                : UnityEngine.Time.deltaTime;
#else
                : 0.0f;
#endif

            _elapsed += dt;
            var t = _elapsed / _duration;
            if (t >= 1.0f)
            {
                _currentValue = _endValue;
                _onValueChanged.Invoke(_currentValue);
                Complete();
            }
            else
            {
                if (t < 0.0f) t = 0.0f;
                _taskPercentCompletion = t * 100.0f;
                _currentValue = EvaluateEasing(t);
                _onValueChanged.Invoke(_currentValue);
            }
        }

        /// <inheritdoc/>
        protected override void OnReset()
        {
            _elapsed = 0.0f;
            _currentValue = _startValue;
        }
        #endregion
    }

#if UNITY_2017_1_OR_NEWER
    /// <summary>
    /// Задача плавной интерполяции <see cref="UnityEngine.Vector2"/> с использованием функций плавности <see cref="XEasing"/>.
    /// </summary>
    public class TweenVector2Task : TaskBase
    {
        #region Fields
        private UnityEngine.Vector2 _startValue;
        private UnityEngine.Vector2 _endValue;
        private float _duration;
        private TEasingType _easingType;
        private readonly Action<UnityEngine.Vector2> _onValueChanged;
        private readonly Func<float>? _deltaTimeProvider;
        private float _elapsed;
        private UnityEngine.Vector2 _currentValue;
        #endregion

        #region Properties
        /// <summary>
        /// Начальное значение вектора.
        /// </summary>
        public UnityEngine.Vector2 StartValue
        {
            get { return _startValue; }
            set { _startValue = value; }
        }

        /// <summary>
        /// Конечное значение вектора.
        /// </summary>
        public UnityEngine.Vector2 EndValue
        {
            get { return _endValue; }
            set { _endValue = value; }
        }

        /// <summary>
        /// Длительность анимации в секундах.
        /// </summary>
        public float Duration
        {
            get { return _duration; }
            set { _duration = value > 0.0f ? value : 0.0f; }
        }

        /// <summary>
        /// Тип функции плавности.
        /// </summary>
        public TEasingType EasingType
        {
            get { return _easingType; }
            set { _easingType = value; }
        }

        /// <summary>
        /// Текущее интерполированное значение вектора.
        /// </summary>
        public UnityEngine.Vector2 CurrentValue
        {
            get { return _currentValue; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует задачу плавного изменения <see cref="UnityEngine.Vector2"/>.
        /// </summary>
        /// <param name="startValue">Начальное значение.</param>
        /// <param name="endValue">Конечное значение.</param>
        /// <param name="duration">Длительность в секундах.</param>
        /// <param name="onValueChanged">Коллбэк обновления значения на каждом шаге.</param>
        /// <param name="easingType">Функция плавности из <see cref="XEasing"/>.</param>
        /// <param name="deltaTimeProvider">Необязательный источник deltaTime (по умолчанию UnityEngine.Time.deltaTime).</param>
        public TweenVector2Task(
            UnityEngine.Vector2 startValue,
            UnityEngine.Vector2 endValue,
            float duration,
            Action<UnityEngine.Vector2> onValueChanged,
            TEasingType easingType = TEasingType.Linear,
            Func<float>? deltaTimeProvider = null)
        {
            _startValue = startValue;
            _endValue = endValue;
            _duration = duration > 0.0f ? duration : 0.0f;
            _onValueChanged = onValueChanged ?? throw new ArgumentNullException(nameof(onValueChanged));
            _easingType = easingType;
            _deltaTimeProvider = deltaTimeProvider;
            _currentValue = startValue;
        }
        #endregion

        #region Private helpers
        /// <summary>
        /// Вычисление значения функции плавности.
        /// </summary>
        /// <param name="normalizedTime">Нормализованное время (0–1).</param>
        /// <returns>Вычисленное значение.</returns>
        private UnityEngine.Vector2 EvaluateEasing(float normalizedTime)
        {
            switch (_easingType)
            {
                case TEasingType.BounceIn:
                    return XEasing.BounceIn(ref _startValue, ref _endValue, normalizedTime);
                case TEasingType.BounceOut:
                    return XEasing.BounceOut(ref _startValue, ref _endValue, normalizedTime);
                case TEasingType.BounceInOut:
                    return XEasing.BounceInOut(ref _startValue, ref _endValue, normalizedTime);
                default:
                    return XEasing.Interpolation(ref _startValue, ref _endValue, normalizedTime, _easingType);
            }
        }
        #endregion

        #region Protected methods
        /// <inheritdoc/>
        protected override void OnRun()
        {
            _elapsed = 0.0f;
            _currentValue = _startValue;
            _onValueChanged.Invoke(_currentValue);

            if (_duration <= 0.0f)
            {
                _currentValue = _endValue;
                _onValueChanged.Invoke(_currentValue);
                Complete();
            }
        }

        /// <inheritdoc/>
        protected override void OnExecute()
        {
            if (_duration <= 0.0f)
            {
                _currentValue = _endValue;
                _onValueChanged.Invoke(_currentValue);
                Complete();
                return;
            }

            var dt = _deltaTimeProvider != null
                ? _deltaTimeProvider.Invoke()
                : UnityEngine.Time.deltaTime;

            _elapsed += dt;
            var t = _elapsed / _duration;
            if (t >= 1.0f)
            {
                _currentValue = _endValue;
                _onValueChanged.Invoke(_currentValue);
                Complete();
            }
            else
            {
                if (t < 0.0f) t = 0.0f;
                _taskPercentCompletion = t * 100.0f;
                _currentValue = EvaluateEasing(t);
                _onValueChanged.Invoke(_currentValue);
            }
        }

        /// <inheritdoc/>
        protected override void OnReset()
        {
            _elapsed = 0.0f;
            _currentValue = _startValue;
        }
        #endregion
    }

    /// <summary>
    /// Задача плавной интерполяции <see cref="UnityEngine.Vector3"/> с использованием функций плавности <see cref="XEasing"/>.
    /// </summary>
    public class TweenVector3Task : TaskBase
    {
        #region Fields
        private UnityEngine.Vector3 _startValue;
        private UnityEngine.Vector3 _endValue;
        private float _duration;
        private TEasingType _easingType;
        private readonly Action<UnityEngine.Vector3> _onValueChanged;
        private readonly Func<float>? _deltaTimeProvider;
        private float _elapsed;
        private UnityEngine.Vector3 _currentValue;
        #endregion

        #region Properties
        /// <summary>
        /// Начальное значение вектора.
        /// </summary>
        public UnityEngine.Vector3 StartValue
        {
            get { return _startValue; }
            set { _startValue = value; }
        }

        /// <summary>
        /// Конечное значение вектора.
        /// </summary>
        public UnityEngine.Vector3 EndValue
        {
            get { return _endValue; }
            set { _endValue = value; }
        }

        /// <summary>
        /// Длительность анимации в секундах.
        /// </summary>
        public float Duration
        {
            get { return _duration; }
            set { _duration = value > 0.0f ? value : 0.0f; }
        }

        /// <summary>
        /// Тип функции плавности.
        /// </summary>
        public TEasingType EasingType
        {
            get { return _easingType; }
            set { _easingType = value; }
        }

        /// <summary>
        /// Текущее интерполированное значение вектора.
        /// </summary>
        public UnityEngine.Vector3 CurrentValue
        {
            get { return _currentValue; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует задачу плавного изменения <see cref="UnityEngine.Vector3"/>.
        /// </summary>
        /// <param name="startValue">Начальное значение.</param>
        /// <param name="endValue">Конечное значение.</param>
        /// <param name="duration">Длительность в секундах.</param>
        /// <param name="onValueChanged">Коллбэк обновления значения на каждом шаге.</param>
        /// <param name="easingType">Функция плавности из <see cref="XEasing"/>.</param>
        /// <param name="deltaTimeProvider">Необязательный источник deltaTime (по умолчанию UnityEngine.Time.deltaTime).</param>
        public TweenVector3Task(
            UnityEngine.Vector3 startValue,
            UnityEngine.Vector3 endValue,
            float duration,
            Action<UnityEngine.Vector3> onValueChanged,
            TEasingType easingType = TEasingType.Linear,
            Func<float>? deltaTimeProvider = null)
        {
            _startValue = startValue;
            _endValue = endValue;
            _duration = duration > 0.0f ? duration : 0.0f;
            _onValueChanged = onValueChanged ?? throw new ArgumentNullException(nameof(onValueChanged));
            _easingType = easingType;
            _deltaTimeProvider = deltaTimeProvider;
            _currentValue = startValue;
        }
        #endregion

        #region Private helpers
        /// <summary>
        /// Вычисление значения функции плавности.
        /// </summary>
        /// <param name="normalizedTime">Нормализованное время (0–1).</param>
        /// <returns>Вычисленное значение.</returns>
        private UnityEngine.Vector3 EvaluateEasing(float normalizedTime)
        {
            switch (_easingType)
            {
                case TEasingType.BounceIn:
                    return XEasing.BounceIn(ref _startValue, ref _endValue, normalizedTime);
                case TEasingType.BounceOut:
                    return XEasing.BounceOut(ref _startValue, ref _endValue, normalizedTime);
                case TEasingType.BounceInOut:
                    return XEasing.BounceInOut(ref _startValue, ref _endValue, normalizedTime);
                default:
                    return XEasing.Interpolation(ref _startValue, ref _endValue, normalizedTime, _easingType);
            }
        }
        #endregion

        #region Protected methods
        /// <inheritdoc/>
        protected override void OnRun()
        {
            _elapsed = 0.0f;
            _currentValue = _startValue;
            _onValueChanged.Invoke(_currentValue);

            if (_duration <= 0.0f)
            {
                _currentValue = _endValue;
                _onValueChanged.Invoke(_currentValue);
                Complete();
            }
        }

        /// <inheritdoc/>
        protected override void OnExecute()
        {
            if (_duration <= 0.0f)
            {
                _currentValue = _endValue;
                _onValueChanged.Invoke(_currentValue);
                Complete();
                return;
            }

            var dt = _deltaTimeProvider != null
                ? _deltaTimeProvider.Invoke()
                : UnityEngine.Time.deltaTime;

            _elapsed += dt;
            var t = _elapsed / _duration;
            if (t >= 1.0f)
            {
                _currentValue = _endValue;
                _onValueChanged.Invoke(_currentValue);
                Complete();
            }
            else
            {
                if (t < 0.0f) t = 0.0f;
                _taskPercentCompletion = t * 100.0f;
                _currentValue = EvaluateEasing(t);
                _onValueChanged.Invoke(_currentValue);
            }
        }

        /// <inheritdoc/>
        protected override void OnReset()
        {
            _elapsed = 0.0f;
            _currentValue = _startValue;
        }
        #endregion
    }
#endif

    /// <summary>
    /// Задача-адаптер для пошагового выполнения итератора/корутины (<see cref="IEnumerator"/>)
    /// внутри <see cref="TaskExecutor"/> или <see cref="GroupTask"/> без привязки к <c>MonoBehaviour</c>.
    /// </summary>
    /// <remarks>
    /// Поддерживает вложенные <see cref="IEnumerator"/> (аналог <c>yield return SubCoroutine()</c>),
    /// вложенные задачи <see cref="ILotusTask"/>, а также Unity-инструкции ожидания
    /// (<c>WaitForSeconds</c>, <c>WaitForSecondsRealtime</c>, <c>WaitUntil</c>, <c>WaitWhile</c>) при сборке в Unity.
    /// </remarks>
    public class CoroutineTaskAdapter : TaskBase
    {
        #region Fields
        private readonly Func<IEnumerator>? _routineFactory;
        private IEnumerator? _rootRoutine;
        private readonly Stack<IEnumerator> _stack = new Stack<IEnumerator>(4);
        private readonly Func<float>? _deltaTimeProvider;
        private float _waitTimer;
        private bool _isWaitingTimer;
        private ILotusTask? _subTask;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует адаптер для готового экземпляра <see cref="IEnumerator"/>.
        /// </summary>
        /// <param name="routine">Итератор корутины.</param>
        /// <param name="deltaTimeProvider">Необязательный источник deltaTime для инструкций ожидания.</param>
        public CoroutineTaskAdapter(IEnumerator routine, Func<float>? deltaTimeProvider = null)
        {
            _rootRoutine = routine ?? throw new ArgumentNullException(nameof(routine));
            _deltaTimeProvider = deltaTimeProvider;
        }

        /// <summary>
        /// Инициализирует адаптер с фабрикой создания <see cref="IEnumerator"/> (позволяет перезапускать задачу через <see cref="TaskBase.ResetTask"/> / <see cref="TaskBase.RunTask"/>).
        /// </summary>
        /// <param name="routineFactory">Фабрика, возвращающая новый <see cref="IEnumerator"/> при каждом запуске.</param>
        /// <param name="deltaTimeProvider">Необязательный источник deltaTime для инструкций ожидания.</param>
        public CoroutineTaskAdapter(Func<IEnumerator> routineFactory, Func<float>? deltaTimeProvider = null)
        {
            _routineFactory = routineFactory ?? throw new ArgumentNullException(nameof(routineFactory));
            _deltaTimeProvider = deltaTimeProvider;
        }
        #endregion

        #region Private helpers
        /// <summary>
        /// Вычисление значения deltaTime.
        /// </summary>
        /// <returns>Вычисленное значение deltaTime.</returns>
        private float GetDeltaTime()
        {
            if (_deltaTimeProvider != null)
            {
                return _deltaTimeProvider.Invoke();
            }
#if UNITY_2017_1_OR_NEWER
            return UnityEngine.Time.deltaTime;
#else
            return 0.0f;
#endif
        }

        /// <summary>
        /// Обработка инструкции ожидания.
        /// </summary>
        /// <param name="yielded">Инструкция ожидания.</param>
        /// <returns>Если true, инструкция ожидания обработана.</returns>
        private bool HandleYieldInstruction(object? yielded)
        {
            if (yielded == null)
            {
                return true;
            }

            if (yielded is IEnumerator nestedRoutine)
            {
                _stack.Push(nestedRoutine);
                return false;
            }

            if (yielded is ILotusTask nestedTask)
            {
                _subTask = nestedTask;
                _subTask.RunTask();
                return true;
            }

            if (yielded is float seconds && seconds > 0.0f)
            {
                _waitTimer = seconds;
                _isWaitingTimer = true;
                return true;
            }

#if UNITY_2017_1_OR_NEWER
            if (yielded is UnityEngine.WaitForSeconds waitForSeconds)
            {
                var field = typeof(UnityEngine.WaitForSeconds).GetField("m_Seconds",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                if (field != null && field.GetValue(waitForSeconds) is float sec && sec > 0.0f)
                {
                    _waitTimer = sec;
                    _isWaitingTimer = true;
                    return true;
                }
            }
            else if (yielded is UnityEngine.WaitForSecondsRealtime waitRealtime)
            {
                _waitTimer = waitRealtime.waitTime;
                _isWaitingTimer = _waitTimer > 0.0f;
                return true;
            }
            else if (yielded is UnityEngine.CustomYieldInstruction customYield)
            {
                _stack.Push(customYield);
                return false;
            }
#endif

            return true;
        }
        #endregion

        #region Protected methods
        /// <inheritdoc/>
        protected override void OnRun()
        {
            DisposeStackedRoutines();
            _waitTimer = 0.0f;
            _isWaitingTimer = false;
            _subTask = null;

            if (_routineFactory != null)
            {
                _rootRoutine = _routineFactory.Invoke();
            }

            if (_rootRoutine != null)
            {
                _stack.Push(_rootRoutine);
            }
            else
            {
                Complete();
            }
        }

        /// <inheritdoc/>
        protected override void OnExecute()
        {
            if (_subTask != null)
            {
                if (!_subTask.IsTaskCompleted)
                {
                    _subTask.ExecuteTask();
                }

                if (!_subTask.IsTaskCompleted)
                {
                    return;
                }

                _subTask = null;
            }

            if (_isWaitingTimer)
            {
                _waitTimer -= GetDeltaTime();
                if (_waitTimer > 0.0f)
                {
                    return;
                }

                _isWaitingTimer = false;
                _waitTimer = 0.0f;
            }

            while (_stack.Count > 0)
            {
                var current = _stack.Peek();
                if (current.MoveNext())
                {
                    if (HandleYieldInstruction(current.Current))
                    {
                        return;
                    }
                }
                else
                {
                    DisposeRoutine(_stack.Pop());
                }
            }

            Complete();
        }

        /// <inheritdoc/>
        protected override void OnStop()
        {
            _subTask?.StopTask();
            _subTask = null;
            DisposeStackedRoutines();
            _isWaitingTimer = false;
            _waitTimer = 0.0f;
        }

        /// <inheritdoc/>
        protected override void OnReset()
        {
            _subTask?.ResetTask();
            _subTask = null;
            DisposeStackedRoutines();
            _isWaitingTimer = false;
            _waitTimer = 0.0f;
        }

        /// <summary>
        /// Останавливает вложенные итераторы так же, как Unity StopCoroutine.
        /// </summary>
        private void DisposeStackedRoutines()
        {
            var rootWasStacked = false;
            while (_stack.Count > 0)
            {
                var routine = _stack.Pop();
                if (ReferenceEquals(routine, _rootRoutine))
                {
                    rootWasStacked = true;
                }

                DisposeRoutine(routine);
            }

            if (!rootWasStacked)
            {
                DisposeRoutine(_rootRoutine);
            }

            if (_routineFactory != null)
            {
                _rootRoutine = null;
            }
        }

        /// <summary>
        /// Освобождает итератор, если он поддерживает <see cref="IDisposable"/>.
        /// </summary>
        /// <param name="routine">Итератор корутины.</param>
        private static void DisposeRoutine(IEnumerator? routine)
        {
            if (routine is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
        #endregion
    }
    /**@}*/
}