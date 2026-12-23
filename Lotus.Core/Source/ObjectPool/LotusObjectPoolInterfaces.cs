using System;

namespace Lotus.Core
{
    /**
     * \defgroup CoreObjectPool Подсистема объектного пула
     * \ingroup Core
     * \brief Объектный пул - порождающий шаблон проектирования, набор инициализированных и готовых к использованию объектов.
     * \details
        Когда системе требуется объект, он не создается, а берется из пула. Когда объект больше не нужен, он не
        уничтожается, а возвращается в пул. Представлена отдельно общая реализация и реализация в контексте использования игровых объектов Unity.

        ## Возможности/особенности
        1. Простая работа с пулом готовых объектов.
        2. Общая и специальная реализация для Unity объектов.

        ## Описание
        Подсистема пула предназначена для более эффективной работы с объектами путем их повторного использования вместо
        создания/уничтожения объектов при необходимости. Подсистема в первую очередь направлена на эффективность и скорость
        работы, а не удобство работы. Объекты, готовые к использованию, хранятся в стеке, работа ведется через основной
        менеджер \ref Lotus.Core.PoolManager. Основными операциями являются: взять объект из пула для его использования
        (метод \ref Lotus.Core.PoolManager.Take) и положить объект, который больше не нужен, в пул (метод \ref Lotus.Core.PoolManager.Release).
        В реализации для Unity объектов, дополнительно, в методах Take - игровой объект активируется, в
        методе Release - игровой объект деактивируется.

        ## Использование
        1. Для обычных объектов реализовать интерфейс \ref Lotus.Core.ILotusPoolObject.
     * @{
     */
    /// <summary>
    /// Интерфейс объекта, поддерживающего жизненный цикл объектного пула.
    /// </summary>
    public interface ILotusPoolObject
    {
        #region Properties
        /// <summary>
        /// Статус, указывающий, что объект управляется пулом и в данный момент выдан потребителю.
        /// </summary>
        bool IsPoolObject { get; }
        #endregion

        #region Main methods
        /// <summary>
        /// Псевдо-конструктор. Вызывается менеджером пула в момент взятия объекта из пула.
        /// </summary>
        void OnPoolTake();

        /// <summary>
        /// Псевдо-деструктор. Вызывается менеджером пула в момент возврата объекта в пул.
        /// </summary>
        void OnPoolRelease();
        #endregion
    }

    /// <summary>
    /// Необобщённый интерфейс менеджера для управления пулом объектов.
    /// </summary>
    public interface ILotusPoolManager : ILotusNameable, IDisposable
    {
        #region Properties
        /// <summary>
        /// Текущая вместимость (общая ёмкость) пула.
        /// </summary>
        int Capacity { get; }

        /// <summary>
        /// Максимально допустимое количество объектов в пуле (0 — без жёсткого ограничения).
        /// </summary>
        int MaxCapacity { get; }

        /// <summary>
        /// Количество свободных объектов, находящихся сейчас в пуле.
        /// </summary>
        int AvailableCount { get; }

        /// <summary>
        /// Количество активных объектов, выданных из пула.
        /// </summary>
        int ActiveCount { get; }
        #endregion

        #region Main methods
        /// <summary>
        /// Предварительно заполнить пул указанным количеством объектов.
        /// </summary>
        /// <param name="count">Количество объектов для предварительного создания.</param>
        void Prewarm(int count);

        /// <summary>
        /// Взять готовый объект из пула (необобщённый вариант).
        /// </summary>
        /// <returns>Объект из пула.</returns>
        object TakeObjectFromPool();

        /// <summary>
        /// Освободить объект и вернуть его обратно в пул (необобщённый вариант).
        /// </summary>
        /// <param name="poolObject">Возвращаемый объект.</param>
        /// <returns>Возвращает <see langword="true"/>, если объект успешно возвращён в пул.</returns>
        bool ReleaseObjectToPool(object poolObject);

        /// <summary>
        /// Очистить пул и уничтожить хранящиеся в нём свободные объекты.
        /// </summary>
        void Clear();
        #endregion
    }

    /// <summary>
    /// Обобщённый интерфейс менеджера для управления пулом объектов без упаковки (boxing).
    /// </summary>
    /// <typeparam name="TPoolObject">Тип объекта пула.</typeparam>
    public interface ILotusPoolManager<TPoolObject> : ILotusPoolManager
    {
        #region Main methods
        /// <summary>
        /// Взять готовый объект из пула.
        /// </summary>
        /// <returns>Экземпляр объекта.</returns>
        TPoolObject Take();

        /// <summary>
        /// Арендовать объект из пула с автоматическим возвратом при выходе из блока <c>using</c>.
        /// </summary>
        /// <param name="instance">Полученный из пула объект.</param>
        /// <returns>Структура-обёртка для автоматического возврата.</returns>
        LotusPooledObject<TPoolObject> Rent(out TPoolObject instance);

        /// <summary>
        /// Освободить объект и положить его обратно в пул.
        /// </summary>
        /// <param name="poolObject">Возвращаемый объект.</param>
        /// <returns>Возвращает <see langword="true"/>, если объект успешно принят пулом.</returns>
        bool Release(TPoolObject poolObject);
        #endregion
    }

    /// <summary>
    /// Обёртка для безопасной аренды объекта из пула через блок <c>using</c>.
    /// </summary>
    /// <typeparam name="TPoolObject">Тип объекта пула.</typeparam>
    public readonly struct LotusPooledObject<TPoolObject> : IDisposable
    {
        #region Fields
        private readonly ILotusPoolManager<TPoolObject>? _manager;
        private readonly TPoolObject _instance;
        #endregion

        #region Properties
        /// <summary>
        /// Арендованный экземпляр объекта.
        /// </summary>
        public TPoolObject Instance => _instance;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует обёртку арендованного объекта.
        /// </summary>
        /// <param name="manager">Менеджер пула.</param>
        /// <param name="instance">Экземпляр объекта.</param>
        public LotusPooledObject(ILotusPoolManager<TPoolObject> manager, TPoolObject instance)
        {
            _manager = manager;
            _instance = instance;
        }
        #endregion

        #region IDisposable
        /// <summary>
        /// Возвращает объект обратно в пул.
        /// </summary>
        public void Dispose()
        {
            if (_manager != null && _instance != null)
            {
                _manager.Release(_instance);
            }
        }
        #endregion
    }
    /**@}*/
}
