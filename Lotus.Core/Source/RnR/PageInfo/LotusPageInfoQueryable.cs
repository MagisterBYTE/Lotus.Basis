using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Lotus.Core
{
    /** \addtogroup CoreRequestAndResponse
    *@{*/
    /// <summary>
    /// Статический класс, реализующий методы расширений для работы с интерфейсом <see cref="IQueryable"/> при пагинации и формировании ответа.
    /// </summary>
    public static class XPageQueryableExtension
    {
        #region Static methods
        /// <summary>
        /// Применение постраничного ограничения к запросу данных.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <param name="pageInfo">Параметры запрашиваемой страницы.</param>
        /// <returns>Запрос с применёнными Skip и Take.</returns>
        public static IQueryable<TEntity> Paginate<TEntity>(this IQueryable<TEntity> query,
            ILotusPageInfoRequest? pageInfo)
        {
            ArgumentNullException.ThrowIfNull(query);

            if (pageInfo == null || pageInfo.PageSize <= 0)
            {
                return query;
            }

            var pageNumber = Math.Max(0, pageInfo.PageNumber);
            var skip = pageNumber * pageInfo.PageSize;

            return query.Skip(skip).Take(pageInfo.PageSize);
        }

        /// <summary>
        /// Применение постраничного ограничения к запросу данных по номеру и размеру страницы.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <param name="pageNumber">Номер страницы (отсчёт от нуля).</param>
        /// <param name="pageSize">Размер страницы.</param>
        /// <returns>Запрос с применёнными Skip и Take.</returns>
        public static IQueryable<TEntity> Paginate<TEntity>(this IQueryable<TEntity> query,
            int pageNumber, int pageSize)
        {
            ArgumentNullException.ThrowIfNull(query);

            if (pageSize <= 0)
            {
                return query;
            }

            var safePageNumber = Math.Max(0, pageNumber);
            return query.Skip(safePageNumber * pageSize).Take(pageSize);
        }

        /// <summary>
        /// Применение параметров пагинации из объекта запроса <see cref="Request"/>.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <param name="request">Объект запроса данных.</param>
        /// <returns>Запрос с применёнными Skip и Take.</returns>
        public static IQueryable<TEntity> Paginate<TEntity>(this IQueryable<TEntity> query,
            Request? request)
        {
            ArgumentNullException.ThrowIfNull(query);

            return query.Paginate(request?.PageInfo);
        }

        /// <summary>
        /// Формирование постраничного ответа <see cref="ResponsePage{TEntity}"/> с выполнением запроса.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос (после применения фильтрации и сортировки).</param>
        /// <param name="pageInfo">Параметры запрашиваемой страницы.</param>
        /// <returns>Постраничный ответ с данными и метаинформацией.</returns>
        public static ResponsePage<TEntity> ToResponsePage<TEntity>(this IQueryable<TEntity> query,
            ILotusPageInfoRequest? pageInfo)
        {
            ArgumentNullException.ThrowIfNull(query);

            var totalCount = query.Count();

            if (totalCount == 0)
            {
                var emptyInfo = new PageInfoResponse
                {
                    PageNumber = Math.Max(0, pageInfo?.PageNumber ?? 0),
                    PageSize = Math.Max(0, pageInfo?.PageSize ?? 0),
                    CurrentPageSize = 0,
                    TotalCount = 0
                };
                return ResponsePage<TEntity>.Succeed(Array.Empty<TEntity>(), emptyInfo);
            }

            if (pageInfo == null || pageInfo.PageSize <= 0)
            {
                var allItems = query.ToList();
                var fullInfo = new PageInfoResponse
                {
                    PageNumber = 0,
                    PageSize = allItems.Count,
                    CurrentPageSize = allItems.Count,
                    TotalCount = totalCount
                };
                return ResponsePage<TEntity>.Succeed(allItems, fullInfo);
            }

            var pageNumber = Math.Max(0, pageInfo.PageNumber);
            var pageItems = query.Skip(pageNumber * pageInfo.PageSize)
                                 .Take(pageInfo.PageSize)
                                 .ToList();

            var responseInfo = new PageInfoResponse
            {
                PageNumber = pageNumber,
                PageSize = pageInfo.PageSize,
                CurrentPageSize = pageItems.Count,
                TotalCount = totalCount
            };

            return ResponsePage<TEntity>.Succeed(pageItems, responseInfo);
        }

        /// <summary>
        /// Комплексное применение фильтрации, сортировки и пагинации из <see cref="Request"/> с формированием <see cref="ResponsePage{TEntity}"/>.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Исходный запрос.</param>
        /// <param name="request">Параметры запроса данных.</param>
        /// <returns>Постраничный ответ с данными и метаинформацией.</returns>
        public static ResponsePage<TEntity> ToResponsePage<TEntity>(this IQueryable<TEntity> query,
            Request? request)
        {
            ArgumentNullException.ThrowIfNull(query);

            if (request == null)
            {
                return query.ToResponsePage((ILotusPageInfoRequest?)null);
            }

            return query.Filter(request.Filtering)
                        .Sort(request.Sorting)
                        .ToResponsePage(request.PageInfo);
        }

        /// <summary>
        /// Комплексное применение фильтрации, детерминированной сортировки и пагинации из <see cref="Request"/> с формированием <see cref="ResponsePage{TEntity}"/>.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <typeparam name="TKey">Тип резервного ключа сортировки.</typeparam>
        /// <param name="query">Исходный запрос.</param>
        /// <param name="request">Параметры запроса данных.</param>
        /// <param name="keySelector">Выражение для резервного ключа сортировки по умолчанию.</param>
        /// <param name="isKeyDesc">Сортировать резервный ключ по убыванию.</param>
        /// <returns>Постраничный ответ с данными и метаинформацией.</returns>
        public static ResponsePage<TEntity> ToResponsePage<TEntity, TKey>(this IQueryable<TEntity> query,
            Request? request, Expression<Func<TEntity, TKey>> keySelector, bool isKeyDesc = false)
        {
            ArgumentNullException.ThrowIfNull(query);
            ArgumentNullException.ThrowIfNull(keySelector);

            return query.Filter(request?.Filtering)
                        .Sort(request?.Sorting, keySelector, isKeyDesc)
                        .ToResponsePage(request?.PageInfo);
        }
        #endregion
    }
    /**@}*/
}