using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Lotus.Maths
{
    /** \addtogroup MathGeometry2D
    *@{*/
    /// <summary>
    /// Структура ограничивающего прямоугольника (AABB — Axis-Aligned Bounding Box) в двухмерном пространстве.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип координат границ.</typeparam>
    /// <remarks>
    /// Неизменяемая обобщённая реализация 2D AABB на базе Generic Math,
    /// задаваемая минимальной (<see cref="Min"/>) и максимальной (<see cref="Max"/>) точками.
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Bounds2<TNumber> : IEquatable<Bounds2<TNumber>>, IComparable<Bounds2<TNumber>>, ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Пустые (нулевые) границы в начале координат.
        /// </summary>
        public static readonly Bounds2<TNumber> Empty = new(Vector2<TNumber>.Zero, Vector2<TNumber>.Zero);

        /// <summary>
        /// Единичные границы с центром в (0, 0) и размером 1x1 (от -0.5 до 0.5).
        /// </summary>
        public static readonly Bounds2<TNumber> Unit = new(
            new Vector2<TNumber>(TNumber.CreateChecked(-0.5), TNumber.CreateChecked(-0.5)),
            new Vector2<TNumber>(TNumber.CreateChecked(0.5), TNumber.CreateChecked(0.5)));
        #endregion

        #region Static fields
        /// <summary>
        /// Текстовый формат отображения параметров границ.
        /// </summary>
        public static string ToStringFormat = "Min = ({0:0.00}, {1:0.00}); Max = ({2:0.00}, {3:0.00})";

        /// <summary>
        /// Текстовый формат отображения только значений параметров границ.
        /// </summary>
        public static string ToStringFormatValue = "{0:0.00}; {1:0.00}; {2:0.00}; {3:0.00}";
        #endregion

        #region Static methods
        /// <summary>
        /// Создание границ по центру и полному размеру (<see cref="Size2{TNumber}"/>).
        /// </summary>
        /// <param name="center">Центр границ.</param>
        /// <param name="size">Полный размер границ.</param>
        /// <returns>Границы по центру и полному размеру.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Bounds2<TNumber> FromCenterAndSize(in Vector2<TNumber> center, in Size2<TNumber> size)
        {
            var two = TNumber.CreateChecked(2);
            var halfW = size.Width / two;
            var halfH = size.Height / two;
            return new Bounds2<TNumber>(
                new Vector2<TNumber>(center.X - halfW, center.Y - halfH),
                new Vector2<TNumber>(center.X + halfW, center.Y + halfH));
        }

        /// <summary>
        /// Создание границ по центру и половинам размеров (Extents).
        /// </summary>
        /// <param name="center">Центр границ.</param>
        /// <param name="extents">Половины размеров границ.</param>
        /// <returns>Границы по центру и половинам размеров.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Bounds2<TNumber> FromCenterAndExtents(in Vector2<TNumber> center, in Vector2<TNumber> extents)
        {
            return new Bounds2<TNumber>(center - extents, center + extents);
        }

        /// <summary>
        /// Создание границ из двух произвольных точек с автоматическим упорядочиванием Min и Max.
        /// </summary>
        /// <param name="a">Первая точка.</param>
        /// <param name="b">Вторая точка.</param>
        /// <returns>Границы из двух произвольных точек с автоматическим упорядочиванием Min и Max.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Bounds2<TNumber> FromMinMax(in Vector2<TNumber> a, in Vector2<TNumber> b)
        {
            return new Bounds2<TNumber>(Vector2<TNumber>.Min(in a, in b), Vector2<TNumber>.Max(in a, in b));
        }

        /// <summary>
        /// Построение минимального ограничивающего прямоугольника для набора точек.
        /// </summary>
        /// <param name="points">Набор точек.</param>
        /// <returns>Минимальный ограничивающий прямоугольник для набора точек.</returns>
        public static Bounds2<TNumber> FromPoints(ReadOnlySpan<Vector2<TNumber>> points)
        {
            if (points.IsEmpty)
            {
                return Empty;
            }

            var min = points[0];
            var max = points[0];

            for (var i = 1; i < points.Length; i++)
            {
                min = Vector2<TNumber>.Min(in min, in points[i]);
                max = Vector2<TNumber>.Max(in max, in points[i]);
            }

            return new Bounds2<TNumber>(min, max);
        }

        /// <summary>
        /// Построение минимального ограничивающего прямоугольника для перечисления точек.
        /// </summary>
        /// <param name="points">Перечисление точек.</param>
        /// <returns>Минимальный ограничивающий прямоугольник для перечисления точек.</returns>
        public static Bounds2<TNumber> FromPoints(IEnumerable<Vector2<TNumber>> points)
        {
            ArgumentNullException.ThrowIfNull(points);

            using var enumerator = points.GetEnumerator();
            if (!enumerator.MoveNext())
            {
                return Empty;
            }

            var min = enumerator.Current;
            var max = enumerator.Current;

            while (enumerator.MoveNext())
            {
                var p = enumerator.Current;
                min = Vector2<TNumber>.Min(in min, in p);
                max = Vector2<TNumber>.Max(in max, in p);
            }

            return new Bounds2<TNumber>(min, max);
        }

        /// <summary>
        /// Вычисление пересечения двух ограничивающих прямоугольников.
        /// </summary>
        /// <param name="a">Первые границы.</param>
        /// <param name="b">Вторые границы.</param>
        /// <returns>Пересечение двух ограничивающих прямоугольников.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Bounds2<TNumber> Intersect(in Bounds2<TNumber> a, in Bounds2<TNumber> b)
        {
            var min = Vector2<TNumber>.Max(in a.Min, in b.Min);
            var max = Vector2<TNumber>.Min(in a.Max, in b.Max);

            if (max.X >= min.X && max.Y >= min.Y)
            {
                return new Bounds2<TNumber>(min, max);
            }

            return Empty;
        }

        /// <summary>
        /// Объединение двух ограничивающих прямоугольников.
        /// </summary>
        /// <param name="a">Первые границы.</param>
        /// <param name="b">Вторые границы.</param>
        /// <returns>Объединение двух ограничивающих прямоугольников.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Bounds2<TNumber> Union(in Bounds2<TNumber> a, in Bounds2<TNumber> b)
        {
            return new Bounds2<TNumber>(
                Vector2<TNumber>.Min(in a.Min, in b.Min),
                Vector2<TNumber>.Max(in a.Max, in b.Max));
        }

        /// <summary>
        /// Линейная интерполяция двух границ.
        /// </summary>
        /// <param name="from">Начальные границы.</param>
        /// <param name="to">Конечные границы.</param>
        /// <param name="time">Время интерполяции (0.0 - 1.0).</param>
        /// <returns>Линейно интерполированные границы.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Bounds2<TNumber> Lerp(in Bounds2<TNumber> from, in Bounds2<TNumber> to, double time)
        {
            return new Bounds2<TNumber>(
                Vector2<TNumber>.Lerp(in from.Min, in to.Min, time),
                Vector2<TNumber>.Lerp(in from.Max, in to.Max, time));
        }

        /// <summary>
        /// Аппроксимация равенства двух границ.
        /// </summary>
        /// <param name="a">Первые границы.</param>
        /// <param name="b">Вторые границы.</param>
        /// <param name="epsilon">Точность сравнения.</param>
        /// <returns>Признак приблизительного равенства двух границ.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Bounds2<TNumber> a, in Bounds2<TNumber> b, double epsilon = 0.001)
        {
            return Vector2<TNumber>.Approximately(in a.Min, in b.Min, epsilon) &&
                   Vector2<TNumber>.Approximately(in a.Max, in b.Max, epsilon);
        }

        /// <summary>
        /// Десериализация границ из строки формата "MinX;MinY;MaxX;MaxY".
        /// </summary>
        /// <param name="data">Строка формата "MinX;MinY;MaxX;MaxY".</param>
        /// <returns>Границы из строки формата "MinX;MinY;MaxX;MaxY".</returns>
        public static Bounds2<TNumber> DeserializeFromString(ReadOnlySpan<char> data)
        {
            if (data.IsEmpty)
            {
                return Empty;
            }

            Span<Range> ranges = stackalloc Range[5];
            var count = data.Split(ranges, ';', StringSplitOptions.TrimEntries);
            if (count != 4)
            {
                throw new FormatException($"Некорректный формат строки границ: '{data}'. Ожидалось 4 значения через ';'.");
            }

            var minX = TNumber.Parse(data[ranges[0]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var minY = TNumber.Parse(data[ranges[1]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var maxX = TNumber.Parse(data[ranges[2]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var maxY = TNumber.Parse(data[ranges[3]], NumberStyles.Any, CultureInfo.InvariantCulture);

            return new Bounds2<TNumber>(new Vector2<TNumber>(minX, minY), new Vector2<TNumber>(maxX, maxY));
        }
        #endregion

        #region Fields
        /// <summary>
        /// Минимальная точка границ (нижний левый угол).
        /// </summary>
        public readonly Vector2<TNumber> Min;

        /// <summary>
        /// Максимальная точка границ (верхний правый угол).
        /// </summary>
        public readonly Vector2<TNumber> Max;
        #endregion

        #region Properties
        /// <summary>
        /// Полный размер границ (<see cref="Size2{TNumber}"/>).
        /// </summary>
        public Size2<TNumber> Size
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(Max.X - Min.X, Max.Y - Min.Y);
        }

        /// <summary>
        /// Ширина границ (Max.X - Min.X).
        /// </summary>
        public TNumber Width
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Max.X - Min.X;
        }

        /// <summary>
        /// Высота границ (Max.Y - Min.Y).
        /// </summary>
        public TNumber Height
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Max.Y - Min.Y;
        }

        /// <summary>
        /// Геометрический центр границ.
        /// </summary>
        public Vector2<TNumber> Center
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(
                (TNumber.CreateChecked(Min.X) + TNumber.CreateChecked(Max.X)) * TNumber.CreateChecked(0.5),
                (TNumber.CreateChecked(Min.Y) + TNumber.CreateChecked(Max.Y)) * TNumber.CreateChecked(0.5));
        }

        /// <summary>
        /// Половины размеров границ от центра (Extents = Size / 2).
        /// </summary>
        public Vector2<TNumber> Extents
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(
                (TNumber.CreateChecked(Max.X) - TNumber.CreateChecked(Min.X)) * TNumber.CreateChecked(0.5),
                (TNumber.CreateChecked(Max.Y) - TNumber.CreateChecked(Min.Y)) * TNumber.CreateChecked(0.5));
        }

        /// <summary>
        /// Признак пустых или некорректных границ (Width &lt;= 0 или Height &lt;= 0).
        /// </summary>
        public bool IsEmpty
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Max.X <= Min.X || Max.Y <= Min.Y;
        }

        /// <summary>
        /// Площадь ограничивающего прямоугольника.
        /// </summary>
        public TNumber Area
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.CreateChecked(Width) * TNumber.CreateChecked(Height);
        }

        /// <summary>
        /// Периметр ограничивающего прямоугольника.
        /// </summary>
        public TNumber Perimeter
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => TNumber.CreateChecked(2.0) * (TNumber.CreateChecked(Width) + TNumber.CreateChecked(Height));
        }

        /// <summary>
        /// Длина диагонали ограничивающего прямоугольника.
        /// </summary>
        public TNumber Diagonal
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Vector2<TNumber>.Distance(in Min, in Max);
        }

        /// <summary>
        /// Угловая точка (Min.X, Min.Y).
        /// </summary>
        public Vector2<TNumber> BottomLeft
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Min;
        }

        /// <summary>
        /// Угловая точка (Max.X, Min.Y).
        /// </summary>
        public Vector2<TNumber> BottomRight
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(Max.X, Min.Y);
        }

        /// <summary>
        /// Угловая точка (Min.X, Max.Y).
        /// </summary>
        public Vector2<TNumber> TopLeft
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(Min.X, Max.Y);
        }

        /// <summary>
        /// Угловая точка (Max.X, Max.Y).
        /// </summary>
        public Vector2<TNumber> TopRight
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Max;
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует границы указанными минимальной и максимальной точками.
        /// </summary>
        /// <param name="min">Минимальная точка границ.</param>
        /// <param name="max">Максимальная точка границ.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Bounds2(Vector2<TNumber> min, Vector2<TNumber> max)
        {
            Min = min;
            Max = max;
        }

        /// <summary>
        /// Конструктор инициализирует границы координатами минимальной и максимальной точек.
        /// </summary>
        /// <param name="minX">Минимальная координата X.</param>
        /// <param name="minY">Минимальная координата Y.</param>
        /// <param name="maxX">Максимальная координата X.</param>
        /// <param name="maxY">Максимальная координата Y.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Bounds2(TNumber minX, TNumber minY, TNumber maxX, TNumber maxY)
        {
            Min = new Vector2<TNumber>(minX, minY);
            Max = new Vector2<TNumber>(maxX, maxY);
        }

        /// <summary>
        /// Конструктор инициализирует границы из прямоугольника <see cref="Rect2{TNumber}"/>.
        /// </summary>
        /// <param name="rect">Прямоугольник.</param>
        /// <returns>Границы из прямоугольника.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Bounds2(Rect2<TNumber> rect)
        {
            Min = new Vector2<TNumber>(rect.X, rect.Y);
            Max = new Vector2<TNumber>(rect.X + rect.Width, rect.Y + rect.Height);
        }

        /// <summary>
        /// Конструктор инициализирует границы копированием других границ.
        /// </summary>
        /// <param name="source">Исходные границы.</param>
        /// <returns>Границы копированием других границ.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Bounds2(Bounds2<TNumber> source)
        {
            Min = source.Min;
            Max = source.Max;
        }

        /// <summary>
        /// Конструктор инициализирует границы из векторов <see cref="System.Numerics.Vector2"/>.
        /// </summary>
        /// <param name="min">Минимальная точка.</param>
        /// <param name="max">Максимальная точка.</param>
        /// <returns>Границы из векторов <see cref="System.Numerics.Vector2"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Bounds2(System.Numerics.Vector2 min, System.Numerics.Vector2 max)
        {
            Min = new Vector2<TNumber>(min);
            Max = new Vector2<TNumber>(max);
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конструктор инициализирует границы из векторов <see cref="UnityEngine.Vector2"/>.
        /// </summary>
        /// <param name="min">Минимальная точка.</param>
        /// <param name="max">Максимальная точка.</param>
        /// <returns>Границы из векторов <see cref="UnityEngine.Vector2"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Bounds2(UnityEngine.Vector2 min, UnityEngine.Vector2 max)
        {
            Min = new Vector2<TNumber>(min);
            Max = new Vector2<TNumber>(max);
        }

        /// <summary>
        /// Конструктор инициализирует границы из <see cref="UnityEngine.Rect"/>.
        /// </summary>
        /// <param name="rect">Прямоугольник.</param>
        /// <returns>Границы из <see cref="UnityEngine.Rect"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Bounds2(UnityEngine.Rect rect)
        {
            Min = new Vector2<TNumber>(TNumber.CreateChecked(rect.xMin), TNumber.CreateChecked(rect.yMin));
            Max = new Vector2<TNumber>(TNumber.CreateChecked(rect.xMax), TNumber.CreateChecked(rect.yMax));
        }

        /// <summary>
        /// Конструктор инициализирует границы проекцией XY из 3D-границ <see cref="UnityEngine.Bounds"/>.
        /// </summary>
        /// <param name="bounds">3D-границы.</param>
        /// <returns>Границы из 3D-границ.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Bounds2(UnityEngine.Bounds bounds)
        {
            Min = new Vector2<TNumber>(TNumber.CreateChecked(bounds.min.x), TNumber.CreateChecked(bounds.min.y));
            Max = new Vector2<TNumber>(TNumber.CreateChecked(bounds.max.x), TNumber.CreateChecked(bounds.max.y));
        }
#endif
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет, равен ли текущий объект другому объекту того же типа.
        /// </summary>
        /// <param name="obj">Другой объект.</param>
        /// <returns>Признак равенства текущего объекта другому объекту того же типа.</returns>
        public override bool Equals(object? obj)
        {
            return obj is Bounds2<TNumber> bounds && Equals(bounds);
        }

        /// <summary>
        /// Проверка равенства границ по значению.
        /// </summary>
        /// <param name="other">Другие границы.</param>
        /// <returns>Признак равенства границ по значению.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Bounds2<TNumber> other)
        {
            return Min == other.Min && Max == other.Max;
        }

        /// <summary>
        /// Лексикографическое сравнение границ (сначала по Min, затем по Max).
        /// </summary>
        /// <param name="other">Другие границы.</param>
        /// <returns>Результат лексикографического сравнения границ (сначала по Min, затем по Max).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Bounds2<TNumber> other)
        {
            var cmpMin = Min.CompareTo(other.Min);
            return cmpMin != 0 ? cmpMin : Max.CompareTo(other.Max);
        }

        /// <summary>
        /// Получение хеш-кода границ.
        /// </summary>
        /// <returns>Хеш-код границ.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return HashCode.Combine(Min, Max);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление границ.</returns>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormat, Min.X, Min.Y, Max.X, Max.Y);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <param name="formatProvider">Поставщик формата.</param>
        /// <returns>Текстовое представление границ с указанным форматом компонент.</returns>
        public string ToString(string? format, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.InvariantCulture;
            return $"Min = ({Min.X.ToString(format, provider)}, {Min.Y.ToString(format, provider)}); " +
                   $"Max = ({Max.X.ToString(format, provider)}, {Max.Y.ToString(format, provider)})";
        }

        /// <summary>
        /// Форматирование границ в буфер символов без аллокаций.
        /// </summary>
        /// <param name="destination">Буфер символов.</param>
        /// <param name="charsWritten">Количество записанных символов.</param>
        /// <param name="format">Формат компонент.</param>
        /// <param name="provider">Поставщик формата.</param>
        /// <returns>Признак успешного форматирования границ в буфер символов.</returns>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null)
        {
            var fmtProvider = provider ?? CultureInfo.InvariantCulture;
            var fmt = format.IsEmpty ? null : format.ToString();
            return destination.TryWrite(fmtProvider,
                $"Min = ({Min.X.ToString(fmt, fmtProvider)}, {Min.Y.ToString(fmt, fmtProvider)}); " +
                $"Max = ({Max.X.ToString(fmt, fmtProvider)}, {Max.Y.ToString(fmt, fmtProvider)})",
                out charsWritten);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров.
        /// </summary>
        /// <returns>Текстовое представление только значений параметров.</returns>
        public string ToStringValue()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormatValue, Min.X, Min.Y, Max.X, Max.Y);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров с указанным форматом.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <returns>Текстовое представление только значений параметров с указанным форматом.</returns>
        public string ToStringValue(string format)
        {
            var provider = CultureInfo.InvariantCulture;
            return $"{Min.X.ToString(format, provider)}; {Min.Y.ToString(format, provider)}; " +
                   $"{Max.X.ToString(format, provider)}; {Max.Y.ToString(format, provider)}";
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сравнение границ на равенство.
        /// </summary>
        /// <param name="left">Левая граница.</param>
        /// <param name="right">Правая граница.</param>
        /// <returns>Признак равенства левой и правой границ.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Bounds2<TNumber> left, Bounds2<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение границ на неравенство.
        /// </summary>
        /// <param name="left">Левая граница.</param>
        /// <param name="right">Правая граница.</param>
        /// <returns>Признак неравенства левой и правой границ.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Bounds2<TNumber> left, Bounds2<TNumber> right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше".
        /// </summary>
        /// <param name="left">Левая граница.</param>
        /// <param name="right">Правая граница.</param>
        /// <returns>Признак меньшести левой и правой границ.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Bounds2<TNumber> left, Bounds2<TNumber> right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше".
        /// </summary>
        /// <param name="left">Левая граница.</param>
        /// <param name="right">Правая граница.</param>
        /// <returns>Признак большести левой и правой границ.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Bounds2<TNumber> left, Bounds2<TNumber> right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше или равно".
        /// </summary>
        /// <param name="left">Левая граница.</param>
        /// <param name="right">Правая граница.</param>
        /// <returns>Признак меньшести или равенства левой и правой границ.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Bounds2<TNumber> left, Bounds2<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше или равно".
        /// </summary>
        /// <param name="left">Левая граница.</param>
        /// <param name="right">Правая граница.</param>
        /// <returns>Признак большести или равенства левой и правой границ.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(Bounds2<TNumber> left, Bounds2<TNumber> right)
        {
            return left.CompareTo(right) >= 0;
        }
        #endregion

        #region Operators conversion
        /// <summary>
        /// Неявное преобразование границ <see cref="Bounds2{TNumber}"/> в прямоугольник <see cref="Rect2{TNumber}"/>.
        /// </summary>
        /// <param name="bounds">Границы.</param>
        /// <returns>Прямоугольник из границ.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator Rect2<TNumber>(Bounds2<TNumber> bounds)
        {
            return new Rect2<TNumber>(bounds.Min.X, bounds.Min.Y, bounds.Width, bounds.Height);
        }

        /// <summary>
        /// Неявное преобразование прямоугольника <see cref="Rect2{TNumber}"/> в границы <see cref="Bounds2{TNumber}"/>.
        /// </summary>
        /// <param name="rect">Прямоугольник.</param>
        /// <returns>Границы из прямоугольника.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator Bounds2<TNumber>(Rect2<TNumber> rect)
        {
            return new Bounds2<TNumber>(rect);
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Явное преобразование в <see cref="UnityEngine.Rect"/>.
        /// </summary>
        /// <param name="bounds">Границы.</param>
        /// <returns>Прямоугольник из границ.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator UnityEngine.Rect(Bounds2<TNumber> bounds)
        {
            return new UnityEngine.Rect(
                float.CreateChecked(bounds.Min.X),
                float.CreateChecked(bounds.Min.Y),
                float.CreateChecked(bounds.Width),
                float.CreateChecked(bounds.Height));
        }

        /// <summary>
        /// Явное преобразование из <see cref="UnityEngine.Rect"/>.
        /// </summary>
        /// <param name="rect">Прямоугольник.</param>
        /// <returns>Границы из <see cref="UnityEngine.Rect"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Bounds2<TNumber>(UnityEngine.Rect rect)
        {
            return new Bounds2<TNumber>(rect);
        }
#endif
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает копию границ с изменённой минимальной точкой.
        /// </summary>
        /// <param name="min">Минимальная точка.</param>
        /// <returns>Границы с изменённой минимальной точкой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Bounds2<TNumber> WithMin(in Vector2<TNumber> min) => new(min, Max);

        /// <summary>
        /// Возвращает копию границ с изменённой максимальной точкой.
        /// </summary>
        /// <param name="max">Максимальная точка.</param>
        /// <returns>Границы с изменённой максимальной точкой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Bounds2<TNumber> WithMax(in Vector2<TNumber> max) => new(Min, max);

        /// <summary>
        /// Возвращает границы, смещённые на заданный вектор.
        /// </summary>
        /// <param name="offset">Вектор смещения.</param>
        /// <returns>Границы, смещённые на заданный вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Bounds2<TNumber> Offset(in Vector2<TNumber> offset) => new(Min + offset, Max + offset);

        /// <summary>
        /// Возвращает границы, смещённые на заданные значения.
        /// </summary>
        /// <param name="dx">Смещение по X.</param>
        /// <param name="dy">Смещение по Y.</param>
        /// <returns>Границы, смещённые на заданные значения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Bounds2<TNumber> Offset(TNumber dx, TNumber dy) => new(Min.Offset(dx, dy), Max.Offset(dx, dy));

        /// <summary>
        /// Расширение границ во все стороны от центра на заданные величины по X и Y.
        /// </summary>
        /// <param name="amountX">Величина смещения по X.</param>
        /// <param name="amountY">Величина смещения по Y.</param>
        /// <returns>Границы, расширенные на заданные величины.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Bounds2<TNumber> Expand(TNumber amountX, TNumber amountY)
        {
            var delta = new Vector2<TNumber>(amountX, amountY);
            return new Bounds2<TNumber>(Min - delta, Max + delta);
        }

        /// <summary>
        /// Расширение границ во все стороны от центра на одинаковую величину.
        /// </summary>
        /// <param name="amount">Величина смещения по X и Y.</param>
        /// <returns>Границы, расширенные на заданную величину.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Bounds2<TNumber> Expand(TNumber amount) => Expand(amount, amount);

        /// <summary>
        /// Расширение границ для включения указанной точки.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Границы, расширенные для включения указанной точки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Bounds2<TNumber> Encapsulate(in Vector2<TNumber> point)
        {
            return new Bounds2<TNumber>(
                Vector2<TNumber>.Min(in Min, in point),
                Vector2<TNumber>.Max(in Max, in point));
        }

        /// <summary>
        /// Расширение границ для включения других границ.
        /// </summary>
        /// <param name="other">Другие границы.</param>
        /// <returns>Границы, расширенные для включения других границ.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Bounds2<TNumber> Encapsulate(in Bounds2<TNumber> other)
        {
            return Union(in this, in other);
        }

        /// <summary>
        /// Проверка попадания точки внутрь границ (включая края).
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Признак попадания точки внутрь границ (включая края).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Vector2<TNumber> point)
        {
            return point.X >= Min.X && point.X <= Max.X &&
                   point.Y >= Min.Y && point.Y <= Max.Y;
        }

        /// <summary>
        /// Проверка полного вхождения других границ внутрь текущих.
        /// </summary>
        /// <param name="other">Другие границы.</param>
        /// <returns>Признак полного вхождения других границ внутрь текущих.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Bounds2<TNumber> other)
        {
            return other.Min.X >= Min.X && other.Max.X <= Max.X &&
                   other.Min.Y >= Min.Y && other.Max.Y <= Max.Y;
        }

        /// <summary>
        /// Проверка полного вхождения окружности внутрь границ.
        /// </summary>
        /// <param name="circle">Окружность.</param>
        /// <returns>Признак полного вхождения окружности внутрь границ.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Circle2<TNumber> circle)
        {
            return (circle.Center.X - circle.Radius) >= Min.X &&
                   (circle.Center.X + circle.Radius) <= Max.X &&
                   (circle.Center.Y - circle.Radius) >= Min.Y &&
                   (circle.Center.Y + circle.Radius) <= Max.Y;
        }

        /// <summary>
        /// Проверка пересечения или касания с другими границами.
        /// </summary>
        /// <param name="other">Другие границы.</param>
        /// <returns>Признак пересечения или касания с другими границами.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Bounds2<TNumber> other)
        {
            return Min.X <= other.Max.X && Max.X >= other.Min.X &&
                   Min.Y <= other.Max.Y && Max.Y >= other.Min.Y;
        }

        /// <summary>
        /// Проверка пересечения или касания с окружностью (кругом).
        /// </summary>
        /// <param name="circle">Окружность.</param>
        /// <returns>Признак пересечения или касания с окружностью (кругом).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Circle2<TNumber> circle)
        {
            var closest = ClosestPoint(in circle.Center);
            var target = new Vector2<double>(double.CreateChecked(circle.Center.X), double.CreateChecked(circle.Center.Y));
            var r = double.CreateChecked(circle.Radius);
            return Vector2<double>.SqrDistance(in closest, in target) <= (r * r);
        }

        /// <summary>
        /// Проверка пересечения или касания с лучом.
        /// </summary>
        /// <param name="ray">Луч.</param>
        /// <returns>Признак пересечения или касания с лучом.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Ray2<TNumber> ray)
        {
            return Ray2<TNumber>.TryIntersect(in ray, ToRect2(), out _);
        }

        /// <summary>
        /// Проверка пересечения или касания с отрезком.
        /// </summary>
        /// <param name="segment">Отрезок.</param>
        /// <returns>Признак пересечения или касания с отрезком.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Segment2<TNumber> segment)
        {
            return segment.IntersectsWith(ToRect2());
        }

        /// <summary>
        /// Вычисление ближайшей точки на границах (внутри или на краях) к заданной точке.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Ближайшая точка на границах (внутри или на краях) к заданной точке.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<double> ClosestPoint(in Vector2<TNumber> point)
        {
            var clampedX = TNumber.Clamp(point.X, Min.X, Max.X);
            var clampedY = TNumber.Clamp(point.Y, Min.Y, Max.Y);
            return new Vector2<double>(double.CreateChecked(clampedX), double.CreateChecked(clampedY));
        }

        /// <summary>
        /// Вычисление квадрата кратчайшего расстояния от точки до границ (0, если точка внутри).
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Квадрат кратчайшего расстояния от точки до границ (0, если точка внутри).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber SqrDistanceToPoint(in Vector2<TNumber> point)
        {
            var closest = ClosestPoint(in point);
            var dx = closest.X - double.CreateChecked(point.X);
            var dy = closest.Y - double.CreateChecked(point.Y);
            return TNumber.CreateChecked((dx * dx) + (dy * dy));
        }

        /// <summary>
        /// Вычисление кратчайшего расстояния от точки до границ (0, если точка внутри).
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Кратчайшее расстояние от точки до границ (0, если точка внутри).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber DistanceToPoint(in Vector2<TNumber> point)
        {
            return TNumber.CreateChecked(Math.Sqrt(double.CreateChecked(SqrDistanceToPoint(in point))));
        }

        /// <summary>
        /// Вычисление знакового расстояния от точки до границ (отрицательное — внутри, 0 — на границе, положительное — снаружи).
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Знаковое расстояние от точки до границ (отрицательное — внутри, 0 — на границе, положительное — снаружи).</returns>
        public TNumber SignedDistance(in Vector2<TNumber> point)
        {
            var center = Center;
            var extents = Extents;

            var dx = Math.Abs(double.CreateChecked(point.X) - double.CreateChecked(center.X)) - double.CreateChecked(extents.X);
            var dy = Math.Abs(double.CreateChecked(point.Y) - double.CreateChecked(center.Y)) - double.CreateChecked(extents.Y);

            var outsideX = Math.Max(dx, 0.0);
            var outsideY = Math.Max(dy, 0.0);
            var outsideDist = Math.Sqrt((outsideX * outsideX) + (outsideY * outsideY));
            var insideDist = Math.Min(Math.Max(dx, dy), 0.0);

            return TNumber.CreateChecked(outsideDist + insideDist);
        }

        /// <summary>
        /// Трансформация AABB матрицей <see cref="Matrix3x2{TNumber}"/> с пересчётом нового AABB по всем 4 вершинам.
        /// </summary>
        /// <param name="matrix">Матрица трансформации.</param>
        /// <returns>Границы, трансформированные матрицей.</returns>
        public Bounds2<TNumber> Transform(in Matrix3x2<TNumber> matrix)
        {
            var p0 = BottomLeft.TransformAsPoint(in matrix);
            var p1 = BottomRight.TransformAsPoint(in matrix);
            var p2 = TopLeft.TransformAsPoint(in matrix);
            var p3 = TopRight.TransformAsPoint(in matrix);

            var min = Vector2<TNumber>.Min(Vector2<TNumber>.Min(in p0, in p1), Vector2<TNumber>.Min(in p2, in p3));
            var max = Vector2<TNumber>.Max(Vector2<TNumber>.Max(in p0, in p1), Vector2<TNumber>.Max(in p2, in p3));

            return new Bounds2<TNumber>(min, max);
        }

        /// <summary>
        /// Преобразование границ в прямоугольник <see cref="Rect2{TNumber}"/>.
        /// </summary>
        /// <returns>Прямоугольник из границ.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Rect2<TNumber> ToRect2()
        {
            return new Rect2<TNumber>(Min.X, Min.Y, Width, Height);
        }

        /// <summary>
        /// Аппроксимация равенства двух границ.
        /// </summary>
        /// <param name="other">Другие границы.</param>
        /// <param name="epsilon">Точность сравнения.</param>
        /// <returns>Признак приблизительного равенства двух границ.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Bounds2<TNumber> other, double epsilon = 0.001)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Сериализация границ в строку формата "MinX;MinY;MaxX;MaxY".
        /// </summary>
        /// <returns>Строка формата "MinX;MinY;MaxX;MaxY".</returns>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{Min.X};{Min.Y};{Max.X};{Max.Y}");
        }

        /// <summary>
        /// Конвертация границ в другой числовой тип <typeparamref name="TTarget"/>.
        /// </summary>
        /// <typeparam name="TTarget">Числовой тип для преобразования.</typeparam>
        /// <returns>Границы, преобразованные в другой числовой тип.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Bounds2<TTarget> ToBounds2<TTarget>()
            where TTarget : unmanaged, INumber<TTarget>
        {
            return new Bounds2<TTarget>(Min.ToVector2<TTarget>(), Max.ToVector2<TTarget>());
        }
        #endregion
    }
    /**@}*/
}
