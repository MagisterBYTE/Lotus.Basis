using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class Geometry2DLineTests
    {
        [Test]
        public void Line2Df_Constructor_WithPositionAndDirection_InitializesCorrectly()
        {
            // Arrange
            var position = new Vector2f(10.0f, 20.0f);
            var direction = new Vector2f(1.0f, 0.0f);

            // Act
            var line = new Line2f(position, direction);

            // Assert
            ClassicAssert.AreEqual(10.0f, line.Position.X);
            ClassicAssert.AreEqual(20.0f, line.Position.Y);
            ClassicAssert.AreEqual(1.0f, line.Direction.X);
            ClassicAssert.AreEqual(0.0f, line.Direction.Y);
        }

        [Test]
        public void Line2Df_GetPoint_ReturnsCorrectPoint()
        {
            // Arrange
            var line = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));
            var position = 5.0f;

            // Act
            var result = line.GetPoint(position);

            // Assert
            ClassicAssert.AreEqual(5.0f, result.X);
            ClassicAssert.AreEqual(0.0f, result.Y);
        }

        [Test]
        public void Line2Df_GetPoint_WithNegativePosition_ReturnsCorrectPoint()
        {
            // Arrange
            var line = new Line2f(new Vector2f(10.0f, 20.0f), new Vector2f(1.0f, 0.0f));
            var position = -5.0f;

            // Act
            var result = line.GetPoint(position);

            // Assert
            ClassicAssert.AreEqual(5.0f, result.X);
            ClassicAssert.AreEqual(20.0f, result.Y);
        }

        [Test]
        public void Line2Df_SetFromPoint_SetsCorrectPositionAndDirection()
        {
            // Arrange
            var line = new Line2f();
            var startPoint = new Vector2f(0.0f, 0.0f);
            var endPoint = new Vector2f(10.0f, 0.0f);

            // Act
            line = new Line2f(startPoint, (endPoint - startPoint).Normalized);

            // Assert
            ClassicAssert.AreEqual(0.0f, line.Position.X);
            ClassicAssert.AreEqual(0.0f, line.Position.Y);
            ClassicAssert.AreEqual(1.0f, line.Direction.X, 0.001f);
            ClassicAssert.AreEqual(0.0f, line.Direction.Y, 0.001f);
        }

        [Test]
        public void Line2Df_EqualityOperator_WithEqualLines_ReturnsTrue()
        {
            // Arrange
            var line1 = new Line2f(new Vector2f(10.0f, 20.0f), new Vector2f(1.0f, 0.0f));
            var line2 = new Line2f(new Vector2f(10.0f, 20.0f), new Vector2f(1.0f, 0.0f));

            // Act
            var result = line1 == line2;

            // Assert
            ClassicAssert.IsTrue(result);
        }

        [Test]
        public void Line2Df_EqualityOperator_WithDifferentLines_ReturnsFalse()
        {
            // Arrange
            var line1 = new Line2f(new Vector2f(10.0f, 20.0f), new Vector2f(1.0f, 0.0f));
            var line2 = new Line2f(new Vector2f(10.0f, 20.0f), new Vector2f(0.0f, 1.0f));

            // Act
            var result = line1 == line2;

            // Assert
            ClassicAssert.IsFalse(result);
        }

        [Test]
        public void Line2Df_XAxis_IsCorrect()
        {
            // Arrange & Act
            var xAxis = Line2f.XAxis;

            // Assert
            ClassicAssert.AreEqual(0.0f, xAxis.Position.X);
            ClassicAssert.AreEqual(0.0f, xAxis.Position.Y);
            ClassicAssert.AreEqual(1.0f, xAxis.Direction.X);
            ClassicAssert.AreEqual(0.0f, xAxis.Direction.Y);
        }

        [Test]
        public void Line2Df_YAxis_IsCorrect()
        {
            // Arrange & Act
            var yAxis = Line2f.YAxis;

            // Assert
            ClassicAssert.AreEqual(0.0f, yAxis.Position.X);
            ClassicAssert.AreEqual(0.0f, yAxis.Position.Y);
            ClassicAssert.AreEqual(0.0f, yAxis.Direction.X);
            ClassicAssert.AreEqual(1.0f, yAxis.Direction.Y);
        }

        #region Closest, distance and intersection tests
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

        [Test]
        public void Line2f_Distance_WithIntersectingSegment_ReturnsZero()
        {
            var line = new Line2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));
            var segment = new Segment2f(new Vector2f(5.0f, -5.0f), new Vector2f(5.0f, 5.0f));

            var result = Line2f.Distance(in line, in segment);

            ClassicAssert.AreEqual(0.0f, result, 0.1f);
        }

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

    }
}
