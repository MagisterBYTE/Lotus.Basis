using System;
using System.Collections.Generic;

namespace Lotus.Core
{
    /** \addtogroup CoreObjectPool
     * @{ */
    /// <summary>
    /// Базовый потокобезопасный (опционально) менеджер для управления пулом объектов.
    /// </summary>
    /// <typeparam name="TPoolObject">Тип объекта пула.</typeparam>
    public class PoolManagerBase<TPoolObject> : ILotusPoolManager<TPoolObject> where TPoolObject : class
    {
        #region Const
        /// <summary>
        /// Начальная вместимость пула по умолчанию.
        /// </summary>
        public const int DefaultCapacity = 20;
        #endregion

        #region Fields
        /// <summary>
        /// Наименование менеджера.
        /// </summary>
        protected string _name = string.Empty;

        /// <summary>
        /// Текущая расчётная вместимость пула.
        /// </summary>
        protected int _capacity;

        /// <summary>
        /// Максимально допустимое количество объектов (0 — без ограничения).
        /// </summary>
        protected int _maxCapacity;

        /// <summary>
        /// Признак включения синхронизации потоков.
        /// </summary>
        protected readonly bool _isThreadSafe;

        /// <summary>
        /// Объект синхронизации для потокобезопасного режима.
        /// </summary>
        protected readonly object _syncRoot = new();

        /// <summary>
        /// Стек свободных объектов пула.
        /// </summary>
        protected StackArray<TPoolObject> _poolObjects;

        /// <summary>
        /// Набор объектов, выданных из пула.
        /// </summary>
        protected readonly HashSet<TPoolObject> _activeObjects;

        /// <summary>
        /// Фабрика создания объектов пула.
        /// </summary>
        protected Func<TPoolObject>? _constructor;

        /// <summary>
        /// Необязательное действие при окончательном удалении объекта из пула.
        /// </summary>
        protected Action<TPoolObject>? _onDestroyAction;

        /// <summary>
        /// Признак освобождения менеджера.
        /// </summary>
        protected bool _isDisposed;
        #endregion

        #region Properties
        /// <summary>
        /// Наименование менеджера.
        /// </summary>
        public string Name
        {
            get => _name;
            set => _name = value ?? string.Empty;
        }

        /// <summary>
        /// Текущая расчётная вместимость пула.
        /// </summary>
        public int Capacity => _capacity;

        /// <summary>
        /// Максимально допустимое количество объектов (0 — без ограничения).
        /// </summary>
        public int MaxCapacity
        {
            get => _maxCapacity;
            set => _maxCapacity = Math.Max(0, value);
        }

        /// <summary>
        /// Количество свободных объектов в пуле.
        /// </summary>
        public int AvailableCount
        {
            get
            {
                if (_isThreadSafe)
                {
                    lock (_syncRoot)
                    {
                        return _poolObjects.Count;
                    }
                }

                return _poolObjects.Count;
            }
        }

        /// <summary>
        /// Количество объектов, выданных из пула и находящихся в работе.
        /// </summary>
        public int ActiveCount
        {
            get
            {
                if (_isThreadSafe)
                {
                    lock (_syncRoot)
                    {
                        return _activeObjects.Count;
                    }
                }

                return _activeObjects.Count;
            }
        }

        /// <summary>
        /// Фабричный метод для создания новых экземпляров пула.
        /// </summary>
        public Func<TPoolObject>? Constructor
        {
            get => _constructor;
            set => _constructor = value;
        }

