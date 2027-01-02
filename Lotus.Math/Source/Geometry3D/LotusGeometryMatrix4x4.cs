using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Lotus.Maths.Extensions;

namespace Lotus.Maths
{
    /** \addtogroup MathGeometry3D
	*@{*/
    /// <summary>
    /// Четырехмерная матрица размерностью 4x4.
    /// </summary>
    /// <remarks>
    /// Унифицированная неизменяемая реализация матрицы 4x4 на базе Generic Math (построчное хранение — row-major,
    /// преобразование <c>v' = v * M</c>, перенос в 4-й строке <c>M41, M42, M43</c>).
    /// Совместима по расположению данных в памяти с <see cref="System.Numerics.Matrix4x4"/>.
    /// Внутренние вычисления выполняются с повышенной точностью (<see cref="double"/>),
    /// а скалярные и матричные результаты возвращаются в типе <typeparamref name="TNumber"/>.
    /// Все угловые методы используют градусы.
    /// </remarks>
    /// <typeparam name="TNumber">Числовой тип элементов матрицы.</typeparam>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Matrix4x4<TNumber> :
        IEquatable<Matrix4x4<TNumber>>,
        ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Нулевая матрица 4x4.
        /// </summary>
        public static readonly Matrix4x4<TNumber> Zero = new(
            TNumber.Zero, TNumber.Zero, TNumber.Zero, TNumber.Zero,
            TNumber.Zero, TNumber.Zero, TNumber.Zero, TNumber.Zero,
            TNumber.Zero, TNumber.Zero, TNumber.Zero, TNumber.Zero,
            TNumber.Zero, TNumber.Zero, TNumber.Zero, TNumber.Zero);

        /// <summary>
        /// Единичная матрица 4x4.
        /// </summary>
        public static readonly Matrix4x4<TNumber> Identity = new(
            TNumber.One, TNumber.Zero, TNumber.Zero, TNumber.Zero,
            TNumber.Zero, TNumber.One, TNumber.Zero, TNumber.Zero,
            TNumber.Zero, TNumber.Zero, TNumber.One, TNumber.Zero,
            TNumber.Zero, TNumber.Zero, TNumber.Zero, TNumber.One);

        /// <summary>
        /// Количество элементов матрицы.
        /// </summary>
        public const int Count = 16;
        #endregion

        #region Static fields
        /// <summary>
        /// Формат отображения элементов матрицы по умолчанию.
        /// </summary>
        public const string DefaultFormat = "F2";
        #endregion

        #region Static methods
        /// <summary>
        /// Сложение двух матриц.
        /// </summary>
        /// <param name="left">Первая матрица.</param>
        /// <param name="right">Вторая матрица.</param>
        /// <returns>Сумма матриц.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> Add(in Matrix4x4<TNumber> left, in Matrix4x4<TNumber> right)
        {
            return new Matrix4x4<TNumber>(
                left.M11 + right.M11, left.M12 + right.M12, left.M13 + right.M13, left.M14 + right.M14,
                left.M21 + right.M21, left.M22 + right.M22, left.M23 + right.M23, left.M24 + right.M24,
                left.M31 + right.M31, left.M32 + right.M32, left.M33 + right.M33, left.M34 + right.M34,
                left.M41 + right.M41, left.M42 + right.M42, left.M43 + right.M43, left.M44 + right.M44);
        }

        /// <summary>
        /// Разность двух матриц.
        /// </summary>
        /// <param name="left">Уменьшаемая матрица.</param>
        /// <param name="right">Вычитаемая матрица.</param>
        /// <returns>Разность матриц.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> Subtract(in Matrix4x4<TNumber> left, in Matrix4x4<TNumber> right)
        {
            return new Matrix4x4<TNumber>(
                left.M11 - right.M11, left.M12 - right.M12, left.M13 - right.M13, left.M14 - right.M14,
                left.M21 - right.M21, left.M22 - right.M22, left.M23 - right.M23, left.M24 - right.M24,
                left.M31 - right.M31, left.M32 - right.M32, left.M33 - right.M33, left.M34 - right.M34,
                left.M41 - right.M41, left.M42 - right.M42, left.M43 - right.M43, left.M44 - right.M44);
        }

        /// <summary>
        /// Умножение матрицы на скаляр.
        /// </summary>
        /// <param name="matrix">Матрица.</param>
        /// <param name="scalar">Скаляр.</param>
        /// <returns>Произведение матрицы на скаляр.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> Multiply(in Matrix4x4<TNumber> matrix, TNumber scalar)
        {
            return new Matrix4x4<TNumber>(
                matrix.M11 * scalar, matrix.M12 * scalar, matrix.M13 * scalar, matrix.M14 * scalar,
                matrix.M21 * scalar, matrix.M22 * scalar, matrix.M23 * scalar, matrix.M24 * scalar,
                matrix.M31 * scalar, matrix.M32 * scalar, matrix.M33 * scalar, matrix.M34 * scalar,
                matrix.M41 * scalar, matrix.M42 * scalar, matrix.M43 * scalar, matrix.M44 * scalar);
        }

        /// <summary>
        /// Произведение двух матриц (row-major: <c>left * right</c>).
        /// </summary>
        /// <param name="left">Первая матрица.</param>
        /// <param name="right">Вторая матрица.</param>
        /// <returns>Произведение матриц.</returns>
        public static Matrix4x4<TNumber> Multiply(in Matrix4x4<TNumber> left, in Matrix4x4<TNumber> right)
        {
            var l11 = double.CreateChecked(left.M11);
            var l12 = double.CreateChecked(left.M12);
            var l13 = double.CreateChecked(left.M13);
            var l14 = double.CreateChecked(left.M14);
            var l21 = double.CreateChecked(left.M21);
            var l22 = double.CreateChecked(left.M22);
            var l23 = double.CreateChecked(left.M23);
            var l24 = double.CreateChecked(left.M24);
            var l31 = double.CreateChecked(left.M31);
            var l32 = double.CreateChecked(left.M32);
            var l33 = double.CreateChecked(left.M33);
            var l34 = double.CreateChecked(left.M34);
            var l41 = double.CreateChecked(left.M41);
            var l42 = double.CreateChecked(left.M42);
            var l43 = double.CreateChecked(left.M43);
            var l44 = double.CreateChecked(left.M44);

            var r11 = double.CreateChecked(right.M11);
            var r12 = double.CreateChecked(right.M12);
            var r13 = double.CreateChecked(right.M13);
            var r14 = double.CreateChecked(right.M14);
            var r21 = double.CreateChecked(right.M21);
            var r22 = double.CreateChecked(right.M22);
            var r23 = double.CreateChecked(right.M23);
            var r24 = double.CreateChecked(right.M24);
            var r31 = double.CreateChecked(right.M31);
            var r32 = double.CreateChecked(right.M32);
            var r33 = double.CreateChecked(right.M33);
            var r34 = double.CreateChecked(right.M34);
            var r41 = double.CreateChecked(right.M41);
            var r42 = double.CreateChecked(right.M42);
            var r43 = double.CreateChecked(right.M43);
            var r44 = double.CreateChecked(right.M44);

            return new Matrix4x4<TNumber>(
                TNumber.CreateChecked((l11 * r11) + (l12 * r21) + (l13 * r31) + (l14 * r41)),
                TNumber.CreateChecked((l11 * r12) + (l12 * r22) + (l13 * r32) + (l14 * r42)),
                TNumber.CreateChecked((l11 * r13) + (l12 * r23) + (l13 * r33) + (l14 * r43)),
                TNumber.CreateChecked((l11 * r14) + (l12 * r24) + (l13 * r34) + (l14 * r44)),

                TNumber.CreateChecked((l21 * r11) + (l22 * r21) + (l23 * r31) + (l24 * r41)),
                TNumber.CreateChecked((l21 * r12) + (l22 * r22) + (l23 * r32) + (l24 * r42)),
                TNumber.CreateChecked((l21 * r13) + (l22 * r23) + (l23 * r33) + (l24 * r43)),
                TNumber.CreateChecked((l21 * r14) + (l22 * r24) + (l23 * r34) + (l24 * r44)),

                TNumber.CreateChecked((l31 * r11) + (l32 * r21) + (l33 * r31) + (l34 * r41)),
                TNumber.CreateChecked((l31 * r12) + (l32 * r22) + (l33 * r32) + (l34 * r42)),
                TNumber.CreateChecked((l31 * r13) + (l32 * r23) + (l33 * r33) + (l34 * r43)),
                TNumber.CreateChecked((l31 * r14) + (l32 * r24) + (l33 * r34) + (l34 * r44)),

                TNumber.CreateChecked((l41 * r11) + (l42 * r21) + (l43 * r31) + (l44 * r41)),
                TNumber.CreateChecked((l41 * r12) + (l42 * r22) + (l43 * r32) + (l44 * r42)),
                TNumber.CreateChecked((l41 * r13) + (l42 * r23) + (l43 * r33) + (l44 * r43)),
                TNumber.CreateChecked((l41 * r14) + (l42 * r24) + (l43 * r34) + (l44 * r44)));
        }

        /// <summary>
        /// Деление матрицы на скаляр.
        /// </summary>
        /// <param name="matrix">Матрица.</param>
        /// <param name="scalar">Скаляр.</param>
        /// <returns>Частное матрицы и скаляра.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> Divide(in Matrix4x4<TNumber> matrix, TNumber scalar)
        {
            return new Matrix4x4<TNumber>(
                matrix.M11 / scalar, matrix.M12 / scalar, matrix.M13 / scalar, matrix.M14 / scalar,
                matrix.M21 / scalar, matrix.M22 / scalar, matrix.M23 / scalar, matrix.M24 / scalar,
                matrix.M31 / scalar, matrix.M32 / scalar, matrix.M33 / scalar, matrix.M34 / scalar,
                matrix.M41 / scalar, matrix.M42 / scalar, matrix.M43 / scalar, matrix.M44 / scalar);
        }

