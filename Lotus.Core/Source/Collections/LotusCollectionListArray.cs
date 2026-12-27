using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Reflection;

namespace Lotus.Core
{
    /** \addtogroup CoreCollections
	*@{*/
    /// <summary>
    /// Список на основе массива.
    /// </summary>
    /// <remarks>
    /// Среди основных преимуществ использования собственного типа списка можно выделить:
    /// - Обеспечивается более высокая скорость работы за счет отказа проверок границ списка.
    /// - Можно получить доступ непосредственно к родному массиву.
    /// - Также поддерживается сериализации на уровни Unity, с учетом собственного редактора.
    /// - Поддержка уведомлений о смене состояний коллекции.
    /// - Поддержка обобщенного интерфейса IList.
    /// </remarks>
    /// <typeparam name="TItem">Тип элемента списка.</typeparam>
    [Serializable]
    public class ListArray<TItem> : IList<TItem>, IList, ILotusCheckOne<TItem>,
            ILotusCheckAll<TItem>, ILotusVisit<TItem>, INotifyPropertyChanged, INotifyCollectionChanged
    {
        #region Inner types
        /// <summary>
        /// Тип реализующий перечислителя по списку.
        /// </summary>
        public struct ListArrayEnumerator : IEnumerator<TItem>
        {
            #region Fields
            private readonly ListArray<TItem> _list;
            private int _index;
            private TItem? _current;
            #endregion

            #region Properties
            /// <summary>
            /// Текущий элемент.
            /// </summary>
            public readonly TItem Current
            {
                get
                {
                    return _current!;
                }
            }

            /// <summary>
            /// Текущий элемент.
            /// </summary>
            readonly object IEnumerator.Current
            {
                get
                {
                    return _current!;
                }
            }
            #endregion

            #region Constructors
            /// <summary>
            /// Конструктор инициализирует данные перечислителя указанным списком.
            /// </summary>
            /// <param name="list">Список.</param>
            internal ListArrayEnumerator(ListArray<TItem> list)
            {
                _list = list;
                _index = 0;
                _current = default;
            }
            #endregion

            #region Main methods
            /// <summary>
            /// Освобождение управляемых ресурсов.
            /// </summary>
            public readonly void Dispose()
            {
            }

            /// <summary>
            /// Переход к следующему элементу списка.
            /// </summary>
            /// <returns>Возможность перехода к следующему элементу списка.</returns>
            public bool MoveNext()
            {
                if (_index < _list.Count)
                {
                    _current = _list._arrayOfItems[_index];
                    _index++;
                    return true;
                }
                else
                {
                    _index = _list.Count + 1;
                    _current = default;
                    return false;
                }
            }

            /// <summary>
            /// Перестановка позиции на первый элемент списка.
            /// </summary>
            public void Reset()
            {
                _index = 0;
                _current = default;
            }
            #endregion
        }

        /// <summary>
        /// Вспомогательный функтор для сравнения элемента.
        /// </summary>
        internal sealed class FunctorComparer : IComparer<TItem>
        {
            readonly Comparison<TItem> Comparison;

            public FunctorComparer(Comparison<TItem> comparison)
            {
                Comparison = comparison;
            }

            public int Compare(TItem? x, TItem? y)
            {
                return Comparison(x!, y!);
            }
        }
        #endregion

        #region Const
        /// <summary>
        /// Максимальное количество элементов на начальном этапе.
        /// </summary>
        public const int INIT_MAX_COUNT = 8;

        /// <summary>
        /// Статус ссылочного типа элемента коллекции.
        /// </summary>
        public static readonly bool IsNullable = !typeof(TItem).IsValueType || Nullable.GetUnderlyingType(typeof(TItem)) != null;

        /// <summary>
        /// Статус поддержки типом элемента интерфейса <see cref="ILotusIndexable"/>.
        /// </summary>
        public static readonly bool IsIndexable = typeof(TItem).IsSupportInterface<ILotusIndexable>();

        /// <summary>
        /// Статус поддержки типом элемента интерфейса ILotusDuplicate.
        /// </summary>
        public static readonly bool IsDuplicatable = typeof(TItem).IsSupportInterface<ILotusDuplicate<TItem>>();

        /// <summary>
        /// Компаратор поддержки операций сравнения объектов в отношении равенства.
        /// </summary>
        public static readonly EqualityComparer<TItem> EqualityComparerDefault = EqualityComparer<TItem>.Default;

        /// <summary>
        /// Компаратор поддержки операций сравнения объектов при упорядочении.
        /// </summary>
        public static readonly Comparer<TItem> ComparerDefault = Comparer<TItem>.Default;
        #endregion

        #region Static fields
        protected static readonly PropertyChangedEventArgs PropertyArgsCount = new(nameof(Count));
        protected static readonly PropertyChangedEventArgs PropertyArgsIndexer = new("Item[]");
        protected static readonly PropertyChangedEventArgs PropertyArgsIsEmpty = new(nameof(IsEmpty));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsFill = new(nameof(IsFill));
        protected static readonly NotifyCollectionChangedEventArgs CollectionArgsReset = new(NotifyCollectionChangedAction.Reset);
        #endregion

        #region Fields
        // Основные параметры
#if UNITY_2017_1_OR_NEWER
			[UnityEngine.SerializeField]
#endif
        protected internal TItem?[] _arrayOfItems;

#if UNITY_2017_1_OR_NEWER
			[UnityEngine.HideInInspector]
			[UnityEngine.SerializeField]
#endif
        protected internal int _count;

#if UNITY_2017_1_OR_NEWER
			[UnityEngine.HideInInspector]
			[UnityEngine.SerializeField]
#endif
        protected internal int _maxCount;

#if UNITY_2017_1_OR_NEWER
			[UnityEngine.HideInInspector]
			[UnityEngine.SerializeField]
#endif
        protected internal bool _isNotify;
        protected internal bool _isReadOnly;
        protected internal bool _isFixedSize;
        #endregion

        #region Properties
        //
        // ОСНОВНЫЕ ПАРАМЕТРЫ
        //
        /// <summary>
        /// Максимальное количество элементов.
        /// </summary>
        /// <remarks>
        /// Максимальное количество элементов на данном этапе, если текущее количество элементов будет равно максимальному,
        /// то при следующем добавления элемента в коллекцию произойдет перераспределения памяти и максимальное количество
        /// элементов увеличится в двое.
        /// Можно заранее увеличить максимальное количество элементов вызвав метод <see cref="Resize(int)"/>
        /// </remarks>
        public int MaxCount
        {
            get { return _maxCount; }
        }

        /// <summary>
        /// Статус пустой коллекции.
        /// </summary>
        public bool IsEmpty
        {
            get { return _count == 0; }
        }

        /// <summary>
        /// Статус заполненной коллекции.
        /// </summary>
        /// <remarks>
        /// Статус заполненной коллекции означает то на текущий момент текущее количество элементов равно максимальному 
        /// и при следующем добавления элемента в коллекцию произойдет перераспределения памяти и максимальное количество 
        /// элементов увеличится в двое
        /// </remarks>
        public bool IsFill
        {
            get { return _count == _maxCount; }
        }

        /// <summary>
        /// Статус включения уведомлений коллекции о своих изменениях.
        /// </summary>
        public bool IsNotify
        {
            get { return _isNotify; }
            set
            {
                _isNotify = value;
            }
        }

        /// <summary>
        /// Индекс последнего элемента.
        /// </summary>
        public int LastIndex
        {
            get { return _count - 1; }
        }

        /// <summary>
        /// Данные массива для сериализации.
        /// </summary>
        public TItem?[] SerializeItems
        {
            get
            {
                TrimExcess();
                return _arrayOfItems;
            }
            set
            {
                SetData(value!, value.Length);
            }
        }

        //
        // ДОСТУП К ЭЛЕМЕНТАМ
        //
        /// <summary>
        /// Первый элемент.
        /// </summary>
        public TItem? ItemFirst
        {
            get
            {
                if (_count == 0)
                {
                    throw new IndexOutOfRangeException("Collection must contain at least 1 element to access ItemFirst");
                }
                return _arrayOfItems[0];
            }
            set
            {
                if (_count == 0)
                {
                    throw new IndexOutOfRangeException("Collection must contain at least 1 element to set ItemFirst");
                }
                this[0] = value!;
            }
        }

        /// <summary>
        /// Второй элемент.
        /// </summary>
        /// <exception cref="IndexOutOfRangeException">Выбрасывается, если в коллекции меньше 2 элементов.</exception>
        public TItem? ItemSecond
        {
            get
            {
                if (_count < 2)
                {
                    throw new IndexOutOfRangeException("Collection must contain at least 2 elements to access ItemSecond");
                }
                return _arrayOfItems[1];
            }
            set
            {
                if (_count < 2)
                {
                    throw new IndexOutOfRangeException("Collection must contain at least 2 elements to set ItemSecond");
                }
                this[1] = value!;
            }
        }

        /// <summary>
        /// Предпоследний элемент.
        /// </summary>
        /// <exception cref="IndexOutOfRangeException">Выбрасывается, если в коллекции меньше 2 элементов.</exception>
        public TItem? ItemPenultimate
        {
            get
            {
                if (_count < 2)
                {
                    throw new IndexOutOfRangeException("Collection must contain at least 2 elements to access ItemPenultimate");
                }
                return _arrayOfItems[_count - 2];
            }
            set
            {
                if (_count < 2)
                {
                    throw new IndexOutOfRangeException("Collection must contain at least 2 elements to set ItemPenultimate");
                }
                this[_count - 2] = value!;
            }
        }

        /// <summary>
        /// Последний элемент.
        /// </summary>
        public TItem? ItemLast
        {
            get
            {
                if (_count == 0)
                {
                    throw new IndexOutOfRangeException("Collection must contain at least 1 element to access ItemLast");
                }
                return _arrayOfItems[_count - 1];
            }
            set
            {
                if (_count == 0)
                {
                    throw new IndexOutOfRangeException("Collection must contain at least 1 element to set ItemLast");
                }
                this[_count - 1] = value!;
            }
        }
        #endregion

        #region Properties IList
        /// <summary>
        /// Количество элементов.
        /// </summary>
        public int Count
        {
            get { return _count; }
        }

        /// <summary>
        /// Статус коллекции только для чтения.
        /// </summary>
        /// <remarks>
        /// Информационный признак (например, скопированный из источника данных), методы изменения списка его не проверяют.
        /// </remarks>
        public bool IsReadOnly
        {
            get { return _isReadOnly; }
            set { _isReadOnly = value; }
        }

        /// <summary>
        /// Статус фиксированной коллекции.
        /// </summary>
        /// <remarks>
        /// Информационный признак (например, скопированный из источника данных), методы изменения списка его не проверяют.
        /// </remarks>
        public bool IsFixedSize
        {
            get
            {
                return _isFixedSize;
            }
            set
            {
                _isFixedSize = value;
            }
        }

        /// <summary>
        /// Статус синхронизации коллекции.
        /// </summary>
        public bool IsSynchronized
        {
            get { return _arrayOfItems.IsSynchronized; }
        }

        /// <summary>
        /// Объект синхронизации.
        /// </summary>
        public object SyncRoot
        {
            get { return _arrayOfItems.SyncRoot; }
        }

        /// <summary>
        /// Индексация списка.
        /// </summary>
        /// <param name="index">Индекс элемента.</param>
        /// <returns>Элемент.</returns>
        object? IList.this[int index]
        {
            get
            {
                return _arrayOfItems[index];
            }
            set
            {
                this[index] = ConvertItem(value)!;
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует данные списка предустановленными данными.
        /// </summary>
        public ListArray()
            : this(INIT_MAX_COUNT)
        {
        }

        /// <summary>
        /// Конструктор инициализирует данные списка указанными данными.
        /// </summary>
        /// <param name="capacity">Начальная максимальная емкость списка.</param>
        public ListArray(int capacity)
        {
            if (capacity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), capacity, "Capacity cannot be negative.");
            }

            _maxCount = capacity > INIT_MAX_COUNT ? capacity : INIT_MAX_COUNT;
            _count = 0;
            _arrayOfItems = new TItem[_maxCount];
        }

        /// <summary>
        /// Конструктор инициализирует данные списка указанными данными.
        /// </summary>
        /// <param name="items">Список элементов.</param>
        public ListArray(IList<TItem?> items)
        {
            if (items != null && items.Count > 0)
            {
                _maxCount = items.Count;
                _count = items.Count;
                _arrayOfItems = new TItem[_maxCount];

                for (var i = 0; i < items.Count; i++)
                {
                    _arrayOfItems[i] = items[i];
                }
            }
            else
            {
                _maxCount = INIT_MAX_COUNT;
                _count = 0;
                _arrayOfItems = new TItem[_maxCount];
            }
        }
        #endregion

        #region Indexer
        /// <summary>
        /// Индексация списка.
        /// </summary>
        /// <param name="index">Индекс элемента.</param>
        /// <returns>Элемент.</returns>
        public TItem this[int index]
        {
            get { return _arrayOfItems[index]!; }
            set
            {
                if (_isNotify)
                {
                    var originalItem = _arrayOfItems[index];
                    _arrayOfItems[index] = value;

                    NotifyPropertyChanged(PropertyArgsIndexer);
                    NotifyCollectionChanged(NotifyCollectionChangedAction.Replace, originalItem, value, index);
                }
                else
                {
                    _arrayOfItems[index] = value;
                }
            }
        }
        #endregion

        #region IEnumerable methods
        /// <summary>
        /// Получение перечислителя.
        /// </summary>
        /// <returns>Перечислитель.</returns>
        public ListArrayEnumerator GetEnumerator()
        {
            EnsureContiguous();
            return new ListArrayEnumerator(this);
        }

        /// <summary>
        /// Получение перечислителя.
        /// </summary>
        /// <returns>Перечислитель.</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// Получение перечислителя.
        /// </summary>
        /// <returns>Перечислитель.</returns>
        IEnumerator<TItem> IEnumerable<TItem>.GetEnumerator()
        {
            return GetEnumerator();
        }
        #endregion

        #region IList methods
        /// <summary>
        /// Добавление элемента.
        /// </summary>
        /// <param name="value">Элемент.</param>
        /// <returns>Количество элементов.</returns>
        public int Add(object? value)
        {
            Add(ConvertItem(value));
            return _count - 1;
        }

        /// <summary>
        /// Проверка на наличие элемента в списке.
        /// </summary>
        /// <param name="value">Элемент.</param>
        /// <returns>Статус наличия элемента в списке.</returns>
        public bool Contains(object? value)
        {
            return Array.IndexOf(_arrayOfItems, value, 0, _count) > -1;
        }

        /// <summary>
        /// Получение индекса элемента в списке.
        /// </summary>
        /// <param name="value">Элемент.</param>
        /// <returns>Индекс элемента в списке.</returns>
        public int IndexOf(object? value)
        {
            return Array.IndexOf(_arrayOfItems, value, 0, _count);
        }

        /// <summary>
        /// Вставка элемента в указанную позицию.
        /// </summary>
        /// <param name="index">Позиция вставки.</param>
        /// <param name="value">Элемент.</param>
        public void Insert(int index, object? value)
        {
            Insert(index, ConvertItem(value));
        }

        /// <summary>
        /// Удаление элемента.
        /// </summary>
        /// <param name="value">Элемент.</param>
        public void Remove(object? value)
        {
            if (value is TItem || (value == null && IsNullable))
            {
                Remove(ConvertItem(value));
            }
        }

        /// <summary>
        /// Преобразование объекта к типу элемента списка.
        /// </summary>
        /// <param name="value">Объект.</param>
        /// <returns>Элемент.</returns>
        private static TItem? ConvertItem(object? value)
        {
            if (value is TItem item)
            {
                return item;
            }

            if (value == null)
            {
                return IsNullable ? default : throw new ArgumentNullException(nameof(value));
            }

            throw new ArgumentException($"Value of type {value.GetType()} cannot be used as {typeof(TItem)}.", nameof(value));
        }

        /// <summary>
        /// Копирование элементов в указанный массив.
        /// </summary>
        /// <param name="array">Целевой массив.</param>
        /// <param name="index">Индекс с которого начинается копирование.</param>
        public void CopyTo(Array array, int index)
        {
            EnsureContiguous();
            Array.Copy(_arrayOfItems, 0, array, index, _count);
        }
        #endregion

        #region IList<TItem> methods
        /// <summary>
        /// Добавление элемента.
        /// </summary>
        /// <param name="item">Элемент.</param>
        public void Add(TItem? item)
        {
            Add(in item);
        }

        /// <summary>
        /// Проверка на наличие элемента в списке.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <returns>Статус наличия элемента в списке.</returns>
        public bool Contains(TItem? item)
        {
            return Contains(in item);
        }

        /// <summary>
        /// Получение индекса элемента в списке.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <returns>Индекс элемента в списке.</returns>
        public int IndexOf(TItem? item)
        {
            return Array.IndexOf(_arrayOfItems, item, 0, _count);
        }

        /// <summary>
        /// Вставка элемента в указанную позицию.
        /// </summary>
        /// <param name="index">Позиция вставки.</param>
        /// <param name="item">Элемент.</param>
        public void Insert(int index, TItem? item)
        {
            Insert(index, in item);
        }

        /// <summary>
        /// Удаление элемента.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <returns>Статус успешности удаления.</returns>
        public bool Remove(TItem? item)
        {
            return Remove(in item);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Установка элемента списка по индексу с автоматическим увеличением размера при необходимости.
        /// </summary>
        /// <param name="index">Индекс элемента списка.</param>
        /// <param name="element">Элемент списка.</param>
        public void SetAt(int index, in TItem element)
        {
            if (index >= _count)
            {
                Add(element);
            }
            else
            {
                this[index] = element;
            }
        }

        /// <summary>
        /// Получение элемента списка по индексу.
        /// </summary>
        /// <remarks>
        /// В случае если индекс выходит за границы списка, то возвращается последний элемент.
        /// </remarks>
        /// <param name="index">Индекс элемента списка.</param>
        /// <returns>Элемент.</returns>
        public TItem? GetAt(int index)
        {
            if (index >= _count)
            {
                if (_count == 0)
                {
                    // Создаем объект по умолчанию
                    var item = Activator.CreateInstance<TItem>();
                    Add(in item);
                    return _arrayOfItems[0];
                }
                else
                {
                    return _arrayOfItems[LastIndex];
                }
            }
            else
            {
                return _arrayOfItems[index];
            }
        }

        /// <summary>
        /// Резервирование места на определённое количество элементов с учетом существующих.
        /// </summary>
        /// <param name="count">Количество элементов.</param>
        public void Reserve(int count)
        {
            if (count <= 0) return;

            var oldMaxCount = _maxCount;
            EnsureCapacity(checked(_count + count));
            NotifyStateChanged(_count, oldMaxCount);
        }

        /// <summary>
        /// Обеспечение емкости не меньше указанной.
        /// </summary>
        /// <param name="capacity">Требуемая емкость.</param>
        private protected void EnsureCapacity(int capacity)
        {
            if (capacity <= _maxCount) return;

            // Емкость может быть нулевой, например после TrimExcess пустого списка
            var newMaxCount = _maxCount > 0 ? _maxCount : INIT_MAX_COUNT;
            while (newMaxCount < capacity)
            {
                newMaxCount = newMaxCount > int.MaxValue / 2 ? capacity : newMaxCount * 2;
            }

            SetCapacity(newMaxCount);
        }

        /// <summary>
        /// Перераспределение массива с сохранением элементов.
        /// </summary>
        /// <param name="capacity">Новая емкость, не меньше количества элементов.</param>
        private void SetCapacity(int capacity)
        {
            EnsureContiguous();

            var items = new TItem[capacity];
            Array.Copy(_arrayOfItems, items, _count);
            _arrayOfItems = items;
            _maxCount = capacity;
        }

        /// <summary>
        /// Размещение элементов в массиве подряд, начиная с нулевого индекса.
        /// </summary>
        /// <remarks>
        /// Элементы списка всегда расположены подряд, метод переопределяют коллекции на основе кольцевого буфера.
        /// </remarks>
        protected virtual void EnsureContiguous()
        {
        }

        /// <summary>
        /// Размещение элементов кольцевого буфера подряд, начиная с нулевого индекса.
        /// </summary>
        /// <param name="start">Индекс первого элемента буфера.</param>
        private protected void LinearizeRing(int start)
        {
            var items = new TItem[_maxCount];
            var endCount = Math.Min(_count, _maxCount - start);
            Array.Copy(_arrayOfItems, start, items, 0, endCount);
            Array.Copy(_arrayOfItems, 0, items, endCount, _count - endCount);
            _arrayOfItems = items;
        }

        /// <summary>
        /// Очистка элементов кольцевого буфера.
        /// </summary>
        /// <param name="start">Индекс первого элемента буфера.</param>
        private protected void ClearRing(int start)
        {
            var endCount = Math.Min(_count, _maxCount - start);
            Array.Clear(_arrayOfItems, start, endCount);
            Array.Clear(_arrayOfItems, 0, _count - endCount);
            _count = 0;
        }

        /// <summary>
        /// Изменение максимального количества элементов которая может вместить коллекция.
        /// </summary>
        /// <param name="newMaxCount">Новое максимальное количество элементов.</param>
        public void Resize(int newMaxCount)
        {
            if (newMaxCount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(newMaxCount), newMaxCount, "Capacity cannot be negative.");
            }

            var oldCount = _count;
            var oldMaxCount = _maxCount;

            // Элементы, которые не помещаются в новый размер, удаляются
            EnsureContiguous();
            _count = Math.Min(_count, newMaxCount);
            SetCapacity(newMaxCount);

            if (_count != oldCount)
            {
                NotifyReset(oldCount, oldMaxCount);
            }
            else
            {
                NotifyStateChanged(oldCount, oldMaxCount);
            }
        }

        /// <summary>
        /// Определение емкости, равную фактическому числу элементов в списке, если это число меньше порогового значения.
        /// </summary>
        public void TrimExcess()
        {
            if (_count == _maxCount)
            {
                return;
            }

            var oldMaxCount = _maxCount;
            SetCapacity(_count);
            NotifyStateChanged(_count, oldMaxCount);
        }

        /// <summary>
        /// Копирование элементов в указанный массив.
        /// </summary>
        /// <param name="array">Целевой массив.</param>
        /// <param name="arrayIndex">Позиция начала копирования.</param>
        public void CopyTo(TItem[] array, int arrayIndex)
        {
            EnsureContiguous();
            Array.Copy(_arrayOfItems, 0, array, arrayIndex, _count);
        }

        /// <summary>
        /// Установка данных на прямую.
        /// </summary>
        /// <param name="data">Данные.</param>
        /// <param name="count">Количество данных.</param>
        public void SetData(TItem[] data, int count)
        {
            _arrayOfItems = data;
            _count = count >= 0 ? count : 0;
            _maxCount = _arrayOfItems.Length;
        }

        /// <summary>
        /// Получение непосредственно данных.
        /// </summary>
        /// <returns>Данные.</returns>
        public TItem?[] GetData()
        {
            return _arrayOfItems;
        }

#if !UNITY_2017_1_OR_NEWER || UNITY_2021_2_OR_NEWER
        /// <summary>
        /// Получение элементов списка для чтения без копирования.
        /// </summary>
        /// <remarks>
        /// После изменения емкости или состава списка полученные данные использовать нельзя.
        /// </remarks>
        /// <returns>Элементы списка.</returns>
        public ReadOnlySpan<TItem> AsReadOnlySpan()
        {
            EnsureContiguous();
            return new ReadOnlySpan<TItem>(_arrayOfItems!, 0, _count);
        }

        /// <summary>
        /// Получение элементов списка для чтения и записи без копирования.
        /// </summary>
        /// <remarks>
        /// Запись выполняется без уведомлений.
        /// После изменения емкости или состава списка полученные данные использовать нельзя.
        /// </remarks>
        /// <returns>Элементы списка.</returns>
        public Span<TItem> AsSpan()
        {
            EnsureContiguous();
            return new Span<TItem>(_arrayOfItems!, 0, _count);
        }

        /// <summary>
        /// Получение области памяти с элементами списка без копирования.
        /// </summary>
        /// <remarks>
        /// Запись выполняется без уведомлений.
        /// После изменения емкости или состава списка полученные данные использовать нельзя.
        /// </remarks>
        /// <returns>Область памяти с элементами списка.</returns>
        public Memory<TItem> AsMemory()
        {
            EnsureContiguous();
            return new Memory<TItem>(_arrayOfItems!, 0, _count);
        }
#endif

        /// <summary>
        /// Установка индекса для элементов.
        /// </summary>
        /// <remarks>
        /// Индексы присваиваются согласно порядковому номеру элемента.
        /// </remarks>
        public void SetIndexElement()
        {
            if (IsIndexable)
            {
                for (var i = 0; i < _count; i++)
                {
                    ((ILotusIndexable)_arrayOfItems[i]!).Index = i;
                }
            }
        }

        /// <summary>
        /// Вспомогательный метод для нотификации о переустановке коллекции.
        /// </summary>
        public void NotifyCollectionReset()
        {
            PropertyChanged?.Invoke(this, PropertyArgsCount);
            PropertyChanged?.Invoke(this, PropertyArgsIndexer);
            CollectionChanged?.Invoke(this, CollectionArgsReset);
        }

        /// <summary>
        /// Вспомогательный метод для нотификации об очистки коллекции.
        /// </summary>
        public void NotifyCollectionClear()
        {
            NotifyCollectionReset();
        }

        /// <summary>
        /// Уведомление об изменении количества элементов и зависящих от него свойств.
        /// </summary>
        /// <param name="oldCount">Прежнее количество элементов.</param>
        /// <param name="oldMaxCount">Прежнее максимальное количество элементов.</param>
        private void NotifyCountChanged(int oldCount, int oldMaxCount)
        {
            if (!_isNotify) return;

            PropertyChanged?.Invoke(this, PropertyArgsCount);
            PropertyChanged?.Invoke(this, PropertyArgsIndexer);
            NotifyStateChanged(oldCount, oldMaxCount);
        }

        /// <summary>
        /// Уведомление об изменении свойств <see cref="IsEmpty"/> и <see cref="IsFill"/>, если их значение изменилось.
        /// </summary>
        /// <param name="oldCount">Прежнее количество элементов.</param>
        /// <param name="oldMaxCount">Прежнее максимальное количество элементов.</param>
        private void NotifyStateChanged(int oldCount, int oldMaxCount)
        {
            if (!_isNotify) return;

            var isEmptyChanged = (oldCount == 0) != IsEmpty;
            var isFillChanged = (oldCount == oldMaxCount) != IsFill;

            if (isEmptyChanged)
            {
                PropertyChanged?.Invoke(this, PropertyArgsIsEmpty);
            }

            if (isFillChanged)
            {
                PropertyChanged?.Invoke(this, PropertyArgsIsFill);
            }
        }

        /// <summary>
        /// Уведомление о переустановке коллекции с изменением количества элементов.
        /// </summary>
        /// <param name="oldCount">Прежнее количество элементов.</param>
        /// <param name="oldMaxCount">Прежнее максимальное количество элементов.</param>
        private void NotifyReset(int oldCount, int oldMaxCount)
        {
            if (!_isNotify) return;

            NotifyCountChanged(oldCount, oldMaxCount);
            CollectionChanged?.Invoke(this, CollectionArgsReset);
        }
        #endregion

        #region Add methods
        /// <summary>
        /// Добавление элемента.
        /// </summary>
        /// <param name="item">Элемент.</param>
        public void Add(in TItem? item)
        {
            var oldMaxCount = _maxCount;
            EnsureCapacity(_count + 1);

            _arrayOfItems[_count] = item;
            _count++;

            if (_isNotify)
            {
                NotifyCountChanged(_count - 1, oldMaxCount);
                NotifyCollectionChanged(NotifyCollectionChangedAction.Add, item, _count - 1);
            }
        }

        /// <summary>
        /// Дублирование последнего элемента и его добавление.
        /// </summary>
        /// <exception cref="NotSupportedException">Выбрасывается, если ссылочный тип элемента не поддерживает копирование.</exception>
        public void AddDuplicateLastItem()
        {
            if (_count == 0)
            {
                return;
            }

            var last = _arrayOfItems[LastIndex];
            TItem? item;
            if (last == null)
            {
                item = default;
            }
            else if (last is ILotusDuplicate<TItem> duplicatable)
            {
                item = duplicatable.Duplicate();
            }
            else if (last is ICloneable cloneable)
            {
                item = (TItem)cloneable.Clone();
            }
            else if (typeof(TItem).IsValueType)
            {
                item = last;
            }
            else
            {
                throw new NotSupportedException(
                    $"Type {last.GetType()} must implement {nameof(ILotusDuplicate<TItem>)} or {nameof(ICloneable)} to be duplicated.");
            }

            Add(in item);
        }

        /// <summary>
        /// Добавление элементов.
        /// </summary>
        /// <param name="items">Элементы.</param>
        public void AddItems(params TItem[] items)
        {
            var oldCount = _count;
            var oldMaxCount = _maxCount;
            var count = items.Length;

            EnsureCapacity(checked(_count + count));
            Array.Copy(items, 0, _arrayOfItems, _count, count);
            _count += count;

            if (_isNotify && count > 0)
            {
                NotifyCountChanged(oldCount, oldMaxCount);
                for (var i = 0; i < count; i++)
                {
                    NotifyCollectionChanged(NotifyCollectionChangedAction.Add, items[i], oldCount + i);
                }
            }
        }

        /// <summary>
        /// Добавление элементов.
        /// </summary>
        /// <param name="items">Элементы.</param>
        public void AddItems(IList<TItem> items)
        {
            var oldCount = _count;
            var oldMaxCount = _maxCount;

            // Количество сохраняем заранее, так как может быть передан сам список
            var count = items.Count;

            EnsureCapacity(checked(_count + count));
            for (var i = 0; i < count; i++)
            {
                _arrayOfItems[oldCount + i] = items[i];
            }
            _count += count;

            if (_isNotify && count > 0)
            {
                NotifyCountChanged(oldCount, oldMaxCount);
                for (var i = 0; i < count; i++)
                {
                    NotifyCollectionChanged(NotifyCollectionChangedAction.Add, items[i], oldCount + i);
                }
            }
        }
        #endregion

        #region Insert methods
        /// <summary>
        /// Вставка элемента в указанную позицию.
        /// </summary>
        /// <param name="index">Позиция вставки.</param>
        /// <param name="item">Элемент.</param>
        public void Insert(int index, in TItem? item)
        {
            if (index >= _count)
            {
                Add(item);
                return;
            }

            var oldMaxCount = _maxCount;
            EnsureCapacity(_count + 1);

            Array.Copy(_arrayOfItems, index, _arrayOfItems, index + 1, _count - index);
            _arrayOfItems[index] = item;
            _count++;

            if (_isNotify)
            {
                NotifyCountChanged(_count - 1, oldMaxCount);
                NotifyCollectionChanged(NotifyCollectionChangedAction.Add, item, index);
            }
        }

        /// <summary>
        /// Вставка элемента после указанного элемента.
        /// </summary>
        /// <param name="original">Элемент после которого будет произведена вставка.</param>
        /// <param name="item">Элемент.</param>
        /// <exception cref="ArgumentException">Выбрасывается, если исходный элемент не найден.</exception>
        public void InsertAfter(in TItem original, in TItem item)
        {
            var index = IndexOf(in original);
            if (index == -1)
            {
                throw new ArgumentException("The original element is not in the collection.", nameof(original));
            }

            Insert(index + 1, item);
        }

        /// <summary>
        /// Вставка элемента перед указанным элементом.
        /// </summary>
        /// <param name="original">Элемент перед которым будет произведена вставка.</param>
        /// <param name="item">Элемент.</param>
        /// <exception cref="ArgumentException">Выбрасывается, если исходный элемент не найден.</exception>
        public void InsertBefore(in TItem original, in TItem item)
        {
            var index = IndexOf(in original);
            if (index == -1)
            {
                throw new ArgumentException("The original element is not in the collection.", nameof(original));
            }

            Insert(index, item);
        }

        /// <summary>
        /// Вставка элементов в указанную позицию.
        /// </summary>
        /// <param name="index">Позиция вставки.</param>
        /// <param name="items">Элементы.</param>
        public void InsertItems(int index, params TItem[] items)
        {
            if (index >= _count)
            {
                AddItems(items);
                return;
            }

            var oldCount = _count;
            var oldMaxCount = _maxCount;
            var count = items.Length;

            EnsureCapacity(checked(_count + count));
            Array.Copy(_arrayOfItems, index, _arrayOfItems, index + count, _count - index);
            Array.Copy(items, 0, _arrayOfItems, index, count);
            _count += count;

            if (_isNotify && count > 0)
            {
                NotifyCountChanged(oldCount, oldMaxCount);
                for (var i = 0; i < count; i++)
                {
                    NotifyCollectionChanged(NotifyCollectionChangedAction.Add, items[i], index + i);
                }
            }
        }

        /// <summary>
        /// Вставка элементов в указанную позицию.
        /// </summary>
        /// <param name="index">Позиция вставки.</param>
        /// <param name="items">Элементы.</param>
        public void InsertItems(int index, IList<TItem> items)
        {
            if (index >= _count)
            {
                AddItems(items);
                return;
            }

            var count = items.Count;
            if (ReferenceEquals(items, this))
            {
                // Сдвиг элементов изменил бы источник, поэтому вставляем копию
                var copy = new TItem[count];
                CopyTo(copy, 0);
                InsertItems(index, copy);
                return;
            }

            var oldCount = _count;
            var oldMaxCount = _maxCount;

            EnsureCapacity(checked(_count + count));
            Array.Copy(_arrayOfItems, index, _arrayOfItems, index + count, _count - index);
            for (var i = 0; i < count; i++)
            {
                _arrayOfItems[index + i] = items[i];
            }
            _count += count;

            if (_isNotify && count > 0)
            {
                NotifyCountChanged(oldCount, oldMaxCount);
                for (var i = 0; i < count; i++)
                {
                    NotifyCollectionChanged(NotifyCollectionChangedAction.Add, items[i], index + i);
                }
            }
        }
        #endregion

        #region Remove methods
        /// <summary>
        /// Удаление элемента.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <returns>Статус успешности удаления.</returns>
        public bool Remove(in TItem? item)
        {
            var index = IndexOf(in item);
            if (index == -1)
            {
                return false;
            }

            RemoveAt(index);
            return true;
        }

        /// <summary>
        /// Удаление элементов.
        /// </summary>
        /// <param name="items">Элементы.</param>
        /// <returns>Количество удаленных элементов.</returns>
        public int RemoveItems(params TItem[] items)
        {
            return RemoveItems(new HashSet<TItem?>(items));
        }

        /// <summary>
        /// Удаление элементов.
        /// </summary>
        /// <param name="items">Элементы.</param>
        /// <returns>Количество удаленных элементов.</returns>
        public int RemoveItems(IList<TItem> items)
        {
            return RemoveItems(new HashSet<TItem?>(items));
        }

        /// <summary>
        /// Удаление элементов, входящих в указанное множество.
        /// </summary>
        /// <param name="itemsToRemove">Множество удаляемых элементов.</param>
        /// <returns>Количество удаленных элементов.</returns>
        private int RemoveItems(HashSet<TItem?> itemsToRemove)
        {
            var oldCount = _count;
            var writeIndex = 0;

            // Индекс удаления указывается с учетом уже удаленных элементов
            var removed = _isNotify ? new List<KeyValuePair<int, TItem?>>() : null;

            for (var readIndex = 0; readIndex < _count; readIndex++)
            {
                var item = _arrayOfItems[readIndex];
                if (itemsToRemove.Contains(item))
                {
                    removed?.Add(new KeyValuePair<int, TItem?>(writeIndex, item));
                }
                else
                {
                    _arrayOfItems[writeIndex] = item;
                    writeIndex++;
                }
            }

            var count = oldCount - writeIndex;
            if (count == 0)
            {
                return 0;
            }

            Array.Clear(_arrayOfItems, writeIndex, count);
            _count = writeIndex;

            if (removed != null)
            {
                NotifyCountChanged(oldCount, _maxCount);
                foreach (var pair in removed)
                {
                    NotifyCollectionChanged(NotifyCollectionChangedAction.Remove, pair.Value, pair.Key);
                }
            }

            return count;
        }

        /// <summary>
        /// Удаление элементов с указанного индекса и до конца коллекции.
        /// </summary>
        /// <param name="index">Индекс начала удаления элементов.</param>
        public void RemoveItemsEnd(int index)
        {
            var count = _count - index;
            RemoveRange(index, count);
        }

        /// <summary>
        /// Удаление элементов с определенного диапазона.
        /// </summary>
        /// <param name="index">Индекс начала удаления элементов.</param>
        /// <param name="count">Количество удаляемых элементов.</param>
        public void RemoveRange(int index, int count)
        {
            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "Index cannot be negative.");
            }

            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "Count cannot be negative.");
            }

            if (_count - index < count)
            {
                throw new ArgumentException($"The index {index} + count {count} is greater than the number of elements {_count}.", nameof(count));
            }

            if (count == 0)
            {
                return;
            }

            var oldCount = _count;
            _count -= count;

            if (index < _count)
            {
                Array.Copy(_arrayOfItems, index + count, _arrayOfItems, index, _count - index);
            }

            Array.Clear(_arrayOfItems, _count, count);
            NotifyReset(oldCount, _maxCount);
        }

        /// <summary>
        /// Удаление элемента.
        /// </summary>
        /// <param name="index">Индекс удаляемого элемента.</param>
        public void RemoveAt(int index)
        {
            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "Index cannot be negative.");
            }

            if (index > LastIndex)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, $"Index {index} is greater than the number of elements {_count}.");
            }

            var item = _arrayOfItems[index];

            _count--;
            Array.Copy(_arrayOfItems, index + 1, _arrayOfItems, index, _count - index);
            _arrayOfItems[_count] = default;

            if (_isNotify)
            {
                NotifyCountChanged(_count + 1, _maxCount);
                NotifyCollectionChanged(NotifyCollectionChangedAction.Remove, item, index);
            }
        }

        /// <summary>
        /// Удаление первого элемента.
        /// </summary>
        public void RemoveFirst()
        {
            if (_count > 0)
            {
                RemoveAt(0);
            }
        }

        /// <summary>
        /// Удаление последнего элемента.
        /// </summary>
        public void RemoveLast()
        {
            if (_count > 0)
            {
                RemoveAt(_count - 1);
            }
        }

        /// <summary>
        /// Удаление дубликатов элементов.
        /// </summary>
        /// <returns>Количество дубликатов элементов.</returns>
        public int RemoveDuplicates()
        {
            var seen = new HashSet<TItem?>();
            var oldCount = _count;
            var writeIndex = 0;
            for (var i = 0; i < _count; i++)
            {
                var item = _arrayOfItems[i];
                if (seen.Add(item))
                {
                    _arrayOfItems[writeIndex] = item;
                    writeIndex++;
                }
            }

            var count = oldCount - writeIndex;
            if (count > 0)
            {
                Array.Clear(_arrayOfItems, writeIndex, count);
                _count = writeIndex;
                NotifyReset(oldCount, _maxCount);
            }

            return count;
        }

        /// <summary>
        /// Удаление всех элементов, удовлетворяющих условиям указанного предиката.
        /// </summary>
        /// <param name="match">Предикат.</param>
        /// <returns>Количество удаленных элементов.</returns>
        public int RemoveAll(Predicate<TItem?> match)
        {
            var freeIndex = 0;   // the first free slot in items array

            // Find the first item which needs to be removed.
            while (freeIndex < _count && !match(_arrayOfItems[freeIndex])) freeIndex++;
            if (freeIndex >= _count) return 0;

            var current = freeIndex + 1;
            while (current < _count)
            {
                // Find the first item which needs to be kept.
                while (current < _count && match(_arrayOfItems[current])) current++;

                if (current < _count)
                {
                    // copy item to the free slot.
                    _arrayOfItems[freeIndex++] = _arrayOfItems[current++];
                }
            }

            Array.Clear(_arrayOfItems, freeIndex, _count - freeIndex);
            var result = _count - freeIndex;
            _count = freeIndex;

            if (_isNotify)
            {
                NotifyCollectionReset();
            }

            return result;
        }

        /// <summary>
        /// Обрезать список сначала до указанного элемента.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <param name="included">Включать указанный элемент в удаление.</param>
        /// <returns>Количество удаленных элементов, -1 если элемент не найден.</returns>
        public int TrimStart(in TItem item, bool included = true)
        {
            var index = IndexOf(in item);
            if (index == -1)
            {
                return -1;
            }

            return TrimRange(0, included ? index + 1 : index);
        }

        /// <summary>
        /// Обрезать список с конца до указанного элемента.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <param name="included">Включать указанный элемент в удаление.</param>
        /// <returns>Количество удаленных элементов, -1 если элемент не найден.</returns>
        public int TrimEnd(in TItem item, bool included = true)
        {
            var index = LastIndexOf(in item);
            if (index == -1)
            {
                return -1;
            }

            var start = included ? index : index + 1;
            return TrimRange(start, _count - start);
        }

        /// <summary>
        /// Удаление диапазона элементов при обрезке списка.
        /// </summary>
        /// <param name="index">Индекс начала удаления элементов.</param>
        /// <param name="count">Количество удаляемых элементов, может быть равно нулю.</param>
        /// <returns>Количество удаленных элементов.</returns>
        private int TrimRange(int index, int count)
        {
            if (count == 1)
            {
                RemoveAt(index);
            }
            else if (count > 1)
            {
                RemoveRange(index, count);
            }

            return count;
        }

        /// <summary>
        /// Очистка списка.
        /// </summary>
        public void Clear()
        {
            var oldCount = _count;
            Array.Clear(_arrayOfItems, 0, _count);
            _count = 0;
            NotifyReset(oldCount, _maxCount);
        }
        #endregion

        #region Sets methods 
        /// <summary>
        /// Присвоение новых элементов списку.
        /// </summary>
        /// <param name="items">Элементы.</param>
        public void AssignItems(params TItem[] items)
        {
            var oldCount = _count;
            var oldMaxCount = _maxCount;
            var count = items.Length;

            EnsureCapacity(count);
            Array.Copy(items, 0, _arrayOfItems, 0, count);
            if (count < oldCount)
            {
                // Освобождаем ссылки на прежние элементы
                Array.Clear(_arrayOfItems, count, oldCount - count);
            }
            _count = count;

            NotifyReset(oldCount, oldMaxCount);
        }

        /// <summary>
        /// Присвоение новых элементов списку.
        /// </summary>
        /// <param name="items">Элементы.</param>
        public void AssignItems(IList<TItem> items)
        {
            var oldCount = _count;
            var oldMaxCount = _maxCount;
            var count = items.Count;

            EnsureCapacity(count);
            for (var i = 0; i < count; i++)
            {
                _arrayOfItems[i] = items[i];
            }
            if (count < oldCount)
            {
                // Освобождаем ссылки на прежние элементы
                Array.Clear(_arrayOfItems, count, oldCount - count);
            }
            _count = count;

            NotifyReset(oldCount, oldMaxCount);
        }

        /// <summary>
        /// Объединение элементов и существующих элементов списка.
        /// </summary>
        /// <remarks>
        /// Под объедением понимается присвоение только тех переданных элементов которых нет в исходном списке.
        /// </remarks>
        /// <param name="items">Элементы.</param>
        public void UnionItems(params TItem[] items)
        {
            // Оптимизация: используем HashSet для O(1) поиска вместо O(n) Array.IndexOf
            var existingItems = new HashSet<TItem?>();
            for (var i = 0; i < _count; i++)
            {
                existingItems.Add(_arrayOfItems[i]);
            }
            Reserve(items.Length);
            foreach (var item in items)
            {
                if (!existingItems.Contains(item))
                {
                    Add(item);
                    existingItems.Add(item);
                }
            }
        }

        /// <summary>
        /// Объединение элементов и существующих элементов списка.
        /// </summary>
        /// <remarks>
        /// Под объедением понимается присвоение только тех переданных элементов которых нет в исходном списке.
        /// </remarks>
        /// <param name="items">Элементы.</param>
        public void UnionItems(IList<TItem> items)
        {
            // Оптимизация: используем HashSet для O(1) поиска вместо O(n) Array.IndexOf
            var existingItems = new HashSet<TItem?>();
            for (var i = 0; i < _count; i++)
            {
                existingItems.Add(_arrayOfItems[i]);
            }
            Reserve(items.Count);
            foreach (var item in items)
            {
                if (!existingItems.Contains(item))
                {
                    Add(item);
                    existingItems.Add(item);
                }
            }
        }

        /// <summary>
        /// Разница между элементами списка и элементами указанного списка.
        /// </summary>
        /// <remarks>
        /// Под разницей понимается список элементов, которые есть в исходном списке и нет в переданном. 
        /// По-другому это те элементы из исходного списка которые необходимо удалить что бы он соответствовал 
        /// переданному списку
        /// </remarks>
        /// <param name="items">Элементы.</param>
        /// <returns>Список элементов списка.</returns>
        public ListArray<TItem> DifferenceItems(IList<TItem?> items)
        {
            var difference = new ListArray<TItem>();

            for (var i = 0; i < _count; i++)
            {
                if (items.Contains(_arrayOfItems[i]) == false)
                {
                    difference.Add(_arrayOfItems[i]);
                }
            }

            return difference;
        }

        /// <summary>
        /// Разница между элементами списка и элементами указанного списка.
        /// </summary>
        /// <remarks>
        /// Под разницей понимается список элементов, которые есть в исходном списке и нет в переданном. 
        /// По-другому это те элементы из исходного списка которые необходимо удалить что бы он соответствовал 
        /// переданному списку
        /// </remarks>
        /// <example>
        /// Исходный список
        /// [0, 2, 4, 7, 5]
        /// Переданный список
        /// [0, 4, 7, 12, 15, 7]
        /// Результат
        /// [2, 5]
        /// </example>
        /// <param name="items">Элементы.</param>
        /// <returns>Список элементов списка.</returns>
        public ListArray<TItem> DifferenceItems(params TItem?[] items)
        {
            var difference = new ListArray<TItem>();

            for (var i = 0; i < _count; i++)
            {
                if (items.ContainsElement(_arrayOfItems[i]) == false)
                {
                    difference.Add(_arrayOfItems[i]);
                }
            }

            return difference;
        }
        #endregion

        #region Search methods
        /// <summary>
        /// Проверка на наличие элемента в списке.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <returns>Статус наличия.</returns>
        public bool Contains(in TItem? item)
        {
            return Array.IndexOf(_arrayOfItems, item, 0, _count) != -1;
        }

        /// <summary>
        /// Поиск с начала списка индекса указанного элемента.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <returns>Индекс элемента.</returns>
        public int IndexOf(in TItem? item)
        {
            return Array.IndexOf(_arrayOfItems, item, 0, _count);
        }

        /// <summary>
        /// Поиск с конца списка индекса указанного элемента.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <returns>Индекс элемента.</returns>
        public int LastIndexOf(in TItem? item)
        {
            return _count == 0 ? -1 : Array.LastIndexOf(_arrayOfItems, item, _count - 1, _count);
        }

        /// <summary>
        /// Поиск с начала списка индекса элемента удовлетворяющему указанному предикату.
        /// </summary>
        /// <param name="match">Предикат.</param>
        /// <returns>Индекс элемента.</returns>
        public int Find(Predicate<TItem?> match)
        {
            for (var i = 0; i < _count; i++)
            {
                if (match(_arrayOfItems[i])) { return i; }
            }

            return -1;
        }

        /// <summary>
        /// Поиск с конца списка индекса элемента удовлетворяющему указанному предикату.
        /// </summary>
        /// <param name="match">Предикат.</param>
        /// <returns>Индекс элемента.</returns>
        public int FindLast(Predicate<TItem?> match)
        {
            for (var i = LastIndex; i >= 0; i--)
            {
                if (match(_arrayOfItems[i])) { return i; }
            }

            return -1;
        }

        /// <summary>
        /// Поиск с начала списка элемента удовлетворяющему указанному предикату.
        /// </summary>
        /// <param name="match">Предикат.</param>
        /// <returns>Элемент или значение по умолчанию.</returns>
        public TItem? Search(Predicate<TItem?> match)
        {
            for (var i = 0; i < _count; i++)
            {
                if (match(_arrayOfItems[i])) { return _arrayOfItems[i]; }
            }

            return default;
        }

        /// <summary>
        /// Поиск с конца списка элемента удовлетворяющему указанному предикату.
        /// </summary>
        /// <param name="match">Предикат.</param>
        /// <returns>Элемент или значение по умолчанию.</returns>
        public TItem? SearchLast(Predicate<TItem?> match)
        {
            for (var i = LastIndex; i >= 0; i--)
            {
                if (match(_arrayOfItems[i])) { return _arrayOfItems[i]; }
            }

            return default;
        }
        #endregion

        #region Operation methods
        /// <summary>
        /// Проверка элементов списка на удовлетворение указанного предиката.
        /// </summary>
        /// <remarks>
        /// Список удовлетворяет условию предиката если каждый его элемент удовлетворяет условию предиката.
        /// </remarks>
        /// <param name="match">Предикат проверки.</param>
        /// <returns>Статус проверки.</returns>
        public virtual bool CheckAll(Predicate<TItem?> match)
        {
            var result = true;
            for (var i = 0; i < _count; i++)
            {
                if (match(_arrayOfItems[i]) == false)
                {
                    result = false;
                    break;
                }
            }
            return result;
        }

        /// <summary>
        /// Проверка элементов списка на удовлетворение указанного предиката.
        /// </summary>
        /// <remarks>
        /// Список удовлетворяет условию предиката если хотя бы один его элемент удовлетворяет условию предиката.
        /// </remarks>
        /// <param name="match">Предикат проверки.</param>
        /// <returns>Статус проверки.</returns>
        public virtual bool CheckOne(Predicate<TItem?> match)
        {
            var result = false;
            for (var i = 0; i < _count; i++)
            {
                if (match(_arrayOfItems[i]))
                {
                    result = true;
                    break;
                }
            }
            return result;
        }

        /// <summary>
        /// Посещение элементов списка указанным посетителем.
        /// </summary>
        /// <param name="onVisitor">Делегат посетителя.</param>
        public virtual void Visit(Action<TItem?> onVisitor)
        {
            for (var i = 0; i < _count; i++)
            {
                onVisitor(_arrayOfItems[i]);
            }
        }
        #endregion

        #region Modify methods
        /// <summary>
        /// Обмен местами элементов списка.
        /// </summary>
        /// <remarks>
        /// Для соседних индексов шлётся <see cref="NotifyCollectionChangedAction.Move"/>
        /// (эквивалентно <see cref="Move"/>). Иначе — <c>Reset</c>: событие Move
        /// означало бы сдвиг промежуточных элементов, чего при обмене нет.
        /// </remarks>
        /// <param name="oldIndex">Старая позиция.</param>
        /// <param name="newIndex">Новая позиция.</param>
        public void Swap(int oldIndex, int newIndex)
        {
            if (oldIndex < 0 || oldIndex > LastIndex)
            {
                throw new ArgumentOutOfRangeException(nameof(oldIndex), oldIndex,
                    $"Index {oldIndex} is outside the range of elements {_count}.");
            }

            if (newIndex < 0 || newIndex > LastIndex)
            {
                throw new ArgumentOutOfRangeException(nameof(newIndex), newIndex,
                    $"Index {newIndex} is outside the range of elements {_count}.");
            }

            if (oldIndex == newIndex)
                return;

            var first = _arrayOfItems[oldIndex];
            var second = _arrayOfItems[newIndex];
            _arrayOfItems[oldIndex] = second;
            _arrayOfItems[newIndex] = first;

            if (_isNotify)
            {
                PropertyChanged?.Invoke(this, PropertyArgsIndexer);
                if (Math.Abs(oldIndex - newIndex) == 1)
                    NotifyCollectionChanged(NotifyCollectionChangedAction.Move, first, newIndex, oldIndex);
                else
                    NotifyCollectionReset();
            }
        }

        /// <summary>
        /// Перемещение элемента в новую позицию.
        /// </summary>
        /// <remarks>
        /// Как у <see cref="System.Collections.ObjectModel.ObservableCollection{T}.Move"/>:
        /// перестановка без событий Remove/Add, одно уведомление <see cref="NotifyCollectionChangedAction.Move"/>.
        /// <paramref name="newIndex"/> — индекс вставки после удаления элемента с <paramref name="oldIndex"/>.
        /// </remarks>
        /// <param name="oldIndex">Старая позиция.</param>
        /// <param name="newIndex">Новая позиция (в коллекции без перемещаемого элемента).</param>
        public void Move(int oldIndex, int newIndex)
        {
            if (oldIndex < 0 || oldIndex > LastIndex)
            {
                throw new ArgumentOutOfRangeException(nameof(oldIndex), oldIndex,
                    $"Index {oldIndex} is outside the range of elements {_count}.");
            }

            if (newIndex < 0 || newIndex >= _count)
            {
                throw new ArgumentOutOfRangeException(nameof(newIndex), newIndex,
                    $"Index {newIndex} is outside the range of elements {_count}.");
            }

            if (oldIndex == newIndex)
                return;

            var temp = _arrayOfItems[oldIndex];

            if (oldIndex < newIndex)
            {
                Array.Copy(_arrayOfItems, oldIndex + 1, _arrayOfItems, oldIndex, newIndex - oldIndex);
                _arrayOfItems[newIndex] = temp;
            }
            else
            {
                Array.Copy(_arrayOfItems, newIndex, _arrayOfItems, newIndex + 1, oldIndex - newIndex);
                _arrayOfItems[newIndex] = temp;
            }

            if (_isNotify)
            {
                PropertyChanged?.Invoke(this, PropertyArgsIndexer);
                NotifyCollectionChanged(NotifyCollectionChangedAction.Move, temp, newIndex, oldIndex);
            }
        }

        /// <summary>
        /// Перемещение элемента списка вниз (обмен с следующим; последний ↔ первый).
        /// </summary>
        /// <param name="elementIndex">Индекс перемещаемого элемента.</param>
        public void MoveDown(int elementIndex)
        {
            if (_count < 2)
                return;

            var next = (elementIndex + 1) % _count;
            if (next == 0)
                Swap(elementIndex, 0);
            else
                Move(elementIndex, next);
        }

        /// <summary>
        /// Перемещение элемента списка вверх (обмен с предыдущим; первый ↔ последний).
        /// </summary>
        /// <param name="elementIndex">Индекс перемещаемого элемента.</param>
        public void MoveUp(int elementIndex)
        {
            if (_count < 2)
                return;

            if (elementIndex == 0)
                Swap(0, LastIndex);
            else
                Move(elementIndex, elementIndex - 1);
        }

        /// <summary>
        /// Циклическое смещение элементов списка вниз.
        /// </summary>
        public void ShiftDown()
        {
            if (_count < 2) return;

            var last = _arrayOfItems[_count - 1];
            Array.Copy(_arrayOfItems, 0, _arrayOfItems, 1, _count - 1);
            _arrayOfItems[0] = last;

            if (_isNotify)
            {
                NotifyCollectionReset();
            }
        }

        /// <summary>
        /// Циклическое смещение элементов списка вверх.
        /// </summary>
        public void ShiftUp()
        {
            if (_count < 2) return;

            var first = _arrayOfItems[0];
            Array.Copy(_arrayOfItems, 1, _arrayOfItems, 0, _count - 1);
            _arrayOfItems[_count - 1] = first;

            if (_isNotify)
            {
                NotifyCollectionReset();
            }
        }

        /// <summary>
        /// Перетасовка элементов списка.
        /// </summary>
        public void Shuffle()
        {
            if (_count < 2) return;

            var random = new Random();
            for (var i = _count - 1; i > 0; i--)
            {
                var index = random.Next(i + 1);
                var item = _arrayOfItems[index];
                _arrayOfItems[index] = _arrayOfItems[i];
                _arrayOfItems[i] = item;
            }

            if (_isNotify)
            {
                NotifyCollectionReset();
            }
        }

        /// <summary>
        /// Сортировка списка по возрастанию.
        /// </summary>
        public virtual void SortAscending()
        {
            Array.Sort(_arrayOfItems, 0, _count);

            if (_isNotify)
            {
                NotifyCollectionReset();
            }
        }

        /// <summary>
        /// Сортировка списка по убыванию.
        /// </summary>
        public virtual void SortDescending()
        {
            Array.Sort(_arrayOfItems, 0, _count);
            Array.Reverse(_arrayOfItems, 0, _count);

            if (_isNotify)
            {
                NotifyCollectionReset();
            }
        }

        /// <summary>
        /// Сортировка элементов списка посредством делегата.
        /// </summary>
        /// <param name="comparer">Делегат сравнивающий два объекта одного типа.</param>
        public virtual void Sort(IComparer<TItem> comparer)
        {
            Array.Sort(_arrayOfItems!, 0, _count, comparer);

            if (_isNotify)
            {
                NotifyCollectionReset();
            }
        }

        /// <summary>
        /// Сортировка элементов списка посредством делегата.
        /// </summary>
        /// <remarks>
        /// Внимание, методом надо пользоваться с осторожностью так он учитывает реальный размер массива.
        /// </remarks>
        /// <param name="comparison">Делегат сравнивающий два объекта одного типа.</param>
        public virtual void Sort(Comparison<TItem> comparison)
        {
            IComparer<TItem> comparer = new FunctorComparer(comparison);

            Array.Sort(_arrayOfItems!, 0, _count, comparer);

            if (_isNotify)
            {
                NotifyCollectionReset();
            }
        }
        #endregion

        #region Closest methods
        /// <summary>
        /// Поиск ближайшего индекса элемента по его значению, не больше указанного значения.
        /// </summary>
        /// <remarks>
        /// Применяется только для списков, отсортированных по возрастанию.
        /// </remarks>
        /// <example>
        /// [2, 4, 10, 15] -> ищем элемент со значением 1, вернет индекс 0
        /// [2, 4, 10, 15] -> ищем элемент со значением 2, вернет индекс 0
        /// [2, 4, 10, 15] -> ищем элемент со значением 3, вернет индекс 0
        /// [2, 4, 10, 15] -> ищем элемент со значением 4, вернет индекс 1
        /// [2, 4, 10, 15] -> ищем элемент со значением 9, вернет индекс 1
        /// [2, 4, 10, 15] -> ищем элемент со значением 20, вернет индекс 3
        /// </example>
        /// <param name="item">Элемент.</param>
        /// <returns>Ближайший индекс элемента, -1 если список пустой.</returns>
        public int GetClosestIndex(in TItem item)
        {
            if (_count == 0)
            {
                return -1;
            }

            // Если элемент равен или больше последнего возвращаем последний индекс
            if (ComparerDefault.Compare(item, _arrayOfItems[LastIndex]) >= 0)
            {
                return LastIndex;
            }

            var index = GetCountLess(in item);
            if (index == 0 || ComparerDefault.Compare(item, _arrayOfItems[index]) == 0)
            {
                return index;
            }

            return index - 1;
        }

        /// <summary>
        /// Получение количества элементов которые меньше указанного в списке, отсортированном по возрастанию.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <returns>Количество элементов.</returns>
        private int GetCountLess(in TItem item)
        {
            var start = 0;
            var end = _count;
            while (start < end)
            {
                var middle = start + ((end - start) / 2);
                if (ComparerDefault.Compare(_arrayOfItems[middle], item) < 0)
                {
                    start = middle + 1;
                }
                else
                {
                    end = middle;
                }
            }

            return start;
        }

        /// <summary>
        /// Обрезать список сначала до ближайшего указанного элемента.
        /// </summary>
        /// <remarks>
        /// Применяется только для списков, отсортированных по возрастанию.
        /// Включаемый элемент будет удален если он совпадает
        /// </remarks>
        /// <param name="item">Элемент.</param>
        /// <param name="included">Включать указанный элемент в удаление.</param>
        /// <returns>Количество удаленных элементов.</returns>
        public int TrimClosestStart(in TItem item, bool included = true)
        {
            var count = GetCountLess(in item);
            if (included && count < _count && ComparerDefault.Compare(_arrayOfItems[count], item) == 0)
            {
                count++;
            }

            return TrimRange(0, count);
        }

        /// <summary>
        /// Обрезать список с конца до ближайшего указанного элемента.
        /// </summary>
        /// <remarks>
        /// Применяется только для списков, отсортированных по возрастанию.
        /// Включаемый элемент будет удален если он совпадает
        /// </remarks>
        /// <param name="item">Элемент.</param>
        /// <param name="included">Включать указанный элемент в удаление.</param>
        /// <returns>Количество удаленных элементов.</returns>
        public int TrimClosestEnd(in TItem item, bool included = true)
        {
            // Индекс первого элемента который больше указанного
            var start = 0;
            var end = _count;
            while (start < end)
            {
                var middle = start + ((end - start) / 2);
                if (ComparerDefault.Compare(_arrayOfItems[middle], item) <= 0)
                {
                    start = middle + 1;
                }
                else
                {
                    end = middle;
                }
            }

            if (included && start > 0 && ComparerDefault.Compare(_arrayOfItems[start - 1], item) == 0)
            {
                start--;
            }

            return TrimRange(start, _count - start);
        }
        #endregion

        #region Grouping methods
        /// <summary>
        /// Получение списка групп элементов сгруппированных по указанному свойству.
        /// </summary>
        /// <param name="propertyName">Имя свойства.</param>
        /// <returns>Список групп элементов.</returns>
        public virtual ListArray<ListArray<TItem>> GetGroupedByProperty(string propertyName)
        {
            // Список групп в порядке появления значений свойства
            var groups = new ListArray<ListArray<TItem>>();

            // ValueTuple позволяет использовать null в качестве ключа
            var groupByValue = new Dictionary<ValueTuple<object?>, ListArray<TItem>>();
            var properties = new Dictionary<Type, PropertyInfo?>();

            for (var i = 0; i < _count; i++)
            {
                if (!TryGetPropertyValue(_arrayOfItems[i], propertyName, properties, out var value))
                {
                    continue;
                }

                var key = new ValueTuple<object?>(value);
                if (!groupByValue.TryGetValue(key, out var group))
                {
                    group = new ListArray<TItem>();
                    groupByValue.Add(key, group);
                    groups.Add(group);
                }

                group.Add(_arrayOfItems[i]);
            }

            return groups;
        }

        /// <summary>
        /// Получение значения свойства элемента с учетом его фактического типа.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <param name="propertyName">Имя свойства.</param>
        /// <param name="properties">Кэш свойств по типу элемента.</param>
        /// <param name="value">Значение свойства.</param>
        /// <returns>Статус наличия свойства у элемента.</returns>
        private static bool TryGetPropertyValue(TItem? item, string propertyName,
            Dictionary<Type, PropertyInfo?> properties, out object? value)
        {
            value = null;
            if (item == null)
            {
                return false;
            }

            // Тип определяется для каждого элемента так как возможно наследование
            var type = item.GetType();
            if (!properties.TryGetValue(type, out var property))
            {
                property = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
                properties.Add(type, property);
            }

            if (property == null)
            {
                return false;
            }

            value = property.GetValue(item, null);
            return true;
        }
        #endregion

        #region Get collection methods
        /// <summary>
        /// Получение дубликата коллекции.
        /// </summary>
        /// <returns>Дубликат коллекции.</returns>
        public ListArray<TItem> GetItemsDuplicate()
        {
            var items = new ListArray<TItem>(MaxCount);
            Array.Copy(_arrayOfItems, 0, items._arrayOfItems, 0, _count);
            items._count = Count;
            return items;
        }

        /// <summary>
        /// Получение различающихся (уникальных) элементов списка.
        /// </summary>
        /// <returns>Список различающихся(уникальных) элементов списка.</returns>
        public ListArray<TItem> GetItemsDistinct()
        {
            var uniqueList = new ListArray<TItem>();
            var uniqueItems = new HashSet<TItem?>(EqualityComparerDefault!);

            for (var i = 0; i < _count; i++)
            {
                if (uniqueItems.Add(_arrayOfItems[i]))
                {
                    uniqueList.Add(_arrayOfItems[i]);
                }
            }

            return uniqueList;
        }

        /// <summary>
        /// Получение списка уникальных значений указанного свойства.
        /// </summary>
        /// <remarks>
        /// Используется рефлексия.
        /// </remarks>
        /// <param name="propertyName">Имя свойства.</param>
        /// <returns>Список уникальных свойств.</returns>
        public ListArray<object> GetDistinctValueFromPropertyName(string propertyName)
        {
            var uniqueList = new ListArray<object>();
            var uniqueValues = new HashSet<object?>();
            var properties = new Dictionary<Type, PropertyInfo?>();

            for (var i = 0; i < _count; i++)
            {
                if (TryGetPropertyValue(_arrayOfItems[i], propertyName, properties, out var value) && uniqueValues.Add(value))
                {
                    uniqueList.Add(value);
                }
            }

            return uniqueList;
        }

        /// <summary>
        /// Получение списка элементов по указанному предикату.
        /// </summary>
        /// <param name="match">Предиктор.</param>
        /// <returns>Список элементов.</returns>
        public ListArray<TItem> GetItemsWhere(Predicate<TItem?> match)
        {
            var result = new ListArray<TItem>(_maxCount);

            for (var i = 0; i < _count; i++)
            {
                if (match(_arrayOfItems[i]))
                {
                    result.Add(_arrayOfItems[i]);
                }
            }

            return result;
        }
        #endregion

        #region Interface INotifyPropertyChanged
        /// <summary>
        /// Событие срабатывает ПОСЛЕ изменения свойства.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Вспомогательный метод для нотификации изменений свойства.
        /// </summary>
        /// <param name="propertyName">Имя свойства.</param>
        public void NotifyPropertyChanged(string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Вспомогательный метод для нотификации изменений свойства.
        /// </summary>
        /// <param name="args">Аргументы события.</param>
        public void NotifyPropertyChanged(PropertyChangedEventArgs args)
        {
            PropertyChanged?.Invoke(this, args);
        }
        #endregion

        #region Interface INotifyCollectionChanged
        /// <summary>
        /// Событие для информирование событий коллекций.
        /// </summary>
        public event NotifyCollectionChangedEventHandler? CollectionChanged;

        /// <summary>
        /// Вспомогательный метод для нотификации изменений коллекции.
        /// </summary>
        /// <param name="action">Действие с коллекцией.</param>
        /// <param name="item">Элемент коллекции.</param>
        /// <param name="index">Индекс элемента.</param>
        protected void NotifyCollectionChanged(NotifyCollectionChangedAction action, object? item, int index)
        {
            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(action, item, index));
        }

        /// <summary>
        /// Вспомогательный метод для нотификации изменений коллекции.
        /// </summary>
        /// <param name="action">Действие с коллекцией.</param>
        /// <param name="item">Элемент коллекции.</param>
        /// <param name="index">Индекс элемента.</param>
        /// <param name="oldIndex">Предыдущий индекс элемента.</param>
        protected void NotifyCollectionChanged(NotifyCollectionChangedAction action, object? item, int index, int oldIndex)
        {
            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(action, item, index, oldIndex));
        }

        /// <summary>
        /// Вспомогательный метод для нотификации изменений коллекции.
        /// </summary>
        /// <param name="action">Действие с коллекцией.</param>
        /// <param name="oldItem">Элемент коллекции.</param>
        /// <param name="newItem">Элемент коллекции.</param>
        /// <param name="index">Индекс элемента.</param>
        protected void NotifyCollectionChanged(NotifyCollectionChangedAction action, object? oldItem, object? newItem, int index)
        {
            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(action, newItem, oldItem, index));
        }
        #endregion
    }
    /**@}*/
}