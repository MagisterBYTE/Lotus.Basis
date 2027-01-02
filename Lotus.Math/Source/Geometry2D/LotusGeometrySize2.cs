using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;

namespace Lotus.Maths
{
    /** \addtogroup MathGeometry2D
    *@{*/
    /// <summary>
    /// Структура размерности в двухмерном пространстве.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип компоненты размера.</typeparam>
    /// <remarks>
    /// Неизменяемая обобщённая реализация двухмерного размера на базе Generic Math,
    /// представляющая собой ширину и высоту в двухмерном пространстве.
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    [JsonConverter(typeof(Size2JsonConverterFactory))]
    public readonly struct Size2<TNumber> : IEquatable<Size2<TNumber>>, IComparable<Size2<TNumber>>, ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Пустой размер (0, 0).
        /// </summary>
        public static readonly Size2<TNumber> Empty = new(TNumber.Zero, TNumber.Zero);

        /// <summary>
        /// Размер по умолчанию (10, 10).
        /// </summary>
        public static readonly Size2<TNumber> Default = new(TNumber.CreateChecked(10), TNumber.CreateChecked(10));
        #endregion

        #region Static fields
        /// <summary>
        /// Текстовый формат отображения параметров размеров.
        /// </summary>
        public static string ToStringFormat = "W = {0:0.00}; H = {1:0.00}";

        /// <summary>
        /// Текстовый формат отображения только значений параметров размеров.
        /// </summary>
        public static string ToStringFormatValue = "{0:0.00}; {1:0.00}";
        #endregion

        #region Static methods
        /// <summary>
        /// Линейная интерполяция размеров.
        /// </summary>
        /// <param name="from">Начальный размер.</param>
        /// <param name="to">Конечный размер.</param>
        /// <param name="time">Параметр интерполяции (обычно от 0 до 1).</param>
        /// <returns>Интерполированный размер.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Size2<TNumber> Lerp(in Size2<TNumber> from, in Size2<TNumber> to, double time)
        {
            var fw = double.CreateChecked(from.Width);
            var fh = double.CreateChecked(from.Height);
            var tw = double.CreateChecked(to.Width);
            var th = double.CreateChecked(to.Height);

            return new Size2<TNumber>(
                TNumber.CreateChecked(fw + ((tw - fw) * time)),
                TNumber.CreateChecked(fh + ((th - fh) * time)));
        }

        /// <summary>
        /// Максимальное значение из компонентов размеров.
        /// </summary>
        /// <param name="a">Первый размер.</param>
        /// <param name="b">Второй размер.</param>
        /// <param name="result">Результирующий размер.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Max(in Size2<TNumber> a, in Size2<TNumber> b, out Size2<TNumber> result)
        {
            result = new Size2<TNumber>(TNumber.Max(a.Width, b.Width), TNumber.Max(a.Height, b.Height));
        }

        /// <summary>
        /// Максимальное значение из компонентов размеров.
        /// </summary>
        /// <param name="a">Первый размер.</param>
        /// <param name="b">Второй размер.</param>
        /// <returns>Результирующий размер.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Size2<TNumber> Max(in Size2<TNumber> a, in Size2<TNumber> b)
        {
            return new Size2<TNumber>(TNumber.Max(a.Width, b.Width), TNumber.Max(a.Height, b.Height));
        }

        /// <summary>
        /// Минимальное значение из компонентов размеров.
        /// </summary>
        /// <param name="a">Первый размер.</param>
        /// <param name="b">Второй размер.</param>
        /// <param name="result">Результирующий размер.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Min(in Size2<TNumber> a, in Size2<TNumber> b, out Size2<TNumber> result)
        {
            result = new Size2<TNumber>(TNumber.Min(a.Width, b.Width), TNumber.Min(a.Height, b.Height));
        }

