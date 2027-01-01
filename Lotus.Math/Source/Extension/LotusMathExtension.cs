using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Lotus.Maths.Extensions
{
    /**
     * \defgroup MathExtension Методы расширений
     * \ingroup Math
     * \brief Общие методы расширения для базовых математических типов платформы NET.
     * @{
     */
    /// <summary>
    /// Статический класс, реализующий методы расширений числовых типов платформы .NET 10.
    /// </summary>
    public static class XMathExtension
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
            where TNumber : unmanaged, INumber<TNumber>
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
            where TNumber : unmanaged, INumber<TNumber>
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
            where TNumber : unmanaged, INumber<TNumber>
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
            where TFloat : unmanaged, IFloatingPoint<TFloat>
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
            var tolerance = XMathConstants<TNumber>.ZeroToleranceSqr;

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
        /// Проверка на нулевое значение с учётом точности числового типа.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="value">Значение.</param>
        /// <returns>Статус проверки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsZero<TNumber>(this TNumber value)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var tolerance = XMathConstants<TNumber>.ZeroTolerance;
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
            where TFloat : unmanaged, IFloatingPoint<TFloat>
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
        public static bool Approximately(this float value, float other, float epsilon = XMathConstants.Epsilon_F)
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
        public static bool Approximately(this double value, double other, double epsilon = XMathConstants.Epsilon_D)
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
            if (s <= XMathConstants<TNumber>.ZeroTolerance)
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
    }
    /**@}*/
}