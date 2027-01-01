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
        /// Ограничение значения диапазоном [0..1].
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="value">Исходное значение.</param>
        /// <returns>Ограниченное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber Clamp01<TNumber>(this TNumber value)
            where TNumber : INumber<TNumber>
        {
            return TNumber.Clamp(value, TNumber.CreateChecked(0), TNumber.CreateChecked(1));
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

        #region Calc
        /// <summary>
        /// Вычисление квадратного корня (в двойной точности).
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="value">Значение.</param>
        /// <returns>Квадратный корень.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Sqrt<TNumber>(this TNumber value)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return Math.Sqrt(double.CreateChecked(value));
        }

        /// <summary>
        /// Вычисление квадратного корня с возвратом результата в исходном или указанном числовом типе.
        /// </summary>
        /// <typeparam name="TNumber">Входной числовой тип.</typeparam>
        /// <typeparam name="TResult">Выходной числовой тип.</typeparam>
        /// <param name="value">Значение.</param>
        /// <returns>Квадратный корень.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TResult Sqrt<TNumber, TResult>(this TNumber value)
            where TNumber : unmanaged, INumber<TNumber>
            where TResult : unmanaged, INumber<TResult>
        {
            return TResult.CreateChecked(Math.Sqrt(double.CreateChecked(value)));
        }

        /// <summary>
        /// Вычисление обратного квадратного корня с защитой от деления на ноль.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="value">Значение.</param>
        /// <returns>Обратный квадратный корень (или 1.0 при околонулевом значении).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double InvSqrt<TNumber>(this TNumber value)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var result = Math.Sqrt(double.CreateChecked(value));
            var tolerance = typeof(TNumber) == typeof(float) ? 1e-6f : 1e-9;

            return result > tolerance ? 1.0 / result : 1.0;
        }

        /// <summary>
        /// Вычисление обратного квадратного корня с возвратом результата в указанном числовом типе.
        /// </summary>
        /// <typeparam name="TNumber">Входной числовой тип.</typeparam>
        /// <typeparam name="TResult">Выходной числовой тип.</typeparam>
        /// <param name="value">Значение.</param>
        /// <returns>Обратный квадратный корень.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TResult InvSqrt<TNumber, TResult>(this TNumber value)
            where TNumber : unmanaged, INumber<TNumber>
            where TResult : unmanaged, INumber<TResult>
        {
            return TResult.CreateChecked(value.InvSqrt());
        }
        #endregion

        #region Comparison
        /// <summary>
        /// Возвращает стандартный допуск нуля для указанного числового типа.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double GetZeroTolerance<TNumber>()
            where TNumber : unmanaged, INumber<TNumber>
        {
            if (typeof(TNumber) == typeof(float))
            {
                return 1e-6f;
            }

            if (typeof(TNumber) == typeof(double) || typeof(TNumber) == typeof(decimal))
            {
                return 1e-9;
            }

            if (typeof(TNumber) == typeof(Half))
            {
                return 1e-3;
            }

            return 0.0; // Для целочисленных типов (int, long и др.) сравнение строгое
        }

        /// <summary>
        /// Проверка на нулевое значение с учётом точности числового типа.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="value">Значение.</param>
        /// <returns>Статус проверки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsZero<TNumber>(this TNumber value)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var tolerance = GetZeroTolerance<TNumber>();
            return tolerance == 0.0
                ? value == TNumber.Zero
                : Math.Abs(double.CreateChecked(value)) < tolerance;
        }

        /// <summary>
        /// Проверка на нулевое значение с явным указанием погрешности.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="value">Значение.</param>
        /// <param name="tolerance">Погрешность.</param>
        /// <returns>Статус проверки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsZero<TNumber>(this TNumber value, double tolerance)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return Math.Abs(double.CreateChecked(value)) < tolerance;
        }

        /// <summary>
        /// Проверка на единичное значение с учётом точности числового типа.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="value">Значение.</param>
        /// <returns>Статус проверки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsOne<TNumber>(this TNumber value)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return IsZero(value - TNumber.One);
        }

        /// <summary>
        /// Проверка на единичное значение с явным указанием погрешности.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="value">Значение.</param>
        /// <param name="tolerance">Погрешность.</param>
        /// <returns>Статус проверки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsOne<TNumber>(this TNumber value, double tolerance)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return IsZero(value - TNumber.One, tolerance);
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

        #region Round
        /// <summary>
        /// Округление значения до ближайшего кратного указанному шагу (привязка к сетке).
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип значения.</typeparam>
        /// <typeparam name="TStep">Числовой тип шага округления.</typeparam>
        /// <param name="value">Исходное значение.</param>
        /// <param name="step">Шаг округления (например, 5, 0.25 или 0.1).</param>
        /// <returns>Округлённое значение в двойной точности.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double RoundToNearest<TNumber, TStep>(this TNumber value, TStep step)
            where TNumber : unmanaged, INumber<TNumber>
            where TStep : unmanaged, INumber<TStep>
        {
            var s = Math.Abs(double.CreateChecked(step));
            if (s <= 1e-9)
            {
                return double.CreateChecked(value);
            }

            var v = double.CreateChecked(value);
            return Math.Round(v / s, MidpointRounding.AwayFromZero) * s;
        }

        /// <summary>
        /// Округление значения до ближайшего кратного указанному шагу с возвратом в исходном числовом типе.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип значения и результата.</typeparam>
        /// <param name="value">Исходное значение.</param>
        /// <param name="step">Шаг округления.</param>
        /// <returns>Округлённое значение типа <typeparamref name="TNumber"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber RoundToNearest<TNumber>(this TNumber value, TNumber step)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return TNumber.CreateChecked(value.RoundToNearest<TNumber, TNumber>(step));
        }
        #endregion

        #region Angle
        /// <summary>
        /// Нормализация угла в пределах от 0 до 360 градусов.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="angle">Угол в градусах.</param>
        /// <returns>Нормализованный угол в пределах [0, 360).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double AngleNormalizationFull<TNumber>(this TNumber angle)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var value = double.CreateChecked(angle);
            if (value is >= 360.0 or < 0.0)
            {
                value -= Math.Floor(value / 360.0) * 360.0;
            }
            return value;
        }

        /// <summary>
        /// Нормализация угла в пределах от 0 до 360 градусов с возвратом в указанном типе.
        /// </summary>
        /// <typeparam name="TNumber">Входной числовой тип.</typeparam>
        /// <typeparam name="TResult">Выходной числовой тип.</typeparam>
        /// <param name="angle">Угол в градусах.</param>
        /// <returns>Нормализованный угол в пределах [0, 360).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TResult AngleNormalizationFull<TNumber, TResult>(this TNumber angle)
            where TNumber : unmanaged, INumber<TNumber>
            where TResult : unmanaged, INumber<TResult>
        {
            return TResult.CreateChecked(angle.AngleNormalizationFull());
        }

        /// <summary>
        /// Нормализация угла в пределах от -180 до 180 градусов.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="angle">Угол в градусах.</param>
        /// <returns>Нормализованный угол в пределах (-180, 180].</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double AngleNormalizationHalf<TNumber>(this TNumber angle)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var degreeNorm = angle.AngleNormalizationFull();
            if (degreeNorm > 180.0)
            {
                degreeNorm -= 360.0;
            }
            return degreeNorm;
        }

        /// <summary>
        /// Нормализация угла в пределах от -180 до 180 градусов с возвратом в указанном типе.
        /// </summary>
        /// <typeparam name="TNumber">Входной числовой тип.</typeparam>
        /// <typeparam name="TResult">Выходной числовой тип.</typeparam>
        /// <param name="angle">Угол в градусах.</param>
        /// <returns>Нормализованный угол в пределах (-180, 180].</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TResult AngleNormalizationHalf<TNumber, TResult>(this TNumber angle)
            where TNumber : unmanaged, INumber<TNumber>
            where TResult : unmanaged, INumber<TResult>
        {
            return TResult.CreateChecked(angle.AngleNormalizationHalf());
        }

        /// <summary>
        /// Ограничение угла в заданном диапазоне с предварительной нормализацией в [-180, 180].
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="angle">Угол в градусах.</param>
        /// <param name="min">Минимальный угол.</param>
        /// <param name="max">Максимальный угол.</param>
        /// <returns>Ограниченный угол.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double AngleClamp<TNumber>(this TNumber angle, double min, double max)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var value = angle.AngleNormalizationHalf();
            return Math.Clamp(value, min, max);
        }

        /// <summary>
        /// Ограничение угла в заданном диапазоне с возвратом в указанном типе.
        /// </summary>
        /// <typeparam name="TNumber">Входной числовой тип.</typeparam>
        /// <typeparam name="TResult">Выходной числовой тип.</typeparam>
        /// <param name="angle">Угол в градусах.</param>
        /// <param name="min">Минимальный угол.</param>
        /// <param name="max">Максимальный угол.</param>
        /// <returns>Ограниченный угол.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TResult AngleClamp<TNumber, TResult>(this TNumber angle, double min, double max)
            where TNumber : unmanaged, INumber<TNumber>
            where TResult : unmanaged, INumber<TResult>
        {
            return TResult.CreateChecked(angle.AngleClamp(min, max));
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
