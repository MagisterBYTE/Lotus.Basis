using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class Geometry2DSegmentTests
    {
        [Test]
        public void Segment2Df_Constructor_WithStartAndEnd_InitializesCorrectly()
        {
            // Arrange
            var start = new Vector2f(0.0f, 0.0f);
            var end = new Vector2f(10.0f, 0.0f);

            // Act
            var segment = new Segment2f(start, end);

            // Assert
            ClassicAssert.AreEqual(0.0f, segment.Start.X);
            ClassicAssert.AreEqual(0.0f, segment.Start.Y);
            ClassicAssert.AreEqual(10.0f, segment.End.X);
            ClassicAssert.AreEqual(0.0f, segment.End.Y);
        }

        [Test]
        public void Segment2Df_EqualityOperator_WithEqualSegments_ReturnsTrue()
        {
            // Arrange
            var segment1 = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));
            var segment2 = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));

            // Act
            var result = segment1 == segment2;

            // Assert
            ClassicAssert.IsTrue(result);
        }

        [Test]
        public void Segment2Df_EqualityOperator_WithDifferentSegments_ReturnsFalse()
        {
            // Arrange
            var segment1 = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));
            var segment2 = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(20.0f, 0.0f));

            // Act
            var result = segment1 == segment2;

            // Assert
            ClassicAssert.IsFalse(result);
        }

        [Test]
        public void Segment2Df_Location_ReturnsCenter()
        {
            // Arrange
            var segment = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 20.0f));

            // Act
            var result = segment.Center;

            // Assert
            ClassicAssert.AreEqual(5.0f, result.X);
            ClassicAssert.AreEqual(10.0f, result.Y);
        }

        [Test]
        public void Segment2Df_Direction_ReturnsCorrectDirection()
        {
            // Arrange
            var segment = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 20.0f));

            // Act
            var result = segment.Direction;

            // Assert
            ClassicAssert.AreEqual(10.0f, result.X);
            ClassicAssert.AreEqual(20.0f, result.Y);
        }

        [Test]
        public void Segment2Df_DirectionUnit_ReturnsNormalizedDirection()
        {
            // Arrange
            var segment = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(3.0f, 4.0f));

            // Act
            var result = segment.DirectionUnit;

            // Assert
            ClassicAssert.AreEqual(1.0f, result.Length, 0.001f);
            ClassicAssert.AreEqual(0.6f, result.X, 0.001f);
            ClassicAssert.AreEqual(0.8f, result.Y, 0.001f);
        }

        [Test]
        public void Segment2Df_Contains_WithPointOnSegment_ReturnsTrue()
        {
            // Arrange
            var segment = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));
            var point = new Vector2f(5.0f, 0.0f);

            // Act
            var result = segment.Contains(in point);

            // Assert
            ClassicAssert.IsTrue(result);
        }

        [Test]
        public void Segment2Df_Contains_WithPointOutside_ReturnsFalse()
        {
            // Arrange
            var segment = new Segment2f(new Vector2f(0.0f, 0.0f), new Vector2f(10.0f, 0.0f));
            var point = new Vector2f(15.0f, 0.0f);

            // Act
            var result = segment.Contains(in point);

            // Assert
            ClassicAssert.IsFalse(result);
        }

        #region Closest, distance and intersection tests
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

    }
}
