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
    /// Структура прямоугольника в двухмерном пространстве.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип компоненты прямоугольника.</typeparam>
    /// <remarks>
    /// Неизменяемая обобщённая реализация двухмерного прямоугольника на базе Generic Math,
    /// представляющая собой позицию (X, Y) и размеры (Width, Height) в двухмерном пространстве.
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Rect2<TNumber> : IEquatable<Rect2<TNumber>>, IComparable<Rect2<TNumber>>, ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Пустой прямоугольник (0, 0, 0, 0).
        /// </summary>
        public static readonly Rect2<TNumber> Empty = new(TNumber.Zero, TNumber.Zero, TNumber.Zero, TNumber.Zero);

        /// <summary>
        /// Прямоугольник по умолчанию (0, 0, 100, 100).
        /// </summary>
        public static readonly Rect2<TNumber> Default = new(TNumber.Zero, TNumber.Zero, TNumber.CreateChecked(100), TNumber.CreateChecked(100));
        #endregion

        #region Static fields
        /// <summary>
        /// Текстовый формат отображения параметров прямоугольника.
        /// </summary>
        public static string ToStringFormat = "X = {0:0.00}; Y = {1:0.00}; W = {2:0.00}; H = {3:0.00}";

        /// <summary>
        /// Текстовый формат отображения только значений параметров прямоугольника.
        /// </summary>
        public static string ToStringFormatValue = "{0:0.00}; {1:0.00}; {2:0.00}; {3:0.00}";
        #endregion

        #region Static methods
        /// <summary>
        /// Создание прямоугольника по координатам левой, верхней, правой и нижней границ.
        /// </summary>
        /// <param name="left">Левая граница.</param>
        /// <param name="top">Верхняя граница.</param>
        /// <param name="right">Правая граница.</param>
        /// <param name="bottom">Нижняя граница.</param>
        /// <returns>Прямоугольник.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Rect2<TNumber> FromLTRB(TNumber left, TNumber top, TNumber right, TNumber bottom)
        {
            return new Rect2<TNumber>(left, top, right - left, bottom - top);
        }

        /// <summary>
        /// Создание прямоугольника по центральной точке и размеру.
        /// </summary>
        /// <param name="center">Центральная точка.</param>
        /// <param name="size">Размер прямоугольника.</param>
        /// <returns>Прямоугольник.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Rect2<TNumber> FromCenter(in Vector2<TNumber> center, in Size2<TNumber> size)
        {
            var two = TNumber.CreateChecked(2);
            return new Rect2<TNumber>(
                center.X - (size.Width / two),
                center.Y - (size.Height / two),
                size.Width,
                size.Height);
        }

        /// <summary>
        /// Определение пересечения двух прямоугольников.
        /// </summary>
        /// <param name="a">Первый прямоугольник.</param>
        /// <param name="b">Второй прямоугольник.</param>
        /// <returns>Прямоугольник, полученный в результате пересечения, или <see cref="Empty"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Rect2<TNumber> Intersect(in Rect2<TNumber> a, in Rect2<TNumber> b)
        {
            var x1 = TNumber.Max(a.X, b.X);
            var x2 = TNumber.Min(a.X + a.Width, b.X + b.Width);
            var y1 = TNumber.Max(a.Y, b.Y);
            var y2 = TNumber.Min(a.Y + a.Height, b.Y + b.Height);

            if (x2 >= x1 && y2 >= y1)
            {
                return new Rect2<TNumber>(x1, y1, x2 - x1, y2 - y1);
            }

            return Empty;
        }

        /// <summary>
        /// Определение пересечения двух прямоугольников.
        /// </summary>
        /// <param name="a">Первый прямоугольник.</param>
        /// <param name="b">Второй прямоугольник.</param>
        /// <param name="result">Прямоугольник, полученный в результате пересечения.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Intersect(in Rect2<TNumber> a, in Rect2<TNumber> b, out Rect2<TNumber> result)
        {
            result = Intersect(in a, in b);
        }

        /// <summary>
        /// Объединение двух прямоугольников.
        /// </summary>
        /// <param name="a">Первый прямоугольник.</param>
        /// <param name="b">Второй прямоугольник.</param>
        /// <returns>Прямоугольник, полученный в результате объединения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Rect2<TNumber> Union(in Rect2<TNumber> a, in Rect2<TNumber> b)
        {
            var x1 = TNumber.Min(a.X, b.X);
            var x2 = TNumber.Max(a.X + a.Width, b.X + b.Width);
            var y1 = TNumber.Min(a.Y, b.Y);
            var y2 = TNumber.Max(a.Y + a.Height, b.Y + b.Height);

            return new Rect2<TNumber>(x1, y1, x2 - x1, y2 - y1);
        }

        /// <summary>
        /// Объединение двух прямоугольников.
        /// </summary>
        /// <param name="a">Первый прямоугольник.</param>
        /// <param name="b">Второй прямоугольник.</param>
        /// <param name="result">Прямоугольник, полученный в результате объединения.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Union(in Rect2<TNumber> a, in Rect2<TNumber> b, out Rect2<TNumber> result)
        {
            result = Union(in a, in b);
        }

        /// <summary>
        /// Максимальное значение из компонентов прямоугольников.
        /// </summary>
        /// <param name="a">Первый прямоугольник.</param>
        /// <param name="b">Второй прямоугольник.</param>
        /// <returns>Прямоугольник, полученный в результате максимального значения из компонентов прямоугольников.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Rect2<TNumber> Max(in Rect2<TNumber> a, in Rect2<TNumber> b)
        {
            return new Rect2<TNumber>(
                TNumber.Max(a.X, b.X),
                TNumber.Max(a.Y, b.Y),
                TNumber.Max(a.Width, b.Width),
                TNumber.Max(a.Height, b.Height));
        }

        /// <summary>
        /// Минимальное значение из компонентов прямоугольников.
        /// </summary>
        /// <param name="a">Первый прямоугольник.</param>
        /// <param name="b">Второй прямоугольник.</param>
        /// <returns>Прямоугольник, полученный в результате минимального значения из компонентов прямоугольников.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Rect2<TNumber> Min(in Rect2<TNumber> a, in Rect2<TNumber> b)
        {
            return new Rect2<TNumber>(
                TNumber.Min(a.X, b.X),
                TNumber.Min(a.Y, b.Y),
                TNumber.Min(a.Width, b.Width),
                TNumber.Min(a.Height, b.Height));
        }

        /// <summary>
        /// Линейная интерполяция прямоугольников.
        /// </summary>
        /// <param name="from">Прямоугольник начальный.</param>
        /// <param name="to">Прямоугольник конечный.</param>
        /// <param name="time">Время интерполяции.</param>
        /// <returns>Прямоугольник, полученный в результате линейной интерполяции.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Rect2<TNumber> Lerp(in Rect2<TNumber> from, in Rect2<TNumber> to, double time)
        {
            var fx = double.CreateChecked(from.X);
            var fy = double.CreateChecked(from.Y);
            var fw = double.CreateChecked(from.Width);
            var fh = double.CreateChecked(from.Height);

            var tx = double.CreateChecked(to.X);
            var ty = double.CreateChecked(to.Y);
            var tw = double.CreateChecked(to.Width);
            var th = double.CreateChecked(to.Height);

            return new Rect2<TNumber>(
                TNumber.CreateChecked(fx + ((tx - fx) * time)),
                TNumber.CreateChecked(fy + ((ty - fy) * time)),
                TNumber.CreateChecked(fw + ((tw - fw) * time)),
                TNumber.CreateChecked(fh + ((th - fh) * time)));
        }

        /// <summary>
        /// Аппроксимация равенства значений прямоугольников.
        /// </summary>
        /// <param name="a">Первый прямоугольник.</param>
        /// <param name="b">Второй прямоугольник.</param>
        /// <param name="epsilon">Порог погрешности.</param>
        /// <returns>Результат аппроксимации равенства двух прямоугольников.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Rect2<TNumber> a, in Rect2<TNumber> b, double epsilon = 0.001)
        {
            return Math.Abs(double.CreateChecked(a.X) - double.CreateChecked(b.X)) < epsilon &&
                   Math.Abs(double.CreateChecked(a.Y) - double.CreateChecked(b.Y)) < epsilon &&
                   Math.Abs(double.CreateChecked(a.Width) - double.CreateChecked(b.Width)) < epsilon &&
                   Math.Abs(double.CreateChecked(a.Height) - double.CreateChecked(b.Height)) < epsilon;
        }

        /// <summary>
        /// Десериализация двухмерного прямоугольника из строки.
        /// </summary>
        /// <param name="data">Строка данных формата "X;Y;Width;Height".</param>
        /// <returns>Двухмерный прямоугольник.</returns>
        public static Rect2<TNumber> DeserializeFromString(ReadOnlySpan<char> data)
        {
            if (data.IsEmpty)
            {
                return Empty;
            }

            Span<Range> ranges = stackalloc Range[5];
            var count = data.Split(ranges, ';', StringSplitOptions.TrimEntries);
            if (count != 4)
            {
                throw new FormatException($"Некорректный формат строки прямоугольника: '{data}'. Ожидалось 4 значения через ';'.");
            }

            var x = TNumber.Parse(data[ranges[0]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var y = TNumber.Parse(data[ranges[1]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var width = TNumber.Parse(data[ranges[2]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var height = TNumber.Parse(data[ranges[3]], NumberStyles.Any, CultureInfo.InvariantCulture);

            return new Rect2<TNumber>(x, y, width, height);
        }
        #endregion

        #region Fields
        /// <summary>
        /// Позиция по X (левая граница).
        /// </summary>
        public readonly TNumber X;

        /// <summary>
        /// Позиция по Y (верхняя граница).
        /// </summary>
        public readonly TNumber Y;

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
        /// Позиция прямоугольника (верхний левый угол).
        /// </summary>
        public Vector2<TNumber> Position
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(X, Y);
        }

        /// <summary>
        /// Размер прямоугольника (ширина и высота).
        /// </summary>
        public Size2<TNumber> Size
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(Width, Height);
        }

        /// <summary>
        /// Центр прямоугольника.
        /// </summary>
        public Vector2<TNumber> Center
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(
                TNumber.CreateChecked(X) + (TNumber.CreateChecked(Width) * TNumber.CreateChecked(0.5)),
                TNumber.CreateChecked(Y) + (TNumber.CreateChecked(Height) * TNumber.CreateChecked(0.5)));
        }

        /// <summary>
        /// Левая сторона прямоугольника.
        /// </summary>
        public TNumber Left
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => X;
        }

        /// <summary>
        /// Верхняя сторона прямоугольника.
        /// </summary>
        public TNumber Top
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Y;
        }

        /// <summary>
        /// Правая сторона прямоугольника.
        /// </summary>
        public TNumber Right
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => X + Width;
        }

        /// <summary>
        /// Нижняя сторона прямоугольника.
        /// </summary>
        public TNumber Bottom
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Y + Height;
        }

        /// <summary>
        /// Статус пустого прямоугольника.
        /// </summary>
        public bool IsEmpty
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Width == TNumber.Zero && Height == TNumber.Zero;
        }

        /// <summary>
        /// Площадь прямоугольника.
        /// </summary>
        public TNumber Area
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.CreateChecked(Width) * TNumber.CreateChecked(Height);
        }

        /// <summary>
        /// Диагональ прямоугольника.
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

        /// <summary>
        /// Верхняя левая точка прямоугольника.
        /// </summary>
        public Vector2<TNumber> PointTopLeft
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(X, Y);
        }

        /// <summary>
        /// Верхняя правая точка прямоугольника.
        /// </summary>
        public Vector2<TNumber> PointTopRight
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(X + Width, Y);
        }

        /// <summary>
        /// Нижняя левая точка прямоугольника.
        /// </summary>
        public Vector2<TNumber> PointBottomLeft
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(X, Y + Height);
        }

        /// <summary>
        /// Нижняя правая точка прямоугольника.
        /// </summary>
        public Vector2<TNumber> PointBottomRight
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(X + Width, Y + Height);
        }

        /// <summary>
        /// Средняя точка верхней стороны прямоугольника.
        /// </summary>
        public Vector2<TNumber> PointTopMiddle
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(TNumber.CreateChecked(X) + (TNumber.CreateChecked(Width) * TNumber.CreateChecked(0.5)), TNumber.CreateChecked(Y));
        }

        /// <summary>
        /// Средняя точка нижней стороны прямоугольника.
        /// </summary>
        public Vector2<TNumber> PointBottomMiddle
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(TNumber.CreateChecked(X) + (TNumber.CreateChecked(Width) * TNumber.CreateChecked(0.5)), TNumber.CreateChecked(Y) + TNumber.CreateChecked(Height));
        }

        /// <summary>
        /// Средняя точка левой стороны прямоугольника.
        /// </summary>
        public Vector2<TNumber> PointLeftMiddle
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(TNumber.CreateChecked(X), TNumber.CreateChecked(Y) + (TNumber.CreateChecked(Height) * TNumber.CreateChecked(0.5)));
        }

        /// <summary>
        /// Средняя точка правой стороны прямоугольника.
        /// </summary>
        public Vector2<TNumber> PointRightMiddle
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(TNumber.CreateChecked(X) + TNumber.CreateChecked(Width), TNumber.CreateChecked(Y) + (TNumber.CreateChecked(Height) * TNumber.CreateChecked(0.5)));
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует прямоугольник указанными параметрами.
        /// </summary>
        /// <param name="x">Позиция по X.</param>
        /// <param name="y">Позиция по Y.</param>
        /// <param name="width">Ширина.</param>
        /// <param name="height">Высота.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Rect2(TNumber x, TNumber y, TNumber width, TNumber height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        /// <summary>
        /// Конструктор инициализирует прямоугольник позицией и размером.
        /// </summary>
        /// <param name="position">Позиция верхнего левого угла.</param>
        /// <param name="size">Размер.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Rect2(Vector2<TNumber> position, Size2<TNumber> size)
        {
            X = position.X;
            Y = position.Y;
            Width = size.Width;
            Height = size.Height;
        }

        /// <summary>
        /// Конструктор инициализирует прямоугольник указанным прямоугольником.
        /// </summary>
        /// <param name="source">Прямоугольник.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Rect2(Rect2<TNumber> source)
        {
            X = source.X;
            Y = source.Y;
            Width = source.Width;
            Height = source.Height;
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конструктор инициализирует прямоугольник из <see cref="UnityEngine.Rect"/>.
        /// </summary>
        /// <param name="source">Прямоугольник UnityEngine.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Rect2(UnityEngine.Rect source)
        {
            X = TNumber.CreateChecked(source.x);
            Y = TNumber.CreateChecked(source.y);
            Width = TNumber.CreateChecked(source.width);
            Height = TNumber.CreateChecked(source.height);
        }

        /// <summary>
        /// Конструктор инициализирует прямоугольник из <see cref="UnityEngine.RectInt"/>.
        /// </summary>
        /// <param name="source">Целочисленный прямоугольник UnityEngine.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Rect2(UnityEngine.RectInt source)
        {
            X = TNumber.CreateChecked(source.x);
            Y = TNumber.CreateChecked(source.y);
            Width = TNumber.CreateChecked(source.width);
            Height = TNumber.CreateChecked(source.height);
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
            return obj is Rect2<TNumber> rect && Equals(rect);
        }

        /// <summary>
        /// Проверка равенства прямоугольников по значению.
        /// </summary>
        /// <param name="other">Сравниваемый прямоугольник.</param>
        /// <returns>Статус равенства прямоугольников.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Rect2<TNumber> other)
        {
            return X == other.X && Y == other.Y && Width == other.Width && Height == other.Height;
        }

        /// <summary>
        /// Лексикографическое сравнение прямоугольников для упорядочивания.
        /// </summary>
        /// <param name="other">Сравниваемый прямоугольник.</param>
        /// <returns>Отрицательное число, ноль или положительное число.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Rect2<TNumber> other)
        {
            var cmpX = X.CompareTo(other.X);
            if (cmpX != 0) return cmpX;

            var cmpY = Y.CompareTo(other.Y);
            if (cmpY != 0) return cmpY;

            var cmpW = Width.CompareTo(other.Width);
            return cmpW != 0 ? cmpW : Height.CompareTo(other.Height);
        }

        /// <summary>
        /// Получение хеш-кода прямоугольника.
        /// </summary>
        /// <returns>Хеш-код прямоугольника.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Width, Height);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление прямоугольника с указанием значений.</returns>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormat, X, Y, Width, Height);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        /// <param name="format">Формат отображения.</param>
        /// <param name="formatProvider">Провайдер форматирования.</param>
        /// <returns>Текстовое представление прямоугольника.</returns>
        public string ToString(string? format, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.InvariantCulture;
            return $"X = {X.ToString(format, provider)}; Y = {Y.ToString(format, provider)}; W = {Width.ToString(format, provider)}; H = {Height.ToString(format, provider)}";
        }

        /// <summary>
        /// Форматирование прямоугольника в буфер символов без аллокаций.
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
            return destination.TryWrite(fmtProvider, $"X = {X.ToString(fmt, fmtProvider)}; Y = {Y.ToString(fmt, fmtProvider)}; W = {Width.ToString(fmt, fmtProvider)}; H = {Height.ToString(fmt, fmtProvider)}", out charsWritten);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров.
        /// </summary>
        /// <returns>Текстовое представление прямоугольника только значений параметров.</returns>
        public string ToStringValue()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormatValue, X, Y, Width, Height);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров с указанным форматом.
        /// </summary>
        /// <param name="format">Формат.</param>
        /// <returns>Текстовое представление прямоугольника только значений параметров с указанным форматом.</returns>
        public string ToStringValue(string format)
        {
            var provider = CultureInfo.InvariantCulture;
            return $"{X.ToString(format, provider)}; {Y.ToString(format, provider)}; {Width.ToString(format, provider)}; {Height.ToString(format, provider)}";
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сравнение прямоугольников на равенство.
        /// </summary>
        /// <param name="left">Первый прямоугольник.</param>
        /// <param name="right">Второй прямоугольник.</param>
        /// <returns>Результат сравнения прямоугольников на равенство.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Rect2<TNumber> left, Rect2<TNumber> right)
        {
            return left.X == right.X && left.Y == right.Y && left.Width == right.Width && left.Height == right.Height;
        }

        /// <summary>
        /// Сравнение прямоугольников на неравенство.
        /// </summary>
        /// <param name="left">Первый прямоугольник.</param>
        /// <param name="right">Второй прямоугольник.</param>
        /// <returns>Результат сравнения прямоугольников на неравенство.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Rect2<TNumber> left, Rect2<TNumber> right)
        {
            return left.X != right.X || left.Y != right.Y || left.Width != right.Width || left.Height != right.Height;
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше".
        /// </summary>
        /// <param name="left">Первый прямоугольник.</param>
        /// <param name="right">Второй прямоугольник.</param>
        /// <returns>Результат сравнения прямоугольников на меньше.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Rect2<TNumber> left, Rect2<TNumber> right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше".
        /// </summary>
        /// <param name="left">Первый прямоугольник.</param>
        /// <param name="right">Второй прямоугольник.</param>
        /// <returns>Результат сравнения прямоугольников на больше.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Rect2<TNumber> left, Rect2<TNumber> right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше или равно".
        /// </summary>
        /// <param name="left">Первый прямоугольник.</param>
        /// <param name="right">Второй прямоугольник.</param>
        /// <returns>Результат сравнения прямоугольников на меньше или равно.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Rect2<TNumber> left, Rect2<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше или равно".
        /// </summary>
        /// <param name="left">Первый прямоугольник.</param>
        /// <param name="right">Второй прямоугольник.</param>
        /// <returns>Результат сравнения прямоугольников на больше или равно.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(Rect2<TNumber> left, Rect2<TNumber> right)
        {
            return left.CompareTo(right) >= 0;
        }
        #endregion

        #region Operators conversion
#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Неявное преобразование в <see cref="UnityEngine.Rect"/>.
        /// </summary>
        /// <param name="rect">Прямоугольник.</param>
        /// <returns>Результат преобразования в <see cref="UnityEngine.Rect"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator UnityEngine.Rect(Rect2<TNumber> rect)
        {
            return new UnityEngine.Rect(
                float.CreateChecked(rect.X),
                float.CreateChecked(rect.Y),
                float.CreateChecked(rect.Width),
                float.CreateChecked(rect.Height));
        }

        /// <summary>
        /// Явное преобразование из <see cref="UnityEngine.Rect"/>.
        /// </summary>
        /// <param name="rect">Прямоугольник.</param>
        /// <returns>Результат преобразования из <see cref="UnityEngine.Rect"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Rect2<TNumber>(UnityEngine.Rect rect)
        {
            return new Rect2<TNumber>(
                TNumber.CreateChecked(rect.x),
                TNumber.CreateChecked(rect.y),
                TNumber.CreateChecked(rect.width),
                TNumber.CreateChecked(rect.height));
        }

        /// <summary>
        /// Явное преобразование из <see cref="UnityEngine.RectInt"/>.
        /// </summary>
        /// <param name="rect">Прямоугольник.</param>
        /// <returns>Результат преобразования из <see cref="UnityEngine.RectInt"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Rect2<TNumber>(UnityEngine.RectInt rect)
        {
            return new Rect2<TNumber>(
                TNumber.CreateChecked(rect.x),
                TNumber.CreateChecked(rect.y),
                TNumber.CreateChecked(rect.width),
                TNumber.CreateChecked(rect.height));
        }
#endif
        #endregion

        #region Indexer
        /// <summary>
        /// Доступ к компонентам прямоугольника по индексу (0 — X, 1 — Y, 2 — Width, 3 — Height).
        /// </summary>
        /// <param name="index">Индекс компонента.</param>
        /// <returns>Компонента прямоугольника.</returns>
        public TNumber this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => index switch
            {
                0 => X,
                1 => Y,
                2 => Width,
                3 => Height,
                _ => throw new ArgumentOutOfRangeException(nameof(index), "Индекс компонента Rect2 должен быть от 0 до 3.")
            };
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает копию прямоугольника с изменённой позицией X.
        /// </summary>
        /// <param name="x">Новая позиция X.</param>
        /// <returns>Копия прямоугольника с изменённой позицией X.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Rect2<TNumber> WithX(TNumber x) => new(x, Y, Width, Height);

        /// <summary>
        /// Возвращает копию прямоугольника с изменённой позицией Y.
        /// </summary>
        /// <param name="y">Новая позиция Y.</param>
        /// <returns>Копия прямоугольника с изменённой позицией Y.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Rect2<TNumber> WithY(TNumber y) => new(X, y, Width, Height);

        /// <summary>
        /// Возвращает копию прямоугольника с изменённой шириной.
        /// </summary>
        /// <param name="width">Новая ширина.</param>
        /// <returns>Копия прямоугольника с изменённой шириной.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Rect2<TNumber> WithWidth(TNumber width) => new(X, Y, width, Height);

        /// <summary>
        /// Возвращает копию прямоугольника с изменённой высотой.
        /// </summary>
        /// <param name="height">Новая высота.</param>
        /// <returns>Копия прямоугольника с изменённой высотой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Rect2<TNumber> WithHeight(TNumber height) => new(X, Y, Width, height);

        /// <summary>
        /// Возвращает копию прямоугольника с изменённой позицией.
        /// </summary>
        /// <param name="position">Новая позиция.</param>
        /// <returns>Копия прямоугольника с изменённой позицией.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Rect2<TNumber> WithPosition(in Vector2<TNumber> position) => new(position.X, position.Y, Width, Height);

        /// <summary>
        /// Возвращает копию прямоугольника с изменённым размером.
        /// </summary>
        /// <param name="size">Новый размер.</param>
        /// <returns>Копия прямоугольника с изменённым размером.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Rect2<TNumber> WithSize(in Size2<TNumber> size) => new(X, Y, size.Width, size.Height);

        /// <summary>
        /// Проверка на попадание точки в область прямоугольника (включительно).
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Результат проверки на попадание точки в область прямоугольника.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Vector2<TNumber> point)
        {
            return X <= point.X && X + Width >= point.X && Y <= point.Y && Y + Height >= point.Y;
        }

        /// <summary>
        /// Проверка на полное вхождение другого прямоугольника в область текущего.
        /// </summary>
        /// <param name="rect">Другой прямоугольник.</param>
        /// <returns>Результат проверки на полное вхождение другого прямоугольника в область текущего.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Rect2<TNumber> rect)
        {
            return X <= rect.X && rect.X + rect.Width <= X + Width &&
                   Y <= rect.Y && rect.Y + rect.Height <= Y + Height;
        }

        /// <summary>
        /// Проверка на пересечение с другим прямоугольником.
        /// </summary>
        /// <param name="rect">Другой прямоугольник.</param>
        /// <returns>Результат проверки на пересечение с другим прямоугольником.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Rect2<TNumber> rect)
        {
            return rect.X < X + Width && X < rect.X + rect.Width &&
                   rect.Y < Y + Height && Y < rect.Y + rect.Height;
        }

        /// <summary>
        /// Возвращает прямоугольник, смещённый на заданный вектор.
        /// </summary>
        /// <param name="offset">Вектор смещения.</param>
        /// <returns>Прямоугольник, смещённый на заданный вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Rect2<TNumber> Offset(in Vector2<TNumber> offset)
        {
            return new Rect2<TNumber>(X + offset.X, Y + offset.Y, Width, Height);
        }

        /// <summary>
        /// Возвращает прямоугольник, смещённый на заданные значения.
        /// </summary>
        /// <param name="dx">Смещение по оси X.</param>
        /// <param name="dy">Смещение по оси Y.</param>
        /// <returns>Прямоугольник, смещённый на заданные значения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Rect2<TNumber> Offset(TNumber dx, TNumber dy)
        {
            return new Rect2<TNumber>(X + dx, Y + dy, Width, Height);
        }

        /// <summary>
        /// Возвращает прямоугольник, увеличенный из центра на указанные величины по сторонам.
        /// </summary>
        /// <param name="width">Величина увеличения по оси X.</param>
        /// <param name="height">Величина увеличения по оси Y.</param>
        /// <returns>Прямоугольник, увеличенный из центра на указанные величины по сторонам.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Rect2<TNumber> Inflate(TNumber width, TNumber height)
        {
            var two = TNumber.CreateChecked(2);
            return new Rect2<TNumber>(
                X - width,
                Y - height,
                Width + (two * width),
                Height + (two * height));
        }

        /// <summary>
        /// Возвращает прямоугольник, расширенный так, чтобы включать указанную точку.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Прямоугольник, расширенный так, чтобы включать указанную точку.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Rect2<TNumber> Encapsulate(in Vector2<TNumber> point)
        {
            var minX = TNumber.Min(X, point.X);
            var minY = TNumber.Min(Y, point.Y);
            var maxX = TNumber.Max(X + Width, point.X);
            var maxY = TNumber.Max(Y + Height, point.Y);

            return new Rect2<TNumber>(minX, minY, maxX - minX, maxY - minY);
        }

        /// <summary>
        /// Аппроксимация равенства значений прямоугольников.
        /// </summary>
        /// <param name="other">Другой прямоугольник.</param>
        /// <param name="epsilon">Порог погрешности.</param>
        /// <returns>Результат аппроксимации равенства значений прямоугольников.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Rect2<TNumber> other, double epsilon = 0.001)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Сериализация прямоугольника в строку формата "X;Y;Width;Height".
        /// </summary>
        /// <returns>Строковое представление прямоугольника в формате "X;Y;Width;Height".</returns>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{X};{Y};{Width};{Height}");
        }
        #endregion

        #region Convert methods
        /// <summary>
        /// Конвертация прямоугольника в другой числовой тип <typeparamref name="TTarget"/>.
        /// </summary>
        /// <typeparam name="TTarget">Тип числа.</typeparam>
        /// <returns>Результат преобразования в прямоугольник другого числового типа.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Rect2<TTarget> ToRect2<TTarget>()
            where TTarget : unmanaged, INumber<TTarget>
        {
            return new Rect2<TTarget>(
                TTarget.CreateChecked(X),
                TTarget.CreateChecked(Y),
                TTarget.CreateChecked(Width),
                TTarget.CreateChecked(Height));
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Преобразование в <see cref="UnityEngine.Rect"/>.
        /// </summary>
        /// <returns>Результат преобразования в <see cref="UnityEngine.Rect"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UnityEngine.Rect ToUnityRect()
        {
            return new UnityEngine.Rect(
                float.CreateChecked(X),
                float.CreateChecked(Y),
                float.CreateChecked(Width),
                float.CreateChecked(Height));
        }

        /// <summary>
        /// Преобразование в <see cref="UnityEngine.RectInt"/>.
        /// </summary>
        /// <returns>Результат преобразования в <see cref="UnityEngine.RectInt"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UnityEngine.RectInt ToUnityRectInt()
        {
            return new UnityEngine.RectInt(
                int.CreateChecked(X),
                int.CreateChecked(Y),
                int.CreateChecked(Width),
                int.CreateChecked(Height));
        }
#endif
        #endregion
    }
    /**@}*/
}