        /// <summary>
        /// Покомпонентное отрицание матрицы.
        /// </summary>
        /// <param name="value">Матрица.</param>
        /// <returns>Матрица с инвертированными знаками элементов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> Negate(in Matrix4x4<TNumber> value)
        {
            return new Matrix4x4<TNumber>(
                -value.M11, -value.M12, -value.M13, -value.M14,
                -value.M21, -value.M22, -value.M23, -value.M24,
                -value.M31, -value.M32, -value.M33, -value.M34,
                -value.M41, -value.M42, -value.M43, -value.M44);
        }

        /// <summary>
        /// Линейная интерполяция между двумя матрицами.
        /// </summary>
        /// <param name="start">Начальная матрица.</param>
        /// <param name="end">Конечная матрица.</param>
        /// <param name="amount">Коэффициент интерполяции [0..1].</param>
        /// <returns>Интерполированная матрица.</returns>
        public static Matrix4x4<TNumber> Lerp(in Matrix4x4<TNumber> start, in Matrix4x4<TNumber> end, TNumber amount)
        {
            var t = double.CreateChecked(amount);

            static TNumber LerpElem(TNumber a, TNumber b, double weight)
            {
                var da = double.CreateChecked(a);
                var db = double.CreateChecked(b);
                return TNumber.CreateChecked(da + ((db - da) * weight));
            }

            return new Matrix4x4<TNumber>(
                LerpElem(start.M11, end.M11, t), LerpElem(start.M12, end.M12, t), LerpElem(start.M13, end.M13, t), LerpElem(start.M14, end.M14, t),
                LerpElem(start.M21, end.M21, t), LerpElem(start.M22, end.M22, t), LerpElem(start.M23, end.M23, t), LerpElem(start.M24, end.M24, t),
                LerpElem(start.M31, end.M31, t), LerpElem(start.M32, end.M32, t), LerpElem(start.M33, end.M33, t), LerpElem(start.M34, end.M34, t),
                LerpElem(start.M41, end.M41, t), LerpElem(start.M42, end.M42, t), LerpElem(start.M43, end.M43, t), LerpElem(start.M44, end.M44, t));
        }

        /// <summary>
        /// Транспонирование матрицы.
        /// </summary>
        /// <param name="value">Матрица.</param>
        /// <returns>Транспонированная матрица.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> Transpose(in Matrix4x4<TNumber> value)
        {
            return new Matrix4x4<TNumber>(
                value.M11, value.M21, value.M31, value.M41,
                value.M12, value.M22, value.M32, value.M42,
                value.M13, value.M23, value.M33, value.M43,
                value.M14, value.M24, value.M34, value.M44);
        }

        /// <summary>
        /// Попытка вычисления обратной матрицы.
        /// </summary>
        /// <param name="value">Исходная матрица.</param>
        /// <param name="result">Обратная матрица или <see cref="Zero"/>, если матрица вырождена.</param>
        /// <returns><see langword="true"/>, если обратная матрица существует; иначе <see langword="false"/>.</returns>
        public static bool TryInvert(in Matrix4x4<TNumber> value, out Matrix4x4<TNumber> result)
        {
            var a = double.CreateChecked(value.M11);
            var b = double.CreateChecked(value.M12);
            var c = double.CreateChecked(value.M13);
            var d = double.CreateChecked(value.M14);
            var e = double.CreateChecked(value.M21);
            var f = double.CreateChecked(value.M22);
            var g = double.CreateChecked(value.M23);
            var h = double.CreateChecked(value.M24);
            var i = double.CreateChecked(value.M31);
            var j = double.CreateChecked(value.M32);
            var k = double.CreateChecked(value.M33);
            var l = double.CreateChecked(value.M34);
            var m = double.CreateChecked(value.M41);
            var n = double.CreateChecked(value.M42);
            var o = double.CreateChecked(value.M43);
            var p = double.CreateChecked(value.M44);

            var kpLo = (k * p) - (l * o);
            var jpLn = (j * p) - (l * n);
            var joKn = (j * o) - (k * n);
            var ipLm = (i * p) - (l * m);
            var ioKm = (i * o) - (k * m);
            var inJm = (i * n) - (j * m);

            var a11 = +((f * kpLo) - (g * jpLn) + (h * joKn));
            var a12 = -((e * kpLo) - (g * ipLm) + (h * ioKm));
            var a13 = +((e * jpLn) - (f * ipLm) + (h * inJm));
            var a14 = -((e * joKn) - (f * ioKm) + (g * inJm));

            var det = (a * a11) + (b * a12) + (c * a13) + (d * a14);
            if (Math.Abs(det) <= XMathConstants.ZeroTolerance_D)
            {
                result = Zero;
                return false;
            }

            var invDet = 1.0 / det;

            var gpHo = (g * p) - (h * o);
            var fpHn = (f * p) - (h * n);
            var foGn = (f * o) - (g * n);
            var epHm = (e * p) - (h * m);
            var eoGm = (e * o) - (g * m);
            var enFm = (e * n) - (f * m);

            var glHk = (g * l) - (h * k);
            var flHj = (f * l) - (h * j);
            var fkGj = (f * k) - (g * j);
            var elHi = (e * l) - (h * i);
            var ekGi = (e * k) - (g * i);
            var ejFi = (e * j) - (f * i);

            result = new Matrix4x4<TNumber>(
                TNumber.CreateChecked(a11 * invDet),
                TNumber.CreateChecked(-((b * kpLo) - (c * jpLn) + (d * joKn)) * invDet),
                TNumber.CreateChecked(+((b * gpHo) - (c * fpHn) + (d * foGn)) * invDet),
                TNumber.CreateChecked(-((b * glHk) - (c * flHj) + (d * fkGj)) * invDet),

                TNumber.CreateChecked(a12 * invDet),
                TNumber.CreateChecked(+((a * kpLo) - (c * ipLm) + (d * ioKm)) * invDet),
                TNumber.CreateChecked(-((a * gpHo) - (c * epHm) + (d * eoGm)) * invDet),
                TNumber.CreateChecked(+((a * glHk) - (c * elHi) + (d * ekGi)) * invDet),

                TNumber.CreateChecked(a13 * invDet),
                TNumber.CreateChecked(-((a * jpLn) - (b * ipLm) + (d * inJm)) * invDet),
                TNumber.CreateChecked(+((a * fpHn) - (b * epHm) + (d * enFm)) * invDet),
                TNumber.CreateChecked(-((a * flHj) - (b * elHi) + (d * ejFi)) * invDet),

                TNumber.CreateChecked(a14 * invDet),
                TNumber.CreateChecked(+((a * joKn) - (b * ioKm) + (c * inJm)) * invDet),
                TNumber.CreateChecked(-((a * foGn) - (b * eoGm) + (c * enFm)) * invDet),
                TNumber.CreateChecked(+((a * fkGj) - (b * ekGi) + (c * ejFi)) * invDet));

            return true;
        }

        /// <summary>
        /// Вычисление обратной матрицы.
        /// </summary>
        /// <param name="value">Исходная матрица.</param>
        /// <returns>Обратная матрица или <see cref="Zero"/>, если матрица вырождена.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> Invert(in Matrix4x4<TNumber> value)
        {
            TryInvert(in value, out var result);
            return result;
        }

        /// <summary>
        /// Создание матрицы переноса.
        /// </summary>
        /// <param name="position">Вектор переноса.</param>
        /// <returns>Матрица переноса.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> CreateTranslation(in Vector3<TNumber> position)
        {
            return CreateTranslation(position.X, position.Y, position.Z);
        }

        /// <summary>
        /// Создание матрицы переноса по компонентам.
        /// </summary>
        /// <param name="x">Перенос по оси X.</param>
        /// <param name="y">Перенос по оси Y.</param>
        /// <param name="z">Перенос по оси Z.</param>
        /// <returns>Матрица переноса.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> CreateTranslation(TNumber x, TNumber y, TNumber z)
        {
            return new Matrix4x4<TNumber>(
                TNumber.One, TNumber.Zero, TNumber.Zero, TNumber.Zero,
                TNumber.Zero, TNumber.One, TNumber.Zero, TNumber.Zero,
                TNumber.Zero, TNumber.Zero, TNumber.One, TNumber.Zero,
                x, y, z, TNumber.One);
        }

        /// <summary>
        /// Создание матрицы равномерного масштабирования.
        /// </summary>
        /// <param name="scale">Коэффициент масштабирования по всем осям.</param>
        /// <returns>Матрица масштабирования.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> CreateScale(TNumber scale)
        {
            return CreateScale(scale, scale, scale);
        }

        /// <summary>
        /// Создание матрицы масштабирования по трем осям.
        /// </summary>
        /// <param name="scale">Вектор масштабирования.</param>
        /// <returns>Матрица масштабирования.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> CreateScale(in Vector3<TNumber> scale)
        {
            return CreateScale(scale.X, scale.Y, scale.Z);
        }

