using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;

namespace Lotus.Core
{
    /** \addtogroup CoreExtension
    *@{*/
    /// <summary>
    /// Статический класс, реализующий методы расширений числовых типов платформы .NET 10.
    /// </summary>
    public static class XNumbersExtension
    {
        #region Generic Math (INumber<T>)
        /// <summary>
        /// Проверка нахождения значения в указанном диапазоне (включая границы).
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="value">Проверяемое значение.</param>
        /// <param name="from">Нижняя граница диапазона.</param>
        /// <param name="to">Верхняя граница диапазона.</param>
        /// <returns><see langword="true"/>, если значение находится в диапазоне; иначе <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Between<TNumber>(this TNumber value, TNumber from, TNumber to)
            where TNumber : INumber<TNumber>
        {
            return value >= from && value <= to;
        }

        /// <summary>
        /// Ограничение значения указанным диапазоном [min..max].
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="value">Исходное значение.</param>
        /// <param name="min">Минимальное допустимое значение.</param>
        /// <param name="max">Максимальное допустимое значение.</param>
        /// <returns>Ограниченное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber Clamp<TNumber>(this TNumber value, TNumber min, TNumber max)
            where TNumber : INumber<TNumber>
        {
            return TNumber.Clamp(value, min, max);
        }

        /// <summary>
        /// Линейное отображение значения из исходного диапазона [inMin..inMax] в целевой диапазон [outMin..outMax].
        /// </summary>
        /// <typeparam name="TFloat">Тип с плавающей точкой.</typeparam>
        /// <param name="value">Исходное значение.</param>
        /// <param name="inMin">Минимум исходного диапазона.</param>
        /// <param name="inMax">Максимум исходного диапазона.</param>
        /// <param name="outMin">Минимум целевого диапазона.</param>
        /// <param name="outMax">Максимум целевого диапазона.</param>
        /// <returns>Преобразованное значение в целевом диапазоне.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TFloat Remap<TFloat>(this TFloat value, TFloat inMin, TFloat inMax, TFloat outMin, TFloat outMax)
            where TFloat : IFloatingPoint<TFloat>
        {
            if (inMax == inMin)
            {
                return outMin;
            }

            var t = (value - inMin) / (inMax - inMin);
            return outMin + t * (outMax - outMin);
        }

        /// <summary>
        /// Приближённое сравнение двух чисел с плавающей точкой с заданной погрешностью.
        /// </summary>
        /// <typeparam name="TFloat">Тип с плавающей точкой.</typeparam>
        /// <param name="value">Первое значение.</param>
        /// <param name="other">Второе значение.</param>
        /// <param name="epsilon">Допустимая абсолютная погрешность.</param>
        /// <returns><see langword="true"/>, если разница не превышает <paramref name="epsilon"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately<TFloat>(this TFloat value, TFloat other, TFloat epsilon)
            where TFloat : IFloatingPoint<TFloat>
        {
            return TFloat.Abs(value - other) <= epsilon;
        }
        #endregion

