using System;
using System.Collections.Generic;
#if UNITY_2017_1_OR_NEWER
using UnityEngine;
#endif

namespace Lotus.Core
{
    /** \addtogroup CoreObjectPool
     * @{ */
    /// <summary>
    /// Центральный диспетчер для глобального управления зарегистрированными менеджерами пулов объектов.
    /// </summary>
    public static class XPoolDispatcher
    {
        #region Const
        /// <summary>
        /// Имя менеджера по умолчанию.
        /// </summary>
        public const string DefaultName = "Default";
        #endregion

        #region Fields
        private static readonly Dictionary<string, ILotusPoolManager> _poolManagers =
            new(StringComparer.Ordinal);
        private static readonly object _syncRoot = new();
        #endregion

        #region Properties
        /// <summary>
        /// Количество зарегистрированных менеджеров пулов.
        /// </summary>
        public static int ManagerCount
        {
            get
            {
                lock (_syncRoot)
                {
                    return _poolManagers.Count;
                }
            }
        }
        #endregion

        #region Dispatcher methods
        /// <summary>
        /// Перезапуск данных центрального диспетчера в режиме редактора / при старте сессии.
        /// </summary>
#if UNITY_2017_1_OR_NEWER
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
#endif
        public static void OnResetEditor()
        {
            ClearAll(disposeManagers: true);
        }

        /// <summary>
        /// Первичная инициализация данных центрального диспетчера.
        /// </summary>
        public static void OnInit()
        {
            // Словарь инициализирован статически; метод оставлен для совместимости жизненного цикла Lotus.Core.
        }

        /// <summary>
        /// Очистить все зарегистрированные менеджеры пулов.
        /// </summary>
        /// <param name="disposeManagers">Вызывать ли <see cref="IDisposable.Dispose"/> у каждого менеджера.</param>
        public static void ClearAll(bool disposeManagers = true)
        {
            lock (_syncRoot)
            {
                if (disposeManagers)
                {
                    foreach (var manager in _poolManagers.Values)
                    {
                        manager.Dispose();
                    }
                }

                _poolManagers.Clear();
            }
        }
        #endregion

        #region Registration methods
        /// <summary>
        /// Регистрация менеджера управления пулом объектов.
        /// </summary>
        /// <param name="manager">Менеджер пула.</param>
        /// <param name="overwriteExisting">Заменять ли существующий менеджер с таким же именем.</param>
        /// <returns>Возвращает <see langword="true"/>, если менеджер успешно зарегистрирован.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="manager"/> равен <see langword="null"/>.</exception>
        public static bool RegisterManager(ILotusPoolManager manager, bool overwriteExisting = false)
        {
            ArgumentNullException.ThrowIfNull(manager);

            var key = string.IsNullOrEmpty(manager.Name) ? DefaultName : manager.Name;

            lock (_syncRoot)
            {
                if (_poolManagers.TryGetValue(key, out var existing))
                {
                    if (!overwriteExisting)
                    {
                        return false;
                    }

                    if (!ReferenceEquals(existing, manager))
                    {
                        existing.Dispose();
                    }
                }

                _poolManagers[key] = manager;
                return true;
            }
        }

        /// <summary>
        /// Отмена регистрации менеджера управления пулом объектов по ссылке.
        /// </summary>
        /// <param name="manager">Менеджер пула.</param>
        /// <param name="disposeManager">Уничтожить ли содержимое пула при удалении.</param>
        /// <returns>Возвращает <see langword="true"/>, если менеджер был найден и удалён.</returns>
        public static bool UnRegisterManager(ILotusPoolManager? manager, bool disposeManager = false)
        {
            if (manager == null)
            {
                return false;
            }

            var key = string.IsNullOrEmpty(manager.Name) ? DefaultName : manager.Name;
            return UnRegisterManager(key, disposeManager);
        }

