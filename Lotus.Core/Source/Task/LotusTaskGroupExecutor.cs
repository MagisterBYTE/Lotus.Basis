using System;
using System.Collections.Generic;
using System.Text;

namespace Lotus.Core
{
    /** \addtogroup CoreTask
    *@{*/
    /// <summary>
    /// Исполнитель группы задач.
    /// </summary>
    /// <remarks>
    /// Реализация исполнителя для управления процессом выполнения задач в группах.
    /// Методы исполнителя нужно вызывать вручную в цикле обновления (например, в Update).
    /// </remarks>
    public class TaskGroupExecutor : ILotusTaskExecutor
    {
        #region Static methods
        /// <summary>
        /// Конструирование класса-оболочки для хранения определенной задачи.
        /// </summary>
        /// <returns>Оболочка для хранения определенной задачи.</returns>
        private static CTaskHolder ConstructorTaskHolder()
        {
            return new CTaskHolder(true);
        }
        #endregion

        #region Fields
        protected internal string _name = string.Empty;
        protected internal PoolManager<CTaskHolder> _taskHolderPools;
        protected internal List<GroupTask> _groupTasks;
        protected internal Dictionary<string, Action> _groupTaskHandlersCompleted;
        protected internal Dictionary<string, Action<ILotusTask>> _groupTaskHandlersEachTaskCompleted;
        #endregion

        #region Properties
        /// <summary>
        /// Имя исполнителя групп задач.
        /// </summary>
        public string Name
        {
            get { return _name; }
            set { _name = value ?? string.Empty; }
        }

        /// <summary>
        /// Пул объектов типа оболочки для хранения задачи.
        /// </summary>
        public PoolManager<CTaskHolder> TaskHolderPools
        {
            get { return _taskHolderPools; }
        }

        /// <summary>
        /// Список всех групп задач.
        /// </summary>
        public List<GroupTask> GroupTasks
        {
            get { return _groupTasks; }
        }

        /// <summary>
        /// Словарь всех обработчиков события окончания выполнения группы задач.
        /// </summary>
        public Dictionary<string, Action> GroupTaskHandlersCompleted
        {
            get { return _groupTaskHandlersCompleted; }
        }

        /// <summary>
        /// Словарь всех обработчиков события окончания выполнения каждой задачи группы.
        /// </summary>
        public Dictionary<string, Action<ILotusTask>> GroupTaskHandlersEachTaskCompleted
        {
            get { return _groupTaskHandlersEachTaskCompleted; }
        }

