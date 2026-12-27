using System;
using System.Collections;
using System.Collections.Generic;

namespace Lotus.Core
{
    /** \addtogroup CoreCollections
	*@{*/
    /// <summary>
    /// Множество на основе хеш-таблицы и массива слотов.
    /// </summary>
    /// <typeparam name="TItem">Тип элемента.</typeparam>
    [Serializable]
    public class HashSetArray<TItem> : ISet<TItem>, IReadOnlyCollection<TItem>
    {
        #region Inner types
        /// <summary>
        /// Перечислитель элементов множества.
        /// </summary>
        public struct HashSetArrayEnumerator : IEnumerator<TItem>
        {
            #region Fields
            private int _index;
            private TItem? _current;
            private readonly HashSetArray<TItem> _set;
            private readonly int _version;
            #endregion

            #region Properties
            /// <summary>
            /// Текущий элемент.
            /// </summary>
            /// <exception cref="InvalidOperationException">Перечислитель не указывает на элемент множества.</exception>
            public readonly TItem Current
            {
                get
                {
                    CheckCurrent();
                    return _current!;
                }
            }

            /// <summary>
            /// Текущий элемент.
            /// </summary>
            /// <exception cref="InvalidOperationException">Перечислитель не указывает на элемент множества.</exception>
            readonly object IEnumerator.Current
            {
                get
                {
                    CheckCurrent();
                    return _current!;
                }
            }
            #endregion

            #region Constructors
            /// <summary>
            /// Конструктор инициализирует перечислитель указанным множеством.
            /// </summary>
            /// <param name="set">Множество.</param>
            internal HashSetArrayEnumerator(HashSetArray<TItem> set)
            {
                _set = set;
                _index = 0;
                _version = set._version;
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
            /// Переход к следующему элементу множества.
            /// </summary>
            /// <returns>Признак успешного перехода к следующему элементу.</returns>
            /// <exception cref="InvalidOperationException">Множество было изменено во время перечисления.</exception>
            public bool MoveNext()
            {
                CheckVersion();

                if (_set._slots == null)
                {
                    _index = _set._lastIndex + 1;
                    _current = default;
                    return false;
                }

                while (_index < _set._lastIndex)
                {
                    if (_set._slots[_index]._hashCode >= 0)
                    {
                        _current = _set._slots[_index]._value;
                        _index++;
                        return true;
                    }
                    _index++;
                }

                _index = _set._lastIndex + 1;
                _current = default;
                return false;
            }

            /// <summary>
            /// Установка перечислителя перед первым элементом множества.
            /// </summary>
            /// <exception cref="InvalidOperationException">Множество было изменено во время перечисления.</exception>
            public void Reset()
            {
                CheckVersion();
                _index = 0;
                _current = default;
            }

            /// <summary>
            /// Проверка, что множество не изменялось во время перечисления.
            /// </summary>
            private readonly void CheckVersion()
            {
                if (_version != _set._version)
                {
                    throw new InvalidOperationException(
                        "Collection was modified during enumeration. Code: HashSetArrayEnumerator.MoveNext.CollectionModified.");
                }
            }

            /// <summary>
            /// Проверка, что перечислитель указывает на существующий элемент.
            /// </summary>
            private readonly void CheckCurrent()
            {
                if (_index <= 0 || _index > _set._lastIndex)
                {
                    throw new InvalidOperationException(
                        "Enumerator does not point to a valid element. Code: HashSetArrayEnumerator.Current.InvalidPosition.");
                }
            }
            #endregion
        }

        /// <summary>
        /// Слот хеш-таблицы.
        /// </summary>
        protected internal struct Slot
        {
            internal int _hashCode;      // Младшие 31 бит хеш-кода, -1 если слот свободен.
            internal int _next;          // Индекс следующего элемента цепочки, -1 если элемента нет.
            internal TItem _value;
        }
        #endregion

        #region Const
        // Маска для хранения младших 31 бит хеш-кода.
        private const int Lower31BitMask = 0x7FFFFFFF;

        // Допустимое отношение емкости к числу элементов при создании из коллекции с дубликатами.
        // Значение 3 выбрано потому, что емкость около 2x с округлением до простого числа считается приемлемой.
        private const int ShrinkThreshold = 3;
        #endregion

        #region Fields
        protected internal int[]? _buckets;
        protected internal Slot[]? _slots;
        protected internal int _count;
        protected internal int _lastIndex;
        protected internal int _freeList;
        protected internal IEqualityComparer<TItem> _comparer;
        protected internal int _version;
        #endregion

        #region Properties
        /// <summary>
        /// Количество элементов множества.
        /// </summary>
        public int Count => _count;

        /// <summary>
        /// Компаратор равенства элементов.
        /// </summary>
        public IEqualityComparer<TItem> Comparer => _comparer;
        #endregion

