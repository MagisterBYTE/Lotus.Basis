using System;
using System.Collections;

namespace Lotus.Core
{
    public partial class ListArray<TItem>
    {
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
            EnsureContiguous();

            return Array.IndexOf(_arrayOfItems, value, 0, _count) > -1;
        }

        /// <summary>
        /// Получение индекса элемента в списке.
        /// </summary>
        /// <param name="value">Элемент.</param>
        /// <returns>Индекс элемента в списке.</returns>
        public int IndexOf(object? value)
        {
            EnsureContiguous();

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
            EnsureContiguous();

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
    }
}
