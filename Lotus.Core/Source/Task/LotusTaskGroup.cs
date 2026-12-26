using System;
using System.Collections.Generic;

namespace Lotus.Core
{
    /** \addtogroup CoreTask
    *@{*/
    /// <summary>
    /// Класс для реализации группы задач.
    /// </summary>
    /// <remarks>
    /// Под группой задач понимается несколько задач, выполняемых параллельно или последовательно определённым способом
    /// с возможностью задержки начала выполнения задач, задержки между задачами, паузой, зацикливанием,
    /// отслеживанием прогресса, информированием об окончании выполнения всех задач группы и принудительной остановкой.
    /// </remarks>
    public class GroupTask
    {
        #region Fields
        // Основные параметры
        protected internal string _name = string.Empty;
        protected internal List<CTaskHolder> _tasks;
        protected internal List<bool> _tasksNotifiedCompleted;
        protected internal TTaskExecuteMode _executeMode;
        protected internal float _delayStart;
        protected internal float _delayBetweenTasks;
        protected internal bool _isLoop;
        protected internal int _repeatCount;
        protected internal int _currentRepeat;
        protected internal bool _autoRemoveOnComplete;

        // Переменные состояния
        protected internal bool _isCompleted;
        protected internal bool _isRunning;
        protected internal bool _isPause;
        protected internal bool _isDelayStart;
        protected internal bool _isDelayBetween;
        protected internal CTaskHolder? _currentTask;
        protected internal int _currentTaskIndex;
        protected internal float _startTaskTime;
        protected internal float _betweenTaskTime;
        protected internal int _countTaskExecute;
        protected internal bool _isEachTaskCompletedHandler;

        // Исполнитель группы задач
        protected internal TaskGroupExecutor? _executor;

        // События
        protected internal Action<string>? _onGroupTaskStarted;
        protected internal Action<string>? _onGroupTaskCompleted;
        protected internal Action<ILotusTask>? _onEachTaskCompleted;
        #endregion

        #region Properties
        //
        // ОСНОВНЫЕ ПАРАМЕТРЫ
        //
        /// <summary>
        /// Имя группы задач.
        /// </summary>
        public string Name
        {
            get { return _name; }
            set { _name = value ?? string.Empty; }
        }

        /// <summary>
        /// Список задач группы.
        /// </summary>
        public List<CTaskHolder> Tasks
        {
            get { return _tasks; }
        }

        /// <summary>
        /// Режим выполнения задач группы.
        /// </summary>
        public TTaskExecuteMode ExecuteMode
        {
            get { return _executeMode; }
            set { _executeMode = value; }
        }

        /// <summary>
        /// Задержка в секундах перед запуском группы задач.
        /// </summary>
        public float DelayStart
        {
            get { return _delayStart; }
            set { _delayStart = value > 0.0f ? value : 0.0f; }
        }

        /// <summary>
        /// Задержка в секундах между выполнением соседних задач в последовательном режиме (<see cref="TTaskExecuteMode.Sequentially"/>).
        /// </summary>
        public float DelayBetweenTasks
        {
            get { return _delayBetweenTasks; }
            set { _delayBetweenTasks = value > 0.0f ? value : 0.0f; }
        }

        /// <summary>
        /// Признак бесконечного зацикливания группы задач после её завершения.
        /// </summary>
        public bool IsLoop
        {
            get { return _isLoop; }
            set { _isLoop = value; }
        }

        /// <summary>
        /// Количество повторений группы задач (0 — однократное выполнение, если <see cref="IsLoop"/> == false).
        /// </summary>
        public int RepeatCount
        {
            get { return _repeatCount; }
            set { _repeatCount = value > 0 ? value : 0; }
        }

        /// <summary>
        /// Текущий номер выполненного цикла повторения.
        /// </summary>
        public int CurrentRepeat
        {
            get { return _currentRepeat; }
        }