        #region Properties ICollection
        /// <summary>
        /// Признак доступности множества только для чтения.
        /// </summary>
        bool ICollection<TItem>.IsReadOnly => false;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует пустое множество.
        /// </summary>
        public HashSetArray()
            : this(EqualityComparer<TItem>.Default)
        {
        }

        /// <summary>
        /// Конструктор инициализирует пустое множество с указанной начальной емкостью.
        /// </summary>
        /// <param name="capacity">Начальная емкость.</param>
        /// <exception cref="ArgumentOutOfRangeException">Емкость меньше нуля.</exception>
        public HashSetArray(int capacity)
            : this(capacity, EqualityComparer<TItem>.Default)
        {
        }

        /// <summary>
        /// Конструктор инициализирует пустое множество с указанным компаратором.
        /// </summary>
        /// <param name="comparer">Компаратор равенства. Если значение равно <c>null</c>, используется компаратор по умолчанию.</param>
        public HashSetArray(IEqualityComparer<TItem>? comparer)
        {
            _comparer = comparer ?? EqualityComparer<TItem>.Default;
            _lastIndex = 0;
            _count = 0;
            _freeList = -1;
            _version = 0;
        }

        /// <summary>
        /// Конструктор инициализирует множество элементами указанной коллекции.
        /// </summary>
        /// <param name="collection">Исходная коллекция элементов.</param>
        /// <exception cref="ArgumentNullException">Коллекция равна <c>null</c>.</exception>
        public HashSetArray(IEnumerable<TItem> collection)
            : this(collection, EqualityComparer<TItem>.Default)
        {
        }

        /// <summary>
        /// Конструктор инициализирует множество элементами указанной коллекции и компаратором.
        /// </summary>
        /// <param name="collection">Исходная коллекция элементов.</param>
        /// <param name="comparer">Компаратор равенства. Если значение равно <c>null</c>, используется компаратор по умолчанию.</param>
        /// <exception cref="ArgumentNullException">Коллекция равна <c>null</c>.</exception>
        public HashSetArray(IEnumerable<TItem> collection, IEqualityComparer<TItem>? comparer)
            : this(comparer)
        {
            if (collection == null)
            {
                throw new ArgumentNullException(nameof(collection),
                    "Collection <collection> cannot be <null>. Code: HashSetArray.Ctor.CollectionNull.");
            }

            if (collection is HashSetArray<TItem> otherAsHashSet && AreEqualityComparersEqual(this, otherAsHashSet))
            {
                CopyFrom(otherAsHashSet);
            }
            else
            {
                // Сначала выделяем емкость по Count, чтобы уменьшить число расширений.
                // В коллекции могут быть дубликаты, поэтому при избыточной емкости вызывается TrimExcess.
                var suggestedCapacity = collection is ICollection<TItem> coll ? coll.Count : 0;
                Initialize(suggestedCapacity);
                UnionWith(collection);

                if (_count > 0 && _slots!.Length / _count > ShrinkThreshold)
                {
                    TrimExcess();
                }
            }
        }

        /// <summary>
        /// Конструктор инициализирует пустое множество с указанной емкостью и компаратором.
        /// </summary>
        /// <param name="capacity">Начальная емкость.</param>
        /// <param name="comparer">Компаратор равенства. Если значение равно <c>null</c>, используется компаратор по умолчанию.</param>
        /// <exception cref="ArgumentOutOfRangeException">Емкость меньше нуля.</exception>
        public HashSetArray(int capacity, IEqualityComparer<TItem>? comparer)
            : this(comparer)
        {
            if (capacity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), capacity,
                    "Capacity <capacity> cannot be negative. Code: HashSetArray.Ctor.CapacityNegative.");
            }

            if (capacity > 0)
            {
                Initialize(capacity);
            }
        }
        #endregion

        #region Interface ICollection
        /// <summary>
        /// Добавление элемента через интерфейс <see cref="ICollection{T}"/>.
        /// </summary>
        /// <param name="item">Добавляемый элемент.</param>
        void ICollection<TItem>.Add(TItem item)
        {
            AddIfNotPresent(item);
        }

        /// <summary>
        /// Удаление всех элементов множества.
        /// </summary>
        /// <remarks>
        /// Массивы корзин и слотов сохраняются. Чтобы освободить их, после очистки вызовите <see cref="TrimExcess"/>.
        /// </remarks>
        public void Clear()
        {
            if (_lastIndex > 0 && _slots != null && _buckets != null)
            {
                // Очищаем только занятый диапазон слотов, чтобы сборщик мог освободить ссылки.
                Array.Clear(_slots, 0, _lastIndex);
                Array.Clear(_buckets, 0, _buckets.Length);
                _lastIndex = 0;
                _count = 0;
                _freeList = -1;
            }
            _version++;
        }

