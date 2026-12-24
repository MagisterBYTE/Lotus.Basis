using System;
using System.Collections.Generic;
using System.Linq;

namespace Lotus.Core
{
    /** \addtogroup CoreRequestAndResponse
    *@{*/
    /// <summary>
    /// Статический класс, реализующий методы расширений для работы с интерфейсом <see cref="IQueryable"/> при фильтрации.
    /// </summary>
    public static class XFilterQueryableExtension
    {
        #region Static methods
        /// <summary>
        /// Фильтрация данных запроса по указанным параметрам.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <param name="properties">Параметры фильтрации свойств.</param>
        /// <returns>Запрос с применёнными фильтрами.</returns>
        public static IQueryable<TEntity> Filter<TEntity>(this IQueryable<TEntity> query,
            params FilterByProperty[]? properties)
        {
            ArgumentNullException.ThrowIfNull(query);

            if (properties == null || properties.Length == 0)
            {
                return query;
            }

            foreach (var property in properties)
            {
                if (property == null || !property.IsValid())
                {
                    continue;
                }

                var filter = XFilterExpression.GetFilter<TEntity>(property);
                query = query.Where(filter);
            }

            return query;
        }

        /// <summary>
        /// Фильтрация данных запроса по указанной коллекции параметров.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <param name="properties">Коллекция параметров фильтрации свойств.</param>
        /// <returns>Запрос с применёнными фильтрами.</returns>
        public static IQueryable<TEntity> Filter<TEntity>(this IQueryable<TEntity> query,
            IEnumerable<FilterByProperty>? properties)
        {
            ArgumentNullException.ThrowIfNull(query);

            if (properties == null)
            {
                return query;
            }

            foreach (var property in properties)
            {
                if (property == null || !property.IsValid())
                {
                    continue;
                }

                var filter = XFilterExpression.GetFilter<TEntity>(property);
                query = query.Where(filter);
            }

            return query;
        }

        /// <summary>
        /// Фильтрация данных запроса по объекту фильтрации.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <param name="filterObject">Объект фильтрации.</param>
        /// <returns>Запрос с применёнными фильтрами.</returns>
        public static IQueryable<TEntity> Filter<TEntity>(this IQueryable<TEntity> query,
            FilterObject? filterObject)
        {
            ArgumentNullException.ThrowIfNull(query);

            if (filterObject?.Filters == null || filterObject.Filters.Length == 0)
            {
                return query;
            }

            return query.Filter(filterObject.Filters);
        }

        /// <summary>
        /// Фильтрация данных запроса по параметрам запроса <see cref="Request"/>.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <param name="request">Объект запроса данных.</param>
        /// <returns>Запрос с применёнными фильтрами.</returns>
        public static IQueryable<TEntity> Filter<TEntity>(this IQueryable<TEntity> query,
            Request? request)
        {
            ArgumentNullException.ThrowIfNull(query);

            if (request?.Filtering == null || request.Filtering.Length == 0)
            {
                return query;
            }

            return query.Filter(request.Filtering);
        }
        #endregion
    }
    /**@}*/
}
