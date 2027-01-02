using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Lotus.Maths.Extensions;

namespace Lotus.Maths
{
    /** \addtogroup MathGeometry3D
	*@{*/
    /// <summary>
    /// Структура отрезка (сегмента) в трехмерном пространстве.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип координат начальной и конечной точек отрезка.</typeparam>
    /// <remarks>
    /// Неизменяемая обобщенная реализация отрезка в трехмерном пространстве на базе Generic Math,
    /// задаваемая начальной (<see cref="Start"/>) и конечной (<see cref="End"/>) точками.
    /// Внутренние вычисления выполняются с повышенной точностью (<see cref="double"/>).
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Segment3<TNumber> : IEquatable<Segment3<TNumber>>, IComparable<Segment3<TNumber>>, ISpanFormattable
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Const
        /// <summary>
        /// Вырожденный нулевой отрезок в начале координат.
        /// </summary>
        public static readonly Segment3<TNumber> Zero = new(Vector3<TNumber>.Zero, Vector3<TNumber>.Zero);
        #endregion

        #region Static fields
        /// <summary>
        /// Формат отображения компонент отрезка по умолчанию.
        /// </summary>
        public const string DefaultFormat = "F2";
        #endregion

        #region Static methods
        /// <summary>
        /// Создание отрезка из начальной точки, направления и длины.
        /// </summary>
        /// <param name="origin">Начальная точка отрезка.</param>
        /// <param name="direction">Вектор направления отрезка (нормализуется).</param>
        /// <param name="length">Длина отрезка.</param>
        /// <returns>Отрезок или вырожденный отрезок в <paramref name="origin"/>, если направление нулевое.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Segment3<TNumber> FromRay(in Vector3<TNumber> origin, in Vector3<TNumber> direction, TNumber length)
        {
            return new Segment3<TNumber>(origin, ComputeEndPoint(in origin, in direction, length));
        }

        /// <summary>
        /// Линейная интерполяция двух отрезков.
        /// </summary>
        /// <param name="from">Исходный отрезок.</param>
        /// <param name="to">Целевой отрезок.</param>
        /// <param name="time">Время интерполяции (0 — исходный отрезок, 1 — целевой отрезок).</param>
        /// <returns>Интерполированный отрезок.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Segment3<TNumber> Lerp(in Segment3<TNumber> from, in Segment3<TNumber> to, TNumber time)
        {
            return new Segment3<TNumber>(
                Vector3<TNumber>.Lerp(in from.Start, in to.Start, time),
                Vector3<TNumber>.Lerp(in from.End, in to.End, time));
        }

        /// <summary>
        /// Аппроксимация равенства двух отрезков.
        /// </summary>
        /// <param name="a">Первый отрезок.</param>
        /// <param name="b">Второй отрезок.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак приблизительного равенства двух отрезков.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Approximately(in Segment3<TNumber> a, in Segment3<TNumber> b, TNumber epsilon)
        {
            return Vector3<TNumber>.Approximately(in a.Start, in b.Start, epsilon) &&
                   Vector3<TNumber>.Approximately(in a.End, in b.End, epsilon);
        }

