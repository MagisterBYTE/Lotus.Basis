using System;
using System.ComponentModel;

namespace Lotus.Core
{
    /**
     * \defgroup CoreDateTime Подсистема работы с датой и временем
     * \ingroup Core
     * \brief Подсистема работы с датой и временем обеспечивает дополнительные функциональные возможности для работы
     * с временным интервалом и временным периодом.
     * @{
     */

    /// <summary>
    /// Статический класс, реализующий дополнительные методы для работы с типом <see cref="DateTime"/> и <see cref="DateOnly"/>.
    /// </summary>
    public static class XDateTime
    {
        /// <summary>
        /// Получение текущей даты в текстовом формате UTC.
        /// </summary>
        /// <returns>Дата в текстовом формате UTC.</returns>
        public static string? GetStrDateUTC()
        {
            return DateTime.UtcNow.ToStrDateUTC();
        }

        /// <summary>
        /// Получение текущей даты/времени в текстовом формате.
        /// </summary>
        /// <returns>Дата/время в текстовом формате.</returns>
        public static string? GetStrDateTime()
        {
            return DateTime.Now.ToStrDateTime();
        }

        /// <summary>
        /// Получение текущей даты/времени в кратком текстовом формате.
        /// </summary>
        /// <returns>Дата/время в текстовом формате.</returns>
        public static string? GetStrDateTimeShort()
        {
            return DateTime.Now.ToStrDateTimeShort();
        }

        /// <summary>
        /// Проверка на вхождение даты в указанный диапазон (включительно).
        /// </summary>
        /// <param name="check">Проверяемая дата.</param>
        /// <param name="beginRange">Начало диапазона.</param>
        /// <param name="endRange">Окончание диапазона.</param>
        /// <returns>Статус проверки.</returns>
#if UNITY_2017_1_OR_NEWER
        public static bool CheckDateInRange(DateTime check, DateTime beginRange, DateTime endRange)
        {
            return check >= beginRange && check <= endRange;
        }
#else
        public static bool CheckDateInRange(DateOnly check, DateOnly beginRange, DateOnly endRange)
        {
            return check >= beginRange && check <= endRange;
        }
#endif

        /// <summary>
        /// Проверка на пересечение диапазонов дат (включительно).
        /// </summary>
        /// <param name="beginCheck">Начало проверяемого диапазона.</param>
        /// <param name="endCheck">Окончание проверяемого диапазона (null для открытого/бессрочного диапазона).</param>
        /// <param name="beginRange">Начало целевого диапазона.</param>
        /// <param name="endRange">Окончание целевого диапазона.</param>
        /// <returns>Статус пересечения диапазонов.</returns>
#if UNITY_2017_1_OR_NEWER
        public static bool CheckDateRangeInRange(DateTime beginCheck, DateTime? endCheck,
            DateTime beginRange, DateTime endRange)
#else
        public static bool CheckDateRangeInRange(DateOnly beginCheck, DateOnly? endCheck,
            DateOnly beginRange, DateOnly endRange)
#endif
        {
            if (endCheck.HasValue)
            {
                return beginCheck <= endRange && endCheck.GetValueOrDefault() >= beginRange;
            }

            return beginCheck <= endRange;
        }
    }

    /// <summary>
    /// Временной интервал.
    /// </summary>
    /// <remarks>
    /// Временной интервал — это абстракция для выполнения действий через фиксированный промежуток времени.
    /// Он может характеризовать как реальные временные интервалы, так и игровые интервалы,
    /// привязанные к календарному времени.
    /// </remarks>
    [TypeConverter(typeof(EnumDescriptionConverter<TTimeInterval>))]
    public enum TTimeInterval
    {
        /// <summary>
        /// Минутный.
        /// </summary>
        [Description("Минутный")]
        Minutely,

        /// <summary>
        /// Часовой.
        /// </summary>
        [Description("Часовой")]
        Hourly,

        /// <summary>
        /// Дневной.
        /// </summary>
        [Description("Дневной")]
        Daily,

        /// <summary>
        /// Недельный.
        /// </summary>
        [Description("Недельный")]
        Weekly,

        /// <summary>
        /// Месячный.
        /// </summary>
        [Description("Месячный")]
        Monthly,

        /// <summary>
        /// Годовой.
        /// </summary>
        [Description("Годовой")]
        Yearly
    }

    /// <summary>
    /// Интерфейс для объектов, которые имеют временной признак.
    /// </summary>
    public interface ILotusDateTimeable : ICloneable
    {
        /// <summary>
        /// Дата и время.
        /// </summary>
        DateTime Date { get; set; }
    }
    /**@}*/
}
