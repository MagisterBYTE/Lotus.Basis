using System;
using System.Numerics;

using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lotus.Maths
{
    /** \addtogroup MathGeometry2D
    *@{*/
    /// <summary>
    /// Статический класс, реализующий обобщённые методы вычисления расстояний между геометрическими примитивами в 2D.
    /// </summary>
    /// <remarks>
    /// Расстояния от точки до одиночных примитивов (<c>PointLine</c>, <c>PointRay</c>, <c>PointSegment</c>, <c>PointCircle</c>)
    /// реализованы непосредственно как методы <c>DistanceToPoint</c> / <c>SignedDistance</c> соответствующих структур.
    /// </remarks>
    public static class XDistance2D
    {
        #region Line - Line
        /// <summary>
        /// Вычисление минимального расстояния между двумя прямыми.
        /// </summary>
        public static TNumber LineLine<TNumber>(in Line2<TNumber> lineA, in Line2<TNumber> lineB)
            where TNumber : unmanaged, INumber<TNumber>
        {
            if (Math.Abs(Vector2<TNumber>.DotPerp(in lineA.Direction, in lineB.Direction)) > XMathConstants<TNumber>.ZeroTolerance)
            {
                return TNumber.CreateChecked(0.0);
            }

            return lineB.DistanceToPoint(in lineA.Position);
        }
        #endregion

        #region Line - Ray
        /// <summary>
        /// Вычисление минимального расстояния между прямой и лучом.
        /// </summary>
        public static double LineRay<TNumber>(in Line2<TNumber> line, in Ray2<TNumber> ray)
            where TNumber : unmanaged, INumber<TNumber>
        {
            XClosest2.LineRay(in line, in ray, out var linePoint, out var rayPoint);
            return Vector2<TNumber>.Distance(in linePoint, in rayPoint);
        }
        #endregion

        #region Line - Segment
        /// <summary>
        /// Вычисление минимального расстояния между прямой и отрезком.
        /// </summary>
        public static double LineSegment<TNumber>(in Line2<TNumber> line, in Segment2<TNumber> segment)
            where TNumber : unmanaged, INumber<TNumber>
        {
            XClosest2.LineSegment(in line, in segment, out var linePoint, out var segmentPoint);
            return Vector2<TNumber>.Distance(in linePoint, in segmentPoint);
        }
        #endregion

        #region Line - Circle
        /// <summary>
        /// Вычисление минимального расстояния между прямой и окружностью (0, если пересекаются).
        /// </summary>
        public static TNumber LineCircle<TNumber>(in Line2<TNumber> line, in Circle2<TNumber> circle)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var zero = TNumber.CreateChecked(0);
            var dist = line.DistanceToPoint(in circle.Center) - TNumber.CreateChecked(circle.Radius);
            return dist <= zero ? zero : dist;
        }
        #endregion

        #region Ray - Ray
        /// <summary>
        /// Вычисление минимального расстояния между двумя лучами.
        /// </summary>
        public static double RayRay<TNumber>(in Ray2<TNumber> rayA, in Ray2<TNumber> rayB)
            where TNumber : unmanaged, INumber<TNumber>
        {
            XClosest2.RayRay(in rayA, in rayB, out var pointA, out var pointB);
            return Vector2<TNumber>.Distance(in pointA, in pointB);
        }
        #endregion

        #region Ray - Segment
        /// <summary>
        /// Вычисление минимального расстояния между лучом и отрезком.
        /// </summary>
        public static double RaySegment<TNumber>(in Ray2<TNumber> ray, in Segment2<TNumber> segment)
            where TNumber : unmanaged, INumber<TNumber>
        {
            XClosest2.RaySegment(in ray, in segment, out var rayPoint, out var segmentPoint);
            return Vector2<TNumber>.Distance(in rayPoint, in segmentPoint);
        }
        #endregion

        #region Ray - Circle
        /// <summary>
        /// Вычисление минимального расстояния между лучом и окружностью (0, если пересекаются).
        /// </summary>
        public static double RayCircle<TNumber>(in Ray2<TNumber> ray, in Circle2<TNumber> circle)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var dist = ray.DistanceToPoint(in circle.Center) - double.CreateChecked(circle.Radius);
            return dist <= 0.0 ? 0.0 : dist;
        }
        #endregion

        #region Segment - Segment
        /// <summary>
        /// Вычисление минимального расстояния между двумя отрезками.
        /// </summary>
        public static double SegmentSegment<TNumber>(in Segment2<TNumber> segment1, in Segment2<TNumber> segment2)
            where TNumber : unmanaged, INumber<TNumber>
        {
            XClosest2.SegmentSegment(in segment1, in segment2, out var point1, out var point2);
            return Vector2<TNumber>.Distance(in point1, in point2);
        }
        #endregion

        #region Segment - Circle
        /// <summary>
        /// Вычисление минимального расстояния между отрезком и окружностью (0, если пересекаются).
        /// </summary>
        public static TNumber SegmentCircle<TNumber>(in Segment2<TNumber> segment, in Circle2<TNumber> circle)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var zero = TNumber.CreateChecked(0.0);
            var dist = segment.DistanceToPoint(in circle.Center) - TNumber.CreateChecked(circle.Radius);
            return dist <= zero ? zero : dist;
        }
        #endregion

        #region Circle - Circle
        /// <summary>
        /// Вычисление расстояния между двумя окружностями.
        /// </summary>
        /// <returns>
        /// Положительное значение, если окружности не пересекаются;
        /// отрицательное (глубина проникновения), если пересекаются.
        /// </returns>
        public static double CircleCircle<TNumber>(in Circle2<TNumber> circleA, in Circle2<TNumber> circleB)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return Vector2<TNumber>.Distance(in circleA.Center, in circleB.Center)
                 - double.CreateChecked(circleA.Radius)
                 - double.CreateChecked(circleB.Radius);
        }
        #endregion
    }
    /**@}*/
}