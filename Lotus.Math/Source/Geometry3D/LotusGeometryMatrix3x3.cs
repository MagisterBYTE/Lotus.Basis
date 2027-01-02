using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Lotus.Maths
{
    /** \addtogroup MathGeometry3D
	*@{*/
    /// <summary>
    /// Трехмерная матрица размерностью 3x3.
    /// </summary>
    /// <remarks>
    /// Унифицированная неизменяемая реализация матрицы 3x3 на базе Generic Math (построчное хранение — row-major).
    /// Внутренние вычисления выполняются с повышенной точностью (<see cref="double"/>),
    /// а скалярные и матричные результаты возвращаются в типе <typeparamref name="TNumber"/>.
    /// Все угловые методы используют градусы.
    /// </remarks>
    /// <typeparam name="TNumber">Числовой тип элементов матрицы.</typeparam>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Matrix3x3<TNumber> :
        IEquatable<Matrix3x3<TNumber>>,
        ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Нулевая матрица 3x3.
        /// </summary>
        public static readonly Matrix3x3<TNumber> Zero = new(
            TNumber.Zero, TNumber.Zero, TNumber.Zero,
            TNumber.Zero, TNumber.Zero, TNumber.Zero,
            TNumber.Zero, TNumber.Zero, TNumber.Zero);

        /// <summary>
        /// Единичная матрица 3x3.
        /// </summary>
        public static readonly Matrix3x3<TNumber> Identity = new(
            TNumber.One, TNumber.Zero, TNumber.Zero,
            TNumber.Zero, TNumber.One, TNumber.Zero,
            TNumber.Zero, TNumber.Zero, TNumber.One);
        #endregion

        #region Static fields
        /// <summary>
        /// Формат отображения элементов матрицы по умолчанию.
        /// </summary>
        public const string DefaultFormat = "F2";
        #endregion

        #region Static methods
        /// <summary>
        /// Вычисление определителя матрицы 3x3 по девяти элементам.
        /// </summary>
        public static TNumber Determinant(
            TNumber m11, TNumber m12, TNumber m13,
            TNumber m21, TNumber m22, TNumber m23,
            TNumber m31, TNumber m32, TNumber m33)
        {
            var a1 = double.CreateChecked(m11);
            var a2 = double.CreateChecked(m12);
            var a3 = double.CreateChecked(m13);

            var b1 = double.CreateChecked(m21);
            var b2 = double.CreateChecked(m22);
            var b3 = double.CreateChecked(m23);

            var c1 = double.CreateChecked(m31);
            var c2 = double.CreateChecked(m32);
            var c3 = double.CreateChecked(m33);

            var det = (a1 * ((b2 * c3) - (b3 * c2))) -
                      (a2 * ((b1 * c3) - (b3 * c1))) +
                      (a3 * ((b1 * c2) - (b2 * c1)));

            return TNumber.CreateChecked(det);
        }

        /// <summary>
        /// Сложение двух матриц.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x3<TNumber> Add(in Matrix3x3<TNumber> left, in Matrix3x3<TNumber> right)
        {
            return new Matrix3x3<TNumber>(
                left.M11 + right.M11, left.M12 + right.M12, left.M13 + right.M13,
                left.M21 + right.M21, left.M22 + right.M22, left.M23 + right.M23,
                left.M31 + right.M31, left.M32 + right.M32, left.M33 + right.M33);
        }

        /// <summary>
        /// Разность двух матриц.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x3<TNumber> Subtract(in Matrix3x3<TNumber> left, in Matrix3x3<TNumber> right)
        {
            return new Matrix3x3<TNumber>(
                left.M11 - right.M11, left.M12 - right.M12, left.M13 - right.M13,
                left.M21 - right.M21, left.M22 - right.M22, left.M23 - right.M23,
                left.M31 - right.M31, left.M32 - right.M32, left.M33 - right.M33);
        }

        /// <summary>
        /// Умножение матрицы на скаляр.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x3<TNumber> Multiply(in Matrix3x3<TNumber> matrix, TNumber scalar)
        {
            return new Matrix3x3<TNumber>(
                matrix.M11 * scalar, matrix.M12 * scalar, matrix.M13 * scalar,
                matrix.M21 * scalar, matrix.M22 * scalar, matrix.M23 * scalar,
                matrix.M31 * scalar, matrix.M32 * scalar, matrix.M33 * scalar);
        }

        /// <summary>
        /// Произведение двух матриц.
        /// </summary>
        public static Matrix3x3<TNumber> Multiply(in Matrix3x3<TNumber> left, in Matrix3x3<TNumber> right)
        {
            var l11 = double.CreateChecked(left.M11);
            var l12 = double.CreateChecked(left.M12);
            var l13 = double.CreateChecked(left.M13);
            var l21 = double.CreateChecked(left.M21);
            var l22 = double.CreateChecked(left.M22);
            var l23 = double.CreateChecked(left.M23);
            var l31 = double.CreateChecked(left.M31);
            var l32 = double.CreateChecked(left.M32);
            var l33 = double.CreateChecked(left.M33);

            var r11 = double.CreateChecked(right.M11);
            var r12 = double.CreateChecked(right.M12);
            var r13 = double.CreateChecked(right.M13);
            var r21 = double.CreateChecked(right.M21);
            var r22 = double.CreateChecked(right.M22);
            var r23 = double.CreateChecked(right.M23);
            var r31 = double.CreateChecked(right.M31);
            var r32 = double.CreateChecked(right.M32);
            var r33 = double.CreateChecked(right.M33);

            return new Matrix3x3<TNumber>(
                TNumber.CreateChecked((l11 * r11) + (l12 * r21) + (l13 * r31)),
                TNumber.CreateChecked((l11 * r12) + (l12 * r22) + (l13 * r32)),
                TNumber.CreateChecked((l11 * r13) + (l12 * r23) + (l13 * r33)),

                TNumber.CreateChecked((l21 * r11) + (l22 * r21) + (l23 * r31)),
                TNumber.CreateChecked((l21 * r12) + (l22 * r22) + (l23 * r32)),
                TNumber.CreateChecked((l21 * r13) + (l22 * r23) + (l23 * r33)),

                TNumber.CreateChecked((l31 * r11) + (l32 * r21) + (l33 * r31)),
                TNumber.CreateChecked((l31 * r12) + (l32 * r22) + (l33 * r32)),
                TNumber.CreateChecked((l31 * r13) + (l32 * r23) + (l33 * r33)));
        }

        /// <summary>
        /// Деление матрицы на скаляр.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x3<TNumber> Divide(in Matrix3x3<TNumber> matrix, TNumber scalar)
        {
            return new Matrix3x3<TNumber>(
                matrix.M11 / scalar, matrix.M12 / scalar, matrix.M13 / scalar,
                matrix.M21 / scalar, matrix.M22 / scalar, matrix.M23 / scalar,
                matrix.M31 / scalar, matrix.M32 / scalar, matrix.M33 / scalar);
        }

        /// <summary>
        /// Возведение матрицы в целую неотрицательную степень.
        /// </summary>
        public static Matrix3x3<TNumber> Exponent(in Matrix3x3<TNumber> value, int exponent)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(exponent);

            if (exponent == 0)
            {
                return Identity;
            }

            if (exponent == 1)
            {
                return value;
            }

            var result = Identity;
            var temp = value;

            while (exponent > 0)
            {
                if ((exponent & 1) != 0)
                {
                    result *= temp;
                }

                exponent >>= 1;
                if (exponent > 0)
                {
                    temp *= temp;
                }
            }

            return result;
        }

        /// <summary>
        /// Покомпонентное отрицание матрицы.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x3<TNumber> Negate(in Matrix3x3<TNumber> value)
        {
            return new Matrix3x3<TNumber>(
                -value.M11, -value.M12, -value.M13,
                -value.M21, -value.M22, -value.M23,
                -value.M31, -value.M32, -value.M33);
        }

        /// <summary>
        /// Линейная интерполяция между двумя матрицами.
        /// </summary>
        public static Matrix3x3<TNumber> Lerp(in Matrix3x3<TNumber> start, in Matrix3x3<TNumber> end, TNumber amount)
        {
            var t = double.CreateChecked(amount);

            static TNumber LerpElem(TNumber a, TNumber b, double weight)
            {
                var da = double.CreateChecked(a);
                var db = double.CreateChecked(b);
                return TNumber.CreateChecked(da + ((db - da) * weight));
            }

            return new Matrix3x3<TNumber>(
                LerpElem(start.M11, end.M11, t), LerpElem(start.M12, end.M12, t), LerpElem(start.M13, end.M13, t),
                LerpElem(start.M21, end.M21, t), LerpElem(start.M22, end.M22, t), LerpElem(start.M23, end.M23, t),
                LerpElem(start.M31, end.M31, t), LerpElem(start.M32, end.M32, t), LerpElem(start.M33, end.M33, t));
        }

        /// <summary>
        /// Кубическая интерполяция (SmoothStep) между двумя матрицами.
        /// </summary>
        public static Matrix3x3<TNumber> SmoothStep(in Matrix3x3<TNumber> start, in Matrix3x3<TNumber> end, TNumber amount)
        {
            var t = Math.Clamp(double.CreateChecked(amount), 0.0, 1.0);
            var smooth = t * t * (3.0 - (2.0 * t));
            return Lerp(in start, in end, TNumber.CreateChecked(smooth));
        }

        /// <summary>
        /// Транспонирование матрицы.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x3<TNumber> Transpose(in Matrix3x3<TNumber> value)
        {
            return new Matrix3x3<TNumber>(
                value.M11, value.M21, value.M31,
                value.M12, value.M22, value.M32,
                value.M13, value.M23, value.M33);
        }

        /// <summary>
        /// Вычисление обратной матрицы.
        /// </summary>
        /// <returns>Обратная матрица или <see cref="Zero"/>, если матрица вырождена.</returns>
        public static Matrix3x3<TNumber> Invert(in Matrix3x3<TNumber> value)
        {
            var m11 = double.CreateChecked(value.M11);
            var m12 = double.CreateChecked(value.M12);
            var m13 = double.CreateChecked(value.M13);
            var m21 = double.CreateChecked(value.M21);
            var m22 = double.CreateChecked(value.M22);
            var m23 = double.CreateChecked(value.M23);
            var m31 = double.CreateChecked(value.M31);
            var m32 = double.CreateChecked(value.M32);
            var m33 = double.CreateChecked(value.M33);

            var d11 = (m22 * m33) - (m23 * m32);
            var d12 = (m21 * m33) - (m23 * m31);
            var d13 = (m21 * m32) - (m22 * m31);

            var det = (m11 * d11) - (m12 * d12) + (m13 * d13);
            if (Math.Abs(det) <= XMathConstants.ZeroTolerance_D)
            {
                return Zero;
            }

            var invDet = 1.0 / det;

            var d21 = (m12 * m33) - (m13 * m32);
            var d22 = (m11 * m33) - (m13 * m31);
            var d23 = (m11 * m32) - (m12 * m31);

            var d31 = (m12 * m23) - (m13 * m22);
            var d32 = (m11 * m23) - (m13 * m21);
            var d33 = (m11 * m22) - (m12 * m21);

            return new Matrix3x3<TNumber>(
                TNumber.CreateChecked(+d11 * invDet),
                TNumber.CreateChecked(-d21 * invDet),
                TNumber.CreateChecked(+d31 * invDet),

                TNumber.CreateChecked(-d12 * invDet),
                TNumber.CreateChecked(+d22 * invDet),
                TNumber.CreateChecked(-d32 * invDet),

                TNumber.CreateChecked(+d13 * invDet),
                TNumber.CreateChecked(-d23 * invDet),
                TNumber.CreateChecked(+d33 * invDet));
        }

        /// <summary>
        /// Ортогонализация строк матрицы методом Грама — Шмидта.
        /// </summary>
        public static Matrix3x3<TNumber> Orthogonalize(in Matrix3x3<TNumber> value)
        {
            var r1 = value.Row1;
            var r2 = value.Row2;
            var r3 = value.Row3;

            var r1DotR1 = double.CreateChecked(Vector3<TNumber>.Dot(in r1, in r1));
            if (r1DotR1 > XMathConstants.ZeroToleranceSqr_D)
            {
                var scale12 = TNumber.CreateChecked(double.CreateChecked(Vector3<TNumber>.Dot(in r1, in r2)) / r1DotR1);
                r2 -= scale12 * r1;

                var scale13 = TNumber.CreateChecked(double.CreateChecked(Vector3<TNumber>.Dot(in r1, in r3)) / r1DotR1);
                r3 -= scale13 * r1;
            }

            var r2DotR2 = double.CreateChecked(Vector3<TNumber>.Dot(in r2, in r2));
            if (r2DotR2 > XMathConstants.ZeroToleranceSqr_D)
            {
                var scale23 = TNumber.CreateChecked(double.CreateChecked(Vector3<TNumber>.Dot(in r2, in r3)) / r2DotR2);
                r3 -= scale23 * r2;
            }

            return FromRows(in r1, in r2, in r3);
        }

        /// <summary>
        /// Ортонормализация строк матрицы методом Грама — Шмидта.
        /// </summary>
        public static Matrix3x3<TNumber> Orthonormalize(in Matrix3x3<TNumber> value)
        {
            var r1 = value.Row1.Normalized;

            var r2 = value.Row2 - (Vector3<TNumber>.Dot(in r1, value.Row2) * r1);
            r2 = r2.Normalized;

            var r3 = value.Row3 - (Vector3<TNumber>.Dot(in r1, value.Row3) * r1);
            r3 -= Vector3<TNumber>.Dot(in r2, in r3) * r2;
            r3 = r3.Normalized;

            return FromRows(in r1, in r2, in r3);
        }

        /// <summary>
        /// Приведение матрицы к верхнетреугольному виду.
        /// </summary>
        public static Matrix3x3<TNumber> UpperTriangularForm(in Matrix3x3<TNumber> value)
        {
            var m = new double[3, 3]
            {
                { double.CreateChecked(value.M11), double.CreateChecked(value.M12), double.CreateChecked(value.M13) },
                { double.CreateChecked(value.M21), double.CreateChecked(value.M22), double.CreateChecked(value.M23) },
                { double.CreateChecked(value.M31), double.CreateChecked(value.M32), double.CreateChecked(value.M33) }
            };

            var lead = 0;
            const int rowCount = 3;
            const int colCount = 3;

            for (var r = 0; r < rowCount; ++r)
            {
                if (lead >= colCount)
                {
                    break;
                }

                var i = r;
                while (Math.Abs(m[i, lead]) <= XMathConstants.ZeroTolerance_D)
                {
                    i++;
                    if (i == rowCount)
                    {
                        i = r;
                        lead++;
                        if (lead == colCount)
                        {
                            return FromArray2D(m);
                        }
                    }
                }

                if (i != r)
                {
                    SwapRows(m, i, r);
                }

                var invLead = 1.0 / m[r, lead];
                for (var j = r + 1; j < rowCount; ++j)
                {
                    var factor = m[j, lead] * invLead;
                    m[j, 0] -= m[r, 0] * factor;
                    m[j, 1] -= m[r, 1] * factor;
                    m[j, 2] -= m[r, 2] * factor;
                }

                lead++;
            }

            return FromArray2D(m);
        }

        /// <summary>
        /// Приведение матрицы к нижнетреугольному виду.
        /// </summary>
        public static Matrix3x3<TNumber> LowerTriangularForm(in Matrix3x3<TNumber> value)
        {
            var transposed = Transpose(in value);
            var upper = UpperTriangularForm(in transposed);
            return Transpose(in upper);
        }

        /// <summary>
        /// Приведение матрицы к ступенчатому виду (Row Echelon Form).
        /// </summary>
        public static Matrix3x3<TNumber> RowEchelonForm(in Matrix3x3<TNumber> value)
        {
            var m = new double[3, 3]
            {
                { double.CreateChecked(value.M11), double.CreateChecked(value.M12), double.CreateChecked(value.M13) },
                { double.CreateChecked(value.M21), double.CreateChecked(value.M22), double.CreateChecked(value.M23) },
                { double.CreateChecked(value.M31), double.CreateChecked(value.M32), double.CreateChecked(value.M33) }
            };

            var lead = 0;
            const int rowCount = 3;
            const int colCount = 3;

            for (var r = 0; r < rowCount; ++r)
            {
                if (lead >= colCount)
                {
                    break;
                }

                var i = r;
                while (Math.Abs(m[i, lead]) <= XMathConstants.ZeroTolerance_D)
                {
                    i++;
                    if (i == rowCount)
                    {
                        i = r;
                        lead++;
                        if (lead == colCount)
                        {
                            return FromArray2D(m);
                        }
                    }
                }

                if (i != r)
                {
                    SwapRows(m, i, r);
                }

                var invLead = 1.0 / m[r, lead];
                m[r, 0] *= invLead;
                m[r, 1] *= invLead;
                m[r, 2] *= invLead;

                for (var j = 0; j < rowCount; ++j)
                {
                    if (j != r)
                    {
                        var factor = m[j, lead];
                        m[j, 0] -= m[r, 0] * factor;
                        m[j, 1] -= m[r, 1] * factor;
                        m[j, 2] -= m[r, 2] * factor;
                    }
                }

                lead++;
            }

            return FromArray2D(m);
        }

        /// <summary>
        /// Создание матрицы сферического билборда (левосторонняя система координат).
        /// </summary>
        public static Matrix3x3<TNumber> BillboardLH(
            in Vector3<TNumber> objectPosition,
            in Vector3<TNumber> cameraPosition,
            in Vector3<TNumber> cameraUpVector,
            in Vector3<TNumber> cameraForwardVector)
        {
            var difference = cameraPosition - objectPosition;
            var lengthSq = double.CreateChecked(difference.SqrLength);

            difference = lengthSq <= XMathConstants.ZeroToleranceSqr_D
                ? -cameraForwardVector
                : difference.Normalized;

            var crossed = Vector3<TNumber>.Cross(in cameraUpVector, in difference).Normalized;
            var final = Vector3<TNumber>.Cross(in difference, in crossed);

            return FromRows(in crossed, in final, in difference);
        }

        /// <summary>
        /// Создание матрицы сферического билборда (правосторонняя система координат).
        /// </summary>
        public static Matrix3x3<TNumber> BillboardRH(
            in Vector3<TNumber> objectPosition,
            in Vector3<TNumber> cameraPosition,
            in Vector3<TNumber> cameraUpVector,
            in Vector3<TNumber> cameraForwardVector)
        {
            var difference = objectPosition - cameraPosition;
            var lengthSq = double.CreateChecked(difference.SqrLength);

            difference = lengthSq <= XMathConstants.ZeroToleranceSqr_D
                ? -cameraForwardVector
                : difference.Normalized;

            var crossed = Vector3<TNumber>.Cross(in cameraUpVector, in difference).Normalized;
            var final = Vector3<TNumber>.Cross(in difference, in crossed);

            return FromRows(in crossed, in final, in difference);
        }

        /// <summary>
        /// Создание матрицы ориентации камеры LookAt (левосторонняя система координат).
        /// </summary>
        public static Matrix3x3<TNumber> LookAtLH(in Vector3<TNumber> eye, in Vector3<TNumber> target, in Vector3<TNumber> up)
        {
            var zaxis = (target - eye).Normalized;
            var xaxis = Vector3<TNumber>.Cross(in up, in zaxis).Normalized;
            var yaxis = Vector3<TNumber>.Cross(in zaxis, in xaxis);

            return new Matrix3x3<TNumber>(
                xaxis.X, yaxis.X, zaxis.X,
                xaxis.Y, yaxis.Y, zaxis.Y,
                xaxis.Z, yaxis.Z, zaxis.Z);
        }

        /// <summary>
        /// Создание матрицы ориентации камеры LookAt (правосторонняя система координат).
        /// </summary>
        public static Matrix3x3<TNumber> LookAtRH(in Vector3<TNumber> eye, in Vector3<TNumber> target, in Vector3<TNumber> up)
        {
            var zaxis = (eye - target).Normalized;
            var xaxis = Vector3<TNumber>.Cross(in up, in zaxis).Normalized;
            var yaxis = Vector3<TNumber>.Cross(in zaxis, in xaxis);

            return new Matrix3x3<TNumber>(
                xaxis.X, yaxis.X, zaxis.X,
                xaxis.Y, yaxis.Y, zaxis.Y,
                xaxis.Z, yaxis.Z, zaxis.Z);
        }

        /// <summary>
        /// Создание матрицы масштабирования по трем осям.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x3<TNumber> Scaling(in Vector3<TNumber> scale)
        {
            return Scaling(scale.X, scale.Y, scale.Z);
        }

        /// <summary>
        /// Создание матрицы масштабирования по трем осям.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x3<TNumber> Scaling(TNumber x, TNumber y, TNumber z)
        {
            return new Matrix3x3<TNumber>(
                x, TNumber.Zero, TNumber.Zero,
                TNumber.Zero, y, TNumber.Zero,
                TNumber.Zero, TNumber.Zero, z);
        }

        /// <summary>
        /// Создание матрицы равномерного масштабирования.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x3<TNumber> Scaling(TNumber scale)
        {
            return Scaling(scale, scale, scale);
        }

        /// <summary>
        /// Создание матрицы вращения вокруг оси X (угол в градусах, row-major v * M).
        /// </summary>
        public static Matrix3x3<TNumber> RotationX(TNumber angle)
        {
            var rad = double.CreateChecked(angle) * XMathConstants.DegreeToRadian_D;
            var cos = TNumber.CreateChecked(Math.Cos(rad));
            var sin = TNumber.CreateChecked(Math.Sin(rad));

            return new Matrix3x3<TNumber>(
                TNumber.One, TNumber.Zero, TNumber.Zero,
                TNumber.Zero, cos, sin,
                TNumber.Zero, -sin, cos);
        }

        /// <summary>
        /// Создание матрицы вращения вокруг оси Y (угол в градусах, row-major v * M).
        /// </summary>
        public static Matrix3x3<TNumber> RotationY(TNumber angle)
        {
            var rad = double.CreateChecked(angle) * XMathConstants.DegreeToRadian_D;
            var cos = TNumber.CreateChecked(Math.Cos(rad));
            var sin = TNumber.CreateChecked(Math.Sin(rad));

            return new Matrix3x3<TNumber>(
                cos, TNumber.Zero, -sin,
                TNumber.Zero, TNumber.One, TNumber.Zero,
                sin, TNumber.Zero, cos);
        }

        /// <summary>
        /// Создание матрицы вращения вокруг оси Z (угол в градусах, row-major v * M).
        /// </summary>
        public static Matrix3x3<TNumber> RotationZ(TNumber angle)
        {
            var rad = double.CreateChecked(angle) * XMathConstants.DegreeToRadian_D;
            var cos = TNumber.CreateChecked(Math.Cos(rad));
            var sin = TNumber.CreateChecked(Math.Sin(rad));

            return new Matrix3x3<TNumber>(
                cos, sin, TNumber.Zero,
                -sin, cos, TNumber.Zero,
                TNumber.Zero, TNumber.Zero, TNumber.One);
        }

        /// <summary>
        /// Создание матрицы вращения вокруг произвольной оси (угол в градусах, согласовано с <see cref="Quaternion3{TNumber}"/> и v * M).
        /// </summary>
        public static Matrix3x3<TNumber> RotationAxis(in Vector3<TNumber> axis, TNumber angle)
        {
            var ax = double.CreateChecked(axis.X);
            var ay = double.CreateChecked(axis.Y);
            var az = double.CreateChecked(axis.Z);

            var lenSqr = (ax * ax) + (ay * ay) + (az * az);
            if (lenSqr <= XMathConstants.ZeroToleranceSqr_D)
            {
                return Identity;
            }

            var invLen = 1.0 / Math.Sqrt(lenSqr);
            var x = ax * invLen;
            var y = ay * invLen;
            var z = az * invLen;

            var rad = double.CreateChecked(angle) * XMathConstants.DegreeToRadian_D;
            var cos = Math.Cos(rad);
            var sin = Math.Sin(rad);
            var oneMinusCos = 1.0 - cos;

            var xx = x * x;
            var yy = y * y;
            var zz = z * z;
            var xy = x * y;
            var xz = x * z;
            var yz = y * z;

            return new Matrix3x3<TNumber>(
                TNumber.CreateChecked(xx + (cos * (1.0 - xx))),
                TNumber.CreateChecked((xy * oneMinusCos) + (sin * z)),
                TNumber.CreateChecked((xz * oneMinusCos) - (sin * y)),

                TNumber.CreateChecked((xy * oneMinusCos) - (sin * z)),
                TNumber.CreateChecked(yy + (cos * (1.0 - yy))),
                TNumber.CreateChecked((yz * oneMinusCos) + (sin * x)),

                TNumber.CreateChecked((xz * oneMinusCos) + (sin * y)),
                TNumber.CreateChecked((yz * oneMinusCos) - (sin * x)),
                TNumber.CreateChecked(zz + (cos * (1.0 - zz))));
        }

        /// <summary>
        /// Создание матрицы вращения из кватерниона.
        /// </summary>
        public static Matrix3x3<TNumber> RotationQuaternion(in Quaternion3<TNumber> rotation)
        {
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

            return new Matrix3x3<TNumber>(
                TNumber.CreateChecked(1.0 - (2.0 * (yy + zz))),
                TNumber.CreateChecked(2.0 * (xy + zw)),
                TNumber.CreateChecked(2.0 * (zx - yw)),

                TNumber.CreateChecked(2.0 * (xy - zw)),
                TNumber.CreateChecked(1.0 - (2.0 * (zz + xx))),
                TNumber.CreateChecked(2.0 * (yz + xw)),

                TNumber.CreateChecked(2.0 * (zx + yw)),
                TNumber.CreateChecked(2.0 * (yz - xw)),
                TNumber.CreateChecked(1.0 - (2.0 * (yy + xx))));
        }

        /// <summary>
        /// Создание матрицы вращения по углам Эйлера (Yaw, Pitch, Roll в градусах).
        /// </summary>
        public static Matrix3x3<TNumber> RotationYawPitchRoll(TNumber yaw, TNumber pitch, TNumber roll)
        {
            var quaternion = Quaternion3<TNumber>.FromYawPitchRoll(yaw, pitch, roll);
            return RotationQuaternion(in quaternion);
        }

        /// <summary>
        /// Создание матрицы из трех векторов-строк.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x3<TNumber> FromRows(in Vector3<TNumber> row1, in Vector3<TNumber> row2, in Vector3<TNumber> row3)
        {
            return new Matrix3x3<TNumber>(
                row1.X, row1.Y, row1.Z,
                row2.X, row2.Y, row2.Z,
                row3.X, row3.Y, row3.Z);
        }

        /// <summary>
        /// Создание матрицы из трех векторов-столбцов.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x3<TNumber> FromColumns(in Vector3<TNumber> column1, in Vector3<TNumber> column2, in Vector3<TNumber> column3)
        {
            return new Matrix3x3<TNumber>(
                column1.X, column2.X, column3.X,
                column1.Y, column2.Y, column3.Y,
                column1.Z, column2.Z, column3.Z);
        }

        private static void SwapRows(double[,] m, int rowA, int rowB)
        {
            for (var c = 0; c < 3; c++)
            {
                (m[rowA, c], m[rowB, c]) = (m[rowB, c], m[rowA, c]);
            }
        }

        private static Matrix3x3<TNumber> FromArray2D(double[,] m)
        {
            return new Matrix3x3<TNumber>(
                TNumber.CreateChecked(m[0, 0]), TNumber.CreateChecked(m[0, 1]), TNumber.CreateChecked(m[0, 2]),
                TNumber.CreateChecked(m[1, 0]), TNumber.CreateChecked(m[1, 1]), TNumber.CreateChecked(m[1, 2]),
                TNumber.CreateChecked(m[2, 0]), TNumber.CreateChecked(m[2, 1]), TNumber.CreateChecked(m[2, 2]));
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
        #endregion

        #region Properties
        /// <summary>
        /// Первая строка матрицы (M11, M12, M13).
        /// </summary>
        public Vector3<TNumber> Row1
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(M11, M12, M13);
        }

        /// <summary>
        /// Вторая строка матрицы (M21, M22, M23).
        /// </summary>
        public Vector3<TNumber> Row2
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(M21, M22, M23);
        }

        /// <summary>
        /// Третья строка матрицы (M31, M32, M33).
        /// </summary>
        public Vector3<TNumber> Row3
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(M31, M32, M33);
        }

        /// <summary>
        /// Первый столбец матрицы (M11, M21, M31).
        /// </summary>
        public Vector3<TNumber> Column1
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(M11, M21, M31);
        }

        /// <summary>
        /// Второй столбец матрицы (M12, M22, M32).
        /// </summary>
        public Vector3<TNumber> Column2
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(M12, M22, M32);
        }

        /// <summary>
        /// Третий столбец матрицы (M13, M23, M33).
        /// </summary>
        public Vector3<TNumber> Column3
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(M13, M23, M33);
        }

        /// <summary>
        /// Диагональный вектор масштаба матрицы (M11, M22, M33).
        /// </summary>
        public Vector3<TNumber> ScaleVector
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(M11, M22, M33);
        }

        /// <summary>
        /// След матрицы (сумма диагональных элементов M11 + M22 + M33).
        /// </summary>
        public TNumber Trace
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => M11 + M22 + M33;
        }

        /// <summary>
        /// Определитель матрицы.
        /// </summary>
        public TNumber DeterminantValue
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Determinant(M11, M12, M13, M21, M22, M23, M31, M32, M33);
        }

        /// <summary>
        /// Транспонированная матрица.
        /// </summary>
        public Matrix3x3<TNumber> Transposed
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Transpose(in this);
        }

        /// <summary>
        /// Обратная матрица (или <see cref="Zero"/>, если матрица вырождена).
        /// </summary>
        public Matrix3x3<TNumber> Inverted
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
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует все элементы матрицы указанным значением.
        /// </summary>
        public Matrix3x3(TNumber value)
        {
            M11 = M12 = M13 =
            M21 = M22 = M23 =
            M31 = M32 = M33 = value;
        }

        /// <summary>
        /// Конструктор инициализирует матрицу указанными элементами.
        /// </summary>
        public Matrix3x3(
            TNumber m11, TNumber m12, TNumber m13,
            TNumber m21, TNumber m22, TNumber m23,
            TNumber m31, TNumber m32, TNumber m33)
        {
            M11 = m11; M12 = m12; M13 = m13;
            M21 = m21; M22 = m22; M23 = m23;
            M31 = m31; M32 = m32; M33 = m33;
        }

        /// <summary>
        /// Конструктор инициализирует матрицу из диапазона девяти элементов.
        /// </summary>
        public Matrix3x3(ReadOnlySpan<TNumber> values)
        {
            if (values.Length < 9)
            {
                throw new ArgumentException("Массив или диапазон для инициализации Matrix3x3 должен содержать не менее 9 элементов.", nameof(values));
            }

            M11 = values[0]; M12 = values[1]; M13 = values[2];
            M21 = values[3]; M22 = values[4]; M23 = values[5];
            M31 = values[6]; M32 = values[7]; M33 = values[8];
        }
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет, равен ли текущий объект другому объекту того же типа.
        /// </summary>
        public override bool Equals([NotNullWhen(true)] object? obj)
        {
            return obj is Matrix3x3<TNumber> matrix && Equals(matrix);
        }

        /// <summary>
        /// Проверка строгого равенства матриц по значению.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Matrix3x3<TNumber> other)
        {
            return M11 == other.M11 && M12 == other.M12 && M13 == other.M13 &&
                   M21 == other.M21 && M22 == other.M22 && M23 == other.M23 &&
                   M31 == other.M31 && M32 == other.M32 && M33 == other.M33;
        }

        /// <summary>
        /// Получение хеш-кода матрицы.
        /// </summary>
        public override int GetHashCode()
        {
            var hash = new HashCode();
            hash.Add(M11); hash.Add(M12); hash.Add(M13);
            hash.Add(M21); hash.Add(M22); hash.Add(M23);
            hash.Add(M31); hash.Add(M32); hash.Add(M33);
            return hash.ToHashCode();
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        public override string ToString()
        {
            return ToString(DefaultFormat, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанием формата элементов.
        /// </summary>
        public string ToString(string? format)
        {
            return ToString(format, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с учетом формата и провайдера культуры.
        /// </summary>
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            var fmt = string.IsNullOrEmpty(format) ? DefaultFormat : format;
            return string.Create(formatProvider,
                $"[M11:{M11.ToString(fmt, formatProvider)} M12:{M12.ToString(fmt, formatProvider)} M13:{M13.ToString(fmt, formatProvider)}] " +
                $"[M21:{M21.ToString(fmt, formatProvider)} M22:{M22.ToString(fmt, formatProvider)} M23:{M23.ToString(fmt, formatProvider)}] " +
                $"[M31:{M31.ToString(fmt, formatProvider)} M32:{M32.ToString(fmt, formatProvider)} M33:{M33.ToString(fmt, formatProvider)}]");
        }

        /// <summary>
        /// Попытка форматирования матрицы в буфер символов.
        /// </summary>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            var fmt = format.IsEmpty ? DefaultFormat : format.ToString();
            return destination.TryWrite(provider,
                $"[M11:{M11.ToString(fmt, provider)} M12:{M12.ToString(fmt, provider)} M13:{M13.ToString(fmt, provider)}] " +
                $"[M21:{M21.ToString(fmt, provider)} M22:{M22.ToString(fmt, provider)} M23:{M23.ToString(fmt, provider)}] " +
                $"[M31:{M31.ToString(fmt, provider)} M32:{M32.ToString(fmt, provider)} M33:{M33.ToString(fmt, provider)}]",
                out charsWritten);
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сложение матриц.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x3<TNumber> operator +(Matrix3x3<TNumber> left, Matrix3x3<TNumber> right)
        {
            return Add(in left, in right);
        }

        /// <summary>
        /// Унарный плюс.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x3<TNumber> operator +(Matrix3x3<TNumber> value)
        {
            return value;
        }

        /// <summary>
        /// Вычитание матриц.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x3<TNumber> operator -(Matrix3x3<TNumber> left, Matrix3x3<TNumber> right)
        {
            return Subtract(in left, in right);
        }

        /// <summary>
        /// Покомпонентное отрицание матрицы.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x3<TNumber> operator -(Matrix3x3<TNumber> value)
        {
            return Negate(in value);
        }

        /// <summary>
        /// Умножение скаляра на матрицу.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x3<TNumber> operator *(TNumber left, Matrix3x3<TNumber> right)
        {
            return Multiply(in right, left);
        }

        /// <summary>
        /// Умножение матрицы на скаляр.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x3<TNumber> operator *(Matrix3x3<TNumber> left, TNumber right)
        {
            return Multiply(in left, right);
        }

        /// <summary>
        /// Произведение двух матриц.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x3<TNumber> operator *(Matrix3x3<TNumber> left, Matrix3x3<TNumber> right)
        {
            return Multiply(in left, in right);
        }

        /// <summary>
        /// Деление матрицы на скаляр.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix3x3<TNumber> operator /(Matrix3x3<TNumber> left, TNumber right)
        {
            return Divide(in left, right);
        }

        /// <summary>
        /// Сравнение матриц на равенство.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Matrix3x3<TNumber> left, Matrix3x3<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение матриц на неравенство.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Matrix3x3<TNumber> left, Matrix3x3<TNumber> right)
        {
            return !left.Equals(right);
        }
        #endregion

        #region Indexer
        /// <summary>
        /// Доступ к элементу матрицы по линейному индексу [0..8].
        /// </summary>
        public TNumber this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => index switch
            {
                0 => M11,
                1 => M12,
                2 => M13,
                3 => M21,
                4 => M22,
                5 => M23,
                6 => M31,
                7 => M32,
                8 => M33,
                _ => throw new ArgumentOutOfRangeException(nameof(index), "Индекс элемента Matrix3x3 должен быть в диапазоне [0..8].")
            };
        }

        /// <summary>
        /// Доступ к элементу матрицы по индексу строки [0..2] и столбца [0..2].
        /// </summary>
        public TNumber this[int row, int column]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                if ((uint)row >= 3 || (uint)column >= 3)
                {
                    throw new ArgumentOutOfRangeException(nameof(row), "Индексы строки и столбца Matrix3x3 должны быть в диапазоне [0..2].");
                }
                return this[(row * 3) + column];
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Вычисление определителя матрицы.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber Determinant()
        {
            return Determinant(M11, M12, M13, M21, M22, M23, M31, M32, M33);
        }

        /// <summary>
        /// Возвращает матрицу с измененной строкой.
        /// </summary>
        public Matrix3x3<TNumber> WithRow(int row, in Vector3<TNumber> value)
        {
            return row switch
            {
                0 => new Matrix3x3<TNumber>(value.X, value.Y, value.Z, M21, M22, M23, M31, M32, M33),
                1 => new Matrix3x3<TNumber>(M11, M12, M13, value.X, value.Y, value.Z, M31, M32, M33),
                2 => new Matrix3x3<TNumber>(M11, M12, M13, M21, M22, M23, value.X, value.Y, value.Z),
                _ => throw new ArgumentOutOfRangeException(nameof(row), "Индекс строки Matrix3x3 должен быть в диапазоне [0..2].")
            };
        }

        /// <summary>
        /// Возвращает матрицу с измененным столбцом.
        /// </summary>
        public Matrix3x3<TNumber> WithColumn(int column, in Vector3<TNumber> value)
        {
            return column switch
            {
                0 => new Matrix3x3<TNumber>(value.X, M12, M13, value.Y, M22, M23, value.Z, M32, M33),
                1 => new Matrix3x3<TNumber>(M11, value.X, M13, M21, value.Y, M23, M31, value.Z, M33),
                2 => new Matrix3x3<TNumber>(M11, M12, value.X, M21, M22, value.Y, M31, M32, value.Z),
                _ => throw new ArgumentOutOfRangeException(nameof(column), "Индекс столбца Matrix3x3 должен быть в диапазоне [0..2].")
            };
        }

        /// <summary>
        /// Возвращает матрицу с переставленными строками.
        /// </summary>
        public Matrix3x3<TNumber> ExchangeRows(int firstRow, int secondRow)
        {
            if ((uint)firstRow >= 3 || (uint)secondRow >= 3)
            {
                throw new ArgumentOutOfRangeException(nameof(firstRow), "Индексы строк Matrix3x3 должны быть в диапазоне [0..2].");
            }

            if (firstRow == secondRow)
            {
                return this;
            }

            var r0 = Row1;
            var r1 = Row2;
            var r2 = Row3;

            var rows = new[] { r0, r1, r2 };
            (rows[firstRow], rows[secondRow]) = (rows[secondRow], rows[firstRow]);

            return FromRows(in rows[0], in rows[1], in rows[2]);
        }

        /// <summary>
        /// Возвращает матрицу с переставленными столбцами.
        /// </summary>
        public Matrix3x3<TNumber> ExchangeColumns(int firstColumn, int secondColumn)
        {
            if ((uint)firstColumn >= 3 || (uint)secondColumn >= 3)
            {
                throw new ArgumentOutOfRangeException(nameof(firstColumn), "Индексы столбцов Matrix3x3 должны быть в диапазоне [0..2].");
            }

            if (firstColumn == secondColumn)
            {
                return this;
            }

            var cols = new[] { Column1, Column2, Column3 };
            (cols[firstColumn], cols[secondColumn]) = (cols[secondColumn], cols[firstColumn]);

            return FromColumns(in cols[0], in cols[1], in cols[2]);
        }

        /// <summary>
        /// QR-разложение матрицы на ортонормированную матрицу Q и верхнетреугольную матрицу R.
        /// </summary>
        public void DecomposeQR(out Matrix3x3<TNumber> q, out Matrix3x3<TNumber> r)
        {
            var transposed = Transpose(in this);
            var ortho = Orthonormalize(in transposed);
            q = Transpose(in ortho);

            r = new Matrix3x3<TNumber>(
                Vector3<TNumber>.Dot(q.Column1, Column1),
                Vector3<TNumber>.Dot(q.Column1, Column2),
                Vector3<TNumber>.Dot(q.Column1, Column3),

                TNumber.Zero,
                Vector3<TNumber>.Dot(q.Column2, Column2),
                Vector3<TNumber>.Dot(q.Column2, Column3),

                TNumber.Zero,
                TNumber.Zero,
                Vector3<TNumber>.Dot(q.Column3, Column3));
        }

        /// <summary>
        /// LQ-разложение матрицы на нижнетреугольную матрицу L и ортонормированную матрицу Q.
        /// </summary>
        public void DecomposeLQ(out Matrix3x3<TNumber> l, out Matrix3x3<TNumber> q)
        {
            q = Orthonormalize(in this);

            l = new Matrix3x3<TNumber>(
                Vector3<TNumber>.Dot(q.Row1, Row1),
                TNumber.Zero,
                TNumber.Zero,

                Vector3<TNumber>.Dot(q.Row1, Row2),
                Vector3<TNumber>.Dot(q.Row2, Row2),
                TNumber.Zero,

                Vector3<TNumber>.Dot(q.Row1, Row3),
                Vector3<TNumber>.Dot(q.Row2, Row3),
                Vector3<TNumber>.Dot(q.Row3, Row3));
        }

        /// <summary>
        /// Разложение матрицы на масштаб и кватернион вращения.
        /// </summary>
        public bool Decompose(out Vector3<TNumber> scale, out Quaternion3<TNumber> rotation)
        {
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

            scale = new Vector3<TNumber>(
                TNumber.CreateChecked(sx),
                TNumber.CreateChecked(sy),
                TNumber.CreateChecked(sz));

            if (sx <= XMathConstants.ZeroTolerance_D ||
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
        /// Разложение матрицы равномерного масштабирования на масштаб и кватернион вращения.
        /// </summary>
        public bool DecomposeUniformScale(out TNumber scale, out Quaternion3<TNumber> rotation)
        {
            var m11 = double.CreateChecked(M11);
            var m12 = double.CreateChecked(M12);
            var m13 = double.CreateChecked(M13);

            var s = Math.Sqrt((m11 * m11) + (m12 * m12) + (m13 * m13));
            scale = TNumber.CreateChecked(s);

            if (s <= XMathConstants.ZeroTolerance_D)
            {
                rotation = Quaternion3<TNumber>.Identity;
                return false;
            }

            var invScale = 1.0 / s;
            var rotationMatrix = new Matrix3x3<double>(
                m11 * invScale, m12 * invScale, m13 * invScale,
                double.CreateChecked(M21) * invScale, double.CreateChecked(M22) * invScale, double.CreateChecked(M23) * invScale,
                double.CreateChecked(M31) * invScale, double.CreateChecked(M32) * invScale, double.CreateChecked(M33) * invScale);

            var rotD = Quaternion3<double>.FromRotationMatrix(in rotationMatrix);
            rotation = rotD.Cast<TNumber>();
            return true;
        }

        /// <summary>
        /// Преобразование матрицы вращения в кватернион.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Quaternion3<TNumber> ToQuaternion()
        {
            return Quaternion3<TNumber>.FromRotationMatrix(in this);
        }

        /// <summary>
        /// Аппроксимация равенства значений матриц.
        /// </summary>
        public bool Approximately(in Matrix3x3<TNumber> other, TNumber epsilon)
        {
            return TNumber.Abs(M11 - other.M11) <= epsilon &&
                   TNumber.Abs(M12 - other.M12) <= epsilon &&
                   TNumber.Abs(M13 - other.M13) <= epsilon &&
                   TNumber.Abs(M21 - other.M21) <= epsilon &&
                   TNumber.Abs(M22 - other.M22) <= epsilon &&
                   TNumber.Abs(M23 - other.M23) <= epsilon &&
                   TNumber.Abs(M31 - other.M31) <= epsilon &&
                   TNumber.Abs(M32 - other.M32) <= epsilon &&
                   TNumber.Abs(M33 - other.M33) <= epsilon;
        }

        /// <summary>
        /// Создание массива из 9 элементов матрицы.
        /// </summary>
        public TNumber[] ToArray()
        {
            return [M11, M12, M13, M21, M22, M23, M31, M32, M33];
        }
        #endregion

        #region Convert methods
        /// <summary>
        /// Преобразование в матрицу другого числового типа.
        /// </summary>
        public Matrix3x3<TTarget> Cast<TTarget>() where TTarget : unmanaged, INumber<TTarget>
        {
            return new Matrix3x3<TTarget>(
                TTarget.CreateTruncating(M11), TTarget.CreateTruncating(M12), TTarget.CreateTruncating(M13),
                TTarget.CreateTruncating(M21), TTarget.CreateTruncating(M22), TTarget.CreateTruncating(M23),
                TTarget.CreateTruncating(M31), TTarget.CreateTruncating(M32), TTarget.CreateTruncating(M33));
        }
        #endregion
    }
    /**@}*/
}