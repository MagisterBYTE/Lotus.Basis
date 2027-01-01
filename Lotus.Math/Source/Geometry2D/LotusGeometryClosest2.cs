using System;
using System.Numerics;

using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lotus.Maths
{
    /** \addtogroup MathGeometry2D
	*@{*/
    /** \addtogroup MathGeometry2D
      *@{*/
    /// <summary>
    /// Статический класс, реализующий обобщённые методы нахождения ближайших точек между геометрическими примитивами в 2D.
    /// </summary>
    /// <remarks>
    /// Проекции точки на одиночные примитивы (<c>PointLine</c>, <c>PointRay</c>, <c>PointSegment</c>, <c>PointCircle</c>)
    /// реализованы непосредственно как методы <c>ClosestPoint</c> соответствующих структур.
    /// </remarks>
    public static class XClosest2
    {
        #region Line - Line
        /// <summary>
        /// Поиск ближайших точек между двумя прямыми.
        /// </summary>
        public static void LineLine<TNumber>(in Line2<TNumber> lineA, in Line2<TNumber> lineB,
            out Vector2<TNumber> pointA, out Vector2<TNumber> pointB)
            where TNumber : unmanaged, INumber<TNumber>
        {
            if (Line2<TNumber>.TryIntersect(in lineA, in lineB, out var intersection))
            {
                pointA = intersection;
                pointB = intersection;
                return;
            }

            pointA = lineA.Position;
            pointB = lineB.ClosestPoint(in pointA);
        }
        #endregion

        #region Line - Ray
        /// <summary>
        /// Поиск ближайших точек между прямой и лучом.
        /// </summary>
        public static void LineRay<TNumber>(in Line2<TNumber> line, in Ray2<TNumber> ray,
            out Vector2<TNumber> linePoint, out Vector2<TNumber> rayPoint)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var denom = Vector2<TNumber>.DotPerp(in line.Direction, in ray.Direction);
            if (Math.Abs(denom) > XMathConstants<TNumber>.ZeroTolerance)
            {
                var diff = ray.Position - line.Position;
                var tRay = Vector2<TNumber>.DotPerp(in diff, in line.Direction) / denom;
                if (tRay >= 0.0)
                {
                    var intersection = ray.GetPoint(tRay);
                    linePoint = intersection;
                    rayPoint = intersection;
                    return;
                }
            }

            rayPoint = ray.Position;
            linePoint = line.ClosestPoint(in rayPoint);
        }
        #endregion

        #region Line - Segment
        /// <summary>
        /// Поиск ближайших точек между прямой и отрезком.
        /// </summary>
        public static void LineSegment<TNumber>(in Line2<TNumber> line, in Segment2<TNumber> segment,
            out Vector2<TNumber> linePoint, out Vector2<TNumber> segmentPoint)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var segDir = segment.Direction;
            var denom = Vector2<TNumber>.DotPerp(in line.Direction, in segDir);
            if (Math.Abs(denom) > XMathConstants<TNumber>.ZeroTolerance)
            {
                var diff = segment.Start - line.Position;
                var tSeg = Vector2<TNumber>.DotPerp(in diff, in line.Direction) / denom;
                if (tSeg is >= 0.0 and <= 1.0)
                {
                    var intersection = segment.GetPoint(tSeg);
                    linePoint = intersection;
                    segmentPoint = intersection;
                    return;
                }
            }

            var dStart = line.DistanceToPoint(in segment.Start);
            var dEnd = line.DistanceToPoint(in segment.End);
            segmentPoint = dStart <= dEnd ? segment.Start : segment.End;
            linePoint = line.ClosestPoint(in segmentPoint);
        }
        #endregion

        #region Line - Circle
        /// <summary>
        /// Поиск ближайших точек между прямой и окружностью.
        /// </summary>
        public static void LineCircle<TNumber>(in Line2<TNumber> line, in Circle2<TNumber> circle,
            out Vector2<TNumber> linePoint, out Vector2<TNumber> circlePoint)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var closestOnLine = line.ClosestPoint(in circle.Center);
            var dist = Vector2<TNumber>.Distance(in closestOnLine, in circle.Center);
            var radius = double.CreateChecked(circle.Radius);

            if (dist <= radius + XMathConstants<TNumber>.Epsilon)
            {
                if (dist >= radius - XMathConstants<TNumber>.Epsilon)
                {
                    linePoint = closestOnLine;
                    circlePoint = closestOnLine;
                    return;
                }

                // Прямая пересекает окружность в двух точках — берём первую точку пересечения по направлению прямой
                var dirUnit = line.Direction.Normalized;
                var halfChord = Math.Sqrt(Math.Max(0.0, (radius * radius) - (dist * dist)));
                var hitPoint = new Vector2<TNumber>(
                    TNumber.CreateChecked(double.CreateChecked(closestOnLine.X) - (double.CreateChecked(dirUnit.X) * halfChord)),
                    TNumber.CreateChecked(double.CreateChecked(closestOnLine.Y) - (double.CreateChecked(dirUnit.Y) * halfChord)));

                linePoint = hitPoint;
                circlePoint = hitPoint;
                return;
            }

            linePoint = closestOnLine;
            circlePoint = circle.ClosestPoint(in closestOnLine);
        }
        #endregion

        #region Ray - Ray
        /// <summary>
        /// Поиск ближайших точек между двумя лучами.
        /// </summary>
        public static void RayRay<TNumber>(in Ray2<TNumber> rayA, in Ray2<TNumber> rayB,
            out Vector2<TNumber> pointA, out Vector2<TNumber> pointB)
            where TNumber : unmanaged, INumber<TNumber>
        {
            if (Ray2<TNumber>.TryIntersect(in rayA, in rayB, out var intersection))
            {
                pointA = intersection;
                pointB = intersection;
                return;
            }

            var pAOnB = rayB.ClosestPoint(in rayA.Position);
            var pBOnA = rayA.ClosestPoint(in rayB.Position);

            var d1 = Vector2<TNumber>.SqrDistance(in rayA.Position, in pAOnB);
            var d2 = Vector2<TNumber>.SqrDistance(in rayB.Position, in pBOnA);

            if (d1 <= d2)
            {
                pointA = rayA.Position;
                pointB = pAOnB;
            }
            else
            {
                pointA = pBOnA;
                pointB = rayB.Position;
            }
        }
        #endregion

        #region Ray - Segment
        /// <summary>
        /// Поиск ближайших точек между лучом и отрезком.
        /// </summary>
        public static void RaySegment<TNumber>(in Ray2<TNumber> ray, in Segment2<TNumber> segment,
            out Vector2<TNumber> rayPoint, out Vector2<TNumber> segmentPoint)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var segDir = segment.Direction;
            var denom = Vector2<TNumber>.DotPerp(in ray.Direction, in segDir);
            if (Math.Abs(denom) > XMathConstants<TNumber>.ZeroTolerance)
            {
                var diff = segment.Start - ray.Position;
                var tRay = Vector2<TNumber>.DotPerp(in diff, in segDir) / denom;
                var tSeg = Vector2<TNumber>.DotPerp(in diff, in ray.Direction) / denom;

                if (tRay >= -XMathConstants<TNumber>.ZeroTolerance && tSeg is >= 0.0 and <= 1.0)
                {
                    var intersection = segment.GetPoint(tSeg);
                    rayPoint = intersection;
                    segmentPoint = intersection;
                    return;
                }
            }

            // Кандидаты: начало луча на отрезок, начало отрезка на луч, конец отрезка на луч
            var c1Seg = segment.ClosestPoint(in ray.Position);
            var d1 = Vector2<TNumber>.SqrDistance(in ray.Position, in c1Seg);

            var c2Ray = ray.ClosestPoint(in segment.Start);
            var d2 = Vector2<TNumber>.SqrDistance(in c2Ray, in segment.Start);

            var c3Ray = ray.ClosestPoint(in segment.End);
            var d3 = Vector2<TNumber>.SqrDistance(in c3Ray, in segment.End);

            if (d1 <= d2 && d1 <= d3)
            {
                rayPoint = ray.Position;
                segmentPoint = c1Seg;
            }
            else if (d2 <= d3)
            {
                rayPoint = c2Ray;
                segmentPoint = segment.Start;
            }
            else
            {
                rayPoint = c3Ray;
                segmentPoint = segment.End;
            }
        }
        #endregion

        #region Ray - Circle
        /// <summary>
        /// Поиск ближайших точек между лучом и окружностью.
        /// </summary>
        public static void RayCircle<TNumber>(in Ray2<TNumber> ray, in Circle2<TNumber> circle,
            out Vector2<TNumber> rayPoint, out Vector2<TNumber> circlePoint)
            where TNumber : unmanaged, INumber<TNumber>
        {
            if (ray.TryIntersect(in circle, out var intersection))
            {
                rayPoint = intersection;
                circlePoint = intersection;
                return;
            }

            var closestOnRay = ray.ClosestPoint(in circle.Center);
            rayPoint = closestOnRay;
            circlePoint = circle.ClosestPoint(in closestOnRay);
        }
        #endregion

        #region Segment - Segment
        /// <summary>
        /// Поиск ближайших точек между двумя отрезками.
        /// </summary>
        public static void SegmentSegment<TNumber>(in Segment2<TNumber> segment1, in Segment2<TNumber> segment2,
            out Vector2<TNumber> segment1Point, out Vector2<TNumber> segment2Point)
            where TNumber : unmanaged, INumber<TNumber>
        {
            if (Segment2<TNumber>.TryIntersect(in segment1, in segment2, out var intersection))
            {
                segment1Point = intersection;
                segment2Point = intersection;
                return;
            }
            // Проверяем 4 проекции концов одного отрезка на другой и выбираем пару с минимальным расстоянием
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
        #endregion

        #region Segment - Circle
        /// 
        /// Поиск ближайших точек между отрезком и окружностью.
        /// 
        public static void SegmentCircle<TNumber>(in Segment2<TNumber> segment, in Circle2<TNumber> circle,
        out Vector2<TNumber> segmentPoint, out Vector2<TNumber> circlePoint)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var closestOnSeg = segment.ClosestPoint(in circle.Center);
            var dist = Vector2<TNumber>.Distance(in closestOnSeg, in circle.Center);
            var radius = double.CreateChecked(circle.Radius);
            // Если отрезок пересекает окружность, ищем точку пересечения
            if (dist <= radius + XMathConstants<TNumber>.Epsilon)
            {
                var startDist = Vector2<TNumber>.Distance(in segment.Start, in circle.Center);
                var endDist = Vector2<TNumber>.Distance(in segment.End, in circle.Center);
                // Если весь отрезок строго внутри окружности — контур окружности не пересекается, берём ближайший конец
                if (startDist < radius - XMathConstants<TNumber>.Epsilon && endDist < radius - XMathConstants<TNumber>.Epsilon)
                {
                    segmentPoint = startDist >= endDist ? segment.Start : segment.End;
                    circlePoint = circle.ClosestPoint(in segmentPoint);
                    return;
                }
                // Отрезок пересекает контур окружности — находим первую точку пересечения через луч вдоль отрезка
                var segLen = segment.Length;
                if (segLen > XMathConstants<TNumber>.ZeroTolerance)
                {
                    var ray = segment.ToRay2();
                    if (ray.TryIntersect(in circle, out var hit) &&
                    Vector2<TNumber>.Distance(in segment.Start, in hit) <= segLen + XMathConstants<TNumber>.Epsilon)
                    {
                        segmentPoint = hit;
                        circlePoint = hit;
                        return;
                    }
                }
                segmentPoint = closestOnSeg;
                circlePoint = closestOnSeg;
                return;
            }
            segmentPoint = closestOnSeg;
            circlePoint = circle.ClosestPoint(in closestOnSeg);
        }
        #endregion

        #region Circle - Circle
        /// 
        /// Поиск ближайших точек между двумя окружностями.
        /// 
        public static void CircleCircle<TNumber>(in Circle2<TNumber> circleA, in Circle2<TNumber> circleB,
        out Vector2 pointA, out Vector2 pointB)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var diff = circleA.Center - circleB.Center;
            var dist = diff.Length;
            var rA = double.CreateChecked(circleA.Radius);
            var rB = double.CreateChecked(circleB.Radius);
            if (dist <= XMathConstants<TNumber>.ZeroTolerance)
            {
                pointA = new Vector2(
                TNumber.CreateChecked(TNumber.CreateChecked(circleA.Center.X) + rA),
                circleA.Center.Y);
                pointB = new Vector2(
                TNumber.CreateChecked(TNumber.CreateChecked(circleB.Center.X) + rB),
                circleB.Center.Y);
                return;
            }
            var dirX = double.CreateChecked(diff.X) / dist;
            var dirY = double.CreateChecked(diff.Y) / dist;
            pointA = new Vector2(
            TNumber.CreateChecked(TNumber.CreateChecked(circleA.Center.X) - (dirX * rA)),
            TNumber.CreateChecked(TNumber.CreateChecked(circleA.Center.Y) - (dirY * rA)));
            pointB = new Vector2(
            TNumber.CreateChecked(TNumber.CreateChecked(circleB.Center.X) + (dirX * rB)),
            TNumber.CreateChecked(TNumber.CreateChecked(circleB.Center.Y) + (dirY * rB)));
        }
        #endregion
    }
    /**@}*/
}