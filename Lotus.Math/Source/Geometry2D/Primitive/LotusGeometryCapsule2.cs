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
    /// Структура капсулы (стадиона) в двухмерном пространстве.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип координат оси и радиуса капсулы.</typeparam>
    /// <remarks>
    /// Неизменяемая обобщённая реализация двухмерной капсулы на базе Generic Math,
    /// представляющей собой область на расстоянии не более <see cref="Radius"/> от центрального отрезка (<see cref="Start"/>, <see cref="End"/>).
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Capsule2<TNumber> : IEquatable<Capsule2<TNumber>>, IComparable<Capsule2<TNumber>>, ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Вырожденная пустая капсула в начале координат.
        /// </summary>
        public static readonly Capsule2<TNumber> Empty = new(Vector2<TNumber>.Zero, Vector2<TNumber>.Zero, TNumber.Zero);
        #endregion

        #region Static fields
        /// <summary>
        /// Текстовый формат отображения параметров капсулы.
        /// </summary>
        public static string ToStringFormat = "Start = {0:0.00}, {1:0.00}; End = {2:0.00}, {3:0.00}; Radius = {4:0.00}";

        /// <summary>
        /// Текстовый формат отображения только значений параметров капсулы.
        /// </summary>
        public static string ToStringFormatValue = "{0:0.00}; {1:0.00}; {2:0.00}; {3:0.00}; {4:0.00}";
        #endregion

        #region Static methods
        /// <summary>
        /// Создание вертикальной капсулы по центру, полной высоте и радиусу (аналогично параметрам коллайдера в Unity).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Capsule2<TNumber> CreateVertical(in Vector2<TNumber> center, double totalHeight, TNumber radius)
        {
            var r = double.CreateChecked(radius);
            var halfAxis = Math.Max(0.0, (totalHeight * 0.5) - r);
            var cy = double.CreateChecked(center.Y);

            return new Capsule2<TNumber>(
                new Vector2<TNumber>(center.X, TNumber.CreateChecked(cy - halfAxis)),
                new Vector2<TNumber>(center.X, TNumber.CreateChecked(cy + halfAxis)),
                radius);
        }

        /// <summary>
        /// Создание горизонтальной капсулы по центру, полной ширине и радиусу.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Capsule2<TNumber> CreateHorizontal(in Vector2<TNumber> center, double totalWidth, TNumber radius)
        {
            var r = double.CreateChecked(radius);
            var halfAxis = Math.Max(0.0, (totalWidth * 0.5) - r);
            var cx = double.CreateChecked(center.X);

            return new Capsule2<TNumber>(
                new Vector2<TNumber>(TNumber.CreateChecked(cx - halfAxis), center.Y),
                new Vector2<TNumber>(TNumber.CreateChecked(cx + halfAxis), center.Y),
                radius);
        }

        /// <summary>
        /// Создание капсулы по центру, полной длине (вдоль оси), радиусу и углу поворота в радианах.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Capsule2<TNumber> FromCenter(in Vector2<TNumber> center, double totalLength, TNumber radius, double angleRadians = 0.0)
        {
            var r = double.CreateChecked(radius);
            var halfAxis = Math.Max(0.0, (totalLength * 0.5) - r);
            var (sin, cos) = Math.SinCos(angleRadians);

            var cx = double.CreateChecked(center.X);
            var cy = double.CreateChecked(center.Y);
            var dx = cos * halfAxis;
            var dy = sin * halfAxis;

            return new Capsule2<TNumber>(
                new Vector2<TNumber>(TNumber.CreateChecked(cx - dx), TNumber.CreateChecked(cy - dy)),
                new Vector2<TNumber>(TNumber.CreateChecked(cx + dx), TNumber.CreateChecked(cy + dy)),
                radius);
        }

        /// <summary>
        /// Вычисление квадрата кратчайшего расстояния между двумя отрезками в 2D.
        /// </summary>
        public static double SqrSegmentDistance(in Segment2<TNumber> seg1, in Segment2<TNumber> seg2)
        {
            if (Segment2<TNumber>.TryIntersect(in seg1, in seg2, out _))
            {
                return 0.0;
            }

            var d1 = seg1.SqrDistanceToPoint(in seg2.Start);
            var d2 = seg1.SqrDistanceToPoint(in seg2.End);
            var d3 = seg2.SqrDistanceToPoint(in seg1.Start);
            var d4 = seg2.SqrDistanceToPoint(in seg1.End);

            return Math.Min(Math.Min(d1, d2), Math.Min(d3, d4));
        }

        /// <summary>
        /// Линейная интерполяция двух капсул.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Capsule2<TNumber> Lerp(in Capsule2<TNumber> from, in Capsule2<TNumber> to, double time)
        {
            var rFrom = double.CreateChecked(from.Radius);
            var rTo = double.CreateChecked(to.Radius);
            return new Capsule2<TNumber>(
                Vector2<TNumber>.Lerp(in from.Start, in to.Start, time),
                Vector2<TNumber>.Lerp(in from.End, in to.End, time),
                TNumber.CreateChecked(rFrom + ((rTo - rFrom) * time)));
        }

        /// <summary>
        /// Аппроксимация равенства двух капсул.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Capsule2<TNumber> a, in Capsule2<TNumber> b, double epsilon = 0.001)
        {
            return Vector2<TNumber>.Approximately(in a.Start, in b.Start, epsilon) &&
                   Vector2<TNumber>.Approximately(in a.End, in b.End, epsilon) &&
                   Math.Abs(double.CreateChecked(a.Radius) - double.CreateChecked(b.Radius)) < epsilon;
        }

        /// <summary>
        /// Десериализация капсулы из строки формата "StartX;StartY;EndX;EndY;Radius".
        /// </summary>
        public static Capsule2<TNumber> DeserializeFromString(ReadOnlySpan<char> data)
        {
            if (data.IsEmpty)
            {
                return Empty;
            }

            Span<Range> ranges = stackalloc Range[6];
            var count = data.Split(ranges, ';', StringSplitOptions.TrimEntries);
            if (count != 5)
            {
                throw new FormatException($"Некорректный формат строки капсулы: '{data}'. Ожидалось 5 значений через ';'.");
            }

            var sx = TNumber.Parse(data[ranges[0]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var sy = TNumber.Parse(data[ranges[1]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var ex = TNumber.Parse(data[ranges[2]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var ey = TNumber.Parse(data[ranges[3]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var r = TNumber.Parse(data[ranges[4]], NumberStyles.Any, CultureInfo.InvariantCulture);

            return new Capsule2<TNumber>(new Vector2<TNumber>(sx, sy), new Vector2<TNumber>(ex, ey), r);
        }
        #endregion

        #region Fields
        /// <summary>
        /// Начальная точка центральной оси капсулы.
        /// </summary>
        public readonly Vector2<TNumber> Start;

        /// <summary>
        /// Конечная точка центральной оси капсулы.
        /// </summary>
        public readonly Vector2<TNumber> End;

        /// <summary>
        /// Радиус скругления и полуширина капсулы.
        /// </summary>
        public readonly TNumber Radius;
        #endregion

        #region Properties
        /// <summary>
        /// Центральный отрезок (ось) капсулы.
        /// </summary>
        public Segment2<TNumber> Axis
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(Start, End);
        }

        /// <summary>
        /// Геометрический центр капсулы.
        /// </summary>
        public Vector2<double> Center
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(
                (double.CreateChecked(Start.X) + double.CreateChecked(End.X)) * 0.5,
                (double.CreateChecked(Start.Y) + double.CreateChecked(End.Y)) * 0.5);
        }

        /// <summary>
        /// Вектор оси от <see cref="Start"/> к <see cref="End"/>.
        /// </summary>
        public Vector2<TNumber> Direction
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => End - Start;
        }

        /// <summary>
        /// Единичный вектор направления оси капсулы.
        /// </summary>
        public Vector2<TNumber> DirectionUnit
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => (End - Start).Normalized;
        }

        /// <summary>
        /// Длина центрального отрезка (расстояние между центрами полуокружностей).
        /// </summary>
        public double AxisLength
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Vector2<TNumber>.Distance(in Start, in End);
        }

        /// <summary>
        /// Полная длина капсулы вдоль её главной оси (AxisLength + 2 * Radius).
        /// </summary>
        public double TotalLength
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => AxisLength + (2.0 * double.CreateChecked(Radius));
        }

        /// <summary>
        /// Диаметр (ширина) капсулы поперёк главной оси (2 * Radius).
        /// </summary>
        public double Diameter
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => 2.0 * double.CreateChecked(Radius);
        }

        /// <summary>
        /// Признак вырожденной капсулы (радиус меньше или равен нулю).
        /// </summary>
        public bool IsEmpty
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Radius <= TNumber.Zero;
        }

        /// <summary>
        /// Признак того, что капсула вырождена в обычный круг (Start == End).
        /// </summary>
        public bool IsCircle
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Start == End;
        }

        /// <summary>
        /// Периметр капсулы: 2 * π * R + 2 * AxisLength.
        /// </summary>
        public double Perimeter
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => (2.0 * Math.PI * double.CreateChecked(Radius)) + (2.0 * AxisLength);
        }

        /// <summary>
        /// Площадь капсулы: π * R² + 2 * R * AxisLength.
        /// </summary>
        public double Area
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var r = double.CreateChecked(Radius);
                return (Math.PI * r * r) + (2.0 * r * AxisLength);
            }
        }

        /// <summary>
        /// Начальная торцевая окружность с центром в <see cref="Start"/>.
        /// </summary>
        public Circle2<TNumber> StartCircle
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(Start, Radius);
        }

        /// <summary>
        /// Конечная торцевая окружность с центром в <see cref="End"/>.
        /// </summary>
        public Circle2<TNumber> EndCircle
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(End, Radius);
        }

        /// <summary>
        /// Ограничивающий прямоугольник (AABB) капсулы.
        /// </summary>
        public Rect2<TNumber> Bounds
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var minX = TNumber.Min(Start.X, End.X) - Radius;
                var minY = TNumber.Min(Start.Y, End.Y) - Radius;
                var maxX = TNumber.Max(Start.X, End.X) + Radius;
                var maxY = TNumber.Max(Start.Y, End.Y) + Radius;
                return new Rect2<TNumber>(minX, minY, maxX - minX, maxY - minY);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует капсулу начальной и конечной точками оси и радиусом.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Capsule2(Vector2<TNumber> start, Vector2<TNumber> end, TNumber radius)
        {
            Start = start;
            End = end;
            Radius = radius;
        }

        /// <summary>
        /// Конструктор инициализирует капсулу на базе отрезка и радиуса.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Capsule2(Segment2<TNumber> segment, TNumber radius)
        {
            Start = segment.Start;
            End = segment.End;
            Radius = radius;
        }

        /// <summary>
        /// Конструктор инициализирует капсулу координатами оси и радиусом.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Capsule2(TNumber startX, TNumber startY, TNumber endX, TNumber endY, TNumber radius)
        {
            Start = new Vector2<TNumber>(startX, startY);
            End = new Vector2<TNumber>(endX, endY);
            Radius = radius;
        }

        /// <summary>
        /// Конструктор инициализирует капсулу копированием другой капсулы.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Capsule2(Capsule2<TNumber> source)
        {
            Start = source.Start;
            End = source.End;
            Radius = source.Radius;
        }

        /// <summary>
        /// Конструктор инициализирует капсулу из векторов <see cref="System.Numerics.Vector2"/> и радиуса.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Capsule2(System.Numerics.Vector2 start, System.Numerics.Vector2 end, TNumber radius)
        {
            Start = new Vector2<TNumber>(start);
            End = new Vector2<TNumber>(end);
            Radius = radius;
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конструктор инициализирует капсулу из векторов <see cref="UnityEngine.Vector2"/> и радиуса.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Capsule2(UnityEngine.Vector2 start, UnityEngine.Vector2 end, TNumber radius)
        {
            Start = new Vector2<TNumber>(start);
            End = new Vector2<TNumber>(end);
            Radius = radius;
        }
#endif
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет, равен ли текущий объект другому объекту того же типа.
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Capsule2<TNumber> capsule && Equals(capsule);
        }

        /// <summary>
        /// Проверка равенства капсул по значению.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Capsule2<TNumber> other)
        {
            return Start == other.Start && End == other.End && Radius == other.Radius;
        }

        /// <summary>
        /// Лексикографическое сравнение капсул (Start -> End -> Radius).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Capsule2<TNumber> other)
        {
            var cmpStart = Start.CompareTo(other.Start);
            if (cmpStart != 0) return cmpStart;

            var cmpEnd = End.CompareTo(other.End);
            return cmpEnd != 0 ? cmpEnd : Radius.CompareTo(other.Radius);
        }

        /// <summary>
        /// Получение хеш-кода капсулы.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return HashCode.Combine(Start, End, Radius);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormat, Start.X, Start.Y, End.X, End.Y, Radius);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        public string ToString(string? format, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.InvariantCulture;
            return $"Start = {Start.X.ToString(format, provider)}, {Start.Y.ToString(format, provider)}; " +
                   $"End = {End.X.ToString(format, provider)}, {End.Y.ToString(format, provider)}; " +
                   $"Radius = {Radius.ToString(format, provider)}";
        }

        /// <summary>
        /// Форматирование капсулы в буфер символов без аллокаций.
        /// </summary>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null)
        {
            var fmtProvider = provider ?? CultureInfo.InvariantCulture;
            var fmt = format.IsEmpty ? null : format.ToString();
            return destination.TryWrite(fmtProvider,
                $"Start = {Start.X.ToString(fmt, fmtProvider)}, {Start.Y.ToString(fmt, fmtProvider)}; " +
                $"End = {End.X.ToString(fmt, fmtProvider)}, {End.Y.ToString(fmt, fmtProvider)}; " +
                $"Radius = {Radius.ToString(fmt, fmtProvider)}",
                out charsWritten);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров.
        /// </summary>
        public string ToStringValue()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormatValue, Start.X, Start.Y, End.X, End.Y, Radius);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров с указанным форматом.
        /// </summary>
        public string ToStringValue(string format)
        {
            var provider = CultureInfo.InvariantCulture;
            return $"{Start.X.ToString(format, provider)}; {Start.Y.ToString(format, provider)}; " +
                   $"{End.X.ToString(format, provider)}; {End.Y.ToString(format, provider)}; " +
                   $"{Radius.ToString(format, provider)}";
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сравнение капсул на равенство.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Capsule2<TNumber> left, Capsule2<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение капсул на неравенство.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Capsule2<TNumber> left, Capsule2<TNumber> right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Capsule2<TNumber> left, Capsule2<TNumber> right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Capsule2<TNumber> left, Capsule2<TNumber> right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше или равно".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Capsule2<TNumber> left, Capsule2<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше или равно".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(Capsule2<TNumber> left, Capsule2<TNumber> right)
        {
            return left.CompareTo(right) >= 0;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает копию капсулы с изменённой начальной точкой оси.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Capsule2<TNumber> WithStart(in Vector2<TNumber> start) => new(start, End, Radius);

        /// <summary>
        /// Возвращает копию капсулы с изменённой конечной точкой оси.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Capsule2<TNumber> WithEnd(in Vector2<TNumber> end) => new(Start, end, Radius);

        /// <summary>
        /// Возвращает копию капсулы с изменённым радиусом.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Capsule2<TNumber> WithRadius(TNumber radius) => new(Start, End, radius);

        /// <summary>
        /// Возвращает капсулу с развёрнутой осью (от <see cref="End"/> к <see cref="Start"/>).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Capsule2<TNumber> Reversed() => new(End, Start, Radius);

        /// <summary>
        /// Возвращает капсулу, смещённую на заданный вектор.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Capsule2<TNumber> Offset(in Vector2<TNumber> offset) => new(Start + offset, End + offset, Radius);

        /// <summary>
        /// Возвращает капсулу, смещённую на заданные значения.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Capsule2<TNumber> Offset(TNumber dx, TNumber dy) => new(Start.Offset(dx, dy), End.Offset(dx, dy), Radius);

        /// <summary>
        /// Возвращает капсулу с радиусом, изменённым на заданную величину.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Capsule2<TNumber> Inflate(TNumber deltaRadius)
        {
            return new Capsule2<TNumber>(Start, End, TNumber.Max(TNumber.Zero, Radius + deltaRadius));
        }

        /// <summary>
        /// Проверка попадания точки внутрь капсулы (включая границу).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Vector2<TNumber> point)
        {
            var r = double.CreateChecked(Radius);
            return Axis.SqrDistanceToPoint(in point) <= (r * r);
        }

        /// <summary>
        /// Проверка попадания точки строго на внешний контур капсулы с заданной погрешностью.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsOnBoundary(in Vector2<TNumber> point, double epsilon = 0.001)
        {
            var dist = Axis.DistanceToPoint(in point);
            return Math.Abs(dist - double.CreateChecked(Radius)) <= epsilon;
        }

        /// <summary>
        /// Проверка полного вхождения окружности внутрь капсулы.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Circle2<TNumber> circle)
        {
            var rCapsule = double.CreateChecked(Radius);
            var rCircle = double.CreateChecked(circle.Radius);
            if (rCircle > rCapsule)
            {
                return false;
            }

            var dist = Axis.DistanceToPoint(in circle.Center);
            return dist + rCircle <= rCapsule;
        }

        /// <summary>
        /// Проверка пересечения или касания капсулы с окружностью.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Circle2<TNumber> circle)
        {
            var sumR = double.CreateChecked(Radius) + double.CreateChecked(circle.Radius);
            return Axis.SqrDistanceToPoint(in circle.Center) <= (sumR * sumR);
        }

        /// <summary>
        /// Проверка пересечения или касания капсулы с отрезком.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Segment2<TNumber> segment)
        {
            var r = double.CreateChecked(Radius);
            return SqrSegmentDistance(Axis, in segment) <= (r * r);
        }

        /// <summary>
        /// Проверка пересечения или касания двух капсул.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Capsule2<TNumber> other)
        {
            var sumR = double.CreateChecked(Radius) + double.CreateChecked(other.Radius);
            return SqrSegmentDistance(Axis, other.Axis) <= (sumR * sumR);
        }

        /// <summary>
        /// Вычисление ближайшей точки на капсуле (внутри или на границе) к заданной точке.
        /// </summary>
        public Vector2<double> ClosestPoint(in Vector2<TNumber> point)
        {
            var closestOnAxis = Axis.ClosestPoint(in point);
            var px = double.CreateChecked(point.X);
            var py = double.CreateChecked(point.Y);

            var dx = px - closestOnAxis.X;
            var dy = py - closestOnAxis.Y;
            var sqrDist = (dx * dx) + (dy * dy);
            var r = double.CreateChecked(Radius);

            if (sqrDist <= (r * r) || sqrDist <= double.Epsilon)
            {
                return new Vector2<double>(px, py);
            }

            var scale = r / Math.Sqrt(sqrDist);
            return new Vector2<double>(closestOnAxis.X + (dx * scale), closestOnAxis.Y + (dy * scale));
        }

        /// <summary>
        /// Вычисление знакового расстояния от точки до поверхности капсулы (отрицательное — внутри, положительное — снаружи).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public double SignedDistance(in Vector2<TNumber> point)
        {
            return Axis.DistanceToPoint(in point) - double.CreateChecked(Radius);
        }

        /// <summary>
        /// Аппроксимация равенства двух капсул.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Capsule2<TNumber> other, double epsilon = 0.001)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Сериализация капсулы в строку формата "StartX;StartY;EndX;EndY;Radius".
        /// </summary>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{Start.X};{Start.Y};{End.X};{End.Y};{Radius}");
        }

        /// <summary>
        /// Конвертация капсулы в другой числовой тип <typeparamref name="TTarget"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Capsule2<TTarget> ToCapsule2<TTarget>()
            where TTarget : unmanaged, INumber<TTarget>
        {
            return new Capsule2<TTarget>(
                Start.ToVector2<TTarget>(),
                End.ToVector2<TTarget>(),
                TTarget.CreateChecked(Radius));
        }
        #endregion
    }
    /**@}*/
}
