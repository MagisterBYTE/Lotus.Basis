using System;
using System.Globalization;

namespace Lotus.Core
{
    /** \addtogroup CoreConverters
    *@{*/
    /// <summary>
    /// Статический класс реализующий конвертацию в тип даты-времени.
    /// </summary>
    public static class XDateTimeConverter
    {
        /// <summary>
        /// Преобразование объекта в значение даты-времени.
        /// </summary>
        /// <param name="value">Объект.</param>
        /// <param name="defaultValue">Значение по умолчанию если преобразовать не удалось.</param>
        /// <returns>Значение.</returns>
        public static DateTime ToDateTime(object? value, DateTime defaultValue = default)
        {
            if (value == null) return defaultValue;
            if (value is DateTime dateTimeValue) return dateTimeValue.AsUtc();
            if (value is DateTimeOffset dtoValue) return dtoValue.UtcDateTime;
            if (value is int intValue) return FromTimestamp(intValue);
            if (value is long longValue) return FromTimestamp(longValue);
            if (value is float floatValue) return FromTimestamp(floatValue);
            if (value is double doubleValue) return FromTimestamp(doubleValue);
            if (value is string stringValue) return Parse(stringValue, defaultValue);
            return defaultValue;
        }

        /// <summary>
        /// Попытка преобразования объекта в значение даты-времени.
        /// </summary>
        /// <param name="value">Объект.</param>
        /// <param name="result">Значение даты-времени.</param>
        /// <returns>Статус успешности преобразования.</returns>
        public static bool TryToDateTime(object? value, out DateTime result)
        {
            if (value == null)
            {
                result = default;
                return false;
            }

            if (value is DateTime dateTimeValue)
            {
                result = dateTimeValue.AsUtc();
                return true;
            }

            if (value is DateTimeOffset dtoValue)
            {
                result = dtoValue.UtcDateTime;
                return true;
            }

            if (value is int intValue)
            {
                result = FromTimestamp(intValue);
                return true;
            }

            if (value is long longValue)
            {
                result = FromTimestamp(longValue);
                return true;
            }

            if (value is float floatValue)
            {
                result = FromTimestamp(floatValue);
                return true;
            }

            if (value is double doubleValue)
            {
                result = FromTimestamp(doubleValue);
                return true;
            }

            if (value is string stringValue)
            {
                return TryParse(stringValue, out result);
            }

            result = default;
            return false;
        }

