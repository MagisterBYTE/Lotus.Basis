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
    /// Структура отрезка (сегмента) в двухмерном пространстве.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип координат начальной и конечной точек отрезка.</typeparam>
    /// <remarks>
    /// Неизменяемая обобщённая реализация отрезка в двухмерном пространстве на базе Generic Math,
    /// характеризующаяся начальной (<see cref="Start"/>) и конечной (<see cref="End"/>) точками.
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Segment2<TNumber> : IEquatable<Segment2<TNumber>>, IComparable<Segment2<TNumber>>, ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Вырожденный нулевой отрезок в начале координат.
        /// </summary>
        public static readonly Segment2<TNumber> Zero = new(Vector2<TNumber>.Zero, Vector2<TNumber>.Zero);
        #endregion

        #region Static fields
        /// <summary>
        /// Текстовый формат отображения параметров отрезка.
        /// </summary>
        public static string ToStringFormat = "Start = {0:0.00}, {1:0.00}; End = {2:0.00}, {3:0.00}";

        /// <summary>
        /// Текстовый формат отображения только значений параметров отрезка.
        /// </summary>
        public static string ToStringFormatValue = "{0:0.00}; {1:0.00}; {2:0.00}; {3:0.00}";
        #endregion

        #region Static methods
        /// <summary>
        /// Создание отрезка из начальной точки, направления и длины.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Segment2<TNumber> FromRay(in Vector2<TNumber> origin, in Vector2<TNumber> direction, double length)
        {
            var dirNorm = direction.Normalized;
            var end = new Vector2<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(origin.X) + (double.CreateChecked(dirNorm.X) * length)),
                TNumber.CreateChecked(double.CreateChecked(origin.Y) + (double.CreateChecked(dirNorm.Y) * length)));
            return new Segment2<TNumber>(origin, end);
        }

        /// <summary>
        /// Создание отрезка из начальной точки, угла в радианах и длины.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Segment2<TNumber> FromAngle(in Vector2<TNumber> origin, double angleRadians, double length)
        {
            var (sin, cos) = Math.SinCos(angleRadians);
            var end = new Vector2<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(origin.X) + (cos * length)),
                TNumber.CreateChecked(double.CreateChecked(origin.Y) + (sin * length)));
            return new Segment2<TNumber>(origin, end);
        }

        /// <summary>
        /// Поиск точки пересечения двух отрезков.
        /// </summary>
        public static bool TryIntersect(in Segment2<TNumber> a, in Segment2<TNumber> b, out Vector2<double> intersection, double epsilon = 1e-9)
        {
            var rX = double.CreateChecked(a.End.X) - double.CreateChecked(a.Start.X);
            var rY = double.CreateChecked(a.End.Y) - double.CreateChecked(a.Start.Y);
            var sX = double.CreateChecked(b.End.X) - double.CreateChecked(b.Start.X);
            var sY = double.CreateChecked(b.End.Y) - double.CreateChecked(b.Start.Y);

            var denom = (rX * sY) - (rY * sX);
            if (Math.Abs(denom) <= epsilon)
            {
                intersection = Vector2<double>.Zero;
                return false;
            }

            var qpX = double.CreateChecked(b.Start.X) - double.CreateChecked(a.Start.X);
            var qpY = double.CreateChecked(b.Start.Y) - double.CreateChecked(a.Start.Y);

            var t = ((qpX * sY) - (qpY * sX)) / denom;
            var u = ((qpX * rY) - (qpY * rX)) / denom;

            if (t < -epsilon || t > 1.0 + epsilon || u < -epsilon || u > 1.0 + epsilon)
            {
                intersection = Vector2<double>.Zero;
                return false;
            }

            t = Math.Clamp(t, 0.0, 1.0);
            intersection = new Vector2<double>(
                double.CreateChecked(a.Start.X) + (rX * t),
                double.CreateChecked(a.Start.Y) + (rY * t));
            return true;
        }

        /// <summary>
        /// Линейная интерполяция двух отрезков.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Segment2<TNumber> Lerp(in Segment2<TNumber> from, in Segment2<TNumber> to, double time)
        {
            return new Segment2<TNumber>(
                Vector2<TNumber>.Lerp(in from.Start, in to.Start, time),
                Vector2<TNumber>.Lerp(in from.End, in to.End, time));
        }

        /// <summary>
        /// Аппроксимация равенства двух отрезков.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Segment2<TNumber> a, in Segment2<TNumber> b, double epsilon = 0.001)
        {
            return Vector2<TNumber>.Approximately(in a.Start, in b.Start, epsilon) &&
                   Vector2<TNumber>.Approximately(in a.End, in b.End, epsilon);
        }

        /// <summary>
        /// Десериализация отрезка из строки формата "StartX;StartY;EndX;EndY".
        /// </summary>
        public static Segment2<TNumber> DeserializeFromString(ReadOnlySpan<char> data)
        {
            if (data.IsEmpty)
            {
                return Zero;
            }

            Span<Range> ranges = stackalloc Range[5];
            var count = data.Split(ranges, ';', StringSplitOptions.TrimEntries);
            if (count != 4)
            {
                throw new FormatException($"Некорректный формат строки отрезка: '{data}'. Ожидалось 4 значения через ';'.");
            }

            var sx = TNumber.Parse(data[ranges[0]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var sy = TNumber.Parse(data[ranges[1]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var ex = TNumber.Parse(data[ranges[2]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var ey = TNumber.Parse(data[ranges[3]], NumberStyles.Any, CultureInfo.InvariantCulture);

            return new Segment2<TNumber>(new Vector2<TNumber>(sx, sy), new Vector2<TNumber>(ex, ey));
        }
        #endregion

        #region Fields
        /// <summary>
        /// Начальная точка отрезка.
        /// </summary>
        public readonly Vector2<TNumber> Start;

        /// <summary>
        /// Конечная точка отрезка.
        /// </summary>
        public readonly Vector2<TNumber> End;
        #endregion

        #region Properties
        /// <summary>
        /// Середина (центр) отрезка.
        /// </summary>
        public Vector2<TNumber> Center
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(
                (TNumber.CreateChecked(Start.X) + TNumber.CreateChecked(End.X)) * TNumber.CreateChecked(0.5),
                (TNumber.CreateChecked(Start.Y) + TNumber.CreateChecked(End.Y)) * TNumber.CreateChecked(0.5));
        }

        /// <summary>
        /// Вектор от начала к концу отрезка (End - Start).
        /// </summary>
        public Vector2<TNumber> Direction
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => End - Start;
        }

        /// <summary>
        /// Единичный вектор направления отрезка.
        /// </summary>
        public Vector2<TNumber> DirectionUnit
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => (End - Start).Normalized;
        }

        /// <summary>
        /// Нормаль к отрезку (перпендикулярный вектор против часовой стрелки).
        /// </summary>
        public Vector2<TNumber> Normal
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Direction.PerpToCCW();
        }

        /// <summary>
        /// Единичная нормаль к отрезку (против часовой стрелки).
        /// </summary>
        public Vector2<TNumber> UnitNormal
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Direction.UnitPerpToCCW();
        }

        /// <summary>
        /// Квадрат длины отрезка.
        /// </summary>
        public TNumber SqrLength
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Vector2<TNumber>.SqrDistance(in Start, in End);
        }

        /// <summary>
        /// Длина отрезка.
        /// </summary>
        public TNumber Length
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Vector2<TNumber>.Distance(in Start, in End);
        }

        /// <summary>
        /// Признак вырожденного отрезка (начало и конец совпадают).
        /// </summary>
        public bool IsDegenerate
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Start == End;
        }

        /// <summary>
        /// Угол направления отрезка в радианах относительно оси X в диапазоне [-π, π].
        /// </summary>
        public double AngleRadians
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Math.Atan2(
                double.CreateChecked(End.Y) - double.CreateChecked(Start.Y),
                double.CreateChecked(End.X) - double.CreateChecked(Start.X));
        }

        /// <summary>
        /// Угол направления отрезка в градусах относительно оси X в диапазоне [-180, 180].
        /// </summary>
        public double AngleDegrees
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => AngleRadians * (180.0 / Math.PI);
        }

        /// <summary>
        /// Ограничивающий прямоугольник (AABB) отрезка.
        /// </summary>
        public Rect2<TNumber> Bounds
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var minX = TNumber.Min(Start.X, End.X);
                var minY = TNumber.Min(Start.Y, End.Y);
                var maxX = TNumber.Max(Start.X, End.X);
                var maxY = TNumber.Max(Start.Y, End.Y);
                return new Rect2<TNumber>(minX, minY, maxX - minX, maxY - minY);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует отрезок указанными начальной и конечной точками.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2(Vector2<TNumber> start, Vector2<TNumber> end)
        {
            Start = start;
            End = end;
        }

        /// <summary>
        /// Конструктор инициализирует отрезок координатами начала и конца.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2(TNumber startX, TNumber startY, TNumber endX, TNumber endY)
        {
            Start = new Vector2<TNumber>(startX, startY);
            End = new Vector2<TNumber>(endX, endY);
        }

        /// <summary>
        /// Конструктор инициализирует отрезок копированием другого отрезка.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2(Segment2<TNumber> source)
        {
            Start = source.Start;
            End = source.End;
        }

        /// <summary>
        /// Конструктор инициализирует отрезок из луча и длины.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2(Ray2<TNumber> ray, double length)
        {
            Start = ray.Position;
            var endPoint = ray.GetPoint(length);
            End = new Vector2<TNumber>(TNumber.CreateChecked(endPoint.X), TNumber.CreateChecked(endPoint.Y));
        }

        /// <summary>
        /// Конструктор инициализирует отрезок из векторов <see cref="System.Numerics.Vector2"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2(System.Numerics.Vector2 start, System.Numerics.Vector2 end)
        {
            Start = new Vector2<TNumber>(start);
            End = new Vector2<TNumber>(end);
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конструктор инициализирует отрезок из векторов <see cref="UnityEngine.Vector2"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2(UnityEngine.Vector2 start, UnityEngine.Vector2 end)
        {
            Start = new Vector2<TNumber>(start);
            End = new Vector2<TNumber>(end);
        }

        /// <summary>
        /// Конструктор инициализирует отрезок из луча <see cref="UnityEngine.Ray2D"/> и длины.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2(UnityEngine.Ray2D ray, double length)
        {
            Start = new Vector2<TNumber>(ray.origin);
            End = new Vector2<TNumber>(
                TNumber.CreateChecked(ray.origin.x + (ray.direction.x * length)),
                TNumber.CreateChecked(ray.origin.y + (ray.direction.y * length)));
        }
#endif
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет, равен ли текущий объект другому объекту того же типа.
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Segment2<TNumber> segment && Equals(segment);
        }

        /// <summary>
        /// Проверка равенства отрезков по значению.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Segment2<TNumber> other)
        {
            return Start == other.Start && End == other.End;
        }

        /// <summary>
        /// Лексикографическое сравнение отрезков (сначала по началу, затем по концу).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Segment2<TNumber> other)
        {
            var cmpStart = Start.CompareTo(other.Start);
            return cmpStart != 0 ? cmpStart : End.CompareTo(other.End);
        }

        /// <summary>
        /// Получение хеш-кода отрезка.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return HashCode.Combine(Start, End);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormat, Start.X, Start.Y, End.X, End.Y);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        public string ToString(string? format, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.InvariantCulture;
            return $"Start = {Start.X.ToString(format, provider)}, {Start.Y.ToString(format, provider)}; End = {End.X.ToString(format, provider)}, {End.Y.ToString(format, provider)}";
        }

        /// <summary>
        /// Форматирование отрезка в буфер символов без аллокаций.
        /// </summary>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null)
        {
            var fmtProvider = provider ?? CultureInfo.InvariantCulture;
            var fmt = format.IsEmpty ? null : format.ToString();
            return destination.TryWrite(fmtProvider,
                $"Start = {Start.X.ToString(fmt, fmtProvider)}, {Start.Y.ToString(fmt, fmtProvider)}; End = {End.X.ToString(fmt, fmtProvider)}, {End.Y.ToString(fmt, fmtProvider)}",
                out charsWritten);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров.
        /// </summary>
        public string ToStringValue()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormatValue, Start.X, Start.Y, End.X, End.Y);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров с указанным форматом.
        /// </summary>
        public string ToStringValue(string format)
        {
            var provider = CultureInfo.InvariantCulture;
            return $"{Start.X.ToString(format, provider)}; {Start.Y.ToString(format, provider)}; {End.X.ToString(format, provider)}; {End.Y.ToString(format, provider)}";
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сравнение отрезков на равенство.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Segment2<TNumber> left, Segment2<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение отрезков на неравенство.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Segment2<TNumber> left, Segment2<TNumber> right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Segment2<TNumber> left, Segment2<TNumber> right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Segment2<TNumber> left, Segment2<TNumber> right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше или равно".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Segment2<TNumber> left, Segment2<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше или равно".
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(Segment2<TNumber> left, Segment2<TNumber> right)
        {
            return left.CompareTo(right) >= 0;
        }

        /// <summary>
        /// Разворот отрезка (меняет местами начало и конец).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Segment2<TNumber> operator -(Segment2<TNumber> segment)
        {
            return new Segment2<TNumber>(segment.End, segment.Start);
        }
        #endregion

        #region Operators conversion
        /// <summary>
        /// Явное преобразование отрезка в луч <see cref="Ray2{TNumber}"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Ray2<TNumber>(Segment2<TNumber> segment)
        {
            return new Ray2<TNumber>(segment.Start, segment.DirectionUnit);
        }

        /// <summary>
        /// Явное преобразование отрезка в бесконечную прямую <see cref="Line2{TNumber}"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Line2<TNumber>(Segment2<TNumber> segment)
        {
            return new Line2<TNumber>(segment.Start, segment.DirectionUnit);
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Неявное преобразование в <see cref="UnityEngine.Ray2D"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator UnityEngine.Ray2D(Segment2<TNumber> segment)
        {
            return new UnityEngine.Ray2D(segment.Start.ToUnityVector2(), segment.DirectionUnit.ToUnityVector2());
        }
#endif
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает копию отрезка с изменённой начальной точкой.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2<TNumber> WithStart(in Vector2<TNumber> start) => new(start, End);

        /// <summary>
        /// Возвращает копию отрезка с изменённой конечной точкой.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2<TNumber> WithEnd(in Vector2<TNumber> end) => new(Start, end);

        /// <summary>
        /// Возвращает развёрнутый отрезок (от <see cref="End"/> к <see cref="Start"/>).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2<TNumber> Reversed() => new(End, Start);

        /// <summary>
        /// Возвращает отрезок, смещённый на заданный вектор.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2<TNumber> Offset(in Vector2<TNumber> offset) => new(Start + offset, End + offset);

        /// <summary>
        /// Возвращает отрезок, смещённый вдоль его нормали на указанное расстояние.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2<TNumber> OffsetAlongNormal(double distance)
        {
            var normal = UnitNormal;
            var shift = new Vector2<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(normal.X) * distance),
                TNumber.CreateChecked(double.CreateChecked(normal.Y) * distance));
            return new Segment2<TNumber>(Start + shift, End + shift);
        }

        /// <summary>
        /// Получение точки на отрезке по нормализованному параметру <paramref name="t"/> (0 — начало, 1 — конец).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> GetPoint(TNumber t)
        {
            var sx = TNumber.CreateChecked(Start.X);
            var sy = TNumber.CreateChecked(Start.Y);
            var ex = TNumber.CreateChecked(End.X);
            var ey = TNumber.CreateChecked(End.Y);

            return new Vector2<TNumber>(sx + ((ex - sx) * t), sy + ((ey - sy) * t));
        }

        /// <summary>
        /// Получение точки на отрезке на заданном расстоянии от <see cref="Start"/> вдоль направления к <see cref="End"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> GetPointAtDistance(TNumber distance)
        {
            var len = Length;
            if (len <= TNumber.CreateChecked(XMathConstants<TNumber>.ZeroTolerance))
            {
                return new Vector2<TNumber>(TNumber.CreateChecked(Start.X), TNumber.CreateChecked(Start.Y));
            }

            return GetPoint(distance / len);
        }

        /// <summary>
        /// Вычисление нормализованного параметра проекции точки на отрезок, ограниченного диапазоном [0, 1].
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber ProjectParameter(in Vector2<TNumber> point)
        {
            var sqrLen = SqrLength;
            if (sqrLen <= TNumber.CreateChecked(XMathConstants<TNumber>.ZeroToleranceSqr))
            {
                return TNumber.Zero;
            }

            var dx = TNumber.CreateChecked(End.X) - TNumber.CreateChecked(Start.X);
            var dy = TNumber.CreateChecked(End.Y) - TNumber.CreateChecked(Start.Y);
            var px = TNumber.CreateChecked(point.X) - TNumber.CreateChecked(Start.X);
            var py = TNumber.CreateChecked(point.Y) - TNumber.CreateChecked(Start.Y);

            var t = double.CreateChecked(((px * dx) + (py * dy)) / sqrLen);
            return TNumber.CreateChecked(Math.Clamp(t, 0.0, 1.0));
        }

        /// <summary>
        /// Вычисление ближайшей точки на отрезке к заданной точке.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> ClosestPoint(in Vector2<TNumber> point)
        {
            var t = ProjectParameter(in point);
            return GetPoint(t);
        }

        /// <summary>
        /// Вычисление квадрата кратчайшего расстояния от точки до отрезка.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber SqrDistanceToPoint(in Vector2<TNumber> point)
        {
            var closest = ClosestPoint(in point);
            var target = new Vector2<TNumber>(TNumber.CreateChecked(point.X), TNumber.CreateChecked(point.Y));
            return Vector2<TNumber>.SqrDistance(in closest, in target);
        }

        /// <summary>
        /// Вычисление кратчайшего расстояния от точки до отрезка.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber DistanceToPoint(in Vector2<TNumber> point)
        {
            return Math.Sqrt(SqrDistanceToPoint(in point));
        }

        /// <summary>
        /// Проверка попадания точки на отрезок с заданной погрешностью.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Vector2<TNumber> point, double epsilon = 0.001)
        {
            return SqrDistanceToPoint(in point) <= TNumber.CreateChecked((epsilon * epsilon));
        }

        /// <summary>
        /// Проверка пересечения с другим отрезком.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Segment2<TNumber> other)
        {
            return TryIntersect(in this, in other, out _);
        }

        /// <summary>
        /// Проверка пересечения отрезка с окружностью (кругом).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Circle2<TNumber> circle)
        {
            var r = double.CreateChecked(circle.Radius);
            return SqrDistanceToPoint(in circle.Center) <= TNumber.CreateChecked(r * r);
        }

        /// <summary>
        /// Проверка пересечения отрезка с прямоугольником (включая полное нахождение внутри).
        /// </summary>
        public bool IntersectsWith(in Rect2<TNumber> rect)
        {
            if (rect.Contains(in Start) || rect.Contains(in End))
            {
                return true;
            }

            var top = new Segment2<TNumber>(rect.PointTopLeft, rect.PointTopRight);
            var bottom = new Segment2<TNumber>(rect.PointBottomLeft, rect.PointBottomRight);
            var left = new Segment2<TNumber>(rect.PointTopLeft, rect.PointBottomLeft);
            var right = new Segment2<TNumber>(rect.PointTopRight, rect.PointBottomRight);

            return IntersectsWith(in top) || IntersectsWith(in bottom) ||
                   IntersectsWith(in left) || IntersectsWith(in right);
        }

        /// <summary>
        /// Деление отрезка на два подотрезка по нормализованному параметру <paramref name="t"/> в диапазоне [0, 1].
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public (Segment2<TNumber> First, Segment2<TNumber> Second) Split(double t = 0.5)
        {
            var clamp = TNumber.CreateChecked(Math.Clamp(t, 0.0, 1.0));
            var mid = GetPoint(clamp);
            var midT = new Vector2<TNumber>(TNumber.CreateChecked(mid.X), TNumber.CreateChecked(mid.Y));
            return (new Segment2<TNumber>(Start, midT), new Segment2<TNumber>(midT, End));
        }

        /// <summary>
        /// Трансформация отрезка матрицей <see cref="Matrix3x2{TNumber}"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2<TNumber> Transform(in Matrix3x2<TNumber> matrix)
        {
            return new Segment2<TNumber>(Start.TransformAsPoint(in matrix), End.TransformAsPoint(in matrix));
        }

        /// <summary>
        /// Преобразование отрезка в луч <see cref="Ray2{TNumber}"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray2<TNumber> ToRay2()
        {
            return new Ray2<TNumber>(Start, DirectionUnit);
        }

        /// <summary>
        /// Преобразование отрезка в бесконечную прямую <see cref="Line2{TNumber}"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2<TNumber> ToLine2()
        {
            return new Line2<TNumber>(Start, DirectionUnit);
        }

        /// <summary>
        /// Аппроксимация равенства двух отрезков.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Segment2<TNumber> other, double epsilon = 0.001)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Сериализация отрезка в строку формата "StartX;StartY;EndX;EndY".
        /// </summary>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{Start.X};{Start.Y};{End.X};{End.Y}");
        }

        /// <summary>
        /// Конвертация отрезка в другой числовой тип <typeparamref name="TTarget"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2<TTarget> ToSegment2<TTarget>()
            where TTarget : unmanaged, INumber<TTarget>
        {
            return new Segment2<TTarget>(Start.ToVector2<TTarget>(), End.ToVector2<TTarget>());
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Преобразование в луч <see cref="UnityEngine.Ray2D"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UnityEngine.Ray2D ToUnityRay2D()
        {
            return new UnityEngine.Ray2D(Start.ToUnityVector2(), DirectionUnit.ToUnityVector2());
        }
#endif
        #endregion
    }
    /**@}*/
}