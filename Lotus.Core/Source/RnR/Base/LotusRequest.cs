using System;
using System.Linq;

namespace Lotus.Core
{
    /**
     * \defgroup CoreRequestAndResponse Подсистема запроса и ответа
     * \ingroup Core
     * \brief Подсистема запроса и ответа определяет однотипный унифицированный набор типов для 
        получения фильтрованных/сортированных/сгруппированных данных с разделением на страницы и 
        формирования соответствующих запросов.
     * @{
     */
    /// <summary>
    /// Базовый интерфейс запроса данных.
    /// </summary>
    public interface ILotusRequest
    {
        /// <summary>
        /// Информация о странице.
        /// </summary>
        ILotusPageInfoRequest? PageInfo { get; set; }

        /// <summary>
        /// Параметры сортировки данных.
        /// </summary>
        ILotusSortProperty[]? Sorting { get; set; }

        /// <summary>
        /// Параметры фильтрации данных.
        /// </summary>
        ILotusFilterProperty[]? Filtering { get; set; }
    }

    /// <summary>
    /// Базовый класс для запроса данных.
    /// </summary>
    public class Request : ILotusRequest
    {
        #region Properties
        /// <summary>
        /// Параметры запрашиваемой страницы.
        /// </summary>
        public PageInfoRequest? PageInfo { get; set; }

        /// <summary>
        /// Параметры запрашиваемой страницы.
        /// </summary>
        ILotusPageInfoRequest? ILotusRequest.PageInfo
        {
            get => PageInfo;
            set => PageInfo = value switch
            {
                null => null,
                PageInfoRequest pageInfo => pageInfo,
                _ => new PageInfoRequest
                {
                    PageNumber = value.PageNumber,
                    PageSize = value.PageSize
                }
            };
        }

        /// <summary>
        /// Параметры сортировки данных.
        /// </summary>
        public SortByProperty[]? Sorting { get; set; }

        /// <summary>
        /// Параметры сортировки данных.
        /// </summary>
        ILotusSortProperty[]? ILotusRequest.Sorting
        {
            get => Sorting;
            set
            {
                if (value == null)
                {
                    Sorting = null;
                    return;
                }

                if (value is SortByProperty[] typedArray)
                {
                    Sorting = typedArray;
                    return;
                }

                Sorting = value.Select(s => s as SortByProperty ?? new SortByProperty
                {
                    PropertyPath = s.PropertyPath,
                    IsDesc = s.IsDesc
                }).ToArray();
            }
        }

        /// <summary>
        /// Параметры фильтрации данных.
        /// </summary>
        public FilterByProperty[]? Filtering { get; set; }

        /// <summary>
        /// Параметры фильтрации данных.
        /// </summary>
        ILotusFilterProperty[]? ILotusRequest.Filtering
        {
            get => Filtering;
            set
            {
                if (value == null)
                {
                    Filtering = null;
                    return;
                }

                if (value is FilterByProperty[] typedArray)
                {
                    Filtering = typedArray;
                    return;
                }

                Filtering = value.Select(f => f as FilterByProperty ?? new FilterByProperty
                {
                    PropertyPath = f.PropertyPath,
                    Function = f.Function
                }).ToArray();
            }
        }

        /// <summary>
        /// Признак наличия параметров пагинации.
        /// </summary>
        public bool HasPaging => PageInfo is { PageSize: > 0 };

        /// <summary>
        /// Признак наличия параметров сортировки.
        /// </summary>
        public bool HasSorting => Sorting is { Length: > 0 };

        /// <summary>
        /// Признак наличия параметров фильтрации.
        /// </summary>
        public bool HasFiltering => Filtering is { Length: > 0 };
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public Request()
        {
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Установка параметров запрашиваемой страницы.
        /// </summary>
        /// <param name="pageNumber">Номер страницы (начиная с 0).</param>
        /// <param name="pageSize">Размер страницы.</param>
        /// <returns>Текущий экземпляр запроса.</returns>
        public Request SetPage(int pageNumber, int pageSize)
        {
            PageInfo = new PageInfoRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            return this;
        }

        /// <summary>
        /// Добавление параметра сортировки.
        /// </summary>
        /// <param name="propertyPath">Имя или путь свойства.</param>
        /// <param name="isDesc">Сортировка по убыванию.</param>
        /// <returns>Текущий экземпляр запроса.</returns>
        public Request AddSort(string propertyPath, bool isDesc = false)
        {
            var sort = new SortByProperty
            {
                PropertyPath = propertyPath,
                IsDesc = isDesc
            };

            if (Sorting == null || Sorting.Length == 0)
            {
                Sorting = [sort];
            }
            else
            {
                var updated = new SortByProperty[Sorting.Length + 1];
                Array.Copy(Sorting, updated, Sorting.Length);
                updated[^1] = sort;
                Sorting = updated;
            }

            return this;
        }

        /// <summary>
        /// Добавление параметра фильтрации.
        /// </summary>
        /// <param name="filter">Параметр фильтрации.</param>
        /// <returns>Текущий экземпляр запроса.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="filter"/> равен <see langword="null"/>.</exception>
        public Request AddFilter(FilterByProperty filter)
        {
            ArgumentNullException.ThrowIfNull(filter);

            if (Filtering == null || Filtering.Length == 0)
            {
                Filtering = [filter];
            }
            else
            {
                var updated = new FilterByProperty[Filtering.Length + 1];
                Array.Copy(Filtering, updated, Filtering.Length);
                updated[^1] = filter;
                Filtering = updated;
            }

            return this;
        }
        #endregion
    }
    /**@}*/
}