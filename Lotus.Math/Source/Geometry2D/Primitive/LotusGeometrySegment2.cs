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
        /// <param name="origin">Начальная точка отрезка.</param>
        /// <param name="direction">Вектор направления отрезка.</param>
        /// <param name="length">Длина отрезка.</param>
        /// <returns>Сформированный отрезок.</returns>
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
        /// <param name="origin">Начальная точка отрезка.</param>
        /// <param name="angleRadians">Угол в радианах.</param>
        /// <param name="length">Длина отрезка.</param>
        /// <returns>Сформированный отрезок.</returns>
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
        /// Линейная интерполяция двух отрезков.
        /// </summary>
        /// <param name="from">Исходный отрезок.</param>
        /// <param name="to">Целевой отрезок.</param>
        /// <param name="time">Время интерполяции (0..1).</param>
        /// <returns>Интерполированный отрезок.</returns>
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
        /// <param name="a">Первый отрезок для проверки.</param>
        /// <param name="b">Второй отрезок для проверки.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак аппроксимации двух отрезков с заданной погрешностью.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Segment2<TNumber> a, in Segment2<TNumber> b, double epsilon = 0.001)
        {
            return Vector2<TNumber>.Approximately(in a.Start, in b.Start, epsilon) &&
                   Vector2<TNumber>.Approximately(in a.End, in b.End, epsilon);
        }

        /// <summary>
        /// Десериализация отрезка из строки формата "StartX;StartY;EndX;EndY".
        /// </summary>
        /// <param name="data">Строка для десериализации.</param>
        /// <returns>Десериализованный отрезок.</returns>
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

        #region Static methods: Closest, Distance and Intersect
        /// <summary>
        /// Поиск точки пересечения двух отрезков.
        /// </summary>
        /// <param name="a">Первый отрезок.</param>
        /// <param name="b">Второй отрезок.</param>
        /// <param name="intersection">Точка пересечения.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак пересечения двух отрезков.</returns>
        public static bool TryIntersect(in Segment2<TNumber> a, in Segment2<TNumber> b, out Vector2<TNumber> intersection, double epsilon = 1e-9)
        {
            var rX = double.CreateChecked(a.End.X) - double.CreateChecked(a.Start.X);
            var rY = double.CreateChecked(a.End.Y) - double.CreateChecked(a.Start.Y);
            var sX = double.CreateChecked(b.End.X) - double.CreateChecked(b.Start.X);
            var sY = double.CreateChecked(b.End.Y) - double.CreateChecked(b.Start.Y);

            var denom = (rX * sY) - (rY * sX);
            if (Math.Abs(denom) <= epsilon)
            {
                intersection = Vector2<TNumber>.Zero;
                return false;
            }

            var qpX = double.CreateChecked(b.Start.X) - double.CreateChecked(a.Start.X);
            var qpY = double.CreateChecked(b.Start.Y) - double.CreateChecked(a.Start.Y);

            var t = ((qpX * sY) - (qpY * sX)) / denom;
            var u = ((qpX * rY) - (qpY * rX)) / denom;

            if (t < -epsilon || t > 1.0 + epsilon || u < -epsilon || u > 1.0 + epsilon)
            {
                intersection = Vector2<TNumber>.Zero;
                return false;
            }

            t = Math.Clamp(t, 0.0, 1.0);
            intersection = new Vector2<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(a.Start.X) + (rX * t)),
                TNumber.CreateChecked(double.CreateChecked(a.Start.Y) + (rY * t)));
            return true;
        }

        /// <summary>
        /// Проверка пересечения двух отрезков с возвратом полной информации (точка или перекрывающийся отрезок).
        /// </summary>
        /// <param name="segment1">Первый отрезок.</param>
        /// <param name="segment2">Второй отрезок.</param>
        /// <param name="hit">Полная информация о пересечении.</param>
        /// <returns>Признак пересечения двух отрезков.</returns>
        public static bool TryIntersect(in Segment2<TNumber> segment1, in Segment2<TNumber> segment2,
            out TIntersectHit2D<TNumber> hit)
        {
            if (TryIntersect(in segment1, in segment2, out Vector2<TNumber> point))
            {
                hit = TIntersectHit2D<TNumber>.Point(in point);
                return true;
            }
            var dir1 = segment1.Direction;
            var dir2 = segment2.Direction;
            var denom = Vector2<TNumber>.DotPerp(in dir1, in dir2);
            var diff = segment1.Start - segment2.Start;
            if (Math.Abs(denom) <= XMathConstants<TNumber>.ZeroTolerance &&
            Math.Abs(Vector2<TNumber>.DotPerp(in dir1, in diff)) <= XMathConstants<TNumber>.Epsilon &&
            !segment1.IsDegenerate && !segment2.IsDegenerate)
            {
                var dir1Unit = dir1.Normalized;
                var len1 = double.CreateChecked(segment1.Length);
                var t2Start = double.CreateChecked(Vector2<TNumber>.Dot(in dir1Unit, segment2.Start - segment1.Start));
                var t2End = double.CreateChecked(Vector2<TNumber>.Dot(in dir1Unit, segment2.End - segment1.Start));
                var min2 = Math.Min(t2Start, t2End);
                var max2 = Math.Max(t2Start, t2End);
                var overlapStart = Math.Max(0.0, min2);
                var overlapEnd = Math.Min(len1, max2);
                if (overlapEnd - overlapStart > XMathConstants<TNumber>.Epsilon)
                {
                    var p1 = segment1.Start + (dir1Unit * overlapStart);
                    var p2 = segment1.Start + (dir1Unit * overlapEnd);
                    hit = TIntersectHit2D<TNumber>.Segment(in p1, in p2);
                    return true;
                }
                if (Math.Abs(overlapEnd - overlapStart) <= XMathConstants<TNumber>.Epsilon && overlapStart >= -XMathConstants<TNumber>.Epsilon && overlapStart <= len1 + XMathConstants<TNumber>.Epsilon)
                {
                    hit = TIntersectHit2D<TNumber>.Point(segment1.Start + (dir1Unit * overlapStart));
                    return true;
                }
            }
            hit = TIntersectHit2D<TNumber>.None();
            return false;
        }

        /// <summary>
        /// Проверка пересечения отрезка и окружности с возвратом точек пересечения.
        /// </summary>
        /// <param name="segment">Отрезок.</param>
        /// <param name="circle">Окружность.</param>
        /// <param name="hit">Полная информация о пересечении.</param>
        /// <returns>Признак пересечения отрезка и окружности.</returns>
        public static bool TryIntersect(in Segment2<TNumber> segment, in Circle2<TNumber> circle,
            out TIntersectHit2D<TNumber> hit)
        {
            var segLen = double.CreateChecked(segment.Length);
            if (segLen <= XMathConstants<TNumber>.ZeroTolerance)
            {
                if (circle.IsOnCircumference(in segment.Start))
                {
                    hit = TIntersectHit2D<TNumber>.Point(in segment.Start);
                    return true;
                }
                hit = TIntersectHit2D<TNumber>.None();
                return circle.Contains(in segment.Start);
            }
            var ray = segment.ToRay2();
            if (!Ray2<TNumber>.TryIntersect(in ray, in circle, out TIntersectHit2D<TNumber> rayHit))
            {
                hit = TIntersectHit2D<TNumber>.None();
                return false;
            }
            if (rayHit.IntersectType == TIntersectType2D.Point)
            {
                if (double.CreateChecked(rayHit.Distance1) <= segLen + XMathConstants<TNumber>.Epsilon)
                {
                    hit = TIntersectHit2D<TNumber>.Point(in rayHit.Point1, rayHit.Distance1);
                    return true;
                }
                hit = TIntersectHit2D<TNumber>.None();
                return false;
            }
            var in1 = double.CreateChecked(rayHit.Distance1) >= -XMathConstants<TNumber>.Epsilon && double.CreateChecked(rayHit.Distance1) <= segLen + XMathConstants<TNumber>.Epsilon;
            var in2 = double.CreateChecked(rayHit.Distance2) >= -XMathConstants<TNumber>.Epsilon && double.CreateChecked(rayHit.Distance2) <= segLen + XMathConstants<TNumber>.Epsilon;
            if (in1 && in2)
            {
                hit = rayHit;
                return true;
            }
            if (in1)
            {
                hit = TIntersectHit2D<TNumber>.Point(in rayHit.Point1, rayHit.Distance1);
                return true;
            }
            if (in2)
            {
                hit = TIntersectHit2D<TNumber>.Point(in rayHit.Point2, rayHit.Distance2);
                return true;
            }
            hit = TIntersectHit2D<TNumber>.None();
            return double.CreateChecked(rayHit.Distance1) < 0.0 && double.CreateChecked(rayHit.Distance2) > segLen;
        }

        /// <summary>
        /// Поиск ближайших точек между двумя отрезками.
        /// </summary>
        /// <param name="segment1">Первый отрезок.</param>
        /// <param name="segment2">Второй отрезок.</param>
        /// <param name="segment1Point">Первая ближайшая точка.</param>
        /// <param name="segment2Point">Вторая ближайшая точка.</param>
        public static void ClosestPoints(in Segment2<TNumber> segment1, in Segment2<TNumber> segment2,
            out Vector2<TNumber> segment1Point, out Vector2<TNumber> segment2Point)
        {
            if (TryIntersect(in segment1, in segment2, out Vector2<TNumber> intersection))
            {
                segment1Point = intersection;
                segment2Point = intersection;
                return;
            }
            var c1On2 = segment2.ClosestPoint(in segment1.Start);
            var bestSqrDist = Vector2<TNumber>.SqrDistance(in segment1.Start, in c1On2);
            segment1Point = segment1.Start;
            segment2Point = c1On2;
            var c2On2 = segment2.ClosestPoint(in segment1.End);
            var d2 = Vector2<TNumber>.SqrDistance(in segment1.End, in c2On2);
            if (d2 < bestSqrDist)
            {
                bestSqrDist = d2;
                segment1Point = segment1.End;
                segment2Point = c2On2;
            }
            var c3On1 = segment1.ClosestPoint(in segment2.Start);
            var d3 = Vector2<TNumber>.SqrDistance(in c3On1, in segment2.Start);
            if (d3 < bestSqrDist)
            {
                bestSqrDist = d3;
                segment1Point = c3On1;
                segment2Point = segment2.Start;
            }
            var c4On1 = segment1.ClosestPoint(in segment2.End);
            var d4 = Vector2<TNumber>.SqrDistance(in c4On1, in segment2.End);
            if (d4 < bestSqrDist)
            {
                segment1Point = c4On1;
                segment2Point = segment2.End;
            }
        }

        /// <summary>
        /// Поиск ближайших точек между отрезком и окружностью.
        /// </summary>
        /// <param name="segment">Отрезок.</param>
        /// <param name="circle">Окружность.</param>
        /// <param name="segmentPoint">Первая ближайшая точка.</param>
        /// <param name="circlePoint">Вторая ближайшая точка.</param>
        public static void ClosestPoints(in Segment2<TNumber> segment, in Circle2<TNumber> circle,
            out Vector2<TNumber> segmentPoint, out Vector2<TNumber> circlePoint)
        {
            var closestOnSeg = segment.ClosestPoint(in circle.Center);
            var dist = double.CreateChecked(Vector2<TNumber>.Distance(in closestOnSeg, in circle.Center));
            var radius = double.CreateChecked(circle.Radius);
            if (dist <= radius + XMathConstants<TNumber>.Epsilon)
            {
                var startDist = double.CreateChecked(Vector2<TNumber>.Distance(in segment.Start, in circle.Center));
                var endDist = double.CreateChecked(Vector2<TNumber>.Distance(in segment.End, in circle.Center));
                if (startDist < radius - XMathConstants<TNumber>.Epsilon && endDist < radius - XMathConstants<TNumber>.Epsilon)
                {
                    segmentPoint = startDist >= endDist ? segment.Start : segment.End;
                    circlePoint = circle.ClosestPoint(in segmentPoint);
                    return;
                }
                var segLen = double.CreateChecked(segment.Length);
                if (segLen > XMathConstants<TNumber>.ZeroTolerance)
                {
                    var ray = segment.ToRay2();
                    if (Ray2<TNumber>.TryIntersect(in ray, in circle, out Vector2<TNumber> hit))
                    {
                        if (double.CreateChecked(Vector2<TNumber>.Distance(in segment.Start, in hit)) <= segLen + XMathConstants<TNumber>.Epsilon)
                        {
                            segmentPoint = hit;
                            circlePoint = hit;
                            return;
                        }
                    }
                }
                segmentPoint = closestOnSeg;
                circlePoint = closestOnSeg;
                return;
            }
            segmentPoint = closestOnSeg;
            circlePoint = circle.ClosestPoint(in closestOnSeg);
        }

        /// <summary>
        /// Вычисление квадрата кратчайшего расстояния между двумя отрезками.
        /// </summary>
        /// <param name="seg1">Первый отрезок.</param>
        /// <param name="seg2">Второй отрезок.</param>
        /// <returns>Квадрат кратчайшего расстояния между двумя отрезками.</returns>
        public static TNumber SqrDistance(in Segment2<TNumber> seg1, in Segment2<TNumber> seg2)
        {
            if (TryIntersect(in seg1, in seg2, out _))
            {
                return TNumber.Zero;
            }

            var d1 = double.CreateChecked(seg1.SqrDistanceToPoint(in seg2.Start));
            var d2 = double.CreateChecked(seg1.SqrDistanceToPoint(in seg2.End));
            var d3 = double.CreateChecked(seg2.SqrDistanceToPoint(in seg1.Start));
            var d4 = double.CreateChecked(seg2.SqrDistanceToPoint(in seg1.End));

            return TNumber.CreateChecked(Math.Min(Math.Min(d1, d2), Math.Min(d3, d4)));
        }

        /// <summary>
        /// Вычисление минимального расстояния между двумя отрезками.
        /// </summary>
        /// <param name="segment1">Первый отрезок.</param>
        /// <param name="segment2">Второй отрезок.</param>
        /// <returns>Минимальное расстояние между двумя отрезками.</returns>
        public static double Distance(in Segment2<TNumber> segment1, in Segment2<TNumber> segment2)
        {
            ClosestPoints(in segment1, in segment2, out var point1, out var point2);
            return double.CreateChecked(Vector2<TNumber>.Distance(in point1, in point2));
        }

        /// <summary>
        /// Вычисление минимального расстояния между отрезком и окружностью (0, если пересекаются).
        /// </summary>
        /// <param name="segment">Отрезок.</param>
        /// <param name="circle">Окружность.</param>
        /// <returns>Минимальное расстояние между отрезком и окружностью.</returns>
        public static TNumber Distance(in Segment2<TNumber> segment, in Circle2<TNumber> circle)
        {
            var dist = double.CreateChecked(segment.DistanceToPoint(in circle.Center)) - double.CreateChecked(circle.Radius);
            return TNumber.CreateChecked(dist <= 0.0 ? 0.0 : dist);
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
        public Bounds2<TNumber> Bounds
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                var minX = TNumber.Min(Start.X, End.X);
                var minY = TNumber.Min(Start.Y, End.Y);
                var maxX = TNumber.Max(Start.X, End.X);
                var maxY = TNumber.Max(Start.Y, End.Y);
                return new Bounds2<TNumber>(minX, minY, maxX, maxY);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует отрезок указанными начальной и конечной точками.
        /// </summary>
        /// <param name="start">Начальная точка отрезка.</param>
        /// <param name="end">Конечная точка отрезка.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2(Vector2<TNumber> start, Vector2<TNumber> end)
        {
            Start = start;
            End = end;
        }

        /// <summary>
        /// Конструктор инициализирует отрезок координатами начала и конца.
        /// </summary>
        /// <param name="startX">Координата X начальной точки отрезка.</param>
        /// <param name="startY">Координата Y начальной точки отрезка.</param>
        /// <param name="endX">Координата X конечной точки отрезка.</param>
        /// <param name="endY">Координата Y конечной точки отрезка.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2(TNumber startX, TNumber startY, TNumber endX, TNumber endY)
        {
            Start = new Vector2<TNumber>(startX, startY);
            End = new Vector2<TNumber>(endX, endY);
        }

        /// <summary>
        /// Конструктор инициализирует отрезок копированием другого отрезка.
        /// </summary>
        /// <param name="source">Исходный отрезок для копирования.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2(Segment2<TNumber> source)
        {
            Start = source.Start;
            End = source.End;
        }

        /// <summary>
        /// Конструктор инициализирует отрезок из луча и длины.
        /// </summary>
        /// <param name="ray">Луч для инициализации отрезка.</param>
        /// <param name="length">Длина отрезка.</param>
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
        /// <param name="start">Начальная точка отрезка.</param>
        /// <param name="end">Конечная точка отрезка.</param>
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
        /// <param name="start">Начальная точка отрезка.</param>
        /// <param name="end">Конечная точка отрезка.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2(UnityEngine.Vector2 start, UnityEngine.Vector2 end)
        {
            Start = new Vector2<TNumber>(start);
            End = new Vector2<TNumber>(end);
        }

        /// <summary>
        /// Конструктор инициализирует отрезок из луча <see cref="UnityEngine.Ray2D"/> и длины.
        /// </summary>
        /// <param name="ray">Луч для инициализации отрезка.</param>
        /// <param name="length">Длина отрезка.</param>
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
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>Признак равенства текущего объекта и другого объекта того же типа.</returns>
        public override bool Equals(object? obj)
        {
            return obj is Segment2<TNumber> segment && Equals(segment);
        }

        /// <summary>
        /// Проверка равенства отрезков по значению.
        /// </summary>
        /// <param name="other">Другой отрезок для сравнения.</param>
        /// <returns>Признак равенства текущего отрезка и другого отрезка.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Segment2<TNumber> other)
        {
            return Start == other.Start && End == other.End;
        }

        /// <summary>
        /// Лексикографическое сравнение отрезков (сначала по началу, затем по концу).
        /// </summary>
        /// <param name="other">Другой отрезок для сравнения.</param>
        /// <returns>Результат сравнения отрезков.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Segment2<TNumber> other)
        {
            var cmpStart = Start.CompareTo(other.Start);
            return cmpStart != 0 ? cmpStart : End.CompareTo(other.End);
        }

        /// <summary>
        /// Получение хеш-кода отрезка.
        /// </summary>
        /// <returns>Хеш-код отрезка.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return HashCode.Combine(Start, End);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Строковое представление отрезка.</returns>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormat, Start.X, Start.Y, End.X, End.Y);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <param name="formatProvider">Поставщик формата.</param>
        /// <returns>Строковое представление отрезка с указанным форматом компонент.</returns>
        public string ToString(string? format, IFormatProvider? formatProvider = null)
        {
            var provider = formatProvider ?? CultureInfo.InvariantCulture;
            return $"Start = {Start.X.ToString(format, provider)}, {Start.Y.ToString(format, provider)}; End = {End.X.ToString(format, provider)}, {End.Y.ToString(format, provider)}";
        }

        /// <summary>
        /// Форматирование отрезка в буфер символов без аллокаций.
        /// </summary>
        /// <param name="destination">Буфер для результата.</param>
        /// <param name="charsWritten">Количество записанных символов.</param>
        /// <param name="format">Формат компонент.</param>
        /// <param name="provider">Поставщик формата.</param>
        /// <returns>Признак успешности форматирования.</returns>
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
        /// <returns>Строковое представление отрезка только значений параметров.</returns>
        public string ToStringValue()
        {
            return string.Format(CultureInfo.InvariantCulture, ToStringFormatValue, Start.X, Start.Y, End.X, End.Y);
        }

        /// <summary>
        /// Преобразование к текстовому представлению только значений параметров с указанным форматом.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <returns>Строковое представление отрезка только значений параметров с указанным форматом.</returns>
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
        /// <param name="left">Левый отрезок для сравнения.</param>
        /// <param name="right">Правый отрезок для сравнения.</param>
        /// <returns>Признак равенства левого и правого отрезков.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Segment2<TNumber> left, Segment2<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение отрезков на неравенство.
        /// </summary>
        /// <param name="left">Левый отрезок для сравнения.</param>
        /// <param name="right">Правый отрезок для сравнения.</param>
        /// <returns>Признак неравенства левого и правого отрезков.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Segment2<TNumber> left, Segment2<TNumber> right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше".
        /// </summary>
        /// <param name="left">Левый отрезок для сравнения.</param>
        /// <param name="right">Правый отрезок для сравнения.</param>
        /// <returns>Признак меньшести левого отрезка правого отрезка.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Segment2<TNumber> left, Segment2<TNumber> right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше".
        /// </summary>
        /// <param name="left">Левый отрезок для сравнения.</param>
        /// <param name="right">Правый отрезок для сравнения.</param>
        /// <returns>Признак большести левого отрезка правого отрезка.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Segment2<TNumber> left, Segment2<TNumber> right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "меньше или равно".
        /// </summary>
        /// <param name="left">Левый отрезок для сравнения.</param>
        /// <param name="right">Правый отрезок для сравнения.</param>
        /// <returns>Признак меньшести или равенства левого отрезка правому отрезку.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Segment2<TNumber> left, Segment2<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Лексикографическое сравнение "больше или равно".
        /// </summary>
        /// <param name="left">Левый отрезок для сравнения.</param>
        /// <param name="right">Правый отрезок для сравнения.</param>
        /// <returns>Признак большести или равенства левого отрезка правому отрезку.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(Segment2<TNumber> left, Segment2<TNumber> right)
        {
            return left.CompareTo(right) >= 0;
        }

        /// <summary>
        /// Разворот отрезка (меняет местами начало и конец).
        /// </summary>
        /// <param name="segment">Отрезок для разворота.</param>
        /// <returns>Развёрнутый отрезок.</returns>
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
        /// <param name="segment">Отрезок для преобразования в луч.</param>
        /// <returns>Луч, соответствующий отрезку.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Ray2<TNumber>(Segment2<TNumber> segment)
        {
            return new Ray2<TNumber>(segment.Start, segment.DirectionUnit);
        }

        /// <summary>
        /// Явное преобразование отрезка в бесконечную прямую <see cref="Line2{TNumber}"/>.
        /// </summary>
        /// <param name="segment">Отрезок для преобразования в бесконечную прямую.</param>
        /// <returns>Бесконечная прямая, соответствующая отрезку.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Line2<TNumber>(Segment2<TNumber> segment)
        {
            return new Line2<TNumber>(segment.Start, segment.DirectionUnit);
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Неявное преобразование в <see cref="UnityEngine.Ray2D"/>.
        /// </summary>
        /// <param name="segment">Отрезок для преобразования в луч.</param>
        /// <returns>Луч, соответствующий отрезку.</returns>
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
        /// <param name="start">Новая начальная точка отрезка.</param>
        /// <returns>Копию отрезка с изменённой начальной точкой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2<TNumber> WithStart(in Vector2<TNumber> start) => new(start, End);

        /// <summary>
        /// Возвращает копию отрезка с изменённой конечной точкой.
        /// </summary>
        /// <param name="end">Новая конечная точка отрезка.</param>
        /// <returns>Копию отрезка с изменённой конечной точкой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2<TNumber> WithEnd(in Vector2<TNumber> end) => new(Start, end);

        /// <summary>
        /// Возвращает развёрнутый отрезок (от <see cref="End"/> к <see cref="Start"/>).
        /// </summary>
        /// <returns>Развёрнутый отрезок.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2<TNumber> Reversed() => new(End, Start);

        /// <summary>
        /// Возвращает отрезок, смещённый на заданный вектор.
        /// </summary>
        /// <param name="offset">Вектор смещения.</param>
        /// <returns>Отрезок, смещённый на заданный вектор.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2<TNumber> Offset(in Vector2<TNumber> offset) => new(Start + offset, End + offset);

        /// <summary>
        /// Возвращает отрезок, смещённый вдоль его нормали на указанное расстояние.
        /// </summary>
        /// <param name="distance">Расстояние смещения вдоль нормали.</param>
        /// <returns>Отрезок, смещённый вдоль его нормали на указанное расстояние.</returns>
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
        /// <param name="t">Нормализованный параметр (0 — начало, 1 — конец).</param>
        /// <returns>Точка на отрезке по нормализованному параметру.</returns>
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
        /// Получение точки на отрезке по нормализованному параметру <paramref name="t"/> (0 — начало, 1 — конец).
        /// </summary>
        /// <param name="t">Нормализованный параметр (0 — начало, 1 — конец).</param>
        /// <returns>Точка на отрезке по нормализованному параметру.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> GetPoint(double t)
        {
            return GetPoint(TNumber.CreateChecked(t));
        }

        /// <summary>
        /// Получение точки на отрезке на заданном расстоянии от <see cref="Start"/> вдоль направления к <see cref="End"/>.
        /// </summary>
        /// <param name="distance">Расстояние от начала отрезка вдоль направления к концу отрезка.</param>
        /// <returns>Точка на отрезке на заданном расстоянии от <see cref="Start"/> вдоль направления к <see cref="End"/>.</returns>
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
        /// <param name="point">Точка для вычисления параметра проекции на отрезок.</param>
        /// <returns>Нормализованный параметр проекции точки на отрезок, ограниченного диапазоном [0, 1].</returns>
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
        /// Деление отрезка на два подотрезка по нормализованному параметру <paramref name="t"/> в диапазоне [0, 1].
        /// </summary>
        /// <param name="t">Нормализованный параметр (0 — начало, 1 — конец).</param>
        /// <returns>Пара подотрезков, полученных в результате деления отрезка.</returns>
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
        /// <param name="matrix">Матрица трансформации.</param>
        /// <returns>Трансформированный отрезок.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2<TNumber> Transform(in Matrix3x2<TNumber> matrix)
        {
            return new Segment2<TNumber>(Start.TransformAsPoint(in matrix), End.TransformAsPoint(in matrix));
        }

        /// <summary>
        /// Аппроксимация равенства двух отрезков.
        /// </summary>
        /// <param name="other">Другой отрезок для проверки.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак аппроксимации двух отрезков с заданной погрешностью.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Segment2<TNumber> other, double epsilon = 0.001)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Сериализация отрезка в строку формата "StartX;StartY;EndX;EndY".
        /// </summary>
        /// <returns>Строковое представление отрезка в формате "StartX;StartY;EndX;EndY".</returns>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture, $"{Start.X};{Start.Y};{End.X};{End.Y}");
        }
        #endregion

        #region Closest, Distance and Intersect methods
        /// <summary>
        /// Вычисление ближайшей точки на отрезке к заданной точке.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Ближайшая точка на отрезке к заданной точке.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2<TNumber> ClosestPoint(in Vector2<TNumber> point)
        {
            var t = ProjectParameter(in point);
            return GetPoint(t);
        }

        /// <summary>
        /// Вычисление квадрата кратчайшего расстояния от точки до отрезка.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Квадрат кратчайшего расстояния от точки до отрезка.</returns>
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
        /// <param name="point">Точка.</param>
        /// <returns>Кратчайшее расстояние от точки до отрезка.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber DistanceToPoint(in Vector2<TNumber> point)
        {
            return TNumber.CreateChecked(Math.Sqrt(double.CreateChecked(SqrDistanceToPoint(in point))));
        }

        /// <summary>
        /// Проверка попадания точки на отрезок с заданной погрешностью.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак попадания точки на отрезок с заданной погрешностью.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Vector2<TNumber> point, double epsilon = 0.001)
        {
            return SqrDistanceToPoint(in point) <= TNumber.CreateChecked(epsilon * epsilon);
        }

        /// <summary>
        /// Проверка пересечения с другим отрезком.
        /// </summary>
        /// <param name="other">Другой отрезок.</param>
        /// <returns>Признак пересечения с другим отрезком.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Segment2<TNumber> other)
        {
            return TryIntersect(in this, in other, out _);
        }

        /// <summary>
        /// Проверка пересечения отрезка с окружностью (кругом).
        /// </summary>
        /// <param name="circle">Окружность.</param>
        /// <returns>Признак пересечения с окружностью.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Circle2<TNumber> circle)
        {
            var r = double.CreateChecked(circle.Radius);
            return SqrDistanceToPoint(in circle.Center) <= TNumber.CreateChecked(r * r);
        }

        /// <summary>
        /// Проверка пересечения отрезка с прямоугольником (включая полное нахождение внутри).
        /// </summary>
        /// <param name="rect">Прямоугольник.</param>
        /// <returns>Признак пересечения с прямоугольником.</returns>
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
        /// Поиск ближайших точек между этим отрезком и другим отрезком.
        /// </summary>
        /// <param name="other">Другой отрезок.</param>
        /// <param name="thisPoint">Первая ближайшая точка.</param>
        /// <param name="otherPoint">Вторая ближайшая точка.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ClosestPoints(in Segment2<TNumber> other, out Vector2<TNumber> thisPoint, out Vector2<TNumber> otherPoint)
            => ClosestPoints(in this, in other, out thisPoint, out otherPoint);

        /// <summary>
        /// Поиск ближайших точек между этим отрезком и окружностью.
        /// </summary>
        /// <param name="circle">Окружность.</param>
        /// <param name="segmentPoint">Первая ближайшая точка.</param>
        /// <param name="circlePoint">Вторая ближайшая точка.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ClosestPoints(in Circle2<TNumber> circle, out Vector2<TNumber> segmentPoint, out Vector2<TNumber> circlePoint)
            => ClosestPoints(in this, in circle, out segmentPoint, out circlePoint);

        /// <summary>
        /// Вычисление минимального расстояния между этим отрезком и другим отрезком.
        /// </summary>
        /// <param name="other">Другой отрезок.</param>
        /// <returns>Минимальное расстояние между этим отрезком и другим отрезком.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public double Distance(in Segment2<TNumber> other) => Distance(in this, in other);

        /// <summary>
        /// Вычисление минимального расстояния между этим отрезком и окружностью.
        /// </summary>
        /// <param name="circle">Окружность.</param>
        /// <returns>Минимальное расстояние между этим отрезком и окружностью.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber Distance(in Circle2<TNumber> circle) => Distance(in this, in circle);

        /// <summary>
        /// Проверка пересечения этого отрезка с другим отрезком.
        /// </summary>
        /// <param name="other">Другой отрезок.</param>
        /// <param name="intersection">Точка пересечения.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак пересечения с другим отрезком.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersect(in Segment2<TNumber> other, out Vector2<TNumber> intersection, double epsilon = 1e-9)
            => TryIntersect(in this, in other, out intersection, epsilon);

        /// <summary>
        /// Проверка пересечения этого отрезка с другим отрезком с возвратом полной информации.
        /// </summary>
        /// <param name="other">Другой отрезок.</param>
        /// <param name="hit">Полная информация о пересечении.</param>
        /// <returns>Признак пересечения с другим отрезком.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersect(in Segment2<TNumber> other, out TIntersectHit2D<TNumber> hit)
            => TryIntersect(in this, in other, out hit);

        /// <summary>
        /// Проверка пересечения этого отрезка с окружностью с возвратом полной информации.
        /// </summary>
        /// <param name="circle">Окружность.</param>
        /// <param name="hit">Полная информация о пересечении.</param>
        /// <returns>Признак пересечения с окружностью.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersect(in Circle2<TNumber> circle, out TIntersectHit2D<TNumber> hit)
            => TryIntersect(in this, in circle, out hit);
        #endregion

        #region Convert methods
        /// <summary>
        /// Конвертация отрезка в другой числовой тип <typeparamref name="TTarget"/>.
        /// </summary>
        /// <typeparam name="TTarget">Тип числа для конвертации.</typeparam>
        /// <returns>Отрезок в другом числовом типе.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment2<TTarget> Cast<TTarget>()
            where TTarget : unmanaged, INumber<TTarget>
        {
            return new Segment2<TTarget>(Start.Cast<TTarget>(), End.Cast<TTarget>());
        }

        /// <summary>
        /// Преобразование отрезка в луч <see cref="Ray2{TNumber}"/>.
        /// </summary>
        /// <returns>Луч, соответствующий отрезку.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray2<TNumber> ToRay2()
        {
            return new Ray2<TNumber>(Start, DirectionUnit);
        }

        /// <summary>
        /// Преобразование отрезка в бесконечную прямую <see cref="Line2{TNumber}"/>.
        /// </summary>
        /// <returns>Бесконечная прямая, соответствующая отрезку.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line2<TNumber> ToLine2()
        {
            return new Line2<TNumber>(Start, DirectionUnit);
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Преобразование в луч <see cref="UnityEngine.Ray2D"/>.
        /// </summary>
        /// <returns>Луч, соответствующий отрезку.</returns>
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