        /// <summary>
        /// Количество выполняющихся в данный момент групп задач.
        /// </summary>
        public int ActiveGroupCount
        {
            get
            {
                var count = 0;
                for (var i = 0; i < _groupTasks.Count; i++)
                {
                    if (_groupTasks[i].IsRunning && !_groupTasks[i].IsCompleted)
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        /// <summary>
        /// Признак наличия хотя бы одной выполняющейся группы задач.
        /// </summary>
        public bool HasActiveGroups
        {
            get { return ActiveGroupCount > 0; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public TaskGroupExecutor()
            : this(string.Empty)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="name">Имя исполнителя задач.</param>
        public TaskGroupExecutor(string name)
        {
            _name = name ?? string.Empty;
            _taskHolderPools = new PoolManager<CTaskHolder>(10, ConstructorTaskHolder);
            _groupTasks = new List<GroupTask>(10);
            _groupTaskHandlersCompleted = new Dictionary<string, Action>(10);
            _groupTaskHandlersEachTaskCompleted = new Dictionary<string, Action<ILotusTask>>(10);
        }
        #endregion

        #region Private helpers
        private void RegisterCompletedHandler(string groupName, Action? onCompleted)
        {
            if (onCompleted == null || string.IsNullOrEmpty(groupName))
            {
                return;
            }

            if (_groupTaskHandlersCompleted.ContainsKey(groupName))
            {
                _groupTaskHandlersCompleted[groupName] = onCompleted;
            }
            else
            {
                _groupTaskHandlersCompleted.Add(groupName, onCompleted);
            }
        }

        private void RegisterEachTaskCompletedHandler(GroupTask groupTask, Action<ILotusTask>? onCompletedEachTask)
        {
            if (onCompletedEachTask == null)
            {
                return;
            }

            groupTask.IsEachTaskCompletedHandler = true;
            if (!string.IsNullOrEmpty(groupTask.Name))
            {
                if (_groupTaskHandlersEachTaskCompleted.ContainsKey(groupTask.Name))
                {
                    _groupTaskHandlersEachTaskCompleted[groupTask.Name] = onCompletedEachTask;
                }
                else
                {
                    _groupTaskHandlersEachTaskCompleted.Add(groupTask.Name, onCompletedEachTask);
                }
            }
        }

        private void CleanupGroupHandlers(string groupName)
        {
            if (!string.IsNullOrEmpty(groupName))
            {
                _groupTaskHandlersCompleted.Remove(groupName);
                _groupTaskHandlersEachTaskCompleted.Remove(groupName);
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Обновление центрального диспетчера выполнения задач каждый кадр.
        /// </summary>
        public void OnUpdate()
        {
#if UNITY_2017_1_OR_NEWER
            OnUpdate(UnityEngine.Time.deltaTime);
#else
            OnUpdate(0.0f);
#endif
        }

        /// <summary>
        /// Обновление центрального диспетчера выполнения задач с явным указанием прошедшего времени.
        /// </summary>
        /// <param name="deltaTime">Время в секундах, прошедшее с предыдущего кадра.</param>
        public void OnUpdate(float deltaTime)
        {
            for (var i = _groupTasks.Count - 1; i >= 0; i--)
            {
                var groupTask = _groupTasks[i];

                if (!groupTask.IsCompleted)
                {
                    if (groupTask.ExecuteMode == TTaskExecuteMode.Parallel)
                    {
                        groupTask.ExecuteInParallel(deltaTime);
                    }
                    else
                    {
                        groupTask.ExecuteSequentially(deltaTime);
                    }
                }

                if (groupTask.IsCompleted && groupTask.AutoRemoveOnComplete)
                {
                    var groupName = groupTask.Name;
                    groupTask.Clear();
                    _groupTasks.RemoveAt(i);
                    CleanupGroupHandlers(groupName);
                }
            }
        }

        /// <summary>
        /// Текущий статус.
        /// </summary>
        /// <returns>Статус всех групп задач, сформированный в текстовое представление.</returns>
        public string GetStatus()
        {
            var str = new StringBuilder(256);
            str.AppendLine("Всего групп задач: " + _groupTasks.Count.ToString());
            for (var ig = 0; ig < _groupTasks.Count; ig++)
            {
                var group = _groupTasks[ig];
                str.AppendLine(
                    $"Группа: {group.Name} (задач: {group.Tasks.Count}, режим: {group.ExecuteMode}, " +
                    $"прогресс: {group.PercentCompletion:0.0}%, Running={group.IsRunning}, Pause={group.IsPause}, Completed={group.IsCompleted})");
            }

            return str.ToString();
        }
        #endregion

        #region Bulk control methods
        /// <summary>
        /// Установка или снятие паузы для всех групп задач.
        /// </summary>
        /// <param name="pause">Статус паузы.</param>
        public virtual void PauseAll(bool pause)
        {
            for (var i = 0; i < _groupTasks.Count; i++)
            {
                _groupTasks[i].IsPause = pause;
            }
        }

        /// <summary>
        /// Принудительная остановка всех групп задач.
        /// </summary>
        public virtual void StopAll()
        {
            for (var i = 0; i < _groupTasks.Count; i++)
            {
                _groupTasks[i].Stop();
            }
        }

        /// <summary>
        /// Переустановка данных всех групп задач.
        /// </summary>
        public virtual void ResetAll()
        {
            for (var i = 0; i < _groupTasks.Count; i++)
            {
                _groupTasks[i].Reset();
            }
        }

        /// <summary>
        /// Очистка и удаление всех групп задач с возвратом оболочек в пул.
        /// </summary>
        public virtual void ClearAll()
        {
            for (var i = 0; i < _groupTasks.Count; i++)
            {
                _groupTasks[i].Clear();
            }
            _groupTasks.Clear();
            _groupTaskHandlersCompleted.Clear();
            _groupTaskHandlersEachTaskCompleted.Clear();
        }
        #endregion

        #region Task group methods
        /// <summary>
        /// Получение группы задач по имени.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <returns>Найденная группа задач или null.</returns>
        public virtual GroupTask? GetGroupTask(string groupName)
        {
            for (var i = 0; i < _groupTasks.Count; i++)
            {
                if (_groupTasks[i].Name == groupName)
                {
                    return _groupTasks[i];
                }
            }

            return null;
        }

        /// <summary>
        /// Добавление (существующей) группы задач.
        /// </summary>
        /// <param name="groupTask">Группа задач.</param>
        /// <returns>Группа задач.</returns>
        public virtual GroupTask AddGroupTask(GroupTask groupTask)
        {
            if (groupTask == null) throw new ArgumentNullException(nameof(groupTask));

            groupTask.Executor = this;
            if (!_groupTasks.Contains(groupTask))
            {
                _groupTasks.Add(groupTask);
            }
            return groupTask;
        }

        /// <summary>
        /// Добавление (существующей) группы задач с обработчиком завершения каждой задачи.
        /// </summary>
        /// <param name="groupTask">Группа задач.</param>
        /// <param name="onCompletedEachTask">Обработчик завершения каждой задачи группы.</param>
        /// <returns>Группа задач.</returns>
        public virtual GroupTask AddGroupTask(GroupTask groupTask, Action<ILotusTask> onCompletedEachTask)
        {
            AddGroupTask(groupTask);
            RegisterEachTaskCompletedHandler(groupTask, onCompletedEachTask);
            return groupTask;
        }

        /// <summary>
        /// Добавление (создание) группы задач, выполняемых параллельно каждый кадр.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="list">Список задач группы.</param>
        /// <returns>Группа задач.</returns>
        public virtual GroupTask AddGroupTask(string groupName, params ILotusTask[] list)
        {
            return AddGroupTask(groupName, TTaskExecuteMode.Parallel, TTaskMethod.EachFrame, list);
        }

        /// <summary>
        /// Добавление (создание) группы задач, выполняемых параллельно.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="method">Способ выполнения задач группы.</param>
        /// <param name="list">Список задач группы.</param>
        /// <returns>Группа задач.</returns>
        public virtual GroupTask AddGroupTask(string groupName, TTaskMethod method, params ILotusTask[] list)
        {
            return AddGroupTask(groupName, TTaskExecuteMode.Parallel, method, list);
        }

        /// <summary>
        /// Добавление (создание) группы задач.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="executeMode">Режим выполнения группы задач.</param>
        /// <param name="method">Способ выполнения задач группы.</param>
        /// <param name="list">Список задач группы.</param>
        /// <returns>Группа задач.</returns>
        public virtual GroupTask AddGroupTask(string groupName, TTaskExecuteMode executeMode, TTaskMethod method, params ILotusTask[] list)
        {
            var task = new GroupTask(groupName, method, this, list)
            {
                ExecuteMode = executeMode
            };
            _groupTasks.Add(task);
            return task;
        }

        /// <summary>
        /// Получение существующей группы задач или создание новой группы задач с указанными задачами и параметрами.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="task">Задача.</param>
        /// <returns>Группа задач.</returns>
        public virtual GroupTask GetGroupTaskExistsTask(string groupName, ILotusTask task)
        {
            return GetGroupTaskExistsTask(groupName, TTaskExecuteMode.Parallel, TTaskMethod.EachFrame, task);
        }

        /// <summary>
        /// Получение существующей группы задач или создание новой группы задач с указанными задачами и параметрами.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="executeMode">Режим выполнения группы задач.</param>
        /// <param name="method">Способ выполнения группы задач.</param>
        /// <param name="task">Задача.</param>
        /// <returns>Группа задач.</returns>
        public virtual GroupTask GetGroupTaskExistsTask(string groupName, TTaskExecuteMode executeMode, TTaskMethod method, ILotusTask task)
        {
            var groupTask = GetGroupTask(groupName);
            if (groupTask == null)
            {
                groupTask = new GroupTask(groupName, method, this, task)
                {
                    ExecuteMode = executeMode
                };
                _groupTasks.Add(groupTask);
            }

            return groupTask;
        }

        /// <summary>
        /// Получение существующей группы задач или создание новой группы задач с указанными задачами и параметрами.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="tasks">Задачи.</param>
        /// <returns>Группа задач.</returns>
        public virtual GroupTask GetGroupTaskExistsTasks(string groupName, params ILotusTask[] tasks)
        {
            return GetGroupTaskExistsTasks(groupName, TTaskExecuteMode.Parallel, TTaskMethod.EachFrame, tasks);
        }

        /// <summary>
        /// Получение существующей группы задач или создание новой группы задач с указанными задачами и параметрами.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="executeMode">Режим выполнения группы задач.</param>
        /// <param name="tasks">Задачи.</param>
        /// <returns>Группа задач.</returns>
        public virtual GroupTask GetGroupTaskExistsTasks(string groupName, TTaskExecuteMode executeMode, params ILotusTask[] tasks)
        {
            return GetGroupTaskExistsTasks(groupName, executeMode, TTaskMethod.EachFrame, tasks);
        }

        /// <summary>
        /// Получение существующей группы задач или создание новой группы задач с указанными задачами и параметрами.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="executeMode">Режим выполнения группы задач.</param>
        /// <param name="method">Способ выполнения группы задач.</param>
        /// <param name="tasks">Задачи.</param>
        /// <returns>Группа задач.</returns>
        public virtual GroupTask GetGroupTaskExistsTasks(string groupName, TTaskExecuteMode executeMode, TTaskMethod method, params ILotusTask[] tasks)
        {
            var groupTask = GetGroupTask(groupName);
            if (groupTask == null)
            {
                groupTask = new GroupTask(groupName, method, this, tasks)
                {
                    ExecuteMode = executeMode
                };
                _groupTasks.Add(groupTask);
            }

            return groupTask;
        }

        /// <summary>
        /// Добавление в существующую группу задач дополнительной задачи или создание новой группы задач.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="task">Задача.</param>
        /// <returns>Группа задач.</returns>
        public virtual GroupTask AddGroupTaskExistsTask(string groupName, ILotusTask task)
        {
            return AddGroupTaskExistsTask(groupName, TTaskExecuteMode.Parallel, TTaskMethod.EachFrame, task);
        }

        /// <summary>
        /// Добавление в существующую группу задач дополнительной задачи или создание новой группы задач.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="executeMode">Режим выполнения группы задач.</param>
        /// <param name="method">Способ выполнения группы задач.</param>
        /// <param name="task">Задача.</param>
        /// <returns>Группа задач.</returns>
        public virtual GroupTask AddGroupTaskExistsTask(string groupName, TTaskExecuteMode executeMode, TTaskMethod method, ILotusTask task)
        {
            var groupTask = GetGroupTask(groupName);
            if (groupTask == null)
            {
                groupTask = new GroupTask(groupName, method, this, task)
                {
                    ExecuteMode = executeMode
                };
                _groupTasks.Add(groupTask);
            }
            else
            {
                groupTask.Add(task, method);
            }

            return groupTask;
        }

        /// <summary>
        /// Добавление в существующую группу задач дополнительной задачи или создание новой группы задач.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="tasks">Задачи.</param>
        /// <returns>Группа задач.</returns>
        public virtual GroupTask AddGroupTaskExistsTasks(string groupName, params ILotusTask[] tasks)
        {
            return AddGroupTaskExistsTasks(groupName, TTaskExecuteMode.Parallel, TTaskMethod.EachFrame, tasks);
        }

        /// <summary>
        /// Добавление в существующую группу задач дополнительной задачи или создание новой группы задач.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="executeMode">Режим выполнения группы задач.</param>
        /// <param name="tasks">Задачи.</param>
        /// <returns>Группа задач.</returns>
        public virtual GroupTask AddGroupTaskExistsTasks(string groupName, TTaskExecuteMode executeMode, params ILotusTask[] tasks)
        {
            return AddGroupTaskExistsTasks(groupName, executeMode, TTaskMethod.EachFrame, tasks);
        }

        /// <summary>
        /// Добавление в существующую группу задач дополнительной задачи или создание новой группы задач.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="executeMode">Режим выполнения группы задач.</param>
        /// <param name="method">Способ выполнения группы задач.</param>
        /// <param name="tasks">Задачи.</param>
        /// <returns>Группа задач.</returns>
        public virtual GroupTask AddGroupTaskExistsTasks(string groupName, TTaskExecuteMode executeMode, TTaskMethod method, params ILotusTask[] tasks)
        {
            var groupTask = GetGroupTask(groupName);
            if (groupTask == null)
            {
                groupTask = new GroupTask(groupName, method, this, tasks)
                {
                    ExecuteMode = executeMode
                };
                _groupTasks.Add(groupTask);
            }
            else
            {
                groupTask.AddList(method, tasks);
                groupTask.ExecuteMode = executeMode;
            }

            return groupTask;
        }

        /// <summary>
        /// Удаление группы задач.
        /// </summary>
        /// <param name="groupTask">Группа задач.</param>
        public virtual void RemoveGroupTask(GroupTask groupTask)
        {
            if (groupTask == null)
            {
                return;
            }

            if (_groupTasks.Remove(groupTask))
            {
                var groupName = groupTask.Name;
                groupTask.Clear();
                CleanupGroupHandlers(groupName);
            }
        }

        /// <summary>
        /// Удаление группы задач по имени.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        public virtual void RemoveGroupTask(string groupName)
        {
            for (var i = 0; i < _groupTasks.Count; i++)
            {
                if (_groupTasks[i].Name == groupName)
                {
                    _groupTasks[i].Clear();
                    _groupTasks.RemoveAt(i);
                    CleanupGroupHandlers(groupName);
                    return;
                }
            }
        }

        /// <summary>
        /// Очистка группы от задач.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        public virtual void ClearGroupTask(string groupName)
        {
            var groupTask = GetGroupTask(groupName);
            groupTask?.Clear();
        }

        /// <summary>
        /// Запуск выполнения группы задач.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <returns>Запущенная группа задач или null.</returns>
        public virtual GroupTask? RunGroupTask(string groupName)
        {
            return RunGroupTask(groupName, 0.0f, null);
        }

        /// <summary>
        /// Запуск выполнения группы задач.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="executeMode">Режим выполнения группы задач.</param>
        /// <returns>Запущенная группа задач или null.</returns>
        public virtual GroupTask? RunGroupTask(string groupName, TTaskExecuteMode executeMode)
        {
            return RunGroupTask(groupName, executeMode, 0.0f, null);
        }

        /// <summary>
        /// Запуск выполнения группы задач.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="delayStart">Задержка в секундах начала выполнения задач группы.</param>
        /// <returns>Запущенная группа задач или null.</returns>
        public virtual GroupTask? RunGroupTask(string groupName, float delayStart)
        {
            return RunGroupTask(groupName, delayStart, null);
        }

        /// <summary>
        /// Запуск выполнения группы задач.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="executeMode">Режим выполнения группы задач.</param>
        /// <param name="delayStart">Задержка в секундах начала выполнения задач группы.</param>
        /// <returns>Запущенная группа задач или null.</returns>
        public virtual GroupTask? RunGroupTask(string groupName, TTaskExecuteMode executeMode, float delayStart)
        {
            return RunGroupTask(groupName, executeMode, delayStart, null);
        }

        /// <summary>
        /// Запуск выполнения группы задач.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="onCompleted">Обработчик события окончания выполнения задач группы.</param>
        /// <returns>Запущенная группа задач или null.</returns>
        public virtual GroupTask? RunGroupTask(string groupName, Action onCompleted)
        {
            return RunGroupTask(groupName, 0.0f, onCompleted);
        }

        /// <summary>
        /// Запуск выполнения группы задач.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="executeMode">Режим выполнения группы задач.</param>
        /// <param name="onCompleted">Обработчик события окончания выполнения задач группы.</param>
        /// <returns>Запущенная группа задач или null.</returns>
        public virtual GroupTask? RunGroupTask(string groupName, TTaskExecuteMode executeMode, Action onCompleted)
        {
            return RunGroupTask(groupName, executeMode, 0.0f, onCompleted);
        }

        /// <summary>
        /// Запуск выполнения группы задач.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="delayStart">Задержка в секундах начала выполнения задач группы.</param>
        /// <param name="onCompleted">Обработчик события окончания выполнения задач группы.</param>
        /// <returns>Запущенная группа задач или null.</returns>
        public virtual GroupTask? RunGroupTask(string groupName, float delayStart, Action? onCompleted)
        {
            var groupTask = GetGroupTask(groupName);
            if (groupTask != null)
            {
                RegisterCompletedHandler(groupTask.Name, onCompleted);
                groupTask.DelayStart = delayStart;
                groupTask.Run();
            }

            return groupTask;
        }

        /// <summary>
        /// Запуск выполнения группы задач.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="executeMode">Режим выполнения группы задач.</param>
        /// <param name="delayStart">Задержка в секундах начала выполнения задач группы.</param>
        /// <param name="onCompleted">Обработчик события окончания выполнения задач группы.</param>
        /// <returns>Запущенная группа задач или null.</returns>
        public virtual GroupTask? RunGroupTask(string groupName, TTaskExecuteMode executeMode, float delayStart, Action? onCompleted)
        {
            var groupTask = GetGroupTask(groupName);
            if (groupTask != null)
            {
                RegisterCompletedHandler(groupTask.Name, onCompleted);
                groupTask.ExecuteMode = executeMode;
                groupTask.DelayStart = delayStart;
                groupTask.Run();
            }

            return groupTask;
        }

        /// <summary>
        /// Запуск выполнения группы задач.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="executeMode">Режим выполнения группы задач.</param>
        /// <param name="method">Способ выполнения группы задач.</param>
        /// <param name="delayStart">Задержка в секундах начала выполнения задач группы.</param>
        /// <param name="onCompleted">Обработчик события окончания выполнения задач группы.</param>
        /// <returns>Запущенная группа задач или null.</returns>
        public virtual GroupTask? RunGroupTask(string groupName, TTaskExecuteMode executeMode, TTaskMethod method, float delayStart, Action? onCompleted)
        {
            var groupTask = GetGroupTask(groupName);
            if (groupTask != null)
            {
                RegisterCompletedHandler(groupTask.Name, onCompleted);
                groupTask.SetMethodMode(method);
                groupTask.ExecuteMode = executeMode;
                groupTask.DelayStart = delayStart;
                groupTask.Run();
            }

            return groupTask;
        }

        /// <summary>
        /// Пауза выполнения группы задач.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        /// <param name="pause">Статус паузы.</param>
        public virtual void PauseGroupTask(string groupName, bool pause)
        {
            var groupTask = GetGroupTask(groupName);
            if (groupTask != null)
            {
                groupTask.IsPause = pause;
            }
        }

        /// <summary>
        /// Принудительная остановка выполнения всех задач группы.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        public virtual void StopGroupTask(string groupName)
        {
            var groupTask = GetGroupTask(groupName);
            groupTask?.Stop();
        }

        /// <summary>
        /// Переустановка данных всех задач группы.
        /// </summary>
        /// <param name="groupName">Имя группы задач.</param>
        public virtual void ResetGroupTask(string groupName)
        {
            var groupTask = GetGroupTask(groupName);
            groupTask?.Reset();
        }
        #endregion
    }
    /**@}*/
}