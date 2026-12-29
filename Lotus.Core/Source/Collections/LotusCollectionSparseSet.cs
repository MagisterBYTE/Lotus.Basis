using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace Lotus.Core
{
    /** \addtogroup CoreCollections
    *@{*/
    /// <summary>
    /// Высокопроизводительная коллекция целых неотрицательных чисел, основанная на уплотнённом и разреженном массивах.
    /// </summary>
    [Serializable]
    [JsonConverter(typeof(SparseSetJsonConverter))]
    public class SparseSet : IEnumerable<int>
    {
        #region Const
        /// <summary>
        /// Начальная емкость уплотнённого массива по умолчанию.
        /// </summary>
        public const int INIT_DENSE_CAPACITY = 16;

        /// <summary>
        /// Начальная емкость разреженного массива по умолчанию.
        /// </summary>
        public const int INIT_SPARSE_CAPACITY = 64;
        #endregion

        #region Fields
        protected internal int[] _denseItems;
        protected internal int[] _sparseItems;
        protected internal int _count;
        #endregion

        #region Properties
        /// <summary>
        /// Текущее количество элементов в коллекции.
        /// </summary>
        public int Count
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return _count; }
        }

        /// <summary>
        /// Текущая емкость уплотнённого массива (максимальное количество элементов до перераспределения).
        /// </summary>
        public int DenseCapacity
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return _denseItems.Length; }
        }

        /// <summary>
        /// Текущая емкость разреженного массива (максимально допустимый ID + 1 до перераспределения).
        /// </summary>
        public int SparseCapacity
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return _sparseItems.Length; }
        }

        /// <summary>
        /// Статус пустой коллекции.
        /// </summary>
        public bool IsEmpty
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return _count == 0; }
        }

        /// <summary>
        /// Статус заполненности уплотнённого массива.
        /// </summary>
        public bool IsDenseFull
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return _count == _denseItems.Length; }
        }
        #endregion

        #region Indexer
        /// <summary>
        /// Получение значения по плотному индексу (от 0 до Count - 1).
        /// </summary>
        /// <param name="denseIndex">Индекс в уплотнённом массиве.</param>
        /// <returns>Значение элемента.</returns>
        public int this[int denseIndex]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
#if DEBUG
                if ((uint)denseIndex >= (uint)_count)
                {
                    throw new ArgumentOutOfRangeException(nameof(denseIndex));
                }
