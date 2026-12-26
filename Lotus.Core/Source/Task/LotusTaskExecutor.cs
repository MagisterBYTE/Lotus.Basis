using System;
using System.Collections.Generic;
using System.Text;

namespace Lotus.Core
{
    /** \addtogroup CoreTask
    *@{*/
    /// <summary>
    /// Определение интерфейса исполнителя задачи.
    /// </summary>
    public interface ILotusTaskExecutor : ILotusNameable
    {
    }

    /// <summary>
    /// Исполнитель задачи.
    /// </summary>
    /// <remarks>
    /// Реализация исполнителя для управления процессом выполнения одиночных задач.
    /// Методы исполнителя нужно вызывать вручную в цикле обновления (например, в Update).
    /// </remarks>
    public class TaskExecutor : ILotusTaskExecutor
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
        protected internal List<CTaskHolder> _tasks;
        protected internal Dictionary<string, Action> _taskHandlersCompleted;
        #endregion

        #region Properties
        /// <summary>
        /// Имя исполнителя задач.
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
        /// Список всех одиночных задач.
        /// </summary>
        public List<CTaskHolder> Tasks
        {
            get { return _tasks; }
        }

        /// <summary>
        /// Словарь всех обработчиков события окончания выполнения задачи.
        /// </summary>
        public Dictionary<string, Action> TaskHandlersCompleted
        {
            get { return _taskHandlersCompleted; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public TaskExecutor()
            : this(string.Empty)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="name">Имя исполнителя задач.</param>
        public TaskExecutor(string name)
        {
            _name = name ?? string.Empty;
            _taskHolderPools = new PoolManager<CTaskHolder>(10, ConstructorTaskHolder);
            _tasks = new List<CTaskHolder>(10);
            _taskHandlersCompleted = new Dictionary<string, Action>(10);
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
            for (var i = 0; i < _tasks.Count; i++)
            {
                var holder = _tasks[i];
                if (!holder.IsRunning || holder.IsPause || holder.IsCompleted)
                {
                    continue;
                }

                holder.ExecuteTask(deltaTime);

                if (holder.IsCompleted && !string.IsNullOrEmpty(holder.Name))
                {
                    if (_taskHandlersCompleted.TryGetValue(holder.Name, out var handler))
                    {
                        handler?.Invoke();
                    }
                }
            }
        }

        /// <summary>
        /// Текущий статус.
        /// </summary>
        /// <returns>Статус всех задач, сформированный в текстовое представление.</returns>
        public string GetStatus()
        {
            var str = new StringBuilder(200);
            str.AppendLine("Всего задач: " + _tasks.Count.ToString());
            for (var it = 0; it < _tasks.Count; it++)
            {
                var holder = _tasks[it];
                str.AppendLine($"Задача: {holder.Name} [Running={holder.IsRunning}, Pause={holder.IsPause}, Completed={holder.IsCompleted}]");
            }

            return str.ToString();
        }
        #endregion

        #region Task methods
        /// <summary>
        /// Получение задачи по имени.
        /// </summary>
        /// <param name="taskName">Имя задачи.</param>
        /// <returns>Найденная задача или null.</returns>
        public virtual CTaskHolder? GetTask(string taskName)
        {
            for (var i = 0; i < _tasks.Count; i++)
            {
                if (_tasks[i].Name == taskName)
                {
                    return _tasks[i];
                }
            }

            return null;
        }

        /// <summary>
        /// Добавление новой задачи.
        /// </summary>
        /// <param name="task">Задача.</param>
        /// <param name="method">Способ выполнения задачи.</param>
        /// <returns>Оболочка добавленной задачи.</returns>
        public virtual CTaskHolder AddTask(ILotusTask task, TTaskMethod method = TTaskMethod.EachFrame)
        {
            return AddTask(task, string.Empty, method);
        }

        /// <summary>
        /// Добавление новой задачи.
        /// </summary>
        /// <param name="task">Задача.</param>
        /// <param name="taskName">Имя задачи.</param>
        /// <param name="method">Способ выполнения задачи.</param>
        /// <returns>Оболочка добавленной задачи.</returns>
        public virtual CTaskHolder AddTask(ILotusTask task, string taskName, TTaskMethod method = TTaskMethod.EachFrame)
        {
            var taskHolder = _taskHolderPools.Take();
            taskHolder._ownerPool = _taskHolderPools;
            taskHolder.Name = taskName ?? string.Empty;
            taskHolder.Task = task;
            taskHolder.MethodMode = method;
            _tasks.Add(taskHolder);
            return taskHolder;
        }

        /// <summary>
        /// Удаление задачи.
        /// </summary>
        /// <param name="task">Задача.</param>
        public virtual void RemoveTask(ILotusTask task)
        {
            for (var i = 0; i < _tasks.Count; i++)
            {
                if (_tasks[i].Task == task)
                {
                    var taskHolder = _tasks[i];
                    if (!string.IsNullOrEmpty(taskHolder.Name))
                    {
                        _taskHandlersCompleted.Remove(taskHolder.Name);
                    }
                    ReleaseHolder(taskHolder);
                    _tasks.RemoveAt(i);
                    break;
                }
            }
        }

        /// <summary>
        /// Удаление задачи.
        /// </summary>
        /// <param name="taskName">Имя задачи.</param>
        public virtual void RemoveTask(string taskName)
        {
            for (var i = 0; i < _tasks.Count; i++)
            {
                if (_tasks[i].Name == taskName)
                {
                    var taskHolder = _tasks[i];
                    if (!string.IsNullOrEmpty(taskHolder.Name))
                    {
                        _taskHandlersCompleted.Remove(taskHolder.Name);
                    }
                    ReleaseHolder(taskHolder);
                    _tasks.RemoveAt(i);
                    break;
                }
            }
        }

        /// <summary>
        /// Очистка всех задач с возвратом оболочек в пул.
        /// </summary>
        public virtual void ClearTasks()
        {
            for (var i = 0; i < _tasks.Count; i++)
            {
                ReleaseHolder(_tasks[i]);
            }
            _tasks.Clear();
            _taskHandlersCompleted.Clear();
        }

        /// <summary>
        /// Останавливает задачу и возвращает её оболочку в пул.
        /// </summary>
        /// <param name="taskHolder">Оболочка задачи.</param>
        private void ReleaseHolder(CTaskHolder taskHolder)
        {
            taskHolder.StopTask();
            if (!_taskHolderPools.Release(taskHolder))
            {
                taskHolder.OnPoolRelease();
            }
        }

        /// <summary>
        /// Запуск выполнения задачи.
        /// </summary>
        /// <param name="taskName">Имя задачи.</param>
        public virtual void RunTask(string taskName)
        {
            RunTask(taskName, 0.0f, null);
        }

        /// <summary>
        /// Запуск выполнения задачи.
        /// </summary>
        /// <param name="taskName">Имя задачи.</param>
        /// <param name="delayStart">Время задержки запуска выполнения задачи.</param>
        public virtual void RunTask(string taskName, float delayStart)
        {
            RunTask(taskName, delayStart, null);
        }

        /// <summary>
        /// Запуск выполнения задачи.
        /// </summary>
        /// <param name="taskName">Имя задачи.</param>
        /// <param name="delayStart">Время задержки запуска выполнения задачи.</param>
        /// <param name="onCompleted">Обработчик события окончания выполнения задачи.</param>
        public virtual void RunTask(string taskName, float delayStart, Action? onCompleted)
        {
            var holder = GetTask(taskName);
            if (holder == null)
            {
                return;
            }

            if (onCompleted != null && !string.IsNullOrEmpty(taskName))
            {
                _taskHandlersCompleted[taskName] = onCompleted;
            }

            holder.DelayStart = delayStart;
            holder.RunTask();
        }

        /// <summary>
        /// Запуск выполнения задачи.
        /// </summary>
        /// <param name="task">Задача.</param>
        /// <param name="delayStart">Время задержки запуска выполнения задачи.</param>
        /// <param name="onCompleted">Обработчик события окончания выполнения задачи.</param>
        public virtual void RunTask(ILotusTask task, float delayStart = 0.0f, Action? onCompleted = null)
        {
            for (var i = 0; i < _tasks.Count; i++)
            {
                if (_tasks[i].Task == task)
                {
                    if (onCompleted != null)
                    {
                        _tasks[i].OnTaskCompleted = onCompleted;
                    }
                    _tasks[i].DelayStart = delayStart;
                    _tasks[i].RunTask();
                    return;
                }
            }
        }

        /// <summary>
        /// Пауза выполнения задачи.
        /// </summary>
        /// <param name="taskName">Имя задачи.</param>
        /// <param name="pause">Статус паузы.</param>
        public virtual void PauseTask(string taskName, bool pause)
        {
            var holder = GetTask(taskName);
            if (holder != null)
            {
                holder.IsPause = pause;
            }
        }

        /// <summary>
        /// Принудительная остановка выполнения задачи.
        /// </summary>
        /// <param name="taskName">Имя задачи.</param>
        public virtual void StopTask(string taskName)
        {
            var holder = GetTask(taskName);
            holder?.StopTask();
        }

        /// <summary>
        /// Переустановка данных задачи.
        /// </summary>
        /// <param name="taskName">Имя задачи.</param>
        public virtual void ResetTask(string taskName)
        {
            var holder = GetTask(taskName);
            holder?.ResetTask();
        }
        #endregion
    }
    /**@}*/
}