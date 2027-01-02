using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;
using Lotus.Maths.Extensions;

namespace Lotus.Maths
{
    /** \addtogroup MathGeometry2D
    *@{*/
    /// <summary>
    /// Двухмерный вектор.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип компоненты вектора.</typeparam>
    /// <remarks>
    /// Неизменяемая обобщённая реализация двухмерного вектора на базе Generic Math,
    /// представляющая собой базовую математическую сущность в двухмерном пространстве.
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    [JsonConverter(typeof(Vector2JsonConverterFactory))]
    public readonly struct Vector2<TNumber> : IEquatable<Vector2<TNumber>>, IComparable<Vector2<TNumber>>, ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Единичный вектор (1, 1).
        /// </summary>
        public static readonly Vector2<TNumber> One = new(TNumber.One, TNumber.One);

        /// <summary>
        /// Вектор "право" (1, 0).
        /// </summary>
        public static readonly Vector2<TNumber> Right = new(TNumber.One, TNumber.Zero);

        /// <summary>
        /// Вектор "влево" (-1, 0).
        /// </summary>
        public static readonly Vector2<TNumber> Left = new(-TNumber.One, TNumber.Zero);

        /// <summary>
        /// Вектор "вверх" (0, 1).
        /// </summary>
        public static readonly Vector2<TNumber> Up = new(TNumber.Zero, TNumber.One);

        /// <summary>
        /// Вектор "вниз" (0, -1).
        /// </summary>
        public static readonly Vector2<TNumber> Down = new(TNumber.Zero, -TNumber.One);

        /// <summary>
        /// Нулевой вектор (0, 0).
        /// </summary>
        public static readonly Vector2<TNumber> Zero = new(TNumber.Zero, TNumber.Zero);
        #endregion

        #region Static fields
        /// <summary>
        /// Текстовый формат отображения параметров вектора.
        /// </summary>
        public static string ToStringFormat = "X = {0:0.00}; Y = {1:0.00}";

        /// <summary>
        /// Текстовый формат отображения только значений параметров вектора.
        /// </summary>
        public static string ToStringFormatValue = "{0:0.00}; {1:0.00}";
        #endregion

        #region Static methods
        /// <summary>
        /// Косинус угла между векторами.
        /// </summary>
        /// <param name="from">Начальный вектор.</param>
        /// <param name="to">Конечный вектор.</param>
        /// <returns>Косинус угла в диапазоне [-1, 1].</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber Cos(in Vector2<TNumber> from, in Vector2<TNumber> to)
        {
            var ll = from.Length * to.Length;
            if (ll.IsZeroWithTolerance())
            {
                return TNumber.Zero;
            }

            var dot = double.CreateChecked(Dot(in from, in to));
            return TNumber.CreateChecked(Math.Clamp(dot / double.CreateChecked(ll), -1.0, 1.0));
        }

        /// <summary>
        /// Угол между двумя векторами (в градусах).
        /// </summary>
        /// <param name="from">Начальный вектор.</param>
        /// <param name="to">Конечный вектор.</param>
        /// <returns>Угол в градусах в диапазоне [0, 180].</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double AngleDegrees(in Vector2<TNumber> from, in Vector2<TNumber> to)
        {
            var cos = Cos(in from, in to);
            return Math.Acos(double.CreateChecked(cos)) * (180.0 / Math.PI);
        }

        /// <summary>
        /// Расстояние между двумя векторами.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Расстояние между двумя векторами.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber Distance(in Vector2<TNumber> a, in Vector2<TNumber> b)
        {
            var dx = double.CreateChecked(b.X) - double.CreateChecked(a.X);
            var dy = double.CreateChecked(b.Y) - double.CreateChecked(a.Y);
            return TNumber.CreateChecked(Math.Sqrt((dx * dx) + (dy * dy)));
        }

        /// <summary>
        /// Квадрат расстояния между двумя векторами.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Квадрат расстояния между двумя векторами.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber SqrDistance(in Vector2<TNumber> a, in Vector2<TNumber> b)
        {
            var dx = double.CreateChecked(b.X) - double.CreateChecked(a.X);
            var dy = double.CreateChecked(b.Y) - double.CreateChecked(a.Y);
            return TNumber.CreateChecked((dx * dx) + (dy * dy));
        }

        /// <summary>
        /// Скалярное произведение векторов.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Скалярное произведение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber Dot(in Vector2<TNumber> a, in Vector2<TNumber> b)
        {
            return TNumber.CreateChecked(
                (double.CreateChecked(a.X) * double.CreateChecked(b.X)) +
                (double.CreateChecked(a.Y) * double.CreateChecked(b.Y)));
        }

