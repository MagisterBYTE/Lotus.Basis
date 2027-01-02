using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Lotus.Maths.Extensions;

namespace Lotus.Maths
{
    /** \addtogroup MathGeometry2D
	*@{*/
    /// <summary>
    /// Двухмерная матрица размерностью 3х2.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип компоненты матрицы.</typeparam>
    /// <remarks>
    /// Неизменяемая обобщённая реализация двухмерной матрицы размерностью 3х2 на базе Generic Math
    /// для выполнения базовых аффинных трансформаций в 2D-пространстве.
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Matrix3x2<TNumber> : IEquatable<Matrix3x2<TNumber>>, ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Единичная матрица.
        /// </summary>
        public static readonly Matrix3x2<TNumber> Identity = new(
            TNumber.One, TNumber.Zero,
            TNumber.Zero, TNumber.One,
            TNumber.Zero, TNumber.Zero);

        /// <summary>
        /// Нулевая матрица.
        /// </summary>
        public static readonly Matrix3x2<TNumber> Zero = new(
            TNumber.Zero, TNumber.Zero,
            TNumber.Zero, TNumber.Zero,
            TNumber.Zero, TNumber.Zero);
        #endregion

        #region Static methods
        /// <summary>
        /// Сложение двух матриц.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <param name="result">Результат сложения.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Add(in Matrix3x2<TNumber> left, in Matrix3x2<TNumber> right, out Matrix3x2<TNumber> result)
        {
            result = new Matrix3x2<TNumber>(
                left.M11 + right.M11, left.M12 + right.M12,
                left.M21 + right.M21, left.M22 + right.M22,
                left.M31 + right.M31, left.M32 + right.M32);
        }

        /// <summary>
        /// Сложение двух матриц.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <returns>Результат сложения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> Add(in Matrix3x2<TNumber> left, in Matrix3x2<TNumber> right)
        {
            return new Matrix3x2<TNumber>(
                left.M11 + right.M11, left.M12 + right.M12,
                left.M21 + right.M21, left.M22 + right.M22,
                left.M31 + right.M31, left.M32 + right.M32);
        }

        /// <summary>
        /// Вычитание двух матриц.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <param name="result">Результат вычитания.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Subtract(in Matrix3x2<TNumber> left, in Matrix3x2<TNumber> right, out Matrix3x2<TNumber> result)
        {
            result = new Matrix3x2<TNumber>(
                left.M11 - right.M11, left.M12 - right.M12,
                left.M21 - right.M21, left.M22 - right.M22,
                left.M31 - right.M31, left.M32 - right.M32);
        }

        /// <summary>
        /// Вычитание двух матриц.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <returns>Результат вычитания.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> Subtract(in Matrix3x2<TNumber> left, in Matrix3x2<TNumber> right)
        {
            return new Matrix3x2<TNumber>(
                left.M11 - right.M11, left.M12 - right.M12,
                left.M21 - right.M21, left.M22 - right.M22,
                left.M31 - right.M31, left.M32 - right.M32);
        }

        /// <summary>
        /// Масштабирование матрицы на скаляр.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <param name="result">Результат умножения.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Multiply(in Matrix3x2<TNumber> left, TNumber right, out Matrix3x2<TNumber> result)
        {
            result = new Matrix3x2<TNumber>(
                left.M11 * right, left.M12 * right,
                left.M21 * right, left.M22 * right,
                left.M31 * right, left.M32 * right);
        }

        /// <summary>
        /// Масштабирование матрицы на скаляр.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <returns>Результат умножения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> Multiply(in Matrix3x2<TNumber> left, TNumber right)
        {
            return new Matrix3x2<TNumber>(
                left.M11 * right, left.M12 * right,
                left.M21 * right, left.M22 * right,
                left.M31 * right, left.M32 * right);
        }

