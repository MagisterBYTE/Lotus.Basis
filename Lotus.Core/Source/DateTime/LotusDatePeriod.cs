using System;
using System.Globalization;

namespace Lotus.Core
{
    /** \addtogroup CoreDateTime
    *@{*/
    /// <summary>
    /// Интерфейс для объектов, которые поддерживают временной период.
    /// </summary>
    public interface ILotusDatePeriod
    {
        /// <summary>
        /// Дата начала периода.
        /// </summary>
#if UNITY_2017_1_OR_NEWER
        DateTime BeginPeriodDate { get; set; }
#else
        DateOnly BeginPeriodDate { get; set; }
#endif

        /// <summary>
        /// Дата окончания периода (null, если период открытый / по настоящее время).
        /// </summary>
#if UNITY_2017_1_OR_NEWER
        DateTime? EndPeriodDate { get; set; }
#else
        DateOnly? EndPeriodDate { get; set; }
#endif
    }

    /// <summary>
    /// Статический класс, реализующий дополнительные методы расширения для работы с типом <see cref="ILotusDatePeriod"/>.
    /// </summary>
    public static class XDatePeriodExtension
    {
        /// <summary>
        /// Получение текстового представления временного периода.
        /// </summary>
        /// <param name="this">Объект периода.</param>
        /// <returns>Строковое представление периода (например, «01.01.2026г. - 31.01.2026г.» или «01.01.2026г. - по н.в.»).</returns>
        public static string GetPeriodOfText(this ILotusDatePeriod @this)
        {
            var beginText = @this.BeginPeriodDate.ToString(XDateFormats.Default, CultureInfo.InvariantCulture);

            if (@this.EndPeriodDate.HasValue)
            {
                var endText = @this.EndPeriodDate.GetValueOrDefault().ToString(XDateFormats.Default, CultureInfo.InvariantCulture);
                return $"{beginText}г. - {endText}г.";
            }

            return $"{beginText}г. - по н.в.";
        }
    }
    /**@}*/
}
