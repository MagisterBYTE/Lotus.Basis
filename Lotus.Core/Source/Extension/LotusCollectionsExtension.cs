using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Lotus.Core
{
    /** \addtogroup CoreExtension
    *@{*/
    /// <summary>
    /// Статический класс, реализующий методы расширений для работы с коллекциями.
    /// Оптимизирован под .NET 10.
    /// </summary>
    public static class XCollectionsExtension
    {
        #region IEnumerable
        /// <summary>
        /// Получение случайного элемента в коллекции.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента коллекции.</typeparam>
        /// <param name="source">Коллекция.</param>
        /// <returns>Случайный элемент или значение по умолчанию, если коллекция пуста или равна <see langword="null"/>.</returns>
        public static TItem? RandomElement<TItem>(this IEnumerable<TItem> source)
        {
            if (source is null)
            {
                return default;
            }

            if (source is IList<TItem> list)
            {
                return list.Count == 0 ? default : list[GetRandomIndex(list.Count)];
            }

            if (source is IReadOnlyList<TItem> readOnlyList)
            {
                return readOnlyList.Count == 0 ? default : readOnlyList[GetRandomIndex(readOnlyList.Count)];
            }

            if (source is ICollection<TItem> collection)
            {
                if (collection.Count == 0)
                {
                    return default;
                }

                return ElementAt(collection, GetRandomIndex(collection.Count));
            }

            // Резервуарная выборка за один проход для ленивых последовательностей
            var result = default(TItem);
            var count = 0;

            foreach (var item in source)
            {
                count++;
                if (GetRandomIndex(count) == 0)
                {
                    result = item;
                }
            }

            return result;
        }

        /// <summary>
        /// Получение случайного индекса в коллекции.
        /// </summary>
        /// <param name="maxValue">Максимальное значение индекса.</param>
        /// <returns>Случайный индекс.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int GetRandomIndex(int maxValue)
        {
#if UNITY_2017_1_OR_NEWER
            return UnityEngine.Random.Range(0, maxValue);
#else
            return Random.Shared.Next(0, maxValue);
#endif
        }

        /// <summary>
        /// Получение элемента коллекции по индексу.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента коллекции.</typeparam>
        /// <param name="collection">Коллекция.</param>
        /// <param name="index">Индекс элемента коллекции.</param>
        /// <returns>Элемент коллекции.</returns>
        private static TItem ElementAt<TItem>(ICollection<TItem> collection, int index)
        {
            var current = 0;
            foreach (var item in collection)
            {
                if (current == index)
                {
                    return item;
                }

                current++;
            }

            return default!;
        }

        /// <summary>
        /// Выполнить действие над каждым элементом коллекции.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента коллекции.</typeparam>
        /// <param name="source">Коллекция.</param>
        /// <param name="onActionItem">Обработчик действия над каждым элементом коллекции.</param>
        /// <returns>Коллекция.</returns>
        public static IEnumerable<TItem> ForEach<TItem>(this IEnumerable<TItem> source, Action<TItem> onActionItem)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(onActionItem);

            foreach (var item in source)
            {
                onActionItem(item);
            }

            return source;
        }

        /// <summary>
        /// Выполнить действие над каждым элементом коллекции с передачей индекса.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента коллекции.</typeparam>
        /// <param name="source">Коллекция.</param>
        /// <param name="onActionItem">Обработчик действия над каждым элементом коллекции.</param>
        /// <returns>Коллекция.</returns>
        public static IEnumerable<TItem> ForEach<TItem>(this IEnumerable<TItem> source, Action<TItem, int> onActionItem)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(onActionItem);

            var index = 0;
            foreach (var item in source)
            {
                onActionItem(item, index);
                index++;
            }

            return source;
        }

        /// <summary>
        /// Проверка на наличие хотя бы одного элемента коллекции указанного типа.
        /// </summary>
        /// <typeparam name="TItem">Искомый тип элемента.</typeparam>
        /// <param name="source">Коллекция.</param>
        /// <returns>Статус наличия элемента.</returns>
        public static bool AnyIs<TItem>(this IEnumerable source) where TItem : class
        {
            ArgumentNullException.ThrowIfNull(source);

            foreach (var item in source)
            {
                if (item is TItem)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Печать элементов коллекции.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента коллекции.</typeparam>
        /// <param name="source">Коллекция.</param>
        /// <param name="onOutputItem">Обработчик вывода (печати) каждого элемента коллекции.</param>
        public static void Print<TItem>(this IEnumerable<TItem> source, Action<string> onOutputItem)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(onOutputItem);

            foreach (var item in source)
            {
                onOutputItem(item?.ToString() ?? "null");
            }
        }

        /// <summary>
        /// Перечисление только не нулевых ссылочных элементов коллекции.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента коллекции.</typeparam>
        /// <param name="source">Коллекция.</param>
        /// <returns>Последовательность ненулевых элементов.</returns>
        public static IEnumerable<TItem> WhereNotNullRef<TItem>(this IEnumerable<TItem?> source)
            where TItem : class
        {
            ArgumentNullException.ThrowIfNull(source);

            return WhereNotNullRefIterator(source);
        }

        /// <summary>
        /// Итератор для перечисления только не нулевых ссылочных элементов коллекции.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента коллекции.</typeparam>
        /// <param name="source">Коллекция.</param>
        /// <returns>Последовательность ненулевых элементов.</returns>
        private static IEnumerable<TItem> WhereNotNullRefIterator<TItem>(IEnumerable<TItem?> source)
            where TItem : class
        {
            foreach (var item in source)
            {
                if (item is not null)
                {
                    yield return item;
                }
            }
        }

        /// <summary>
        /// Перечисление только не нулевых значимых элементов коллекции.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента коллекции.</typeparam>
        /// <param name="source">Коллекция.</param>
        /// <returns>Последовательность распакованных значений.</returns>
        public static IEnumerable<TItem> WhereNotNullValue<TItem>(this IEnumerable<TItem?> source)
            where TItem : struct
        {
            ArgumentNullException.ThrowIfNull(source);

            return WhereNotNullValueIterator(source);
        }

        /// <summary>
        /// Итератор для перечисления только не нулевых значимых элементов коллекции.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента коллекции.</typeparam>
        /// <param name="source">Коллекция.</param>
        /// <returns>Последовательность ненулевых элементов.</returns>
        private static IEnumerable<TItem> WhereNotNullValueIterator<TItem>(IEnumerable<TItem?> source)
            where TItem : struct
        {
            foreach (var item in source)
            {
                if (item.HasValue)
                {
                    yield return item.Value;
                }
            }
        }
        #endregion

        #region IEnumerable<ILotusNameable>
        /// <summary>
        /// Проверка, что коллекция содержит хотя бы один элемент со свойством <see cref="ILotusNameable.Name"/>, равным <paramref name="value"/>.
        /// </summary>
        /// <param name="source">Коллекция.</param>
        /// <param name="value">Искомое значение.</param>
        /// <param name="comparison">Правило сравнения строк.</param>
        /// <returns>Статус поиска.</returns>
        public static bool ContainsName(this IEnumerable<ILotusNameable> source, string value,
            StringComparison comparison = StringComparison.Ordinal)
        {
            ArgumentNullException.ThrowIfNull(source);

            foreach (var item in source)
            {
                if (item is not null && string.Equals(item.Name, value, comparison))
                {
                    return true;
                }
            }

            return false;
        }
        #endregion

        #region ICollection
        /// <summary>
        /// Добавление элемента в коллекцию только в случае его отсутствия.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента коллекции.</typeparam>
        /// <param name="collection">Коллекция.</param>
        /// <param name="element">Элемент.</param>
        /// <returns>Статус успешности добавления.</returns>
        public static bool AddIfNotContains<TItem>(this ICollection<TItem> collection, TItem element)
        {
            ArgumentNullException.ThrowIfNull(collection);

            if (collection.Contains(element))
            {
                return false;
            }

            collection.Add(element);
            return true;
        }
        #endregion

        #region ICollection<String>
        /// <summary>
        /// Преобразование коллекции строк в одну строку текста с указанным разделителем.
        /// </summary>
        /// <param name="source">Коллекция строк.</param>
        /// <param name="separator">Разделитель.</param>
        /// <param name="useSpace">Использовать ли дополнительный пробел после разделителя.</param>
        /// <returns>Объединённая строка.</returns>
        public static string ToTextString(this IEnumerable<string> source, char separator, bool useSpace)
        {
            return ToTextString(source, string.Empty, separator, useSpace);
        }

        /// <summary>
        /// Преобразование коллекции строк в одну строку текста с указанным разделителем.
        /// </summary>
        /// <param name="source">Коллекция строк.</param>
        /// <param name="defaultText">Текст, если коллекция пуста.</param>
        /// <param name="separator">Разделитель.</param>
        /// <param name="useSpace">Использовать ли дополнительный пробел после разделителя.</param>
        /// <returns>Объединённая строка.</returns>
        public static string ToTextString(this IEnumerable<string> source, string defaultText, char separator, bool useSpace)
        {
            if (source is null)
            {
                return defaultText;
            }

            string joined;
            if (useSpace)
            {
                Span<char> separatorBuffer = stackalloc char[2];
                separatorBuffer[0] = separator;
                separatorBuffer[1] = ' ';
                joined = string.Join(new string(separatorBuffer), source);
            }
            else
            {
                joined = string.Join(separator, source);
            }

            if (joined.Length > 0)
            {
                return joined;
            }

            return HasAny(source) ? joined : defaultText;
        }

        /// <summary>
        /// Проверка на наличие хотя бы одного элемента в коллекции.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента коллекции.</typeparam>
        /// <param name="source">Коллекция.</param>
        /// <returns>Статус наличия элемента.</returns>
        private static bool HasAny<TItem>(IEnumerable<TItem> source)
        {
            if (source is ICollection<TItem> collection)
            {
                return collection.Count > 0;
            }

            if (source is IReadOnlyCollection<TItem> readOnlyCollection)
            {
                return readOnlyCollection.Count > 0;
            }

            using var enumerator = source.GetEnumerator();
            return enumerator.MoveNext();
        }
        #endregion

        #region IList
        /// <summary>
        /// Установка элемента списка по индексу с автоматическим увеличением размера при необходимости.
        /// </summary>
        /// <param name="list">Список.</param>
        /// <param name="index">Индекс элемента списка.</param>
        /// <param name="element">Элемент списка.</param>
        /// <param name="fillValue">Значение для заполнения промежуточных слотов при расширении списка.</param>
        public static void SetAt(this IList list, int index, object? element, object? fillValue = null)
        {
            ArgumentNullException.ThrowIfNull(list);
            ArgumentOutOfRangeException.ThrowIfNegative(index);

            if (index < list.Count)
            {
                list[index] = element;
                return;
            }

            while (list.Count < index)
            {
                list.Add(fillValue);
            }

            list.Add(element);
        }

        /// <summary>
        /// Безопасное получение элемента списка по индексу.
        /// </summary>
        /// <remarks>
        /// Если индекс выходит за верхнюю границу списка, возвращается последний элемент.
        /// Если список пуст или индекс меньше 0, возвращается <paramref name="defaultValue"/> без изменения списка.
        /// </remarks>
        /// <param name="list">Список.</param>
        /// <param name="index">Индекс элемента списка.</param>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <returns>Элемент списка или <paramref name="defaultValue"/>.</returns>
        public static object? GetAt(this IList list, int index, object? defaultValue = null)
        {
            ArgumentNullException.ThrowIfNull(list);

            if (list.Count == 0 || index < 0)
            {
                return defaultValue;
            }

            return list[Math.Min(index, list.Count - 1)];
        }

        /// <summary>
        /// Цикличный доступ к индексатору на получение элемента, позволяющий выходить за пределы индекса.
        /// </summary>
        /// <param name="list">Список.</param>
        /// <param name="index">Индекс элемента списка.</param>
        /// <returns>Элемент.</returns>
        public static object? GetLoopedObject(this IList list, int index)
        {
            ArgumentNullException.ThrowIfNull(list);
            if (list.Count == 0) throw new InvalidOperationException("Невозможно получить элемент из пустого списка.");

            return list[NormalizeLoopedIndex(index, list.Count)];
        }

        /// <summary>
        /// Цикличный доступ к индексатору на установку элемента, позволяющий выходить за пределы индекса.
        /// </summary>
        /// <param name="list">Список.</param>
        /// <param name="index">Индекс элемента списка.</param>
        /// <param name="value">Элемент.</param>
        public static void SetLoopedObject(this IList list, int index, object? value)
        {
            ArgumentNullException.ThrowIfNull(list);
            if (list.Count == 0) throw new InvalidOperationException("Невозможно установить элемент в пустой список.");

            list[NormalizeLoopedIndex(index, list.Count)] = value;
        }

        /// <summary>
        /// Перемещение элемента списка вниз (к концу списка с циклическим переходом).
        /// </summary>
        /// <param name="list">Список.</param>
        /// <param name="elementIndex">Индекс перемещаемого элемента.</param>
        public static void MoveObjectDown(this IList list, int elementIndex)
        {
            ArgumentNullException.ThrowIfNull(list);
            if (list.Count <= 1) return;

            SwapObject(list, elementIndex, (elementIndex + 1) % list.Count);
        }

        /// <summary>
        /// Перемещение элемента списка вверх (к началу списка с циклическим переходом).
        /// </summary>
        /// <param name="list">Список.</param>
        /// <param name="elementIndex">Индекс перемещаемого элемента.</param>
        public static void MoveObjectUp(this IList list, int elementIndex)
        {
            ArgumentNullException.ThrowIfNull(list);
            if (list.Count <= 1) return;

            var previous = elementIndex - 1;
            if (previous < 0) previous = list.Count - 1;
            SwapObject(list, elementIndex, previous);
        }

        /// <summary>
        /// Обмен местами элементов списка.
        /// </summary>
        /// <param name="list">Список.</param>
        /// <param name="oldIndex">Старая позиция.</param>
        /// <param name="newIndex">Новая позиция.</param>
        /// <returns>Список.</returns>
        public static IList SwapObject(this IList list, int oldIndex, int newIndex)
        {
            ArgumentNullException.ThrowIfNull(list);

            if (oldIndex != newIndex)
            {
                (list[oldIndex], list[newIndex]) = (list[newIndex], list[oldIndex]);
            }

            return list;
        }

        /// <summary>
        /// Сортировка элементов списка.
        /// </summary>
        /// <param name="list">Список.</param>
        /// <param name="comparer">Компаратор для сравнения элементов списка.</param>
        public static void Sort(this IList list, IComparer comparer)
        {
            ArgumentNullException.ThrowIfNull(list);
            ArgumentNullException.ThrowIfNull(comparer);

            ArrayList.Adapter(list).Sort(comparer);
        }
        #endregion

        #region IList<TItem>
        /// <summary>
        /// Цикличный доступ к индексатору на получение элемента, позволяющий выходить за пределы индекса.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента списка.</typeparam>
        /// <param name="list">Список.</param>
        /// <param name="index">Индекс элемента списка.</param>
        /// <returns>Элемент.</returns>
        public static TItem GetLooped<TItem>(this IList<TItem> list, int index)
        {
            ArgumentNullException.ThrowIfNull(list);
            if (list.Count == 0) throw new InvalidOperationException("Невозможно получить элемент из пустого списка.");

            return list[NormalizeLoopedIndex(index, list.Count)];
        }

        /// <summary>
        /// Цикличный доступ к индексатору на установку элемента, позволяющий выходить за пределы индекса.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента списка.</typeparam>
        /// <param name="list">Список.</param>
        /// <param name="index">Индекс элемента списка.</param>
        /// <param name="value">Элемент.</param>
        public static void SetLooped<TItem>(this IList<TItem> list, int index, in TItem value)
        {
            ArgumentNullException.ThrowIfNull(list);
            if (list.Count == 0) throw new InvalidOperationException("Невозможно установить элемент в пустой список.");

            list[NormalizeLoopedIndex(index, list.Count)] = value;
        }

        /// <summary>
        /// Перемещение элемента списка вниз (к концу списка с циклическим переходом).
        /// </summary>
        /// <typeparam name="TItem">Тип элемента списка.</typeparam>
        /// <param name="list">Список.</param>
        /// <param name="elementIndex">Индекс перемещаемого элемента.</param>
        public static void MoveElementDown<TItem>(this IList<TItem> list, int elementIndex)
        {
            ArgumentNullException.ThrowIfNull(list);
            if (list.Count <= 1) return;

            Swap(list, elementIndex, (elementIndex + 1) % list.Count);
        }

        /// <summary>
        /// Перемещение элемента списка вверх (к началу списка с циклическим переходом).
        /// </summary>
        /// <typeparam name="TItem">Тип элемента списка.</typeparam>
        /// <param name="list">Список.</param>
        /// <param name="elementIndex">Индекс перемещаемого элемента.</param>
        public static void MoveElementUp<TItem>(this IList<TItem> list, int elementIndex)
        {
            ArgumentNullException.ThrowIfNull(list);
            if (list.Count <= 1) return;

            var previous = elementIndex - 1;
            if (previous < 0) previous = list.Count - 1;
            Swap(list, elementIndex, previous);
        }

        /// <summary>
        /// Поиск элемента в списке без упаковки значимых типов.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента списка.</typeparam>
        /// <param name="list">Список.</param>
        /// <param name="element">Искомый элемент.</param>
        /// <returns>Индекс найденного элемента или -1.</returns>
        public static int IndexOf<TItem>(this IList<TItem> list, in TItem element)
        {
            ArgumentNullException.ThrowIfNull(list);

            var comparer = EqualityComparer<TItem>.Default;
            for (var i = 0; i < list.Count; i++)
            {
                if (comparer.Equals(list[i], element))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Проверка на уникальность элементов списка.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента списка.</typeparam>
        /// <param name="list">Список.</param>
        /// <returns>Статус уникальности.</returns>
        public static bool IsUnique<TItem>(this IList<TItem> list)
        {
            ArgumentNullException.ThrowIfNull(list);

            var count = list.Count;
            if (count <= 1)
            {
                return true;
            }

            var comparer = EqualityComparer<TItem>.Default;

            // Для небольших списков избегаем аллокации HashSet
            if (count <= 16)
            {
                for (var i = 0; i < count - 1; i++)
                {
                    var current = list[i];
                    for (var j = i + 1; j < count; j++)
                    {
                        if (comparer.Equals(current, list[j]))
                        {
                            return false;
                        }
                    }
                }

                return true;
            }

            var seen = new HashSet<TItem>(count, comparer);
            for (var i = 0; i < count; i++)
            {
                if (!seen.Add(list[i]))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Поиск элемента в списке.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента списка.</typeparam>
        /// <param name="list">Список.</param>
        /// <param name="element">Искомый элемент.</param>
        /// <returns>Индекс найденного элемента или 0, если элемент не найден.</returns>
        public static int IndexOfOrDefault<TItem>(this IList<TItem> list, in TItem element)
        {
            var index = list.IndexOf(in element);
            return index >= 0 ? index : 0;
        }

        /// <summary>
        /// Проверка на поэлементное равенство двух списков.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента списка.</typeparam>
        /// <param name="list">Первый список.</param>
        /// <param name="other">Второй список.</param>
        /// <returns>Статус равенства элементов списка.</returns>
        public static bool EqualElements<TItem>(this IList<TItem> list, IList<TItem> other)
        {
            if (ReferenceEquals(list, other))
            {
                return true;
            }

            if (list is null || other is null || list.Count != other.Count)
            {
                return false;
            }

            var comparer = EqualityComparer<TItem>.Default;
            for (var i = 0; i < list.Count; i++)
            {
                if (!comparer.Equals(list[i], other[i]))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Получение индекса последнего элемента списка (или -1, если список пуст).
        /// </summary>
        /// <typeparam name="TItem">Тип элемента списка.</typeparam>
        /// <param name="list">Список.</param>
        /// <returns>Индекс последнего элемента списка.</returns>
        public static int LastIndex<TItem>(this IList<TItem> list)
        {
            ArgumentNullException.ThrowIfNull(list);
            return list.Count - 1;
        }

        /// <summary>
        /// Перетасовка элементов списка (алгоритм Фишера — Йетса).
        /// </summary>
        /// <typeparam name="TItem">Тип элемента списка.</typeparam>
        /// <param name="list">Список.</param>
        public static void Shuffle<TItem>(this IList<TItem> list)
        {
            ArgumentNullException.ThrowIfNull(list);

            if (list is TItem[] array)
            {
                ShuffleSpan(array);
                return;
            }

            if (list is List<TItem> typedList)
            {
                ShuffleSpan(CollectionsMarshal.AsSpan(typedList));
                return;
            }

            var n = list.Count;
            while (n > 1)
            {
                n--;
                list.Swap(n, GetRandomIndex(n + 1));
            }
        }

        /// <summary>
        /// Перетасовка элементов среза списка.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента списка.</typeparam>
        /// <param name="span">Срез списка.</param>
        private static void ShuffleSpan<TItem>(Span<TItem> span)
        {
#if UNITY_2017_1_OR_NEWER
            var n = span.Length;
            while (n > 1)
            {
                n--;
                var k = GetRandomIndex(n + 1);
                (span[n], span[k]) = (span[k], span[n]);
            }
#else
            Random.Shared.Shuffle(span);
#endif
        }

        /// <summary>
        /// Обмен местами элементов списка.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента списка.</typeparam>
        /// <param name="list">Список.</param>
        /// <param name="oldIndex">Старая позиция.</param>
        /// <param name="newIndex">Новая позиция.</param>
        /// <returns>Список.</returns>
        public static IList<TItem> Swap<TItem>(this IList<TItem> list, int oldIndex, int newIndex)
        {
            ArgumentNullException.ThrowIfNull(list);

            if (oldIndex != newIndex)
            {
                (list[oldIndex], list[newIndex]) = (list[newIndex], list[oldIndex]);
            }

            return list;
        }

        /// <summary>
        /// Циклическое смещение элементов списка на одну позицию без аллокаций.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента списка.</typeparam>
        /// <param name="list">Список.</param>
        /// <param name="forward">Направление смещения (<see langword="true"/> — вправо/вперёд, <see langword="false"/> — влево/назад).</param>
        /// <returns>Список.</returns>
        public static IList<TItem> Shift<TItem>(this IList<TItem> list, bool forward)
        {
            ArgumentNullException.ThrowIfNull(list);

            var length = list.Count;
            if (length <= 1)
            {
                return list;
            }

            if (list is TItem[] array)
            {
                ShiftSpan(array, forward);
                return list;
            }

            if (list is List<TItem> typedList)
            {
                ShiftSpan(CollectionsMarshal.AsSpan(typedList), forward);
                return list;
            }

            if (forward)
            {
                var last = list[length - 1];
                for (var i = length - 1; i > 0; i--)
                {
                    list[i] = list[i - 1];
                }
                list[0] = last;
            }
            else
            {
                var first = list[0];
                for (var i = 0; i < length - 1; i++)
                {
                    list[i] = list[i + 1];
                }
                list[length - 1] = first;
            }

            return list;
        }

        /// <summary>
        /// Циклическое смещение элементов списка на одну позицию без аллокаций.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента списка.</typeparam>
        /// <param name="span">Срез списка.</param>
        /// <param name="forward">Направление смещения (<see langword="true"/> — вправо/вперёд, <see langword="false"/> — влево/назад).</param>
        private static void ShiftSpan<TItem>(Span<TItem> span, bool forward)
        {
            if (forward)
            {
                var last = span[^1];
                span[..^1].CopyTo(span[1..]);
                span[0] = last;
            }
            else
            {
                var first = span[0];
                span[1..].CopyTo(span);
                span[^1] = first;
            }
        }
        #endregion

        #region IList<Single>
        /// <summary>
        /// Получить индекс элемента отсортированного по возрастанию списка, значение которого наиболее близко к указанному аргументу.
        /// </summary>
        /// <param name="sortedList">Отсортированный по возрастанию список.</param>
        /// <param name="value">Искомое значение.</param>
        /// <returns>Индекс ближайшего элемента или -1, если список пуст.</returns>
        public static int GetNearestIndex(this IList<float> sortedList, float value)
        {
            ArgumentNullException.ThrowIfNull(sortedList);

            var count = sortedList.Count;
            if (count == 0)
            {
                return -1;
            }

            if (count == 1 || value <= sortedList[0])
            {
                return 0;
            }

            if (value >= sortedList[count - 1])
            {
                return count - 1;
            }

            var low = 0;
            var high = count - 1;

            while (low <= high)
            {
                var mid = low + ((high - low) >> 1);
                var midVal = sortedList[mid];

                if (midVal < value)
                {
                    low = mid + 1;
                }
                else if (midVal > value)
                {
                    high = mid - 1;
                }
                else
                {
                    return mid;
                }
            }

            var prevDelta = Math.Abs(value - sortedList[high]);
            var currDelta = Math.Abs(sortedList[low] - value);
            return prevDelta <= currDelta ? high : low;
        }

        /// <summary>
        /// Получить значение элемента отсортированного по возрастанию списка, которое наиболее близко к указанному аргументу.
        /// </summary>
        /// <param name="sortedList">Отсортированный по возрастанию список.</param>
        /// <param name="value">Искомое значение.</param>
        /// <returns>Ближайшее значение.</returns>
        public static float GetNearestValue(this IList<float> sortedList, float value)
        {
            var index = sortedList.GetNearestIndex(value);
            if (index < 0)
            {
                throw new InvalidOperationException("Невозможно найти ближайшее значение в пустом списке.");
            }

            return sortedList[index];
        }

        /// <summary>
        /// Конвертация списка значений вещественных типов в массив вещественных значений двойной точности.
        /// </summary>
        /// <param name="list">Список вещественных значений одинарной точности.</param>
        /// <returns>Массив вещественных значений двойной точности.</returns>
        public static double[] ToDoubleArray(this IList<float> list)
        {
            ArgumentNullException.ThrowIfNull(list);

            var result = new double[list.Count];
            if (list is float[] array)
            {
                for (var i = 0; i < array.Length; i++)
                {
                    result[i] = array[i];
                }

                return result;
            }

            if (list is List<float> typedList)
            {
                var span = CollectionsMarshal.AsSpan(typedList);
                for (var i = 0; i < span.Length; i++)
                {
                    result[i] = span[i];
                }

                return result;
            }

            for (var i = 0; i < list.Count; i++)
            {
                result[i] = list[i];
            }

            return result;
        }
        #endregion

        #region IList<Double>
        /// <summary>
        /// Получить индекс элемента отсортированного по возрастанию списка, значение которого наиболее близко к указанному аргументу.
        /// </summary>
        /// <param name="sortedList">Отсортированный по возрастанию список.</param>
        /// <param name="value">Искомое значение.</param>
        /// <returns>Индекс ближайшего элемента или -1, если список пуст.</returns>
        public static int GetNearestIndex(this IList<double> sortedList, double value)
        {
            ArgumentNullException.ThrowIfNull(sortedList);

            var count = sortedList.Count;
            if (count == 0)
            {
                return -1;
            }

            if (count == 1 || value <= sortedList[0])
            {
                return 0;
            }

            if (value >= sortedList[count - 1])
            {
                return count - 1;
            }

            var low = 0;
            var high = count - 1;

            while (low <= high)
            {
                var mid = low + ((high - low) >> 1);
                var midVal = sortedList[mid];

                if (midVal < value)
                {
                    low = mid + 1;
                }
                else if (midVal > value)
                {
                    high = mid - 1;
                }
                else
                {
                    return mid;
                }
            }

            var prevDelta = Math.Abs(value - sortedList[high]);
            var currDelta = Math.Abs(sortedList[low] - value);
            return prevDelta <= currDelta ? high : low;
        }

        /// <summary>
        /// Получить значение элемента отсортированного по возрастанию списка, которое наиболее близко к указанному аргументу.
        /// </summary>
        /// <param name="sortedList">Отсортированный по возрастанию список.</param>
        /// <param name="value">Искомое значение.</param>
        /// <returns>Ближайшее значение.</returns>
        public static double GetNearestValue(this IList<double> sortedList, double value)
        {
            var index = sortedList.GetNearestIndex(value);
            if (index < 0)
            {
                throw new InvalidOperationException("Невозможно найти ближайшее значение в пустом списке.");
            }

            return sortedList[index];
        }
        #endregion

        #region IList<String>
        /// <summary>
        /// Конвертация списка значений строкового типа в массив целочисленных значений.
        /// </summary>
        /// <param name="list">Список значений строкового типа.</param>
        /// <param name="defaultValue">Значение по умолчанию, если преобразовать не удалось.</param>
        /// <returns>Массив целочисленных значений.</returns>
        public static int[] ToIntArray(this IList<string> list, int defaultValue = 0)
        {
            ArgumentNullException.ThrowIfNull(list);

            var result = new int[list.Count];
            for (var i = 0; i < list.Count; i++)
            {
                result[i] = XNumberConverter.ParseInt(list[i], defaultValue);
            }

            return result;
        }

        /// <summary>
        /// Конвертация списка значений строкового типа в массив вещественных значений одинарной точности.
        /// </summary>
        /// <param name="list">Список значений строкового типа.</param>
        /// <param name="defaultValue">Значение по умолчанию, если преобразовать не удалось.</param>
        /// <returns>Массив вещественных значений одинарной точности.</returns>
        public static float[] ToFloatArray(this IList<string> list, float defaultValue = 0)
        {
            ArgumentNullException.ThrowIfNull(list);

            var result = new float[list.Count];
            for (var i = 0; i < list.Count; i++)
            {
                result[i] = XNumberConverter.ParseSingle(list[i], defaultValue);
            }

            return result;
        }

        /// <summary>
        /// Конвертация списка значений строкового типа в массив вещественных значений двойной точности.
        /// </summary>
        /// <param name="list">Список значений строкового типа.</param>
        /// <param name="defaultValue">Значение по умолчанию, если преобразовать не удалось.</param>
        /// <returns>Массив вещественных значений двойной точности.</returns>
        public static double[] ToDoubleArray(this IList<string> list, double defaultValue = 0)
        {
            ArgumentNullException.ThrowIfNull(list);

            var result = new double[list.Count];
            for (var i = 0; i < list.Count; i++)
            {
                result[i] = XNumberConverter.ParseDouble(list[i], defaultValue);
            }

            return result;
        }

        /// <summary>
        /// Конвертация списка значений строкового типа в массив значений <see cref="Guid"/>.
        /// </summary>
        /// <param name="list">Список значений строкового типа.</param>
        /// <returns>Массив значений <see cref="Guid"/>.</returns>
        public static Guid[] ToGuidArray(this IList<string> list)
        {
            ArgumentNullException.ThrowIfNull(list);

            var result = new Guid[list.Count];
            for (var i = 0; i < list.Count; i++)
            {
                result[i] = Guid.Parse(list[i]);
            }

            return result;
        }
        #endregion

        #region Array
        /// <summary>
        /// Установка элемента массива по индексу с возвратом нового массива при необходимости увеличения его размера.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента массива.</typeparam>
        /// <param name="array">Исходный массив.</param>
        /// <param name="index">Индекс элемента массива.</param>
        /// <param name="element">Элемент массива.</param>
        /// <returns>Исходный или расширенный массив с установленным элементом.</returns>
        public static TItem[] SetAt<TItem>(this TItem[] array, int index, TItem element)
        {
            ArgumentNullException.ThrowIfNull(array);
            ArgumentOutOfRangeException.ThrowIfNegative(index);

            if (index >= array.Length)
            {
                Array.Resize(ref array, index + 1);
            }

            array[index] = element;
            return array;
        }

        /// <summary>
        /// Безопасное получение элемента массива по индексу.
        /// </summary>
        /// <remarks>
        /// В случае если индекс выходит за верхнюю границу массива, возвращается последний элемент.
        /// Если массив пуст или индекс меньше 0, возвращается <paramref name="defaultValue"/>.
        /// </remarks>
        /// <typeparam name="TItem">Тип элемента массива.</typeparam>
        /// <param name="array">Массив.</param>
        /// <param name="index">Индекс элемента массива.</param>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <returns>Элемент массива или <paramref name="defaultValue"/>.</returns>
        public static TItem GetAt<TItem>(this TItem[] array, int index, TItem defaultValue = default!)
        {
            ArgumentNullException.ThrowIfNull(array);

            if (array.Length == 0 || index < 0)
            {
                return defaultValue;
            }

            return array[Math.Min(index, array.Length - 1)];
        }

        /// <summary>
        /// Проверка на нахождение элемента в массиве.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента массива.</typeparam>
        /// <param name="array">Массив.</param>
        /// <param name="element">Элемент.</param>
        /// <returns>Статус нахождения.</returns>
        public static bool ContainsElement<TItem>(this TItem[] array, TItem element)
        {
            ArgumentNullException.ThrowIfNull(array);

            return Array.IndexOf(array, element) >= 0;
        }

        /// <summary>
        /// Получение следующего элемента в массиве (с циклическим переходом).
        /// </summary>
        /// <typeparam name="TItem">Тип элемента массива.</typeparam>
        /// <param name="array">Массив.</param>
        /// <param name="currentElement">Текущий элемент.</param>
        /// <returns>Следующий элемент.</returns>
        public static TItem NextElement<TItem>(this TItem[] array, TItem currentElement)
        {
            if (array is null || array.Length == 0)
            {
                return currentElement;
            }

            if (currentElement is null)
            {
                return array[0];
            }

            var index = Array.IndexOf(array, currentElement) + 1;
            return array[index >= array.Length ? 0 : index];
        }

        /// <summary>
        /// Получение предыдущего элемента в массиве (с циклическим переходом).
        /// </summary>
        /// <typeparam name="TItem">Тип элемента массива.</typeparam>
        /// <param name="array">Массив.</param>
        /// <param name="currentElement">Текущий элемент.</param>
        /// <returns>Предыдущий элемент.</returns>
        public static TItem BackElement<TItem>(this TItem[] array, TItem currentElement)
        {
            if (array is null || array.Length == 0)
            {
                return currentElement;
            }

            if (currentElement is null)
            {
                return array[0];
            }

            var index = Array.IndexOf(array, currentElement) - 1;
            return array[index < 0 ? array.Length - 1 : index];
        }
        #endregion

        #region List
        /// <summary>
        /// Установка элемента списка по индексу с автоматическим увеличением размера при необходимости.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента списка.</typeparam>
        /// <param name="list">Список.</param>
        /// <param name="index">Индекс элемента списка.</param>
        /// <param name="element">Элемент списка.</param>
        /// <param name="fillValue">Значение для заполнения промежуточных слотов при расширении списка.</param>
        public static void SetAt<TItem>(this List<TItem> list, int index, in TItem element, TItem fillValue = default!)
        {
            ArgumentNullException.ThrowIfNull(list);
            ArgumentOutOfRangeException.ThrowIfNegative(index);

            if (index < list.Count)
            {
                list[index] = element;
                return;
            }

            list.EnsureCapacity(index + 1);
            while (list.Count < index)
            {
                list.Add(fillValue);
            }

            list.Add(element);
        }

        /// <summary>
        /// Безопасное получение элемента списка по индексу.
        /// </summary>
        /// <remarks>
        /// В случае если индекс выходит за верхнюю границу списка, возвращается последний элемент.
        /// Если список пуст или индекс меньше 0, возвращается <paramref name="defaultValue"/> без изменения списка.
        /// </remarks>
        /// <typeparam name="TItem">Тип элемента списка.</typeparam>
        /// <param name="list">Список.</param>
        /// <param name="index">Индекс элемента списка.</param>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <returns>Элемент списка или <paramref name="defaultValue"/>.</returns>
        public static TItem GetAt<TItem>(this List<TItem> list, int index, TItem defaultValue = default!)
        {
            ArgumentNullException.ThrowIfNull(list);

            if (list.Count == 0 || index < 0)
            {
                return defaultValue;
            }

            return list[Math.Min(index, list.Count - 1)];
        }

        /// <summary>
        /// Сортировка списка по убыванию за один проход.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента списка.</typeparam>
        /// <param name="list">Список.</param>
        /// <returns>Отсортированный список.</returns>
        public static List<TItem> SortDescending<TItem>(this List<TItem> list)
        {
            ArgumentNullException.ThrowIfNull(list);

            list.Sort();
            list.Reverse();
            return list;
        }

        /// <summary>
        /// Обрезать отсортированный по возрастанию список с начала до указанного элемента.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента списка.</typeparam>
        /// <param name="sortedList">Отсортированный по возрастанию список.</param>
        /// <param name="item">Пороговый элемент.</param>
        /// <param name="included">Включать ли элементы, равные <paramref name="item"/>, в удаление.</param>
        /// <returns>Количество удалённых элементов.</returns>
        public static int TrimStart<TItem>(this List<TItem> sortedList, in TItem item, bool included = true)
            where TItem : IComparable<TItem>
        {
            ArgumentNullException.ThrowIfNull(sortedList);

            var count = sortedList.Count;
            if (count == 0)
            {
                return 0;
            }

            var compareFirst = item.CompareTo(sortedList[0]);
            if (compareFirst < 0 || (compareFirst == 0 && !included))
            {
                return 0;
            }

            var compareLast = item.CompareTo(sortedList[count - 1]);
            if (compareLast > 0 || (compareLast == 0 && included))
            {
                sortedList.Clear();
                return count;
            }

            var removeCount = 0;
            for (var i = 0; i < count; i++)
            {
                var cmp = sortedList[i].CompareTo(item);
                if (cmp < 0 || (cmp == 0 && included))
                {
                    removeCount++;
                }
                else
                {
                    break;
                }
            }

            if (removeCount > 0)
            {
                sortedList.RemoveRange(0, removeCount);
            }

            return removeCount;
        }
        #endregion

        #region Dictionary
        /// <summary>
        /// Получить значение по ключу или добавить и вернуть указанное значение по умолчанию.
        /// </summary>
        /// <typeparam name="TKey">Тип ключа.</typeparam>
        /// <typeparam name="TValue">Тип значения.</typeparam>
        /// <param name="dictionary">Словарь.</param>
        /// <param name="key">Ключ.</param>
        /// <param name="defaultValue">Значение по умолчанию, которое будет добавлено при отсутствии ключа.</param>
        /// <returns>Существующее или добавленное значение.</returns>
        public static TValue GetOrAdd<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, in TKey key, TValue defaultValue)
            where TKey : notnull
        {
            ArgumentNullException.ThrowIfNull(dictionary);

            ref var slot = ref CollectionsMarshal.GetValueRefOrAddDefault(dictionary, key, out var exists);
            if (!exists)
            {
                slot = defaultValue;
            }

            return slot!;
        }

        /// <summary>
        /// Получить значение по ключу или создать, добавить и вернуть новый экземпляр <typeparamref name="TValue"/>.
        /// </summary>
        /// <typeparam name="TKey">Тип ключа.</typeparam>
        /// <typeparam name="TValue">Тип значения.</typeparam>
        /// <param name="dictionary">Словарь.</param>
        /// <param name="key">Ключ.</param>
        /// <returns>Существующий или созданный экземпляр.</returns>
        public static TValue GetOrAdd<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, in TKey key)
            where TValue : new()
            where TKey : notnull
        {
            ArgumentNullException.ThrowIfNull(dictionary);

            ref var slot = ref CollectionsMarshal.GetValueRefOrAddDefault(dictionary, key, out var exists);
            if (!exists)
            {
                slot = new TValue();
            }

            return slot!;
        }

        /// <summary>
        /// Безопасно получить значение по ключу без изменения словаря.
        /// </summary>
        /// <typeparam name="TKey">Тип ключа.</typeparam>
        /// <typeparam name="TValue">Тип значения.</typeparam>
        /// <param name="dictionary">Словарь.</param>
        /// <param name="key">Ключ.</param>
        /// <param name="defaultValue">Значение по умолчанию, возвращаемое при отсутствии ключа.</param>
        /// <returns>Найденное значение или <paramref name="defaultValue"/>.</returns>
        public static TValue GetValueOrDefaultSafe<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, in TKey key, TValue defaultValue = default!)
        {
            ArgumentNullException.ThrowIfNull(dictionary);

            return dictionary.TryGetValue(key, out var result) ? result : defaultValue;
        }
        #endregion

        #region Helper methods
        /// <summary>
        /// Нормализация индекса с циклическим переходом.
        /// </summary>
        /// <param name="index">Исходный индекс.</param>
        /// <param name="count">Количество элементов.</param>
        /// <returns>Нормализованный индекс.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int NormalizeLoopedIndex(int index, int count)
        {
            var mod = index % count;
            return mod < 0 ? mod + count : mod;
        }
        #endregion
    }
    /**@}*/
}