        /// <summary>
        /// Масштабирование матрицы на скаляр типа <see cref="double"/>.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <returns>Результат умножения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> Multiply(in Matrix3x2<TNumber> left, double right)
        {
            return new Matrix3x2<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(left.M11) * right),
                TNumber.CreateChecked(double.CreateChecked(left.M12) * right),
                TNumber.CreateChecked(double.CreateChecked(left.M21) * right),
                TNumber.CreateChecked(double.CreateChecked(left.M22) * right),
                TNumber.CreateChecked(double.CreateChecked(left.M31) * right),
                TNumber.CreateChecked(double.CreateChecked(left.M32) * right));
        }

        /// <summary>
        /// Умножение двух матриц трансформации.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <param name="result">Результат умножения.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Multiply(in Matrix3x2<TNumber> left, in Matrix3x2<TNumber> right, out Matrix3x2<TNumber> result)
        {
            result = new Matrix3x2<TNumber>(
                (left.M11 * right.M11) + (left.M12 * right.M21),
                (left.M11 * right.M12) + (left.M12 * right.M22),
                (left.M21 * right.M11) + (left.M22 * right.M21),
                (left.M21 * right.M12) + (left.M22 * right.M22),
                (left.M31 * right.M11) + (left.M32 * right.M21) + right.M31,
                (left.M31 * right.M12) + (left.M32 * right.M22) + right.M32);
        }

        /// <summary>
        /// Умножение двух матриц трансформации.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <returns>Результат умножения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> Multiply(in Matrix3x2<TNumber> left, in Matrix3x2<TNumber> right)
        {
            Multiply(in left, in right, out var result);
            return result;
        }

        /// <summary>
        /// Деление матрицы на скаляр.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <param name="result">Результат деления.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Divide(in Matrix3x2<TNumber> left, TNumber right, out Matrix3x2<TNumber> result)
        {
            result = new Matrix3x2<TNumber>(
                left.M11 / right, left.M12 / right,
                left.M21 / right, left.M22 / right,
                left.M31 / right, left.M32 / right);
        }

        /// <summary>
        /// Деление матрицы на скаляр типа <see cref="double"/>.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <returns>Результат деления.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> Divide(in Matrix3x2<TNumber> left, double right)
        {
            var inv = 1.0 / right;
            return Multiply(in left, inv);
        }

        /// <summary>
        /// Покомпонентное деление двух матриц.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <param name="result">Результат деления.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Divide(in Matrix3x2<TNumber> left, in Matrix3x2<TNumber> right, out Matrix3x2<TNumber> result)
        {
            result = new Matrix3x2<TNumber>(
                left.M11 / right.M11, left.M12 / right.M12,
                left.M21 / right.M21, left.M22 / right.M22,
                left.M31 / right.M31, left.M32 / right.M32);
        }

        /// <summary>
        /// Отрицание всех элементов матрицы.
        /// </summary>
        /// <param name="value">Матрица.</param>
        /// <param name="result">Результат отрицания.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Negate(in Matrix3x2<TNumber> value, out Matrix3x2<TNumber> result)
        {
            result = new Matrix3x2<TNumber>(
                -value.M11, -value.M12,
                -value.M21, -value.M22,
                -value.M31, -value.M32);
        }

        /// <summary>
        /// Отрицание всех элементов матрицы.
        /// </summary>
        /// <param name="value">Матрица.</param>
        /// <returns>Результат отрицания.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> Negate(in Matrix3x2<TNumber> value)
        {
            Negate(in value, out var result);
            return result;
        }

        /// <summary>
        /// Линейная интерполяция между двумя матрицами.
        /// </summary>
        /// <param name="start">Начальная матрица.</param>
        /// <param name="end">Конечная матрица.</param>
        /// <param name="time">Время интерполяции.</param>
        /// <param name="result">Результат интерполяции.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Lerp(in Matrix3x2<TNumber> start, in Matrix3x2<TNumber> end, double time, out Matrix3x2<TNumber> result)
        {
            static TNumber LerpComponent(TNumber a, TNumber b, double t)
            {
                var da = double.CreateChecked(a);
                var db = double.CreateChecked(b);
                return TNumber.CreateChecked(da + ((db - da) * t));
            }

            result = new Matrix3x2<TNumber>(
                LerpComponent(start.M11, end.M11, time),
                LerpComponent(start.M12, end.M12, time),
                LerpComponent(start.M21, end.M21, time),
                LerpComponent(start.M22, end.M22, time),
                LerpComponent(start.M31, end.M31, time),
                LerpComponent(start.M32, end.M32, time));
        }

        /// <summary>
        /// Линейная интерполяция между двумя матрицами.
        /// </summary>
        /// <param name="start">Начальная матрица.</param>
        /// <param name="end">Конечная матрица.</param>
        /// <param name="time">Время интерполяции.</param>
        /// <returns>Результат интерполяции.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> Lerp(in Matrix3x2<TNumber> start, in Matrix3x2<TNumber> end, double time)
        {
            Lerp(in start, in end, time, out var result);
            return result;
        }

        /// <summary>
        /// Кубическая интерполяция (SmoothStep) между двумя матрицами.
        /// </summary>
        /// <param name="start">Начальная матрица.</param>
        /// <param name="end">Конечная матрица.</param>
        /// <param name="time">Время интерполяции.</param>
        /// <param name="result">Результат интерполяции.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SmoothStep(in Matrix3x2<TNumber> start, in Matrix3x2<TNumber> end, double time, out Matrix3x2<TNumber> result)
        {
            var clamped = Math.Clamp(time, 0.0, 1.0);
            var smooth = clamped * clamped * (3.0 - (2.0 * clamped));
            Lerp(in start, in end, smooth, out result);
        }

        /// <summary>
        /// Кубическая интерполяция (SmoothStep) между двумя матрицами.
        /// </summary>
        /// <param name="start">Начальная матрица.</param>
        /// <param name="end">Конечная матрица.</param>
        /// <param name="time">Время интерполяции.</param>
        /// <returns>Результат интерполяции.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> SmoothStep(in Matrix3x2<TNumber> start, in Matrix3x2<TNumber> end, double time)
        {
            SmoothStep(in start, in end, time, out var result);
            return result;
        }

        /// <summary>
        /// Создание матрицы масштабирования вдоль осей X и Y.
        /// </summary>
        /// <param name="scale">Вектор масштабирования.</param>
        /// <param name="result">Результат масштабирования.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Scaling(in Vector2<TNumber> scale, out Matrix3x2<TNumber> result)
        {
            Scaling(scale.X, scale.Y, out result);
        }

        /// <summary>
        /// Создание матрицы масштабирования вдоль осей X и Y.
        /// </summary>
        /// <param name="scale">Вектор масштабирования.</param>
        /// <returns>Результат масштабирования.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> Scaling(in Vector2<TNumber> scale)
        {
            return Scaling(scale.X, scale.Y);
        }

        /// <summary>
        /// Создание матрицы масштабирования вдоль осей X и Y.
        /// </summary>
        /// <param name="x">Масштаб по оси X.</param>
        /// <param name="y">Масштаб по оси Y.</param>
        /// <param name="result">Результат масштабирования.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Scaling(TNumber x, TNumber y, out Matrix3x2<TNumber> result)
        {
            result = new Matrix3x2<TNumber>(
                x, TNumber.Zero,
                TNumber.Zero, y,
                TNumber.Zero, TNumber.Zero);
        }

        /// <summary>
        /// Создание матрицы масштабирования вдоль осей X и Y.
        /// </summary>
        /// <param name="x">Масштаб по оси X.</param>
        /// <param name="y">Масштаб по оси Y.</param>
        /// <returns>Результат масштабирования.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> Scaling(TNumber x, TNumber y)
        {
            return new Matrix3x2<TNumber>(
                x, TNumber.Zero,
                TNumber.Zero, y,
                TNumber.Zero, TNumber.Zero);
        }

        /// <summary>
        /// Создание матрицы равномерного масштабирования вдоль обеих осей.
        /// </summary>
        /// <param name="scale">Масштаб по оси X и Y.</param>
        /// <param name="result">Результат масштабирования.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Scaling(TNumber scale, out Matrix3x2<TNumber> result)
        {
            result = new Matrix3x2<TNumber>(
                scale, TNumber.Zero,
                TNumber.Zero, scale,
                TNumber.Zero, TNumber.Zero);
        }

        /// <summary>
        /// Создание матрицы равномерного масштабирования вдоль обеих осей.
        /// </summary>
        /// <param name="scale">Масштаб по оси X и Y.</param>
        /// <returns>Результат масштабирования.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> Scaling(TNumber scale)
        {
            return Scaling(scale, scale);
        }

        /// <summary>
        /// Создание матрицы масштабирования относительно заданного центра.
        /// </summary>
        /// <param name="x">Масштаб по оси X.</param>
        /// <param name="y">Масштаб по оси Y.</param>
        /// <param name="center">Центр масштабирования.</param>
        /// <returns>Результат масштабирования.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> Scaling(TNumber x, TNumber y, in Vector2<TNumber> center)
        {
            return new Matrix3x2<TNumber>(
                x, TNumber.Zero,
                TNumber.Zero, y,
                center.X - (x * center.X),
                center.Y - (y * center.Y));
        }

        /// <summary>
        /// Создание матрицы масштабирования относительно заданного центра.
        /// </summary>
        /// <param name="x">Масштаб по оси X.</param>
        /// <param name="y">Масштаб по оси Y.</param>
        /// <param name="center">Центр масштабирования.</param>
        /// <param name="result">Результат масштабирования.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Scaling(TNumber x, TNumber y, in Vector2<TNumber> center, out Matrix3x2<TNumber> result)
        {
            result = Scaling(x, y, in center);
        }

        /// <summary>
        /// Создание матрицы вращения на заданный угол в радианах.
        /// </summary>
        /// <param name="angleRadians">Угол в радианах.</param>
        /// <param name="result">Результат вращения.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Rotation(double angleRadians, out Matrix3x2<TNumber> result)
        {
            var (sin, cos) = Math.SinCos(angleRadians);
            var tCos = TNumber.CreateChecked(cos);
            var tSin = TNumber.CreateChecked(sin);

            result = new Matrix3x2<TNumber>(
                tCos, tSin,
                -tSin, tCos,
                TNumber.Zero, TNumber.Zero);
        }

        /// <summary>
        /// Создание матрицы вращения на заданный угол в радианах.
        /// </summary>
        /// <param name="angleRadians">Угол в радианах.</param>
        /// <returns>Результат вращения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> Rotation(double angleRadians)
        {
            Rotation(angleRadians, out var result);
            return result;
        }

        /// <summary>
        /// Создание матрицы вращения на заданный угол в радианах вокруг указанного центра.
        /// </summary>
        /// <param name="angleRadians">Угол в радианах.</param>
        /// <param name="center">Центр вращения.</param>
        /// <returns>Результат вращения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> Rotation(double angleRadians, in Vector2<TNumber> center)
        {
            Rotation(angleRadians, in center, out var result);
            return result;
        }

        /// <summary>
        /// Создание матрицы вращения на заданный угол в радианах вокруг указанного центра.
        /// </summary>
        /// <param name="angleRadians">Угол в радианах.</param>
        /// <param name="center">Центр вращения.</param>
        /// <param name="result">Результат вращения.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Rotation(double angleRadians, in Vector2<TNumber> center, out Matrix3x2<TNumber> result)
        {
            var (sin, cos) = Math.SinCos(angleRadians);
            var cx = double.CreateChecked(center.X);
            var cy = double.CreateChecked(center.Y);

            var offsetX = (cx * (1.0 - cos)) + (cy * sin);
            var offsetY = (cy * (1.0 - cos)) - (cx * sin);

            var tCos = TNumber.CreateChecked(cos);
            var tSin = TNumber.CreateChecked(sin);

            result = new Matrix3x2<TNumber>(
                tCos, tSin,
                -tSin, tCos,
                TNumber.CreateChecked(offsetX),
                TNumber.CreateChecked(offsetY));
        }

        /// <summary>
        /// Создание комбинированной матрицы трансформации (масштаб -> поворот -> перенос).
        /// </summary>
        /// <param name="xScale">Масштаб по оси X.</param>
        /// <param name="yScale">Масштаб по оси Y.</param>
        /// <param name="angleRadians">Угол в радианах.</param>
        /// <param name="xOffset">Перенос по оси X.</param>
        /// <param name="yOffset">Перенос по оси Y.</param>
        /// <param name="result">Результат трансформации.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Transformation(TNumber xScale, TNumber yScale, double angleRadians, TNumber xOffset, TNumber yOffset, out Matrix3x2<TNumber> result)
        {
            result = Scaling(xScale, yScale) * Rotation(angleRadians) * Translation(xOffset, yOffset);
        }

        /// <summary>
        /// Создание комбинированной матрицы трансформации (масштаб -> поворот -> перенос).
        /// </summary>
        /// <param name="xScale">Масштаб по оси X.</param>
        /// <param name="yScale">Масштаб по оси Y.</param>
        /// <param name="angleRadians">Угол в радианах.</param>
        /// <param name="xOffset">Перенос по оси X.</param>
        /// <param name="yOffset">Перенос по оси Y.</param>
        /// <returns>Результат трансформации.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> Transformation(TNumber xScale, TNumber yScale, double angleRadians, TNumber xOffset, TNumber yOffset)
        {
            Transformation(xScale, yScale, angleRadians, xOffset, yOffset, out var result);
            return result;
        }

        /// <summary>
        /// Создание матрицы переноса по заданному вектору.
        /// </summary>
        /// <param name="value">Вектор переноса.</param>
        /// <param name="result">Результат переноса.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Translation(in Vector2<TNumber> value, out Matrix3x2<TNumber> result)
        {
            Translation(value.X, value.Y, out result);
        }

        /// <summary>
        /// Создание матрицы переноса по заданному вектору.
        /// </summary>
        /// <param name="value">Вектор переноса.</param>
        /// <returns>Результат переноса.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> Translation(in Vector2<TNumber> value)
        {
            return Translation(value.X, value.Y);
        }

        /// <summary>
        /// Создание матрицы переноса по координатам X и Y.
        /// </summary>
        /// <param name="x">Перенос по оси X.</param>
        /// <param name="y">Перенос по оси Y.</param>
        /// <param name="result">Результат переноса.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Translation(TNumber x, TNumber y, out Matrix3x2<TNumber> result)
        {
            result = new Matrix3x2<TNumber>(
                TNumber.One, TNumber.Zero,
                TNumber.Zero, TNumber.One,
                x, y);
        }

        /// <summary>
        /// Создание матрицы переноса по координатам X и Y.
        /// </summary>
        /// <param name="x">Перенос по оси X.</param>
        /// <param name="y">Перенос по оси Y.</param>
        /// <returns>Результат переноса.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> Translation(TNumber x, TNumber y)
        {
            return new Matrix3x2<TNumber>(
                TNumber.One, TNumber.Zero,
                TNumber.Zero, TNumber.One,
                x, y);
        }

        /// <summary>
        /// Трансформация точки матрицей (с учётом переноса).
        /// </summary>
        /// <param name="matrix">Матрица.</param>
        /// <param name="point">Точка.</param>
        /// <returns>Результат трансформации точки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> TransformPoint(in Matrix3x2<TNumber> matrix, in Vector2<TNumber> point)
        {
            return new Vector2<TNumber>(
                (point.X * matrix.M11) + (point.Y * matrix.M21) + matrix.M31,
                (point.X * matrix.M12) + (point.Y * matrix.M22) + matrix.M32);
        }

        /// <summary>
        /// Трансформация точки матрицей (с учётом переноса).
        /// </summary>
        /// <param name="matrix">Матрица.</param>
        /// <param name="point">Точка.</param>
        /// <param name="result">Результат трансформации точки.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void TransformPoint(in Matrix3x2<TNumber> matrix, in Vector2<TNumber> point, out Vector2<TNumber> result)
        {
            result = TransformPoint(in matrix, in point);
        }

        /// <summary>
        /// Трансформация вектора направления матрицей (без учёта переноса).
        /// </summary>
        /// <param name="matrix">Матрица.</param>
        /// <param name="vector">Вектор направления.</param>
        /// <returns>Результат трансформации вектора направления.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> TransformVector(in Matrix3x2<TNumber> matrix, in Vector2<TNumber> vector)
        {
            return new Vector2<TNumber>(
                (vector.X * matrix.M11) + (vector.Y * matrix.M21),
                (vector.X * matrix.M12) + (vector.Y * matrix.M22));
        }

        /// <summary>
        /// Трансформация вектора направления матрицей (без учёта переноса).
        /// </summary>
        /// <param name="matrix">Матрица.</param>
        /// <param name="vector">Вектор направления.</param>
        /// <param name="result">Результат трансформации вектора направления.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void TransformVector(in Matrix3x2<TNumber> matrix, in Vector2<TNumber> vector, out Vector2<TNumber> result)
        {
            result = TransformVector(in matrix, in vector);
        }

        /// <summary>
        /// Создание матрицы наклона (сдвига) по углам в радианах.
        /// </summary>
        /// <param name="angleXRadians">Угол в радианах по оси X.</param>
        /// <param name="angleYRadians">Угол в радианах по оси Y.</param>
        /// <returns>Результат создания матрицы наклона.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> Skew(double angleXRadians, double angleYRadians)
        {
            Skew(angleXRadians, angleYRadians, out var result);
            return result;
        }

        /// <summary>
        /// Создание матрицы наклона (сдвига) по углам в радианах.
        /// </summary>
        /// <param name="angleXRadians">Угол в радианах по оси X.</param>
        /// <param name="angleYRadians">Угол в радианах по оси Y.</param>
        /// <param name="result">Результат создания матрицы наклона.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Skew(double angleXRadians, double angleYRadians, out Matrix3x2<TNumber> result)
        {
            result = new Matrix3x2<TNumber>(
                TNumber.One,
                TNumber.CreateChecked(Math.Tan(angleXRadians)),
                TNumber.CreateChecked(Math.Tan(angleYRadians)),
                TNumber.One,
                TNumber.Zero,
                TNumber.Zero);
        }

        /// <summary>
        /// Вычисление обратной матрицы.
        /// </summary>
        /// <param name="value">Матрица.</param>
        /// <returns>Результат вычисления обратной матрицы.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> Invert(in Matrix3x2<TNumber> value)
        {
            Invert(in value, out var result);
            return result;
        }

        /// <summary>
        /// Вычисление обратной матрицы. Возвращает <see cref="Identity"/>, если определитель равен нулю.
        /// </summary>
        /// <param name="value">Матрица.</param>
        /// <param name="result">Результат вычисления обратной матрицы.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Invert(in Matrix3x2<TNumber> value, out Matrix3x2<TNumber> result)
        {
            var determinant = value.Determinant();

            if (determinant.IsZeroWithTolerance())
            {
                result = Identity;
                return;
            }

            var invDet = 1.0 / determinant;
            var m11 = double.CreateChecked(value.M11);
            var m12 = double.CreateChecked(value.M12);
            var m21 = double.CreateChecked(value.M21);
            var m22 = double.CreateChecked(value.M22);
            var offsetX = double.CreateChecked(value.M31);
            var offsetY = double.CreateChecked(value.M32);

            result = new Matrix3x2<TNumber>(
                TNumber.CreateChecked(m22 * invDet),
                TNumber.CreateChecked(-m12 * invDet),
                TNumber.CreateChecked(-m21 * invDet),
                TNumber.CreateChecked(m11 * invDet),
                TNumber.CreateChecked(((m21 * offsetY) - (offsetX * m22)) * invDet),
                TNumber.CreateChecked(((offsetX * m12) - (m11 * offsetY)) * invDet));
        }

        /// <summary>
        /// Попытка вычисления обратной матрицы.
        /// </summary>
        /// <param name="value">Матрица.</param>
        /// <param name="result">Результат вычисления обратной матрицы.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryInvert(in Matrix3x2<TNumber> value, out Matrix3x2<TNumber> result)
        {
            var determinant = value.Determinant();

            if (determinant.IsZeroWithTolerance())
            {
                result = Identity;
                return false;
            }

            Invert(in value, out result);
            return true;
        }

        /// <summary>
        /// Аппроксимация равенства двух матриц.
        /// </summary>
        /// <param name="a">Первая матрица.</param>
        /// <param name="b">Вторая матрица.</param>
        /// <param name="epsilon">Порог погрешности.</param>
        /// <returns>Результат аппроксимации равенства двух матриц.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Matrix3x2<TNumber> a, in Matrix3x2<TNumber> b, double epsilon = 0.0001)
        {
            return Math.Abs(double.CreateChecked(a.M11) - double.CreateChecked(b.M11)) < epsilon &&
                   Math.Abs(double.CreateChecked(a.M12) - double.CreateChecked(b.M12)) < epsilon &&
                   Math.Abs(double.CreateChecked(a.M21) - double.CreateChecked(b.M21)) < epsilon &&
                   Math.Abs(double.CreateChecked(a.M22) - double.CreateChecked(b.M22)) < epsilon &&
                   Math.Abs(double.CreateChecked(a.M31) - double.CreateChecked(b.M31)) < epsilon &&
                   Math.Abs(double.CreateChecked(a.M32) - double.CreateChecked(b.M32)) < epsilon;
        }
        #endregion

        #region Fields
        /// <summary>
        /// Элемент (1,1).
        /// </summary>
        public readonly TNumber M11;

        /// <summary>
        /// Элемент (1,2).
        /// </summary>
        public readonly TNumber M12;

        /// <summary>
        /// Элемент (2,1).
        /// </summary>
        public readonly TNumber M21;

        /// <summary>
        /// Элемент (2,2).
        /// </summary>
        public readonly TNumber M22;

        /// <summary>
        /// Элемент (3,1) — смещение по X.
        /// </summary>
        public readonly TNumber M31;

        /// <summary>
        /// Элемент (3,2) — смещение по Y.
        /// </summary>
        public readonly TNumber M32;
        #endregion

        #region Properties
        /// <summary>
        /// Первая строка матрицы (M11, M12).
        /// </summary>
        public Vector2<TNumber> Row1
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(M11, M12);
        }

        /// <summary>
        /// Вторая строка матрицы (M21, M22).
        /// </summary>
        public Vector2<TNumber> Row2
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(M21, M22);
        }

        /// <summary>
        /// Третья строка матрицы (M31, M32).
        /// </summary>
        public Vector2<TNumber> Row3
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(M31, M32);
        }

        /// <summary>
        /// Вектор переноса матрицы (M31, M32).
        /// </summary>
        public Vector2<TNumber> TranslationVector
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(M31, M32);
        }

        /// <summary>
        /// Вектор масштаба матрицы (M11, M22).
        /// </summary>
        public Vector2<TNumber> ScaleVector
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(M11, M22);
        }

        /// <summary>
        /// Признак того, что матрица является единичной.
        /// </summary>
        public bool IsIdentity
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Equals(Identity);
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует новый экземпляр матрицы, заполняя все компоненты указанным значением.
        /// </summary>
        /// <param name="value">Значение для всех компонентов.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Matrix3x2(TNumber value)
        {
            M11 = M12 =
            M21 = M22 =
            M31 = M32 = value;
        }

        /// <summary>
        /// Инициализирует новый экземпляр матрицы указанными элементами.
        /// </summary>
        /// <param name="m11">Элемент (1,1).</param>
        /// <param name="m12">Элемент (1,2).</param>
        /// <param name="m21">Элемент (2,1).</param>
        /// <param name="m22">Элемент (2,2).</param>
        /// <param name="m31">Элемент (3,1).</param>
        /// <param name="m32">Элемент (3,2).</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Matrix3x2(TNumber m11, TNumber m12, TNumber m21, TNumber m22, TNumber m31, TNumber m32)
        {
            M11 = m11;
            M12 = m12;
            M21 = m21;
            M22 = m22;
            M31 = m31;
            M32 = m32;
        }

        /// <summary>
        /// Инициализирует новый экземпляр матрицы из диапазона из 6 элементов.
        /// </summary>
        /// <param name="values">Диапазон из 6 элементов.</param>
        public Matrix3x2(ReadOnlySpan<TNumber> values)
        {
            if (values.Length < 6)
            {
                throw new ArgumentException("Массив или диапазон должен содержать не менее 6 элементов.", nameof(values));
            }

            M11 = values[0];
            M12 = values[1];
            M21 = values[2];
            M22 = values[3];
            M31 = values[4];
            M32 = values[5];
        }

        /// <summary>
        /// Инициализирует новый экземпляр матрицы из <see cref="System.Numerics.Matrix3x2"/>.
        /// </summary>
        /// <param name="matrix">Матрица <see cref="System.Numerics.Matrix3x2"/>.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Matrix3x2(System.Numerics.Matrix3x2 matrix)
        {
            M11 = TNumber.CreateChecked(matrix.M11);
            M12 = TNumber.CreateChecked(matrix.M12);
            M21 = TNumber.CreateChecked(matrix.M21);
            M22 = TNumber.CreateChecked(matrix.M22);
            M31 = TNumber.CreateChecked(matrix.M31);
            M32 = TNumber.CreateChecked(matrix.M32);
        }
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет равенство текущего экземпляра с указанным объектом.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public override bool Equals(object? obj)
        {
            return obj is Matrix3x2<TNumber> matrix && Equals(matrix);
        }

        /// <summary>
        /// Проверяет точное равенство двух матриц по компонентам.
        /// </summary>
        /// <param name="other">Другая матрица.</param>
        /// <returns>Результат сравнения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Matrix3x2<TNumber> other)
        {
            return M11 == other.M11 && M12 == other.M12 &&
                   M21 == other.M21 && M22 == other.M22 &&
                   M31 == other.M31 && M32 == other.M32;
        }

        /// <summary>
        /// Возвращает хеш-код матрицы.
        /// </summary>
        /// <returns>Хеш-код матрицы.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return HashCode.Combine(M11, M12, M21, M22, M31, M32);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление матрицы.</returns>
        public override string ToString()
        {
            return ToString(null, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом.
        /// </summary>
        /// <param name="format">Формат.</param>
        /// <param name="formatProvider">Поставщик формата.</param>
        /// <returns>Текстовое представление матрицы.</returns>
        public string ToString(string? format, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.InvariantCulture;
            return string.Create(provider,
                $"[M11:{M11.ToString(format, provider)} M12:{M12.ToString(format, provider)}] " +
                $"[M21:{M21.ToString(format, provider)} M22:{M22.ToString(format, provider)}] " +
                $"[M31:{M31.ToString(format, provider)} M32:{M32.ToString(format, provider)}]");
        }

        /// <summary>
        /// Форматирование матрицы в буфер символов без аллокаций.
        /// </summary>
        /// <param name="destination">Буфер для результата.</param>
        /// <param name="charsWritten">Количество записанных символов.</param>
        /// <param name="format">Формат.</param>
        /// <param name="provider">Поставщик формата.</param>
        /// <returns>Результат форматирования.</returns>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null)
        {
            var fmtProvider = provider ?? CultureInfo.InvariantCulture;
            var fmt = format.IsEmpty ? null : format.ToString();
            return destination.TryWrite(fmtProvider,
                $"[M11:{M11.ToString(fmt, fmtProvider)} M12:{M12.ToString(fmt, fmtProvider)}] " +
                $"[M21:{M21.ToString(fmt, fmtProvider)} M22:{M22.ToString(fmt, fmtProvider)}] " +
                $"[M31:{M31.ToString(fmt, fmtProvider)} M32:{M32.ToString(fmt, fmtProvider)}]",
                out charsWritten);
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сложение двух матриц.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <returns>Результат сложения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> operator +(Matrix3x2<TNumber> left, Matrix3x2<TNumber> right)
        {
            return Add(in left, in right);
        }

        /// <summary>
        /// Унарный плюс (возвращает матрицу без изменений).
        /// </summary>
        /// <param name="value">Матрица.</param>
        /// <returns>Результат унарного плюса.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> operator +(Matrix3x2<TNumber> value)
        {
            return value;
        }

        /// <summary>
        /// Вычитание двух матриц.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <returns>Результат вычитания.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> operator -(Matrix3x2<TNumber> left, Matrix3x2<TNumber> right)
        {
            return Subtract(in left, in right);
        }

        /// <summary>
        /// Унарный минус (отрицание всех элементов матрицы).
        /// </summary>
        /// <param name="value">Матрица.</param>
        /// <returns>Результат унарного минуса.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> operator -(Matrix3x2<TNumber> value)
        {
            return Negate(in value);
        }

        /// <summary>
        /// Умножение скаляра на матрицу.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <returns>Результат умножения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> operator *(TNumber left, Matrix3x2<TNumber> right)
        {
            return Multiply(in right, left);
        }

        /// <summary>
        /// Умножение матрицы на скаляр.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <returns>Результат умножения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> operator *(Matrix3x2<TNumber> left, TNumber right)
        {
            return Multiply(in left, right);
        }

        /// <summary>
        /// Умножение скаляра типа <see cref="double"/> на матрицу.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <returns>Результат умножения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> operator *(double left, Matrix3x2<TNumber> right)
        {
            return Multiply(in right, left);
        }

        /// <summary>
        /// Умножение матрицы на скаляр типа <see cref="double"/>.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <returns>Результат умножения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> operator *(Matrix3x2<TNumber> left, double right)
        {
            return Multiply(in left, right);
        }

        /// <summary>
        /// Умножение двух матриц.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <returns>Результат умножения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> operator *(Matrix3x2<TNumber> left, Matrix3x2<TNumber> right)
        {
            return Multiply(in left, in right);
        }

        /// <summary>
        /// Умножение вектора на матрицу (трансформация точки с учётом переноса).
        /// </summary>
        /// <param name="vector">Вектор.</param>
        /// <param name="matrix">Матрица.</param>
        /// <returns>Результат трансформации точки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> operator *(Vector2<TNumber> vector, Matrix3x2<TNumber> matrix)
        {
            return TransformPoint(in matrix, in vector);
        }

        /// <summary>
        /// Деление матрицы на скаляр.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <returns>Результат деления.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> operator /(Matrix3x2<TNumber> left, TNumber right)
        {
            Divide(in left, right, out var result);
            return result;
        }

        /// <summary>
        /// Деление матрицы на скаляр типа <see cref="double"/>.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <returns>Результат деления.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> operator /(Matrix3x2<TNumber> left, double right)
        {
            return Divide(in left, right);
        }

        /// <summary>
        /// Покомпонентное деление двух матриц.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <returns>Результат деления.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x2<TNumber> operator /(Matrix3x2<TNumber> left, Matrix3x2<TNumber> right)
        {
            Divide(in left, in right, out var result);
            return result;
        }

        /// <summary>
        /// Проверка матриц на точное равенство.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <returns>Результат равенства.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Matrix3x2<TNumber> left, Matrix3x2<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Проверка матриц на неравенство.
        /// </summary>
        /// <param name="left">Левая матрица.</param>
        /// <param name="right">Правая матрица.</param>
        /// <returns>Результат неравенства.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Matrix3x2<TNumber> left, Matrix3x2<TNumber> right)
        {
            return !left.Equals(right);
        }
        #endregion

        #region Operators conversion
        /// <summary>
        /// Неявное преобразование в <see cref="System.Numerics.Matrix3x2"/>.
        /// </summary>
        /// <param name="matrix">Матрица.</param>
        /// <returns>Результат преобразования в матрицу <see cref="System.Numerics.Matrix3x2"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator System.Numerics.Matrix3x2(Matrix3x2<TNumber> matrix)
        {
            return new System.Numerics.Matrix3x2(
                float.CreateChecked(matrix.M11), float.CreateChecked(matrix.M12),
                float.CreateChecked(matrix.M21), float.CreateChecked(matrix.M22),
                float.CreateChecked(matrix.M31), float.CreateChecked(matrix.M32));
        }

        /// <summary>
        /// Явное преобразование из <see cref="System.Numerics.Matrix3x2"/>.
        /// </summary>
        /// <param name="matrix">Матрица <see cref="System.Numerics.Matrix3x2"/>.</param>
        /// <returns>Результат преобразования в матрицу <see cref="Matrix3x2"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Matrix3x2<TNumber>(System.Numerics.Matrix3x2 matrix)
        {
            return new Matrix3x2<TNumber>(
                TNumber.CreateChecked(matrix.M11), TNumber.CreateChecked(matrix.M12),
                TNumber.CreateChecked(matrix.M21), TNumber.CreateChecked(matrix.M22),
                TNumber.CreateChecked(matrix.M31), TNumber.CreateChecked(matrix.M32));
        }
        #endregion

        #region Indexer
        /// <summary>
        /// Доступ к элементу матрицы по линейному индексу [0..5].
        /// </summary>
        /// <param name="index">Индекс элемента.</param>
        /// <returns>Элемент матрицы.</returns>
        public TNumber this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => index switch
            {
                0 => M11,
                1 => M12,
                2 => M21,
                3 => M22,
                4 => M31,
                5 => M32,
                _ => throw new ArgumentOutOfRangeException(nameof(index), "Индекс элемента Matrix3x2 должен быть от 0 до 5.")
            };
        }

        /// <summary>
        /// Доступ к элементу матрицы по строке [0..2] и столбцу [0..1].
        /// </summary>
        /// <param name="row">Индекс строки.</param>
        /// <param name="column">Индекс столбца.</param>
        /// <returns>Элемент матрицы.</returns>
        public TNumber this[int row, int column]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                if ((uint)row >= 3)
                {
                    throw new ArgumentOutOfRangeException(nameof(row), "Индекс строки Matrix3x2 должен быть от 0 до 2.");
                }
                if ((uint)column >= 2)
                {
                    throw new ArgumentOutOfRangeException(nameof(column), "Индекс столбца Matrix3x2 должен быть 0 или 1.");
                }

                return this[(row * 2) + column];
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает копию матрицы с изменённым вектором переноса (M31, M32).
        /// </summary>
        /// <param name="translation">Вектор переноса.</param>
        /// <returns>Копия матрицы с изменённым вектором переноса.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Matrix3x2<TNumber> WithTranslation(in Vector2<TNumber> translation)
        {
            return new Matrix3x2<TNumber>(M11, M12, M21, M22, translation.X, translation.Y);
        }

        /// <summary>
        /// Возвращает копию матрицы с изменённым масштабом (M11, M22).
        /// </summary>
        /// <param name="scale">Вектор масштабирования.</param>
        /// <returns>Копия матрицы с изменённым масштабом.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Matrix3x2<TNumber> WithScale(in Vector2<TNumber> scale)
        {
            return new Matrix3x2<TNumber>(scale.X, M12, M21, scale.Y, M31, M32);
        }

        /// <summary>
        /// Вычисляет определитель матрицы (M11 * M22 - M12 * M21).
        /// </summary>
        /// <returns>Определитель матрицы.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public double Determinant()
        {
            return (double.CreateChecked(M11) * double.CreateChecked(M22)) -
                   (double.CreateChecked(M12) * double.CreateChecked(M21));
        }

        /// <summary>
        /// Возвращает обратную матрицу.
        /// </summary>
        /// <returns>Обратная матрица.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Matrix3x2<TNumber> Inverted()
        {
            return Invert(in this);
        }

        /// <summary>
        /// Аппроксимация равенства с другой матрицей.
        /// </summary>
        /// <param name="other">Другая матрица.</param>
        /// <param name="epsilon">Порог погрешности.</param>
        /// <returns>Результат аппроксимации равенства двух матриц.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Matrix3x2<TNumber> other, double epsilon = 0.0001)
        {
            return Approximately(in this, in other, epsilon);
        }
        #endregion

        #region Convert methods
        /// <summary>
        /// Конвертация матрицы в другой числовой тип <typeparamref name="TTarget"/>.
        /// </summary>
        /// <typeparam name="TTarget">Тип числа.</typeparam>
        /// <returns>Результат преобразования в матрицу 3x2.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Matrix3x2<TTarget> Cast<TTarget>()
            where TTarget : unmanaged, INumber<TTarget>
        {
            return new Matrix3x2<TTarget>(
                TTarget.CreateChecked(M11), TTarget.CreateChecked(M12),
                TTarget.CreateChecked(M21), TTarget.CreateChecked(M22),
                TTarget.CreateChecked(M31), TTarget.CreateChecked(M32));
        }

        /// <summary>
        /// Создаёт массив из 6 элементов матрицы.
        /// </summary>
        /// <returns>Массив из 6 элементов матрицы.</returns>
        public TNumber[] ToArray()
        {
            return [M11, M12, M21, M22, M31, M32];
        }

        /// <summary>
        /// Преобразование в стандартную матрицу <see cref="System.Numerics.Matrix3x2"/>.
        /// </summary>
        /// <returns>Результат преобразования в матрицу <see cref="System.Numerics.Matrix3x2"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public System.Numerics.Matrix3x2 ToNumericsMatrix3x2()
        {
            return new System.Numerics.Matrix3x2(
                float.CreateChecked(M11), float.CreateChecked(M12),
                float.CreateChecked(M21), float.CreateChecked(M22),
                float.CreateChecked(M31), float.CreateChecked(M32));
        }
        #endregion
    }
    /**@}*/
}