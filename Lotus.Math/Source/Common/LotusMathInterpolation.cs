using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Lotus.Maths.Extensions;

namespace Lotus.Maths
{
    /** \addtogroup MathCommon
    *@{*/
    /// <summary>
    /// Статический класс реализующий методы интерполяции данных.
    /// </summary>
    public static class XMathInterpolation
    {
        #region Interpolation methods
        /// <summary>
        /// Линейная интерполяция значения (без ограничения параметра времени).
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип значений.</typeparam>
        /// <param name="start">Начальное значение.</param>
        /// <param name="end">Конечное значение.</param>
        /// <param name="time">Параметр интерполяции (обычно от 0 до 1).</param>
        /// <returns>Интерполированное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber Lerp<TNumber>(TNumber start, TNumber end, double time)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var s = double.CreateChecked(start);
            var e = double.CreateChecked(end);
            return TNumber.CreateChecked(s + ((e - s) * time));
        }

        /// <summary>
        /// Линейная интерполяция значения с ограничением параметра времени в диапазоне [0, 1].
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип значений.</typeparam>
        /// <param name="start">Начальное значение.</param>
        /// <param name="end">Конечное значение.</param>
        /// <param name="time">Параметр интерполяции от 0 до 1.</param>
        /// <returns>Интерполированное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber LerpClamped<TNumber>(TNumber start, TNumber end, double time)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return Lerp(start, end, Math.Clamp(time, 0.0, 1.0));
        }

        /// <summary>
        /// Обратная линейная интерполяция (вычисляет параметр t в диапазоне [0, 1], соответствующий значению <paramref name="value"/> между <paramref name="start"/> и <paramref name="end"/>).
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип значений.</typeparam>
        /// <param name="start">Начальное значение.</param>
        /// <param name="end">Конечное значение.</param>
        /// <param name="value">Промежуточное значение.</param>
        /// <returns>Параметр интерполяции в диапазоне [0, 1].</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber InverseLerp<TNumber>(TNumber start, TNumber end, TNumber value)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var s = double.CreateChecked(start);
            var e = double.CreateChecked(end);
            var v = double.CreateChecked(value);
            var delta = e - s;

            if (delta.IsZeroWithTolerance())
            {
                return TNumber.Zero;
            }

            return TNumber.CreateChecked(Math.Clamp((v - s) / delta, 0.0, 1.0));
        }

        /// <summary>
        /// Кривая интерполяции по Эрмиту (с нулевыми производными на концах).
        /// </summary>
        /// <remarks>
        /// https://en.wikipedia.org/wiki/Hermite_interpolation.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип значений.</typeparam>
        /// <param name="start">Начальное значение.</param>
        /// <param name="end">Конечное значение.</param>
        /// <param name="time">Время от 0 до 1.</param>
        /// <returns>Интерполированное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber Hermite<TNumber>(TNumber start, TNumber end, double time)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var s = double.CreateChecked(start);
            var e = double.CreateChecked(end);
            var t = time * time * (3.0 - (2.0 * time));
            return TNumber.CreateChecked(s + ((e - s) * t));
        }

        /// <summary>
        /// Синусоидальная интерполяция (плавное замедление у верхней границы).
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип значений.</typeparam>
        /// <param name="start">Начальное значение.</param>
        /// <param name="end">Конечное значение.</param>
        /// <param name="time">Время от 0 до 1.</param>
        /// <returns>Интерполированное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber Sinerp<TNumber>(TNumber start, TNumber end, double time)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return Lerp(start, end, Math.Sin(time * (Math.PI * 0.5)));
        }

        /// <summary>
        /// Косинусоидальная интерполяция (плавное ускорение от начальной границы).
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип значений.</typeparam>
        /// <param name="start">Начальное значение.</param>
        /// <param name="end">Конечное значение.</param>
        /// <param name="time">Время от 0 до 1.</param>
        /// <returns>Интерполированное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber Coserp<TNumber>(TNumber start, TNumber end, double time)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return Lerp(start, end, 1.0 - Math.Cos(time * (Math.PI * 0.5)));
        }

        /// <summary>
        /// Плавная кубическая интерполяция Эрмита в границах от 0 до 1.
        /// </summary>
        /// <remarks>
        /// https://en.wikipedia.org/wiki/Smoothstep.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип аргумента.</typeparam>
        /// <param name="amount">Значение в границах от 0 до 1.</param>
        /// <returns>Интерполированное значение в диапазоне [0, 1].</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber SmoothStep<TNumber>(this TNumber amount)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var t = Math.Clamp(double.CreateChecked(amount), 0.0, 1.0);
            return TNumber.CreateChecked(t * t * (3.0 - (2.0 * t)));
        }

        /// <summary>
        /// Сверхгладкая интерполяция Кена Перлина (5-й степени, с нулевыми 1-й и 2-й производными на концах) 
        /// в границах от 0 до 1.
        /// </summary>
        /// <remarks>
        /// https://en.wikipedia.org/wiki/Smoothstep#Variations.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип аргумента.</typeparam>
        /// <param name="amount">Значение в границах от 0 до 1.</param>
        /// <returns>Интерполированное значение в диапазоне [0, 1].</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber SmootherStep<TNumber>(this TNumber amount)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var t = Math.Clamp(double.CreateChecked(amount), 0.0, 1.0);
            return TNumber.CreateChecked(t * t * t * ((t * ((t * 6.0) - 15.0)) + 10.0));
        }

        /// <summary>
        /// Скалярная функция Smoothstep: отображает <paramref name="value"/> из 
        /// диапазона [<paramref name="start"/>, <paramref name="end"/>] в плавный переход [0, 1].
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип границ и значения.</typeparam>
        /// <param name="start">Нижняя граница диапазона.</param>
        /// <param name="end">Верхняя граница диапазона.</param>
        /// <param name="value">Входное значение.</param>
        /// <returns>Интерполированное значение в диапазоне [0, 1].</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber SmoothStep<TNumber>(TNumber start, TNumber end, TNumber value)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var t = double.CreateChecked(InverseLerp(start, end, value));
            return TNumber.CreateChecked(t * t * (3.0 - (2.0 * t)));
        }

        /// <summary>
        /// Скалярная функция Smootherstep: отображает <paramref name="value"/> 
        /// из диапазона [<paramref name="start"/>, <paramref name="end"/>] в сверхгладкий переход [0, 1].
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип границ и значения.</typeparam>
        /// <param name="start">Нижняя граница диапазона.</param>
        /// <param name="end">Верхняя граница диапазона.</param>
        /// <param name="value">Входное значение.</param>
        /// <returns>Интерполированное значение в диапазоне [0, 1].</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber SmootherStep<TNumber>(TNumber start, TNumber end, TNumber value)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var t = double.CreateChecked(InverseLerp(start, end, value));
            return TNumber.CreateChecked(t * t * t * ((t * ((t * 6.0) - 15.0)) + 10.0));
        }

        /// <summary>
        /// Двухмерная функция Гаусса.
        /// </summary>
        /// <remarks>
        /// http://en.wikipedia.org/wiki/Gaussian_function#Two-dimensional_Gaussian_function.
        /// </remarks>
        /// <typeparam name="TNumber">Числовой тип координат и параметров.</typeparam>
        /// <param name="amplitude">Амплитуда кривой.</param>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <param name="centerX">Центр по X.</param>
        /// <param name="centerY">Центр по Y.</param>
        /// <param name="sigmaX">Стандартное отклонение (ширина) по X.</param>
        /// <param name="sigmaY">Стандартное отклонение (ширина) по Y.</param>
        /// <returns>Значение функции Гаусса.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber Gauss<TNumber>(TNumber amplitude, TNumber x, TNumber y, TNumber centerX, TNumber centerY,
            TNumber sigmaX, TNumber sigmaY)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var amp = double.CreateChecked(amplitude);
            var cx = double.CreateChecked(x) - double.CreateChecked(centerX);
            var cy = double.CreateChecked(y) - double.CreateChecked(centerY);
            var sx = double.CreateChecked(sigmaX);
            var sy = double.CreateChecked(sigmaY);

            var componentX = (cx * cx) / (2.0 * sx * sx);
            var componentY = (cy * cy) / (2.0 * sy * sy);

            return TNumber.CreateChecked(amp * Math.Exp(-(componentX + componentY)));
        }

        /// <summary>
        /// Одномерная функция Гаусса.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип координат и параметров.</typeparam>
        /// <param name="amplitude">Амплитуда кривой.</param>
        /// <param name="x">Координата X.</param>
        /// <param name="center">Центр колокола.</param>
        /// <param name="sigma">Стандартное отклонение (ширина).</param>
        /// <returns>Значение функции Гаусса.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber Gauss<TNumber>(TNumber amplitude, TNumber x, TNumber center, TNumber sigma)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var amp = double.CreateChecked(amplitude);
            var cx = double.CreateChecked(x) - double.CreateChecked(center);
            var s = double.CreateChecked(sigma);

            return TNumber.CreateChecked(amp * Math.Exp(-(cx * cx) / (2.0 * s * s)));
        }
        #endregion
    }
    /**@}*/
}