        /// <summary>
        /// Признак автоматического удаления группы из <see cref="TaskGroupExecutor"/> после завершения.
        /// </summary>
        public bool AutoRemoveOnComplete
        {
            get { return _autoRemoveOnComplete; }
            set { _autoRemoveOnComplete = value; }
        }

        /// <summary>
        /// Статус наличия обработчика завершения каждой задачи в словаре исполнителя.
        /// </summary>
        public bool IsEachTaskCompletedHandler
        {
            get { return _isEachTaskCompletedHandler; }
            set { _isEachTaskCompletedHandler = value; }
        }

        //
        // ПЕРЕМЕННЫЕ СОСТОЯНИЯ
        //
        /// <summary>
        /// Статус завершения всех задач группы.
        /// </summary>
        public bool IsCompleted
        {
            get { return _isCompleted; }
        }

        /// <summary>
        /// Статус выполнения задач группы.
        /// </summary>
        public bool IsRunning
        {
            get { return _isRunning; }
        }

        /// <summary>
        /// Пауза выполнения задач группы.
        /// </summary>
        public bool IsPause
        {
            get { return _isPause; }
            set { _isPause = value; }
        }

        /// <summary>
        /// Текущая исполняемая задача (в последовательном режиме).
        /// </summary>
        public ILotusTask? CurrentTask
        {
            get { return _currentTask; }
        }

        /// <summary>
        /// Индекс текущей исполняемой задачи.
        /// </summary>
        public int CurrentTaskIndex
        {
            get { return _currentTaskIndex; }
        }

        /// <summary>
        /// Количество завершённых задач в текущем цикле выполнения.
        /// </summary>
        public int CountTaskExecute
        {
            get { return _countTaskExecute; }
        }

        /// <summary>
        /// Нормализованный общий прогресс выполнения группы задач (от 0.0 до 1.0).
        /// </summary>
        public float Progress
        {
            get
            {
                if (_tasks.Count == 0)
                {
                    return _isCompleted ? 1.0f : 0.0f;
                }

                if (_isCompleted)
                {
                    return 1.0f;
                }

                var total = 0.0f;
                for (var i = 0; i < _tasks.Count; i++)
                {
                    var holder = _tasks[i];
                    if (holder.IsCompleted || (holder.Task != null && holder.Task.IsTaskCompleted))
                    {
                        total += 1.0f;
                    }
                    else if (holder.Task is ILotusTaskInfo taskInfo)
                    {
                        var percent = taskInfo.TaskPercentCompletion;
                        if (percent < 0.0f) percent = 0.0f;
                        if (percent > 100.0f) percent = 100.0f;
                        total += percent / 100.0f;
                    }
                }

                return total / _tasks.Count;
            }
        }

        /// <summary>
        /// Общий процент выполнения группы задач (от 0.0 до 100.0).
        /// </summary>
        public float PercentCompletion
        {
            get { return Progress * 100.0f; }
        }

        //
        // ИСПОЛНИТЕЛЬ ГРУППЫ
        //
        /// <summary>
        /// Исполнитель группы задач.
        /// </summary>
        /// <remarks>
        /// При смене исполнителя оболочки задач переносятся в пул нового исполнителя,
        /// чтобы возврат в пул всегда шёл к фактическому владельцу объекта.
        /// </remarks>
        public TaskGroupExecutor? Executor
        {
            get { return _executor; }
            set
            {
                if (ReferenceEquals(_executor, value))
                {
                    return;
                }

                RebindHoldersToExecutor(value);
            }
        }

        //
        // СОБЫТИЯ
        //
        /// <summary>
        /// Событие для нотификации о начале выполнения всех задач группы. Аргумент — имя группы задач.
        /// </summary>
        public Action<string>? OnGroupTaskStarted
        {
            get { return _onGroupTaskStarted; }
            set { _onGroupTaskStarted = value; }
        }

        /// <summary>
        /// Событие для нотификации об окончании выполнения всех задач группы. Аргумент — имя группы задач.
        /// </summary>
        public Action<string>? OnGroupTaskCompleted
        {
            get { return _onGroupTaskCompleted; }
            set { _onGroupTaskCompleted = value; }
        }