        /// <summary>
        /// Скалярное произведение с перпендикулярным вектором (псевдоскалярное произведение).
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Псевдоскалярное произведение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double DotPerp(in Vector2<TNumber> a, in Vector2<TNumber> b)
        {
            return (double.CreateChecked(a.X) * double.CreateChecked(b.Y)) -
                   (double.CreateChecked(a.Y) * double.CreateChecked(b.X));
        }

        /// <summary>
        /// Линейная интерполяция векторов.
        /// </summary>
        /// <param name="from">Начальный вектор.</param>
        /// <param name="to">Конечный вектор.</param>
        /// <param name="time">Параметр интерполяции (обычно от 0 до 1).</param>
        /// <returns>Интерполированный вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> Lerp(in Vector2<TNumber> from, in Vector2<TNumber> to, double time)
        {
            var fx = double.CreateChecked(from.X);
            var fy = double.CreateChecked(from.Y);
            var tx = double.CreateChecked(to.X);
            var ty = double.CreateChecked(to.Y);

            return new Vector2<TNumber>(
                TNumber.CreateChecked(fx + ((tx - fx) * time)),
                TNumber.CreateChecked(fy + ((ty - fy) * time)));
        }

        /// <summary>
        /// Негативное значение для вектора.
        /// </summary>
        /// <param name="value">Исходный вектор.</param>
        /// <returns>Негативный вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> Negate(in Vector2<TNumber> value)
        {
            return new Vector2<TNumber>(-value.X, -value.Y);
        }

        /// <summary>
        /// Максимальное значение из компонентов векторов.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <param name="result">Результирующий вектор.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Max(in Vector2<TNumber> a, in Vector2<TNumber> b, out Vector2<TNumber> result)
        {
            result = new Vector2<TNumber>(TNumber.Max(a.X, b.X), TNumber.Max(a.Y, b.Y));
        }

        /// <summary>
        /// Максимальное значение из компонентов векторов.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Результирующий вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> Max(in Vector2<TNumber> a, in Vector2<TNumber> b)
        {
            return new Vector2<TNumber>(TNumber.Max(a.X, b.X), TNumber.Max(a.Y, b.Y));
        }

        /// <summary>
        /// Минимальное значение из компонентов векторов.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <param name="result">Результирующий вектор.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Min(in Vector2<TNumber> a, in Vector2<TNumber> b, out Vector2<TNumber> result)
        {
            result = new Vector2<TNumber>(TNumber.Min(a.X, b.X), TNumber.Min(a.Y, b.Y));
        }

        /// <summary>
        /// Минимальное значение из компонентов векторов.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <returns>Результирующий вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> Min(in Vector2<TNumber> a, in Vector2<TNumber> b)
        {
            return new Vector2<TNumber>(TNumber.Min(a.X, b.X), TNumber.Min(a.Y, b.Y));
        }

        /// <summary>
        /// Отражение вектора относительно нормали.
        /// </summary>
        /// <param name="vector">Исходный вектор.</param>
        /// <param name="normal">Вектор нормали.</param>
        /// <param name="result">Результирующий вектор.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Reflect(in Vector2<TNumber> vector, in Vector2<TNumber> normal, out Vector2<TNumber> result)
        {
            var vx = double.CreateChecked(vector.X);
            var vy = double.CreateChecked(vector.Y);
            var nx = double.CreateChecked(normal.X);
            var ny = double.CreateChecked(normal.Y);
            var dot = (vx * nx) + (vy * ny);

            result = new Vector2<TNumber>(
                TNumber.CreateChecked(vx - (2.0 * dot * nx)),
                TNumber.CreateChecked(vy - (2.0 * dot * ny)));
        }

        /// <summary>
        /// Отражение вектора относительно нормали.
        /// </summary>
        /// <param name="vector">Исходный вектор.</param>
        /// <param name="normal">Вектор нормали.</param>
        /// <returns>Результирующий вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> Reflect(in Vector2<TNumber> vector, in Vector2<TNumber> normal)
        {
            Reflect(in vector, in normal, out var result);
            return result;
        }

        /// <summary>
        /// Аппроксимация равенства значений векторов.
        /// </summary>
        /// <param name="a">Первый вектор.</param>
        /// <param name="b">Второй вектор.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Статус равенства значений.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Vector2<TNumber> a, in Vector2<TNumber> b, double epsilon = 0.001)
        {
            return Math.Abs(double.CreateChecked(a.X) - double.CreateChecked(b.X)) < epsilon &&
                   Math.Abs(double.CreateChecked(a.Y) - double.CreateChecked(b.Y)) < epsilon;
        }

