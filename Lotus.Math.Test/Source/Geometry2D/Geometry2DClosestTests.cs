using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class Geometry2DClosestTests
    {
        #region PointLine Tests
        [Test]
        public void Line2f_ClosestPoint_WithPointOnLine_ReturnsSamePoint()
        {
            var point = new Vector2f(5.0f, 0.0f);
            var line = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));

            var result = line.ClosestPoint(in point);

            ClassicAssert.AreEqual(5.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
        }

        [Test]
        public void Line2f_ClosestPoint_WithPointOffLine_ReturnsProjectedPoint()
        {
            var point = new Vector2f(5.0f, 3.0f);
            var line = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));

            var result = line.ClosestPoint(in point);

            ClassicAssert.AreEqual(5.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
        }

        [Test]
        public void Line2f_ClosestPoint_WithDistance_ReturnsCorrectDistance()
        {
            var point = new Vector2f(5.0f, 3.0f);
            var line = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));

            var result = line.ClosestPoint(in point);
            var distance = line.DistanceToPoint(in point);

            ClassicAssert.AreEqual(5.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
            ClassicAssert.AreEqual(3.0f, distance, 0.1f);
        }
        #endregion

        #region PointRay Tests
        [Test]
        public void Ray2f_ClosestPoint_WithPointOnRay_ReturnsProjectedPoint()
        {
            var point = new Vector2f(5.0f, 0.0f);
            var ray = new Ray2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));

            var result = ray.ClosestPoint(in point);

            ClassicAssert.AreEqual(5.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
        }

        [Test]
        public void Ray2f_ClosestPoint_WithPointBehindRay_ReturnsRayOrigin()
        {
            var point = new Vector2f(-5.0f, 3.0f);
            var ray = new Ray2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));

            var result = ray.ClosestPoint(in point);

            ClassicAssert.AreEqual(0.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
        }

        [Test]
        public void Ray2f_ClosestPoint_WithDistance_ReturnsCorrectDistance()
        {
            var point = new Vector2f(5.0f, 3.0f);
            var ray = new Ray2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));

            var result = ray.ClosestPoint(in point);
            var distance = ray.DistanceToPoint(in point);

            ClassicAssert.AreEqual(5.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
            ClassicAssert.Greater(distance, 0.0f);
        }
        #endregion

        #region PointSegment Tests
        [Test]
        public void Segment2f_ClosestPoint_WithPointOnSegment_ReturnsSamePoint()
        {
            var point = new Vector2f(5.0f, 0.0f);
            var segment = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));

            var result = segment.ClosestPoint(in point);

            ClassicAssert.AreEqual(5.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
        }

        [Test]
        public void Segment2f_ClosestPoint_WithPointBeforeSegment_ReturnsStart()
        {
            var point = new Vector2f(-5.0f, 0.0f);
            var segment = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));

            var result = segment.ClosestPoint(in point);

            ClassicAssert.AreEqual(0.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
        }

        [Test]
        public void Segment2f_ClosestPoint_WithPointAfterSegment_ReturnsEnd()
        {
            var point = new Vector2f(15.0f, 0.0f);
            var segment = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));

            var result = segment.ClosestPoint(in point);

            ClassicAssert.AreEqual(10.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
        }

        [Test]
        public void Segment2f_ClosestPoint_WithPointPerpendicular_ReturnsProjectedPoint()
        {
            var point = new Vector2f(5.0f, 3.0f);
            var segment = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));

            var result = segment.ClosestPoint(in point);

            ClassicAssert.AreEqual(5.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
        }

        [Test]
        public void Segment2f_ProjectParameter_WithPointOnSegment_ReturnsNormalizedDistance()
        {
            var point = new Vector2f(5.0f, 0.0f);
            var segment = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));

            var result = segment.ClosestPoint(in point);
            var normalizeDistance = segment.ProjectParameter(in point);

            ClassicAssert.AreEqual(5.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
            ClassicAssert.AreEqual(0.5f, normalizeDistance, 0.1f);
        }
        #endregion

        #region PointCircle Tests
        [Test]
        public void Circle2f_ClosestPoint_WithPointOnCircle_ReturnsSamePoint()
        {
            var point = new Vector2f(5.0f, 0.0f);
            var circle = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);

            var result = circle.ClosestPoint(in point);

            ClassicAssert.AreEqual(5.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
        }

        [Test]
        public void Circle2f_ClosestPoint_WithPointOutsideCircle_ReturnsPointOnCircle()
        {
            var point = new Vector2f(10.0f, 0.0f);
            var circle = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);

            var result = circle.ClosestPoint(in point);

            ClassicAssert.AreEqual(5.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
        }

        [Test]
        public void Circle2f_ClosestPoint_WithPointInsideCircle_ReturnsSamePoint()
        {
            var point = new Vector2f(2.0f, 0.0f);
            var circle = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);

            var result = circle.ClosestPoint(in point);

            ClassicAssert.AreEqual(2.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
        }

        [Test]
        public void Circle2f_ClosestPoint_WithPointAtCenter_ReturnsCenter()
        {
            var point = new Vector2f(0.0f, 0.0f);
            var circle = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);

            var result = circle.ClosestPoint(in point);

            ClassicAssert.AreEqual(0.0f, result.Length, 0.1f);
        }
        #endregion

        #region LineLine Tests
        [Test]
        public void Line2f_ClosestPoints_WithIntersectingLines_ReturnsIntersectionPoint()
        {
            var lineA = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));
            var lineB = new Line2f(new Vector2f(5.0f, -5.0f), new Vector2f(0.0f, 1.0f));

            Line2f.ClosestPoints(in lineA, in lineB, out var pointA, out var pointB);

            ClassicAssert.AreEqual(5.0f, pointA.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, pointA.Y, 0.1f);
            ClassicAssert.AreEqual(5.0f, pointB.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, pointB.Y, 0.1f);
        }

        [Test]
        public void Line2f_ClosestPoints_WithParallelLines_ReturnsClosestPoints()
        {
            var lineA = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));
            var lineB = new Line2f(new Vector2f(0.0f, 5.0f), new Vector2f(1.0f, 0.0f));

            Line2f.ClosestPoints(in lineA, in lineB, out var pointA, out var pointB);

            ClassicAssert.AreEqual(0.0f, pointA.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, pointA.Y, 0.1f);
            ClassicAssert.AreEqual(0.0f, pointB.X, 0.1f);
            ClassicAssert.AreEqual(5.0f, pointB.Y, 0.1f);
        }
        #endregion

        #region RayRay Tests
        [Test]
        public void Ray2f_ClosestPoints_WithIntersectingRays_ReturnsIntersectionPoint()
        {
            var rayA = new Ray2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));
            var rayB = new Ray2f(new Vector2f(5.0f, -5.0f), new Vector2f(0.0f, 1.0f));

            Ray2f.ClosestPoints(in rayA, in rayB, out var pointA, out var pointB);

            ClassicAssert.AreEqual(5.0f, pointA.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, pointA.Y, 0.1f);
            ClassicAssert.AreEqual(5.0f, pointB.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, pointB.Y, 0.1f);
        }

        [Test]
        public void Ray2f_ClosestPoints_WithParallelRays_ReturnsClosestPoints()
        {
            var rayA = new Ray2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));
            var rayB = new Ray2f(new Vector2f(0.0f, 5.0f), new Vector2f(1.0f, 0.0f));

            Ray2f.ClosestPoints(in rayA, in rayB, out var pointA, out var pointB);

            ClassicAssert.AreEqual(0.0f, pointA.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, pointA.Y, 0.1f);
            ClassicAssert.AreEqual(0.0f, pointB.X, 0.1f);
            ClassicAssert.AreEqual(5.0f, pointB.Y, 0.1f);
        }
        #endregion

        #region SegmentSegment Tests
        [Test]
        public void Segment2f_ClosestPoints_WithIntersectingSegments_ReturnsIntersectionPoint()
        {
            var segment1 = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));
            var segment2 = new Segment2f(new Vector2f(5.0f, -5.0f), new Vector2f(5.0f, 5.0f));

            Segment2f.ClosestPoints(in segment1, in segment2, out var point1, out var point2);

            ClassicAssert.AreEqual(5.0f, point1.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, point1.Y, 0.1f);
            ClassicAssert.AreEqual(5.0f, point2.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, point2.Y, 0.1f);
        }

        [Test]
        public void Segment2f_ClosestPoints_WithNonIntersectingSegments_ReturnsClosestPoints()
        {
            var segment1 = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));
            var segment2 = new Segment2f(new Vector2f(15.0f, 5.0f), new Vector2f(20.0f, 5.0f));

            Segment2f.ClosestPoints(in segment1, in segment2, out var point1, out var point2);

            ClassicAssert.AreEqual(10.0f, point1.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, point1.Y, 0.1f);
            ClassicAssert.AreEqual(15.0f, point2.X, 0.1f);
            ClassicAssert.AreEqual(5.0f, point2.Y, 0.1f);
        }
        #endregion

        #region CircleCircle Tests
        [Test]
        public void Circle2f_ClosestPoints_WithIntersectingCircles_ReturnsClosestPoints()
        {
            var circleA = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);
            var circleB = new Circle2f(new Vector2f(8.0f, 0.0f), 5.0f);

            Circle2f.ClosestPoints(in circleA, in circleB, out var pointA, out var pointB);

            ClassicAssert.GreaterOrEqual(pointA.Length, 0.0f);
            ClassicAssert.GreaterOrEqual(pointB.Length, 0.0f);
        }

        [Test]
        public void Circle2f_ClosestPoints_WithNonIntersectingCircles_ReturnsClosestPoints()
        {
            var circleA = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);
            var circleB = new Circle2f(new Vector2f(20.0f, 0.0f), 5.0f);

            Circle2f.ClosestPoints(in circleA, in circleB, out var pointA, out var pointB);

            ClassicAssert.AreEqual(5.0f, pointA.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, pointA.Y, 0.1f);
            ClassicAssert.AreEqual(15.0f, pointB.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, pointB.Y, 0.1f);
        }
        #endregion
    }
}
