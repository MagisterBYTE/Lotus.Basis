using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;

namespace Lotus.Maths
{
    /** \addtogroup MathGeometry3D
    *@{*/
    /// <summary>
    /// Четырехмерный вектор.
    /// </summary>
    /// <remarks>
    /// Унифицированная неизменяемая реализация четырехмерного вектора на базе Generic Math.
    /// Все четыре компонента (X, Y, Z, W) равноправно участвуют в математических операциях.
    /// Внутренние вычисления выполняются с повышенной точностью (<see cref="double"/>),
    /// а скалярные и векторные результаты возвращаются в типе <typeparamref name="TNumber"/>.
    /// </remarks>
    /// <typeparam name="TNumber">Числовой тип компонентов вектора.</typeparam>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    [JsonConverter(typeof(Vector4JsonConverterFactory))]
    public readonly struct Vector4<TNumber> :
        IEquatable<Vector4<TNumber>>,
        IComparable<Vector4<TNumber>>,
        ISpanFormattable,
        ISpanParsable<Vector4<TNumber>>
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Единичный вектор (1, 1, 1, 1).
        /// </summary>
        public static readonly Vector4<TNumber> One = new(TNumber.One, TNumber.One, TNumber.One, TNumber.One);

        /// <summary>
        /// Базисный вектор оси X (1, 0, 0, 0).
        /// </summary>
        public static readonly Vector4<TNumber> UnitX = new(TNumber.One, TNumber.Zero, TNumber.Zero, TNumber.Zero);

        /// <summary>
        /// Базисный вектор оси Y (0, 1, 0, 0).
        /// </summary>
        public static readonly Vector4<TNumber> UnitY = new(TNumber.Zero, TNumber.One, TNumber.Zero, TNumber.Zero);

        /// <summary>
        /// Базисный вектор оси Z (0, 0, 1, 0).
        /// </summary>
        public static readonly Vector4<TNumber> UnitZ = new(TNumber.Zero, TNumber.Zero, TNumber.One, TNumber.Zero);

        /// <summary>
        /// Базисный вектор оси W (0, 0, 0, 1).
        /// </summary>
        public static readonly Vector4<TNumber> UnitW = new(TNumber.Zero, TNumber.Zero, TNumber.Zero, TNumber.One);

        /// <summary>
        /// Нулевой вектор (0, 0, 0, 0).
        /// </summary>
        public static readonly Vector4<TNumber> Zero = new(TNumber.Zero, TNumber.Zero, TNumber.Zero, TNumber.Zero);
        #endregion

        #region Static fields
        /// <summary>
        /// Формат отображения компонентов вектора по умолчанию.
        /// </summary>
        public const string DefaultFormat = "F2";
        #endregion

        #region Static methods
        /// <summary>
        /// Сложение векторов.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Сумма векторов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector4<TNumber> Add(in Vector4<TNumber> a, in Vector4<TNumber> b)
        {
            return new Vector4<TNumber>(a.X + b.X, a.Y + b.Y, a.Z + b.Z, a.W + b.W);
        }

        /// <summary>
        /// Разность векторов.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Разность векторов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector4<TNumber> Subtract(in Vector4<TNumber> a, in Vector4<TNumber> b)
        {
            return new Vector4<TNumber>(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);
        }

        /// <summary>
        /// Покомпонентное масштабирование вектора.
        /// </summary>
        /// <param name="vector">Исходный вектор.</param>
        /// <param name="scale">Вектор масштаба.</param>
        /// <returns>Масштабированный вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector4<TNumber> Scale(in Vector4<TNumber> vector, in Vector4<TNumber> scale)
        {
            return new Vector4<TNumber>(vector.X * scale.X, vector.Y * scale.Y, vector.Z * scale.Z, vector.W * scale.W);
        }

        /// <summary>
        /// Косинус угла между четырехмерными векторами.
        /// </summary>
        /// <param name="from">Начальный вектор.</param>
        /// <param name="to">Конечный вектор.</param>
        /// <returns>Косинус угла в диапазоне [-1, 1] или 0 для нулевого вектора.</returns>
        public static TNumber Cos(in Vector4<TNumber> from, in Vector4<TNumber> to)
        {
            var fx = double.CreateChecked(from.X);
            var fy = double.CreateChecked(from.Y);
            var fz = double.CreateChecked(from.Z);
            var fw = double.CreateChecked(from.W);

            var tx = double.CreateChecked(to.X);
            var ty = double.CreateChecked(to.Y);
            var tz = double.CreateChecked(to.Z);
            var tw = double.CreateChecked(to.W);

            var lenSqrFrom = (fx * fx) + (fy * fy) + (fz * fz) + (fw * fw);
            var lenSqrTo = (tx * tx) + (ty * ty) + (tz * tz) + (tw * tw);
            var denom = Math.Sqrt(lenSqrFrom * lenSqrTo);

            if (denom <= XMathConstants.ZeroTolerance_D)
            {
                return TNumber.Zero;
            }

            var dot = (fx * tx) + (fy * ty) + (fz * tz) + (fw * tw);
            var cos = Math.Clamp(dot / denom, -1.0, 1.0);
            return TNumber.CreateChecked(cos);
        }