        /// <summary>
        /// Проверка наличия элемента во множестве.
        /// </summary>
        /// <param name="item">Проверяемый элемент.</param>
        /// <returns>Значение <c>true</c>, если элемент найден.</returns>
        public bool Contains(TItem item)
        {
            if (_buckets != null && _slots != null)
            {
                var hashCode = InternalGetHashCode(item);
                // В корзине хранится индекс слота, увеличенный на 1, поэтому из значения вычитается 1.
                for (var i = _buckets[hashCode % _buckets.Length] - 1; i >= 0; i = _slots[i]._next)
                {
                    if (_slots[i]._hashCode == hashCode && _comparer.Equals(_slots[i]._value, item))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Копирование элементов множества в массив, начиная с указанного индекса.
        /// </summary>
        /// <param name="array">Целевой массив.</param>
        /// <param name="arrayIndex">Начальный индекс в целевом массиве.</param>
        /// <exception cref="ArgumentNullException">Массив равен <c>null</c>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Индекс меньше нуля.</exception>
        /// <exception cref="ArgumentException">В массиве недостаточно места для копирования.</exception>
        public void CopyTo(TItem[] array, int arrayIndex)
        {
            CopyTo(array, arrayIndex, _count);
        }

        /// <summary>
        /// Удаление элемента из множества.
        /// </summary>
        /// <param name="item">Удаляемый элемент.</param>
        /// <returns>Значение <c>true</c>, если элемент был удален.</returns>
        public bool Remove(TItem item)
        {
            if (_buckets != null && _slots != null)
            {
                var hashCode = InternalGetHashCode(item);
                var bucket = hashCode % _buckets.Length;
                var last = -1;
                for (var i = _buckets[bucket] - 1; i >= 0; last = i, i = _slots[i]._next)
                {
                    if (_slots[i]._hashCode == hashCode && _comparer.Equals(_slots[i]._value, item))
                    {
                        if (last < 0)
                        {
                            _buckets[bucket] = _slots[i]._next + 1;
                        }
                        else
                        {
                            _slots[last]._next = _slots[i]._next;
                        }

                        _slots[i]._hashCode = -1;
                        _slots[i]._value = default!;
                        _slots[i]._next = _freeList;

                        _count--;
                        _version++;
                        if (_count == 0)
                        {
                            _lastIndex = 0;
                            _freeList = -1;
                        }
                        else
                        {
                            _freeList = i;
                        }
                        return true;
                    }
                }
            }

            return false;
        }
        #endregion

        #region IEnumerable methods
        /// <summary>
        /// Получение перечислителя множества.
        /// </summary>
        /// <returns>Перечислитель элементов множества.</returns>
        public HashSetArrayEnumerator GetEnumerator()
        {
            return new HashSetArrayEnumerator(this);
        }

        /// <summary>
        /// Получение перечислителя множества.
        /// </summary>
        /// <returns>Перечислитель элементов множества.</returns>
        IEnumerator<TItem> IEnumerable<TItem>.GetEnumerator()
        {
            return new HashSetArrayEnumerator(this);
        }

        /// <summary>
        /// Получение перечислителя множества.
        /// </summary>
        /// <returns>Перечислитель элементов множества.</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return new HashSetArrayEnumerator(this);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Добавление элемента во множество.
        /// </summary>
        /// <param name="item">Добавляемый элемент.</param>
        /// <returns>Значение <c>true</c>, если элемент был добавлен.</returns>
        public bool Add(TItem item)
        {
            return AddIfNotPresent(in item);
        }

        /// <summary>
        /// Добавление элемента во множество без копирования значения.
        /// </summary>
        /// <param name="item">Добавляемый элемент.</param>
        /// <returns>Значение <c>true</c>, если элемент был добавлен.</returns>
        public bool Add(in TItem item)
        {
            return AddIfNotPresent(in item);
        }

        /// <summary>
        /// Поиск элемента, равного указанному значению.
        /// </summary>
        /// <param name="equalValue">Искомое значение.</param>
        /// <param name="actualValue">Найденное значение из множества или значение по умолчанию, если совпадение не найдено.</param>
        /// <returns>Значение <c>true</c>, если элемент найден.</returns>
        /// <remarks>
        /// Метод полезен, когда нужно повторно использовать уже сохраненную ссылку
        /// или получить значение с более полными данными при равенстве по компаратору.
        /// </remarks>
        public bool TryGetValue(in TItem equalValue, out TItem? actualValue)
        {
            if (_buckets != null)
            {
                var i = InternalIndexOf(equalValue);
                if (i >= 0)
                {
                    actualValue = _slots![i]._value;
                    return true;
                }
            }

            actualValue = default;
            return false;
        }

        /// <summary>
        /// Объединение текущего множества с другой коллекцией.
        /// </summary>
        /// <param name="other">Коллекция добавляемых элементов.</param>
        /// <exception cref="ArgumentNullException">Коллекция равна <c>null</c>.</exception>
        public void UnionWith(IEnumerable<TItem> other)
        {
            CheckOther(other, "UnionWith");

            foreach (var item in other)
            {
                AddIfNotPresent(item);
            }
        }

        /// <summary>
        /// Пересечение текущего множества с другой коллекцией.
        /// </summary>
        /// <param name="other">Коллекция, с которой выполняется пересечение.</param>
        /// <exception cref="ArgumentNullException">Коллекция равна <c>null</c>.</exception>
        /// <remarks>
        /// Если другая коллекция является множеством с тем же компаратором, проверка принадлежности выполняется за константное время.
        /// Пересечение с пустым множеством дает пустое множество.
        /// </remarks>
        public void IntersectWith(IEnumerable<TItem> other)
        {
            CheckOther(other, "IntersectWith");

            if (_count == 0)
            {
                return;
            }

            if (other is ICollection<TItem> otherAsCollection)
            {
                if (otherAsCollection.Count == 0)
                {
                    Clear();
                    return;
                }

                if (other is HashSetArray<TItem> otherAsSet && AreEqualityComparersEqual(this, otherAsSet))
                {
                    IntersectWithHashSetWithSameEC(otherAsSet);
                    return;
                }
            }

            IntersectWithEnumerable(other);
        }

        /// <summary>
        /// Удаление из текущего множества элементов другой коллекции.
        /// </summary>
        /// <param name="other">Коллекция удаляемых элементов.</param>
        /// <exception cref="ArgumentNullException">Коллекция равна <c>null</c>.</exception>
        public void ExceptWith(IEnumerable<TItem> other)
        {
            CheckOther(other, "ExceptWith");

            if (_count == 0)
            {
                return;
            }

            if (ReferenceEquals(other, this))
            {
                Clear();
                return;
            }

            foreach (var element in other)
            {
                Remove(element);
            }
        }

        /// <summary>
        /// Симметрическая разность текущего множества с другой коллекцией.
        /// </summary>
        /// <param name="other">Коллекция для операции симметрической разности.</param>
        /// <exception cref="ArgumentNullException">Коллекция равна <c>null</c>.</exception>
        public void SymmetricExceptWith(IEnumerable<TItem> other)
        {
            CheckOther(other, "SymmetricExceptWith");

            if (_count == 0)
            {
                UnionWith(other);
                return;
            }

            if (ReferenceEquals(other, this))
            {
                Clear();
                return;
            }

            if (other is HashSetArray<TItem> otherAsSet && AreEqualityComparersEqual(this, otherAsSet))
            {
                SymmetricExceptWithUniqueHashSet(otherAsSet);
            }
            else
            {
                SymmetricExceptWithEnumerable(other);
            }
        }

        /// <summary>
        /// Проверка, что текущее множество является подмножеством другой коллекции.
        /// </summary>
        /// <param name="other">Коллекция для сравнения.</param>
        /// <returns>Значение <c>true</c>, если текущее множество является подмножеством.</returns>
        /// <exception cref="ArgumentNullException">Коллекция равна <c>null</c>.</exception>
        public bool IsSubsetOf(IEnumerable<TItem> other)
        {
            CheckOther(other, "IsSubsetOf");

            if (_count == 0)
            {
                return true;
            }

            if (other is HashSetArray<TItem> otherAsSet && AreEqualityComparersEqual(this, otherAsSet))
            {
                if (_count > otherAsSet.Count)
                {
                    return false;
                }

                return IsSubsetOfHashSetWithSameEC(otherAsSet);
            }

            var otherSet = new HashSet<TItem>(other, _comparer);
            foreach (var item in this)
            {
                if (!otherSet.Contains(item))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Проверка, что текущее множество является строгим подмножеством другой коллекции.
        /// </summary>
        /// <param name="other">Коллекция для сравнения.</param>
        /// <returns>Значение <c>true</c>, если текущее множество является строгим подмножеством.</returns>
        /// <exception cref="ArgumentNullException">Коллекция равна <c>null</c>.</exception>
        public bool IsProperSubsetOf(IEnumerable<TItem> other)
        {
            CheckOther(other, "IsProperSubsetOf");

            if (other is ICollection<TItem> otherAsCollection)
            {
                if (_count == 0)
                {
                    return otherAsCollection.Count > 0;
                }

                if (other is HashSetArray<TItem> otherAsSet && AreEqualityComparersEqual(this, otherAsSet))
                {
                    if (_count >= otherAsSet.Count)
                    {
                        return false;
                    }

                    return IsSubsetOfHashSetWithSameEC(otherAsSet);
                }
            }

            var otherSet = new HashSet<TItem>(other, _comparer);
            if (otherSet.Count <= _count)
            {
                return false;
            }

            foreach (var item in this)
            {
                if (!otherSet.Contains(item))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Проверка, что текущее множество является надмножеством другой коллекции.
        /// </summary>
        /// <param name="other">Коллекция для сравнения.</param>
        /// <returns>Значение <c>true</c>, если текущее множество является надмножеством.</returns>
        /// <exception cref="ArgumentNullException">Коллекция равна <c>null</c>.</exception>
        public bool IsSupersetOf(IEnumerable<TItem> other)
        {
            CheckOther(other, "IsSupersetOf");

            if (other is ICollection<TItem> otherAsCollection)
            {
                if (otherAsCollection.Count == 0)
                {
                    return true;
                }

                if (other is HashSetArray<TItem> otherAsSet && AreEqualityComparersEqual(this, otherAsSet))
                {
                    if (otherAsSet.Count > _count)
                    {
                        return false;
                    }
                }
            }

            return ContainsAllElements(other);
        }

        /// <summary>
        /// Проверка, что текущее множество является строгим надмножеством другой коллекции.
        /// </summary>
        /// <param name="other">Коллекция для сравнения.</param>
        /// <returns>Значение <c>true</c>, если текущее множество является строгим надмножеством.</returns>
        /// <exception cref="ArgumentNullException">Коллекция равна <c>null</c>.</exception>
        public bool IsProperSupersetOf(IEnumerable<TItem> other)
        {
            CheckOther(other, "IsProperSupersetOf");

            if (_count == 0)
            {
                return false;
            }

            if (other is ICollection<TItem> otherAsCollection)
            {
                if (otherAsCollection.Count == 0)
                {
                    return true;
                }

                if (other is HashSetArray<TItem> otherAsSet && AreEqualityComparersEqual(this, otherAsSet))
                {
                    if (otherAsSet.Count >= _count)
                    {
                        return false;
                    }

                    return ContainsAllElements(otherAsSet);
                }
            }

            var otherSet = new HashSet<TItem>(other, _comparer);
            if (_count <= otherSet.Count)
            {
                return false;
            }

            foreach (var item in otherSet)
            {
                if (!Contains(item))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Проверка, что множества имеют хотя бы один общий элемент.
        /// </summary>
        /// <param name="other">Коллекция для сравнения.</param>
        /// <returns>Значение <c>true</c>, если найден хотя бы один общий элемент.</returns>
        /// <exception cref="ArgumentNullException">Коллекция равна <c>null</c>.</exception>
        public bool Overlaps(IEnumerable<TItem> other)
        {
            CheckOther(other, "Overlaps");

            if (_count == 0)
            {
                return false;
            }

            foreach (var element in other)
            {
                if (Contains(element))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Проверка равенства множеств без учета порядка и дубликатов.
        /// </summary>
        /// <param name="other">Коллекция для сравнения.</param>
        /// <returns>Значение <c>true</c>, если множества содержат одинаковые элементы.</returns>
        /// <exception cref="ArgumentNullException">Коллекция равна <c>null</c>.</exception>
        public bool SetEquals(IEnumerable<TItem> other)
        {
            CheckOther(other, "SetEquals");

            if (other is HashSetArray<TItem> otherAsSet && AreEqualityComparersEqual(this, otherAsSet))
            {
                if (_count != otherAsSet.Count)
                {
                    return false;
                }

                return ContainsAllElements(otherAsSet);
            }

            if (other is ICollection<TItem> otherAsCollection && _count == 0 && otherAsCollection.Count > 0)
            {
                return false;
            }

            var otherSet = new HashSet<TItem>(other, _comparer);
            if (_count != otherSet.Count)
            {
                return false;
            }

            foreach (var item in this)
            {
                if (!otherSet.Contains(item))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Копирование элементов множества в массив.
        /// </summary>
        /// <param name="array">Целевой массив.</param>
        /// <exception cref="ArgumentNullException">Массив равен <c>null</c>.</exception>
        public void CopyTo(TItem[] array)
        {
            CopyTo(array, 0, _count);
        }

        /// <summary>
        /// Копирование указанного числа элементов множества в массив.
        /// </summary>
        /// <param name="array">Целевой массив.</param>
        /// <param name="arrayIndex">Начальный индекс в целевом массиве.</param>
        /// <param name="count">Количество копируемых элементов.</param>
        /// <exception cref="ArgumentNullException">Массив равен <c>null</c>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Индекс или количество меньше нуля.</exception>
        /// <exception cref="ArgumentException">В массиве недостаточно места для копирования.</exception>
        public void CopyTo(TItem[] array, int arrayIndex, int count)
        {
            if (array == null)
            {
                throw new ArgumentNullException(nameof(array),
                    "Array <array> cannot be <null>. Code: HashSetArray.CopyTo.ArrayNull.");
            }

            if (arrayIndex < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(arrayIndex), arrayIndex,
                    "Index <arrayIndex> cannot be negative. Code: HashSetArray.CopyTo.IndexNegative.");
            }

            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count,
                    "Count <count> cannot be negative. Code: HashSetArray.CopyTo.CountNegative.");
            }

            if (arrayIndex > array.Length || count > array.Length - arrayIndex)
            {
                throw new ArgumentException(
                    "The index <arrayIndex> and count <count> exceed the length of <array>. Code: HashSetArray.CopyTo.InvalidRange.");
            }

            if (count == 0 || _count == 0 || _slots == null)
            {
                return;
            }

            var numCopied = 0;
            for (var i = 0; i < _lastIndex && numCopied < count; i++)
            {
                if (_slots[i]._hashCode >= 0)
                {
                    array[arrayIndex + numCopied] = _slots[i]._value;
                    numCopied++;
                }
            }
        }

        /// <summary>
        /// Удаление элементов, удовлетворяющих указанному предикату.
        /// </summary>
        /// <param name="match">Предикат отбора удаляемых элементов.</param>
        /// <returns>Количество удаленных элементов.</returns>
        /// <exception cref="ArgumentNullException">Предикат равен <c>null</c>.</exception>
        public int RemoveWhere(Predicate<TItem> match)
        {
            if (match == null)
            {
                throw new ArgumentNullException(nameof(match),
                    "Predicate <match> cannot be <null>. Code: HashSetArray.RemoveWhere.MatchNull.");
            }

            if (_slots == null)
            {
                return 0;
            }

            var numRemoved = 0;
            for (var i = 0; i < _lastIndex; i++)
            {
                if (_slots[i]._hashCode >= 0)
                {
                    // Значение сохраняется на случай, если предикат или Remove изменят слот.
                    var value = _slots[i]._value;
                    if (match(value) && Remove(value))
                    {
                        numRemoved++;
                    }
                }
            }

            return numRemoved;
        }

        /// <summary>
        /// Уменьшение емкости множества до ближайшего простого числа, не меньшего числа элементов.
        /// </summary>
        /// <remarks>
        /// Если множество пустое, внутренние массивы освобождаются.
        /// Для полной очистки памяти вызовите <see cref="Clear"/>, затем <see cref="TrimExcess"/>.
        /// </remarks>
        public void TrimExcess()
        {
            if (_count == 0)
            {
                _buckets = null;
                _slots = null;
                _lastIndex = 0;
                _freeList = -1;
                _version++;
            }
            else
            {
                var newSize = XHashHelpers.GetPrime(_count);
                var newSlots = new Slot[newSize];
                var newBuckets = new int[newSize];
                var newIndex = 0;
                var slots = _slots!;

                for (var i = 0; i < _lastIndex; i++)
                {
                    if (slots[i]._hashCode >= 0)
                    {
                        newSlots[newIndex] = slots[i];

                        var bucket = newSlots[newIndex]._hashCode % newSize;
                        newSlots[newIndex]._next = newBuckets[bucket] - 1;
                        newBuckets[bucket] = newIndex + 1;

                        newIndex++;
                    }
                }

                _lastIndex = newIndex;
                _slots = newSlots;
                _buckets = newBuckets;
                _freeList = -1;
                _version++;
            }
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Проверка, что коллекция для операции над множеством задана.
        /// </summary>
        /// <param name="other">Проверяемая коллекция.</param>
        /// <param name="methodName">Имя вызывающего метода для кода ошибки.</param>
        private static void CheckOther(IEnumerable<TItem> other, string methodName)
        {
            if (other == null)
            {
                throw new ArgumentNullException(nameof(other),
                    $"Collection <other> cannot be <null>. Code: HashSetArray.{methodName}.OtherNull.");
            }
        }

        /// <summary>
        /// Копирование данных из другого множества с тем же типом элементов и компаратором.
        /// </summary>
        /// <param name="source">Исходное множество.</param>
        private void CopyFrom(HashSetArray<TItem> source)
        {
            var count = source._count;
            if (count == 0)
            {
                return;
            }

            var capacity = source._buckets!.Length;
            var threshold = XHashHelpers.ExpandPrime(count + 1);

            if (threshold >= capacity)
            {
                _buckets = (int[])source._buckets.Clone();
                _slots = (Slot[])source._slots!.Clone();
                _lastIndex = source._lastIndex;
                _freeList = source._freeList;
            }
            else
            {
                var lastIndex = source._lastIndex;
                var slots = source._slots!;
                Initialize(count);
                var index = 0;
                for (var i = 0; i < lastIndex; ++i)
                {
                    var hashCode = slots[i]._hashCode;
                    if (hashCode >= 0)
                    {
                        AddValue(index, hashCode, slots[i]._value);
                        ++index;
                    }
                }
                _lastIndex = index;
            }

            _count = count;
        }

        /// <summary>
        /// Инициализация массивов корзин и слотов по ближайшему простому числу, не меньшему указанной емкости.
        /// </summary>
        /// <param name="capacity">Требуемая емкость.</param>
        private void Initialize(int capacity)
        {
            var size = XHashHelpers.GetPrime(capacity);
            _buckets = new int[size];
            _slots = new Slot[size];
        }

        /// <summary>
        /// Увеличение емкости хеш-таблицы без дефрагментации слотов.
        /// </summary>
        /// <exception cref="InvalidOperationException">Емкость больше увеличить нельзя.</exception>
        private void IncreaseCapacity()
        {
            var newSize = XHashHelpers.ExpandPrime(_count);
            if (newSize <= _count)
            {
                throw new InvalidOperationException(
                    "HashSet capacity overflow. Code: HashSetArray.IncreaseCapacity.Overflow.");
            }

            SetCapacity(newSize, false);
        }

        /// <summary>
        /// Перестроение таблицы под новый размер, который должен быть простым числом.
        /// </summary>
        /// <param name="newSize">Новый размер таблицы.</param>
        /// <param name="forceNewHashCodes">Признак принудительного пересчета хеш-кодов.</param>
        private void SetCapacity(int newSize, bool forceNewHashCodes)
        {
            var newSlots = new Slot[newSize];
            if (_slots != null)
            {
                Array.Copy(_slots, 0, newSlots, 0, _lastIndex);
            }

            if (forceNewHashCodes)
            {
                for (var i = 0; i < _lastIndex; i++)
                {
                    if (newSlots[i]._hashCode != -1)
                    {
                        newSlots[i]._hashCode = InternalGetHashCode(newSlots[i]._value);
                    }
                }
            }

            var newBuckets = new int[newSize];
            for (var i = 0; i < _lastIndex; i++)
            {
                // Свободные слоты в цепочки не включаются.
                if (newSlots[i]._hashCode >= 0)
                {
                    var bucket = newSlots[i]._hashCode % newSize;
                    newSlots[i]._next = newBuckets[bucket] - 1;
                    newBuckets[bucket] = i + 1;
                }
            }

            _slots = newSlots;
            _buckets = newBuckets;
        }

        /// <summary>
        /// Добавление элемента, если он еще отсутствует во множестве.
        /// </summary>
        /// <param name="value">Добавляемое значение.</param>
        /// <returns>Значение <c>true</c>, если элемент был добавлен.</returns>
        private bool AddIfNotPresent(in TItem value)
        {
            if (_buckets == null || _slots == null)
            {
                Initialize(0);
            }

            var buckets = _buckets!;
            var slots = _slots!;
            var hashCode = InternalGetHashCode(value);
            var bucket = hashCode % buckets.Length;

            for (var i = buckets[bucket] - 1; i >= 0; i = slots[i]._next)
            {
                if (slots[i]._hashCode == hashCode && _comparer.Equals(slots[i]._value, value))
                {
                    return false;
                }
            }

            int index;
            if (_freeList >= 0)
            {
                index = _freeList;
                _freeList = slots[index]._next;
            }
            else
            {
                if (_lastIndex == slots.Length)
                {
                    IncreaseCapacity();
                    buckets = _buckets!;
                    slots = _slots!;
                    bucket = hashCode % buckets.Length;
                }

                index = _lastIndex;
                _lastIndex++;
            }

            slots[index]._hashCode = hashCode;
            slots[index]._value = value;
            slots[index]._next = buckets[bucket] - 1;
            buckets[bucket] = index + 1;
            _count++;
            _version++;

            return true;
        }

        /// <summary>
        /// Запись элемента в известный слот с известным хеш-кодом при копировании из другого множества.
        /// </summary>
        /// <param name="index">Индекс слота.</param>
        /// <param name="hashCode">Хеш-код элемента.</param>
        /// <param name="value">Записываемое значение.</param>
        private void AddValue(int index, int hashCode, in TItem value)
        {
            var buckets = _buckets!;
            var slots = _slots!;
            var bucket = hashCode % buckets.Length;

            slots[index]._hashCode = hashCode;
            slots[index]._value = value;
            slots[index]._next = buckets[bucket] - 1;
            buckets[bucket] = index + 1;
        }

        /// <summary>
        /// Проверка, что текущее множество содержит все элементы другой коллекции.
        /// </summary>
        /// <param name="other">Проверяемая коллекция.</param>
        /// <returns>Значение <c>true</c>, если все элементы найдены.</returns>
        private bool ContainsAllElements(IEnumerable<TItem> other)
        {
            foreach (var element in other)
            {
                if (!Contains(element))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Проверка подмножества для другого множества с тем же компаратором.
        /// </summary>
        /// <param name="other">Множество для сравнения.</param>
        /// <returns>Значение <c>true</c>, если все элементы текущего множества есть в другом.</returns>
        private bool IsSubsetOfHashSetWithSameEC(HashSetArray<TItem> other)
        {
            foreach (var item in this)
            {
                if (!other.Contains(item))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Пересечение с другим множеством, использующим тот же компаратор.
        /// </summary>
        /// <param name="other">Множество для пересечения.</param>
        private void IntersectWithHashSetWithSameEC(HashSetArray<TItem> other)
        {
            for (var i = 0; i < _lastIndex; i++)
            {
                if (_slots![i]._hashCode >= 0)
                {
                    var item = _slots[i]._value;
                    if (!other.Contains(item))
                    {
                        Remove(item);
                    }
                }
            }
        }

        /// <summary>
        /// Поиск индекса слота указанного элемента.
        /// </summary>
        /// <param name="item">Искомый элемент.</param>
        /// <returns>Индекс слота или -1, если элемент не найден.</returns>
        private int InternalIndexOf(in TItem item)
        {
            if (_buckets == null || _slots == null)
            {
                return -1;
            }

            var hashCode = InternalGetHashCode(item);
            for (var i = _buckets[hashCode % _buckets.Length] - 1; i >= 0; i = _slots[i]._next)
            {
                if (_slots[i]._hashCode == hashCode && _comparer.Equals(_slots[i]._value, item))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Симметрическая разность с множеством без дубликатов и с тем же компаратором.
        /// </summary>
        /// <param name="other">Множество для операции.</param>
        private void SymmetricExceptWithUniqueHashSet(HashSetArray<TItem> other)
        {
            foreach (var item in other)
            {
                if (!Remove(item))
                {
                    AddIfNotPresent(item);
                }
            }
        }

        /// <summary>
        /// Пересечение с произвольной коллекцией.
        /// </summary>
        /// <param name="other">Коллекция для пересечения.</param>
        private void IntersectWithEnumerable(IEnumerable<TItem> other)
        {
            var otherSet = new HashSet<TItem>(other, _comparer);
            var itemsToRemove = new List<TItem>();
            foreach (var item in this)
            {
                if (!otherSet.Contains(item))
                {
                    itemsToRemove.Add(item);
                }
            }

            foreach (var item in itemsToRemove)
            {
                Remove(item);
            }
        }

        /// <summary>
        /// Симметрическая разность с произвольной коллекцией.
        /// </summary>
        /// <param name="other">Коллекция для операции.</param>
        private void SymmetricExceptWithEnumerable(IEnumerable<TItem> other)
        {
            var otherSet = new HashSet<TItem>(other, _comparer);
            var itemsToRemove = new List<TItem>();
            var itemsToAdd = new List<TItem>();

            foreach (var item in this)
            {
                if (otherSet.Contains(item))
                {
                    itemsToRemove.Add(item);
                }
            }

            foreach (var item in otherSet)
            {
                if (!Contains(item))
                {
                    itemsToAdd.Add(item);
                }
            }

            foreach (var item in itemsToRemove)
            {
                Remove(item);
            }

            foreach (var item in itemsToAdd)
            {
                Add(item);
            }
        }

        /// <summary>
        /// Копирование элементов множества в новый массив.
        /// </summary>
        /// <returns>Массив элементов множества.</returns>
        internal TItem[] ToArray()
        {
            var newArray = new TItem[Count];
            CopyTo(newArray);
            return newArray;
        }

        /// <summary>
        /// Сравнение двух множеств с учетом указанного компаратора.
        /// </summary>
        /// <param name="set1">Первое множество.</param>
        /// <param name="set2">Второе множество.</param>
        /// <param name="comparer">Компаратор сравнения элементов.</param>
        /// <returns>Значение <c>true</c>, если множества содержат одинаковые элементы.</returns>
        /// <remarks>
        /// Если множества используют разные компараторы, равенство проверяется в обе стороны,
        /// потому что хеширование зависит от компаратора каждого множества.
        /// </remarks>
        internal static bool HashSetEquals(HashSetArray<TItem>? set1, HashSetArray<TItem>? set2, IEqualityComparer<TItem>? comparer)
        {
            if (set1 == null)
            {
                return set2 == null;
            }

            if (set2 == null)
            {
                return false;
            }

            comparer ??= EqualityComparer<TItem>.Default;

            if (AreEqualityComparersEqual(set1, set2))
            {
                if (set1.Count != set2.Count)
                {
                    return false;
                }

                foreach (var item in set2)
                {
                    if (!set1.Contains(item))
                    {
                        return false;
                    }
                }

                return true;
            }

            var set1Lookup = new HashSet<TItem>(set1, comparer);
            var set2Lookup = new HashSet<TItem>(set2, comparer);
            if (set1Lookup.Count != set2Lookup.Count)
            {
                return false;
            }

            foreach (var item in set1Lookup)
            {
                if (!set2Lookup.Contains(item))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Проверка, что два множества используют одинаковые компараторы равенства.
        /// </summary>
        /// <param name="set1">Первое множество.</param>
        /// <param name="set2">Второе множество.</param>
        /// <returns>Значение <c>true</c>, если компараторы равны.</returns>
        private static bool AreEqualityComparersEqual(HashSetArray<TItem> set1, HashSetArray<TItem> set2)
        {
            return set1.Comparer.Equals(set2.Comparer);
        }

        /// <summary>
        /// Получение хеш-кода элемента с защитой от компараторов, которые не принимают <c>null</c>.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <returns>Хеш-код элемента.</returns>
        private int InternalGetHashCode(in TItem item)
        {
            if (item == null)
            {
                return 0;
            }

            return _comparer.GetHashCode(item) & Lower31BitMask;
        }
        #endregion
    }
    /**@}*/
}
