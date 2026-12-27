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
        #region Fields
        // Основные параметры
        protected internal int _head;
        protected internal int _tail;
        #endregion

        #region Properties
        //
        // ОСНОВНЫЕ ПАРАМЕТРЫ
        //
        /// <summary>
        /// Индекс текущего элемента в начале(голове) очереди.
        /// </summary>
        public int Head
        {
            get { return _head; }
        }

        /// <summary>
        /// Индекс текущего добавленного элемента в конец(хвост) очереди.
        /// </summary>
        public int Tail
        {
            get { return _tail; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует данные очереди предустановленными данными.
        /// </summary>
        public QueueArray()
            : base(INIT_MAX_COUNT)
        {
            _head = 0;
            _tail = -1;
        }

        /// <summary>
        /// Конструктор инициализирует данные очереди указанными данными.
        /// </summary>
        /// <param name="maxCount">Максимальное количество элементов.</param>
        public QueueArray(int maxCount)
            : base(maxCount)
        {
            _head = 0;
            _tail = -1;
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
            get { return _arrayOfItems[(_head + index) % _maxCount]; }
            set
            {
                _arrayOfItems[(_head + index) % _maxCount] = value;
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
            return _arrayOfItems[(_head + index) % _maxCount];
        }

        /// <summary>
        /// Добавление элемента в конец очереди.
        /// </summary>
        /// <param name="item">Элемент.</param>
        public void Enqueue(in TItem? item)
        {
            EnsureCapacity(_count + 1);

            _tail = (_head + _count) % _maxCount;
            _arrayOfItems[_tail] = item;
            _count++;
        }

        /// <summary>
        /// Размещение элементов в массиве подряд, начиная с нулевого индекса.
        /// </summary>
        protected override void EnsureContiguous()
        {
            if (_head == 0)
            {
                return;
            }

            LinearizeRing(_head);
            _head = 0;
            _tail = _count - 1;
        }

        /// <summary>
        /// Взятие и удаление элемента из головы очереди.
        /// </summary>
        /// <returns>Элемент.</returns>
        public TItem? Dequeue()
        {
            if (_count > 0)
            {
                var item = _arrayOfItems[_head];
                _arrayOfItems[_head] = default;
                _head = (_head + 1) % _maxCount;
                _count--;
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
                return _arrayOfItems[_head];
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
            var index = _head;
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

        /// <summary>
        /// Очистка очереди.
        /// </summary>
        public new void Clear()
        {
            ClearRing(_head);
            _head = 0;
            _tail = -1;
        }
        #endregion
    }
    /**@}*/
}