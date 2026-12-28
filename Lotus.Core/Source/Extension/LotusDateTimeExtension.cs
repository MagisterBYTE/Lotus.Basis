using System;

namespace Lotus.Core
{
    /** \addtogroup CoreExtension
	*@{*/
    /// <summary>
    /// Статический класс, реализующий методы расширения для типа <see cref="System.DateTime"/>.
    /// </summary>
    public static class XDateTimeExtension
    {
        #region Relative Days
        /// <summary>
        /// Получение позавчерашнего дня (с сохранением времени и <see cref="DateTimeKind"/>).
        /// </summary>
        /// <param name="dateTime">Дата/время.</param>
        /// <returns>Позавчерашний день.</returns>
        public static DateTime TwoDaysAgo(this DateTime dateTime)
        {
            return dateTime.AddDays(-2);
        }

        /// <summary>
        /// Получение вчерашнего дня (с сохранением времени и <see cref="DateTimeKind"/>).
        /// </summary>
        /// <param name="dateTime">Дата/время.</param>
        /// <returns>Вчерашний день.</returns>
        public static DateTime Yesterday(this DateTime dateTime)
        {
            return dateTime.AddDays(-1);
        }

        /// <summary>
        /// Получение завтрашнего дня (с сохранением времени и <see cref="DateTimeKind"/>).
        /// </summary>
        /// <param name="dateTime">Дата/время.</param>
        /// <returns>Завтрашний день.</returns>
        public static DateTime Tomorrow(this DateTime dateTime)
        {
            return dateTime.AddDays(1);
        }

        /// <summary>
        /// Получение послезавтрашнего дня (с сохранением времени и <see cref="DateTimeKind"/>).
        /// </summary>
        /// <param name="dateTime">Дата/время.</param>
        /// <returns>Послезавтрашний день.</returns>
        public static DateTime DayAfterTomorrow(this DateTime dateTime)
        {
            return dateTime.AddDays(2);
        }
        #endregion

        #region Period Boundaries
        /// <summary>
        /// Получение начала дня (00:00:00.000) с сохранением <see cref="DateTimeKind"/>.
        /// </summary>
        /// <param name="dateTime">Дата/время.</param>
        /// <returns>Начало дня.</returns>
        public static DateTime StartOfDay(this DateTime dateTime)
        {
            return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 0, 0, 0, dateTime.Kind);
        }

        /// <summary>
        /// Получение конца дня (23:59:59.9999999) с сохранением <see cref="DateTimeKind"/>.
        /// </summary>
        /// <param name="dateTime">Дата/время.</param>
        /// <returns>Конец дня.</returns>
        public static DateTime EndOfDay(this DateTime dateTime)
        {
            return dateTime.StartOfDay().AddDays(1).AddTicks(-1);
        }

        /// <summary>
        /// Получение первого дня месяца (00:00:00.000) с сохранением <see cref="DateTimeKind"/>.
        /// </summary>
        /// <param name="dateTime">Дата/время.</param>
        /// <returns>Начало месяца.</returns>
        public static DateTime StartOfMonth(this DateTime dateTime)
        {
            return new DateTime(dateTime.Year, dateTime.Month, 1, 0, 0, 0, dateTime.Kind);
        }

        /// <summary>
        /// Получение последнего момента месяца (последний день, 23:59:59.9999999) с сохранением <see cref="DateTimeKind"/>.
        /// </summary>
        /// <param name="dateTime">Дата/время.</param>
        /// <returns>Конец месяца.</returns>
        public static DateTime EndOfMonth(this DateTime dateTime)
        {
            return dateTime.StartOfMonth().AddMonths(1).AddTicks(-1);
        }