        /// <summary>
        /// Создание матрицы масштабирования по трем осям.
        /// </summary>
        /// <param name="x">Масштаб по оси X.</param>
        /// <param name="y">Масштаб по оси Y.</param>
        /// <param name="z">Масштаб по оси Z.</param>
        /// <returns>Матрица масштабирования.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> CreateScale(TNumber x, TNumber y, TNumber z)
        {
            return new Matrix4x4<TNumber>(
                x, TNumber.Zero, TNumber.Zero, TNumber.Zero,
                TNumber.Zero, y, TNumber.Zero, TNumber.Zero,
                TNumber.Zero, TNumber.Zero, z, TNumber.Zero,
                TNumber.Zero, TNumber.Zero, TNumber.Zero, TNumber.One);
        }

        /// <summary>
        /// Создание матрицы вращения вокруг оси X (угол в градусах, row-major v * M).
        /// </summary>
        /// <param name="angle">Угол поворота в градусах.</param>
        /// <returns>Матрица вращения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> CreateRotationX(TNumber angle)
        {
            return new Matrix4x4<TNumber>(Matrix3x3<TNumber>.RotationX(angle));
        }

        /// <summary>
        /// Создание матрицы вращения вокруг оси Y (угол в градусах, row-major v * M).
        /// </summary>
        /// <param name="angle">Угол поворота в градусах.</param>
        /// <returns>Матрица вращения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> CreateRotationY(TNumber angle)
        {
            return new Matrix4x4<TNumber>(Matrix3x3<TNumber>.RotationY(angle));
        }

        /// <summary>
        /// Создание матрицы вращения вокруг оси Z (угол в градусах, row-major v * M).
        /// </summary>
        /// <param name="angle">Угол поворота в градусах.</param>
        /// <returns>Матрица вращения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> CreateRotationZ(TNumber angle)
        {
            return new Matrix4x4<TNumber>(Matrix3x3<TNumber>.RotationZ(angle));
        }

        /// <summary>
        /// Создание матрицы вращения вокруг произвольной оси (угол в градусах).
        /// </summary>
        /// <param name="axis">Ось вращения (нормализуется автоматически).</param>
        /// <param name="angle">Угол поворота в градусах.</param>
        /// <returns>Матрица вращения или <see cref="Identity"/>, если ось нулевая.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> CreateFromAxisAngle(in Vector3<TNumber> axis, TNumber angle)
        {
            return new Matrix4x4<TNumber>(Matrix3x3<TNumber>.RotationAxis(in axis, angle));
        }

        /// <summary>
        /// Создание матрицы вращения из кватерниона.
        /// </summary>
        /// <param name="rotation">Кватернион вращения.</param>
        /// <returns>Матрица вращения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> CreateFromQuaternion(in Quaternion3<TNumber> rotation)
        {
            return new Matrix4x4<TNumber>(Matrix3x3<TNumber>.RotationQuaternion(in rotation));
        }

        /// <summary>
        /// Создание матрицы вращения по углам Эйлера (Yaw, Pitch, Roll в градусах).
        /// </summary>
        /// <param name="yaw">Рыскание (вокруг оси Y) в градусах.</param>
        /// <param name="pitch">Тангаж (вокруг оси X) в градусах.</param>
        /// <param name="roll">Крен (вокруг оси Z) в градусах.</param>
        /// <returns>Матрица вращения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> CreateFromYawPitchRoll(TNumber yaw, TNumber pitch, TNumber roll)
        {
            return new Matrix4x4<TNumber>(Matrix3x3<TNumber>.RotationYawPitchRoll(yaw, pitch, roll));
        }

        /// <summary>
        /// Создание составной матрицы трансформации (row-major: <c>Scale * Rotation * Translation</c>).
        /// </summary>
        /// <param name="translation">Перенос.</param>
        /// <param name="rotation">Кватернион вращения.</param>
        /// <param name="scale">Масштаб.</param>
        /// <returns>Матрица трансформации объекта.</returns>
        public static Matrix4x4<TNumber> CreateTRS(
            in Vector3<TNumber> translation,
            in Quaternion3<TNumber> rotation,
            in Vector3<TNumber> scale)
        {
            var sx = double.CreateChecked(scale.X);
            var sy = double.CreateChecked(scale.Y);
            var sz = double.CreateChecked(scale.Z);

            var qx = double.CreateChecked(rotation.X);
            var qy = double.CreateChecked(rotation.Y);
            var qz = double.CreateChecked(rotation.Z);
            var qw = double.CreateChecked(rotation.W);

            var xx = qx * qx;
            var yy = qy * qy;
            var zz = qz * qz;
            var xy = qx * qy;
            var zw = qz * qw;
            var zx = qz * qx;
            var yw = qy * qw;
            var yz = qy * qz;
            var xw = qx * qw;

            return new Matrix4x4<TNumber>(
                TNumber.CreateChecked(sx * (1.0 - (2.0 * (yy + zz)))),
                TNumber.CreateChecked(sx * (2.0 * (xy + zw))),
                TNumber.CreateChecked(sx * (2.0 * (zx - yw))),
                TNumber.Zero,

                TNumber.CreateChecked(sy * (2.0 * (xy - zw))),
                TNumber.CreateChecked(sy * (1.0 - (2.0 * (zz + xx)))),
                TNumber.CreateChecked(sy * (2.0 * (yz + xw))),
                TNumber.Zero,

                TNumber.CreateChecked(sz * (2.0 * (zx + yw))),
                TNumber.CreateChecked(sz * (2.0 * (yz - xw))),
                TNumber.CreateChecked(sz * (1.0 - (2.0 * (yy + xx)))),
                TNumber.Zero,

                translation.X, translation.Y, translation.Z, TNumber.One);
        }

        /// <summary>
        /// Создание матрицы вида камеры (правосторонняя система координат: OpenGL, glTF, Stride).
        /// </summary>
        /// <param name="cameraPosition">Позиция камеры.</param>
        /// <param name="cameraTarget">Целевая точка взгляда камеры.</param>
        /// <param name="cameraUpVector">Вектор верха мира.</param>
        /// <returns>Матрица вида или <see cref="Identity"/>, если базис камеры вырожден.</returns>
        public static Matrix4x4<TNumber> CreateLookAtRH(
            in Vector3<TNumber> cameraPosition,
            in Vector3<TNumber> cameraTarget,
            in Vector3<TNumber> cameraUpVector)
        {
            return ComputeLookAt(in cameraPosition, in cameraUpVector,
                double.CreateChecked(cameraPosition.X) - double.CreateChecked(cameraTarget.X),
                double.CreateChecked(cameraPosition.Y) - double.CreateChecked(cameraTarget.Y),
                double.CreateChecked(cameraPosition.Z) - double.CreateChecked(cameraTarget.Z));
        }

        /// <summary>
        /// Создание матрицы вида камеры (левосторонняя система координат: Unity, DirectX).
        /// </summary>
        /// <param name="cameraPosition">Позиция камеры.</param>
        /// <param name="cameraTarget">Целевая точка взгляда камеры.</param>
        /// <param name="cameraUpVector">Вектор верха мира.</param>
        /// <returns>Матрица вида или <see cref="Identity"/>, если базис камеры вырожден.</returns>
        public static Matrix4x4<TNumber> CreateLookAtLH(
            in Vector3<TNumber> cameraPosition,
            in Vector3<TNumber> cameraTarget,
            in Vector3<TNumber> cameraUpVector)
        {
            return ComputeLookAt(in cameraPosition, in cameraUpVector,
                double.CreateChecked(cameraTarget.X) - double.CreateChecked(cameraPosition.X),
                double.CreateChecked(cameraTarget.Y) - double.CreateChecked(cameraPosition.Y),
                double.CreateChecked(cameraTarget.Z) - double.CreateChecked(cameraPosition.Z));
        }

        /// <summary>
        /// Создание матрицы перспективной проекции по углу обзора (правосторонняя система, глубина [0..1]).
        /// </summary>
        /// <param name="fieldOfView">Вертикальный угол обзора в градусах (0..180).</param>
        /// <param name="aspectRatio">Соотношение сторон экрана (ширина / высота).</param>
        /// <param name="nearPlaneDistance">Расстояние до ближней плоскости отсечения.</param>
        /// <param name="farPlaneDistance">Расстояние до дальней плоскости отсечения (допускается бесконечность).</param>
        /// <returns>Матрица проекции.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Некорректный угол обзора или расстояния до плоскостей отсечения.</exception>
        public static Matrix4x4<TNumber> CreatePerspectiveFieldOfViewRH(
            TNumber fieldOfView,
            TNumber aspectRatio,
            TNumber nearPlaneDistance,
            TNumber farPlaneDistance)
        {
            ComputePerspectiveScale(fieldOfView, aspectRatio, nearPlaneDistance, farPlaneDistance,
                out var xScale, out var yScale, out var near, out var far);

            var negFarRange = double.IsPositiveInfinity(far) ? -1.0 : far / (near - far);

            return new Matrix4x4<TNumber>(
                TNumber.CreateChecked(xScale), TNumber.Zero, TNumber.Zero, TNumber.Zero,
                TNumber.Zero, TNumber.CreateChecked(yScale), TNumber.Zero, TNumber.Zero,
                TNumber.Zero, TNumber.Zero, TNumber.CreateChecked(negFarRange), -TNumber.One,
                TNumber.Zero, TNumber.Zero, TNumber.CreateChecked(near * negFarRange), TNumber.Zero);
        }