        /// <summary>
        /// Необязательное действие при окончательном удалении объекта из пула (например, Dispose или Destroy).
        /// </summary>
        public Action<TPoolObject>? OnDestroyAction
        {
            get => _onDestroyAction;
            set => _onDestroyAction = value;
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public PoolManagerBase()
            : this(DefaultCapacity, null, 0, true)
        {
        }

        /// <summary>
        /// Конструктор с указанием начальной вместимости.
        /// </summary>
        /// <param name="initialCapacity">Начальная вместимость пула.</param>
        /// <param name="isThreadSafe">Включить ли синхронизацию потоков.</param>
        public PoolManagerBase(int initialCapacity, bool isThreadSafe = true)
            : this(initialCapacity, null, 0, isThreadSafe)
        {
        }

        /// <summary>
        /// Конструктор с указанием вместимости, фабрики и лимита.
        /// </summary>
        /// <param name="initialCapacity">Начальная вместимость пула.</param>
        /// <param name="constructor">Фабрика создания объектов.</param>
        /// <param name="maxCapacity">Максимальный лимит объектов (0 — без лимита).</param>
        /// <param name="isThreadSafe">Включить ли синхронизацию потоков.</param>
        public PoolManagerBase(
            int initialCapacity,
            Func<TPoolObject>? constructor,
            int maxCapacity = 0,
            bool isThreadSafe = true)
        {
            _capacity = Math.Max(0, initialCapacity);
            _maxCapacity = Math.Max(0, maxCapacity);
            _isThreadSafe = isThreadSafe;
            _constructor = constructor;

            var stackCap = _capacity > 0 ? _capacity : DefaultCapacity;
            _poolObjects = new StackArray<TPoolObject>(stackCap);
            _activeObjects = new HashSet<TPoolObject>(stackCap);

            if (_constructor != null && _capacity > 0)
            {
                Prewarm(_capacity);
            }
        }
        #endregion

        #region IDisposable
        /// <summary>
        /// Освобождает ресурсы пула и уничтожает свободные объекты.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Освобождает управляемые ресурсы пула.
        /// </summary>
        /// <param name="disposing">Статус освобождения управляемых ресурсов.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (_isDisposed)
            {
                return;
            }

            if (disposing)
            {
                Clear();
            }

            _isDisposed = true;
        }
        #endregion

        #region Interface ILotusPoolManager
        /// <inheritdoc/>
        public void Prewarm(int count)
        {
            if (count <= 0)
            {
                return;
            }

            if (_isThreadSafe)
            {
                lock (_syncRoot)
                {
                    PrewarmInternal(count);
                }
            }
            else
            {
                PrewarmInternal(count);
            }
        }

        /// <inheritdoc/>
        public virtual TPoolObject Take()
        {
            if (_isThreadSafe)
            {
                lock (_syncRoot)
                {
                    return TakeInternal();
                }
            }

            return TakeInternal();
        }

        /// <inheritdoc/>
        public LotusPooledObject<TPoolObject> Rent(out TPoolObject instance)
        {
            instance = Take();
            return new LotusPooledObject<TPoolObject>(this, instance);
        }

        /// <inheritdoc/>
        public virtual bool Release(TPoolObject poolObject)
        {
            if (_isThreadSafe)
            {
                lock (_syncRoot)
                {
                    return ReleaseInternal(poolObject);
                }
            }

            return ReleaseInternal(poolObject);
        }

        /// <inheritdoc/>
        public object TakeObjectFromPool()
        {
            return Take();
        }

        /// <inheritdoc/>
        public bool ReleaseObjectToPool(object poolObject)
        {
            if (poolObject is TPoolObject typed)
            {
                return Release(typed);
            }

            return false;
        }