        /// <summary>
        /// Десериализация двухмерного вектора из строки.
        /// </summary>
        /// <param name="data">Строка данных формата "X;Y".</param>
        /// <returns>Двухмерный вектор.</returns>
        public static Vector2<TNumber> DeserializeFromString(ReadOnlySpan<char> data)
        {
            if (data.IsEmpty)
            {
                return Zero;
            }

            var separatorIndex = data.IndexOf(';');
            if (separatorIndex < 0)
            {
                throw new FormatException($"Некорректный формат строки вектора: '{data}'. Ожидался разделитель ';'.");
            }

            var xSpan = data[..separatorIndex].Trim();
            var ySpan = data[(separatorIndex + 1)..].Trim();

            var x = TNumber.Parse(xSpan, NumberStyles.Any, CultureInfo.InvariantCulture);
            var y = TNumber.Parse(ySpan, NumberStyles.Any, CultureInfo.InvariantCulture);

            return new Vector2<TNumber>(x, y);
        }
        #endregion

        #region Fields
        /// <summary>
        /// Компонента X.
        /// </summary>
        public readonly TNumber X;

        /// <summary>
        /// Компонента Y.
        /// </summary>
        public readonly TNumber Y;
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
                return TNumber.CreateChecked((x * x) + (y * y));
            }
        }

        /// <summary>
        /// Длина вектора.
        /// </summary>
        public TNumber Length
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.CreateChecked(Math.Sqrt(double.CreateChecked(SqrLength)));
        }

        /// <summary>
        /// Нормализованный вектор (возвращает <see cref="Zero"/>, если длина близка к нулю).
        /// </summary>
        public Vector2<TNumber> Normalized
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var lenSqr = double.CreateChecked(SqrLength);
                if (lenSqr <= XMathConstants.ZeroToleranceSqr_D)
                {
                    return Zero;
                }

                var invLength = 1.0 / Math.Sqrt(lenSqr);
                return new Vector2<TNumber>(
                    TNumber.CreateChecked(double.CreateChecked(X) * invLength),
                    TNumber.CreateChecked(double.CreateChecked(Y) * invLength));
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует вектор указанными параметрами.
        /// </summary>
        /// <param name="x">X - координата.</param>
        /// <param name="y">Y - координата.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2(TNumber x, TNumber y)
        {
            X = x;
            Y = y;
        }

        /// <summary>
        /// Конструктор инициализирует вектор указанным вектором.
        /// </summary>
        /// <param name="source">Вектор.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2(Vector2<TNumber> source)
        {
            X = source.X;
            Y = source.Y;
        }

        /// <summary>
        /// Конструктор инициализирует вектор из <see cref="System.Numerics.Vector2"/>.
        /// </summary>
        /// <param name="source">Вектор System.Numerics.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2(System.Numerics.Vector2 source)
        {
            X = TNumber.CreateChecked(source.X);
            Y = TNumber.CreateChecked(source.Y);
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конструктор инициализирует вектор из <see cref="UnityEngine.Vector2"/>.
        /// </summary>
        /// <param name="source">Вектор UnityEngine.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2(UnityEngine.Vector2 source)
        {
            X = TNumber.CreateChecked(source.x);
            Y = TNumber.CreateChecked(source.y);
        }

        /// <summary>
        /// Конструктор инициализирует вектор из <see cref="UnityEngine.Vector2Int"/>.
        /// </summary>
        /// <param name="source">Целочисленный вектор UnityEngine.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2(UnityEngine.Vector2Int source)
        {
            X = TNumber.CreateChecked(source.x);
            Y = TNumber.CreateChecked(source.y);
        }
#endif
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет, равен ли текущий объект другому объекту того же типа.
        /// </summary>
        /// <param name="obj">Сравниваемый объект.</param>
        /// <returns>Статус равенства объектов.</returns>
        public override bool Equals(object? obj)
        {
            return obj is Vector2<TNumber> vector && Equals(vector);
        }

        /// <summary>
        /// Проверка равенства векторов по значению.
        /// </summary>
        /// <param name="other">Сравниваемый вектор.</param>
        /// <returns>Статус равенства векторов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Vector2<TNumber> other)
        {
            return X == other.X && Y == other.Y;
        }

        /// <summary>
        /// Лексикографическое сравнение векторов для упорядочивания.
        /// </summary>
        /// <param name="other">Сравниваемый вектор.</param>
        /// <returns>Отрицательное число, ноль или положительное число.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Vector2<TNumber> other)
        {
            var cmpX = X.CompareTo(other.X);
            return cmpX != 0 ? cmpX : Y.CompareTo(other.Y);
        }

        /// <summary>
        /// Получение хеш-кода вектора.
        /// </summary>
        /// <returns>Хеш-код вектора.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление вектора с указанием значений координат.</returns>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormat, X, Y);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        /// <param name="format">Формат отображения.</param>
        /// <param name="formatProvider">Провайдер форматирования.</param>
        /// <returns>Текстовое представление вектора.</returns>
        public string ToString(string? format, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.InvariantCulture;
            return $"X = {X.ToString(format, provider)}; Y = {Y.ToString(format, provider)}";
        }

        /// <summary>
        /// Форматирование вектора в буфер символов без аллокаций.
        /// </summary>
        /// <param name="destination">Буфер для результата.</param>
        /// <param name="charsWritten">Количество записанных символов.</param>
        /// <param name="format">Формат.</param>
        /// <param name="provider">Поставщик формата.</param>
        /// <returns>Результат форматирования.</returns>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null)
        {
            var fmtProvider = provider ?? CultureInfo.InvariantCulture;
            return destination.TryWrite(fmtProvider, $"X = {X.ToString(format.IsEmpty ? null : format.ToString(), fmtProvider)}; Y = {Y.ToString(format.IsEmpty ? null : format.ToString(), fmtProvider)}", out charsWritten);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений координат.
        /// </summary>
        /// <returns>Текстовое представление значений координат.</returns>
        public string ToStringValue()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormatValue, X, Y);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений координат с указанным форматом.
        /// </summary>
        /// <param name="format">Формат отображения компонентов вектора.</param>
        /// <returns>Текстовое представление значений координат.</returns>
        public string ToStringValue(string format)
        {
            var provider = CultureInfo.InvariantCulture;
            return $"{X.ToString(format, provider)}; {Y.ToString(format, provider)}";
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сложение векторов.
        /// </summary>
        /// <param name="left">Первый вектор.</param>
        /// <param name="right">Второй вектор.</param>
        /// <returns>Результат сложения векторов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> operator +(Vector2<TNumber> left, Vector2<TNumber> right)
        {
            return new Vector2<TNumber>(left.X + right.X, left.Y + right.Y);
        }

        /// <summary>
        /// Вычитание векторов.
        /// </summary>
        /// <param name="left">Первый вектор.</param>
        /// <param name="right">Второй вектор.</param>
        /// <returns>Результат вычитания векторов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> operator -(Vector2<TNumber> left, Vector2<TNumber> right)
        {
            return new Vector2<TNumber>(left.X - right.X, left.Y - right.Y);
        }

        /// <summary>
        /// Умножение вектора на скаляр.
        /// </summary>
        /// <param name="vector">Вектор.</param>
        /// <param name="scalar">Скаляр.</param>
        /// <returns>Результат умножения вектора на скаляр.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> operator *(Vector2<TNumber> vector, TNumber scalar)
        {
            return new Vector2<TNumber>(vector.X * scalar, vector.Y * scalar);
        }

        /// <summary>
        /// Умножение скаляра на вектор.
        /// </summary>
        /// <param name="scalar">Скаляр.</param>
        /// <param name="vector">Вектор.</param>
        /// <returns>Результат умножения скаляра на вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> operator *(TNumber scalar, Vector2<TNumber> vector)
        {
            return new Vector2<TNumber>(vector.X * scalar, vector.Y * scalar);
        }

        /// <summary>
        /// Умножение вектора на скаляр типа <see cref="double"/>.
        /// </summary>
        /// <param name="vector">Вектор.</param>
        /// <param name="scalar">Скаляр.</param>
        /// <returns>Результат умножения вектора на скаляр типа <see cref="double"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> operator *(Vector2<TNumber> vector, double scalar)
        {
            return new Vector2<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(vector.X) * scalar),
                TNumber.CreateChecked(double.CreateChecked(vector.Y) * scalar));
        }

        /// <summary>
        /// Умножение скаляра типа <see cref="double"/> на вектор.
        /// </summary>
        /// <param name="scalar">Скаляр.</param>
        /// <param name="vector">Вектор.</param>
        /// <returns>Результат умножения скаляра типа <see cref="double"/> на вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> operator *(double scalar, Vector2<TNumber> vector)
        {
            return vector * scalar;
        }

        /// <summary>
        /// Деление вектора на скаляр.
        /// </summary>
        /// <param name="vector">Вектор.</param>
        /// <param name="scalar">Скаляр.</param>
        /// <returns>Результат деления вектора на скаляр.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> operator /(Vector2<TNumber> vector, TNumber scalar)
        {
            return new Vector2<TNumber>(vector.X / scalar, vector.Y / scalar);
        }

        /// <summary>
        /// Деление вектора на скаляр типа <see cref="double"/>.
        /// </summary>
        /// <param name="vector">Вектор.</param>
        /// <param name="scalar">Скаляр.</param>
        /// <returns>Результат деления вектора на скаляр типа <see cref="double"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> operator /(Vector2<TNumber> vector, double scalar)
        {
            var invScalar = 1.0 / scalar;
            return new Vector2<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(vector.X) * invScalar),
                TNumber.CreateChecked(double.CreateChecked(vector.Y) * invScalar));
        }

        /// <summary>
        /// Скалярное произведение векторов.
        /// </summary>
        /// <param name="left">Первый вектор.</param>
        /// <param name="right">Второй вектор.</param>
        /// <returns>Результат скалярного произведения векторов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TNumber operator *(Vector2<TNumber> left, Vector2<TNumber> right)
        {
            return Dot(in left, in right);
        }

        /// <summary>
        /// Умножение вектора на матрицу трансформации <see cref="Matrix3x2"/> (с учётом переноса).
        /// </summary>
        /// <param name="vector">Вектор.</param>
        /// <param name="matrix">Матрица трансформации.</param>
        /// <returns>Результат умножения вектора на матрицу трансформации <see cref="Matrix3x2"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> operator *(Vector2<TNumber> vector, Matrix3x2 matrix)
        {
            var vx = double.CreateChecked(vector.X);
            var vy = double.CreateChecked(vector.Y);

            return new Vector2<TNumber>(
                TNumber.CreateChecked((vx * matrix.M11) + (vy * matrix.M21) + matrix.M31),
                TNumber.CreateChecked((vx * matrix.M12) + (vy * matrix.M22) + matrix.M32));
        }

        /// <summary>
        /// Умножение вектора на матрицу трансформации <see cref="Matrix4x4"/> (с учётом переноса).
        /// </summary>
        /// <param name="vector">Вектор.</param>
        /// <param name="matrix">Матрица трансформации.</param>
        /// <returns>Результат умножения вектора на матрицу трансформации <see cref="Matrix4x4"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> operator *(Vector2<TNumber> vector, Matrix4x4 matrix)
        {
            var vx = double.CreateChecked(vector.X);
            var vy = double.CreateChecked(vector.Y);

            return new Vector2<TNumber>(
                TNumber.CreateChecked((vx * matrix.M11) + (vy * matrix.M21) + matrix.M41),
                TNumber.CreateChecked((vx * matrix.M12) + (vy * matrix.M22) + matrix.M42));
        }

        /// <summary>
        /// Сравнение векторов на равенство.
        /// </summary>
        /// <param name="left">Первый вектор.</param>
        /// <param name="right">Второй вектор.</param>
        /// <returns>Результат сравнения векторов на равенство.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Vector2<TNumber> left, Vector2<TNumber> right)
        {
            return left.X == right.X && left.Y == right.Y;
        }

        /// <summary>
        /// Сравнение векторов на неравенство.
        /// </summary>
        /// <param name="left">Первый вектор.</param>
        /// <param name="right">Второй вектор.</param>
        /// <returns>Результат сравнения векторов на неравенство.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Vector2<TNumber> left, Vector2<TNumber> right)
        {
            return left.X != right.X || left.Y != right.Y;
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше".
        /// </summary>
        /// <param name="left">Первый вектор.</param>
        /// <param name="right">Второй вектор.</param>
        /// <returns>Результат лексикографического сравнения "меньше".</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Vector2<TNumber> left, Vector2<TNumber> right)
        {
            return left.X < right.X || (left.X == right.X && left.Y < right.Y);
        }

        /// <summary>
        /// Лексикографическое сравнение "больше".
        /// </summary>
        /// <param name="left">Первый вектор.</param>
        /// <param name="right">Второй вектор.</param>
        /// <returns>Результат лексикографического сравнения "больше".</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Vector2<TNumber> left, Vector2<TNumber> right)
        {
            return left.X > right.X || (left.X == right.X && left.Y > right.Y);
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше или равно".
        /// </summary>
        /// <param name="left">Первый вектор.</param>
        /// <param name="right">Второй вектор.</param>
        /// <returns>Результат лексикографического сравнения "меньше или равно".</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Vector2<TNumber> left, Vector2<TNumber> right)
        {
            return left.X < right.X || (left.X == right.X && left.Y <= right.Y);
        }

        /// <summary>
        /// Лексикографическое сравнение "больше или равно".
        /// </summary>
        /// <param name="left">Первый вектор.</param>
        /// <param name="right">Второй вектор.</param>
        /// <returns>Результат лексикографического сравнения "больше или равно".</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(Vector2<TNumber> left, Vector2<TNumber> right)
        {
            return left.X > right.X || (left.X == right.X && left.Y >= right.Y);
        }

        /// <summary>
        /// Обратный вектор.
        /// </summary>
        /// <param name="vector">Вектор.</param>
        /// <returns>Обратный вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2<TNumber> operator -(Vector2<TNumber> vector)
        {
            return new Vector2<TNumber>(-vector.X, -vector.Y);
        }
        #endregion

        #region Operators conversion
        /// <summary>
        /// Неявное преобразование в <see cref="System.Numerics.Vector2"/>.
        /// </summary>
        /// <param name="vector">Вектор.</param>
        /// <returns>Результат неявного преобразования в стандартный вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator System.Numerics.Vector2(Vector2<TNumber> vector)
        {
            return new System.Numerics.Vector2(float.CreateChecked(vector.X), float.CreateChecked(vector.Y));
        }

        /// <summary>
        /// Явное преобразование из <see cref="System.Numerics.Vector2"/>.
        /// </summary>
        /// <param name="vector">Стандартный вектор.</param>
        /// <returns>Результат явного преобразования из стандартного вектора.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Vector2<TNumber>(System.Numerics.Vector2 vector)
        {
            return new Vector2<TNumber>(TNumber.CreateChecked(vector.X), TNumber.CreateChecked(vector.Y));
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Неявное преобразование в <see cref="UnityEngine.Vector2"/>.
        /// </summary>
        /// <param name="vector">Вектор.</param>
        /// <returns>Результат неявного преобразования в вектор <see cref="UnityEngine.Vector2"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator UnityEngine.Vector2(Vector2<TNumber> vector)
        {
            return new UnityEngine.Vector2(float.CreateChecked(vector.X), float.CreateChecked(vector.Y));
        }

        /// <summary>
        /// Явное преобразование из <see cref="UnityEngine.Vector2"/>.
        /// </summary>
        /// <param name="vector">Вектор <see cref="UnityEngine.Vector2"/>.</param>
        /// <returns>Результат явного преобразования из вектора <see cref="UnityEngine.Vector2"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Vector2<TNumber>(UnityEngine.Vector2 vector)
        {
            return new Vector2<TNumber>(TNumber.CreateChecked(vector.x), TNumber.CreateChecked(vector.y));
        }

        /// <summary>
        /// Явное преобразование из <see cref="UnityEngine.Vector2Int"/>.
        /// </summary>
        /// <param name="vector">Вектор <see cref="UnityEngine.Vector2Int"/>.</param>
        /// <returns>Результат явного преобразования из вектора <see cref="UnityEngine.Vector2Int"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Vector2<TNumber>(UnityEngine.Vector2Int vector)
        {
            return new Vector2<TNumber>(TNumber.CreateChecked(vector.x), TNumber.CreateChecked(vector.y));
        }
#endif
        #endregion

        #region Indexer
        /// <summary>
        /// Доступ к компонентам вектора по индексу (0 — X, 1 — Y).
        /// </summary>
        /// <param name="index">Индекс компонента.</param>
        /// <returns>Компонента вектора.</returns>
        public TNumber this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => index switch
            {
                0 => X,
                1 => Y,
                _ => throw new ArgumentOutOfRangeException(nameof(index), "Индекс компонента Vector2 должен быть 0 или 1.")
            };
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает копию вектора с изменённой компонентой X.
        /// </summary>
        /// <param name="x">Новая компонента X.</param>
        /// <returns>Копия вектора с изменённой компонентой X.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> WithX(TNumber x) => new(x, Y);

        /// <summary>
        /// Возвращает копию вектора с изменённой компонентой Y.
        /// </summary>
        /// <param name="y">Новая компонента Y.</param>
        /// <returns>Копия вектора с изменённой компонентой Y.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> WithY(TNumber y) => new(X, y);

        /// <summary>
        /// Возвращает вектор, смещённый на заданные значения.
        /// </summary>
        /// <param name="dx">Сдвиг по X.</param>
        /// <param name="dy">Сдвиг по Y.</param>
        /// <returns>Вектор, смещённый на заданные значения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> Offset(TNumber dx, TNumber dy) => new(X + dx, Y + dy);

        /// <summary>
        /// Вычисление расстояния до другого вектора.
        /// </summary>
        /// <param name="vector">Другой вектор.</param>
        /// <returns>Расстояние до другого вектора.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber Distance(in Vector2<TNumber> vector) => Distance(in this, in vector);

        /// <summary>
        /// Вычисление скалярного произведения с другим вектором.
        /// </summary>
        /// <param name="vector">Другой вектор.</param>
        /// <returns>Скалярное произведение с другим вектором.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber Dot(in Vector2<TNumber> vector) => Dot(in this, in vector);

        /// <summary>
        /// Вычисление псевдоскалярного произведения с другим вектором.
        /// </summary>
        /// <param name="vector">Другой вектор.</param>
        /// <returns>Псевдоскалярное произведение с другим вектором.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public double DotPerp(in Vector2<TNumber> vector) => DotPerp(in this, in vector);

        /// <summary>
        /// Аппроксимация равенства значений векторов.
        /// </summary>
        /// <param name="other">Другой вектор.</param>
        /// <param name="epsilon">Порог погрешности.</param>
        /// <returns>Результат аппроксимации равенства значений векторов.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Vector2<TNumber> other, double epsilon = 0.001) => Approximately(in this, in other, epsilon);

        /// <summary>
        /// Трансформация вектора как точки с помощью матрицы <see cref="Matrix3x2"/>.
        /// </summary>
        /// <param name="matrix">Матрица трансформации.</param>
        /// <returns>Результат трансформации вектора как точки с помощью матрицы <see cref="Matrix3x2"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> TransformAsPoint(in Matrix3x2 matrix)
        {
            var vx = double.CreateChecked(X);
            var vy = double.CreateChecked(Y);

            return new Vector2<TNumber>(
                TNumber.CreateChecked((vx * matrix.M11) + (vy * matrix.M21) + matrix.M31),
                TNumber.CreateChecked((vx * matrix.M12) + (vy * matrix.M22) + matrix.M32));
        }

        /// <summary>
        /// Трансформация вектора как точки с помощью матрицы <see cref="Matrix3x2{TNumber}"/>.
        /// </summary>
        /// <param name="matrix">Матрица трансформации.</param>
        /// <returns>Результат трансформации вектора как точки с помощью матрицы <see cref="Matrix3x2{TNumber}"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> TransformAsPoint(in Matrix3x2<TNumber> matrix)
        {
            var vx = double.CreateChecked(X);
            var vy = double.CreateChecked(Y);
            var m11 = double.CreateChecked(matrix.M11);
            var m12 = double.CreateChecked(matrix.M12);
            var m21 = double.CreateChecked(matrix.M21);
            var m22 = double.CreateChecked(matrix.M22);
            var m31 = double.CreateChecked(matrix.M31);
            var m32 = double.CreateChecked(matrix.M32);

            return new Vector2<TNumber>(
                TNumber.CreateChecked((vx * m11) + (vy * m21) + m31),
                TNumber.CreateChecked((vx * m12) + (vy * m22) + m32));
        }

        /// <summary>
        /// Трансформация вектора как направления с помощью матрицы <see cref="Matrix3x2"/> (без учёта переноса).
        /// </summary>
        /// <param name="matrix">Матрица трансформации.</param>
        /// <returns>Результат трансформации вектора как направления с помощью матрицы <see cref="Matrix3x2"/> (без учёта переноса).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> TransformAsVector(in Matrix3x2 matrix)
        {
            var vx = double.CreateChecked(X);
            var vy = double.CreateChecked(Y);

            return new Vector2<TNumber>(
                TNumber.CreateChecked((vx * matrix.M11) + (vy * matrix.M21)),
                TNumber.CreateChecked((vx * matrix.M12) + (vy * matrix.M22)));
        }

        /// <summary>
        /// Трансформация вектора как направления с помощью матрицы <see cref="Matrix3x2{TNumber}"/> (без учёта переноса).
        /// </summary>
        /// <param name="matrix">Матрица трансформации.</param>
        /// <returns>Результат трансформации вектора как направления с помощью матрицы <see cref="Matrix3x2{TNumber}"/> (без учёта переноса).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> TransformAsVector(in Matrix3x2<TNumber> matrix)
        {
            var vx = double.CreateChecked(X);
            var vy = double.CreateChecked(Y);
            var m11 = double.CreateChecked(matrix.M11);
            var m12 = double.CreateChecked(matrix.M12);
            var m21 = double.CreateChecked(matrix.M21);
            var m22 = double.CreateChecked(matrix.M22);

            return new Vector2<TNumber>(
                TNumber.CreateChecked((vx * m11) + (vy * m21)),
                TNumber.CreateChecked((vx * m12) + (vy * m22)));
        }

        /// <summary>
        /// Трансформация вектора как точки с помощью матрицы <see cref="Matrix4x4"/>.
        /// </summary>
        /// <param name="matrix">Матрица трансформации.</param>
        /// <returns>Результат трансформации вектора как точки с помощью матрицы <see cref="Matrix4x4"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> TransformAsPoint(in Matrix4x4 matrix)
        {
            var vx = double.CreateChecked(X);
            var vy = double.CreateChecked(Y);

            return new Vector2<TNumber>(
                TNumber.CreateChecked((vx * matrix.M11) + (vy * matrix.M21) + matrix.M41),
                TNumber.CreateChecked((vx * matrix.M12) + (vy * matrix.M22) + matrix.M42));
        }

        /// <summary>
        /// Трансформация вектора как направления с помощью матрицы <see cref="Matrix4x4"/> (без учёта переноса).
        /// </summary>
        /// <param name="matrix">Матрица трансформации.</param>
        /// <returns>Результат трансформации вектора как направления с помощью матрицы <see cref="Matrix4x4"/> (без учёта переноса).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> TransformAsVector(in Matrix4x4 matrix)
        {
            var vx = double.CreateChecked(X);
            var vy = double.CreateChecked(Y);

            return new Vector2<TNumber>(
                TNumber.CreateChecked((vx * matrix.M11) + (vy * matrix.M21)),
                TNumber.CreateChecked((vx * matrix.M12) + (vy * matrix.M22)));
        }

        /// <summary>
        /// Возвращение перпендикулярного вектора, повёрнутого против часовой стрелки (-Y, X).
        /// </summary>
        /// <returns>Перпендикулярный вектор, повёрнутый против часовой стрелки (-Y, X).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> PerpToCCW()
        {
            return new Vector2<TNumber>(-Y, X);
        }

        /// <summary>
        /// Возвращение перпендикулярного вектора, повёрнутого по часовой стрелке (Y, -X).
        /// </summary>
        /// <returns>Перпендикулярный вектор, повёрнутый по часовой стрелке (Y, -X).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> PerpToCW()
        {
            return new Vector2<TNumber>(Y, -X);
        }

        /// <summary>
        /// Возвращение единичного перпендикулярного вектора, повёрнутого против часовой стрелки.
        /// </summary>
        /// <returns>Единичный перпендикулярный вектор, повёрнутый против часовой стрелки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> UnitPerpToCCW()
        {
            return PerpToCCW().Normalized;
        }

        /// <summary>
        /// Возвращение единичного перпендикулярного вектора, повёрнутого по часовой стрелке.
        /// </summary>
        /// <returns>Единичный перпендикулярный вектор, повёрнутый по часовой стрелке.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> UnitPerpToCW()
        {
            return PerpToCW().Normalized;
        }

        /// <summary>
        /// Сериализация вектора в строку формата "X;Y".
        /// </summary>
        /// <returns>Строковое представление вектора в формате "X;Y".</returns>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{X};{Y}");
        }
        #endregion

        #region Convert methods
        /// <summary>
        /// Конвертация вектора в другой числовой тип <typeparamref name="TTarget"/>.
        /// </summary>
        /// <typeparam name="TTarget">Тип числа.</typeparam>
        /// <returns>Результат конвертации вектора в другой числовой тип.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TTarget> Cast<TTarget>()
            where TTarget : unmanaged, INumber<TTarget>
        {
            return new Vector2<TTarget>(TTarget.CreateChecked(X), TTarget.CreateChecked(Y));
        }

        /// <summary>
        /// Преобразование в вектор с нулевой Y компонентой (X, 0).
        /// </summary>
        /// <returns>Вектор с нулевой Y компонентой (X, 0).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> ToVector2X()
        {
            return new Vector2<TNumber>(X, TNumber.Zero);
        }

        /// <summary>
        /// Преобразование в вектор с нулевой X компонентой (0, Y).
        /// </summary>
        /// <returns>Вектор с нулевой X компонентой (0, Y).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> ToVector2Y()
        {
            return new Vector2<TNumber>(TNumber.Zero, Y);
        }

        /// <summary>
        /// Преобразование в стандартный вектор <see cref="System.Numerics.Vector2"/>.
        /// </summary>
        /// <returns>Результат преобразования в стандартный вектор <see cref="System.Numerics.Vector2"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public System.Numerics.Vector2 ToNumericsVector2()
        {
            return new System.Numerics.Vector2(float.CreateChecked(X), float.CreateChecked(Y));
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Преобразование в вектор <see cref="UnityEngine.Vector2"/>.
        /// </summary>
        /// <returns>Результат преобразования в вектор <see cref="UnityEngine.Vector2"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UnityEngine.Vector2 ToUnityVector2()
        {
            return new UnityEngine.Vector2(float.CreateChecked(X), float.CreateChecked(Y));
        }

        /// <summary>
        /// Преобразование в целочисленный вектор <see cref="UnityEngine.Vector2Int"/>.
        /// </summary>
        /// <returns>Результат преобразования в целочисленный вектор <see cref="UnityEngine.Vector2Int"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UnityEngine.Vector2Int ToUnityVector2Int()
        {
            return new UnityEngine.Vector2Int(int.CreateChecked(X), int.CreateChecked(Y));
        }
#endif
        #endregion
    }
    /**@}*/
}