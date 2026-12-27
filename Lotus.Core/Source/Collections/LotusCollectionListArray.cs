using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;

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
    public partial class ListArray<TItem> : IList<TItem>, IList, ILotusCheckOne<TItem>,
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
            #region Fields
            readonly Comparison<TItem> Comparison;
            #endregion

            #region Constructors
            /// <summary>
            /// Конструктор инициализирует данные функтора указанным сравнением.
            /// </summary>
            /// <param name="comparison">Функтор сравнения.</param>
            public FunctorComparer(Comparison<TItem> comparison)
            {
                Comparison = comparison;
            }
            #endregion

            #region Main methods
            /// <summary>
            /// Сравнение двух элементов.
            /// </summary>
            /// <param name="x">Первый элемент.</param>
            /// <param name="y">Второй элемент.</param>
            /// <returns>Результат сравнения (-1, 0, 1).</returns> 
            public int Compare(TItem? x, TItem? y)
            {
                return Comparison(x!, y!);
            }
            #endregion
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

        // Индекс первого элемента, не равен нулю только у кольцевых буферов (QueueArray, DequeArray)
        private protected int _ringStart;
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
                EnsureContiguous();
                return _arrayOfItems[0];
            }
            set
            {
                if (_count == 0)
                {
                    throw new IndexOutOfRangeException("Collection must contain at least 1 element to set ItemFirst");
                }
                EnsureContiguous();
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
                EnsureContiguous();
                return _arrayOfItems[1];
            }
            set
            {
                if (_count < 2)
                {
                    throw new IndexOutOfRangeException("Collection must contain at least 2 elements to set ItemSecond");
                }
                EnsureContiguous();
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
                EnsureContiguous();
                return _arrayOfItems[_count - 2];
            }
            set
            {
                if (_count < 2)
                {
                    throw new IndexOutOfRangeException("Collection must contain at least 2 elements to set ItemPenultimate");
                }
                EnsureContiguous();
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
                EnsureContiguous();
                return _arrayOfItems[_count - 1];
            }
            set
            {
                if (_count == 0)
                {
                    throw new IndexOutOfRangeException("Collection must contain at least 1 element to set ItemLast");
                }
                EnsureContiguous();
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
                EnsureContiguous();
                return _arrayOfItems[index];
            }
            set
            {
                EnsureContiguous();
                this[index] = ConvertItem(value)!;
            }
        }

        /// <summary>
        /// Индексация списка.
        /// </summary>
        /// <param name="index">Индекс элемента.</param>
        /// <returns>Элемент.</returns>
        TItem IList<TItem>.this[int index]
        {
            get
            {
                EnsureContiguous();
                return _arrayOfItems[index]!;
            }
            set
            {
                EnsureContiguous();
                this[index] = value;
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

        #region Main methods
        /// <summary>
        /// Установка элемента списка по индексу с автоматическим увеличением размера при необходимости.
        /// </summary>
        /// <param name="index">Индекс элемента списка.</param>
        /// <param name="element">Элемент списка.</param>
        public void SetAt(int index, in TItem element)
        {
            EnsureContiguous();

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
            EnsureContiguous();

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
        /// Элементы самого списка всегда расположены подряд. Коллекции на основе кольцевого буфера
        /// (<see cref="QueueArray{TItem}"/>, <see cref="DequeArray{TItem}"/>) могут начинаться с любого индекса,
        /// поэтому метод вызывается перед прямым обращением к массиву.
        /// </remarks>
        private protected void EnsureContiguous()
        {
            if (_ringStart != 0)
            {
                LinearizeRing();
            }
        }

        /// <summary>
        /// Перенос элементов кольцевого буфера в начало массива.
        /// </summary>
        private void LinearizeRing()
        {
            if (_count > 0)
            {
                var items = new TItem[_maxCount];
                var endCount = Math.Min(_count, _maxCount - _ringStart);
                Array.Copy(_arrayOfItems, _ringStart, items, 0, endCount);
                Array.Copy(_arrayOfItems, 0, items, endCount, _count - endCount);
                _arrayOfItems = items;
            }

            _ringStart = 0;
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
            EnsureContiguous();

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
            _ringStart = 0;
        }

        /// <summary>
        /// Получение непосредственно данных.
        /// </summary>
        /// <returns>Данные.</returns>
        public TItem?[] GetData()
        {
            EnsureContiguous();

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
            EnsureContiguous();

            if (IsIndexable)
            {
                for (var i = 0; i < _count; i++)
                {
                    ((ILotusIndexable)_arrayOfItems[i]!).Index = i;
                }
            }
        }
        #endregion
    }
    /**@}*/
}