#endif
                return _denseItems[denseIndex];
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует коллекцию емкостью по умолчанию.
        /// </summary>
        public SparseSet()
            : this(INIT_DENSE_CAPACITY, INIT_SPARSE_CAPACITY)
        {
        }

        /// <summary>
        /// Конструктор инициализирует коллекцию указанной емкостью.
        /// </summary>
        /// <param name="denseCapacity">Начальная емкость уплотнённого массива.</param>
        /// <param name="sparseCapacity">Начальная емкость разреженного массива.</param>
        public SparseSet(int denseCapacity, int sparseCapacity)
        {
            var actualDense = denseCapacity > 0 ? denseCapacity : INIT_DENSE_CAPACITY;
            var actualSparse = sparseCapacity > 0 ? sparseCapacity : INIT_SPARSE_CAPACITY;

            _count = 0;
            _denseItems = new int[actualDense];
            _sparseItems = new int[actualSparse];
        }
        #endregion

        #region Enumerator
        /// <summary>
        /// Перечислитель без выделения памяти в куче (zero-allocation).
        /// </summary>
        public struct Enumerator : IEnumerator<int>
        {
            #region Fields
            private readonly int[] _dense;
            private readonly int _count;
            private int _index;
            #endregion

            #region Properties
            /// <summary>
            /// Текущий элемент.
            /// </summary>
            public int Current
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                get { return _dense[_index]; }
            }

            /// <summary>
            /// Текущий элемент (как объект).
            /// </summary>
            object IEnumerator.Current
            {
                get { return Current; }
            }
            #endregion

            #region Constructors
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            internal Enumerator(int[] dense, int count)
            {
                _dense = dense;
                _count = count;
                _index = -1;
            }

            #endregion

            #region Main methods
            /// <summary>
            /// Перемещение к следующему элементу.
            /// </summary>
            /// <returns>True, если элемент найден; False, если достигнут конец коллекции.</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public bool MoveNext()
            {
                var next = _index + 1;
                if (next < _count)
                {
                    _index = next;
                    return true;
                }
                return false;
            }

            /// <summary>
            /// Сброс перечислителя.
            /// </summary>
            public void Reset()
            {
                _index = -1;
            }

            /// <summary>
            /// Освобождение ресурсов.
            /// </summary>
            public void Dispose()
            {
            }
            #endregion
        }

        /// <summary>
        /// Возвращает перечислитель без аллокаций.
        /// </summary>
        /// <returns>Перечислитель без аллокаций.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Enumerator GetEnumerator()
        {
            return new Enumerator(_denseItems, _count);
        }

        /// <summary>
        /// Возвращает перечислитель без аллокаций.
        /// </summary>
        /// <returns>Перечислитель без аллокаций.</returns>
        IEnumerator<int> IEnumerable<int>.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// Возвращает перечислитель без аллокаций.
        /// </summary>
        /// <returns>Перечислитель без аллокаций.</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Добавление значения в коллекцию (если оно ещё отсутствует).
        /// </summary>
        /// <param name="value">Неотрицательное значение.</param>
        /// <returns>True, если значение было добавлено; False, если оно уже присутствовало.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Add(int value)
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Value must be non-negative.");
            }

            if (value < _sparseItems.Length)
            {
                var denseIndex = _sparseItems[value];
                if (denseIndex < _count && _denseItems[denseIndex] == value)
                {
                    return false;
                }
            }
            else
            {
                var newSparseCapacity = Math.Max(value + 1, _sparseItems.Length << 1);
                Array.Resize(ref _sparseItems, newSparseCapacity);
            }

            if (_count == _denseItems.Length)
            {
                Array.Resize(ref _denseItems, _denseItems.Length << 1);
            }

            _denseItems[_count] = value;
            _sparseItems[value] = _count;
            _count++;
            return true;
        }

        /// <summary>
        /// Добавление массива значений, отсутствующих в коллекции.
        /// </summary>
        /// <param name="values">Массив значений.</param>
        public void AddValues(params int[] values)
        {
            if (values == null)
            {
                return;
            }

            for (var i = 0; i < values.Length; i++)
            {
                Add(values[i]);
            }
        }

#if !UNITY_2017_1_OR_NEWER || UNITY_2021_2_OR_NEWER
        /// <summary>
        /// Добавление диапазона значений, отсутствующих в коллекции.
        /// </summary>
        /// <param name="values">Диапазон значений.</param>
        public void AddValues(ReadOnlySpan<int> values)
        {
            for (var i = 0; i < values.Length; i++)
            {
                Add(values[i]);
            }
        }

        /// <summary>
        /// Представление активных элементов в виде ReadOnlySpan без копирования.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlySpan<int> AsSpan()
        {
            return new ReadOnlySpan<int>(_denseItems, 0, _count);
        }
#endif

        /// <summary>
        /// Удаление значения из коллекции.
        /// </summary>
        /// <param name="value">Значение.</param>
        /// <returns>True, если значение было найдено и удалено.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Remove(int value)
        {
            if ((uint)value >= (uint)_sparseItems.Length)
            {
                return false;
            }

            var denseIndex = _sparseItems[value];
            if (denseIndex >= _count || _denseItems[denseIndex] != value)
            {
                return false;
            }

            var lastIndex = _count - 1;
            var lastValue = _denseItems[lastIndex];

            _denseItems[denseIndex] = lastValue;
            _sparseItems[lastValue] = denseIndex;
            _count = lastIndex;

            return true;
        }

        /// <summary>
        /// Удаление массива значений из коллекции.
        /// </summary>
        /// <param name="values">Массив значений.</param>
        public void RemoveValues(params int[] values)
        {
            if (values == null)
            {
                return;
            }

            for (var i = 0; i < values.Length; i++)
            {
                Remove(values[i]);
            }
        }

