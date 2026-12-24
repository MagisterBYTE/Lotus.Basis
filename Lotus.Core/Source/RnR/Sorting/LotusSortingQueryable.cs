using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Lotus.Core
{
    /** \addtogroup CoreRequestAndResponse
    *@{*/
    /// <summary>
    /// Статический класс, реализующий методы расширений для работы с интерфейсом <see cref="IQueryable"/> при сортировке.
    /// </summary>
    public static class XSortingQueryableExtension
    {
        #region Const
        /// <summary>
        /// Имя метода сортировки для первого свойства по возрастанию.
        /// </summary>
        private const string _orderBy = nameof(Queryable.OrderBy);

        /// <summary>
        /// Имя метода сортировки для первого свойства по убыванию.
        /// </summary>
        private const string _orderByDescending = nameof(Queryable.OrderByDescending);

        /// <summary>
        /// Имя метода сортировки для последующего свойства по возрастанию.
        /// </summary>
        private const string _thenBy = nameof(Queryable.ThenBy);

        /// <summary>
        /// Имя метода сортировки для последующего свойства по убыванию.
        /// </summary>
        private const string _thenByDescending = nameof(Queryable.ThenByDescending);
        #endregion

        #region Static methods
        /// <summary>
        /// Сортировка данных запроса по указанному свойству (включая вложенные пути).
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <param name="propertyPath">Имя или путь свойства.</param>
        /// <param name="isDesc">Статус сортировки по убыванию.</param>
        /// <returns>Отсортированный запрос.</returns>
        public static IOrderedQueryable<TEntity> OrderByProperty<TEntity>(this IQueryable<TEntity> query,
            string propertyPath, bool isDesc = false)
        {
            ArgumentNullException.ThrowIfNull(query);

            var param = Expression.Parameter(typeof(TEntity), "p");
            var prop = XFilterExpression.ResolvePropertyExpression(param, propertyPath);
            var exp = Expression.Lambda(prop, param);

            var method = isDesc ? _orderByDescending : _orderBy;
            var types = new[] { query.ElementType, exp.Body.Type };
            var mce = Expression.Call(typeof(Queryable), method, types, query.Expression, exp);

            var orderedQuery = query.Provider.CreateQuery<TEntity>(mce) as IOrderedQueryable<TEntity>;
            return orderedQuery ?? throw new InvalidOperationException(
                "CreateQuery did not return <IOrderedQueryable>. Code: XSortingQueryableExtension.OrderByProperty.CreateQueryFailed.");
        }

        /// <summary>
        /// Дополнительная сортировка данных запроса по указанному свойству (включая вложенные пути).
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Отсортированный запрос.</param>
        /// <param name="propertyPath">Имя или путь свойства.</param>
        /// <param name="isDesc">Статус сортировки по убыванию.</param>
        /// <returns>Отсортированный запрос.</returns>
        public static IOrderedQueryable<TEntity> ThenByProperty<TEntity>(this IOrderedQueryable<TEntity> query,
            string propertyPath, bool isDesc = false)
        {
            ArgumentNullException.ThrowIfNull(query);

            var param = Expression.Parameter(typeof(TEntity), "p");
            var prop = XFilterExpression.ResolvePropertyExpression(param, propertyPath);
            var exp = Expression.Lambda(prop, param);

            var method = isDesc ? _thenByDescending : _thenBy;
            var types = new[] { query.ElementType, exp.Body.Type };
            var mce = Expression.Call(typeof(Queryable), method, types, query.Expression, exp);

            var orderedQuery = query.Provider.CreateQuery<TEntity>(mce) as IOrderedQueryable<TEntity>;
            return orderedQuery ?? throw new InvalidOperationException(
                "CreateQuery did not return <IOrderedQueryable>. Code: XSortingQueryableExtension.ThenByProperty.CreateQueryFailed.");
        }

        /// <summary>
        /// Сортировка данных запроса по указанным параметрам.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <param name="properties">Параметры сортировки.</param>
        /// <returns>Запрос.</returns>
        public static IQueryable<TEntity> Sort<TEntity>(this IQueryable<TEntity> query,
            params SortByProperty[]? properties)
        {
            ArgumentNullException.ThrowIfNull(query);

            if (properties == null || properties.Length == 0)
            {
                return query;
            }

            IOrderedQueryable<TEntity>? orderedQuery = null;

            foreach (var property in properties)
            {
                if (property == null)
                {
                    continue;
                }

                var isDesc = property.IsDesc.GetValueOrDefault();
                orderedQuery = orderedQuery == null
                    ? query.OrderByProperty(property.PropertyPath, isDesc)
                    : orderedQuery.ThenByProperty(property.PropertyPath, isDesc);
            }

            return orderedQuery ?? query;
        }

        /// <summary>
        /// Сортировка данных запроса по указанной коллекции параметров.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <param name="properties">Коллекция параметров сортировки.</param>
        /// <returns>Запрос.</returns>
        public static IQueryable<TEntity> Sort<TEntity>(this IQueryable<TEntity> query,
            IEnumerable<SortByProperty>? properties)
        {
            ArgumentNullException.ThrowIfNull(query);

            if (properties == null)
            {
                return query;
            }

            return query.Sort(properties as SortByProperty[] ?? properties.ToArray());
        }

        /// <summary>
        /// Сортировка данных запроса по указанным параметрам с резервным ключом сортировки по умолчанию.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <typeparam name="TKey">Ключ для сортировки по умолчанию.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <param name="properties">Параметры сортировки.</param>
        /// <param name="keySelector">Выражение для ключа.</param>
        /// <param name="isKeyDesc">Сортировать резервный ключ по убыванию.</param>
        /// <returns>Запрос с поддержкой сортировки.</returns>
        public static IOrderedQueryable<TEntity> Sort<TEntity, TKey>(this IQueryable<TEntity> query,
            SortByProperty[]? properties, Expression<Func<TEntity, TKey>> keySelector, bool isKeyDesc = false)
        {
            ArgumentNullException.ThrowIfNull(query);
            ArgumentNullException.ThrowIfNull(keySelector);

            if (properties == null || properties.Length == 0)
            {
                return isKeyDesc ? query.OrderByDescending(keySelector) : query.OrderBy(keySelector);
            }

            if (Sort(query, properties) is IOrderedQueryable<TEntity> orderedQuery)
            {
                return isKeyDesc ? orderedQuery.ThenByDescending(keySelector) : orderedQuery.ThenBy(keySelector);
            }

            return isKeyDesc ? query.OrderByDescending(keySelector) : query.OrderBy(keySelector);
        }

        /// <summary>
        /// Сортировка данных запроса по параметрам запроса <see cref="Request"/>.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <param name="request">Объект запроса данных.</param>
        /// <returns>Запрос.</returns>
        public static IQueryable<TEntity> Sort<TEntity>(this IQueryable<TEntity> query,
            Request? request)
        {
            ArgumentNullException.ThrowIfNull(query);

            if (request?.Sorting == null || request.Sorting.Length == 0)
            {
                return query;
            }

            return query.Sort(request.Sorting);
        }

        /// <summary>
        /// Сортировка данных запроса по параметрам запроса <see cref="Request"/> с резервным ключом.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <typeparam name="TKey">Ключ для сортировки по умолчанию.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <param name="request">Объект запроса данных.</param>
        /// <param name="keySelector">Выражение для ключа.</param>
        /// <param name="isKeyDesc">Сортировать резервный ключ по убыванию.</param>
        /// <returns>Отсортированный запрос.</returns>
        public static IOrderedQueryable<TEntity> Sort<TEntity, TKey>(this IQueryable<TEntity> query,
            Request? request, Expression<Func<TEntity, TKey>> keySelector, bool isKeyDesc = false)
        {
            ArgumentNullException.ThrowIfNull(query);
            ArgumentNullException.ThrowIfNull(keySelector);

            return query.Sort(request?.Sorting, keySelector, isKeyDesc);
        }
        #endregion
    }
    /**@}*/
}