        /// <summary>
        /// Минимальное значение из компонентов размеров.
        /// </summary>
        /// <param name="a">Первый размер.</param>
        /// <param name="b">Второй размер.</param>
        /// <returns>Результирующий размер.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Size2<TNumber> Min(in Size2<TNumber> a, in Size2<TNumber> b)
        {
            return new Size2<TNumber>(TNumber.Min(a.Width, b.Width), TNumber.Min(a.Height, b.Height));
        }

        /// <summary>
        /// Аппроксимация равенства значений размеров.
        /// </summary>
        /// <param name="a">Первый размер.</param>
        /// <param name="b">Второй размер.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Статус равенства значений.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Size2<TNumber> a, in Size2<TNumber> b, double epsilon = 0.001)
        {
            return Math.Abs(double.CreateChecked(a.Width) - double.CreateChecked(b.Width)) < epsilon &&
                   Math.Abs(double.CreateChecked(a.Height) - double.CreateChecked(b.Height)) < epsilon;
        }

        /// <summary>
        /// Десериализация двухмерного размера из строки.
        /// </summary>
        /// <param name="data">Строка данных формата "Width;Height".</param>
        /// <returns>Двухмерный размер.</returns>
        public static Size2<TNumber> DeserializeFromString(ReadOnlySpan<char> data)
        {
            if (data.IsEmpty)
            {
                return Empty;
            }

            var separatorIndex = data.IndexOf(';');
            if (separatorIndex < 0)
            {
                throw new FormatException($"Некорректный формат строки размера: '{data}'. Ожидался разделитель ';'.");
            }

            var wSpan = data[..separatorIndex].Trim();
            var hSpan = data[(separatorIndex + 1)..].Trim();

            var width = TNumber.Parse(wSpan, NumberStyles.Any, CultureInfo.InvariantCulture);
            var height = TNumber.Parse(hSpan, NumberStyles.Any, CultureInfo.InvariantCulture);

            return new Size2<TNumber>(width, height);
        }
        #endregion

        #region Fields
        /// <summary>
        /// Ширина.
        /// </summary>
        public readonly TNumber Width;

        /// <summary>
        /// Высота.
        /// </summary>
        public readonly TNumber Height;
        #endregion

