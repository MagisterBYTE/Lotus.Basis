using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Lotus.Maths
{
    /** \addtogroup MathGeometry2D
    *@{*/
    /// <summary>
    /// Двухмерная матрица размерностью 2х2.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип компоненты матрицы.</typeparam>
    /// <remarks>
    /// Неизменяемая обобщённая реализация двухмерной матрицы размерностью 2х2 на базе Generic Math
    /// для выполнения линейных преобразований (вращение, масштабирование, сдвиг) в 2D-пространстве.
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Matrix2x2<TNumber> : IEquatable<Matrix2x2<TNumber>>, ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Единичная матрица.
        /// </summary>
        public static readonly Matrix2x2<TNumber> Identity = new(
            TNumber.One, TNumber.Zero,
            TNumber.Zero, TNumber.One);

        /// <summary>
        /// Нулевая матрица.
        /// </summary>
        public static readonly Matrix2x2<TNumber> Zero = new(
            TNumber.Zero, TNumber.Zero,
            TNumber.Zero, TNumber.Zero);
        #endregion

        #region Static methods
        /// <summary>
        /// Вычисление определителя двухмерной матрицы 2x2:
        /// | a1, a2 |
        /// | b1, b2 |
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Determinant(TNumber a1, TNumber a2, TNumber b1, TNumber b2)
        {
            return (double.CreateChecked(a1) * double.CreateChecked(b2)) -
                   (double.CreateChecked(b1) * double.CreateChecked(a2));
        }

        /// <summary>
        /// Сложение двух матриц.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Add(in Matrix2x2<TNumber> left, in Matrix2x2<TNumber> right, out Matrix2x2<TNumber> result)
        {
            result = new Matrix2x2<TNumber>(
                left.M11 + right.M11, left.M12 + right.M12,
                left.M21 + right.M21, left.M22 + right.M22);
        }

        /// <summary>
        /// Сложение двух матриц.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> Add(in Matrix2x2<TNumber> left, in Matrix2x2<TNumber> right)
        {
            return new Matrix2x2<TNumber>(
                left.M11 + right.M11, left.M12 + right.M12,
                left.M21 + right.M21, left.M22 + right.M22);
        }

        /// <summary>
        /// Вычитание двух матриц.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Subtract(in Matrix2x2<TNumber> left, in Matrix2x2<TNumber> right, out Matrix2x2<TNumber> result)
        {
            result = new Matrix2x2<TNumber>(
                left.M11 - right.M11, left.M12 - right.M12,
                left.M21 - right.M21, left.M22 - right.M22);
        }

        /// <summary>
        /// Вычитание двух матриц.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> Subtract(in Matrix2x2<TNumber> left, in Matrix2x2<TNumber> right)
        {
            return new Matrix2x2<TNumber>(
                left.M11 - right.M11, left.M12 - right.M12,
                left.M21 - right.M21, left.M22 - right.M22);
        }

        /// <summary>
        /// Масштабирование матрицы на скаляр.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Multiply(in Matrix2x2<TNumber> left, TNumber right, out Matrix2x2<TNumber> result)
        {
            result = new Matrix2x2<TNumber>(
                left.M11 * right, left.M12 * right,
                left.M21 * right, left.M22 * right);
        }

        /// <summary>
        /// Масштабирование матрицы на скаляр.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> Multiply(in Matrix2x2<TNumber> left, TNumber right)
        {
            return new Matrix2x2<TNumber>(
                left.M11 * right, left.M12 * right,
                left.M21 * right, left.M22 * right);
        }

        /// <summary>
        /// Масштабирование матрицы на скаляр типа <see cref="double"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> Multiply(in Matrix2x2<TNumber> left, double right)
        {
            return new Matrix2x2<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(left.M11) * right),
                TNumber.CreateChecked(double.CreateChecked(left.M12) * right),
                TNumber.CreateChecked(double.CreateChecked(left.M21) * right),
                TNumber.CreateChecked(double.CreateChecked(left.M22) * right));
        }

        /// <summary>
        /// Умножение двух матриц.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Multiply(in Matrix2x2<TNumber> left, in Matrix2x2<TNumber> right, out Matrix2x2<TNumber> result)
        {
            result = new Matrix2x2<TNumber>(
                (left.M11 * right.M11) + (left.M12 * right.M21),
                (left.M11 * right.M12) + (left.M12 * right.M22),
                (left.M21 * right.M11) + (left.M22 * right.M21),
                (left.M21 * right.M12) + (left.M22 * right.M22));
        }

        /// <summary>
        /// Умножение двух матриц.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> Multiply(in Matrix2x2<TNumber> left, in Matrix2x2<TNumber> right)
        {
            Multiply(in left, in right, out var result);
            return result;
        }

        /// <summary>
        /// Деление матрицы на скаляр.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Divide(in Matrix2x2<TNumber> left, TNumber right, out Matrix2x2<TNumber> result)
        {
            result = new Matrix2x2<TNumber>(
                left.M11 / right, left.M12 / right,
                left.M21 / right, left.M22 / right);
        }

        /// <summary>
        /// Деление матрицы на скаляр типа <see cref="double"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> Divide(in Matrix2x2<TNumber> left, double right)
        {
            var inv = 1.0 / right;
            return Multiply(in left, inv);
        }

        /// <summary>
        /// Покомпонентное деление двух матриц.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Divide(in Matrix2x2<TNumber> left, in Matrix2x2<TNumber> right, out Matrix2x2<TNumber> result)
        {
            result = new Matrix2x2<TNumber>(
                left.M11 / right.M11, left.M12 / right.M12,
                left.M21 / right.M21, left.M22 / right.M22);
        }

        /// <summary>
        /// Отрицание всех элементов матрицы.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Negate(in Matrix2x2<TNumber> value, out Matrix2x2<TNumber> result)
        {
            result = new Matrix2x2<TNumber>(
                -value.M11, -value.M12,
                -value.M21, -value.M22);
        }

        /// <summary>
        /// Отрицание всех элементов матрицы.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> Negate(in Matrix2x2<TNumber> value)
        {
            Negate(in value, out var result);
            return result;
        }

        /// <summary>
        /// Транспонирование матрицы.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Transpose(in Matrix2x2<TNumber> value, out Matrix2x2<TNumber> result)
        {
            result = new Matrix2x2<TNumber>(
                value.M11, value.M21,
                value.M12, value.M22);
        }

        /// <summary>
        /// Транспонирование матрицы.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> Transpose(in Matrix2x2<TNumber> value)
        {
            return new Matrix2x2<TNumber>(
                value.M11, value.M21,
                value.M12, value.M22);
        }

        /// <summary>
        /// Линейная интерполяция между двумя матрицами.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> Lerp(in Matrix2x2<TNumber> start, in Matrix2x2<TNumber> end, double time)
        {
            static TNumber LerpComponent(TNumber a, TNumber b, double t)
            {
                var da = double.CreateChecked(a);
                var db = double.CreateChecked(b);
                return TNumber.CreateChecked(da + ((db - da) * t));
            }

            return new Matrix2x2<TNumber>(
                LerpComponent(start.M11, end.M11, time),
                LerpComponent(start.M12, end.M12, time),
                LerpComponent(start.M21, end.M21, time),
                LerpComponent(start.M22, end.M22, time));
        }

        /// <summary>
        /// Создание матрицы масштабирования вдоль осей X и Y.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> Scaling(in Vector2<TNumber> scale)
        {
            return new Matrix2x2<TNumber>(
                scale.X, TNumber.Zero,
                TNumber.Zero, scale.Y);
        }

        /// <summary>
        /// Создание матрицы масштабирования вдоль осей X и Y.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> Scaling(TNumber x, TNumber y)
        {
            return new Matrix2x2<TNumber>(
                x, TNumber.Zero,
                TNumber.Zero, y);
        }

        /// <summary>
        /// Создание матрицы равномерного масштабирования вдоль обеих осей.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> Scaling(TNumber scale)
        {
            return new Matrix2x2<TNumber>(
                scale, TNumber.Zero,
                TNumber.Zero, scale);
        }

        /// <summary>
        /// Создание матрицы вращения на заданный угол в радианах.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Rotation(double angleRadians, out Matrix2x2<TNumber> result)
        {
            var (sin, cos) = Math.SinCos(angleRadians);
            var tCos = TNumber.CreateChecked(cos);
            var tSin = TNumber.CreateChecked(sin);

            result = new Matrix2x2<TNumber>(
                tCos, tSin,
                -tSin, tCos);
        }

        /// <summary>
        /// Создание матрицы вращения на заданный угол в радианах.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> Rotation(double angleRadians)
        {
            Rotation(angleRadians, out var result);
            return result;
        }

        /// <summary>
        /// Создание матрицы наклона (сдвига) по углам в радианах.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> Skew(double angleXRadians, double angleYRadians)
        {
            return new Matrix2x2<TNumber>(
                TNumber.One,
                TNumber.CreateChecked(Math.Tan(angleXRadians)),
                TNumber.CreateChecked(Math.Tan(angleYRadians)),
                TNumber.One);
        }

        /// <summary>
        /// Трансформация вектора матрицей (вектор-строка на матрицу).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> Transform(in Matrix2x2<TNumber> matrix, in Vector2<TNumber> vector)
        {
            return new Vector2<TNumber>(
                (vector.X * matrix.M11) + (vector.Y * matrix.M21),
                (vector.X * matrix.M12) + (vector.Y * matrix.M22));
        }

        /// <summary>
        /// Вычисление обратной матрицы. Возвращает <see cref="Identity"/>, если определитель равен нулю.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> Invert(in Matrix2x2<TNumber> value)
        {
            Invert(in value, out var result);
            return result;
        }

        /// <summary>
        /// Вычисление обратной матрицы. Возвращает <see cref="Identity"/>, если определитель равен нулю.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Invert(in Matrix2x2<TNumber> value, out Matrix2x2<TNumber> result)
        {
            var determinant = value.Determinant();

            if (Math.Abs(determinant) <= double.Epsilon)
            {
                result = Identity;
                return;
            }

            var invDet = 1.0 / determinant;
            var m11 = double.CreateChecked(value.M11);
            var m12 = double.CreateChecked(value.M12);
            var m21 = double.CreateChecked(value.M21);
            var m22 = double.CreateChecked(value.M22);

            result = new Matrix2x2<TNumber>(
                TNumber.CreateChecked(m22 * invDet),
                TNumber.CreateChecked(-m12 * invDet),
                TNumber.CreateChecked(-m21 * invDet),
                TNumber.CreateChecked(m11 * invDet));
        }

        /// <summary>
        /// Попытка вычисления обратной матрицы.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryInvert(in Matrix2x2<TNumber> value, out Matrix2x2<TNumber> result)
        {
            var determinant = value.Determinant();

            if (Math.Abs(determinant) <= double.Epsilon)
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Matrix2x2<TNumber> a, in Matrix2x2<TNumber> b, double epsilon = 0.0001)
        {
            return Math.Abs(double.CreateChecked(a.M11) - double.CreateChecked(b.M11)) < epsilon &&
                   Math.Abs(double.CreateChecked(a.M12) - double.CreateChecked(b.M12)) < epsilon &&
                   Math.Abs(double.CreateChecked(a.M21) - double.CreateChecked(b.M21)) < epsilon &&
                   Math.Abs(double.CreateChecked(a.M22) - double.CreateChecked(b.M22)) < epsilon;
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
        /// Первый столбец матрицы (M11, M21).
        /// </summary>
        public Vector2<TNumber> Column1
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(M11, M21);
        }

        /// <summary>
        /// Второй столбец матрицы (M12, M22).
        /// </summary>
        public Vector2<TNumber> Column2
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(M12, M22);
        }

        /// <summary>
        /// Вектор масштаба (диагональные элементы M11, M22).
        /// </summary>
        public Vector2<TNumber> ScaleVector
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(M11, M22);
        }

        /// <summary>
        /// След матрицы (сумма диагональных элементов M11 + M22).
        /// </summary>
        public TNumber Trace
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => M11 + M22;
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Matrix2x2(TNumber value)
        {
            M11 = M12 =
            M21 = M22 = value;
        }

        /// <summary>
        /// Инициализирует новый экземпляр матрицы указанными элементами.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Matrix2x2(TNumber m11, TNumber m12, TNumber m21, TNumber m22)
        {
            M11 = m11;
            M12 = m12;
            M21 = m21;
            M22 = m22;
        }

        /// <summary>
        /// Инициализирует новый экземпляр матрицы из двух векторов-строк.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Matrix2x2(in Vector2<TNumber> row1, in Vector2<TNumber> row2)
        {
            M11 = row1.X;
            M12 = row1.Y;
            M21 = row2.X;
            M22 = row2.Y;
        }

        /// <summary>
        /// Инициализирует новый экземпляр матрицы из диапазона из 4 элементов.
        /// </summary>
        public Matrix2x2(ReadOnlySpan<TNumber> values)
        {
            if (values.Length < 4)
            {
                throw new ArgumentException("Массив или диапазон должен содержать не менее 4 элементов.", nameof(values));
            }

            M11 = values[0];
            M12 = values[1];
            M21 = values[2];
            M22 = values[3];
        }
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет равенство текущего экземпляра с указанным объектом.
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Matrix2x2<TNumber> matrix && Equals(matrix);
        }

        /// <summary>
        /// Проверяет точное равенство двух матриц по компонентам.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Matrix2x2<TNumber> other)
        {
            return M11 == other.M11 && M12 == other.M12 &&
                   M21 == other.M21 && M22 == other.M22;
        }

        /// <summary>
        /// Возвращает хеш-код матрицы.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return HashCode.Combine(M11, M12, M21, M22);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        public override string ToString()
        {
            return ToString(null, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом.
        /// </summary>
        public string ToString(string? format, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.InvariantCulture;
            return string.Create(provider,
                $"[M11:{M11.ToString(format, provider)} M12:{M12.ToString(format, provider)}] " +
                $"[M21:{M21.ToString(format, provider)} M22:{M22.ToString(format, provider)}]");
        }

        /// <summary>
        /// Форматирование матрицы в буфер символов без аллокаций.
        /// </summary>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null)
        {
            var fmtProvider = provider ?? CultureInfo.InvariantCulture;
            var fmt = format.IsEmpty ? null : format.ToString();
            return destination.TryWrite(fmtProvider,
                $"[M11:{M11.ToString(fmt, fmtProvider)} M12:{M12.ToString(fmt, fmtProvider)}] " +
                $"[M21:{M21.ToString(fmt, fmtProvider)} M22:{M22.ToString(fmt, fmtProvider)}]",
                out charsWritten);
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сложение двух матриц.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> operator +(Matrix2x2<TNumber> left, Matrix2x2<TNumber> right)
        {
            return Add(in left, in right);
        }

        /// <summary>
        /// Унарный плюс.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> operator +(Matrix2x2<TNumber> value)
        {
            return value;
        }

        /// <summary>
        /// Вычитание двух матриц.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> operator -(Matrix2x2<TNumber> left, Matrix2x2<TNumber> right)
        {
            return Subtract(in left, in right);
        }

        /// <summary>
        /// Унарный минус.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> operator -(Matrix2x2<TNumber> value)
        {
            return Negate(in value);
        }

        /// <summary>
        /// Умножение скаляра на матрицу.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> operator *(TNumber left, Matrix2x2<TNumber> right)
        {
            return Multiply(in right, left);
        }

        /// <summary>
        /// Умножение матрицы на скаляр.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> operator *(Matrix2x2<TNumber> left, TNumber right)
        {
            return Multiply(in left, right);
        }

        /// <summary>
        /// Умножение скаляра типа <see cref="double"/> на матрицу.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> operator *(double left, Matrix2x2<TNumber> right)
        {
            return Multiply(in right, left);
        }

        /// <summary>
        /// Умножение матрицы на скаляр типа <see cref="double"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> operator *(Matrix2x2<TNumber> left, double right)
        {
            return Multiply(in left, right);
        }

        /// <summary>
        /// Умножение двух матриц.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> operator *(Matrix2x2<TNumber> left, Matrix2x2<TNumber> right)
        {
            return Multiply(in left, in right);
        }

        /// <summary>
        /// Умножение вектора на матрицу (трансформация вектора).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> operator *(Vector2<TNumber> vector, Matrix2x2<TNumber> matrix)
        {
            return Transform(in matrix, in vector);
        }

        /// <summary>
        /// Деление матрицы на скаляр.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> operator /(Matrix2x2<TNumber> left, TNumber right)
        {
            Divide(in left, right, out var result);
            return result;
        }

        /// <summary>
        /// Деление матрицы на скаляр типа <see cref="double"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> operator /(Matrix2x2<TNumber> left, double right)
        {
            return Divide(in left, right);
        }

        /// <summary>
        /// Покомпонентное деление двух матриц.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2<TNumber> operator /(Matrix2x2<TNumber> left, Matrix2x2<TNumber> right)
        {
            Divide(in left, in right, out var result);
            return result;
        }

        /// <summary>
        /// Проверка матриц на точное равенство.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Matrix2x2<TNumber> left, Matrix2x2<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Проверка матриц на неравенство.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Matrix2x2<TNumber> left, Matrix2x2<TNumber> right)
        {
            return !left.Equals(right);
        }
        #endregion

        #region Operators conversion
        /// <summary>
        /// Неявное преобразование в матрицу 3x2 (с нулевым вектором переноса).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator Matrix3x2<TNumber>(Matrix2x2<TNumber> matrix)
        {
            return new Matrix3x2<TNumber>(
                matrix.M11, matrix.M12,
                matrix.M21, matrix.M22,
                TNumber.Zero, TNumber.Zero);
        }

        /// <summary>
        /// Явное преобразование из матрицы 3x2 (отбрасывание переноса).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Matrix2x2<TNumber>(Matrix3x2<TNumber> matrix)
        {
            return new Matrix2x2<TNumber>(
                matrix.M11, matrix.M12,
                matrix.M21, matrix.M22);
        }

        /// <summary>
        /// Неявное преобразование в <see cref="System.Numerics.Matrix3x2"/> (с нулевым вектором переноса).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator System.Numerics.Matrix3x2(Matrix2x2<TNumber> matrix)
        {
            return new System.Numerics.Matrix3x2(
                float.CreateChecked(matrix.M11), float.CreateChecked(matrix.M12),
                float.CreateChecked(matrix.M21), float.CreateChecked(matrix.M22),
                0f, 0f);
        }
        #endregion

        #region Indexer
        /// <summary>
        /// Доступ к элементу матрицы по линейному индексу [0..3].
        /// </summary>
        public TNumber this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => index switch
            {
                0 => M11,
                1 => M12,
                2 => M21,
                3 => M22,
                _ => throw new ArgumentOutOfRangeException(nameof(index), "Индекс элемента Matrix2x2 должен быть от 0 до 3.")
            };
        }

        /// <summary>
        /// Доступ к элементу матрицы по строке [0..1] и столбцу [0..1].
        /// </summary>
        public TNumber this[int row, int column]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                if ((uint)row >= 2)
                {
                    throw new ArgumentOutOfRangeException(nameof(row), "Индекс строки Matrix2x2 должен быть 0 или 1.");
                }
                if ((uint)column >= 2)
                {
                    throw new ArgumentOutOfRangeException(nameof(column), "Индекс столбца Matrix2x2 должен быть 0 или 1.");
                }

                return this[(row * 2) + column];
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Создаёт массив из 4 элементов матрицы.
        /// </summary>
        public TNumber[] ToArray()
        {
            return [M11, M12, M21, M22];
        }

        /// <summary>
        /// Вычисляет определитель матрицы (M11 * M22 - M12 * M21).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public double Determinant()
        {
            return Determinant(M11, M12, M21, M22);
        }

        /// <summary>
        /// Возвращает транспонированную матрицу.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Matrix2x2<TNumber> Transposed()
        {
            return Transpose(in this);
        }

        /// <summary>
        /// Возвращает обратную матрицу.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Matrix2x2<TNumber> Inverted()
        {
            return Invert(in this);
        }

        /// <summary>
        /// Аппроксимация равенства с другой матрицей.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Matrix2x2<TNumber> other, double epsilon = 0.0001)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Конвертация матрицы в другой числовой тип <typeparamref name="TTarget"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Matrix2x2<TTarget> ToMatrix2x2<TTarget>()
            where TTarget : unmanaged, INumber<TTarget>
        {
            return new Matrix2x2<TTarget>(
                TTarget.CreateChecked(M11), TTarget.CreateChecked(M12),
                TTarget.CreateChecked(M21), TTarget.CreateChecked(M22));
        }

        /// <summary>
        /// Преобразование в матрицу <see cref="Matrix3x2{TNumber}"/> с заданным вектором переноса.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Matrix3x2<TNumber> ToMatrix3x2(in Vector2<TNumber> translation = default)
        {
            return new Matrix3x2<TNumber>(
                M11, M12,
                M21, M22,
                translation.X, translation.Y);
        }
        #endregion
    }
    /**@}*/
}