using System;
using System.Globalization;

namespace Lotus.Core
{
    /**
     * \defgroup CoreFormatters Подсистема форматирования данных
     * \ingroup Core
     * \brief Подсистема форматирования обеспечивает единый механизм преобразования значений в текстовое представление.
     * \details Форматирование выполняется с инвариантной культурой и поддерживает компактные, нормализованные
     *     и специализированные форматы чисел: объём данных, время, проценты и денежные значения.
     * @{
     */
    /// <summary>
    /// Статический класс, реализующий форматирование числовых типов в строку.
    /// </summary>
    public static class XNumberFormatter
    {
        #region Const
        /// <summary>
        /// Составной денежный формат.
        /// </summary>
        public const string Monetary = "{0:c}";

        /// <summary>
        /// Стандартный денежный формат.
        /// </summary>
        public const string Currency = "C";

        /// <summary>
        /// Процентный формат без дробной части.
        /// </summary>
        public const string Percent = "P";

        /// <summary>
        /// Процентный формат с одним знаком после запятой.
        /// </summary>
        public const string Percent1 = "P1";

        /// <summary>
        /// Процентный формат с двумя знаками после запятой.
        /// </summary>
        public const string Percent2 = "P2";

        /// <summary>
        /// Формат времени MM:SS. Значение интерпретируется как количество секунд.
        /// </summary>
        public const string Time = "T";

        /// <summary>
        /// Формат времени HH:MM:SS. Значение интерпретируется как количество секунд.
        /// </summary>
        public const string TimeFull = "T1";
        #endregion

        #region Int
        /// <summary>
        /// Форматирование объёма информации в компактный строковый вид с суффиксом (B, KB, MB, GB, TB).
        /// </summary>
        /// <param name="bytes">Размер в байтах (поддерживаются отрицательные значения и <see cref="int.MinValue"/>).</param>
        /// <param name="useBinaryUnits">
        /// <see langword="true"/> — двоичные единицы с шагом 1024 (KiB, MiB, GiB, TiB);
        /// <see langword="false"/> — десятичные единицы с шагом 1000 (KB, MB, GB, TB).
        /// </param>
        /// <returns>Форматированная строка объёма информации.</returns>
        public static string ToShortString(int bytes, bool useBinaryUnits = false)
        {
            return ToShortString((long)bytes, useBinaryUnits);
        }

        /// <summary>
        /// Форматирование объёма информации в компактный строковый вид с суффиксом (B, KB, MB, GB, TB).
        /// </summary>
        /// <param name="bytes">Размер в байтах.</param>
        /// <param name="useBinaryUnits">
        /// <see langword="true"/> — двоичные единицы с шагом 1024 (KiB, MiB, GiB, TiB);
        /// <see langword="false"/> — десятичные единицы с шагом 1000 (KB, MB, GB, TB).
        /// </param>
        /// <returns>Форматированная строка объёма информации.</returns>
        public static string ToShortString(long bytes, bool useBinaryUnits = false)
        {
            if (bytes == 0)
            {
                return "0 B";
            }

            var isNegative = bytes < 0;
            // Безопасное взятие модуля без переполнения на long.MinValue
            var absBytes = bytes == long.MinValue ? (ulong)long.MaxValue + 1UL : (ulong)(isNegative ? -bytes : bytes);

            double step = useBinaryUnits ? 1024.0 : 1000.0;
            ReadOnlySpan<string> suffixes = useBinaryUnits
                ? ["B", "KiB", "MiB", "GiB", "TiB", "PiB"]
                : ["B", "KB", "MB", "GB", "TB", "PB"];

            if (absBytes < (ulong)step)
            {
                return isNegative ? $"-{absBytes} B" : $"{absBytes} B";
            }

            double scaled = absBytes;
            var unitIndex = 0;
            while (scaled >= step && unitIndex < suffixes.Length - 1)
            {
                scaled /= step;
                unitIndex++;
            }

            // Округление вниз до 1 знака после запятой (сохраняем поведение оригинала без лишних нулей)
            var truncated = Math.Floor(scaled * 10.0) / 10.0;
            var sign = isNegative ? "-" : string.Empty;
            return string.Create(CultureInfo.InvariantCulture, $"{sign}{truncated:0.#} {suffixes[unitIndex]}");
        }
        #endregion