#if !UNITY_2017_1_OR_NEWER || UNITY_2021_2_OR_NEWER
        /// <summary>
        /// Удаление диапазона значений из коллекции.
        /// </summary>
        /// <param name="values">Диапазон значений.</param>
        public void RemoveValues(ReadOnlySpan<int> values)
        {
            for (var i = 0; i < values.Length; i++)
            {
                Remove(values[i]);
            }
        }
#endif

        /// <summary>
        /// Проверка значения на наличие в коллекции за O(1).
        /// </summary>
        /// <param name="value">Значение.</param>
        /// <returns>Статус наличия значения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(int value)
        {
            if ((uint)value >= (uint)_sparseItems.Length)
            {
                return false;
            }

            var denseIndex = _sparseItems[value];
            return denseIndex < _count && _denseItems[denseIndex] == value;
        }

        /// <summary>
        /// Очистка коллекции за O(1) без обнуления массивов.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Clear()
        {
            _count = 0;
        }

        /// <summary>
        /// Предварительное резервирование емкости.
        /// </summary>
        public void EnsureCapacity(int denseCapacity, int sparseCapacity)
        {
            if (denseCapacity > _denseItems.Length)
            {
                Array.Resize(ref _denseItems, denseCapacity);
            }

            if (sparseCapacity > _sparseItems.Length)
            {
                Array.Resize(ref _sparseItems, sparseCapacity);
            }
        }
        #endregion
    }

    /// <summary>
    /// Высокопроизводительная ассоциативная коллекция (ID -> TItem), основанная на уплотнённом и разреженном массивах.
    /// </summary>
    /// <typeparam name="TItem">Тип элемента коллекции.</typeparam>
    [Serializable]
    public class SparseSet<TItem> : IEnumerable<TItem>
    {
        #region Const
        /// <summary>
        /// Начальная емкость уплотнённого массива по умолчанию.
        /// </summary>
        public const int INIT_DENSE_CAPACITY = 16;

        /// <summary>
        /// Начальная емкость разреженного массива по умолчанию.
        /// </summary>
        public const int INIT_SPARSE_CAPACITY = 64;
        #endregion

        #region Fields
        protected internal int[] _denseItems;
        protected internal int[] _sparseItems;
        protected internal TItem[] _items;
        protected internal int _count;
        #endregion

        #region Properties
        /// <summary>
        /// Текущее количество элементов.
        /// </summary>
        public int Count
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return _count; }
        }

        /// <summary>
        /// Текущая емкость уплотнённого массива и массива данных.
        /// </summary>
        public int DenseCapacity
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return _denseItems.Length; }
        }

        /// <summary>
        /// Текущая емкость разреженного массива (максимальный индекс/ID + 1).
        /// </summary>
        public int SparseCapacity
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return _sparseItems.Length; }
        }

        /// <summary>
        /// Статус пустой коллекции.
        /// </summary>
        public bool IsEmpty
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return _count == 0; }
        }

        /// <summary>
        /// Статус заполненности уплотнённого массива.
        /// </summary>
        public bool IsDenseFull
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return _count == _denseItems.Length; }
        }
        #endregion

        #region Indexer
        /// <summary>
        /// Получение элемента по плотному индексу (от 0 до Count - 1) для быстрого линейного обхода.
        /// </summary>
        /// <param name="denseIndex">Индекс в уплотнённом массиве.</param>
        /// <returns>Элемент коллекции.</returns>
        public TItem this[int denseIndex]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
#if DEBUG
                if ((uint)denseIndex >= (uint)_count)
                {
                    throw new ArgumentOutOfRangeException(nameof(denseIndex));
                }
