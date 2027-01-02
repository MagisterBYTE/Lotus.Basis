using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class Geometry2DDistanceTests
    {
        #region PointLine Tests
        [Test]
        public void Line2f_DistanceToPoint_WithPointOnLine_ReturnsZero()
        {
            var point = new Vector2f(5.0f, 0.0f);
            var line = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));

            var result = line.DistanceToPoint(in point);

            ClassicAssert.AreEqual(0.0f, result, 0.001f);
        }

        [Test]
        public void Line2f_DistanceToPoint_WithPointOffLine_ReturnsCorrectDistance()
        {
            var point = new Vector2f(5.0f, 3.0f);
            var line = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));

            var result = line.DistanceToPoint(in point);

            ClassicAssert.AreEqual(3.0f, result, 0.1f);
        }

        [Test]
        public void Line2f_DistanceToPoint_WithPointAndLineComponents_ReturnsCorrectDistance()
        {
            var point = new Vector2f(5.0f, 3.0f);
            var linePos = new Vector2f(0.0f, 0.0f);
            var lineDir = new Vector2f(1.0f, 0.0f);
            var line = new Line2f(linePos, lineDir);

            var result = line.DistanceToPoint(in point);

            ClassicAssert.AreEqual(3.0f, result, 0.1f);
        }
        #endregion

        #region PointRay Tests
        [Test]
        public void Ray2f_DistanceToPoint_WithPointOnRay_ReturnsZero()
        {
            var point = new Vector2f(5.0f, 0.0f);
            var ray = new Ray2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));

            var result = ray.DistanceToPoint(in point);

            ClassicAssert.AreEqual(0.0f, result, 0.001f);
        }

        [Test]
        public void Ray2f_DistanceToPoint_WithPointBehindRay_ReturnsDistanceToOrigin()
        {
            var point = new Vector2f(-5.0f, 3.0f);
            var ray = new Ray2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));

            var result = ray.DistanceToPoint(in point);

            var expectedDistance = new Vector2f(-5.0f, 3.0f).Length;
            ClassicAssert.AreEqual(expectedDistance, result, 0.1f);
        }
        #endregion

        #region PointSegment Tests
        [Test]
        public void Segment2f_DistanceToPoint_WithPointOnSegment_ReturnsZero()
        {
            var point = new Vector2f(5.0f, 0.0f);
            var segment = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));

            var result = segment.DistanceToPoint(in point);

            ClassicAssert.AreEqual(0.0f, result, 0.001f);
        }

        [Test]
        public void Segment2f_DistanceToPoint_WithPointOutsideSegment_ReturnsDistanceToEndpoint()
        {
            var point = new Vector2f(15.0f, 0.0f);
            var segment = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));

            var result = segment.DistanceToPoint(in point);

            ClassicAssert.AreEqual(5.0f, result, 0.1f);
        }

        [Test]
        public void Segment2f_DistanceToPoint_WithPointPerpendicularToSegment_ReturnsCorrectDistance()
        {
            var point = new Vector2f(5.0f, 3.0f);
            var segment = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));

            var result = segment.DistanceToPoint(in point);

            ClassicAssert.AreEqual(3.0f, result, 0.1f);
        }
        #endregion

        #region PointCircle Tests
        [Test]
        public void Circle2f_SignedDistance_WithPointOnCircle_ReturnsZero()
        {
            var point = new Vector2f(5.0f, 0.0f);
            var circle = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);

            var result = circle.SignedDistance(in point);

            ClassicAssert.AreEqual(0.0f, result, 0.1f);
        }

        [Test]
        public void Circle2f_SignedDistance_WithPointInsideCircle_ReturnsNegativeDistance()
        {
            var point = new Vector2f(2.0f, 0.0f);
            var circle = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);

            var result = circle.SignedDistance(in point);

            ClassicAssert.AreEqual(-3.0f, result, 0.1f);
        }

        [Test]
        public void Circle2f_SignedDistance_WithPointOutsideCircle_ReturnsPositiveDistance()
        {
            var point = new Vector2f(10.0f, 0.0f);
            var circle = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);

            var result = circle.SignedDistance(in point);

            ClassicAssert.AreEqual(5.0f, result, 0.1f);
        }
        #endregion

        #region LineLine Tests
        [Test]
        public void Line2f_Distance_WithIntersectingLines_ReturnsZero()
        {
            var lineA = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));
            var lineB = new Line2f(new Vector2f(5.0f, -5.0f), new Vector2f(0.0f, 1.0f));

            var result = Line2f.Distance(in lineA, in lineB);

            ClassicAssert.AreEqual(0.0f, result, 0.1f);
        }

        [Test]
        public void Line2f_Distance_WithParallelLines_ReturnsCorrectDistance()
        {
            var lineA = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));
            var lineB = new Line2f(new Vector2f(0.0f, 5.0f), new Vector2f(1.0f, 0.0f));

            var result = Line2f.Distance(in lineA, in lineB);

            ClassicAssert.AreEqual(5.0f, result, 0.1f);
        }
        #endregion

        #region LineRay Tests
        [Test]
        public void Line2f_Distance_WithIntersectingRay_ReturnsZero()
        {
            var line = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));
            var ray = new Ray2f(new Vector2f(5.0f, -5.0f), new Vector2f(0.0f, 1.0f));

            var result = Line2f.Distance(in line, in ray);

            ClassicAssert.AreEqual(0.0f, result, 0.1f);
        }

        [Test]
        public void Line2f_Distance_WithNonIntersectingRay_ReturnsCorrectDistance()
        {
            var line = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));
            var ray = new Ray2f(new Vector2f(5.0f, 5.0f), new Vector2f(0.0f, 1.0f));

            var result = Line2f.Distance(in line, in ray);

            ClassicAssert.AreEqual(5.0f, result, 0.1f);
        }
        #endregion

        #region LineSegment Tests
        [Test]
        public void Line2f_Distance_WithIntersectingSegment_ReturnsZero()
        {
            var line = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));
            var segment = new Segment2f(new Vector2f(5.0f, -5.0f), new Vector2f(5.0f, 5.0f));

            var result = Line2f.Distance(in line, in segment);

            ClassicAssert.AreEqual(0.0f, result, 0.1f);
        }
        #endregion

        #region RayRay Tests
        [Test]
        public void Ray2f_Distance_WithIntersectingRays_ReturnsZero()
        {
            var rayA = new Ray2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));
            var rayB = new Ray2f(new Vector2f(5.0f, -5.0f), new Vector2f(0.0f, 1.0f));

            var result = Ray2f.Distance(in rayA, in rayB);

            ClassicAssert.AreEqual(0.0f, result, 0.1f);
        }

        [Test]
        public void Ray2f_Distance_WithParallelRays_ReturnsCorrectDistance()
        {
            var rayA = new Ray2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));
            var rayB = new Ray2f(new Vector2f(0.0f, 5.0f), new Vector2f(1.0f, 0.0f));

            var result = Ray2f.Distance(in rayA, in rayB);

            ClassicAssert.AreEqual(5.0f, result, 0.1f);
        }
        #endregion

        #region SegmentSegment Tests
        [Test]
        public void Segment2f_Distance_WithIntersectingSegments_ReturnsZero()
        {
            var segment1 = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));
            var segment2 = new Segment2f(new Vector2f(5.0f, -5.0f), new Vector2f(5.0f, 5.0f));

            var result = Segment2f.Distance(in segment1, in segment2);

            ClassicAssert.AreEqual(0.0f, result, 0.1f);
        }

        [Test]
        public void Segment2f_Distance_WithNonIntersectingSegments_ReturnsCorrectDistance()
        {
            var segment1 = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));
            var segment2 = new Segment2f(new Vector2f(15.0f, 5.0f), new Vector2f(20.0f, 5.0f));

            var result = Segment2f.Distance(in segment1, in segment2);

            ClassicAssert.Greater(result, 0.0f);
        }
        #endregion

        #region CircleCircle Tests
        [Test]
        public void Circle2f_Distance_WithIntersectingCircles_ReturnsNegativeDistance()
        {
            var circleA = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);
            var circleB = new Circle2f(new Vector2f(8.0f, 0.0f), 5.0f);

            var result = Circle2f.Distance(in circleA, in circleB);

            ClassicAssert.Less(result, 0.0f);
        }

        [Test]
        public void Circle2f_Distance_WithNonIntersectingCircles_ReturnsPositiveDistance()
        {
            var circleA = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);
            var circleB = new Circle2f(new Vector2f(20.0f, 0.0f), 5.0f);

            var result = Circle2f.Distance(in circleA, in circleB);

            ClassicAssert.AreEqual(10.0f, result, 0.1f);
        }

        [Test]
        public void Circle2f_Distance_WithTouchingCircles_ReturnsZero()
        {
            var circleA = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);
            var circleB = new Circle2f(new Vector2f(10.0f, 0.0f), 5.0f);

            var result = Circle2f.Distance(in circleA, in circleB);

            ClassicAssert.AreEqual(0.0f, result, 0.1f);
        }
        #endregion
    }
}
