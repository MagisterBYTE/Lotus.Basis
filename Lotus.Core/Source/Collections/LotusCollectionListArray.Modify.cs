using System;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace Lotus.Core
{
    public partial class ListArray<TItem>
    {
        #region Add methods
        /// <summary>
        /// Добавление элемента.
        /// </summary>
        /// <param name="item">Элемент.</param>
        public void Add(in TItem? item)
        {
            EnsureContiguous();

            var oldMaxCount = _maxCount;
            EnsureCapacity(_count + 1);

            _arrayOfItems[_count] = item;
            _count++;

            NotifyAdded(item, _count - 1, oldMaxCount);
        }

        /// <summary>
        /// Дублирование последнего элемента и его добавление.
        /// </summary>
        /// <exception cref="NotSupportedException">Выбрасывается, если ссылочный тип элемента не поддерживает копирование.</exception>
        public void AddDuplicateLastItem()
        {
            EnsureContiguous();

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
            AddItems((IList<TItem>)items);
        }

        /// <summary>
        /// Добавление элементов.
        /// </summary>
        /// <param name="items">Элементы.</param>
        public void AddItems(IList<TItem> items)
        {
            EnsureContiguous();

            var oldCount = _count;
            var oldMaxCount = _maxCount;

            // Количество сохраняем заранее, так как может быть передан сам список
            var count = items.Count;

            EnsureCapacity(checked(_count + count));
            items.CopyTo(_arrayOfItems!, oldCount);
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

            EnsureContiguous();

            var oldMaxCount = _maxCount;
            EnsureCapacity(_count + 1);

            Array.Copy(_arrayOfItems, index, _arrayOfItems, index + 1, _count - index);
            _arrayOfItems[index] = item;
            _count++;

            NotifyAdded(item, index, oldMaxCount);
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
            InsertItems(index, (IList<TItem>)items);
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

            EnsureContiguous();

            var count = items.Count;
            if (ReferenceEquals(items, this))
            {
                // Сдвиг элементов изменил бы источник, поэтому вставляем копию
                var copy = new TItem[count];
                CopyTo(copy, 0);
                items = copy;
            }

            var oldCount = _count;
            var oldMaxCount = _maxCount;

            EnsureCapacity(checked(_count + count));
            Array.Copy(_arrayOfItems, index, _arrayOfItems, index + count, _count - index);
            items.CopyTo(_arrayOfItems!, index);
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
            EnsureContiguous();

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
            EnsureContiguous();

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

            EnsureContiguous();
            var item = _arrayOfItems[index];

            _count--;
            Array.Copy(_arrayOfItems, index + 1, _arrayOfItems, index, _count - index);
            _arrayOfItems[_count] = default;

            NotifyRemoved(item, index);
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
            EnsureContiguous();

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
            EnsureContiguous();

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

            // Элементы кольцевого буфера могут продолжаться с начала массива
            var endCount = Math.Min(_count, _maxCount - _ringStart);
            Array.Clear(_arrayOfItems, _ringStart, endCount);
            Array.Clear(_arrayOfItems, 0, _count - endCount);
            _count = 0;
            _ringStart = 0;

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
            AssignItems((IList<TItem>)items);
        }

        /// <summary>
        /// Присвоение новых элементов списку.
        /// </summary>
        /// <param name="items">Элементы.</param>
        public void AssignItems(IList<TItem> items)
        {
            EnsureContiguous();

            var oldCount = _count;
            var oldMaxCount = _maxCount;
            var count = items.Count;

            EnsureCapacity(count);
            items.CopyTo(_arrayOfItems!, 0);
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
            UnionItems((IList<TItem>)items);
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
            EnsureContiguous();

            var existingItems = new HashSet<TItem?>();
            for (var i = 0; i < _count; i++)
            {
                existingItems.Add(_arrayOfItems[i]);
            }

            Reserve(items.Count);
            foreach (var item in items)
            {
                if (existingItems.Add(item))
                {
                    Add(item);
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
            EnsureContiguous();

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
            return DifferenceItems((IList<TItem?>)items);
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
            EnsureContiguous();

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
            EnsureContiguous();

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
            EnsureContiguous();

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
            EnsureContiguous();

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
            EnsureContiguous();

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
            EnsureContiguous();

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
            EnsureContiguous();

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
            EnsureContiguous();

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
            EnsureContiguous();

            IComparer<TItem> comparer = new FunctorComparer(comparison);

            Array.Sort(_arrayOfItems!, 0, _count, comparer);

            if (_isNotify)
            {
                NotifyCollectionReset();
            }
        }
        #endregion
    }
}