        #region Properties
        /// <summary>
        /// Статус пустого размера.
        /// </summary>
        public bool IsEmpty
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Width == TNumber.Zero && Height == TNumber.Zero;
        }

        /// <summary>
        /// Площадь.
        /// </summary>
        public TNumber Area
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.CreateChecked(Width) * TNumber.CreateChecked(Height);
        }

        /// <summary>
        /// Диагональ.
        /// </summary>
        public TNumber Diagonal
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var w = double.CreateChecked(Width);
                var h = double.CreateChecked(Height);
                return TNumber.CreateChecked(Math.Sqrt((w * w) + (h * h)));
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует размер указанными параметрами.
        /// </summary>
        /// <param name="width">Ширина.</param>
        /// <param name="height">Высота.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Size2(TNumber width, TNumber height)
        {
            Width = width;
            Height = height;
        }

        /// <summary>
        /// Конструктор инициализирует размер указанным размером.
        /// </summary>
        /// <param name="source">Размер.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Size2(Size2<TNumber> source)
        {
            Width = source.Width;
            Height = source.Height;
        }

        /// <summary>
        /// Конструктор инициализирует размер указанным вектором.
        /// </summary>
        /// <param name="source">Вектор.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Size2(Vector2<TNumber> source)
        {
            Width = source.X;
            Height = source.Y;
        }

        /// <summary>
        /// Конструктор инициализирует размер из <see cref="System.Numerics.Vector2"/>.
        /// </summary>
        /// <param name="source">Вектор System.Numerics.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Size2(System.Numerics.Vector2 source)
        {
            Width = TNumber.CreateChecked(source.X);
            Height = TNumber.CreateChecked(source.Y);
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конструктор инициализирует размер из <see cref="UnityEngine.Vector2"/>.
        /// </summary>
        /// <param name="source">Вектор UnityEngine.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Size2(UnityEngine.Vector2 source)
        {
            Width = TNumber.CreateChecked(source.x);
            Height = TNumber.CreateChecked(source.y);
        }

        /// <summary>
        /// Конструктор инициализирует размер из <see cref="UnityEngine.Vector2Int"/>.
        /// </summary>
        /// <param name="source">Целочисленный вектор UnityEngine.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Size2(UnityEngine.Vector2Int source)
        {
            Width = TNumber.CreateChecked(source.x);
            Height = TNumber.CreateChecked(source.y);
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
            return obj is Size2<TNumber> size && Equals(size);
        }

        /// <summary>
        /// Проверка равенства размеров по значению.
        /// </summary>
        /// <param name="other">Сравниваемый размер.</param>
        /// <returns>Статус равенства размеров.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Size2<TNumber> other)
        {
            return Width == other.Width && Height == other.Height;
        }

        /// <summary>
        /// Лексикографическое сравнение размеров для упорядочивания.
        /// </summary>
        /// <param name="other">Сравниваемый размер.</param>
        /// <returns>Отрицательное число, ноль или положительное число.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Size2<TNumber> other)
        {
            var cmpW = Width.CompareTo(other.Width);
            return cmpW != 0 ? cmpW : Height.CompareTo(other.Height);
        }

        /// <summary>
        /// Получение хеш-кода размера.
        /// </summary>
        /// <returns>Хеш-код размера.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return HashCode.Combine(Width, Height);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление размера с указанием значений.</returns>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormat, Width, Height);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        /// <param name="format">Формат отображения.</param>
        /// <param name="formatProvider">Провайдер форматирования.</param>
        /// <returns>Текстовое представление размера.</returns>
        public string ToString(string? format, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.InvariantCulture;
            return $"Width = {Width.ToString(format, provider)}; Height = {Height.ToString(format, provider)}";
        }

        /// <summary>
        /// Форматирование размера в буфер символов без аллокаций.
        /// </summary>
        /// <param name="destination">Буфер для результата.</param>
        /// <param name="charsWritten">Количество записанных символов.</param>
        /// <param name="format">Формат.</param>
        /// <param name="provider">Поставщик формата.</param>
        /// <returns>Результат форматирования.</returns>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null)
        {
            var fmtProvider = provider ?? CultureInfo.InvariantCulture;
            return destination.TryWrite(fmtProvider, $"Width = {Width.ToString(format.IsEmpty ? null : format.ToString(), fmtProvider)}; Height = {Height.ToString(format.IsEmpty ? null : format.ToString(), fmtProvider)}", out charsWritten);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров.
        /// </summary>
        /// <param name="format">Формат отображения компонентов размера.</param>
        /// <returns>Текстовое представление значений размеров.</returns>
        public string ToStringValue()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormatValue, Width, Height);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров с указанным форматом.
        /// </summary>
        /// <param name="format">Формат отображения компонентов размера.</param>
        /// <param name="provider">Поставщик формата.</param>
        /// <returns>Текстовое представление значений размеров.</returns>
        public string ToStringValue(string format)
        {
            var provider = CultureInfo.InvariantCulture;
            return $"{Width.ToString(format, provider)}; {Height.ToString(format, provider)}";
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сложение размеров.
        /// </summary>
        /// <param name="left">Первый размер.</param>
        /// <param name="right">Второй размер.</param>
        /// <returns>Результат сложения размеров.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Size2<TNumber> operator +(Size2<TNumber> left, Size2<TNumber> right)
        {
            return new Size2<TNumber>(left.Width + right.Width, left.Height + right.Height);
        }

        /// <summary>
        /// Вычитание размеров.
        /// </summary>
        /// <param name="left">Первый размер.</param>
        /// <param name="right">Второй размер.</param>
        /// <returns>Результат вычитания размеров.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Size2<TNumber> operator -(Size2<TNumber> left, Size2<TNumber> right)
        {
            return new Size2<TNumber>(left.Width - right.Width, left.Height - right.Height);
        }

        /// <summary>
        /// Умножение размера на скаляр.
        /// </summary>
        /// <param name="size">Размер.</param>
        /// <param name="scalar">Скаляр.</param>
        /// <returns>Результат умножения размера на скаляр.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Size2<TNumber> operator *(Size2<TNumber> size, TNumber scalar)
        {
            return new Size2<TNumber>(size.Width * scalar, size.Height * scalar);
        }

        /// <summary>
        /// Умножение скаляра на размер.
        /// </summary>
        /// <param name="scalar">Скаляр.</param>
        /// <param name="size">Размер.</param>
        /// <returns>Результат умножения скаляра на размер.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Size2<TNumber> operator *(TNumber scalar, Size2<TNumber> size)
        {
            return new Size2<TNumber>(size.Width * scalar, size.Height * scalar);
        }

        /// <summary>
        /// Умножение размера на скаляр типа <see cref="double"/>.
        /// </summary>
        /// <param name="size">Размер.</param>
        /// <param name="scalar">Скаляр.</param>
        /// <returns>Результат умножения размера на скаляр типа <see cref="double"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Size2<TNumber> operator *(Size2<TNumber> size, double scalar)
        {
            return new Size2<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(size.Width) * scalar),
                TNumber.CreateChecked(double.CreateChecked(size.Height) * scalar));
        }

        /// <summary>
        /// Умножение скаляра типа <see cref="double"/> на размер.
        /// </summary>
        /// <param name="scalar">Скаляр.</param>
        /// <param name="size">Размер.</param>
        /// <returns>Результат умножения скаляра типа <see cref="double"/> на размер.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Size2<TNumber> operator *(double scalar, Size2<TNumber> size)
        {
            return size * scalar;
        }

        /// <summary>
        /// Деление размера на скаляр.
        /// </summary>
        /// <param name="size">Размер.</param>
        /// <param name="scalar">Скаляр.</param>
        /// <returns>Результат деления размера на скаляр.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Size2<TNumber> operator /(Size2<TNumber> size, TNumber scalar)
        {
            return new Size2<TNumber>(size.Width / scalar, size.Height / scalar);
        }

        /// <summary>
        /// Деление размера на скаляр типа <see cref="double"/>.
        /// </summary>
        /// <param name="size">Размер.</param>
        /// <param name="scalar">Скаляр.</param>
        /// <returns>Результат деления размера на скаляр типа <see cref="double"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Size2<TNumber> operator /(Size2<TNumber> size, double scalar)
        {
            var invScalar = 1.0 / scalar;
            return new Size2<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(size.Width) * invScalar),
                TNumber.CreateChecked(double.CreateChecked(size.Height) * invScalar));
        }

        /// <summary>
        /// Сравнение размеров на равенство.
        /// </summary>
        /// <param name="left">Первый размер.</param>
        /// <param name="right">Второй размер.</param>
        /// <returns>Результат сравнения размеров на равенство.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Size2<TNumber> left, Size2<TNumber> right)
        {
            return left.Width == right.Width && left.Height == right.Height;
        }

        /// <summary>
        /// Сравнение размеров на неравенство.
        /// </summary>
        /// <param name="left">Первый размер.</param>
        /// <param name="right">Второй размер.</param>
        /// <returns>Результат сравнения размеров на неравенство.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Size2<TNumber> left, Size2<TNumber> right)
        {
            return left.Width != right.Width || left.Height != right.Height;
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше".
        /// </summary>
        /// <param name="left">Первый размер.</param>
        /// <param name="right">Второй размер.</param>
        /// <returns>Результат лексикографического сравнения "меньше".</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Size2<TNumber> left, Size2<TNumber> right)
        {
            return left.Width < right.Width || (left.Width == right.Width && left.Height < right.Height);
        }

        /// <summary>
        /// Лексикографическое сравнение "больше".
        /// </summary>
        /// <param name="left">Первый размер.</param>
        /// <param name="right">Второй размер.</param>
        /// <returns>Результат лексикографического сравнения "больше".</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Size2<TNumber> left, Size2<TNumber> right)
        {
            return left.Width > right.Width || (left.Width == right.Width && left.Height > right.Height);
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше или равно".
        /// </summary>
        /// <param name="left">Первый размер.</param>
        /// <param name="right">Второй размер.</param>
        /// <returns>Результат лексикографического сравнения "меньше или равно".</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Size2<TNumber> left, Size2<TNumber> right)
        {
            return left.Width < right.Width || (left.Width == right.Width && left.Height <= right.Height);
        }

        /// <summary>
        /// Лексикографическое сравнение "больше или равно".
        /// </summary>
        /// <param name="left">Первый размер.</param>
        /// <param name="right">Второй размер.</param>
        /// <returns>Результат лексикографического сравнения "больше или равно".</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(Size2<TNumber> left, Size2<TNumber> right)
        {
            return left.Width > right.Width || (left.Width == right.Width && left.Height >= right.Height);
        }

        /// <summary>
        /// Обратный размер.
        /// </summary>
        /// <param name="size">Размер.</param>
        /// <returns>Обратный размер.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Size2<TNumber> operator -(Size2<TNumber> size)
        {
            return new Size2<TNumber>(-size.Width, -size.Height);
        }
        #endregion

        #region Operators conversion
        /// <summary>
        /// Неявное преобразование в <see cref="Vector2{TNumber}"/>.
        /// </summary>
        /// <param name="size">Размер.</param>
        /// <returns>Результат неявного преобразования в вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator Vector2<TNumber>(Size2<TNumber> size)
        {
            return new Vector2<TNumber>(size.Width, size.Height);
        }

        /// <summary>
        /// Явное преобразование из <see cref="Vector2{TNumber}"/>.
        /// </summary>
        /// <param name="vector">Вектор.</param>
        /// <returns>Результат явного преобразования из вектора.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Size2<TNumber>(Vector2<TNumber> vector)
        {
            return new Size2<TNumber>(vector.X, vector.Y);
        }

        /// <summary>
        /// Неявное преобразование в <see cref="System.Numerics.Vector2"/>.
        /// </summary>
        /// <param name="size">Размер.</param>
        /// <returns>Результат неявного преобразования в стандартный вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator System.Numerics.Vector2(Size2<TNumber> size)
        {
            return new System.Numerics.Vector2(float.CreateChecked(size.Width), float.CreateChecked(size.Height));
        }

        /// <summary>
        /// Явное преобразование из <see cref="System.Numerics.Vector2"/>.
        /// </summary>
        /// <param name="vector">Стандартный вектор.</param>
        /// <returns>Результат явного преобразования из стандартного вектора.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Size2<TNumber>(System.Numerics.Vector2 vector)
        {
            return new Size2<TNumber>(TNumber.CreateChecked(vector.X), TNumber.CreateChecked(vector.Y));
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Неявное преобразование в <see cref="UnityEngine.Vector2"/>.
        /// </summary>
        /// <param name="size">Размер.</param>
        /// <returns>Результат неявного преобразования в вектор <see cref="UnityEngine.Vector2"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator UnityEngine.Vector2(Size2<TNumber> size)
        {
            return new UnityEngine.Vector2(float.CreateChecked(size.Width), float.CreateChecked(size.Height));
        }

        /// <summary>
        /// Явное преобразование из <see cref="UnityEngine.Vector2"/>.
        /// </summary>
        /// <param name="vector">Вектор <see cref="UnityEngine.Vector2"/>.</param>
        /// <returns>Результат явного преобразования из вектора <see cref="UnityEngine.Vector2"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Size2<TNumber>(UnityEngine.Vector2 vector)
        {
            return new Size2<TNumber>(TNumber.CreateChecked(vector.x), TNumber.CreateChecked(vector.y));
        }

        /// <summary>
        /// Явное преобразование из <see cref="UnityEngine.Vector2Int"/>.
        /// </summary>
        /// <param name="vector">Вектор <see cref="UnityEngine.Vector2Int"/>.</param>
        /// <returns>Результат явного преобразования из вектора <see cref="UnityEngine.Vector2Int"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Size2<TNumber>(UnityEngine.Vector2Int vector)
        {
            return new Size2<TNumber>(TNumber.CreateChecked(vector.x), TNumber.CreateChecked(vector.y));
        }
#endif
        #endregion

        #region Indexer
        /// <summary>
        /// Доступ к компонентам размера по индексу (0 — Width, 1 — Height).
        /// </summary>
        /// <param name="index">Индекс компонента.</param>
        /// <returns>Компонента размера.</returns>
        public TNumber this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => index switch
            {
                0 => Width,
                1 => Height,
                _ => throw new ArgumentOutOfRangeException(nameof(index), "Индекс компонента Size2 должен быть 0 или 1.")
            };
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает копию размера с изменённой шириной.
        /// </summary>
        /// <param name="width">Новая ширина.</param>
        /// <returns>Копия размера с изменённой шириной.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Size2<TNumber> WithWidth(TNumber width) => new(width, Height);

        /// <summary>
        /// Возвращает копию размера с изменённой высотой.
        /// </summary>
        /// <param name="height">Новая высота.</param>
        /// <returns>Копия размера с изменённой высотой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Size2<TNumber> WithHeight(TNumber height) => new(Width, height);

        /// <summary>
        /// Аппроксимация равенства значений размеров.
        /// </summary>
        /// <param name="other">Другой размер.</param>
        /// <param name="epsilon">Порог погрешности.</param>
        /// <returns>Результат аппроксимации равенства значений размеров.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Size2<TNumber> other, double epsilon = 0.001) => Approximately(in this, in other, epsilon);

        /// <summary>
        /// Сериализация размера в строку формата "Width;Height".
        /// </summary>
        /// <returns>Строковое представление размера в формате "Width;Height".</returns>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{Width};{Height}");
        }
        #endregion

        #region Convert methods
        /// <summary>
        /// Конвертация размера в другой числовой тип <typeparamref name="TTarget"/>.
        /// </summary>
        /// <typeparam name="TTarget">Тип числа.</typeparam>
        /// <returns>Результат конвертации размера в другой числовой тип.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Size2<TTarget> Cast<TTarget>()
            where TTarget : unmanaged, INumber<TTarget>
        {
            return new Size2<TTarget>(TTarget.CreateChecked(Width), TTarget.CreateChecked(Height));
        }

        /// <summary>
        /// Преобразование в вектор <see cref="Vector2{TNumber}"/>.
        /// </summary>
        /// <returns>Результат преобразования в вектор <see cref="Vector2{TNumber}"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> ToVector2()
        {
            return new Vector2<TNumber>(Width, Height);
        }

        /// <summary>
        /// Преобразование в стандартный вектор <see cref="System.Numerics.Vector2"/>.
        /// </summary>
        /// <returns>Результат преобразования в стандартный вектор <see cref="System.Numerics.Vector2"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public System.Numerics.Vector2 ToNumericsVector2()
        {
            return new System.Numerics.Vector2(float.CreateChecked(Width), float.CreateChecked(Height));
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Преобразование в вектор <see cref="UnityEngine.Vector2"/>.
        /// </summary>
        /// <returns>Результат преобразования в вектор <see cref="UnityEngine.Vector2"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UnityEngine.Vector2 ToUnityVector2()
        {
            return new UnityEngine.Vector2(float.CreateChecked(Width), float.CreateChecked(Height));
        }

        /// <summary>
        /// Преобразование в целочисленный вектор <see cref="UnityEngine.Vector2Int"/>.
        /// </summary>
        /// <returns>Результат преобразования в целочисленный вектор <see cref="UnityEngine.Vector2Int"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UnityEngine.Vector2Int ToUnityVector2Int()
        {
            return new UnityEngine.Vector2Int(int.CreateChecked(Width), int.CreateChecked(Height));
        }
#endif
        #endregion
    }
    /**@}*/
}