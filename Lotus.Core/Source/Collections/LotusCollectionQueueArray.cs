using System;

namespace Lotus.Core
{
    /** \addtogroup CoreCollections
	*@{*/
    /// <summary>
    /// Очередь на основе массива.
    /// </summary>
    /// <remarks>
    /// Реализация очереди на основе массива, с полной поддержкой функциональности <see cref="ListArray{TItem}"/>
    /// с учетом особенности реализации очереди
    /// </remarks>
    /// <typeparam name="TItem">Тип элемента очереди.</typeparam>
    [Serializable]
    public class QueueArray<TItem> : ListArray<TItem>
    {
        #region Properties
        //
        // ОСНОВНЫЕ ПАРАМЕТРЫ
        //
        /// <summary>
        /// Индекс текущего элемента в начале(голове) очереди.
        /// </summary>
        public int Head
        {
            get { return _ringStart; }
        }

        /// <summary>
        /// Индекс текущего добавленного элемента в конец(хвост) очереди.
        /// </summary>
        public int Tail
        {
            get { return _count == 0 ? -1 : (_ringStart + _count - 1) % _maxCount; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует данные очереди предустановленными данными.
        /// </summary>
        public QueueArray()
            : base(INIT_MAX_COUNT)
        {
        }

        /// <summary>
        /// Конструктор инициализирует данные очереди указанными данными.
        /// </summary>
        /// <param name="maxCount">Максимальное количество элементов.</param>
        public QueueArray(int maxCount)
            : base(maxCount)
        {
        }
        #endregion

        #region Indexer
        /// <summary>
        /// Индексация элементов очереди.
        /// </summary>
        /// <param name="index">Индекс элемента.</param>
        /// <returns>Элемент очереди.</returns>
        new public TItem? this[int index]
        {
            get { return _arrayOfItems[(_ringStart + index) % _maxCount]; }
            set
            {
                var position = (_ringStart + index) % _maxCount;
                var oldItem = _arrayOfItems[position];
                _arrayOfItems[position] = value;

                NotifyReplaced(oldItem, value, index);
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Получение элемента очереди по индексу.
        /// </summary>
        /// <param name="index">Индекс элемента очереди.</param>
        /// <returns>Элемент очереди.</returns>
        public TItem? GetElement(int index)
        {
            return _arrayOfItems[(_ringStart + index) % _maxCount];
        }

        /// <summary>
        /// Добавление элемента в конец очереди.
        /// </summary>
        /// <param name="item">Элемент.</param>
        public void Enqueue(in TItem? item)
        {
            var oldMaxCount = _maxCount;
            EnsureCapacity(_count + 1);

            _arrayOfItems[(_ringStart + _count) % _maxCount] = item;
            _count++;

            NotifyAdded(item, _count - 1, oldMaxCount);
        }

        /// <summary>
        /// Взятие и удаление элемента из головы очереди.
        /// </summary>
        /// <returns>Элемент.</returns>
        public TItem? Dequeue()
        {
            if (_count > 0)
            {
                var item = _arrayOfItems[_ringStart];
                _arrayOfItems[_ringStart] = default;
                _ringStart = (_ringStart + 1) % _maxCount;
                _count--;

                NotifyRemoved(item, 0);
                return item;
            }
            else
            {
                throw new InvalidOperationException("Cannot dequeue element from empty queue");
            }
        }

        /// <summary>
        /// Взятие элемента из головы очереди (без его удаления).
        /// </summary>
        /// <returns>Элемент.</returns>
        public TItem? Peek()
        {
            if (_count > 0)
            {
                return _arrayOfItems[_ringStart];
            }
            else
            {
                throw new InvalidOperationException("Cannot peek element from empty queue");
            }
        }

        /// <summary>
        /// Проверка на наличие элемента в очереди.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <returns>Статус наличия.</returns>
        public new bool Contains(in TItem? item)
        {
            var index = _ringStart;
            var count = _count;

            while (count-- > 0)
            {
                var currentItem = _arrayOfItems[index];
                if (EqualityComparerDefault.Equals(currentItem, item))
                {
                    return true;
                }
                index = (index + 1) % _maxCount;
            }

            return false;
        }
        #endregion
    }
    /**@}*/
}