        /// <summary>
        /// Десериализация отрезка из строки формата "StartX;StartY;StartZ;EndX;EndY;EndZ".
        /// </summary>
        /// <param name="data">Строка формата "StartX;StartY;StartZ;EndX;EndY;EndZ".</param>
        /// <returns>Отрезок, десериализованный из строки, или <see cref="Zero"/> для пустой строки.</returns>
        /// <exception cref="FormatException">Строка имеет некорректный формат.</exception>
        public static Segment3<TNumber> DeserializeFromString(ReadOnlySpan<char> data)
        {
            if (data.IsEmpty)
            {
                return Zero;
            }

            Span<Range> ranges = stackalloc Range[7];
            var count = data.Split(ranges, ';', StringSplitOptions.TrimEntries);
            if (count != 6)
            {
                throw new FormatException($"Invalid segment format <{data}>. Expected 6 values separated by ';'.");
            }

            var sx = TNumber.Parse(data[ranges[0]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var sy = TNumber.Parse(data[ranges[1]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var sz = TNumber.Parse(data[ranges[2]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var ex = TNumber.Parse(data[ranges[3]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var ey = TNumber.Parse(data[ranges[4]], NumberStyles.Any, CultureInfo.InvariantCulture);
            var ez = TNumber.Parse(data[ranges[5]], NumberStyles.Any, CultureInfo.InvariantCulture);

            return new Segment3<TNumber>(sx, sy, sz, ex, ey, ez);
        }

        /// <summary>
        /// Вычисление конечной точки отрезка по начальной точке, направлению и длине.
        /// </summary>
        /// <param name="origin">Начальная точка отрезка.</param>
        /// <param name="direction">Вектор направления отрезка (нормализуется).</param>
        /// <param name="length">Длина отрезка.</param>
        /// <returns>Конечная точка или <paramref name="origin"/>, если направление нулевое.</returns>
        private static Vector3<TNumber> ComputeEndPoint(in Vector3<TNumber> origin, in Vector3<TNumber> direction, TNumber length)
        {
            var dx = double.CreateChecked(direction.X);
            var dy = double.CreateChecked(direction.Y);
            var dz = double.CreateChecked(direction.Z);

            var dirLength = Math.Sqrt((dx * dx) + (dy * dy) + (dz * dz));
            if (dirLength <= XMathConstants.ZeroTolerance_D)
            {
                return origin;
            }

            var factor = double.CreateChecked(length) / dirLength;
            return new Vector3<TNumber>(
                TNumber.CreateChecked(double.CreateChecked(origin.X) + (dx * factor)),
                TNumber.CreateChecked(double.CreateChecked(origin.Y) + (dy * factor)),
                TNumber.CreateChecked(double.CreateChecked(origin.Z) + (dz * factor)));
        }
        #endregion

        #region Static methods: Closest, Distance and Intersect
        /// <summary>
        /// Поиск ближайших точек на двух отрезках.
        /// </summary>
        /// <remarks>
        /// Для параллельных отрезков возвращается одна из пар ближайших точек.
        /// </remarks>
        /// <param name="a">Первый отрезок.</param>
        /// <param name="b">Второй отрезок.</param>
        /// <param name="pointOnA">Ближайшая точка на первом отрезке.</param>
        /// <param name="pointOnB">Ближайшая точка на втором отрезке.</param>
        public static void ClosestPoints(
            in Segment3<TNumber> a,
            in Segment3<TNumber> b,
            out Vector3<TNumber> pointOnA,
            out Vector3<TNumber> pointOnB)
        {
            var d1X = double.CreateChecked(a.End.X) - double.CreateChecked(a.Start.X);
            var d1Y = double.CreateChecked(a.End.Y) - double.CreateChecked(a.Start.Y);
            var d1Z = double.CreateChecked(a.End.Z) - double.CreateChecked(a.Start.Z);

            var d2X = double.CreateChecked(b.End.X) - double.CreateChecked(b.Start.X);
            var d2Y = double.CreateChecked(b.End.Y) - double.CreateChecked(b.Start.Y);
            var d2Z = double.CreateChecked(b.End.Z) - double.CreateChecked(b.Start.Z);

            var rX = double.CreateChecked(a.Start.X) - double.CreateChecked(b.Start.X);
            var rY = double.CreateChecked(a.Start.Y) - double.CreateChecked(b.Start.Y);
            var rZ = double.CreateChecked(a.Start.Z) - double.CreateChecked(b.Start.Z);

            var aa = (d1X * d1X) + (d1Y * d1Y) + (d1Z * d1Z);
            var ee = (d2X * d2X) + (d2Y * d2Y) + (d2Z * d2Z);
            var f = (d2X * rX) + (d2Y * rY) + (d2Z * rZ);

            double s;
            double t;
            if (aa <= XMathConstants.ZeroToleranceSqr_D && ee <= XMathConstants.ZeroToleranceSqr_D)
            {
                s = 0.0;
                t = 0.0;
            }
            else if (aa <= XMathConstants.ZeroToleranceSqr_D)
            {
                s = 0.0;
                t = Math.Clamp(f / ee, 0.0, 1.0);
            }
            else
            {
                var c = (d1X * rX) + (d1Y * rY) + (d1Z * rZ);
                if (ee <= XMathConstants.ZeroToleranceSqr_D)
                {
                    t = 0.0;
                    s = Math.Clamp(-c / aa, 0.0, 1.0);
                }
                else
                {
                    var bb = (d1X * d2X) + (d1Y * d2Y) + (d1Z * d2Z);
                    var denom = (aa * ee) - (bb * bb);

                    // Для параллельных отрезков выбирается произвольная точка первого отрезка (его начало).
                    s = denom > XMathConstants.ZeroToleranceSqr_D * aa * ee
                        ? Math.Clamp(((bb * f) - (c * ee)) / denom, 0.0, 1.0)
                        : 0.0;

                    t = ((bb * s) + f) / ee;
                    if (t < 0.0)
                    {
                        t = 0.0;
                        s = Math.Clamp(-c / aa, 0.0, 1.0);
                    }
                    else if (t > 1.0)
                    {
                        t = 1.0;
                        s = Math.Clamp((bb - c) / aa, 0.0, 1.0);
                    }
                }
            }

            pointOnA = a.ComputePoint(s);
            pointOnB = b.ComputePoint(t);
        }

        /// <summary>
        /// Поиск ближайших точек проекции отрезка и сферы.
        /// </summary>
        /// <param name="segment">Отрезок.</param>
        /// <param name="sphere">Сфера.</param>
        /// <param name="segmentPoint">Точка проекции на отрезке.</param>
        /// <param name="spherePoint">Точка проекции на сфере.</param>
        public static void ClosestPoints(in Segment3<TNumber> segment, in Sphere3<TNumber> sphere,
            out Vector3<TNumber> segmentPoint, out Vector3<TNumber> spherePoint)
        {
            var closestOnSegment = segment.ClosestPoint(in sphere.Center);
            var dist = double.CreateChecked(Vector3<TNumber>.Distance(in closestOnSegment, in sphere.Center));
            var radius = double.CreateChecked(sphere.Radius);

            if (dist <= radius + XMathConstants<TNumber>.Epsilon)
            {
                if (TryIntersect(in segment, in sphere, out TIntersectHit3D<TNumber> hit) &&
                    hit.IntersectType != TIntersectType3D.None)
                {
                    segmentPoint = hit.Point1;
                    spherePoint = hit.Point1;
                    return;
                }

                // Отрезок внутри шара без пересечения поверхности: ближайшая точка — конец, ближайший к поверхности.
                var startDist = double.CreateChecked(Vector3<TNumber>.Distance(in segment.Start, in sphere.Center));
                var endDist = double.CreateChecked(Vector3<TNumber>.Distance(in segment.End, in sphere.Center));
                segmentPoint = startDist >= endDist ? segment.Start : segment.End;
                spherePoint = sphere.Center + ((segmentPoint - sphere.Center).Normalized * sphere.Radius);
                return;
            }

            segmentPoint = closestOnSegment;
            spherePoint = sphere.ClosestPoint(in closestOnSegment);
        }

        /// <summary>
        /// Вычисление минимального расстояния между отрезком и сферой (0, если пересекаются).
        /// </summary>
        /// <param name="segment">Отрезок.</param>
        /// <param name="sphere">Сфера.</param>
        /// <returns>Расстояние между самыми близкими точками на отрезке и сфере.</returns>
        public static TNumber Distance(in Segment3<TNumber> segment, in Sphere3<TNumber> sphere)
        {
            if (segment.IntersectsWith(in sphere))
            {
                // Если отрезок целиком внутри шара, расстояние отрицательное до поверхности не считаем:
                // сохраняем семантику «0 при пересечении или касании».
                if (sphere.Contains(in segment.Start) && sphere.Contains(in segment.End) &&
                    !TryIntersect(in segment, in sphere, out TIntersectHit3D<TNumber> hit))
                {
                    ClosestPoints(in segment, in sphere, out var segmentPoint, out var spherePoint);
                    return Vector3<TNumber>.Distance(in segmentPoint, in spherePoint);
                }

                return TNumber.Zero;
            }

            ClosestPoints(in segment, in sphere, out var closestOnSegment, out var closestOnSphere);
            return Vector3<TNumber>.Distance(in closestOnSegment, in closestOnSphere);
        }

        /// <summary>
        /// Поиск точки пересечения двух отрезков с рабочим геометрическим эпсилоном (<c>Epsilon</c>).
        /// </summary>
        /// <param name="a">Первый отрезок.</param>
        /// <param name="b">Второй отрезок.</param>
        /// <param name="intersection">Точка пересечения (середина между ближайшими точками) или <see cref="Vector3{TNumber}.Zero"/>.</param>
        /// <returns><see langword="true"/>, если расстояние между отрезками в пределах <c>Epsilon</c>; иначе <see langword="false"/>.</returns>
        public static bool TryIntersect(in Segment3<TNumber> a, in Segment3<TNumber> b, out Vector3<TNumber> intersection)
        {
            ClosestPoints(in a, in b, out var pointOnA, out var pointOnB);
            if (pointOnA.X.ApproximatelyWithEpsilon(pointOnB.X) &&
                pointOnA.Y.ApproximatelyWithEpsilon(pointOnB.Y) &&
                pointOnA.Z.ApproximatelyWithEpsilon(pointOnB.Z))
            {
                intersection = new Vector3<TNumber>(
                    TNumber.CreateChecked((double.CreateChecked(pointOnA.X) + double.CreateChecked(pointOnB.X)) * 0.5),
                    TNumber.CreateChecked((double.CreateChecked(pointOnA.Y) + double.CreateChecked(pointOnB.Y)) * 0.5),
                    TNumber.CreateChecked((double.CreateChecked(pointOnA.Z) + double.CreateChecked(pointOnB.Z)) * 0.5));
                return true;
            }

            intersection = Vector3<TNumber>.Zero;
            return false;
        }

        /// <summary>
        /// Поиск точки пересечения отрезка с плоскостью.
        /// </summary>
        /// <param name="segment">Отрезок.</param>
        /// <param name="plane">Плоскость.</param>
        /// <param name="point">Точка пересечения (<see cref="Start"/>, если отрезок лежит в плоскости) или <see cref="Vector3{TNumber}.Zero"/>.</param>
        /// <returns><see langword="true"/>, если отрезок пересекает плоскость или касается ее; иначе <see langword="false"/>.</returns>
        public static bool TryIntersect(in Segment3<TNumber> segment, in Plane3<TNumber> plane, out Vector3<TNumber> point)
        {
            var d0 = double.CreateChecked(plane.DotCoordinate(in segment.Start));
            var d1 = double.CreateChecked(plane.DotCoordinate(in segment.End));
            if ((d0 > 0.0 && d1 > 0.0) || (d0 < 0.0 && d1 < 0.0))
            {
                point = Vector3<TNumber>.Zero;
                return false;
            }

            // Оба конца на плоскости: d0 и d1 не одного знака и равны, значит оба нулевые.
            point = d0 == d1 ? segment.Start : segment.ComputePoint(d0 / (d0 - d1));
            return true;
        }

        /// <summary>
        /// Проверка на пересечения отрезка и сферы.
        /// </summary>
        /// <param name="segment">Отрезок.</param>
        /// <param name="sphere">Сфера.</param>
        /// <param name="hit">Информация о пересечении.</param>
        /// <returns>Статус пересечения.</returns>
        public static bool TryIntersect(in Segment3<TNumber> segment, in Sphere3<TNumber> sphere, out TIntersectHit3D<TNumber> hit)
        {
            var start = segment.Start;
            var end = segment.End;
            var sphereCenter = sphere.Center;
            var sphereRadius = double.CreateChecked(sphere.Radius);
            var segmentStartToCenter = sphereCenter - start;
            var fromStartToEnd = end - start;
            var segmentLength = double.CreateChecked(fromStartToEnd.Length);
            if (segmentLength < XMathConstants<TNumber>.Epsilon)
            {
                var distanceToPoint = double.CreateChecked(segmentStartToCenter.Length);
                if (distanceToPoint < sphereRadius + XMathConstants<TNumber>.Epsilon)
                {
                    if (distanceToPoint > sphereRadius - XMathConstants<TNumber>.Epsilon)
                    {
                        hit = TIntersectHit3D<TNumber>.Point(in start);
                        return true;
                    }

                    hit = TIntersectHit3D<TNumber>.None();
                    return true;
                }

                hit = TIntersectHit3D<TNumber>.None();
                return false;
            }

            var segmentDirection = fromStartToEnd.Normalized;
            var centerProjection = double.CreateChecked(Vector3<TNumber>.Dot(in segmentDirection, in segmentStartToCenter));
            if (centerProjection + sphereRadius < -XMathConstants<TNumber>.Epsilon ||
                centerProjection - sphereRadius > segmentLength + XMathConstants<TNumber>.Epsilon)
            {
                hit = TIntersectHit3D<TNumber>.None();
                return false;
            }

            var sqrDistanceToLine = double.CreateChecked(segmentStartToCenter.SqrLength) - (centerProjection * centerProjection);
            var sqrDistanceToIntersection = (sphereRadius * sphereRadius) - sqrDistanceToLine;
            if (sqrDistanceToIntersection < -XMathConstants<TNumber>.ZeroToleranceSqr)
            {
                hit = TIntersectHit3D<TNumber>.None();
                return false;
            }

            if (sqrDistanceToIntersection <= XMathConstants<TNumber>.ZeroToleranceSqr)
            {
                if (centerProjection < -XMathConstants<TNumber>.Epsilon ||
                    centerProjection > segmentLength + XMathConstants<TNumber>.Epsilon)
                {
                    hit = TIntersectHit3D<TNumber>.None();
                    return false;
                }

                var point = start + (segmentDirection * TNumber.CreateChecked(centerProjection));
                hit = TIntersectHit3D<TNumber>.Point(in point, TNumber.CreateChecked(centerProjection));
                return true;
            }

            var distanceToIntersection = Math.Sqrt(sqrDistanceToIntersection);
            var distanceA = centerProjection - distanceToIntersection;
            var distanceB = centerProjection + distanceToIntersection;

            var pointAIsAfterSegmentStart = distanceA > -XMathConstants<TNumber>.Epsilon;
            var pointBIsBeforeSegmentEnd = distanceB < segmentLength + XMathConstants<TNumber>.Epsilon;

            if (pointAIsAfterSegmentStart && pointBIsBeforeSegmentEnd)
            {
                var pointA = start + (segmentDirection * TNumber.CreateChecked(distanceA));
                var pointB = start + (segmentDirection * TNumber.CreateChecked(distanceB));
                hit = TIntersectHit3D<TNumber>.Segment(in pointA, in pointB, TNumber.CreateChecked(distanceA), TNumber.CreateChecked(distanceB));
                return true;
            }

            if (!pointAIsAfterSegmentStart && !pointBIsBeforeSegmentEnd)
            {
                // The segment is inside, but no hit
                hit = TIntersectHit3D<TNumber>.None();
                return true;
            }

            var pointAIsBeforeSegmentEnd = distanceA < segmentLength + XMathConstants<TNumber>.Epsilon;
            if (pointAIsAfterSegmentStart && pointAIsBeforeSegmentEnd)
            {
                var pointA = start + (segmentDirection * TNumber.CreateChecked(distanceA));
                hit = TIntersectHit3D<TNumber>.Point(in pointA, TNumber.CreateChecked(distanceA));
                return true;
            }

            var pointBIsAfterSegmentStart = distanceB > -XMathConstants<TNumber>.Epsilon;
            if (pointBIsAfterSegmentStart && pointBIsBeforeSegmentEnd)
            {
                var pointB = start + (segmentDirection * TNumber.CreateChecked(distanceB));
                hit = TIntersectHit3D<TNumber>.Point(in pointB, TNumber.CreateChecked(distanceB));
                return true;
            }

            hit = TIntersectHit3D<TNumber>.None();
            return false;
        }
        #endregion

        #region Fields
        /// <summary>
        /// Начальная точка отрезка.
        /// </summary>
        public readonly Vector3<TNumber> Start;

        /// <summary>
        /// Конечная точка отрезка.
        /// </summary>
        public readonly Vector3<TNumber> End;
        #endregion

        #region Properties
        /// <summary>
        /// Середина (центр) отрезка.
        /// </summary>
        public Vector3<TNumber> Center
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => ComputePoint(0.5);
        }

        /// <summary>
        /// Вектор от начала к концу отрезка (<c>End - Start</c>).
        /// </summary>
        public Vector3<TNumber> Direction
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => End - Start;
        }

        /// <summary>
        /// Единичный вектор направления отрезка.
        /// </summary>
        public Vector3<TNumber> DirectionUnit
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => (End - Start).Normalized;
        }

        /// <summary>
        /// Квадрат длины отрезка.
        /// </summary>
        public TNumber SqrLength
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Vector3<TNumber>.SqrDistance(in Start, in End);
        }

        /// <summary>
        /// Длина отрезка.
        /// </summary>
        public TNumber Length
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Vector3<TNumber>.Distance(in Start, in End);
        }

        /// <summary>
        /// Признак вырожденного отрезка (начало и конец совпадают с порогом <c>ZeroTolerance</c>).
        /// </summary>
        public bool IsDegenerate
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => SqrLength.IsZeroWithToleranceSqr();
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует отрезок указанными начальной и конечной точками.
        /// </summary>
        /// <param name="start">Начальная точка отрезка.</param>
        /// <param name="end">Конечная точка отрезка.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment3(Vector3<TNumber> start, Vector3<TNumber> end)
        {
            Start = start;
            End = end;
        }

        /// <summary>
        /// Конструктор инициализирует отрезок координатами начала и конца.
        /// </summary>
        /// <param name="startX">Координата X начальной точки.</param>
        /// <param name="startY">Координата Y начальной точки.</param>
        /// <param name="startZ">Координата Z начальной точки.</param>
        /// <param name="endX">Координата X конечной точки.</param>
        /// <param name="endY">Координата Y конечной точки.</param>
        /// <param name="endZ">Координата Z конечной точки.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment3(TNumber startX, TNumber startY, TNumber startZ, TNumber endX, TNumber endY, TNumber endZ)
        {
            Start = new Vector3<TNumber>(startX, startY, startZ);
            End = new Vector3<TNumber>(endX, endY, endZ);
        }

        /// <summary>
        /// Конструктор инициализирует отрезок лучом и длиной.
        /// </summary>
        /// <param name="ray">Луч (направление нормализуется).</param>
        /// <param name="length">Длина отрезка.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment3(in Ray3<TNumber> ray, TNumber length)
        {
            Start = ray.Position;
            End = ComputeEndPoint(in ray.Position, in ray.Direction, length);
        }

        /// <summary>
        /// Конструктор инициализирует отрезок из векторов <see cref="System.Numerics.Vector3"/>.
        /// </summary>
        /// <param name="start">Начальная точка отрезка.</param>
        /// <param name="end">Конечная точка отрезка.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment3(System.Numerics.Vector3 start, System.Numerics.Vector3 end)
        {
            Start = (Vector3<TNumber>)start;
            End = (Vector3<TNumber>)end;
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конструктор инициализирует отрезок из векторов <see cref="UnityEngine.Vector3"/>.
        /// </summary>
        /// <param name="start">Начальная точка отрезка.</param>
        /// <param name="end">Конечная точка отрезка.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment3(UnityEngine.Vector3 start, UnityEngine.Vector3 end)
        {
            Start = (Vector3<TNumber>)start;
            End = (Vector3<TNumber>)end;
        }

        /// <summary>
        /// Конструктор инициализирует отрезок лучом <see cref="UnityEngine.Ray"/> и длиной.
        /// </summary>
        /// <param name="ray">Луч Unity.</param>
        /// <param name="length">Длина отрезка.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment3(UnityEngine.Ray ray, TNumber length)
            : this(new Ray3<TNumber>(ray), length)
        {
        }
#endif
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет, равен ли текущий объект другому объекту того же типа.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>Признак равенства объектов.</returns>
        public override bool Equals(object? obj)
        {
            return obj is Segment3<TNumber> segment && Equals(segment);
        }

        /// <summary>
        /// Проверка равенства отрезков по значению.
        /// </summary>
        /// <param name="other">Отрезок для сравнения.</param>
        /// <returns>Признак равенства отрезков.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(Segment3<TNumber> other)
        {
            return Start == other.Start && End == other.End;
        }

        /// <summary>
        /// Лексикографическое сравнение отрезков (сначала по началу, затем по концу).
        /// </summary>
        /// <param name="other">Отрезок для сравнения.</param>
        /// <returns>Результат сравнения (0 — равны, 1 — больше, -1 — меньше).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(Segment3<TNumber> other)
        {
            var cmpStart = Start.CompareTo(other.Start);
            return cmpStart != 0 ? cmpStart : End.CompareTo(other.End);
        }

        /// <summary>
        /// Получение хеш-кода отрезка.
        /// </summary>
        /// <returns>Хеш-код отрезка.</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(Start, End);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление отрезка.</returns>
        public override string ToString()
        {
            return ToString(DefaultFormat, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с указанным форматом компонент.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <returns>Текстовое представление отрезка.</returns>
        public string ToString(string? format)
        {
            return ToString(format, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с учетом формата и провайдера культуры.
        /// </summary>
        /// <param name="format">Формат компонент.</param>
        /// <param name="formatProvider">Провайдер культуры.</param>
        /// <returns>Текстовое представление отрезка.</returns>
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            var fmt = string.IsNullOrEmpty(format) ? DefaultFormat : format;
            return string.Create(formatProvider,
                $"Start = {Start.X.ToString(fmt, formatProvider)}, {Start.Y.ToString(fmt, formatProvider)}, {Start.Z.ToString(fmt, formatProvider)}; " +
                $"End = {End.X.ToString(fmt, formatProvider)}, {End.Y.ToString(fmt, formatProvider)}, {End.Z.ToString(fmt, formatProvider)}");
        }

        /// <summary>
        /// Форматирование отрезка в буфер символов.
        /// </summary>
        /// <param name="destination">Буфер символов.</param>
        /// <param name="charsWritten">Количество записанных символов.</param>
        /// <param name="format">Формат компонент.</param>
        /// <param name="provider">Провайдер культуры.</param>
        /// <returns>Признак успешности форматирования.</returns>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            var fmt = format.IsEmpty ? DefaultFormat : format.ToString();
            return destination.TryWrite(provider,
                $"Start = {Start.X.ToString(fmt, provider)}, {Start.Y.ToString(fmt, provider)}, {Start.Z.ToString(fmt, provider)}; " +
                $"End = {End.X.ToString(fmt, provider)}, {End.Y.ToString(fmt, provider)}, {End.Z.ToString(fmt, provider)}",
                out charsWritten);
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сравнение отрезков на равенство.
        /// </summary>
        /// <param name="left">Первый отрезок.</param>
        /// <param name="right">Второй отрезок.</param>
        /// <returns>Признак равенства отрезков.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Segment3<TNumber> left, Segment3<TNumber> right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение отрезков на неравенство.
        /// </summary>
        /// <param name="left">Первый отрезок.</param>
        /// <param name="right">Второй отрезок.</param>
        /// <returns>Признак неравенства отрезков.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Segment3<TNumber> left, Segment3<TNumber> right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Лексикографическое сравнение «меньше».
        /// </summary>
        /// <param name="left">Первый отрезок.</param>
        /// <param name="right">Второй отрезок.</param>
        /// <returns>Признак того, что первый отрезок меньше второго.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <(Segment3<TNumber> left, Segment3<TNumber> right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Лексикографическое сравнение «больше».
        /// </summary>
        /// <param name="left">Первый отрезок.</param>
        /// <param name="right">Второй отрезок.</param>
        /// <returns>Признак того, что первый отрезок больше второго.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >(Segment3<TNumber> left, Segment3<TNumber> right)
        {
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Лексикографическое сравнение «меньше или равно».
        /// </summary>
        /// <param name="left">Первый отрезок.</param>
        /// <param name="right">Второй отрезок.</param>
        /// <returns>Признак того, что первый отрезок меньше второго или равен ему.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator <=(Segment3<TNumber> left, Segment3<TNumber> right)
        {
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Лексикографическое сравнение «больше или равно».
        /// </summary>
        /// <param name="left">Первый отрезок.</param>
        /// <param name="right">Второй отрезок.</param>
        /// <returns>Признак того, что первый отрезок больше второго или равен ему.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator >=(Segment3<TNumber> left, Segment3<TNumber> right)
        {
            return left.CompareTo(right) >= 0;
        }

        /// <summary>
        /// Разворот отрезка (меняет местами начало и конец).
        /// </summary>
        /// <param name="segment">Исходный отрезок.</param>
        /// <returns>Развернутый отрезок.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Segment3<TNumber> operator -(Segment3<TNumber> segment)
        {
            return new Segment3<TNumber>(segment.End, segment.Start);
        }
        #endregion

        #region Operators conversion
        /// <summary>
        /// Явное преобразование отрезка в луч <see cref="Ray3{TNumber}"/>.
        /// </summary>
        /// <param name="segment">Отрезок.</param>
        /// <returns>Луч из начала отрезка с единичным направлением к его концу.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Ray3<TNumber>(Segment3<TNumber> segment)
        {
            return segment.ToRay3();
        }

        /// <summary>
        /// Явное преобразование отрезка в прямую <see cref="Line3{TNumber}"/>.
        /// </summary>
        /// <param name="segment">Отрезок.</param>
        /// <returns>Прямая, содержащая отрезок.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static explicit operator Line3<TNumber>(Segment3<TNumber> segment)
        {
            return segment.ToLine3();
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Неявное преобразование в <see cref="UnityEngine.Ray"/>.
        /// </summary>
        /// <param name="segment">Отрезок.</param>
        /// <returns>Луч Unity из начала отрезка в направлении его конца.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator UnityEngine.Ray(Segment3<TNumber> segment)
        {
            return segment.ToUnityRay();
        }
#endif
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает копию отрезка с измененной начальной точкой.
        /// </summary>
        /// <param name="start">Новая начальная точка отрезка.</param>
        /// <returns>Копия отрезка с измененной начальной точкой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment3<TNumber> WithStart(in Vector3<TNumber> start) => new(start, End);

        /// <summary>
        /// Возвращает копию отрезка с измененной конечной точкой.
        /// </summary>
        /// <param name="end">Новая конечная точка отрезка.</param>
        /// <returns>Копия отрезка с измененной конечной точкой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment3<TNumber> WithEnd(in Vector3<TNumber> end) => new(Start, end);

        /// <summary>
        /// Возвращает развернутый отрезок (от <see cref="End"/> к <see cref="Start"/>).
        /// </summary>
        /// <returns>Развернутый отрезок.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment3<TNumber> Reversed() => new(End, Start);

        /// <summary>
        /// Возвращает отрезок, смещенный на заданный вектор.
        /// </summary>
        /// <param name="offset">Вектор смещения.</param>
        /// <returns>Смещенный отрезок.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment3<TNumber> Offset(in Vector3<TNumber> offset) => new(Start + offset, End + offset);

        /// <summary>
        /// Получение точки на отрезке по нормализованному параметру (0 — начало, 1 — конец).
        /// </summary>
        /// <param name="t">Нормализованный параметр (значения вне [0, 1] дают точку на продолжении отрезка).</param>
        /// <returns>Точка на отрезке.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> GetPoint(TNumber t)
        {
            return ComputePoint(double.CreateChecked(t));
        }

        /// <summary>
        /// Получение точки на заданном расстоянии от <see cref="Start"/> в направлении <see cref="End"/>.
        /// </summary>
        /// <param name="distance">Расстояние от начала отрезка.</param>
        /// <returns>Точка на отрезке или <see cref="Start"/>, если отрезок вырожден.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> GetPointAtDistance(TNumber distance)
        {
            return ComputeEndPoint(in Start, Direction, distance);
        }

        /// <summary>
        /// Вычисление нормализованного параметра проекции точки на отрезок в диапазоне [0, 1].
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Параметр проекции или ноль, если отрезок вырожден.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber ProjectParameter(in Vector3<TNumber> point)
        {
            return TNumber.CreateChecked(ComputeProjectParameter(in point));
        }

        /// <summary>
        /// Деление отрезка на два подотрезка по нормализованному параметру.
        /// </summary>
        /// <param name="t">Нормализованный параметр (ограничивается диапазоном [0, 1]).</param>
        /// <returns>Пара подотрезков.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public (Segment3<TNumber> First, Segment3<TNumber> Second) Split(TNumber t)
        {
            var middle = ComputePoint(Math.Clamp(double.CreateChecked(t), 0.0, 1.0));
            return (new Segment3<TNumber>(Start, middle), new Segment3<TNumber>(middle, End));
        }

        /// <summary>
        /// Трансформация отрезка аффинной матрицей.
        /// </summary>
        /// <param name="matrix">Матрица трансформации.</param>
        /// <returns>Трансформированный отрезок.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment3<TNumber> Transform(in Matrix4x4<TNumber> matrix)
        {
            return new Segment3<TNumber>(matrix.TransformPoint(in Start), matrix.TransformPoint(in End));
        }

        /// <summary>
        /// Аппроксимация равенства двух отрезков.
        /// </summary>
        /// <param name="other">Отрезок для сравнения.</param>
        /// <param name="epsilon">Погрешность.</param>
        /// <returns>Признак приблизительного равенства двух отрезков.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Approximately(in Segment3<TNumber> other, TNumber epsilon)
        {
            return Approximately(in this, in other, epsilon);
        }

        /// <summary>
        /// Аппроксимация равенства двух отрезков с рабочим геометрическим эпсилоном (<c>Epsilon</c>).
        /// </summary>
        /// <param name="other">Отрезок для сравнения.</param>
        /// <returns>Признак приблизительного равенства двух отрезков.</returns>
        public bool ApproximatelyWithEpsilon(in Segment3<TNumber> other)
        {
            return Start.X.ApproximatelyWithEpsilon(other.Start.X) &&
                   Start.Y.ApproximatelyWithEpsilon(other.Start.Y) &&
                   Start.Z.ApproximatelyWithEpsilon(other.Start.Z) &&
                   End.X.ApproximatelyWithEpsilon(other.End.X) &&
                   End.Y.ApproximatelyWithEpsilon(other.End.Y) &&
                   End.Z.ApproximatelyWithEpsilon(other.End.Z);
        }

        /// <summary>
        /// Сериализация отрезка в строку формата "StartX;StartY;StartZ;EndX;EndY;EndZ".
        /// </summary>
        /// <returns>Строка формата "StartX;StartY;StartZ;EndX;EndY;EndZ".</returns>
        public string SerializeToString()
        {
            return string.Create(CultureInfo.InvariantCulture,
                $"{Start.X};{Start.Y};{Start.Z};{End.X};{End.Y};{End.Z}");
        }

        /// <summary>
        /// Вычисление нормализованного параметра проекции точки на отрезок в диапазоне [0, 1].
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Параметр проекции или ноль, если отрезок вырожден.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private double ComputeProjectParameter(in Vector3<TNumber> point)
        {
            var sx = double.CreateChecked(Start.X);
            var sy = double.CreateChecked(Start.Y);
            var sz = double.CreateChecked(Start.Z);

            var dx = double.CreateChecked(End.X) - sx;
            var dy = double.CreateChecked(End.Y) - sy;
            var dz = double.CreateChecked(End.Z) - sz;

            var sqrLength = (dx * dx) + (dy * dy) + (dz * dz);
            if (sqrLength <= XMathConstants.ZeroToleranceSqr_D)
            {
                return 0.0;
            }

            var vx = double.CreateChecked(point.X) - sx;
            var vy = double.CreateChecked(point.Y) - sy;
            var vz = double.CreateChecked(point.Z) - sz;

            return Math.Clamp(((vx * dx) + (vy * dy) + (vz * dz)) / sqrLength, 0.0, 1.0);
        }

        /// <summary>
        /// Вычисление точки на отрезке по нормализованному параметру.
        /// </summary>
        /// <param name="t">Нормализованный параметр (0 — начало, 1 — конец).</param>
        /// <returns>Точка на отрезке.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private Vector3<TNumber> ComputePoint(double t)
        {
            var sx = double.CreateChecked(Start.X);
            var sy = double.CreateChecked(Start.Y);
            var sz = double.CreateChecked(Start.Z);

            return new Vector3<TNumber>(
                TNumber.CreateChecked(sx + ((double.CreateChecked(End.X) - sx) * t)),
                TNumber.CreateChecked(sy + ((double.CreateChecked(End.Y) - sy) * t)),
                TNumber.CreateChecked(sz + ((double.CreateChecked(End.Z) - sz) * t)));
        }
        #endregion

        #region Closest, Distance and Intersect methods
        /// <summary>
        /// Вычисление ближайшей точки на отрезке к заданной точке.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Ближайшая точка на отрезке.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3<TNumber> ClosestPoint(in Vector3<TNumber> point)
        {
            return ComputePoint(ComputeProjectParameter(in point));
        }

        /// <summary>
        /// Вычисление квадрата кратчайшего расстояния от точки до отрезка.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Квадрат расстояния от точки до отрезка.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber SqrDistanceToPoint(in Vector3<TNumber> point)
        {
            var closest = ClosestPoint(in point);
            return Vector3<TNumber>.SqrDistance(in point, in closest);
        }

        /// <summary>
        /// Вычисление кратчайшего расстояния от точки до отрезка.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <returns>Расстояние от точки до отрезка.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber DistanceToPoint(in Vector3<TNumber> point)
        {
            return TNumber.CreateChecked(Math.Sqrt(double.CreateChecked(SqrDistanceToPoint(in point))));
        }

        /// <summary>
        /// Вычисление квадрата кратчайшего расстояния между отрезками.
        /// </summary>
        /// <param name="other">Второй отрезок.</param>
        /// <returns>Квадрат расстояния между отрезками.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber SqrDistanceToSegment(in Segment3<TNumber> other)
        {
            ClosestPoints(in this, in other, out var pointOnThis, out var pointOnOther);
            return Vector3<TNumber>.SqrDistance(in pointOnThis, in pointOnOther);
        }

        /// <summary>
        /// Вычисление кратчайшего расстояния между отрезками.
        /// </summary>
        /// <param name="other">Второй отрезок.</param>
        /// <returns>Расстояние между отрезками.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber DistanceToSegment(in Segment3<TNumber> other)
        {
            return TNumber.CreateChecked(Math.Sqrt(double.CreateChecked(SqrDistanceToSegment(in other))));
        }

        /// <summary>
        /// Проверка принадлежности точки отрезку с заданной погрешностью.
        /// </summary>
        /// <param name="point">Точка.</param>
        /// <param name="epsilon">Допустимое расстояние от точки до отрезка.</param>
        /// <returns>Признак принадлежности точки отрезку.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(in Vector3<TNumber> point, TNumber epsilon)
        {
            return SqrDistanceToPoint(in point) <= epsilon * epsilon;
        }

        /// <summary>
        /// Поиск ближайших точек между этим отрезком и другим отрезком.
        /// </summary>
        /// <param name="other">Второй отрезок.</param>
        /// <param name="thisPoint">Ближайшая точка на этом отрезке.</param>
        /// <param name="otherPoint">Ближайшая точка на другом отрезке.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ClosestPoints(in Segment3<TNumber> other, out Vector3<TNumber> thisPoint, out Vector3<TNumber> otherPoint)
            => ClosestPoints(in this, in other, out thisPoint, out otherPoint);

        /// <summary>
        /// Поиск ближайших точек между этим отрезком и сферой.
        /// </summary>
        /// <param name="sphere">Сфера.</param>
        /// <param name="segmentPoint">Точка проекции на отрезке.</param>
        /// <param name="spherePoint">Точка проекции на сфере.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ClosestPoints(in Sphere3<TNumber> sphere, out Vector3<TNumber> segmentPoint, out Vector3<TNumber> spherePoint)
            => ClosestPoints(in this, in sphere, out segmentPoint, out spherePoint);

        /// <summary>
        /// Вычисление минимального расстояния между этим отрезком и сферой.
        /// </summary>
        /// <param name="sphere">Сфера.</param>
        /// <returns>Минимальное расстояние между этим отрезком и сферой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TNumber Distance(in Sphere3<TNumber> sphere) => Distance(in this, in sphere);

        /// <summary>
        /// Проверка пересечения или касания отрезка со сферой (шаром).
        /// </summary>
        /// <param name="sphere">Сфера.</param>
        /// <returns>Признак того, что хотя бы одна точка отрезка лежит внутри шара или на его поверхности.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(in Sphere3<TNumber> sphere)
        {
            return sphere.Contains(ClosestPoint(in sphere.Center));
        }

        /// <summary>
        /// Поиск точки пересечения двух отрезков.
        /// </summary>
        /// <param name="other">Второй отрезок.</param>
        /// <param name="intersection">Точка пересечения.</param>
        /// <returns>Признак пересечения отрезков.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersect(in Segment3<TNumber> other, out Vector3<TNumber> intersection)
            => TryIntersect(in this, in other, out intersection);

        /// <summary>
        /// Поиск точки пересечения отрезка с плоскостью.
        /// </summary>
        /// <param name="plane">Плоскость.</param>
        /// <param name="point">Точка пересечения (<see cref="Start"/>, если отрезок лежит в плоскости) или <see cref="Vector3{TNumber}.Zero"/>.</param>
        /// <returns><see langword="true"/>, если отрезок пересекает плоскость или касается ее; иначе <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersectPlane(in Plane3<TNumber> plane, out Vector3<TNumber> point)
            => TryIntersect(in this, in plane, out point);

        /// <summary>
        /// Проверка пересечения этого отрезка со сферой с возвратом полной информации.
        /// </summary>
        /// <param name="sphere">Сфера.</param>
        /// <param name="hit">Полная информация о пересечении.</param>
        /// <returns>Признак пересечения этого отрезка со сферой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryIntersect(in Sphere3<TNumber> sphere, out TIntersectHit3D<TNumber> hit)
            => TryIntersect(in this, in sphere, out hit);
        #endregion

        #region Convert methods
        /// <summary>
        /// Преобразование в отрезок другого числового типа.
        /// </summary>
        /// <typeparam name="TTarget">Целевой числовой тип.</typeparam>
        /// <returns>Отрезок с координатами типа <typeparamref name="TTarget"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Segment3<TTarget> Cast<TTarget>() where TTarget : unmanaged, INumber<TTarget>
        {
            return new Segment3<TTarget>(Start.Cast<TTarget>(), End.Cast<TTarget>());
        }

        /// <summary>
        /// Преобразование отрезка в луч <see cref="Ray3{TNumber}"/>.
        /// </summary>
        /// <returns>Луч из начала отрезка с единичным направлением к его концу.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Ray3<TNumber> ToRay3()
        {
            return new Ray3<TNumber>(Start, DirectionUnit);
        }

        /// <summary>
        /// Преобразование отрезка в прямую <see cref="Line3{TNumber}"/>.
        /// </summary>
        /// <returns>Прямая, содержащая отрезок, с единичным направлением.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Line3<TNumber> ToLine3()
        {
            return new Line3<TNumber>(Start, DirectionUnit);
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Преобразование в луч <see cref="UnityEngine.Ray"/>.
        /// </summary>
        /// <returns>Луч Unity из начала отрезка в направлении его конца.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UnityEngine.Ray ToUnityRay()
        {
            return new UnityEngine.Ray(Start, DirectionUnit);
        }
#endif
        #endregion
    }
    /**@}*/
}
