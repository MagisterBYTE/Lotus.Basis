using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class Geometry2DIntersectTests
    {
        #region PointLine Tests
        [Test]
        public void Line2f_Contains_WithPointOnLine_ReturnsTrue()
        {
            var point = new Vector2f(5.0f, 0.0f);
            var line = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));

            var result = line.Contains(in point);

            ClassicAssert.IsTrue(result);
        }

        [Test]
        public void Line2f_Contains_WithPointOffLine_ReturnsFalse()
        {
            var point = new Vector2f(5.0f, 1.0f);
            var line = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));

            var result = line.Contains(in point);

            ClassicAssert.IsFalse(result);
        }

        [Test]
        public void Line2f_SignedDistanceToPoint_WithPointOffLine_ReturnsNonZeroSide()
        {
            var point = new Vector2f(5.0f, 1.0f);
            var line = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));

            var result = line.Contains(in point);
            var side = line.SignedDistanceToPoint(in point);

            ClassicAssert.IsFalse(result);
            ClassicAssert.AreNotEqual(0, side);
        }
        #endregion

        #region PointRay Tests
        [Test]
        public void Ray2f_Contains_WithPointOnRay_ReturnsTrue()
        {
            var point = new Vector2f(5.0f, 0.0f);
            var ray = new Ray2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));

            var result = ray.Contains(in point);

            ClassicAssert.IsTrue(result);
        }

        [Test]
        public void Ray2f_Contains_WithPointBehindRay_ReturnsFalse()
        {
            var point = new Vector2f(-5.0f, 0.0f);
            var ray = new Ray2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));

            var result = ray.Contains(in point);

            ClassicAssert.IsFalse(result);
        }
        #endregion

        #region PointSegment Tests
        [Test]
        public void Segment2f_Contains_WithPointOnSegment_ReturnsTrue()
        {
            var point = new Vector2f(5.0f, 0.0f);
            var segment = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));

            var result = segment.Contains(in point);

            ClassicAssert.IsTrue(result);
        }

        [Test]
        public void Segment2f_Contains_WithPointOutsideSegment_ReturnsFalse()
        {
            var point = new Vector2f(15.0f, 0.0f);
            var segment = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));

            var result = segment.Contains(in point);

            ClassicAssert.IsFalse(result);
        }

        [Test]
        public void Segment2f_Contains_WithStartEndAndPointOnSegment_ReturnsTrue()
        {
            var start = new Vector2f(0.0f, 0.0f);
            var end = new Vector2f(10.0f, 0.0f);
            var point = new Vector2f(5.0f, 0.0f);
            var segment = new Segment2f(start, end);

            var result = segment.Contains(in point);

            ClassicAssert.IsTrue(result);
        }
        #endregion

        #region PointCircle Tests
        [Test]
        public void Circle2f_IsOnCircumference_WithPointOnCircle_ReturnsTrue()
        {
            var point = new Vector2f(5.0f, 0.0f);
            var circle = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);

            var result = circle.IsOnCircumference(in point);

            ClassicAssert.IsTrue(result);
        }

        [Test]
        public void Circle2f_Contains_WithPointInsideCircle_ReturnsTrue()
        {
            var point = new Vector2f(2.0f, 0.0f);
            var circle = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);

            var result = circle.Contains(in point);

            ClassicAssert.IsTrue(result);
        }

        [Test]
        public void Circle2f_Contains_WithPointOutsideCircle_ReturnsFalse()
        {
            var point = new Vector2f(10.0f, 0.0f);
            var circle = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);

            var result = circle.Contains(in point);

            ClassicAssert.IsFalse(result);
        }
        #endregion

        #region LineLine Tests
        [Test]
        public void Line2f_TryIntersect_WithIntersectingLines_ReturnsTrue()
        {
            var lineA = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));
            var lineB = new Line2f(new Vector2f(5.0f, -5.0f), new Vector2f(0.0f, 1.0f));

            var result = Line2f.TryIntersect(in lineA, in lineB, out _);

            ClassicAssert.IsTrue(result);
        }

        [Test]
        public void Line2f_TryIntersect_WithParallelLines_ReturnsFalse()
        {
            var lineA = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));
            var lineB = new Line2f(new Vector2f(0.0f, 5.0f), new Vector2f(1.0f, 0.0f));

            var result = Line2f.TryIntersect(in lineA, in lineB, out Vector2f _);

            ClassicAssert.IsFalse(result);
        }

        [Test]
        public void Line2f_TryIntersect_WithHit_ReturnsCorrectIntersectionPoint()
        {
            var lineA = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));
            var lineB = new Line2f(new Vector2f(5.0f, -5.0f), new Vector2f(0.0f, 1.0f));

            var result = Line2f.TryIntersect(in lineA, in lineB, out TIntersectHit2D<float> hit);

            ClassicAssert.IsTrue(result);
            ClassicAssert.AreEqual(TIntersectType2D.Point, hit.IntersectType);
            ClassicAssert.AreEqual(5.0f, hit.Point1.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, hit.Point1.Y, 0.1f);
        }

        [Test]
        public void Line2f_TryIntersect_WithCollinearLines_ReturnsParallel()
        {
            var lineA = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));
            var lineB = new Line2f(new Vector2f(5.0f, 0.0f), new Vector2f(1.0f, 0.0f));

            var result = Line2f.TryIntersect(in lineA, in lineB, out TIntersectHit2D<float> hit);

            ClassicAssert.IsTrue(result);
            ClassicAssert.AreEqual(TIntersectType2D.Parallel, hit.IntersectType);
        }
        #endregion

        #region RayToRay Tests
        [Test]
        public void Ray2f_RayToRay_WithIntersectingRays_ReturnsPoint()
        {
            var rayPos1 = new Vector2f(0.0f, 0.0f);
            var rayDir1 = new Vector2f(1.0f, 0.0f);
            var rayPos2 = new Vector2f(5.0f, -5.0f);
            var rayDir2 = new Vector2f(0.0f, 1.0f);

            var result = Ray2f.RayToRay(in rayPos1, in rayDir1, in rayPos2, in rayDir2, out var hit);

            ClassicAssert.AreEqual(TIntersectType2D.Point, result);
            ClassicAssert.AreEqual(5.0f, hit.Point1.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, hit.Point1.Y, 0.1f);
        }

        [Test]
        public void Ray2f_RayToRay_WithNonIntersectingRays_ReturnsNone()
        {
            var rayPos1 = new Vector2f(0.0f, 0.0f);
            var rayDir1 = new Vector2f(1.0f, 0.0f);
            var rayPos2 = new Vector2f(5.0f, 5.0f);
            var rayDir2 = new Vector2f(0.0f, 1.0f);

            var result = Ray2f.RayToRay(in rayPos1, in rayDir1, in rayPos2, in rayDir2, out _);

            ClassicAssert.AreEqual(TIntersectType2D.None, result);
        }

        [Test]
        public void Ray2f_RayToRay_WithParallelRays_ReturnsParallel()
        {
            var rayPos1 = new Vector2f(0.0f, 0.0f);
            var rayDir1 = new Vector2f(1.0f, 0.0f);
            var rayPos2 = new Vector2f(0.0f, 5.0f);
            var rayDir2 = new Vector2f(1.0f, 0.0f);

            var result = Ray2f.RayToRay(in rayPos1, in rayDir1, in rayPos2, in rayDir2, out _);

            ClassicAssert.AreEqual(TIntersectType2D.Parallel, result);
        }
        #endregion

        #region SegmentToSegment Tests
        [Test]
        public void Segment2f_TryIntersect_WithIntersectingSegments_ReturnsTrue()
        {
            var segment1 = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));
            var segment2 = new Segment2f(new Vector2f(5.0f, -5.0f), new Vector2f(5.0f, 5.0f));

            var result = Segment2f.TryIntersect(in segment1, in segment2, out Vector2f _);

            ClassicAssert.IsTrue(result);
        }

        [Test]
        public void Segment2f_TryIntersect_WithNonIntersectingSegments_ReturnsFalse()
        {
            var segment1 = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));
            var segment2 = new Segment2f(new Vector2f(15.0f, -5.0f), new Vector2f(15.0f, 5.0f));

            var result = Segment2f.TryIntersect(in segment1, in segment2, out Vector2f _);

            ClassicAssert.IsFalse(result);
        }

        [Test]
        public void Segment2f_TryIntersect_WithOverlappingSegments_ReturnsTrue()
        {
            var segment1 = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));
            var segment2 = new Segment2f(new Vector2f(5.0f, 0.0f), new Vector2f(15.0f, 0.0f));

            var result = Segment2f.TryIntersect(in segment1, in segment2, out TIntersectHit2D<float> hit);

            ClassicAssert.IsTrue(result);
            ClassicAssert.AreEqual(TIntersectType2D.Segment, hit.IntersectType);
        }

        [Test]
        public void Segment2f_TryIntersect_WithParallelSegments_ReturnsFalse()
        {
            var segment1 = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));
            var segment2 = new Segment2f(new Vector2f(0.0f, 5.0f), new Vector2f(10.0f, 5.0f));

            var result = Segment2f.TryIntersect(in segment1, in segment2, out TIntersectHit2D<float> _);

            ClassicAssert.IsFalse(result);
        }
        #endregion

        #region CircleCircle Tests
        [Test]
        public void Circle2f_IntersectsWith_WithIntersectingCircles_ReturnsTrue()
        {
            var circleA = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);
            var circleB = new Circle2f(new Vector2f(8.0f, 0.0f), 5.0f);

            var result = circleA.IntersectsWith(in circleB);

            ClassicAssert.IsTrue(result);
        }

        [Test]
        public void Circle2f_IntersectsWith_WithNonIntersectingCircles_ReturnsFalse()
        {
            var circleA = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);
            var circleB = new Circle2f(new Vector2f(20.0f, 0.0f), 5.0f);

            var result = circleA.IntersectsWith(in circleB);

            ClassicAssert.IsFalse(result);
        }

        [Test]
        public void Circle2f_IntersectsWith_WithTouchingCircles_ReturnsTrue()
        {
            var circleA = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);
            var circleB = new Circle2f(new Vector2f(10.0f, 0.0f), 5.0f);

            var result = circleA.IntersectsWith(in circleB);

            ClassicAssert.IsTrue(result);
        }
        #endregion
    }
}