        #region Float
        /// <summary>
        /// Потокобезопасное преобразование числа с плавающей точкой в нормализованное строковое представление
        /// (до 5 знаков после запятой без незначащих нулей и без научной нотации для обычных чисел).
        /// </summary>
        /// <param name="value">Значение.</param>
        /// <param name="maxDecimals">Максимальное количество знаков после запятой (по умолчанию 5).</param>
        /// <returns>Текстовое представление.</returns>
        public static string ToNormalizedString(float value, int maxDecimals = 5)
        {
            if (float.IsNaN(value))
            {
                return "NaN";
            }

            if (float.IsPositiveInfinity(value))
            {
                return "Infinity";
            }

            if (float.IsNegativeInfinity(value))
            {
                return "-Infinity";
            }

            // Нормализуем -0.0f в 0
            if (value == 0f)
            {
                return "0";
            }

            Span<char> formatBuf = stackalloc char[16];
            formatBuf[0] = '0';
            var formatLen = 1;

            if (maxDecimals > 0)
            {
                var clampedDecimals = Math.Clamp(maxDecimals, 1, 14);
                formatBuf[1] = '.';
                formatBuf.Slice(2, clampedDecimals).Fill('#');
                formatLen = 2 + clampedDecimals;
            }

            Span<char> dest = stackalloc char[64];
            if (value.TryFormat(dest, out var charsWritten, formatBuf[..formatLen], CultureInfo.InvariantCulture))
            {
                var span = dest[..charsWritten];
                return span.SequenceEqual("-0") ? "0" : new string(span);
            }

            return value.ToString("G", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Расширенное форматирование числа в строку (время "T"/"T1", проценты "P"/"P1"/"P2" или стандартный формат).
        /// </summary>
        /// <param name="value">Значение (для форматов времени — количество секунд).</param>
        /// <param name="format">Код формата.</param>
        /// <returns>Текстовое представление.</returns>
        public static string ToStringFormat(float value, string format)
        {
            switch (format)
            {
                case Time:
                    {
                        var isNegative = value < 0f;
                        var totalSeconds = (int)MathF.Abs(value);
                        var mins = totalSeconds / 60;
                        var secs = totalSeconds % 60;
                        var sign = isNegative ? "-" : string.Empty;
                        return string.Create(CultureInfo.InvariantCulture, $"{sign}{mins:00}:{secs:00}");
                    }
                case TimeFull:
                    {
                        var isNegative = value < 0f;
                        var totalSeconds = (int)MathF.Abs(value);
                        var hours = totalSeconds / 3600;
                        var mins = (totalSeconds % 3600) / 60;
                        var secs = totalSeconds % 60;
                        var sign = isNegative ? "-" : string.Empty;
                        return string.Create(CultureInfo.InvariantCulture, $"{sign}{hours:00}:{mins:00}:{secs:00}");
                    }
                case Percent:
                    {
                        return string.Create(CultureInfo.InvariantCulture, $"{value * 100f:F0}%");
                    }
                case Percent1:
                    {
                        return string.Create(CultureInfo.InvariantCulture, $"{value * 100f:F1}%");
                    }
                case Percent2:
                    {
                        return string.Create(CultureInfo.InvariantCulture, $"{value * 100f:F2}%");
                    }
                default:
                    {
                        return value.ToString(format, CultureInfo.InvariantCulture);
                    }
            }
        }
        #endregion

        #region Double
        /// <summary>
        /// Потокобезопасное преобразование числа двойной точности в нормализованное строковое представление
        /// (до 5 знаков после запятой без незначащих нулей и без научной нотации для обычных чисел).
        /// </summary>
        /// <param name="value">Значение.</param>
        /// <param name="maxDecimals">Максимальное количество знаков после запятой (по умолчанию 5).</param>
        /// <returns>Текстовое представление.</returns>
        public static string ToNormalizedString(double value, int maxDecimals = 5)
        {
            if (double.IsNaN(value))
            {
                return "NaN";
            }

            if (double.IsPositiveInfinity(value))
            {
                return "Infinity";
            }

            if (double.IsNegativeInfinity(value))
            {
                return "-Infinity";
            }

            // Нормализуем -0.0 в 0
            if (value == 0d)
            {
                return "0";
            }

            Span<char> formatBuf = stackalloc char[20];
            formatBuf[0] = '0';
            var formatLen = 1;

            if (maxDecimals > 0)
            {
                var clampedDecimals = Math.Clamp(maxDecimals, 1, 15);
                formatBuf[1] = '.';
                formatBuf.Slice(2, clampedDecimals).Fill('#');
                formatLen = 2 + clampedDecimals;
            }

            Span<char> dest = stackalloc char[384];
            if (value.TryFormat(dest, out var charsWritten, formatBuf[..formatLen], CultureInfo.InvariantCulture))
            {
                var span = dest[..charsWritten];
                return span.SequenceEqual("-0") ? "0" : new string(span);
            }

            return value.ToString("G", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Расширенное форматирование числа в строку (время "T"/"T1", проценты "P"/"P1"/"P2" или стандартный формат).
        /// </summary>
        /// <param name="value">Значение (для форматов времени — количество секунд).</param>
        /// <param name="format">Код формата.</param>
        /// <returns>Текстовое представление.</returns>
        public static string ToStringFormat(double value, string format)
        {
            switch (format)
            {
                case Time:
                    {
                        var isNegative = value < 0d;
                        var totalSeconds = (int)Math.Abs(value);
                        var mins = totalSeconds / 60;
                        var secs = totalSeconds % 60;
                        var sign = isNegative ? "-" : string.Empty;
                        return string.Create(CultureInfo.InvariantCulture, $"{sign}{mins:00}:{secs:00}");
                    }
                case TimeFull:
                    {
                        var isNegative = value < 0d;
                        var totalSeconds = (int)Math.Abs(value);
                        var hours = totalSeconds / 3600;
                        var mins = (totalSeconds % 3600) / 60;
                        var secs = totalSeconds % 60;
                        var sign = isNegative ? "-" : string.Empty;
                        return string.Create(CultureInfo.InvariantCulture, $"{sign}{hours:00}:{mins:00}:{secs:00}");
                    }
                case Percent:
                    {
                        return string.Create(CultureInfo.InvariantCulture, $"{value * 100d:F0}%");
                    }
                case Percent1:
                    {
                        return string.Create(CultureInfo.InvariantCulture, $"{value * 100d:F1}%");
                    }
                case Percent2:
                    {
                        return string.Create(CultureInfo.InvariantCulture, $"{value * 100d:F2}%");
                    }
                default:
                    {
                        return value.ToString(format, CultureInfo.InvariantCulture);
                    }
            }
        }
        #endregion
    }
    /**@}*/
}