        /// <summary>
        /// Получение начала недели с учётом первого дня недели и сохранением <see cref="DateTimeKind"/>.
        /// </summary>
        /// <param name="dateTime">Дата/время.</param>
        /// <param name="firstDayOfWeek">Первый день недели (по умолчанию понедельник).</param>
        /// <returns>Начало недели (00:00:00.000).</returns>
        public static DateTime StartOfWeek(this DateTime dateTime, DayOfWeek firstDayOfWeek = DayOfWeek.Monday)
        {
            var diff = (7 + (dateTime.DayOfWeek - firstDayOfWeek)) % 7;
            return dateTime.AddDays(-diff).StartOfDay();
        }
        #endregion

        #region Interpolation & Checks
        /// <summary>
        /// Получение интерполированного значения даты/времени.
        /// </summary>
        /// <param name="startDate">Начальная дата/время.</param>
        /// <param name="endDate">Конечная дата/время.</param>
        /// <param name="time">Фактор интерполяции (0 — начальная дата, 1 — конечная дата).</param>
        /// <param name="clamp">Ограничивать ли <paramref name="time"/> диапазоном [0..1].</param>
        /// <returns>Интерполированная дата/время.</returns>
        public static DateTime GetInterpolatedDate(this DateTime startDate, DateTime endDate, double time, bool clamp = false)
        {
            if (clamp)
            {
                if (time <= 0.0) return startDate;
                if (time >= 1.0) return endDate;
            }

            var totalTicks = endDate.Ticks - startDate.Ticks;
            var interpolatedTicks = (long)Math.Round(totalTicks * time);
            return new DateTime(startDate.Ticks + interpolatedTicks, startDate.Kind);
        }

        /// <summary>
        /// Проверка вхождения даты/времени в указанный диапазон.
        /// </summary>
        /// <param name="dateTime">Проверяемая дата/время.</param>
        /// <param name="startDate">Начало диапазона.</param>
        /// <param name="endDate">Конец диапазона.</param>
        /// <param name="inclusive">Включать ли границы диапазона.</param>
        /// <returns><see langword="true"/>, если дата входит в диапазон; иначе <see langword="false"/>.</returns>
        public static bool IsBetween(this DateTime dateTime, DateTime startDate, DateTime endDate, bool inclusive = true)
        {
            if (startDate > endDate)
            {
                var temp = startDate;
                startDate = endDate;
                endDate = temp;
            }

            return inclusive
                ? dateTime >= startDate && dateTime <= endDate
                : dateTime > startDate && dateTime < endDate;
        }

        /// <summary>
        /// Проверка, является ли день выходным (суббота или воскресенье).
        /// </summary>
        /// <param name="dateTime">Дата/время.</param>
        /// <returns><see langword="true"/>, если суббота или воскресенье.</returns>
        public static bool IsWeekend(this DateTime dateTime)
        {
            return dateTime.DayOfWeek == DayOfWeek.Saturday || dateTime.DayOfWeek == DayOfWeek.Sunday;
        }

        /// <summary>
        /// Проверка пересечения диапазонов дат (включительно).
        /// </summary>
        /// <param name="beginCheck">Начало проверяемого диапазона.</param>
        /// <param name="endCheck">Окончание проверяемого диапазона (<see langword="null"/> для открытого диапазона).</param>
        /// <param name="beginRange">Начало целевого диапазона.</param>
        /// <param name="endRange">Окончание целевого диапазона.</param>
        /// <returns><see langword="true"/>, если диапазоны пересекаются; иначе <see langword="false"/>.</returns>
        public static bool CheckDateRangeInRange(this DateTime beginCheck, DateTime? endCheck,
            DateTime beginRange, DateTime endRange)
        {
            if (endCheck.HasValue)
            {
                return beginCheck <= endRange && endCheck.GetValueOrDefault() >= beginRange;
            }

            return beginCheck <= endRange;
        }

