using System;
using System.Collections.Generic;
using System.Reflection;

namespace Lotus.Core
{
    public partial class ListArray<TItem>
    {
        #region Search methods
        /// <summary>
        /// Проверка на наличие элемента в списке.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <returns>Статус наличия.</returns>
        public bool Contains(in TItem? item)
        {
            EnsureContiguous();

            return Array.IndexOf(_arrayOfItems, item, 0, _count) != -1;
        }

        /// <summary>
        /// Поиск с начала списка индекса указанного элемента.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <returns>Индекс элемента.</returns>
        public int IndexOf(in TItem? item)
        {
            EnsureContiguous();

            return Array.IndexOf(_arrayOfItems, item, 0, _count);
        }

        /// <summary>
        /// Поиск с конца списка индекса указанного элемента.
        /// </summary>
        /// <param name="item">Элемент.</param>
        /// <returns>Индекс элемента.</returns>
        public int LastIndexOf(in TItem? item)
        {
            EnsureContiguous();

            return _count == 0 ? -1 : Array.LastIndexOf(_arrayOfItems, item, _count - 1, _count);
        }

        /// <summary>
        /// Поиск с начала списка индекса элемента удовлетворяющему указанному предикату.
        /// </summary>
        /// <param name="match">Предикат.</param>
        /// <returns>Индекс элемента.</returns>
        public int Find(Predicate<TItem?> match)
        {
            EnsureContiguous();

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
            EnsureContiguous();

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
            EnsureContiguous();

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
            EnsureContiguous();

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
            EnsureContiguous();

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
            EnsureContiguous();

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
            EnsureContiguous();

            for (var i = 0; i < _count; i++)
            {
                onVisitor(_arrayOfItems[i]);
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
            EnsureContiguous();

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
            EnsureContiguous();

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
            EnsureContiguous();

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
            EnsureContiguous();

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
            EnsureContiguous();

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
            EnsureContiguous();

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
            EnsureContiguous();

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
            EnsureContiguous();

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
    }
}