        /// <summary>
        /// Создание матрицы перспективной проекции по углу обзора (левосторонняя система, глубина [0..1]).
        /// </summary>
        /// <param name="fieldOfView">Вертикальный угол обзора в градусах (0..180).</param>
        /// <param name="aspectRatio">Соотношение сторон экрана (ширина / высота).</param>
        /// <param name="nearPlaneDistance">Расстояние до ближней плоскости отсечения.</param>
        /// <param name="farPlaneDistance">Расстояние до дальней плоскости отсечения (допускается бесконечность).</param>
        /// <returns>Матрица проекции.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Некорректный угол обзора или расстояния до плоскостей отсечения.</exception>
        public static Matrix4x4<TNumber> CreatePerspectiveFieldOfViewLH(
            TNumber fieldOfView,
            TNumber aspectRatio,
            TNumber nearPlaneDistance,
            TNumber farPlaneDistance)
        {
            ComputePerspectiveScale(fieldOfView, aspectRatio, nearPlaneDistance, farPlaneDistance,
                out var xScale, out var yScale, out var near, out var far);

            var farRange = double.IsPositiveInfinity(far) ? 1.0 : far / (far - near);

            return new Matrix4x4<TNumber>(
                TNumber.CreateChecked(xScale), TNumber.Zero, TNumber.Zero, TNumber.Zero,
                TNumber.Zero, TNumber.CreateChecked(yScale), TNumber.Zero, TNumber.Zero,
                TNumber.Zero, TNumber.Zero, TNumber.CreateChecked(farRange), TNumber.One,
                TNumber.Zero, TNumber.Zero, TNumber.CreateChecked(-near * farRange), TNumber.Zero);
        }

        /// <summary>
        /// Создание матрицы ортографической проекции (правосторонняя система, глубина [0..1]).
        /// </summary>
        /// <param name="width">Ширина области просмотра.</param>
        /// <param name="height">Высота области просмотра.</param>
        /// <param name="nearPlaneDistance">Расстояние до ближней плоскости отсечения.</param>
        /// <param name="farPlaneDistance">Расстояние до дальней плоскости отсечения.</param>
        /// <returns>Матрица проекции.</returns>
        public static Matrix4x4<TNumber> CreateOrthographicRH(
            TNumber width,
            TNumber height,
            TNumber nearPlaneDistance,
            TNumber farPlaneDistance)
        {
            var near = double.CreateChecked(nearPlaneDistance);
            var range = 1.0 / (near - double.CreateChecked(farPlaneDistance));

            return new Matrix4x4<TNumber>(
                TNumber.CreateChecked(2.0 / double.CreateChecked(width)), TNumber.Zero, TNumber.Zero, TNumber.Zero,
                TNumber.Zero, TNumber.CreateChecked(2.0 / double.CreateChecked(height)), TNumber.Zero, TNumber.Zero,
                TNumber.Zero, TNumber.Zero, TNumber.CreateChecked(range), TNumber.Zero,
                TNumber.Zero, TNumber.Zero, TNumber.CreateChecked(near * range), TNumber.One);
        }

        /// <summary>
        /// Создание матрицы ортографической проекции (левосторонняя система, глубина [0..1]).
        /// </summary>
        /// <param name="width">Ширина области просмотра.</param>
        /// <param name="height">Высота области просмотра.</param>
        /// <param name="nearPlaneDistance">Расстояние до ближней плоскости отсечения.</param>
        /// <param name="farPlaneDistance">Расстояние до дальней плоскости отсечения.</param>
        /// <returns>Матрица проекции.</returns>
        public static Matrix4x4<TNumber> CreateOrthographicLH(
            TNumber width,
            TNumber height,
            TNumber nearPlaneDistance,
            TNumber farPlaneDistance)
        {
            var near = double.CreateChecked(nearPlaneDistance);
            var range = 1.0 / (double.CreateChecked(farPlaneDistance) - near);

            return new Matrix4x4<TNumber>(
                TNumber.CreateChecked(2.0 / double.CreateChecked(width)), TNumber.Zero, TNumber.Zero, TNumber.Zero,
                TNumber.Zero, TNumber.CreateChecked(2.0 / double.CreateChecked(height)), TNumber.Zero, TNumber.Zero,
                TNumber.Zero, TNumber.Zero, TNumber.CreateChecked(range), TNumber.Zero,
                TNumber.Zero, TNumber.Zero, TNumber.CreateChecked(-near * range), TNumber.One);
        }