        #region Int32 & Int64
        /// <summary>
        /// Форматирование объёма информации в компактный строковый вид с суффиксом (B, KB, MB, GB, TB).
        /// </summary>
        /// <param name="bytes">Размер в байтах (поддерживаются отрицательные значения и <see cref="int.MinValue"/>).</param>
        /// <param name="useBinaryUnits">
        /// <see langword="true"/> — двоичные единицы с шагом 1024 (KiB/MiB/GiB);
        /// <see langword="false"/> — десятичные единицы СИ с шагом 1000 (KB/MB/GB).
        /// </param>
        /// <returns>Форматированная строка объёма информации.</returns>
        public static string ToShortString(this int bytes, bool useBinaryUnits = false)
        {
            return ((long)bytes).ToShortString(useBinaryUnits);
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
        public static string ToShortString(this long bytes, bool useBinaryUnits = false)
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

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Преобразование к 32-битному цветовому значению из формата RGBA (0xRRGGBBAA).
        /// </summary>
        /// <param name="rgba">Цвет в формате RGBA.</param>
        /// <returns>32-битное цветовое значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UnityEngine.Color32 ToColor32(this int rgba)
        {
            return unchecked((uint)rgba).ToColor32();
        }

        /// <summary>
        /// Преобразование к цветовому значению из формата RGBA (0xRRGGBBAA).
        /// </summary>
        /// <param name="rgba">Цвет в формате RGBA.</param>
        /// <returns>Цветовое значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UnityEngine.Color ToColor(this int rgba)
        {
            return unchecked((uint)rgba).ToColor();
        }
#endif
        #endregion

        #region UInt32
#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Преобразование к 32-битному цветовому значению из формата RGBA (0xRRGGBBAA).
        /// </summary>
        /// <param name="rgba">Цвет в формате RGBA.</param>
        /// <returns>32-битное цветовое значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UnityEngine.Color32 ToColor32(this uint rgba)
        {
            return new UnityEngine.Color32(
                (byte)(rgba >> 24),
                (byte)(rgba >> 16),
                (byte)(rgba >> 8),
                (byte)rgba);
        }

        /// <summary>
        /// Преобразование к цветовому значению из формата RGBA (0xRRGGBBAA).
        /// </summary>
        /// <param name="rgba">Цвет в формате RGBA.</param>
        /// <returns>Цветовое значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UnityEngine.Color ToColor(this uint rgba)
        {
            const float factor = 1.0f / 255.0f;
            return new UnityEngine.Color(
                factor * (byte)(rgba >> 24),
                factor * (byte)(rgba >> 16),
                factor * (byte)(rgba >> 8),
                factor * (byte)rgba);
        }
#endif
        #endregion

        #region Single & Double
        /// <summary>
        /// Потокобезопасное преобразование числа с плавающей точкой в нормализованное строковое представление
        /// (до 5 знаков после запятой без незначащих нулей и без научной нотации для обычных чисел).
        /// </summary>
        /// <param name="value">Значение.</param>
        /// <param name="maxDecimals">Максимальное количество знаков после запятой (по умолчанию 5).</param>
        /// <returns>Текстовое представление.</returns>
        public static string ToNormalizedString(this float value, int maxDecimals = 5)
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
        public static string ToStringFormat(this float value, string format)
        {
            switch (format)
            {
                case "T":
                    {
                        var isNegative = value < 0f;
                        var totalSeconds = (int)MathF.Abs(value);
                        var mins = totalSeconds / 60;
                        var secs = totalSeconds % 60;
                        var sign = isNegative ? "-" : string.Empty;
                        return string.Create(CultureInfo.InvariantCulture, $"{sign}{mins:00}:{secs:00}");
                    }
                case "T1":
                    {
                        var isNegative = value < 0f;
                        var totalSeconds = (int)MathF.Abs(value);
                        var hours = totalSeconds / 3600;
                        var mins = (totalSeconds % 3600) / 60;
                        var secs = totalSeconds % 60;
                        var sign = isNegative ? "-" : string.Empty;
                        return string.Create(CultureInfo.InvariantCulture, $"{sign}{hours:00}:{mins:00}:{secs:00}");
                    }
                case "P":
                    {
                        return string.Create(CultureInfo.InvariantCulture, $"{value * 100f:F0}%");
                    }
                case "P1":
                    {
                        return string.Create(CultureInfo.InvariantCulture, $"{value * 100f:F1}%");
                    }
                case "P2":
                    {
                        return string.Create(CultureInfo.InvariantCulture, $"{value * 100f:F2}%");
                    }
                default:
                    {
                        return value.ToString(format, CultureInfo.InvariantCulture);
                    }
            }
        }

        /// <summary>
        /// Приближённое сравнение двух значений <see cref="float"/> со стандартным допуском <c>1e-5f</c>.
        /// </summary>
        /// <param name="value">Первое значение.</param>
        /// <param name="other">Второе значение.</param>
        /// <param name="epsilon">Допустимая погрешность.</param>
        /// <returns><see langword="true"/>, если значения приблизительно равны.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(this float value, float other, float epsilon = 1e-5f)
        {
            return MathF.Abs(value - other) <= epsilon;
        }
        #endregion
    }
    /**@}*/
}