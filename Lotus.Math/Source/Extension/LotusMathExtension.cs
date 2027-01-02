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
            return TNumber.Clamp(value, TNumber.Zero, TNumber.One);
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
            return outMin + (t * (outMax - outMin));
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

        #region Comparison Zero
        /// <summary>
        /// Проверка на нулевое значение с учётом точности числового типа (1e-12f / 1e-18).
        /// </summary>
        /// <remarks>
        /// Где применять: сравнение квадратов величин (<c>SqrLength</c>, <c>SqrDistance</c>, скалярное произведение),
        /// чтобы избежать лишнего извлечения квадратного корня без потери точности.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="value">Значение.</param>
        /// <returns>Статус проверки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsZeroWithToleranceSqr<TNumber>(this TNumber value)
            where TNumber : unmanaged, INumber<TNumber> =>
            IsDifferenceWithinTolerance(value, TNumber.Zero, XMathConstants.ZeroToleranceSqr_F, XMathConstants.ZeroToleranceSqr_D, 1e-3f);

        /// <summary>
        /// Проверка на нулевое значение с учётом точности числового типа (1e-6 / 1e-9).
        /// </summary>
        /// <remarks>
        /// Где применять: защита от деления на ноль (<c>IsZero</c>, <c>InvSqrt</c>, нормализация векторов),
        /// проверка вырожденности матриц (<c>Determinant</c>) и параллельности осей в 3D-геометрии.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="value">Значение.</param>
        /// <returns>Статус проверки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsZeroWithTolerance<TNumber>(this TNumber value)
            where TNumber : unmanaged, INumber<TNumber> =>
            IsDifferenceWithinTolerance(value, TNumber.Zero, XMathConstants.ZeroTolerance_F, XMathConstants.ZeroTolerance_D, 1e-3f);

        /// <summary>
        /// Проверка на нулевое значение с учётом точности числового типа (1e-5f / 1e-7).
        /// </summary>
        /// <remarks>
        /// Где применять: приближённое сравнение координат (<c>Approximately</c>), проверка попадания точки на плоскость,
        /// прямую или грань после цепочки матричных трансформаций и тригонометрических вычислений.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="value">Значение.</param>
        /// <returns>Статус проверки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsZeroWithEpsilon<TNumber>(this TNumber value)
            where TNumber : unmanaged, INumber<TNumber> =>
            IsDifferenceWithinTolerance(value, TNumber.Zero, XMathConstants.Epsilon_F, XMathConstants.Epsilon_D, 2e-3f);

        /// <summary>
        /// Проверка на нулевое значение с учётом точности числового типа (1e-3f / 1e-3).
        /// </summary>
        /// <remarks>
        /// Где применять: интерфейс пользователя (UI), слайдеры, гизмо в редакторе,
        /// анимационные переходы и визуальная остановка объектов (например, завершение твина).
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsZeroWithEpsilon3<TNumber>(this TNumber value)
            where TNumber : unmanaged, INumber<TNumber> =>
            IsDifferenceWithinTolerance(value, TNumber.Zero, XMathConstants.Epsilon3_F, XMathConstants.Epsilon3_D, 1e-2f);
        #endregion

        #region Comparison One
        /// <summary>
        /// Проверка на единичное значение с учётом точности числового типа (1e-12f / 1e-18).
        /// </summary>
        /// <remarks>
        /// Где применять: проверка нормализованности векторов и кватернионов (<c>LengthSquared == 1</c>),
        /// проверка ортонормированности базиса и единичного масштаба в матрицах трансформаций.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="value">Значение.</param>
        /// <returns>Статус проверки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsOneWithToleranceSqr<TNumber>(this TNumber value)
            where TNumber : unmanaged, INumber<TNumber> =>
            IsDifferenceWithinTolerance(value, TNumber.One, XMathConstants.ZeroToleranceSqr_F, XMathConstants.ZeroToleranceSqr_D, 1e-3f);

        /// <summary>
        /// Проверка на единичное значение с учётом точности числового типа (1e-6 / 1e-9).
        /// </summary>
        /// <remarks>
        /// Где применять: проверка нормализованности векторов и кватернионов (<c>LengthSquared == 1</c>),
        /// проверка ортонормированности базиса и единичного масштаба в матрицах трансформаций.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="value">Значение.</param>
        /// <returns>Статус проверки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsOneWithTolerance<TNumber>(this TNumber value)
            where TNumber : unmanaged, INumber<TNumber> =>
            IsDifferenceWithinTolerance(value, TNumber.One, XMathConstants.ZeroTolerance_F, XMathConstants.ZeroTolerance_D, 1e-3f);

        /// <summary>
        /// Проверка на единичное значение с учётом точности числового типа (1e-5f / 1e-7).
        /// </summary>
        /// <remarks>
        /// Где применять: проверка нормализованности векторов и кватернионов (<c>LengthSquared == 1</c>),
        /// проверка ортонормированности базиса и единичного масштаба в матрицах трансформаций.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="value">Значение.</param>
        /// <returns>Статус проверки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsOneWithEpsilon<TNumber>(this TNumber value)
            where TNumber : unmanaged, INumber<TNumber> =>
            IsDifferenceWithinTolerance(value, TNumber.One, XMathConstants.Epsilon_F, XMathConstants.Epsilon_D, 2e-3f);

        /// <summary>
        /// Проверка на единичное значение с учётом точности числового типа (1e-3f / 1e-3).
        /// </summary>
        /// <remarks>
        /// Где применять: интерфейс пользователя (UI), слайдеры, гизмо в редакторе,
        /// анимационные переходы и визуальная остановка объектов (например, завершение твина).
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="value">Значение.</param>
        /// <returns>Статус проверки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsOneWithEpsilon3<TNumber>(this TNumber value)
            where TNumber : unmanaged, INumber<TNumber> =>
            IsDifferenceWithinTolerance(value, TNumber.One, XMathConstants.Epsilon3_F, XMathConstants.Epsilon3_D, 1e-2f);
        #endregion

        #region Approximately With Tolerance
        /// <summary>
        /// Приближённое сравнение двух значений с порогом квадратов величин (<c>ZeroToleranceSqr</c>).
        /// </summary>
        /// <remarks>
        /// Где применять: сравнение квадратов длин, расстояний и площадей (<c>SqrLength</c>, <c>SqrDistance</c>),
        /// когда значения очень близки к нулю, чтобы избежать лишнего извлечения квадратного корня без потери точности.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="a">Первое значение.</param>
        /// <param name="b">Второе значение.</param>
        /// <returns>Статус проверки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool ApproximatelyWithToleranceSqr<TNumber>(this TNumber a, TNumber b)
            where TNumber : unmanaged, INumber<TNumber> =>
            IsDifferenceWithinTolerance(a, b, XMathConstants.ZeroToleranceSqr_F, XMathConstants.ZeroToleranceSqr_D, 1e-3f);

        /// <summary>
        /// Приближённое сравнение двух значений с порогом нуля (<c>ZeroTolerance</c>).
        /// </summary>
        /// <remarks>
        /// Где применять: высокоточное сравнение скалярных результатов вычислений, детерминантов,
        /// скалярных произведений и компонент матриц без накопленной погрешности.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="a">Первое значение.</param>
        /// <param name="b">Второе значение.</param>
        /// <returns>Статус проверки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool ApproximatelyWithTolerance<TNumber>(this TNumber a, TNumber b)
            where TNumber : unmanaged, INumber<TNumber> =>
            IsDifferenceWithinTolerance(a, b, XMathConstants.ZeroTolerance_F, XMathConstants.ZeroTolerance_D, 1e-3f);

        /// <summary>
        /// Приближённое сравнение двух значений с рабочим геометрическим эпсилоном (<c>Epsilon</c>).
        /// </summary>
        /// <remarks>
        /// Где применять: сравнение координат точек, компонент векторов, углов и кватернионов после матричных трансформаций,
        /// а также сшивка вершин мешей и геометрические пересечения (рейкасты).
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="a">Первое значение.</param>
        /// <param name="b">Второе значение.</param>
        /// <returns>Статус проверки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool ApproximatelyWithEpsilon<TNumber>(this TNumber a, TNumber b)
            where TNumber : unmanaged, INumber<TNumber> =>
            IsDifferenceWithinTolerance(a, b, XMathConstants.Epsilon_F, XMathConstants.Epsilon_D, 2e-3f);

        /// <summary>
        /// Приближённое сравнение двух значений с грубым пользовательским допуском (<c>Epsilon3</c>).
        /// </summary>
        /// <remarks>
        /// Где применять: сравнение значений в интерфейсе пользователя (UI), слайдерах, инспекторах свойств,
        /// привязка к сетке (snapping) и определение достижения целевого значения в анимациях и твинах.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="a">Первое значение.</param>
        /// <param name="b">Второе значение.</param>
        /// <returns>Статус проверки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool ApproximatelyWithEpsilon3<TNumber>(this TNumber a, TNumber b)
            where TNumber : unmanaged, INumber<TNumber> =>
            IsDifferenceWithinTolerance(a, b, XMathConstants.Epsilon3_F, XMathConstants.Epsilon3_D, 1e-2f);
        #endregion

        #region Approximately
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

        #region Private Methods
        /// <summary>
        /// Проверка на разницу между двумя значениями с учётом точности числового типа.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип.</typeparam>
        /// <param name="a">Первое значение.</param>
        /// <param name="b">Второе значение.</param>
        /// <param name="toleranceF">Допустимая погрешность для float.</param>
        /// <param name="toleranceD">Допустимая погрешность для double.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool IsDifferenceWithinTolerance<TNumber>(TNumber a, TNumber b, float toleranceF,
            double toleranceD, float toleranceHalf) where TNumber : unmanaged, INumber<TNumber>
        {
            if (typeof(TNumber) == typeof(float))
            {
                return Math.Abs(float.CreateChecked(a) - float.CreateChecked(b)) < toleranceF;
            }

            if (typeof(TNumber) == typeof(double))
            {
                return Math.Abs(double.CreateChecked(a) - double.CreateChecked(b)) < toleranceD;
            }

            if (typeof(TNumber) == typeof(decimal))
            {
                return Math.Abs(decimal.CreateChecked(a) - decimal.CreateChecked(b)) < (decimal)toleranceD;
            }

            if (typeof(TNumber) == typeof(Half))
            {
                return Math.Abs(float.CreateChecked(a) - float.CreateChecked(b)) < toleranceHalf;
            }

            return a == b;
        }
        #endregion
    }
    /**@}*/
}