        /// <summary>
        /// Угол между двумя четырехмерными векторами (в градусах в диапазоне [0, 180]).
        /// </summary>
        /// <param name="from">Начальный вектор.</param>
        /// <param name="to">Конечный вектор.</param>
        /// <returns>Угол в градусах.</returns>
        public static TNumber Angle(in Vector4<TNumber> from, in Vector4<TNumber> to)
        {
            var fx = double.CreateChecked(from.X);
            var fy = double.CreateChecked(from.Y);
            var fz = double.CreateChecked(from.Z);
            var fw = double.CreateChecked(from.W);

            var tx = double.CreateChecked(to.X);
            var ty = double.CreateChecked(to.Y);
            var tz = double.CreateChecked(to.Z);
            var tw = double.CreateChecked(to.W);

            var lenSqrFrom = (fx * fx) + (fy * fy) + (fz * fz) + (fw * fw);
            var lenSqrTo = (tx * tx) + (ty * ty) + (tz * tz) + (tw * tw);
            var denom = Math.Sqrt(lenSqrFrom * lenSqrTo);

            if (denom <= XMathConstants.ZeroTolerance_D)
            {
                return TNumber.Zero;
            }

            var dot = (fx * tx) + (fy * ty) + (fz * tz) + (fw * tw);
            var cos = Math.Clamp(dot / denom, -1.0, 1.0);
            var angleDeg = Math.Acos(cos) * XMathConstants.RadianToDegree_D;
            return TNumber.CreateChecked(angleDeg);
        }