        /// <summary>
        /// Создание матрицы из четырех векторов-строк.
        /// </summary>
        /// <param name="row1">Первая строка.</param>
        /// <param name="row2">Вторая строка.</param>
        /// <param name="row3">Третья строка.</param>
        /// <param name="row4">Четвертая строка.</param>
        /// <returns>Матрица.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> FromRows(
            in Vector4<TNumber> row1,
            in Vector4<TNumber> row2,
            in Vector4<TNumber> row3,
            in Vector4<TNumber> row4)
        {
            return new Matrix4x4<TNumber>(
                row1.X, row1.Y, row1.Z, row1.W,
                row2.X, row2.Y, row2.Z, row2.W,
                row3.X, row3.Y, row3.Z, row3.W,
                row4.X, row4.Y, row4.Z, row4.W);
        }

        /// <summary>
        /// Создание матрицы из четырех векторов-столбцов.
        /// </summary>
        /// <param name="column1">Первый столбец.</param>
        /// <param name="column2">Второй столбец.</param>
        /// <param name="column3">Третий столбец.</param>
        /// <param name="column4">Четвертый столбец.</param>
        /// <returns>Матрица.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> FromColumns(
            in Vector4<TNumber> column1,
            in Vector4<TNumber> column2,
            in Vector4<TNumber> column3,
            in Vector4<TNumber> column4)
        {
            return new Matrix4x4<TNumber>(
                column1.X, column2.X, column3.X, column4.X,
                column1.Y, column2.Y, column3.Y, column4.Y,
                column1.Z, column2.Z, column3.Z, column4.Z,
                column1.W, column2.W, column3.W, column4.W);
        }

        /// <summary>
        /// Вычисляет матрицу вида камеры.
        /// </summary>
        /// <param name="cameraPosition">Позиция камеры.</param>
        /// <param name="cameraUpVector">Вектор верха мира.</param>
        /// <param name="zx">Компонент Z вектора направления.</param>
        /// <param name="zy">Компонент Y вектора направления.</param>
        /// <param name="zz">Компонент Z вектора направления.</param>
        /// <returns>Матрица вида камеры.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Matrix4x4<TNumber> ComputeLookAt(
            in Vector3<TNumber> cameraPosition,
            in Vector3<TNumber> cameraUpVector,
            double zx, double zy, double zz)
        {
            var px = double.CreateChecked(cameraPosition.X);
            var py = double.CreateChecked(cameraPosition.Y);
            var pz = double.CreateChecked(cameraPosition.Z);

            var ux = double.CreateChecked(cameraUpVector.X);
            var uy = double.CreateChecked(cameraUpVector.Y);
            var uz = double.CreateChecked(cameraUpVector.Z);

            var zLength = Math.Sqrt((zx * zx) + (zy * zy) + (zz * zz));
            if (zLength <= XMathConstants.ZeroTolerance_D)
            {
                return Identity;
            }

            zx /= zLength;
            zy /= zLength;
            zz /= zLength;

            // xAxis = normalize(cross(up, zAxis)).
            var xx = (uy * zz) - (uz * zy);
            var xy = (uz * zx) - (ux * zz);
            var xz = (ux * zy) - (uy * zx);

            var xLength = Math.Sqrt((xx * xx) + (xy * xy) + (xz * xz));
            if (xLength <= XMathConstants.ZeroTolerance_D)
            {
                return Identity;
            }

            xx /= xLength;
            xy /= xLength;
            xz /= xLength;

            // yAxis = cross(zAxis, xAxis).
            var yx = (zy * xz) - (zz * xy);
            var yy = (zz * xx) - (zx * xz);
            var yz = (zx * xy) - (zy * xx);

            return new Matrix4x4<TNumber>(
                TNumber.CreateChecked(xx), TNumber.CreateChecked(yx), TNumber.CreateChecked(zx), TNumber.Zero,
                TNumber.CreateChecked(xy), TNumber.CreateChecked(yy), TNumber.CreateChecked(zy), TNumber.Zero,
                TNumber.CreateChecked(xz), TNumber.CreateChecked(yz), TNumber.CreateChecked(zz), TNumber.Zero,
                TNumber.CreateChecked(-((xx * px) + (xy * py) + (xz * pz))),
                TNumber.CreateChecked(-((yx * px) + (yy * py) + (yz * pz))),
                TNumber.CreateChecked(-((zx * px) + (zy * py) + (zz * pz))),
                TNumber.One);
        }

        /// <summary>
        /// Вычисляет масштабы для матрицы перспективной проекции.
        /// </summary>
        /// <param name="fieldOfView">Угол обзора в градусах.</param>
        /// <param name="aspectRatio">Соотношение сторон.</param>
        /// <param name="nearPlaneDistance">Расстояние до ближней плоскости отсечения.</param>
        /// <param name="farPlaneDistance">Расстояние до дальней плоскости отсечения.</param>
        /// <param name="xScale">Масштаб по оси X.</param>
        /// <param name="yScale">Масштаб по оси Y.</param>
        /// <param name="near">Расстояние до ближней плоскости отсечения.</param>
        /// <param name="far">Расстояние до дальней плоскости отсечения.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void ComputePerspectiveScale(
            TNumber fieldOfView,
            TNumber aspectRatio,
            TNumber nearPlaneDistance,
            TNumber farPlaneDistance,
            out double xScale,
            out double yScale,
            out double near,
            out double far)
        {
            var fov = double.CreateChecked(fieldOfView);
            if (fov <= 0.0 || fov >= 180.0)
            {
                throw new ArgumentOutOfRangeException(nameof(fieldOfView),
                    $"The field of view <{fieldOfView}> must be in range (0..180) degrees.");
            }

            near = double.CreateChecked(nearPlaneDistance);
            if (near <= 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(nearPlaneDistance),
                    $"The near plane distance <{nearPlaneDistance}> must be greater than zero.");
            }

            far = double.CreateChecked(farPlaneDistance);
            if (far <= near)
            {
                throw new ArgumentOutOfRangeException(nameof(farPlaneDistance),
                    $"The far plane distance <{farPlaneDistance}> must be greater than the near plane distance <{nearPlaneDistance}>.");
            }

            yScale = 1.0 / Math.Tan(fov * XMathConstants.DegreeToRadian_D * 0.5);
            xScale = yScale / double.CreateChecked(aspectRatio);
        }
        #endregion

        #region Fields
        /// <summary>
        /// Элемент строки 1, столбца 1.
        /// </summary>
        public readonly TNumber M11;

        /// <summary>
        /// Элемент строки 1, столбца 2.
        /// </summary>
        public readonly TNumber M12;

        /// <summary>
        /// Элемент строки 1, столбца 3.
        /// </summary>
        public readonly TNumber M13;

        /// <summary>
        /// Элемент строки 1, столбца 4.
        /// </summary>
        public readonly TNumber M14;

        /// <summary>
        /// Элемент строки 2, столбца 1.
        /// </summary>
        public readonly TNumber M21;

        /// <summary>
        /// Элемент строки 2, столбца 2.
        /// </summary>
        public readonly TNumber M22;

        /// <summary>
        /// Элемент строки 2, столбца 3.
        /// </summary>
        public readonly TNumber M23;

        /// <summary>
        /// Элемент строки 2, столбца 4.
        /// </summary>
        public readonly TNumber M24;

        /// <summary>
        /// Элемент строки 3, столбца 1.
        /// </summary>
        public readonly TNumber M31;

        /// <summary>
        /// Элемент строки 3, столбца 2.
        /// </summary>
        public readonly TNumber M32;

        /// <summary>
        /// Элемент строки 3, столбца 3.
        /// </summary>
        public readonly TNumber M33;

        /// <summary>
        /// Элемент строки 3, столбца 4.
        /// </summary>
        public readonly TNumber M34;

        /// <summary>
        /// Элемент строки 4, столбца 1 (перенос по X).
        /// </summary>
        public readonly TNumber M41;

        /// <summary>
        /// Элемент строки 4, столбца 2 (перенос по Y).
        /// </summary>
        public readonly TNumber M42;

        /// <summary>
        /// Элемент строки 4, столбца 3 (перенос по Z).
        /// </summary>
        public readonly TNumber M43;

        /// <summary>
        /// Элемент строки 4, столбца 4 (однородная координата W).
        /// </summary>
        public readonly TNumber M44;
        #endregion

        #region Properties
        /// <summary>
        /// Вектор переноса (M41, M42, M43).
        /// </summary>
        public Vector3<TNumber> Translation
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(M41, M42, M43);
        }

        /// <summary>
        /// Направление «вправо» — ось X (M11, M12, M13).
        /// </summary>
        public Vector3<TNumber> Right
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(M11, M12, M13);
        }

        /// <summary>
        /// Направление «вверх» — ось Y (M21, M22, M23).
        /// </summary>
        public Vector3<TNumber> Up
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(M21, M22, M23);
        }

        /// <summary>
        /// Направление «вперед» в правосторонней системе координат (-M31, -M32, -M33).
        /// </summary>
        public Vector3<TNumber> ForwardRH
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(-M31, -M32, -M33);
        }

        /// <summary>
        /// Направление «вперед» в левосторонней системе координат (M31, M32, M33).
        /// </summary>
        public Vector3<TNumber> ForwardLH
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(M31, M32, M33);
        }

        /// <summary>
        /// Транспонированная матрица.
        /// </summary>
        public Matrix4x4<TNumber> Transposed
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Transpose(in this);
        }

        /// <summary>
        /// Обратная матрица (или <see cref="Zero"/>, если матрица вырождена).
        /// </summary>
        public Matrix4x4<TNumber> Inverted
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Invert(in this);
        }

        /// <summary>
        /// Проверка, является ли матрица единичной.
        /// </summary>
        public bool IsIdentity
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Equals(Identity);
        }

        /// <summary>
        /// Проверка, является ли матрица приближенно единичной с рабочим геометрическим эпсилоном (<c>Epsilon</c>).
        /// </summary>
        public bool IsIdentityWithEpsilon
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => ApproximatelyWithEpsilon(Identity);
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует матрицу указанными элементами (row-major).
        /// </summary>
        /// <param name="m11">Элемент строки 1, столбца 1.</param>
        /// <param name="m12">Элемент строки 1, столбца 2.</param>
        /// <param name="m13">Элемент строки 1, столбца 3.</param>
        /// <param name="m14">Элемент строки 1, столбца 4.</param>
        /// <param name="m21">Элемент строки 2, столбца 1.</param>
        /// <param name="m22">Элемент строки 2, столбца 2.</param>
        /// <param name="m23">Элемент строки 2, столбца 3.</param>
        /// <param name="m24">Элемент строки 2, столбца 4.</param>
        /// <param name="m31">Элемент строки 3, столбца 1.</param>
        /// <param name="m32">Элемент строки 3, столбца 2.</param>
        /// <param name="m33">Элемент строки 3, столбца 3.</param>
        /// <param name="m34">Элемент строки 3, столбца 4.</param>
        /// <param name="m41">Элемент строки 4, столбца 1.</param>
        /// <param name="m42">Элемент строки 4, столбца 2.</param>
        /// <param name="m43">Элемент строки 4, столбца 3.</param>
        /// <param name="m44">Элемент строки 4, столбца 4.</param>
        public Matrix4x4(
            TNumber m11, TNumber m12, TNumber m13, TNumber m14,
            TNumber m21, TNumber m22, TNumber m23, TNumber m24,
            TNumber m31, TNumber m32, TNumber m33, TNumber m34,
            TNumber m41, TNumber m42, TNumber m43, TNumber m44)
        {
            M11 = m11; M12 = m12; M13 = m13; M14 = m14;
            M21 = m21; M22 = m22; M23 = m23; M24 = m24;
            M31 = m31; M32 = m32; M33 = m33; M34 = m34;
            M41 = m41; M42 = m42; M43 = m43; M44 = m44;
        }

        /// <summary>
        /// Конструктор инициализирует матрицу на основе двухмерной матрицы трансформации.
        /// </summary>
        /// <param name="matrix">Матрица 3x2.</param>
        public Matrix4x4(in Matrix3x2<TNumber> matrix)
        {
            M11 = matrix.M11; M12 = matrix.M12; M13 = TNumber.Zero; M14 = TNumber.Zero;
            M21 = matrix.M21; M22 = matrix.M22; M23 = TNumber.Zero; M24 = TNumber.Zero;
            M31 = TNumber.Zero; M32 = TNumber.Zero; M33 = TNumber.One; M34 = TNumber.Zero;
            M41 = matrix.M31; M42 = matrix.M32; M43 = TNumber.Zero; M44 = TNumber.One;
        }

        /// <summary>
        /// Конструктор инициализирует матрицу на основе матрицы вращения и масштабирования 3x3.
        /// </summary>
        /// <param name="matrix">Матрица 3x3.</param>
        public Matrix4x4(in Matrix3x3<TNumber> matrix)
        {
            M11 = matrix.M11; M12 = matrix.M12; M13 = matrix.M13; M14 = TNumber.Zero;
            M21 = matrix.M21; M22 = matrix.M22; M23 = matrix.M23; M24 = TNumber.Zero;
            M31 = matrix.M31; M32 = matrix.M32; M33 = matrix.M33; M34 = TNumber.Zero;
            M41 = TNumber.Zero; M42 = TNumber.Zero; M43 = TNumber.Zero; M44 = TNumber.One;
        }

        /// <summary>
        /// Конструктор инициализирует матрицу из диапазона шестнадцати элементов (row-major).
        /// </summary>
        /// <param name="values">Диапазон значений.</param>
        /// <exception cref="ArgumentException">Диапазон содержит менее 16 элементов.</exception>
        public Matrix4x4(ReadOnlySpan<TNumber> values)
        {
            if (values.Length < Count)
            {
                throw new ArgumentException($"The span length <{values.Length}> must be at least <{Count}>.", nameof(values));
            }

            M11 = values[0]; M12 = values[1]; M13 = values[2]; M14 = values[3];
            M21 = values[4]; M22 = values[5]; M23 = values[6]; M24 = values[7];
            M31 = values[8]; M32 = values[9]; M33 = values[10]; M34 = values[11];
            M41 = values[12]; M42 = values[13]; M43 = values[14]; M44 = values[15];
        }
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет, равен ли текущий объект другому объекту того же типа.
        /// </summary>
        /// <param name="obj">Сравниваемый объект.</param>
        /// <returns>Статус равенства объектов.</returns>
        public override bool Equals([NotNullWhen(true)] object? obj)
        {
            return obj is Matrix4x4<TNumber> matrix && Equals(matrix);
        }

        /// <summary>
        /// Проверка строгого равенства матриц по значению.
        /// </summary>
        /// <param name="other">Сравниваемая матрица.</param>
        /// <returns>Статус равенства матриц.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Matrix4x4<TNumber> other)
        {
            return M11 == other.M11 && M12 == other.M12 && M13 == other.M13 && M14 == other.M14 &&
                   M21 == other.M21 && M22 == other.M22 && M23 == other.M23 && M24 == other.M24 &&
                   M31 == other.M31 && M32 == other.M32 && M33 == other.M33 && M34 == other.M34 &&
                   M41 == other.M41 && M42 == other.M42 && M43 == other.M43 && M44 == other.M44;
        }

        /// <summary>
        /// Получение хеш-кода матрицы.
        /// </summary>
        /// <returns>Хеш-код матрицы.</returns>
        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(M11); hash.Add(M12); hash.Add(M13); hash.Add(M14);
            hash.Add(M21); hash.Add(M22); hash.Add(M23); hash.Add(M24);
            hash.Add(M31); hash.Add(M32); hash.Add(M33); hash.Add(M34);
            hash.Add(M41); hash.Add(M42); hash.Add(M43); hash.Add(M44);
            return hash.ToHashCode();
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление матрицы.</returns>
        public override string ToString()
        {
            return ToString(DefaultFormat, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанием формата элементов.
        /// </summary>
        /// <param name="format">Формат отображения элементов.</param>
        /// <returns>Текстовое представление матрицы.</returns>
        public string ToString(string? format)
        {
            return ToString(format, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с учетом формата и провайдера культуры.
        /// </summary>
        /// <param name="format">Формат отображения элементов.</param>
        /// <param name="formatProvider">Провайдер культуры.</param>
        /// <returns>Текстовое представление матрицы.</returns>
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            var fmt = string.IsNullOrEmpty(format) ? DefaultFormat : format;
            return string.Create(formatProvider,
                $"[M11:{M11.ToString(fmt, formatProvider)} M12:{M12.ToString(fmt, formatProvider)} M13:{M13.ToString(fmt, formatProvider)} M14:{M14.ToString(fmt, formatProvider)}] " +
                $"[M21:{M21.ToString(fmt, formatProvider)} M22:{M22.ToString(fmt, formatProvider)} M23:{M23.ToString(fmt, formatProvider)} M24:{M24.ToString(fmt, formatProvider)}] " +
                $"[M31:{M31.ToString(fmt, formatProvider)} M32:{M32.ToString(fmt, formatProvider)} M33:{M33.ToString(fmt, formatProvider)} M34:{M34.ToString(fmt, formatProvider)}] " +
                $"[M41:{M41.ToString(fmt, formatProvider)} M42:{M42.ToString(fmt, formatProvider)} M43:{M43.ToString(fmt, formatProvider)} M44:{M44.ToString(fmt, formatProvider)}]");
        }

        /// <summary>
        /// Попытка форматирования матрицы в буфер символов.
        /// </summary>
        /// <param name="destination">Буфер символов.</param>
        /// <param name="charsWritten">Количество записанных символов.</param>
        /// <param name="format">Формат отображения элементов.</param>
        /// <param name="provider">Провайдер культуры.</param>
        /// <returns>Статус успешности форматирования.</returns>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            var fmt = format.IsEmpty ? DefaultFormat : format.ToString();
            return destination.TryWrite(provider,
                $"[M11:{M11.ToString(fmt, provider)} M12:{M12.ToString(fmt, provider)} M13:{M13.ToString(fmt, provider)} M14:{M14.ToString(fmt, provider)}] " +
                $"[M21:{M21.ToString(fmt, provider)} M22:{M22.ToString(fmt, provider)} M23:{M23.ToString(fmt, provider)} M24:{M24.ToString(fmt, provider)}] " +
                $"[M31:{M31.ToString(fmt, provider)} M32:{M32.ToString(fmt, provider)} M33:{M33.ToString(fmt, provider)} M34:{M34.ToString(fmt, provider)}] " +
                $"[M41:{M41.ToString(fmt, provider)} M42:{M42.ToString(fmt, provider)} M43:{M43.ToString(fmt, provider)} M44:{M44.ToString(fmt, provider)}]",
                out charsWritten);
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сложение матриц.
        /// </summary>
        /// <param name="left">Первая матрица.</param>
        /// <param name="right">Вторая матрица.</param>
        /// <returns>Сумма матриц.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> operator +(Matrix4x4<TNumber> left, Matrix4x4<TNumber> right)
        {
            return Add(in left, in right);
        }

        /// <summary>
        /// Унарный плюс.
        /// </summary>
        /// <param name="value">Матрица.</param>
        /// <returns>Исходная матрица.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> operator +(Matrix4x4<TNumber> value)
        {
            return value;
        }

        /// <summary>
        /// Вычитание матриц.
        /// </summary>
        /// <param name="left">Уменьшаемая матрица.</param>
        /// <param name="right">Вычитаемая матрица.</param>
        /// <returns>Разность матриц.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> operator -(Matrix4x4<TNumber> left, Matrix4x4<TNumber> right)
        {
            return Subtract(in left, in right);
        }

        /// <summary>
        /// Покомпонентное отрицание матрицы.
        /// </summary>
        /// <param name="value">Матрица.</param>
        /// <returns>Матрица с инвертированными знаками элементов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> operator -(Matrix4x4<TNumber> value)
        {
            return Negate(in value);
        }

        /// <summary>
        /// Умножение скаляра на матрицу.
        /// </summary>
        /// <param name="left">Скаляр.</param>
        /// <param name="right">Матрица.</param>
        /// <returns>Произведение матрицы на скаляр.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> operator *(TNumber left, Matrix4x4<TNumber> right)
        {
            return Multiply(in right, left);
        }

        /// <summary>
        /// Умножение матрицы на скаляр.
        /// </summary>
        /// <param name="left">Матрица.</param>
        /// <param name="right">Скаляр.</param>
        /// <returns>Произведение матрицы на скаляр.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> operator *(Matrix4x4<TNumber> left, TNumber right)
        {
            return Multiply(in left, right);
        }

        /// <summary>
        /// Произведение двух матриц.
        /// </summary>
        /// <param name="left">Первая матрица.</param>
        /// <param name="right">Вторая матрица.</param>
        /// <returns>Произведение матриц.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> operator *(Matrix4x4<TNumber> left, Matrix4x4<TNumber> right)
        {
            return Multiply(in left, in right);
        }

        /// <summary>
        /// Деление матрицы на скаляр.
        /// </summary>
        /// <param name="left">Матрица.</param>
        /// <param name="right">Скаляр.</param>
        /// <returns>Частное матрицы и скаляра.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix4x4<TNumber> operator /(Matrix4x4<TNumber> left, TNumber right)
        {
            return Divide(in left, right);
        }

        /// <summary>
        /// Сравнение матриц на равенство.
        /// </summary>
        /// <param name="left">Первая матрица.</param>
        /// <param name="right">Вторая матрица.</param>
        /// <returns>Статус равенства матриц.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Matrix4x4<TNumber> left, Matrix4x4<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение матриц на неравенство.
        /// </summary>
        /// <param name="left">Первая матрица.</param>
        /// <param name="right">Вторая матрица.</param>
        /// <returns>Статус неравенства матриц.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Matrix4x4<TNumber> left, Matrix4x4<TNumber> right)
        {
            return !left.Equals(right);
        }
        #endregion

        #region Operators conversion
        /// <summary>
        /// Неявное преобразование в <see cref="System.Numerics.Matrix4x4"/>.
        /// </summary>
        /// <param name="matrix">Матрица.</param>
        /// <returns>Результат преобразования в матрицу <see cref="System.Numerics.Matrix4x4"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator System.Numerics.Matrix4x4(Matrix4x4<TNumber> matrix)
        {
            return matrix.ToNumericsMatrix4x4();
        }

        /// <summary>
        /// Явное преобразование из <see cref="System.Numerics.Matrix4x4"/>.
        /// </summary>
        /// <param name="matrix">Матрица <see cref="System.Numerics.Matrix4x4"/>.</param>
        /// <returns>Результат преобразования в матрицу <see cref="Matrix4x4{TNumber}"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Matrix4x4<TNumber>(System.Numerics.Matrix4x4 matrix)
        {
            if (typeof(TNumber) == typeof(float))
            {
                return Unsafe.As<System.Numerics.Matrix4x4, Matrix4x4<TNumber>>(ref matrix);
            }

            return new Matrix4x4<TNumber>(
                TNumber.CreateChecked(matrix.M11), TNumber.CreateChecked(matrix.M12), TNumber.CreateChecked(matrix.M13), TNumber.CreateChecked(matrix.M14),
                TNumber.CreateChecked(matrix.M21), TNumber.CreateChecked(matrix.M22), TNumber.CreateChecked(matrix.M23), TNumber.CreateChecked(matrix.M24),
                TNumber.CreateChecked(matrix.M31), TNumber.CreateChecked(matrix.M32), TNumber.CreateChecked(matrix.M33), TNumber.CreateChecked(matrix.M34),
                TNumber.CreateChecked(matrix.M41), TNumber.CreateChecked(matrix.M42), TNumber.CreateChecked(matrix.M43), TNumber.CreateChecked(matrix.M44));
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Неявное преобразование в <see cref="UnityEngine.Matrix4x4"/> с транспонированием (row-major в column-major).
        /// </summary>
        /// <param name="matrix">Матрица.</param>
        /// <returns>Результат преобразования в матрицу <see cref="UnityEngine.Matrix4x4"/>.</returns>
        public static implicit operator UnityEngine.Matrix4x4(Matrix4x4<TNumber> matrix)
        {
            return new UnityEngine.Matrix4x4(
                new UnityEngine.Vector4(float.CreateChecked(matrix.M11), float.CreateChecked(matrix.M12), float.CreateChecked(matrix.M13), float.CreateChecked(matrix.M14)),
                new UnityEngine.Vector4(float.CreateChecked(matrix.M21), float.CreateChecked(matrix.M22), float.CreateChecked(matrix.M23), float.CreateChecked(matrix.M24)),
                new UnityEngine.Vector4(float.CreateChecked(matrix.M31), float.CreateChecked(matrix.M32), float.CreateChecked(matrix.M33), float.CreateChecked(matrix.M34)),
                new UnityEngine.Vector4(float.CreateChecked(matrix.M41), float.CreateChecked(matrix.M42), float.CreateChecked(matrix.M43), float.CreateChecked(matrix.M44)));
        }

        /// <summary>
        /// Явное преобразование из <see cref="UnityEngine.Matrix4x4"/> с транспонированием (column-major в row-major).
        /// </summary>
        /// <param name="matrix">Матрица <see cref="UnityEngine.Matrix4x4"/>.</param>
        /// <returns>Результат преобразования в матрицу <see cref="Matrix4x4{TNumber}"/>.</returns>
        public static explicit operator Matrix4x4<TNumber>(UnityEngine.Matrix4x4 matrix)
        {
            return new Matrix4x4<TNumber>(
                TNumber.CreateChecked(matrix.m00), TNumber.CreateChecked(matrix.m10), TNumber.CreateChecked(matrix.m20), TNumber.CreateChecked(matrix.m30),
                TNumber.CreateChecked(matrix.m01), TNumber.CreateChecked(matrix.m11), TNumber.CreateChecked(matrix.m21), TNumber.CreateChecked(matrix.m31),
                TNumber.CreateChecked(matrix.m02), TNumber.CreateChecked(matrix.m12), TNumber.CreateChecked(matrix.m22), TNumber.CreateChecked(matrix.m32),
                TNumber.CreateChecked(matrix.m03), TNumber.CreateChecked(matrix.m13), TNumber.CreateChecked(matrix.m23), TNumber.CreateChecked(matrix.m33));
        }
#endif
        #endregion

        #region Indexer
        /// <summary>
        /// Доступ к элементу матрицы по линейному индексу [0..15] в порядке строк.
        /// </summary>
        /// <param name="index">Индекс элемента.</param>
        /// <returns>Элемент матрицы.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Индекс вне диапазона [0..15].</exception>
        public TNumber this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                if ((uint)index >= Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(index), $"The element index <{index}> must be in range [0..15].");
                }

                return Unsafe.Add(ref Unsafe.AsRef(in M11), index);
            }
        }

        /// <summary>
        /// Доступ к элементу матрицы по индексу строки [0..3] и столбца [0..3].
        /// </summary>
        /// <param name="row">Индекс строки.</param>
        /// <param name="column">Индекс столбца.</param>
        /// <returns>Элемент матрицы.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Индекс строки или столбца вне диапазона [0..3].</exception>
        public TNumber this[int row, int column]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                if ((uint)row >= 4)
                {
                    throw new ArgumentOutOfRangeException(nameof(row), $"The row index <{row}> must be in range [0..3].");
                }
                if ((uint)column >= 4)
                {
                    throw new ArgumentOutOfRangeException(nameof(column), $"The column index <{column}> must be in range [0..3].");
                }

                return Unsafe.Add(ref Unsafe.AsRef(in M11), (row * 4) + column);
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Вычисление определителя матрицы.
        /// </summary>
        /// <returns>Определитель матрицы.</returns>
        public TNumber Determinant()
        {
            var m11 = double.CreateChecked(M11);
            var m12 = double.CreateChecked(M12);
            var m13 = double.CreateChecked(M13);
            var m14 = double.CreateChecked(M14);
            var m21 = double.CreateChecked(M21);
            var m22 = double.CreateChecked(M22);
            var m23 = double.CreateChecked(M23);
            var m24 = double.CreateChecked(M24);
            var m31 = double.CreateChecked(M31);
            var m32 = double.CreateChecked(M32);
            var m33 = double.CreateChecked(M33);
            var m34 = double.CreateChecked(M34);
            var m41 = double.CreateChecked(M41);
            var m42 = double.CreateChecked(M42);
            var m43 = double.CreateChecked(M43);
            var m44 = double.CreateChecked(M44);

            var kpLo = (m33 * m44) - (m34 * m43);
            var jpLn = (m32 * m44) - (m34 * m42);
            var joKn = (m32 * m43) - (m33 * m42);
            var ipLm = (m31 * m44) - (m34 * m41);
            var ioKm = (m31 * m43) - (m33 * m41);
            var inJm = (m31 * m42) - (m32 * m41);

            var det = (m11 * ((m22 * kpLo) - (m23 * jpLn) + (m24 * joKn))) -
                      (m12 * ((m21 * kpLo) - (m23 * ipLm) + (m24 * ioKm))) +
                      (m13 * ((m21 * jpLn) - (m22 * ipLm) + (m24 * inJm))) -
                      (m14 * ((m21 * joKn) - (m22 * ioKm) + (m23 * inJm)));

            return TNumber.CreateChecked(det);
        }

        /// <summary>
        /// Попытка вычисления обратной матрицы.
        /// </summary>
        /// <param name="result">Обратная матрица или <see cref="Zero"/>, если матрица вырождена.</param>
        /// <returns><see langword="true"/>, если обратная матрица существует; иначе <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryInvert(out Matrix4x4<TNumber> result)
        {
            return TryInvert(in this, out result);
        }

        /// <summary>
        /// Возвращает верхнюю левую подматрицу 3x3 (вращение и масштаб).
        /// </summary>
        /// <returns>Матрица 3x3.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Matrix3x3<TNumber> ToMatrix3x3()
        {
            return new Matrix3x3<TNumber>(
                M11, M12, M13,
                M21, M22, M23,
                M31, M32, M33);
        }

        /// <summary>
        /// Возвращает копию матрицы с измененным вектором переноса (M41, M42, M43).
        /// </summary>
        /// <param name="translation">Вектор переноса.</param>
        /// <returns>Копия матрицы с измененным вектором переноса.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Matrix4x4<TNumber> WithTranslation(in Vector3<TNumber> translation)
        {
            return new Matrix4x4<TNumber>(
                M11, M12, M13, M14,
                M21, M22, M23, M24,
                M31, M32, M33, M34,
                translation.X, translation.Y, translation.Z, M44);
        }

        /// <summary>
        /// Разложение аффинной матрицы на масштаб, вращение и перенос.
        /// </summary>
        /// <param name="scale">Вектор масштабирования (при отражении отрицательна компонента X).</param>
        /// <param name="rotation">Кватернион вращения.</param>
        /// <param name="translation">Вектор переноса.</param>
        /// <returns><see langword="true"/>, если разложение выполнено (масштаб не нулевой); иначе <see langword="false"/>.</returns>
        public bool Decompose(out Vector3<TNumber> scale, out Quaternion3<TNumber> rotation, out Vector3<TNumber> translation)
        {
            translation = Translation;

            var m11 = double.CreateChecked(M11);
            var m12 = double.CreateChecked(M12);
            var m13 = double.CreateChecked(M13);
            var m21 = double.CreateChecked(M21);
            var m22 = double.CreateChecked(M22);
            var m23 = double.CreateChecked(M23);
            var m31 = double.CreateChecked(M31);
            var m32 = double.CreateChecked(M32);
            var m33 = double.CreateChecked(M33);

            var sx = Math.Sqrt((m11 * m11) + (m12 * m12) + (m13 * m13));
            var sy = Math.Sqrt((m21 * m21) + (m22 * m22) + (m23 * m23));
            var sz = Math.Sqrt((m31 * m31) + (m32 * m32) + (m33 * m33));

            // Отрицательный определитель подматрицы 3x3 означает отражение, которое относим на ось X.
            var det3x3 = (m11 * ((m22 * m33) - (m23 * m32))) -
                         (m12 * ((m21 * m33) - (m23 * m31))) +
                         (m13 * ((m21 * m32) - (m22 * m31)));
            if (det3x3 < 0.0)
            {
                sx = -sx;
            }

            scale = new Vector3<TNumber>(
                TNumber.CreateChecked(sx),
                TNumber.CreateChecked(sy),
                TNumber.CreateChecked(sz));

            if (Math.Abs(sx) <= XMathConstants.ZeroTolerance_D ||
                sy <= XMathConstants.ZeroTolerance_D ||
                sz <= XMathConstants.ZeroTolerance_D)
            {
                rotation = Quaternion3<TNumber>.Identity;
                return false;
            }

            var invSx = 1.0 / sx;
            var invSy = 1.0 / sy;
            var invSz = 1.0 / sz;

            var rotationMatrix = new Matrix3x3<double>(
                m11 * invSx, m12 * invSx, m13 * invSx,
                m21 * invSy, m22 * invSy, m23 * invSy,
                m31 * invSz, m32 * invSz, m33 * invSz);

            var rotD = Quaternion3<double>.FromRotationMatrix(in rotationMatrix);
            rotation = rotD.Cast<TNumber>();
            return true;
        }

        /// <summary>
        /// Трансформация точки с учетом переноса (w = 1) и перспективного деления (если w ≠ 1).
        /// </summary>
        /// <param name="point">Исходная точка.</param>
        /// <returns>Преобразованная точка.</returns>
        public Vector3<TNumber> TransformPoint(in Vector3<TNumber> point)
        {
            var x = double.CreateChecked(point.X);
            var y = double.CreateChecked(point.Y);
            var z = double.CreateChecked(point.Z);

            var rx = (x * double.CreateChecked(M11)) + (y * double.CreateChecked(M21)) + (z * double.CreateChecked(M31)) + double.CreateChecked(M41);
            var ry = (x * double.CreateChecked(M12)) + (y * double.CreateChecked(M22)) + (z * double.CreateChecked(M32)) + double.CreateChecked(M42);
            var rz = (x * double.CreateChecked(M13)) + (y * double.CreateChecked(M23)) + (z * double.CreateChecked(M33)) + double.CreateChecked(M43);
            var rw = (x * double.CreateChecked(M14)) + (y * double.CreateChecked(M24)) + (z * double.CreateChecked(M34)) + double.CreateChecked(M44);

            if (Math.Abs(rw - 1.0) > XMathConstants.ZeroTolerance_D && Math.Abs(rw) > XMathConstants.ZeroTolerance_D)
            {
                var invW = 1.0 / rw;
                rx *= invW;
                ry *= invW;
                rz *= invW;
            }

            return new Vector3<TNumber>(TNumber.CreateChecked(rx), TNumber.CreateChecked(ry), TNumber.CreateChecked(rz));
        }

        /// <summary>
        /// Трансформация вектора направления без учета переноса (w = 0).
        /// </summary>
        /// <param name="vector">Исходный вектор направления.</param>
        /// <returns>Преобразованный вектор.</returns>
        public Vector3<TNumber> TransformVector(in Vector3<TNumber> vector)
        {
            var x = double.CreateChecked(vector.X);
            var y = double.CreateChecked(vector.Y);
            var z = double.CreateChecked(vector.Z);

            var rx = (x * double.CreateChecked(M11)) + (y * double.CreateChecked(M21)) + (z * double.CreateChecked(M31));
            var ry = (x * double.CreateChecked(M12)) + (y * double.CreateChecked(M22)) + (z * double.CreateChecked(M32));
            var rz = (x * double.CreateChecked(M13)) + (y * double.CreateChecked(M23)) + (z * double.CreateChecked(M33));

            return new Vector3<TNumber>(TNumber.CreateChecked(rx), TNumber.CreateChecked(ry), TNumber.CreateChecked(rz));
        }

        /// <summary>
        /// Трансформация нормали обратной транспонированной матрицей (корректно при неравномерном масштабировании).
        /// </summary>
        /// <remarks>
        /// Для вырожденной матрицы нормаль преобразуется как обычный вектор направления.
        /// </remarks>
        /// <param name="normal">Исходная нормаль.</param>
        /// <returns>Преобразованная нормаль (не нормализованная).</returns>
        public Vector3<TNumber> TransformNormal(in Vector3<TNumber> normal)
        {
            if (!TryInvert(in this, out var inv))
            {
                return TransformVector(in normal);
            }

            var x = double.CreateChecked(normal.X);
            var y = double.CreateChecked(normal.Y);
            var z = double.CreateChecked(normal.Z);

            // v * (M^-1)^T: строки обратной матрицы используются как столбцы.
            var rx = (x * double.CreateChecked(inv.M11)) + (y * double.CreateChecked(inv.M12)) + (z * double.CreateChecked(inv.M13));
            var ry = (x * double.CreateChecked(inv.M21)) + (y * double.CreateChecked(inv.M22)) + (z * double.CreateChecked(inv.M23));
            var rz = (x * double.CreateChecked(inv.M31)) + (y * double.CreateChecked(inv.M32)) + (z * double.CreateChecked(inv.M33));

            return new Vector3<TNumber>(TNumber.CreateChecked(rx), TNumber.CreateChecked(ry), TNumber.CreateChecked(rz));
        }

        /// <summary>
        /// Трансформация четырехмерного вектора (v * M).
        /// </summary>
        /// <param name="vector">Исходный вектор.</param>
        /// <returns>Преобразованный вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector4<TNumber> Transform(in Vector4<TNumber> vector)
        {
            return vector.Transform(in this);
        }

        /// <summary>
        /// Аппроксимация равенства значений матриц.
        /// </summary>
        /// <param name="other">Сравниваемая матрица.</param>
        /// <param name="epsilon">Порог погрешности.</param>
        /// <returns>Статус приближенного равенства матриц.</returns>
        public bool Approximately(in Matrix4x4<TNumber> other, TNumber epsilon)
        {
            return TNumber.Abs(M11 - other.M11) <= epsilon && TNumber.Abs(M12 - other.M12) <= epsilon &&
                   TNumber.Abs(M13 - other.M13) <= epsilon && TNumber.Abs(M14 - other.M14) <= epsilon &&
                   TNumber.Abs(M21 - other.M21) <= epsilon && TNumber.Abs(M22 - other.M22) <= epsilon &&
                   TNumber.Abs(M23 - other.M23) <= epsilon && TNumber.Abs(M24 - other.M24) <= epsilon &&
                   TNumber.Abs(M31 - other.M31) <= epsilon && TNumber.Abs(M32 - other.M32) <= epsilon &&
                   TNumber.Abs(M33 - other.M33) <= epsilon && TNumber.Abs(M34 - other.M34) <= epsilon &&
                   TNumber.Abs(M41 - other.M41) <= epsilon && TNumber.Abs(M42 - other.M42) <= epsilon &&
                   TNumber.Abs(M43 - other.M43) <= epsilon && TNumber.Abs(M44 - other.M44) <= epsilon;
        }

        /// <summary>
        /// Аппроксимация равенства значений матриц с рабочим геометрическим эпсилоном (<c>Epsilon</c>).
        /// </summary>
        /// <param name="other">Сравниваемая матрица.</param>
        /// <returns>Статус приближенного равенства матриц.</returns>
        public bool ApproximatelyWithEpsilon(in Matrix4x4<TNumber> other)
        {
            return M11.ApproximatelyWithEpsilon(other.M11) && M12.ApproximatelyWithEpsilon(other.M12) &&
                   M13.ApproximatelyWithEpsilon(other.M13) && M14.ApproximatelyWithEpsilon(other.M14) &&
                   M21.ApproximatelyWithEpsilon(other.M21) && M22.ApproximatelyWithEpsilon(other.M22) &&
                   M23.ApproximatelyWithEpsilon(other.M23) && M24.ApproximatelyWithEpsilon(other.M24) &&
                   M31.ApproximatelyWithEpsilon(other.M31) && M32.ApproximatelyWithEpsilon(other.M32) &&
                   M33.ApproximatelyWithEpsilon(other.M33) && M34.ApproximatelyWithEpsilon(other.M34) &&
                   M41.ApproximatelyWithEpsilon(other.M41) && M42.ApproximatelyWithEpsilon(other.M42) &&
                   M43.ApproximatelyWithEpsilon(other.M43) && M44.ApproximatelyWithEpsilon(other.M44);
        }

        /// <summary>
        /// Копирование элементов матрицы в диапазон в порядке строк.
        /// </summary>
        /// <param name="destination">Целевой диапазон длиной не менее 16 элементов.</param>
        /// <exception cref="ArgumentException">Диапазон содержит менее 16 элементов.</exception>
        public void CopyTo(Span<TNumber> destination)
        {
            if (destination.Length < Count)
            {
                throw new ArgumentException($"The destination length <{destination.Length}> must be at least <{Count}>.", nameof(destination));
            }

            MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in M11), Count).CopyTo(destination);
        }

        /// <summary>
        /// Создание массива из 16 элементов матрицы.
        /// </summary>
        /// <returns>Массив элементов в порядке строк.</returns>
        public TNumber[] ToArray()
        {
            return
            [
                M11, M12, M13, M14,
                M21, M22, M23, M24,
                M31, M32, M33, M34,
                M41, M42, M43, M44
            ];
        }
        #endregion

        #region Convert methods
        /// <summary>
        /// Преобразование в матрицу другого числового типа.
        /// </summary>
        /// <typeparam name="TTarget">Целевой числовой тип.</typeparam>
        /// <returns>Матрица с элементами типа <typeparamref name="TTarget"/>.</returns>
        public Matrix4x4<TTarget> Cast<TTarget>() where TTarget : unmanaged, INumber<TTarget>
        {
            return new Matrix4x4<TTarget>(
                TTarget.CreateTruncating(M11), TTarget.CreateTruncating(M12), TTarget.CreateTruncating(M13), TTarget.CreateTruncating(M14),
                TTarget.CreateTruncating(M21), TTarget.CreateTruncating(M22), TTarget.CreateTruncating(M23), TTarget.CreateTruncating(M24),
                TTarget.CreateTruncating(M31), TTarget.CreateTruncating(M32), TTarget.CreateTruncating(M33), TTarget.CreateTruncating(M34),
                TTarget.CreateTruncating(M41), TTarget.CreateTruncating(M42), TTarget.CreateTruncating(M43), TTarget.CreateTruncating(M44));
        }

        /// <summary>
        /// Преобразование в стандартную матрицу <see cref="System.Numerics.Matrix4x4"/> (row-major, без транспонирования).
        /// </summary>
        /// <returns>Результат преобразования в матрицу <see cref="System.Numerics.Matrix4x4"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public System.Numerics.Matrix4x4 ToNumericsMatrix4x4()
        {
            if (typeof(TNumber) == typeof(float))
            {
                return Unsafe.As<Matrix4x4<TNumber>, System.Numerics.Matrix4x4>(ref Unsafe.AsRef(in this));
            }

            return new System.Numerics.Matrix4x4(
                float.CreateChecked(M11), float.CreateChecked(M12), float.CreateChecked(M13), float.CreateChecked(M14),
                float.CreateChecked(M21), float.CreateChecked(M22), float.CreateChecked(M23), float.CreateChecked(M24),
                float.CreateChecked(M31), float.CreateChecked(M32), float.CreateChecked(M33), float.CreateChecked(M34),
                float.CreateChecked(M41), float.CreateChecked(M42), float.CreateChecked(M43), float.CreateChecked(M44));
        }
        #endregion
    }
    /**@}*/
}
