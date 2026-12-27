using System;

namespace Lotus.Core
{
    /** \addtogroup CoreCollections
	*@{*/
    /// <summary>
    /// Двусторонняя очередь на основе массива.
    /// </summary>
    /// <remarks>
    /// Реализация двусторонней очереди на основе массива, с полной поддержкой функциональности <see cref="ListArray{TItem}"/>
    /// с учетом особенности реализации двусторонней очереди
    /// </remarks>
    /// <typeparam name="TItem">Тип элемента очереди.</typeparam>
    [Serializable]
    public class DequeArray<TItem> : ListArray<TItem>
    {
        #region Fields
        // Основные параметры
        protected internal int _startOffset;
        #endregion

        #region Properties
        //
        // ОСНОВНЫЕ ПАРАМЕТРЫ
        //
        /// <summary>
        /// Начальное смещение для формирование очереди.
        /// </summary>
        public int StartOffset
        {
            get { return _startOffset; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует данные двусторонней очереди предустановленными данными.
        /// </summary>
        public DequeArray()
            : base(INIT_MAX_COUNT)
        {
            _startOffset = INIT_MAX_COUNT / 2;
        }

        /// <summary>
        /// Конструктор инициализирует данные двусторонней очереди указанными данными.
        /// </summary>
        /// <param name="maxCount">Максимальное количество элементов.</param>
        public DequeArray(int maxCount)
            : base(maxCount)
        {
            _startOffset = maxCount / 2;
        }
        #endregion

        #region Indexer
        /// <summary>
        /// Индексация элементов очереди.
        /// </summary>
        /// <param name="index">Индекс элемента.</param>
        /// <returns>Элемент очереди.</returns>
        new public TItem this[int index]
        {
            get
            {
                var item = _arrayOfItems[(_startOffset + index) % _maxCount];
                if (item == null)
                {
                    throw new InvalidOperationException("Item at index is null");
                }
                return item;
            }
            set
            {
                _arrayOfItems[(_startOffset + index) % _maxCount] = value;
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Получение элемента очереди по индексу.
        /// </summary>
        /// <param name="index">Индекс элемента очереди.</param>
        /// <returns>Элемент очереди.</returns>
        public TItem GetElement(int index)
        {
            var item = _arrayOfItems[(_startOffset + index) % _maxCount];
            if (item == null)
            {
                throw new InvalidOperationException("Item at index is null");
            }
            return item;
        }

        /// <summary>
        /// Добавление элемента в начало очереди.
        /// </summary>
        /// <param name="item">Элемент.</param>
        public void AddFront(in TItem item)
        {
            EnsureCapacity(_count + 1);

            // Уменьшаем индекс начала очереди, с нулевого индекса переходим в конец массива
            _startOffset = (_startOffset == 0 ? _maxCount : _startOffset) - 1;
            _arrayOfItems[_startOffset] = item;
            _count++;
        }

        /// <summary>
        /// Добавление элемента в конец очереди.
        /// </summary>
        /// <param name="item">Элемент.</param>
        public void AddBack(in TItem item)
        {
            EnsureCapacity(_count + 1);

            _arrayOfItems[(_startOffset + _count) % _maxCount] = item;
            _count++;
        }

        /// <summary>
        /// Размещение элементов в массиве подряд, начиная с нулевого индекса.
        /// </summary>
        protected override void EnsureContiguous()
        {
            if (_startOffset == 0)
            {
                return;
            }

            LinearizeRing(_startOffset);
            _startOffset = 0;
        }

        /// <summary>
        /// Взятие и удаление элемента из начала очереди.
        /// </summary>
        /// <returns>Элемент.</returns>
        public TItem? RemoveFront()
        {
            if (_count > 0)
            {
                var item = _arrayOfItems[_startOffset];
                _arrayOfItems[_startOffset] = default;
                _startOffset = (_startOffset + 1) % _maxCount;
                _count--;
                return item;
            }
            else
            {
                throw new InvalidOperationException("Cannot remove element from empty deque");
            }
        }

        /// <summary>
        /// Взятие и удаление элемента из конца очереди.
        /// </summary>
        /// <returns>Элемент.</returns>
        public TItem? RemoveBack()
        {
            if (_count > 0)
            {
                _count--;
                var index = (_startOffset + _count) % _maxCount;
                var item = _arrayOfItems[index];
                _arrayOfItems[index] = default;

                return item;
            }
            else
            {
                throw new InvalidOperationException("Cannot remove element from empty deque");
            }
        }

        /// <summary>
        /// Взятие элемента начала очереди (без его удаления).
        /// </summary>
        /// <returns>Элемент.</returns>
        public TItem? PeekFront()
        {
            if (_count > 0)
            {
                return _arrayOfItems[_startOffset];
            }
            else
            {
                throw new InvalidOperationException("Cannot peek element from empty deque");
            }
        }

        /// <summary>
        /// Взятие элемента конца очереди (без его удаления).
        /// </summary>
        /// <returns>Элемент.</returns>
        public TItem? PeekBack()
        {
            if (_count > 0)
            {
                return _arrayOfItems[(_startOffset + _count - 1) % _maxCount];
            }
            else
            {
                throw new InvalidOperationException("Cannot peek element from empty deque");
            }
        }

        /// <summary>
        /// Проверка на наличие элемента в очереди.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <returns>Статус наличия.</returns>
        public new bool Contains(in TItem item)
        {
            var index = _startOffset;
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
            ClearRing(_startOffset);
            _startOffset = _maxCount / 2;
        }
        #endregion
    }
    /**@}*/
}