        /// <summary>
        /// Преобразование в текст который можно сконвертировать в тип дата-время.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="formatDate">Формат даты-времени.</param>
        /// <returns>Текст или null если сконвертировать невозможно.</returns>
        public static string? ParsableText(string? text, string? formatDate)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var di))
            {
                return di.AsUtc().ToString(CultureInfo.CurrentCulture);
            }

            if (DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out var dc))
            {
                return dc.AsUtc().ToString(CultureInfo.CurrentCulture);
            }

            if (string.IsNullOrEmpty(formatDate))
            {
                return null;
            }

            var now = DateTime.UtcNow;

            switch (formatDate)
            {
                case "%s":
                    {
                        return new DateTime(
                            now.Year,
                            now.Month,
                            now.Day,
                            now.Hour,
                            now.Minute,
                            ParseSecond(text),
                            DateTimeKind.Utc).ToString(CultureInfo.CurrentCulture);
                    }
                case "%m":
                    {
                        return new DateTime(
                            now.Year,
                            now.Month,
                            now.Day,
                            now.Hour,
                            ParseMinute(text),
                            0,
                            DateTimeKind.Utc).ToString(CultureInfo.CurrentCulture);
                    }
                case "%H":
                    {
                        return new DateTime(
                            now.Year,
                            now.Month,
                            now.Day,
                            ParseHour(text),
                            0,
                            0,
                            DateTimeKind.Utc).ToString(CultureInfo.CurrentCulture);
                    }
                case "H:m:s":
                    {
                        var parts = text.Split(':', StringSplitOptions.RemoveEmptyEntries);
                        var hour = parts.Length > 0 ? ParseHour(parts[0]) : 0;
                        var minute = parts.Length > 1 ? ParseMinute(parts[1]) : 0;
                        var second = parts.Length > 2 ? ParseSecond(parts[2]) : 0;

                        return new DateTime(
                            now.Year,
                            now.Month,
                            now.Day,
                            hour,
                            minute,
                            second,
                            DateTimeKind.Utc).ToString(CultureInfo.CurrentCulture);
                    }
                default:
                    return null;
            }
        }

        /// <summary>
        /// Преобразование текста в объект дата-время.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="defaultValue">Значение по умолчанию если преобразовать не удалось.</param>
        /// <returns>Значение.</returns>
        public static DateTime Parse(string? text, DateTime defaultValue = default)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return defaultValue;
            }

            if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
            {
                return result.AsUtc();
            }

            if (DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out result))
            {
                return result.AsUtc();
            }

            return defaultValue;
        }

        /// <summary>
        /// Преобразование текста в объект дата-время.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="result">Значение.</param>
        /// <returns>Статус успешности преобразования.</returns>
        public static bool TryParse(string? text, out DateTime result)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                result = default;
                return false;
            }

            if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
            {
                result = result.AsUtc();
                return true;
            }

            if (DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out result))
            {
                result = result.AsUtc();
                return true;
            }

            return false;
        }

        /// <summary>
        /// Преобразование текста в час.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <returns>Значение часа в пределах от 0 до 23.</returns>
        public static int ParseHour(string? text)
        {
            var value = XNumberConverter.ParseInt(text);
            return Math.Clamp(value, 0, 23);
        }

        /// <summary>
        /// Преобразование текста в минуту.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <returns>Значение минуты в пределах от 0 до 59.</returns>
        public static int ParseMinute(string? text)
        {
            var value = XNumberConverter.ParseInt(text);
            return Math.Clamp(value, 0, 59);
        }

        /// <summary>
        /// Преобразование текста в секунду.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <returns>Значение секунды в пределах от 0 до 59.</returns>
        public static int ParseSecond(string? text)
        {
            var value = XNumberConverter.ParseInt(text);
            return Math.Clamp(value, 0, 59);
        }

        /// <summary>
        /// Получить значение даты-времени через временную метку.
        /// </summary>
        /// <remarks>
        /// Временная метка в формате unix time (количество секунд прошедших с 1 января 1970 года в UTC).
        /// </remarks>
        /// <param name="value">Временная метка.</param>
        /// <returns>Значение даты-времени.</returns>
        public static DateTime FromTimestamp(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DateTime.UnixEpoch;
            }

            if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var unixTimeStamp))
            {
                double.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out unixTimeStamp);
            }

            return FromTimestamp(unixTimeStamp);
        }

        /// <summary>
        /// Получить значение даты-времени через временную метку.
        /// </summary>
        /// <remarks>
        /// Временная метка в формате unix time (количество секунд или миллисекунд прошедших с 1 января 1970 года в UTC).
        /// </remarks>
        /// <param name="value">Временная метка.</param>
        /// <returns>Значение даты-времени.</returns>
        public static DateTime FromTimestamp(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return DateTime.UnixEpoch;
            }

            // Автоматическое определение миллисекунд (13+ знаков, > 1e11)
            if (Math.Abs(value) >= 100_000_000_000d)
            {
                return DateTime.UnixEpoch.AddMilliseconds(value);
            }

            return DateTime.UnixEpoch.AddSeconds(value);
        }

        /// <summary>
        /// Преобразовать значение даты-времени во временную метку.
        /// </summary>
        /// <remarks>
        /// Временная метка в формате unix time (количество секунд прошедших с 1 января 1970 года в UTC).
        /// </remarks>
        /// <param name="value">Значение даты-времени.</param>
        /// <returns>Временная метка.</returns>
        public static double ToTimestamp(DateTime value)
        {
            return (value.AsUtc() - DateTime.UnixEpoch).TotalSeconds;
        }
    }
    /**@}*/
}