        /// <summary>
        /// Евклидово расстояние между двумя четырехмерными векторами.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Расстояние между двумя векторами.</returns>
        public static TNumber Distance(in Vector4<TNumber> a, in Vector4<TNumber> b)
        {
            var dx = double.CreateChecked(b.X) - double.CreateChecked(a.X);
            var dy = double.CreateChecked(b.Y) - double.CreateChecked(a.Y);
            var dz = double.CreateChecked(b.Z) - double.CreateChecked(a.Z);
            var dw = double.CreateChecked(b.W) - double.CreateChecked(a.W);

            var dist = Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz) + (dw * dw));
            return TNumber.CreateChecked(dist);
        }

        /// <summary>
        /// Квадрат расстояния между двумя четырехмерными векторами.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Квадрат расстояния между двумя векторами.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber SqrDistance(in Vector4<TNumber> a, in Vector4<TNumber> b)
        {
            var dx = b.X - a.X;
            var dy = b.Y - a.Y;
            var dz = b.Z - a.Z;
            var dw = b.W - a.W;

            return (dx * dx) + (dy * dy) + (dz * dz) + (dw * dw);
        }

        /// <summary>
        /// Нормализация вектора.
        /// </summary>
        /// <param name="vector">Вектор.</param>
        /// <returns>Нормализованный вектор или <see cref="Zero"/>, если длина близка к нулю.</returns>
        public static Vector4<TNumber> Normalize(in Vector4<TNumber> vector)
        {
            return vector.Normalized;
        }

        /// <summary>
        /// Скалярное произведение четырехмерных векторов.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Скалярное произведение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber Dot(in Vector4<TNumber> a, in Vector4<TNumber> b)
        {
            var ax = double.CreateChecked(a.X);
            var ay = double.CreateChecked(a.Y);
            var az = double.CreateChecked(a.Z);
            var aw = double.CreateChecked(a.W);

            var bx = double.CreateChecked(b.X);
            var by = double.CreateChecked(b.Y);
            var bz = double.CreateChecked(b.Z);
            var bw = double.CreateChecked(b.W);

            return TNumber.CreateChecked((ax * bx) + (ay * by) + (az * bz) + (aw * bw));
        }

        /// <summary>
        /// Линейная интерполяция векторов.
        /// </summary>
        /// <param name="from">Начальный вектор.</param>
        /// <param name="to">Конечный вектор.</param>
        /// <param name="time">Параметр интерполяции (обычно от 0 до 1).</param>
        /// <returns>Интерполированный вектор.</returns>
        public static Vector4<TNumber> Lerp(in Vector4<TNumber> from, in Vector4<TNumber> to, TNumber time)
        {
            var t = double.CreateChecked(time);

            var fx = double.CreateChecked(from.X);
            var fy = double.CreateChecked(from.Y);
            var fz = double.CreateChecked(from.Z);
            var fw = double.CreateChecked(from.W);

            var tx = double.CreateChecked(to.X);
            var ty = double.CreateChecked(to.Y);
            var tz = double.CreateChecked(to.Z);
            var tw = double.CreateChecked(to.W);

            return new Vector4<TNumber>(
                TNumber.CreateChecked(fx + ((tx - fx) * t)),
                TNumber.CreateChecked(fy + ((ty - fy) * t)),
                TNumber.CreateChecked(fz + ((tz - fz) * t)),
                TNumber.CreateChecked(fw + ((tw - fw) * t)));
        }

        /// <summary>
        /// Покомпонентный максимум из двух векторов.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Вектор с наибольшими компонентами.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector4<TNumber> Max(in Vector4<TNumber> a, in Vector4<TNumber> b)
        {
            return new Vector4<TNumber>(
                a.X > b.X ? a.X : b.X,
                a.Y > b.Y ? a.Y : b.Y,
                a.Z > b.Z ? a.Z : b.Z,
                a.W > b.W ? a.W : b.W);
        }

        /// <summary>
        /// Покомпонентный минимум из двух векторов.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Вектор с наименьшими компонентами.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector4<TNumber> Min(in Vector4<TNumber> a, in Vector4<TNumber> b)
        {
            return new Vector4<TNumber>(
                a.X < b.X ? a.X : b.X,
                a.Y < b.Y ? a.Y : b.Y,
                a.Z < b.Z ? a.Z : b.Z,
                a.W < b.W ? a.W : b.W);
        }

        /// <summary>
        /// Аппроксимация равенства значений векторов.
        /// </summary>
        /// <param name="left">Левый вектор.</param>
        /// <param name="right">Правый вектор.</param>
        /// <param name="epsilon">Допустимая погрешность.</param>
        /// <returns>Статус равенства значений векторов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Vector4<TNumber> left, in Vector4<TNumber> right, TNumber epsilon)
        {
            return TNumber.Abs(left.X - right.X) <= epsilon &&
                   TNumber.Abs(left.Y - right.Y) <= epsilon &&
                   TNumber.Abs(left.Z - right.Z) <= epsilon &&
                   TNumber.Abs(left.W - right.W) <= epsilon;
        }

        /// <summary>
        /// Десериализация четырехмерного вектора из строки формата "X;Y;Z;W".
        /// </summary>
        /// <param name="data">Строка данных.</param>
        /// <returns>Четырехмерный вектор.</returns>
        public static Vector4<TNumber> DeserializeFromString(string data)
        {
            return Parse(data, CultureInfo.InvariantCulture);
        }
        #endregion

        #region Fields
        /// <summary>
        /// Координата X.
        /// </summary>
        public readonly TNumber X;

        /// <summary>
        /// Координата Y.
        /// </summary>
        public readonly TNumber Y;

        /// <summary>
        /// Координата Z.
        /// </summary>
        public readonly TNumber Z;

        /// <summary>
        /// Координата W.
        /// </summary>
        public readonly TNumber W;
        #endregion

        #region Properties
        /// <summary>
        /// Квадрат длины вектора.
        /// </summary>
        public TNumber SqrLength
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var x = double.CreateChecked(X);
                var y = double.CreateChecked(Y);
                var z = double.CreateChecked(Z);
                var w = double.CreateChecked(W);
                return TNumber.CreateChecked((x * x) + (y * y) + (z * z) + (w * w));
            }
        }

        /// <summary>
        /// Длина вектора.
        /// </summary>
        public TNumber Length
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var x = double.CreateChecked(X);
                var y = double.CreateChecked(Y);
                var z = double.CreateChecked(Z);
                var w = double.CreateChecked(W);
                return TNumber.CreateChecked(Math.Sqrt((x * x) + (y * y) + (z * z) + (w * w)));
            }
        }

        /// <summary>
        /// Нормализованный вектор.
        /// </summary>
        public Vector4<TNumber> Normalized
        {
            get
            {
                var x = double.CreateChecked(X);
                var y = double.CreateChecked(Y);
                var z = double.CreateChecked(Z);
                var w = double.CreateChecked(W);

                var lenSqr = (x * x) + (y * y) + (z * z) + (w * w);
                if (lenSqr <= XMathConstants.ZeroToleranceSqr_D)
                {
                    return Zero;
                }

                var invLength = 1.0 / Math.Sqrt(lenSqr);
                return new Vector4<TNumber>(
                    TNumber.CreateChecked(x * invLength),
                    TNumber.CreateChecked(y * invLength),
                    TNumber.CreateChecked(z * invLength),
                    TNumber.CreateChecked(w * invLength));
            }
        }

        /// <summary>
        /// Проверка, является ли вектор нулевым (с учетом погрешности).
        /// </summary>
        public bool IsZero
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var x = double.CreateChecked(X);
                var y = double.CreateChecked(Y);
                var z = double.CreateChecked(Z);
                var w = double.CreateChecked(W);
                return ((x * x) + (y * y) + (z * z) + (w * w)) <= XMathConstants.ZeroToleranceSqr_D;
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует вектор указанными параметрами.
        /// </summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <param name="z">Координата Z.</param>
        /// <param name="w">Координата W.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector4(TNumber x, TNumber y, TNumber z, TNumber w)
        {
            X = x;
            Y = y;
            Z = z;
            W = w;
        }

        /// <summary>
        /// Конструктор инициализирует все компоненты вектора одним значением.
        /// </summary>
        /// <param name="value">Значение для всех координат.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector4(TNumber value)
        {
            X = value;
            Y = value;
            Z = value;
            W = value;
        }

        /// <summary>
        /// Конструктор инициализирует вектор из двухмерного вектора и координат Z, W.
        /// </summary>
        /// <param name="xy">Двухмерный вектор (X, Y).</param>
        /// <param name="z">Координата Z.</param>
        /// <param name="w">Координата W.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector4(Vector2<TNumber> xy, TNumber z, TNumber w)
        {
            X = xy.X;
            Y = xy.Y;
            Z = z;
            W = w;
        }

        /// <summary>
        /// Конструктор инициализирует вектор из трехмерного вектора и координаты W.
        /// </summary>
        /// <param name="xyz">Трехмерный вектор (X, Y, Z).</param>
        /// <param name="w">Координата W.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector4(Vector3<TNumber> xyz, TNumber w)
        {
            X = xyz.X;
            Y = xyz.Y;
            Z = xyz.Z;
            W = w;
        }

        /// <summary>
        /// Конструктор инициализирует вектор указанным вектором.
        /// </summary>
        /// <param name="source">Исходный вектор.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector4(Vector4<TNumber> source)
        {
            X = source.X;
            Y = source.Y;
            Z = source.Z;
            W = source.W;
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
            return obj is Vector4<TNumber> vector && Equals(vector);
        }

        /// <summary>
        /// Проверка равенства векторов по значению.
        /// </summary>
        /// <param name="other">Сравниваемый вектор.</param>
        /// <returns>Статус равенства векторов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Vector4<TNumber> other)
        {
            return X == other.X && Y == other.Y && Z == other.Z && W == other.W;
        }

        /// <summary>
        /// Строгое лексикографическое сравнение векторов для упорядочивания.
        /// </summary>
        /// <param name="other">Вектор.</param>
        /// <returns>Результат сравнения (-1, 0, 1).</returns>
        public int CompareTo(Vector4<TNumber> other)
        {
            var cmpX = X.CompareTo(other.X);
            if (cmpX != 0)
            {
                return cmpX;
            }

            var cmpY = Y.CompareTo(other.Y);
            if (cmpY != 0)
            {
                return cmpY;
            }

            var cmpZ = Z.CompareTo(other.Z);
            if (cmpZ != 0)
            {
                return cmpZ;
            }

            return W.CompareTo(other.W);
        }

        /// <summary>
        /// Получение хеш-кода вектора.
        /// </summary>
        /// <returns>Хеш-код вектора.</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Z, W);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление вектора.</returns>
        public override string ToString()
        {
            return ToString(DefaultFormat, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанием формата компонентов.
        /// </summary>
        /// <param name="format">Формат отображения компонентов.</param>
        /// <returns>Текстовое представление вектора.</returns>
        public string ToString(string? format)
        {
            return ToString(format, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с учетом формата и провайдера культуры.
        /// </summary>
        /// <param name="format">Формат отображения компонентов.</param>
        /// <param name="formatProvider">Провайдер формата.</param>
        /// <returns>Текстовое представление вектора.</returns>
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            var fmt = string.IsNullOrEmpty(format) ? DefaultFormat : format;
            return string.Create(formatProvider, $"X = {X.ToString(fmt, formatProvider)}; Y = {Y.ToString(fmt, formatProvider)}; Z = {Z.ToString(fmt, formatProvider)}; W = {W.ToString(fmt, formatProvider)}");
        }

        /// <summary>
        /// Преобразование только значений компонентов к текстовому представлению.
        /// </summary>
        /// <param name="format">Формат отображения компонентов.</param>
        /// <param name="formatProvider">Провайдер формата.</param>
        /// <returns>Строка значений компонентов.</returns>
        public string ToStringValue(string? format = DefaultFormat, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.CurrentCulture;
            var fmt = string.IsNullOrEmpty(format) ? DefaultFormat : format;
            return string.Create(provider, $"{X.ToString(fmt, provider)}; {Y.ToString(fmt, provider)}; {Z.ToString(fmt, provider)}; {W.ToString(fmt, provider)}");
        }

        /// <summary>
        /// Попытка форматирования вектора в буфер символов без аллокаций.
        /// </summary>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            var fmt = format.IsEmpty ? DefaultFormat.AsSpan() : format;
            return destination.TryWrite(provider, $"X = {X.ToString(fmt.ToString(), provider)}; Y = {Y.ToString(fmt.ToString(), provider)}; Z = {Z.ToString(fmt.ToString(), provider)}; W = {W.ToString(fmt.ToString(), provider)}", out charsWritten);
        }

        /// <summary>
        /// Разбор вектора из строки формата "X;Y;Z;W" или "X = ...; Y = ...; Z = ...; W = ...".
        /// </summary>
        public static Vector4<TNumber> Parse(string s, IFormatProvider? provider)
        {
            ArgumentNullException.ThrowIfNull(s);
            return Parse(s.AsSpan(), provider);
        }

        /// <summary>
        /// Попытка разбора вектора из строки.
        /// </summary>
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Vector4<TNumber> result)
        {
            if (s is null)
            {
                result = Zero;
                return false;
            }
            return TryParse(s.AsSpan(), provider, out result);
        }

        /// <summary>
        /// Разбор вектора из диапазона символов.
        /// </summary>
        public static Vector4<TNumber> Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
        {
            if (!TryParse(s, provider, out var result))
            {
                throw new FormatException($"Невозможно преобразовать '{s}' в Vector4<{typeof(TNumber).Name}>.");
            }
            return result;
        }

        /// <summary>
        /// Попытка разбора вектора из диапазона символов.
        /// </summary>
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Vector4<TNumber> result)
        {
            result = Zero;
            var sep1 = s.IndexOf(';');
            if (sep1 < 0)
            {
                return false;
            }

            var rest1 = s[(sep1 + 1)..];
            var sep2 = rest1.IndexOf(';');
            if (sep2 < 0)
            {
                return false;
            }

            var rest2 = rest1[(sep2 + 1)..];
            var sep3 = rest2.IndexOf(';');
            if (sep3 < 0)
            {
                return false;
            }

            var spanX = ExtractNumberSpan(s[..sep1]);
            var spanY = ExtractNumberSpan(rest1[..sep2]);
            var spanZ = ExtractNumberSpan(rest2[..sep3]);
            var spanW = ExtractNumberSpan(rest2[(sep3 + 1)..]);

            if (TNumber.TryParse(spanX, NumberStyles.Any, provider, out var x) &&
                TNumber.TryParse(spanY, NumberStyles.Any, provider, out var y) &&
                TNumber.TryParse(spanZ, NumberStyles.Any, provider, out var z) &&
                TNumber.TryParse(spanW, NumberStyles.Any, provider, out var w))
            {
                result = new Vector4<TNumber>(x, y, z, w);
                return true;
            }

            return false;
        }

        private static ReadOnlySpan<char> ExtractNumberSpan(ReadOnlySpan<char> token)
        {
            var eqIndex = token.IndexOf('=');
            if (eqIndex >= 0)
            {
                token = token[(eqIndex + 1)..];
            }
            return token.Trim();
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сложение векторов.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector4<TNumber> operator +(Vector4<TNumber> left, Vector4<TNumber> right)
        {
            return new Vector4<TNumber>(left.X + right.X, left.Y + right.Y, left.Z + right.Z, left.W + right.W);
        }

        /// <summary>
        /// Вычитание векторов.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector4<TNumber> operator -(Vector4<TNumber> left, Vector4<TNumber> right)
        {
            return new Vector4<TNumber>(left.X - right.X, left.Y - right.Y, left.Z - right.Z, left.W - right.W);
        }

        /// <summary>
        /// Умножение скаляра на вектор.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector4<TNumber> operator *(TNumber scalar, Vector4<TNumber> vector)
        {
            return new Vector4<TNumber>(scalar * vector.X, scalar * vector.Y, scalar * vector.Z, scalar * vector.W);
        }

        /// <summary>
        /// Умножение вектора на скаляр.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector4<TNumber> operator *(Vector4<TNumber> vector, TNumber scalar)
        {
            return new Vector4<TNumber>(vector.X * scalar, vector.Y * scalar, vector.Z * scalar, vector.W * scalar);
        }

        /// <summary>
        /// Покомпонентное умножение векторов.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector4<TNumber> operator *(Vector4<TNumber> left, Vector4<TNumber> right)
        {
            return new Vector4<TNumber>(left.X * right.X, left.Y * right.Y, left.Z * right.Z, left.W * right.W);
        }

        /// <summary>
        /// Деление вектора на скаляр.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector4<TNumber> operator /(Vector4<TNumber> vector, TNumber scalar)
        {
            return new Vector4<TNumber>(vector.X / scalar, vector.Y / scalar, vector.Z / scalar, vector.W / scalar);
        }

        /// <summary>
        /// Покомпонентное деление скаляра на вектор.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector4<TNumber> operator /(TNumber scalar, Vector4<TNumber> vector)
        {
            return new Vector4<TNumber>(scalar / vector.X, scalar / vector.Y, scalar / vector.Z, scalar / vector.W);
        }

        /// <summary>
        /// Покомпонентное деление векторов.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector4<TNumber> operator /(Vector4<TNumber> left, Vector4<TNumber> right)
        {
            return new Vector4<TNumber>(left.X / right.X, left.Y / right.Y, left.Z / right.Z, left.W / right.W);
        }

        /// <summary>
        /// Умножение вектора на матрицу 4x4 (Lotus.Maths).
        /// </summary>
        public static Vector4<TNumber> operator *(Vector4<TNumber> vector, Matrix4x4<TNumber> matrix)
        {
            return vector.Transform(in matrix);
        }

        /// <summary>
        /// Умножение вектора на матрицу <see cref="System.Numerics.Matrix4x4"/>.
        /// </summary>
        public static Vector4<TNumber> operator *(Vector4<TNumber> vector, Matrix4x4 matrix)
        {
            return vector.Transform(in matrix);
        }

        /// <summary>
        /// Сравнение векторов на равенство.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Vector4<TNumber> left, Vector4<TNumber> right)
        {
            return left.X == right.X && left.Y == right.Y && left.Z == right.Z && left.W == right.W;
        }

        /// <summary>
        /// Сравнение векторов на неравенство.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Vector4<TNumber> left, Vector4<TNumber> right)
        {
            return left.X != right.X || left.Y != right.Y || left.Z != right.Z || left.W != right.W;
        }

        /// <summary>
        /// Реализация лексикографического порядка отношений векторов (меньше).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Vector4<TNumber> left, Vector4<TNumber> right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Реализация лексикографического порядка отношений векторов (больше).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Vector4<TNumber> left, Vector4<TNumber> right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Реализация лексикографического порядка отношений векторов (меньше или равно).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Vector4<TNumber> left, Vector4<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Реализация лексикографического порядка отношений векторов (больше или равно).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(Vector4<TNumber> left, Vector4<TNumber> right)
        {
            return left.CompareTo(right) >= 0;
        }

        /// <summary>
        /// Обратный вектор.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector4<TNumber> operator -(Vector4<TNumber> vector)
        {
            return new Vector4<TNumber>(-vector.X, -vector.Y, -vector.Z, -vector.W);
        }

        /// <summary>
        /// Унарный плюс.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector4<TNumber> operator +(Vector4<TNumber> vector)
        {
            return vector;
        }
        #endregion

        #region Operators conversion
        /// <summary>
        /// Неявное преобразование в <see cref="System.Numerics.Vector4"/>.
        /// </summary>
        public static implicit operator System.Numerics.Vector4(Vector4<TNumber> vector)
        {
            return new System.Numerics.Vector4(
                float.CreateTruncating(vector.X),
                float.CreateTruncating(vector.Y),
                float.CreateTruncating(vector.Z),
                float.CreateTruncating(vector.W));
        }

        /// <summary>
        /// Явное преобразование из <see cref="System.Numerics.Vector4"/>.
        /// </summary>
        public static explicit operator Vector4<TNumber>(System.Numerics.Vector4 vector)
        {
            return new Vector4<TNumber>(
                TNumber.CreateTruncating(vector.X),
                TNumber.CreateTruncating(vector.Y),
                TNumber.CreateTruncating(vector.Z),
                TNumber.CreateTruncating(vector.W));
        }

        /// <summary>
        /// Явное преобразование в <see cref="Vector3{TNumber}"/> (отбрасывание W).
        /// </summary>
        public static explicit operator Vector3<TNumber>(Vector4<TNumber> vector)
        {
            return new Vector3<TNumber>(vector.X, vector.Y, vector.Z);
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Неявное преобразование в <see cref="UnityEngine.Vector4"/>.
        /// </summary>
        public static implicit operator UnityEngine.Vector4(Vector4<TNumber> vector)
        {
            return new UnityEngine.Vector4(
                float.CreateTruncating(vector.X),
                float.CreateTruncating(vector.Y),
                float.CreateTruncating(vector.Z),
                float.CreateTruncating(vector.W));
        }

        /// <summary>
        /// Явное преобразование из <see cref="UnityEngine.Vector4"/>.
        /// </summary>
        public static explicit operator Vector4<TNumber>(UnityEngine.Vector4 vector)
        {
            return new Vector4<TNumber>(
                TNumber.CreateTruncating(vector.X),
                TNumber.CreateTruncating(vector.Y),
                TNumber.CreateTruncating(vector.Z),
                TNumber.CreateTruncating(vector.W));
        }

        /// <summary>
        /// Явное преобразование в <see cref="UnityEngine.Vector3"/> (отбрасывание W).
        /// </summary>
        public static explicit operator UnityEngine.Vector3(Vector4<TNumber> vector)
        {
            return new UnityEngine.Vector3(
                float.CreateTruncating(vector.X),
                float.CreateTruncating(vector.Y),
                float.CreateTruncating(vector.Z));
        }
#endif
        #endregion

        #region Indexer
        /// <summary>
        /// Доступ к компонентам вектора по индексу (0 — X, 1 — Y, 2 — Z, 3 — W).
        /// </summary>
        /// <param name="index">Индекс компонента.</param>
        /// <returns>Компонент вектора.</returns>
        public TNumber this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => index switch
            {
                0 => X,
                1 => Y,
                2 => Z,
                3 => W,
                _ => throw new ArgumentOutOfRangeException(nameof(index), "Индекс компонента Vector4 должен быть в диапазоне [0..3].")
            };
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает копию вектора с измененной координатой X.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector4<TNumber> WithX(TNumber x) => new(x, Y, Z, W);

        /// <summary>
        /// Возвращает копию вектора с измененной координатой Y.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector4<TNumber> WithY(TNumber y) => new(X, y, Z, W);

        /// <summary>
        /// Возвращает копию вектора с измененной координатой Z.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector4<TNumber> WithZ(TNumber z) => new(X, Y, z, W);

        /// <summary>
        /// Возвращает копию вектора с измененной координатой W.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector4<TNumber> WithW(TNumber w) => new(X, Y, Z, w);

        /// <summary>
        /// Возвращает вектор, смещенный на заданные приращения.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector4<TNumber> Offset(TNumber dx, TNumber dy, TNumber dz, TNumber dw) => new(X + dx, Y + dy, Z + dz, W + dw);

        /// <summary>
        /// Возвращает вектор, смещенный на заданный вектор.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector4<TNumber> Offset(in Vector4<TNumber> delta) => new(X + delta.X, Y + delta.Y, Z + delta.Z, W + delta.W);

        /// <summary>
        /// Вычисление расстояния до указанного вектора.
        /// </summary>
        /// <param name="vector">Целевой вектор.</param>
        /// <returns>Расстояние до вектора.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber Distance(in Vector4<TNumber> vector)
        {
            return Distance(in this, in vector);
        }

        /// <summary>
        /// Вычисление квадрата расстояния до указанного вектора.
        /// </summary>
        /// <param name="vector">Целевой вектор.</param>
        /// <returns>Квадрат расстояния до вектора.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber SqrDistance(in Vector4<TNumber> vector)
        {
            return SqrDistance(in this, in vector);
        }

        /// <summary>
        /// Вычисление скалярного произведения с указанным вектором.
        /// </summary>
        /// <param name="vector">Второй вектор.</param>
        /// <returns>Скалярное произведение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber Dot(in Vector4<TNumber> vector)
        {
            return Dot(in this, in vector);
        }

        /// <summary>
        /// Полная трансформация четырехмерного вектора матрицей 4x4 (Lotus.Maths).
        /// </summary>
        public Vector4<TNumber> Transform(in Matrix4x4<TNumber> matrix)
        {
            var x = double.CreateChecked(X);
            var y = double.CreateChecked(Y);
            var z = double.CreateChecked(Z);
            var w = double.CreateChecked(W);

            var m11 = double.CreateChecked(matrix.M11);
            var m12 = double.CreateChecked(matrix.M12);
            var m13 = double.CreateChecked(matrix.M13);
            var m14 = double.CreateChecked(matrix.M14);

            var m21 = double.CreateChecked(matrix.M21);
            var m22 = double.CreateChecked(matrix.M22);
            var m23 = double.CreateChecked(matrix.M23);
            var m24 = double.CreateChecked(matrix.M24);

            var m31 = double.CreateChecked(matrix.M31);
            var m32 = double.CreateChecked(matrix.M32);
            var m33 = double.CreateChecked(matrix.M33);
            var m34 = double.CreateChecked(matrix.M34);

            var m41 = double.CreateChecked(matrix.M41);
            var m42 = double.CreateChecked(matrix.M42);
            var m43 = double.CreateChecked(matrix.M43);
            var m44 = double.CreateChecked(matrix.M44);

            return new Vector4<TNumber>(
                TNumber.CreateChecked((x * m11) + (y * m21) + (z * m31) + (w * m41)),
                TNumber.CreateChecked((x * m12) + (y * m22) + (z * m32) + (w * m42)),
                TNumber.CreateChecked((x * m13) + (y * m23) + (z * m33) + (w * m43)),
                TNumber.CreateChecked((x * m14) + (y * m24) + (z * m34) + (w * m44)));
        }

        /// <summary>
        /// Полная трансформация четырехмерного вектора матрицей <see cref="System.Numerics.Matrix4x4"/>.
        /// </summary>
        public Vector4<TNumber> Transform(in Matrix4x4 matrix)
        {
            var x = double.CreateChecked(X);
            var y = double.CreateChecked(Y);
            var z = double.CreateChecked(Z);
            var w = double.CreateChecked(W);

            return new Vector4<TNumber>(
                TNumber.CreateChecked((x * matrix.M11) + (y * matrix.M21) + (z * matrix.M31) + (w * matrix.M41)),
                TNumber.CreateChecked((x * matrix.M12) + (y * matrix.M22) + (z * matrix.M32) + (w * matrix.M42)),
                TNumber.CreateChecked((x * matrix.M13) + (y * matrix.M23) + (z * matrix.M33) + (w * matrix.M43)),
                TNumber.CreateChecked((x * matrix.M14) + (y * matrix.M24) + (z * matrix.M34) + (w * matrix.M44)));
        }

        /// <summary>
        /// Перспективная проекция однородных координат в трехмерный вектор (деление X, Y, Z на W).
        /// </summary>
        /// <returns>Трехмерный вектор (X/W, Y/W, Z/W) или (X, Y, Z), если W близко к нулю.</returns>
        public Vector3<TNumber> ProjectToVector3()
        {
            var w = double.CreateChecked(W);
            if (Math.Abs(w) <= XMathConstants.ZeroTolerance_D)
            {
                return new Vector3<TNumber>(X, Y, Z);
            }

            var invW = 1.0 / w;
            return new Vector3<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(X) * invW),
                TNumber.CreateChecked(double.CreateChecked(Y) * invW),
                TNumber.CreateChecked(double.CreateChecked(Z) * invW));
        }

        /// <summary>
        /// Аппроксимация равенства значений векторов.
        /// </summary>
        /// <param name="other">Сравниваемый вектор.</param>
        /// <param name="epsilon">Допустимая погрешность.</param>
        /// <returns>Статус равенства значений векторов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Vector4<TNumber> other, TNumber epsilon)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Сериализация вектора в строку формата "X;Y;Z;W".
        /// </summary>
        /// <returns>Строка данных.</returns>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{X};{Y};{Z};{W}");
        }

        /// <summary>
        /// Деконструкция вектора на компоненты.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Deconstruct(out TNumber x, out TNumber y, out TNumber z, out TNumber w)
        {
            x = X;
            y = Y;
            z = Z;
            w = W;
        }
        #endregion

        #region Convert methods
        /// <summary>
        /// Преобразование в вектор другого числового типа.
        /// </summary>
        /// <typeparam name="TTarget">Целевой числовой тип.</typeparam>
        /// <returns>Четырехмерный вектор целевого типа.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector4<TTarget> Cast<TTarget>() where TTarget : unmanaged, INumber<TTarget>
        {
            return new Vector4<TTarget>(
                TTarget.CreateTruncating(X),
                TTarget.CreateTruncating(Y),
                TTarget.CreateTruncating(Z),
                TTarget.CreateTruncating(W));
        }

        /// <summary>
        /// Преобразование в трехмерный вектор (X, Y, Z) без деления на W.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> ToVector3() => new(X, Y, Z);

        /// <summary>
        /// Преобразование в двухмерный вектор (X, Y).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> ToVector2() => new(X, Y);
        #endregion
    }
    /**@}*/
}