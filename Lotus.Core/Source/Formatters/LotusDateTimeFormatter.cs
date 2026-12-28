using System;
using System.Globalization;

namespace Lotus.Core
{
    /** \addtogroup CoreFormatters
    *@{*/
    /// <summary>
    /// Статический класс, реализующий форматирование даты и времени в строку.
    /// </summary>
    public static class XDateTimeFormatter
    {
        #region Const
        /// <summary>
        /// Формат даты по умолчанию.
        /// </summary>
        public const string DateDefault = "dd.MM.yyyy";

        /// <summary>
        /// Формат даты для GraphQL и истории.
        /// </summary>
        public const string DateHistory = "MM/dd/yyyy";

        /// <summary>
        /// Формат даты ISO 8601.
        /// </summary>
        public const string DateIso = "yyyy-MM-dd";

        /// <summary>
        /// Формат времени по умолчанию.
        /// </summary>
        public const string TimeDefault = "HH:mm";

        /// <summary>
        /// Полный формат времени с секундами.
        /// </summary>
        public const string TimeFull = "HH:mm:ss";

        /// <summary>
        /// Формат даты/времени для имён файлов: "{yyyy}y_{MM}m_{dd}d_{HH}h_{mm}m_{ss}".
        /// </summary>
        public const string DateTimeFile = "yyyy'y_'MM'm_'dd'd_'HH'h_'mm'm_'ss";

        /// <summary>
        /// Краткий формат даты/времени для имён файлов: "yy_MM_dd@HH_mm_ss".
        /// </summary>
        public const string DateTimeFileShort = "yy'_'MM'_'dd'@'HH'_'mm'_'ss";
        #endregion

        #region Date
        /// <summary>
        /// Форматирование даты в формат по умолчанию <see cref="DateDefault"/>.
        /// </summary>
        /// <param name="dateTime">Дата/время.</param>
        /// <returns>Дата в текстовом формате.</returns>
        public static string ToDate(DateTime dateTime)
        {
            return dateTime.ToString(DateDefault, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Форматирование даты в формат по умолчанию <see cref="DateDefault"/>.
        /// </summary>
        /// <param name="date">Дата.</param>
        /// <returns>Дата в текстовом формате.</returns>
        public static string ToDate(DateOnly date)
        {
            return date.ToString(DateDefault, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Форматирование даты в формат ISO 8601 <see cref="DateIso"/>.
        /// </summary>
        /// <param name="dateTime">Дата/время.</param>
        /// <returns>Дата в текстовом формате ISO 8601.</returns>
        public static string ToIsoDate(DateTime dateTime)
        {
            return dateTime.ToString(DateIso, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Форматирование даты в формат ISO 8601 <see cref="DateIso"/>.
        /// </summary>
        /// <param name="date">Дата.</param>
        /// <returns>Дата в текстовом формате ISO 8601.</returns>
        public static string ToIsoDate(DateOnly date)
        {
            return date.ToString(DateIso, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Преобразование в текстовый формат даты UTC: <see cref="DateIso"/>.
        /// </summary>
        /// <param name="dateTime">Дата/время. Значение приводится к UTC через <see cref="XDateTimeExtension.AsUtc"/>.</param>
        /// <returns>Дата в текстовом формате UTC.</returns>
        public static string ToStrDateUTC(DateTime dateTime)
        {
            return dateTime.AsUtc().ToString(DateIso, CultureInfo.InvariantCulture);
        }
        #endregion

        #region Time
        /// <summary>
        /// Форматирование времени в формат по умолчанию <see cref="TimeDefault"/>.
        /// </summary>
        /// <param name="dateTime">Дата/время.</param>
        /// <returns>Время в текстовом формате.</returns>
        public static string ToTime(DateTime dateTime)
        {
            return dateTime.ToString(TimeDefault, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Форматирование времени в полный формат <see cref="TimeFull"/>.
        /// </summary>
        /// <param name="dateTime">Дата/время.</param>
        /// <returns>Время в текстовом формате.</returns>
        public static string ToTimeFull(DateTime dateTime)
        {
            return dateTime.ToString(TimeFull, CultureInfo.InvariantCulture);
        }
        #endregion

        #region DateTime
        /// <summary>
        /// Форматирование даты и времени: <see cref="DateDefault"/> и <see cref="TimeFull"/>.
        /// </summary>
        /// <param name="dateTime">Дата/время.</param>
        /// <returns>Дата/время в текстовом формате.</returns>
        public static string ToDateTime(DateTime dateTime)
        {
            return dateTime.ToString($"{DateDefault} {TimeFull}", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Преобразование в текстовый формат даты/времени: <see cref="DateTimeFile"/>.
        /// </summary>
        /// <param name="dateTime">Дата/время.</param>
        /// <returns>Дата/время в текстовом формате.</returns>
        public static string ToStrDateTime(DateTime dateTime)
        {
            return dateTime.ToString(DateTimeFile, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Преобразование в краткий текстовый формат даты/времени: <see cref="DateTimeFileShort"/>.
        /// </summary>
        /// <param name="dateTime">Дата/время.</param>
        /// <returns>Дата/время в кратком текстовом формате.</returns>
        public static string ToStrDateTimeShort(DateTime dateTime)
        {
            return dateTime.ToString(DateTimeFileShort, CultureInfo.InvariantCulture);
        }
        #endregion
    }
    /**@}*/
}
