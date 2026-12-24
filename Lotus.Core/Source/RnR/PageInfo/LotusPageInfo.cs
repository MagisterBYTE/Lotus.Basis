using System;
using System.Text.Json.Serialization;

namespace Lotus.Core
{
    /** \addtogroup CoreRequestAndResponse
    *@{*/
    /// <summary>
    /// Интерфейс для постраничного запроса данных.
    /// </summary>
    public interface ILotusPageInfoRequest
    {
        /// <summary>
        /// Номер страницы, отсчёт от нуля.
        /// </summary>
        int PageNumber { get; set; }

        /// <summary>
        /// Размер страницы.
        /// </summary>
        int PageSize { get; set; }
    }

    /// <summary>
    /// Класс для постраничного запроса данных.
    /// </summary>
    public class PageInfoRequest : ILotusPageInfoRequest
    {
        #region Properties
        /// <summary>
        /// Номер страницы, отсчёт от нуля.
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// Размер страницы.
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Смещение (количество пропускаемых элементов) для LINQ Skip.
        /// </summary>
        [JsonIgnore]
        public int Skip => Math.Max(0, PageNumber) * Math.Max(0, PageSize);
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public PageInfoRequest()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="pageNumber">Номер страницы (отсчёт от нуля).</param>
        /// <param name="pageSize">Размер страницы.</param>
        public PageInfoRequest(int pageNumber, int pageSize)
        {
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление.</returns>
        public override string ToString()
        {
            return $"PageNumber = {PageNumber}, PageSize = {PageSize}";
        }
        #endregion
    }

    /// <summary>
    /// Интерфейс для постраничного получения данных.
    /// </summary>
    public interface ILotusPageInfoResponse
    {
        /// <summary>
        /// Номер страницы, отсчёт от нуля.
        /// </summary>
        int PageNumber { get; set; }

        /// <summary>
        /// Размер страницы.
        /// </summary>
        int PageSize { get; set; }

        /// <summary>
        /// Количество данных на текущей странице.
        /// </summary>
        int CurrentPageSize { get; set; }

        /// <summary>
        /// Общее количество данных по данному запросу.
        /// </summary>
        int TotalCount { get; set; }
    }

    /// <summary>
    /// Класс для постраничного получения данных.
    /// </summary>
    public class PageInfoResponse : ILotusPageInfoResponse
    {
        #region Properties
        /// <summary>
        /// Номер страницы, отсчёт от нуля.
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// Размер страницы.
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Количество данных на текущей странице.
        /// </summary>
        public int CurrentPageSize { get; set; }

        /// <summary>
        /// Общее количество данных по данному запросу.
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Общее количество страниц.
        /// </summary>
        [JsonIgnore]
        public int TotalPages => PageSize > 0
            ? (int)Math.Ceiling((double)Math.Max(0, TotalCount) / PageSize)
            : 0;

        /// <summary>
        /// Признак наличия следующей страницы.
        /// </summary>
        [JsonIgnore]
        public bool HasNextPage => PageNumber + 1 < TotalPages;

        /// <summary>
        /// Признак наличия предыдущей страницы.
        /// </summary>
        [JsonIgnore]
        public bool HasPreviousPage => PageNumber > 0 && TotalPages > 0;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public PageInfoResponse()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="pageNumber">Номер страницы (отсчёт от нуля).</param>
        /// <param name="pageSize">Размер страницы.</param>
        /// <param name="currentPageSize">Количество данных на текущей странице.</param>
        /// <param name="totalCount">Общее количество данных по запросу.</param>
        public PageInfoResponse(int pageNumber, int pageSize, int currentPageSize, int totalCount)
        {
            PageNumber = pageNumber;
            PageSize = pageSize;
            CurrentPageSize = currentPageSize;
            TotalCount = totalCount;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса на основе запроса страницы.
        /// </summary>
        /// <param name="pageRequest">Параметры запрашиваемой страницы.</param>
        /// <param name="currentPageSize">Количество данных на текущей странице.</param>
        /// <param name="totalCount">Общее количество данных по запросу.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="pageRequest"/> равен <see langword="null"/>.</exception>
        public PageInfoResponse(ILotusPageInfoRequest pageRequest, int currentPageSize, int totalCount)
        {
            ArgumentNullException.ThrowIfNull(pageRequest);

            PageNumber = pageRequest.PageNumber;
            PageSize = pageRequest.PageSize;
            CurrentPageSize = currentPageSize;
            TotalCount = totalCount;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление.</returns>
        public override string ToString()
        {
            return $"PageNumber = {PageNumber}, PageSize = {PageSize}, CurrentPageSize = {CurrentPageSize}, TotalCount = {TotalCount}";
        }
        #endregion
    }
    /**@}*/
}