#endif
                return _items[denseIndex];
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует коллекцию емкостью по умолчанию.
        /// </summary>
        public SparseSet()
            : this(INIT_DENSE_CAPACITY, INIT_SPARSE_CAPACITY)
        {
        }

        /// <summary>
        /// Конструктор инициализирует коллекцию указанной емкостью.
        /// </summary>
        /// <param name="denseCapacity">Начальная емкость уплотнённого массива.</param>
        /// <param name="sparseCapacity">Начальная емкость разреженного массива.</param>
        public SparseSet(int denseCapacity, int sparseCapacity)
        {
            var actualDense = denseCapacity > 0 ? denseCapacity : INIT_DENSE_CAPACITY;
            var actualSparse = sparseCapacity > 0 ? sparseCapacity : INIT_SPARSE_CAPACITY;

            _count = 0;
            _denseItems = new int[actualDense];
            _sparseItems = new int[actualSparse];
            _items = new TItem[actualDense];
        }
        #endregion

        #region Enumerator
        /// <summary>
        /// Перечислитель без выделения памяти в куче (zero-allocation).
        /// </summary>
        public struct Enumerator : IEnumerator<TItem>
        {
            #region Fields
            private readonly TItem[] _items;
            private readonly int _count;
            private int _index;
            #endregion

            #region Properties
            /// <summary>
            /// Текущий элемент.
            /// </summary>
            public TItem Current
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                get { return _items[_index]; }
            }

            /// <summary>
            /// Текущий элемент (как объект).
            /// </summary>
            object IEnumerator.Current
            {
                get { return Current!; }
            }
            #endregion

            #region Constructors
            /// <summary>
            /// Конструктор инициализирует перечислитель.
            /// </summary>
            /// <param name="items">Массив элементов.</param>
            /// <param name="count">Количество элементов.</param>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            internal Enumerator(TItem[] items, int count)
            {
                _items = items;
                _count = count;
                _index = -1;
            }

            #endregion

            #region Main methods
            /// <summary>
            /// Перемещение к следующему элементу.
            /// </summary>
            /// <returns>True, если элемент найден; False, если достигнут конец коллекции.</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public bool MoveNext()
            {
                var next = _index + 1;
                if (next < _count)
                {
                    _index = next;
                    return true;
                }
                return false;
            }

            /// <summary>
            /// Сброс перечислителя.
            /// </summary>
            public void Reset()
            {
                _index = -1;
            }

            /// <summary>
            /// Освобождение ресурсов.
            /// </summary>
            public void Dispose()
            {
            }
            #endregion
        }

        /// <summary>
        /// Возвращает перечислитель без аллокаций.
        /// </summary>
        /// <returns>Перечислитель без аллокаций.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Enumerator GetEnumerator()
        {
            return new Enumerator(_items, _count);
        }

        /// <summary>
        /// Возвращает перечислитель без аллокаций.
        /// </summary>
        /// <returns>Перечислитель без аллокаций.</returns>
        IEnumerator<TItem> IEnumerable<TItem>.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// Возвращает перечислитель без аллокаций.
        /// </summary>
        /// <returns>Перечислитель без аллокаций.</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Добавление элемента или обновление существующего по разреженному индексу (ID).
        /// </summary>
        /// <param name="sparseIndex">Неотрицательный ID элемента.</param>
        /// <param name="item">Элемент.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void AddOrUpdate(int sparseIndex, in TItem item)
        {
            if (sparseIndex < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(sparseIndex), "Index must be non-negative.");
            }

            if (sparseIndex < _sparseItems.Length)
            {
                var denseIndex = _sparseItems[sparseIndex];
                if (denseIndex < _count && _denseItems[denseIndex] == sparseIndex)
                {
                    _items[denseIndex] = item;
                    return;
                }
            }
            else
            {
                var newSparseCapacity = Math.Max(sparseIndex + 1, _sparseItems.Length << 1);
                Array.Resize(ref _sparseItems, newSparseCapacity);
            }

            if (_count == _denseItems.Length)
            {
                var newDenseCapacity = _denseItems.Length << 1;
                Array.Resize(ref _denseItems, newDenseCapacity);
                Array.Resize(ref _items, newDenseCapacity);
            }

            _items[_count] = item;
            _denseItems[_count] = sparseIndex;
            _sparseItems[sparseIndex] = _count;
            _count++;
        }

        /// <summary>
        /// Попытка добавить новый элемент (без перезаписи существующего).
        /// </summary>
        /// <param name="sparseIndex">Неотрицательный ID элемента.</param>
        /// <param name="item">Элемент.</param>
        /// <returns>True, если элемент добавлен; False, если ID уже занят.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryAdd(int sparseIndex, in TItem item)
        {
            if (sparseIndex < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(sparseIndex), "Index must be non-negative.");
            }

            if (sparseIndex < _sparseItems.Length)
            {
                var denseIndex = _sparseItems[sparseIndex];
                if (denseIndex < _count && _denseItems[denseIndex] == sparseIndex)
                {
                    return false;
                }
            }
            else
            {
                var newSparseCapacity = Math.Max(sparseIndex + 1, _sparseItems.Length << 1);
                Array.Resize(ref _sparseItems, newSparseCapacity);
            }

            if (_count == _denseItems.Length)
            {
                var newDenseCapacity = _denseItems.Length << 1;
                Array.Resize(ref _denseItems, newDenseCapacity);
                Array.Resize(ref _items, newDenseCapacity);
            }

            _items[_count] = item;
            _denseItems[_count] = sparseIndex;
            _sparseItems[sparseIndex] = _count;
            _count++;
            return true;
        }

        /// <summary>
        /// Удаление элемента по разреженному индексу (ID).
        /// </summary>
        /// <param name="sparseIndex">ID элемента.</param>
        /// <returns>True, если элемент найден и удалён.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Remove(int sparseIndex)
        {
            if ((uint)sparseIndex >= (uint)_sparseItems.Length)
            {
                return false;
            }

            var denseIndex = _sparseItems[sparseIndex];
            if (denseIndex >= _count || _denseItems[denseIndex] != sparseIndex)
            {
                return false;
            }

            var lastIndex = _count - 1;
            var lastSparseIndex = _denseItems[lastIndex];

            _items[denseIndex] = _items[lastIndex];
            _denseItems[denseIndex] = lastSparseIndex;
            _sparseItems[lastSparseIndex] = denseIndex;

            // Очищаем ссылку в хвосте, чтобы избежать утечки памяти для ссылочных типов
            _items[lastIndex] = default!;
            _count = lastIndex;

            return true;
        }

        /// <summary>
        /// Удаление массива элементов по разреженным индексам.
        /// </summary>
        /// <param name="sparseIndexes">Массив ID.</param>
        public void RemoveValues(params int[] sparseIndexes)
        {
            if (sparseIndexes == null)
            {
                return;
            }

            for (var i = 0; i < sparseIndexes.Length; i++)
            {
                Remove(sparseIndexes[i]);
            }
        }