        /// <summary>
        /// Проверка пересечения диапазонов дат (включительно).
        /// </summary>
        /// <param name="beginCheck">Начало проверяемого диапазона.</param>
        /// <param name="endCheck">Окончание проверяемого диапазона (<see langword="null"/> для открытого диапазона).</param>
        /// <param name="beginRange">Начало целевого диапазона.</param>
        /// <param name="endRange">Окончание целевого диапазона.</param>
        /// <returns><see langword="true"/>, если диапазоны пересекаются; иначе <see langword="false"/>.</returns>
        public static bool CheckDateRangeInRange(this DateOnly beginCheck, DateOnly? endCheck,
            DateOnly beginRange, DateOnly endRange)
        {
            if (endCheck.HasValue)
            {
                return beginCheck <= endRange && endCheck.GetValueOrDefault() >= beginRange;
            }

            return beginCheck <= endRange;
        }
        #endregion

        #region UTC
        /// <summary>
        /// Приведение даты/времени к UTC.
        /// </summary>
        /// <remarks>
        /// <see cref="DateTimeKind.Unspecified"/> трактуется как UTC без сдвига часов.
        /// <see cref="DateTimeKind.Local"/> переводится в UTC.
        /// </remarks>
        /// <param name="dateTime">Дата/время.</param>
        /// <returns>Дата/время с <see cref="DateTimeKind.Utc"/>.</returns>
        public static DateTime AsUtc(this DateTime dateTime)
        {
            return dateTime.Kind switch
            {
                DateTimeKind.Utc => dateTime,
                DateTimeKind.Local => dateTime.ToUniversalTime(),
                _ => DateTime.SpecifyKind(dateTime, DateTimeKind.Utc)
            };
        }
        #endregion

        #region Unix Timestamp
        /// <summary>
        /// Преобразование даты/времени в количество секунд с начала эпохи Unix (1970-01-01T00:00:00Z).
        /// </summary>
        /// <param name="dateTime">Дата/время (если <see cref="DateTimeKind.Unspecified"/>, трактуется как UTC).</param>
        /// <returns>Unix timestamp в секундах.</returns>
        public static long ToUnixTimeSeconds(this DateTime dateTime)
        {
            return new DateTimeOffset(dateTime.AsUtc()).ToUnixTimeSeconds();
        }

        /// <summary>
        /// Преобразование даты/времени в количество миллисекунд с начала эпохи Unix (1970-01-01T00:00:00Z).
        /// </summary>
        /// <param name="dateTime">Дата/время (если <see cref="DateTimeKind.Unspecified"/>, трактуется как UTC).</param>
        /// <returns>Unix timestamp в миллисекундах.</returns>
        public static long ToUnixTimeMilliseconds(this DateTime dateTime)
        {
            return new DateTimeOffset(dateTime.AsUtc()).ToUnixTimeMilliseconds();
        }
        #endregion

        #region Formatting
        /// <summary>
        /// Преобразование в текстовый формат даты UTC: "yyyy-MM-dd".
        /// </summary>
        /// <param name="dateTime">Дата/время. Значение приводится к UTC через <see cref="AsUtc"/>.</param>
        /// <returns>Дата в текстовом формате UTC.</returns>
        public static string ToStrDateUTC(this DateTime dateTime)
        {
            return XDateTimeFormatter.ToStrDateUTC(dateTime);
        }

        /// <summary>
        /// Преобразование в текстовый формат даты/времени: "{yyyy}y_{MM}m_{dd}d_{HH}h_{mm}m_{ss}".
        /// </summary>
        /// <param name="dateTime">Дата/время.</param>
        /// <returns>Дата/время в текстовом формате.</returns>
        public static string ToStrDateTime(this DateTime dateTime)
        {
            return XDateTimeFormatter.ToStrDateTime(dateTime);
        }

        /// <summary>
        /// Преобразование в краткий текстовый формат даты/времени: "yy_MM_dd@HH_mm_ss".
        /// </summary>
        /// <param name="dateTime">Дата/время.</param>
        /// <returns>Дата/время в кратком текстовом формате.</returns>
        public static string ToStrDateTimeShort(this DateTime dateTime)
        {
            return XDateTimeFormatter.ToStrDateTimeShort(dateTime);
        }
        #endregion
    }
    /**@}*/
}