        /// <summary>
        /// Отмена регистрации менеджера управления пулом объектов по имени.
        /// </summary>
        /// <param name="managerName">Имя менеджера.</param>
        /// <param name="disposeManager">Уничтожить ли содержимое пула при удалении.</param>
        /// <returns>Возвращает <see langword="true"/>, если менеджер был найден и удалён.</returns>
        public static bool UnRegisterManager(string? managerName, bool disposeManager = false)
        {
            if (string.IsNullOrEmpty(managerName))
            {
                return false;
            }

            lock (_syncRoot)
            {
                if (_poolManagers.TryGetValue(managerName, out var manager))
                {
                    _poolManagers.Remove(managerName);
                    if (disposeManager)
                    {
                        manager.Dispose();
                    }

                    return true;
                }

                return false;
            }
        }

        /// <summary>
        /// Получить зарегистрированный менеджер по имени.
        /// </summary>
        /// <param name="managerName">Имя менеджера.</param>
        /// <returns>Менеджер пула или <see langword="null"/>, если не найден.</returns>
        public static ILotusPoolManager? GetManager(string? managerName = DefaultName)
        {
            if (string.IsNullOrEmpty(managerName))
            {
                return null;
            }

            lock (_syncRoot)
            {
                _poolManagers.TryGetValue(managerName, out var manager);
                return manager;
            }
        }

        /// <summary>
        /// Получить типизированный менеджер по имени.
        /// </summary>
        /// <typeparam name="TPoolObject">Тип объекта пула.</typeparam>
        /// <param name="managerName">Имя менеджера.</param>
        /// <returns>Типизированный менеджер или <see langword="null"/>.</returns>
        public static ILotusPoolManager<TPoolObject>? GetManager<TPoolObject>(string? managerName = DefaultName)
        {
            return GetManager(managerName) as ILotusPoolManager<TPoolObject>;
        }
        #endregion

        #region Pool operations
        /// <summary>
        /// Взять готовый объект из пула по имени менеджера (без boxing при совпадении типа).
        /// </summary>
        /// <typeparam name="TPoolObject">Тип объекта пула.</typeparam>
        /// <param name="managerName">Имя менеджера.</param>
        /// <returns>Объект из пула или <c>default</c>, если менеджер не найден.</returns>
        public static TPoolObject? Take<TPoolObject>(string? managerName = DefaultName)
        {
            var manager = GetManager(managerName);
            if (manager == null)
            {
                return default;
            }

            if (manager is ILotusPoolManager<TPoolObject> typedManager)
            {
                return typedManager.Take();
            }

            return (TPoolObject)manager.TakeObjectFromPool();
        }

        /// <summary>
        /// Освободить объект и положить его обратно в пул по имени менеджера.
        /// </summary>
        /// <typeparam name="TPoolObject">Тип объекта пула.</typeparam>
        /// <param name="managerName">Имя менеджера.</param>
        /// <param name="poolObject">Возвращаемый объект.</param>
        /// <returns>Возвращает <see langword="true"/>, если объект успешно возвращён в пул.</returns>
        public static bool Release<TPoolObject>(string? managerName, TPoolObject poolObject)
        {
            if (poolObject == null)
            {
                return false;
            }

            var manager = GetManager(managerName);
            if (manager == null)
            {
                return false;
            }

            if (manager is ILotusPoolManager<TPoolObject> typedManager)
            {
                return typedManager.Release(poolObject);
            }

            return manager.ReleaseObjectToPool(poolObject);
        }

        /// <summary>
        /// Освободить объект и положить его обратно в пул по умолчанию.
        /// </summary>
        /// <typeparam name="TPoolObject">Тип объекта пула.</typeparam>
        /// <param name="poolObject">Возвращаемый объект.</param>
        /// <returns>Возвращает <see langword="true"/>, если объект успешно возвращён в пул.</returns>
        public static bool Release<TPoolObject>(TPoolObject poolObject)
        {
            return Release(DefaultName, poolObject);
        }
        #endregion
    }
    /**@}*/
}