#if !UNITY_2017_1_OR_NEWER || UNITY_2021_2_OR_NEWER
        /// <summary>
        /// Удаление диапазона элементов по разреженным индексам.
        /// </summary>
        /// <param name="sparseIndexes">Диапазон ID.</param>
        public void RemoveValues(ReadOnlySpan<int> sparseIndexes)
        {
            for (var i = 0; i < sparseIndexes.Length; i++)
            {
                Remove(sparseIndexes[i]);
            }
        }

        /// <summary>
        /// Представление активных элементов в виде Span без копирования.
        /// </summary>
        /// <returns>Span элементов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Span<TItem> AsSpan()
        {
            return new Span<TItem>(_items, 0, _count);
        }

        /// <summary>
        /// Представление активных ID (разреженных индексов) в виде ReadOnlySpan без копирования.
        /// </summary>
        /// <returns>ReadOnlySpan элементов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlySpan<int> GetSparseIndexesSpan()
        {
            return new ReadOnlySpan<int>(_denseItems, 0, _count);
        }
#endif

        /// <summary>
        /// Проверка наличия элемента по разреженному индексу (ID) за O(1).
        /// </summary>
        /// <param name="sparseIndex">ID элемента.</param>
        /// <returns>Статус наличия.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(int sparseIndex)
        {
            if ((uint)sparseIndex >= (uint)_sparseItems.Length)
            {
                return false;
            }

            var denseIndex = _sparseItems[sparseIndex];
            return denseIndex < _count && _denseItems[denseIndex] == sparseIndex;
        }

        /// <summary>
        /// Проверка наличия значения в активной части коллекции за O(N).
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <returns>Статус наличия.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in TItem item)
        {
            return Array.IndexOf(_items, item, 0, _count) > -1;
        }

        /// <summary>
        /// Получение ссылки (ref) на элемент по разреженному индексу (ID).
        /// </summary>
        /// <param name="sparseIndex">ID элемента.</param>
        /// <returns>Ссылка на элемент.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ref TItem GetValue(int sparseIndex)
        {
            if (!Contains(sparseIndex))
            {
                throw new KeyNotFoundException($"Sparse index {sparseIndex} was not found.");
            }

            return ref _items[_sparseItems[sparseIndex]];
        }

        /// <summary>
        /// Безопасная попытка получить элемент по разреженному индексу (ID).
        /// </summary>
        /// <param name="sparseIndex">ID элемента.</param>
        /// <param name="item">Найденный элемент или default.</param>
        /// <returns>True, если элемент найден.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryGetValue(int sparseIndex, out TItem item)
        {
            if ((uint)sparseIndex < (uint)_sparseItems.Length)
            {
                var denseIndex = _sparseItems[sparseIndex];
                if (denseIndex < _count && _denseItems[denseIndex] == sparseIndex)
                {
                    item = _items[denseIndex];
                    return true;
                }
            }

            item = default!;
            return false;
        }

        /// <summary>
        /// Получение плотного индекса по разреженному ID (для доступа к параллельным массивам).
        /// </summary>
        /// <param name="sparseIndex">ID элемента.</param>
        /// <returns>Плотный индекс или -1, если элемент отсутствует.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int GetDenseIndex(int sparseIndex)
        {
            if ((uint)sparseIndex < (uint)_sparseItems.Length)
            {
                var denseIndex = _sparseItems[sparseIndex];
                if (denseIndex < _count && _denseItems[denseIndex] == sparseIndex)
                {
                    return denseIndex;
                }
            }

            return -1;
        }

        /// <summary>
        /// Получение разреженного ID по плотному индексу (от 0 до Count - 1).
        /// </summary>
        /// <param name="denseIndex">Индекс в уплотнённом массиве.</param>
        /// <returns>ID элемента.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int GetSparseIndex(int denseIndex)
        {
#if DEBUG
            if ((uint)denseIndex >= (uint)_count)
            {
                throw new ArgumentOutOfRangeException(nameof(denseIndex));
            }
#endif
            return _denseItems[denseIndex];
        }

        /// <summary>
        /// Очистка коллекции от элементов.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Clear()
        {
            if (_count > 0)
            {
#if !UNITY_5_3_OR_NEWER
                if (RuntimeHelpers.IsReferenceOrContainsReferences<TItem>())
                {
                    Array.Clear(_items, 0, _count);
                }
#else
                Array.Clear(_items, 0, _count);
#endif
                _count = 0;
            }
        }

        /// <summary>
        /// Предварительное резервирование емкости.
        /// </summary>
        public void EnsureCapacity(int denseCapacity, int sparseCapacity)
        {
            if (denseCapacity > _denseItems.Length)
            {
                Array.Resize(ref _denseItems, denseCapacity);
                Array.Resize(ref _items, denseCapacity);
            }

            if (sparseCapacity > _sparseItems.Length)
            {
                Array.Resize(ref _sparseItems, sparseCapacity);
            }
        }
        #endregion
    }
    /**@}*/
}