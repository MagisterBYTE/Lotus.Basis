using System;

namespace Lotus.Core
{
    /** \addtogroup CoreRequestAndResponse
    *@{*/
    /// <summary>
    /// Статический класс, реализующий вспомогательные методы для постраничного запроса данных.
    /// </summary>
    public static class XPageInfoHelpers
    {
        /// <summary>
        /// Получение массива постраничного запроса данных.
        /// </summary>
        /// <param name="totalSize">Общее количество данных.</param>
        /// <param name="pageSize">Размер страницы.</param>
        /// <returns>Массив для постраничного запроса данных.</returns>
        public static PageInfoRequest[] ToPageInfo(int totalSize, int pageSize)
        {
            if (pageSize <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(pageSize), "PageSize must be greater than zero.");
            }

            if (totalSize <= 0)
            {
                return Array.Empty<PageInfoRequest>();
            }

            var countPage = totalSize / pageSize;
            var residue = totalSize % pageSize;
            var totalPages = countPage + (residue > 0 ? 1 : 0);

            var pageInfoRequests = new PageInfoRequest[totalPages];

            for (var i = 0; i < totalPages; i++)
            {
                pageInfoRequests[i] = new PageInfoRequest
                {
                    PageNumber = i,
                    PageSize = pageSize
                };
            }

            return pageInfoRequests;
        }
    }
    /**@}*/
}