        /// <summary>
        /// Прямое событие для нотификации об окончании выполнения каждой отдельной задачи в группе.
        /// </summary>
        public Action<ILotusTask>? OnEachTaskCompleted
        {
            get { return _onEachTaskCompleted; }
            set { _onEachTaskCompleted = value; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="executor">Исполнитель группы задач.</param>
        public GroupTask(TaskGroupExecutor? executor = null)
            : this("Без имени", TTaskMethod.EachFrame, executor, null)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="name">Имя группы задач.</param>
        /// <param name="executor">Исполнитель группы задач.</param>
        public GroupTask(string name, TaskGroupExecutor? executor = null)
            : this(name, TTaskMethod.EachFrame, executor, null)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="name">Имя группы задач.</param>
        /// <param name="executor">Исполнитель группы задач.</param>
        /// <param name="list">Список задач.</param>
        public GroupTask(string name, TaskGroupExecutor? executor, params ILotusTask[] list)
            : this(name, TTaskMethod.EachFrame, executor, list)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="name">Имя группы задач.</param>
        /// <param name="method">Способ выполнения задачи.</param>
        /// <param name="executor">Исполнитель группы задач.</param>
        /// <param name="list">Список задач.</param>
        public GroupTask(string name, TTaskMethod method, TaskGroupExecutor? executor, params ILotusTask[]? list)
        {
            _name = name ?? string.Empty;
            _executor = executor;
            _tasks = [];
            _tasksNotifiedCompleted = [];
            AddList(method, list);
        }
        #endregion

        #region Private helpers
        /// <summary>
        /// Получение нового экземпляра задачи из пула.
        /// </summary>
        /// <returns>Экземпляр задачи.</returns>
        private CTaskHolder AcquireHolder()
        {
            if (_executor != null)
            {
                var pooledHolder = _executor.TaskHolderPools.Take();
                pooledHolder._ownerPool = _executor.TaskHolderPools;
                return pooledHolder;
            }

            var standaloneHolder = new CTaskHolder(false);
            standaloneHolder.OnPoolTake();
            return standaloneHolder;
        }

        /// <summary>
        /// Освобождение экземпляра задачи в пул.
        /// </summary>
        /// <param name="holder">Экземпляр задачи.</param>
        private void ReleaseHolder(CTaskHolder holder)
        {
            holder.StopTask();

            var ownerPool = holder._ownerPool;
            if (ownerPool == null && _executor != null && holder.IsPoolObject)
            {
                ownerPool = _executor.TaskHolderPools;
            }

            if (ownerPool == null || !ownerPool.Release(holder))
            {
                holder.OnPoolRelease();
            }
        }

        /// <summary>
        /// Переносит оболочки задач в пул нового исполнителя.
        /// </summary>
        /// <param name="newExecutor">Новый исполнитель группы задач.</param>
        private void RebindHoldersToExecutor(TaskGroupExecutor? newExecutor)
        {
            if (_tasks.Count == 0)
            {
                _executor = newExecutor;
                return;
            }

            var count = _tasks.Count;
            var capturedTasks = new ILotusTask?[count];
            var capturedNames = new string[count];
            var capturedIds = new int[count];
            var capturedModes = new TTaskMethod[count];
            var capturedFrames = new int[count];
            var capturedDelays = new float[count];
            var capturedPauses = new bool[count];
            var capturedStarted = new Action?[count];
            var capturedCompleted = new Action?[count];
            var currentIndex = _currentTaskIndex;

            for (var i = 0; i < count; i++)
            {
                var holder = _tasks[i];
                capturedTasks[i] = holder.Task;
                capturedNames[i] = holder.Name;
                capturedIds[i] = holder.Id;
                capturedModes[i] = holder.MethodMode;
                capturedFrames[i] = holder.MethodFrame;
                capturedDelays[i] = holder.DelayStart;
                capturedPauses[i] = holder.IsPause;
                capturedStarted[i] = holder.OnTaskStarted;
                capturedCompleted[i] = holder.OnTaskCompleted;
                ReleaseHolder(holder);
            }

            _executor = newExecutor;

            for (var i = 0; i < count; i++)
            {
                var holder = AcquireHolder();
                holder.Task = capturedTasks[i];
                holder.Name = capturedNames[i];
                holder.Id = capturedIds[i];
                holder.MethodMode = capturedModes[i];
                holder.MethodFrame = capturedFrames[i];
                holder.DelayStart = capturedDelays[i];
                holder.IsPause = capturedPauses[i];
                holder.OnTaskStarted = capturedStarted[i];
                holder.OnTaskCompleted = capturedCompleted[i];
                _tasks[i] = holder;
            }

            if (currentIndex >= 0 && currentIndex < _tasks.Count)
            {
                _currentTaskIndex = currentIndex;
                _currentTask = _tasks[currentIndex];
            }
            else
            {
                _currentTaskIndex = 0;
                _currentTask = _tasks.Count > 0 ? _tasks[0] : null;
            }
        }

        /// <summary>
        /// Удаляет задачу по индексу и возвращает её оболочку в пул.
        /// </summary>
        /// <param name="index">Индекс задачи в группе.</param>
        private void RemoveHolderAt(int index)
        {
            var taskHolder = _tasks[index];
            var wasCurrent = ReferenceEquals(_currentTask, taskHolder);
            ReleaseHolder(taskHolder);
            _tasks.RemoveAt(index);
            if (index < _tasksNotifiedCompleted.Count)
            {
                _tasksNotifiedCompleted.RemoveAt(index);
            }

            if (_tasks.Count == 0)
            {
                _currentTask = null;
                _currentTaskIndex = 0;
                if (_isRunning && !_isCompleted)
                {
                    CompleteGroupCycle();
                }
                return;
            }

            if (index < _currentTaskIndex)
            {
                _currentTaskIndex--;
                _currentTask = _tasks[_currentTaskIndex];
                return;
            }

            if (!wasCurrent && _currentTaskIndex < _tasks.Count)
            {
                _currentTask = _tasks[_currentTaskIndex];
                return;
            }

            if (_currentTaskIndex >= _tasks.Count)
            {
                _currentTask = null;
                if (_isRunning && !_isCompleted)
                {
                    CompleteGroupCycle();
                }
                return;
            }

            _currentTask = _tasks[_currentTaskIndex];
            if (_isRunning && !_isPause && !_isCompleted && !_isDelayStart && !_isDelayBetween
                && _executeMode == TTaskExecuteMode.Sequentially)
            {
                _currentTask.RunTask();
            }
        }

        /// <summary>
        /// Сброс флагов уведомления о завершении задач.
        /// </summary>
        private void ResetNotificationFlags()
        {
            if (_tasksNotifiedCompleted.Count != _tasks.Count)
            {
                _tasksNotifiedCompleted.Clear();
                for (var i = 0; i < _tasks.Count; i++)
                {
                    _tasksNotifiedCompleted.Add(false);
                }
            }
            else
            {
                for (var i = 0; i < _tasksNotifiedCompleted.Count; i++)
                {
                    _tasksNotifiedCompleted[i] = false;
                }
            }
        }

        /// <summary>
        /// Уведомление о завершении задачи.
        /// </summary>
        /// <param name="index">Индекс задачи.</param>
        private void NotifyTaskCompleted(int index)
        {
            if (index < 0 || index >= _tasks.Count)
            {
                return;
            }

            if (index < _tasksNotifiedCompleted.Count && _tasksNotifiedCompleted[index])
            {
                return;
            }

            if (index < _tasksNotifiedCompleted.Count)
            {
                _tasksNotifiedCompleted[index] = true;
            }

            _countTaskExecute++;
            var task = _tasks[index].Task;
            if (task == null)
            {
                return;
            }

            _onEachTaskCompleted?.Invoke(task);

            if (_isEachTaskCompletedHandler && _executor != null && !string.IsNullOrEmpty(_name))
            {
                if (_executor.GroupTaskHandlersEachTaskCompleted.TryGetValue(_name, out var handler))
                {
                    handler?.Invoke(task);
                }
            }
        }

        /// <summary>
        /// Запуск цикла выполнения группы задач.
        /// </summary>
        private void StartExecutionCycle()
        {
            _onGroupTaskStarted?.Invoke(_name);

            if (_executeMode == TTaskExecuteMode.Parallel)
            {
                for (var i = 0; i < _tasks.Count; i++)
                {
                    _tasks[i].RunTask();
                    if (_tasks[i].IsCompleted)
                    {
                        NotifyTaskCompleted(i);
                    }
                }

                if (_countTaskExecute >= _tasks.Count)
                {
                    CompleteGroupCycle();
                }
            }
            else
            {
                _currentTaskIndex = 0;
                _currentTask = _tasks[0];
                _currentTask.RunTask();
            }
        }

        /// <summary>
        /// Завершение цикла выполнения группы задач.
        /// </summary>
        private void CompleteGroupCycle()
        {
            _currentRepeat++;

            if (_isLoop || _currentRepeat <= _repeatCount)
            {
                for (var i = 0; i < _tasks.Count; i++)
                {
                    _tasks[i].ResetTask();
                }
                RunInternal(resetRepeatCounter: false);
                return;
            }

            _isCompleted = true;
            _isRunning = false;

            _onGroupTaskCompleted?.Invoke(_name);

            if (_executor != null && !string.IsNullOrEmpty(_name))
            {
                if (_executor.GroupTaskHandlersCompleted.TryGetValue(_name, out var handler))
                {
                    handler?.Invoke();
                }
            }
        }

        /// <summary>
        /// Запуск цикла выполнения группы задач.
        /// </summary>
        /// <param name="resetRepeatCounter">Если true, сбрасывает счетчик повторений.</param>
        private void RunInternal(bool resetRepeatCounter)
        {
            if (resetRepeatCounter)
            {
                _currentRepeat = 0;
            }

            if (_tasks.Count == 0)
            {
                _isCompleted = true;
                _isRunning = false;
                _onGroupTaskStarted?.Invoke(_name);
                _onGroupTaskCompleted?.Invoke(_name);
                return;
            }

            ResetNotificationFlags();
            _currentTaskIndex = 0;
            _currentTask = _tasks[0];
            _isRunning = true;
            _isPause = false;
            _isCompleted = false;
            _isDelayStart = _delayStart > 0.0f;
            _isDelayBetween = false;
            _startTaskTime = 0.0f;
            _betweenTaskTime = 0.0f;
            _countTaskExecute = 0;

            if (!_isDelayStart)
            {
                StartExecutionCycle();
            }
        }
        #endregion

        #region Fluent configuration methods
        /// <summary>
        /// Устанавливает режим выполнения группы задач.
        /// </summary>
        public GroupTask SetExecuteMode(TTaskExecuteMode executeMode)
        {
            _executeMode = executeMode;
            return this;
        }

        /// <summary>
        /// Устанавливает задержку перед стартом группы в секундах.
        /// </summary>
        public GroupTask SetDelayStart(float delayStart)
        {
            DelayStart = delayStart;
            return this;
        }

        /// <summary>
        /// Устанавливает задержку между задачами в последовательном режиме в секундах.
        /// </summary>
        public GroupTask SetDelayBetweenTasks(float delayBetweenTasks)
        {
            DelayBetweenTasks = delayBetweenTasks;
            return this;
        }

        /// <summary>
        /// Настраивает зацикливание или количество повторений группы.
        /// </summary>
        public GroupTask SetLoop(bool isLoop, int repeatCount = 0)
        {
            _isLoop = isLoop;
            RepeatCount = repeatCount;
            return this;
        }

        /// <summary>
        /// Устанавливает флаг автоматического удаления группы из исполнителя после завершения.
        /// </summary>
        public GroupTask SetAutoRemove(bool autoRemove = true)
        {
            _autoRemoveOnComplete = autoRemove;
            return this;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Установка способа выполнения всех задач в группе.
        /// </summary>
        /// <param name="methodMode">Способ выполнения задачи.</param>
        public void SetMethodMode(TTaskMethod methodMode)
        {
            for (var i = 0; i < _tasks.Count; i++)
            {
                _tasks[i].MethodMode = methodMode;
            }
        }

        /// <summary>
        /// Добавление задачи в группу.
        /// </summary>
        /// <param name="task">Задача.</param>
        public void Add(ILotusTask task)
        {
            Add(task, TTaskMethod.EachFrame);
        }

        /// <summary>
        /// Добавление задачи в группу.
        /// </summary>
        /// <param name="task">Задача.</param>
        /// <param name="method">Способ выполнения задачи.</param>
        public void Add(ILotusTask task, TTaskMethod method)
        {
            if (task == null)
            {
                return;
            }

            for (var i = 0; i < _tasks.Count; i++)
            {
                if (_tasks[i].Task == task)
                {
#if UNITY_EDITOR
                    UnityEngine.Debug.LogWarningFormat("Task: <{0}> already is present at the list <{1}>", task.ToString(), Name);
#endif
                    _tasks[i].MethodMode = method;
                    return;
                }
            }

            var taskHolder = AcquireHolder();
            taskHolder.Task = task;
            taskHolder.MethodMode = method;
            _tasks.Add(taskHolder);
            _tasksNotifiedCompleted.Add(false);
        }

        /// <summary>
        /// Добавление списка задач в группу.
        /// </summary>
        /// <param name="list">Список задач.</param>
        public void AddList(params ILotusTask[] list)
        {
            if (list == null)
            {
                return;
            }

            for (var i = 0; i < list.Length; i++)
            {
                Add(list[i]);
            }
        }

        /// <summary>
        /// Добавление списка задач в группу.
        /// </summary>
        /// <param name="method">Способ выполнения задачи.</param>
        /// <param name="list">Список задач.</param>
        public void AddList(TTaskMethod method, params ILotusTask[]? list)
        {
            if (list == null)
            {
                return;
            }

            for (var i = 0; i < list.Length; i++)
            {
                Add(list[i], method);
            }
        }

        /// <summary>
        /// Удаление задачи.
        /// </summary>
        /// <param name="task">Задача.</param>
        public void Remove(ILotusTask task)
        {
            for (var i = 0; i < _tasks.Count; i++)
            {
                if (_tasks[i].Task == task)
                {
                    RemoveHolderAt(i);
                    break;
                }
            }
        }

        /// <summary>
        /// Удаление задачи.
        /// </summary>
        /// <param name="taskName">Имя задачи.</param>
        public void Remove(string taskName)
        {
            for (var i = 0; i < _tasks.Count; i++)
            {
                if (_tasks[i].Name == taskName)
                {
                    RemoveHolderAt(i);
                    break;
                }
            }
        }

        /// <summary>
        /// Запуск выполнения группы задач.
        /// </summary>
        public void Run()
        {
            RunInternal(resetRepeatCounter: true);
        }

        /// <summary>
        /// Принудительная остановка выполнения всех задач.
        /// </summary>
        public void Stop()
        {
            _isRunning = false;
            _isCompleted = true;
            _isPause = false;
            _isDelayStart = false;
            _isDelayBetween = false;
            for (var i = 0; i < _tasks.Count; i++)
            {
                _tasks[i].StopTask();
            }
        }

        /// <summary>
        /// Переустановка данных всех задач группы.
        /// </summary>
        public void Reset()
        {
            _isRunning = false;
            _isCompleted = false;
            _isPause = false;
            _isDelayStart = false;
            _isDelayBetween = false;
            _startTaskTime = 0.0f;
            _betweenTaskTime = 0.0f;
            _countTaskExecute = 0;
            _currentRepeat = 0;
            _currentTaskIndex = 0;
            _currentTask = _tasks.Count > 0 ? _tasks[0] : null;
            ResetNotificationFlags();

            for (var i = 0; i < _tasks.Count; i++)
            {
                _tasks[i].ResetTask();
            }
        }

        /// <summary>
        /// Выполнение задач параллельно.
        /// </summary>
        public void ExecuteInParallel()
        {
#if UNITY_2017_1_OR_NEWER
            ExecuteInParallel(UnityEngine.Time.deltaTime);
#else
            ExecuteInParallel(0.0f);
#endif
        }

        /// <summary>
        /// Выполнение задач параллельно с явным указанием прошедшего времени.
        /// </summary>
        /// <param name="deltaTime">Время в секундах, прошедшее с предыдущего кадра.</param>
        public void ExecuteInParallel(float deltaTime)
        {
            if (!_isRunning || _isPause || _isCompleted)
            {
                return;
            }

            if (_isDelayStart)
            {
                _startTaskTime += deltaTime;
                if (_startTaskTime >= _delayStart)
                {
                    _isDelayStart = false;
                    StartExecutionCycle();
                }
                return;
            }

            var isAllCompleted = true;

            for (var i = 0; i < _tasks.Count; i++)
            {
                var holder = _tasks[i];
                if (!holder.IsTaskCompleted)
                {
                    holder.ExecuteTask(deltaTime);
                }

                if (holder.IsTaskCompleted)
                {
                    NotifyTaskCompleted(i);
                }
                else
                {
                    isAllCompleted = false;
                }
            }

            if (isAllCompleted)
            {
                CompleteGroupCycle();
            }
        }

        /// <summary>
        /// Выполнение задач последовательно.
        /// </summary>
        public void ExecuteSequentially()
        {
#if UNITY_2017_1_OR_NEWER
            ExecuteSequentially(UnityEngine.Time.deltaTime);
#else
            ExecuteSequentially(0.0f);
#endif
        }

        /// <summary>
        /// Выполнение задач последовательно с явным указанием прошедшего времени.
        /// </summary>
        /// <param name="deltaTime">Время в секундах, прошедшее с предыдущего кадра.</param>
        public void ExecuteSequentially(float deltaTime)
        {
            if (!_isRunning || _isPause || _isCompleted)
            {
                return;
            }

            if (_isDelayStart)
            {
                _startTaskTime += deltaTime;
                if (_startTaskTime >= _delayStart)
                {
                    _isDelayStart = false;
                    StartExecutionCycle();
                }
                return;
            }

            if (_isDelayBetween)
            {
                _betweenTaskTime += deltaTime;
                if (_betweenTaskTime >= _delayBetweenTasks)
                {
                    _isDelayBetween = false;
                    _betweenTaskTime = 0.0f;
                    _currentTask = _tasks[_currentTaskIndex];
                    _currentTask.RunTask();
                }
                return;
            }

            if (_currentTask == null)
            {
                CompleteGroupCycle();
                return;
            }

            if (!_currentTask.IsTaskCompleted)
            {
                _currentTask.ExecuteTask(deltaTime);
            }

            if (_currentTask.IsTaskCompleted)
            {
                NotifyTaskCompleted(_currentTaskIndex);

                _currentTaskIndex++;
                if (_currentTaskIndex >= _tasks.Count)
                {
                    CompleteGroupCycle();
                    return;
                }

                if (_delayBetweenTasks > 0.0f)
                {
                    _isDelayBetween = true;
                    _betweenTaskTime = 0.0f;
                }
                else
                {
                    _currentTask = _tasks[_currentTaskIndex];
                    _currentTask.RunTask();
                }
            }
        }

        /// <summary>
        /// Очистка списка задач от всех задач.
        /// </summary>
        public void Clear()
        {
            for (var i = 0; i < _tasks.Count; i++)
            {
                ReleaseHolder(_tasks[i]);
            }

            _tasks.Clear();
            _tasksNotifiedCompleted.Clear();
            _currentTask = null;
            _currentTaskIndex = 0;
        }
        #endregion
    }
    /**@}*/
}