        /// <inheritdoc/>
        public virtual void Clear()
        {
            if (_isThreadSafe)
            {
                lock (_syncRoot)
                {
                    ClearInternal();
                }
            }
            else
            {
                ClearInternal();
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Сократить количество свободных объектов в стеке до указанного целевого значения.
        /// </summary>
        /// <param name="targetAvailableCount">Сколько свободных объектов оставить в пуле.</param>
        public void TrimExcess(int targetAvailableCount)
        {
            targetAvailableCount = Math.Max(0, targetAvailableCount);
            if (_isThreadSafe)
            {
                lock (_syncRoot)
                {
                    TrimExcessInternal(targetAvailableCount);
                }
            }
            else
            {
                TrimExcessInternal(targetAvailableCount);
            }
        }
        #endregion

        #region Protected methods
        /// <summary>
        /// Создание нового экземпляра объекта.
        /// </summary>
        /// <returns>Новый экземпляр.</returns>
        /// <exception cref="InvalidOperationException">Выбрасывается, если фабрика создания объектов не задана.</exception>
        protected virtual TPoolObject CreateInstance()
        {
            if (_constructor == null)
            {
                throw new InvalidOperationException(
                    $"Pool <{_name}> ({typeof(TPoolObject).Name}) is empty and has no object factory. Code: PoolManagerBase.CreateInstance.MissingConstructor.");
            }

            return _constructor();
        }

        /// <summary>
        /// Вызывается при окончательном удалении объекта (при очистке или сжатии пула).
        /// </summary>
        /// <param name="poolObject">Удаляемый объект.</param>
        protected virtual void DestroyInstance(TPoolObject poolObject)
        {
            _onDestroyAction?.Invoke(poolObject);
            if (poolObject is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }

        /// <summary>
        /// Вызывается перед выдачей объекта потребителю.
        /// </summary>
        /// <param name="poolObject">Выдаваемый объект.</param>
        protected virtual void OnBeforeTake(TPoolObject poolObject)
        {
        }

        /// <summary>
        /// Вызывается при возврате объекта в пул.
        /// </summary>
        /// <param name="poolObject">Возвращаемый объект.</param>
        protected virtual void OnBeforeRelease(TPoolObject poolObject)
        {
        }

        /// <summary>
        /// Внутреннее расширение пула при нехватке свободных объектов.
        /// </summary>
        /// <exception cref="InvalidOperationException">Выбрасывается, если пул достиг максимального лимита объектов.</exception>
        protected virtual void ExpandPoolInternal()
        {
            var totalExisting = _poolObjects.Count + _activeObjects.Count;
            if (_maxCapacity > 0 && totalExisting >= _maxCapacity)
            {
                throw new InvalidOperationException(
                    $"Pool <{_name}> reached the maximum object limit <{_maxCapacity}>. Code: PoolManagerBase.ExpandPoolInternal.MaxCapacityReached.");
            }

            // Удваиваем текущую ёмкость, но не менее 1.
            var growBy = _capacity > 0 ? _capacity : 4;
            if (_maxCapacity > 0 && totalExisting + growBy > _maxCapacity)
            {
                growBy = _maxCapacity - totalExisting;
            }

            _capacity = totalExisting + growBy;

            for (var i = 0; i < growBy; i++)
            {
                var item = CreateInstance();
                _poolObjects.Push(item);
            }
        }

        /// <summary>
        /// Выбрасывает исключение, если менеджер уже освобождён.
        /// </summary>
        /// <exception cref="ObjectDisposedException">Выбрасывается, если менеджер уже освобождён.</exception>
        protected void ThrowIfDisposed()
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(
                    GetType().Name,
                    $"The pool manager <{_name}> is already disposed. Code: PoolManagerBase.ThrowIfDisposed.AlreadyDisposed.");
            }
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Внутреннее предварительное заполнение пула без повторной блокировки.
        /// </summary>
        /// <param name="count">Целевое количество объектов.</param>
        private void PrewarmInternal(int count)
        {
            ThrowIfDisposed();

            var totalExisting = _poolObjects.Count + _activeObjects.Count;
            var targetTotal = Math.Max(totalExisting, count);
            if (_maxCapacity > 0)
            {
                targetTotal = Math.Min(targetTotal, _maxCapacity);
            }

            var toCreate = targetTotal - totalExisting;
            for (var i = 0; i < toCreate; i++)
            {
                var item = CreateInstance();
                _poolObjects.Push(item);
            }

            if (targetTotal > _capacity)
            {
                _capacity = targetTotal;
            }
        }

        /// <summary>
        /// Внутреннее взятие объекта без повторной блокировки.
        /// </summary>
        /// <returns>Объект пула.</returns>
        private TPoolObject TakeInternal()
        {
            ThrowIfDisposed();

            if (_poolObjects.Count == 0)
            {
                ExpandPoolInternal();
            }

            var poolObject = _poolObjects.Pop()!;
            _activeObjects.Add(poolObject);
            OnBeforeTake(poolObject);
            return poolObject;
        }

        /// <summary>
        /// Внутренний возврат объекта без повторной блокировки.
        /// </summary>
        /// <param name="poolObject">Возвращаемый объект.</param>
        /// <returns>true, если объект успешно принят пулом.</returns>
        private bool ReleaseInternal(TPoolObject poolObject)
        {
            if (_isDisposed || poolObject == null)
            {
                return false;
            }

            // Защита от повторного возврата и объектов, не принадлежащих этому пулу.
            if (!_activeObjects.Remove(poolObject))
            {
                return false;
            }

            OnBeforeRelease(poolObject);

            // Если задан MaxCapacity и пул уже переполнен — уничтожаем лишний объект.
            if (_maxCapacity > 0 && (_poolObjects.Count + _activeObjects.Count) >= _maxCapacity)
            {
                DestroyInstance(poolObject);
                return true;
            }

            _poolObjects.Push(poolObject);
            return true;
        }

        /// <summary>
        /// Внутреннее сжатие стека свободных объектов.
        /// </summary>
        /// <param name="targetAvailableCount">Сколько свободных объектов оставить в пуле.</param>
        private void TrimExcessInternal(int targetAvailableCount)
        {
            while (_poolObjects.Count > targetAvailableCount)
            {
                var item = _poolObjects.Pop();
                if (item != null)
                {
                    DestroyInstance(item);
                }
            }
        }

        /// <summary>
        /// Внутренняя очистка пула.
        /// </summary>
        private void ClearInternal()
        {
            while (_poolObjects.Count > 0)
            {
                var item = _poolObjects.Pop();
                if (item != null)
                {
                    DestroyInstance(item);
                }
            }

            _activeObjects.Clear();
        }
        #endregion
    }

    /// <summary>
    /// Менеджер для управления пулом объектов, реализующих интерфейс <see cref="ILotusPoolObject"/>.
    /// </summary>
    /// <typeparam name="TPoolObject">Тип объекта пула.</typeparam>
    public class PoolManager<TPoolObject> : PoolManagerBase<TPoolObject>
        where TPoolObject : class, ILotusPoolObject
    {
        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public PoolManager()
            : base()
        {
        }

        /// <summary>
        /// Конструктор с указанием начальной вместимости.
        /// </summary>
        /// <param name="initialCapacity">Начальная вместимость пула.</param>
        /// <param name="isThreadSafe">Включить ли синхронизацию потоков.</param>
        public PoolManager(int initialCapacity, bool isThreadSafe = true)
            : base(initialCapacity, isThreadSafe)
        {
        }

        /// <summary>
        /// Конструктор с указанием вместимости, фабрики и максимального лимита.
        /// </summary>
        /// <param name="initialCapacity">Начальная вместимость пула.</param>
        /// <param name="constructor">Фабрика создания объектов.</param>
        /// <param name="maxCapacity">Максимальный лимит объектов (0 — без лимита).</param>
        /// <param name="isThreadSafe">Включить ли синхронизацию потоков.</param>
        public PoolManager(
            int initialCapacity,
            Func<TPoolObject>? constructor,
            int maxCapacity = 0,
            bool isThreadSafe = true)
            : base(initialCapacity, constructor, maxCapacity, isThreadSafe)
        {
        }
        #endregion

        #region Protected methods
        /// <inheritdoc/>
        protected override void OnBeforeTake(TPoolObject poolObject)
        {
            poolObject.OnPoolTake();
        }

        /// <inheritdoc/>
        protected override void OnBeforeRelease(TPoolObject poolObject)
        {
            poolObject.OnPoolRelease();
        }
        #endregion
    }
    /**@}*/
}
