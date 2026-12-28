using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Lotus.Core
{
    /** \addtogroup CoreExtension
    *@{*/
    /// <summary>
    /// Статический класс, реализующий методы расширений числовых типов платформы .NET 10.
    /// </summary>
    public static class XNumbersExtension
    {
        #region Range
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
        #endregion

        #region Comparison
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
            return Approximately<float>(value, other, epsilon);
        }

        /// <summary>
        /// Приближённое сравнение двух значений <see cref="double"/> со стандартным допуском <c>1e-5</c>.
        /// </summary>
        /// <param name="value">Первое значение.</param>
        /// <param name="other">Второе значение.</param>
        /// <param name="epsilon">Допустимая погрешность.</param>
        /// <returns><see langword="true"/>, если значения приблизительно равны.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(this double value, double other, double epsilon = 1e-5)
        {
            return Approximately<double>(value, other, epsilon);
        }
        #endregion

        #region Flags
        /// <summary>
        /// Проверка, что в значении установлены все биты указанного флага.
        /// </summary>
        /// <param name="value">Значение.</param>
        /// <param name="flag">Проверяемый флаг (одиночный или составной).</param>
        /// <returns><see langword="true"/>, если все биты <paramref name="flag"/> установлены в <paramref name="value"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsFlagSet(this int value, int flag)
        {
            return (value & flag) == flag;
        }

        /// <summary>
        /// Проверка, что в значении установлен хотя бы один бит из указанной маски.
        /// </summary>
        /// <param name="value">Значение.</param>
        /// <param name="flags">Проверяемая маска флагов.</param>
        /// <returns><see langword="true"/>, если пересечение масок не равно нулю.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasAnyFlag(this int value, int flags)
        {
            return (value & flags) != 0;
        }
        #endregion

        #region Formatting
        /// <summary>
        /// Форматирование объёма информации в компактный строковый вид с суффиксом (B, KB, MB, GB, TB).
        /// </summary>
        /// <param name="bytes">Размер в байтах (поддерживаются отрицательные значения и <see cref="int.MinValue"/>).</param>
        /// <param name="useBinaryUnits">
        /// <see langword="true"/> — двоичные единицы с шагом 1024 (KiB, MiB, GiB, TiB);
        /// <see langword="false"/> — десятичные единицы с шагом 1000 (KB, MB, GB, TB).
        /// </param>
        /// <returns>Форматированная строка объёма информации.</returns>
        public static string ToShortString(this int bytes, bool useBinaryUnits = false)
        {
            return XNumberFormatter.ToShortString(bytes, useBinaryUnits);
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
            return XNumberFormatter.ToShortString(bytes, useBinaryUnits);
        }

        /// <summary>
        /// Потокобезопасное преобразование числа с плавающей точкой в нормализованное строковое представление
        /// (до 5 знаков после запятой без незначащих нулей и без научной нотации для обычных чисел).
        /// </summary>
        /// <param name="value">Значение.</param>
        /// <param name="maxDecimals">Максимальное количество знаков после запятой (по умолчанию 5).</param>
        /// <returns>Текстовое представление.</returns>
        public static string ToNormalizedString(this float value, int maxDecimals = 5)
        {
            return XNumberFormatter.ToNormalizedString(value, maxDecimals);
        }

        /// <summary>
        /// Потокобезопасное преобразование числа двойной точности в нормализованное строковое представление
        /// (до 5 знаков после запятой без незначащих нулей и без научной нотации для обычных чисел).
        /// </summary>
        /// <param name="value">Значение.</param>
        /// <param name="maxDecimals">Максимальное количество знаков после запятой (по умолчанию 5).</param>
        /// <returns>Текстовое представление.</returns>
        public static string ToNormalizedString(this double value, int maxDecimals = 5)
        {
            return XNumberFormatter.ToNormalizedString(value, maxDecimals);
        }

        /// <summary>
        /// Расширенное форматирование числа в строку (время "T"/"T1", проценты "P"/"P1"/"P2" или стандартный формат).
        /// </summary>
        /// <param name="value">Значение (для форматов времени — количество секунд).</param>
        /// <param name="format">Код формата.</param>
        /// <returns>Текстовое представление.</returns>
        public static string ToStringFormat(this float value, string format)
        {
            return XNumberFormatter.ToStringFormat(value, format);
        }

        /// <summary>
        /// Расширенное форматирование числа в строку (время "T"/"T1", проценты "P"/"P1"/"P2" или стандартный формат).
        /// </summary>
        /// <param name="value">Значение (для форматов времени — количество секунд).</param>
        /// <param name="format">Код формата.</param>
        /// <returns>Текстовое представление.</returns>
        public static string ToStringFormat(this double value, string format)
        {
            return XNumberFormatter.ToStringFormat(value, format);
        }
        #endregion

        #region Unity Color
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
    }
    /**@}*/
}
