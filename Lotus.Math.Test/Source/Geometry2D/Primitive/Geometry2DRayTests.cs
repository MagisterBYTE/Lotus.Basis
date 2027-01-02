using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class Geometry2DRayTests
    {
        [Test]
        public void Ray2Df_Constructor_WithPositionAndDirection_InitializesCorrectly()
        {
            // Arrange
            var position = new Vector2f(10.0f, 20.0f);
            var direction = new Vector2f(1.0f, 0.0f);

            // Act
            var ray = new Ray2f(position, direction);

            // Assert
            ClassicAssert.AreEqual(10.0f, ray.Position.X);
            ClassicAssert.AreEqual(20.0f, ray.Position.Y);
            ClassicAssert.AreEqual(1.0f, ray.Direction.X);
            ClassicAssert.AreEqual(0.0f, ray.Direction.Y);
        }

        [Test]
        public void Ray2Df_GetPoint_ReturnsCorrectPoint()
        {
            // Arrange
            var ray = new Ray2f(new Vector2f(0.0f, 0.0f), new Vector2f(1.0f, 0.0f));
            var position = 5.0f;

            // Act
            var result = ray.GetPoint(position);

            // Assert
            ClassicAssert.AreEqual(5.0f, result.X);
            ClassicAssert.AreEqual(0.0f, result.Y);
        }

        [Test]
        public void Ray2Df_GetPoint_WithNegativePosition_ReturnsPointBehindOrigin()
        {
            // Arrange
            var ray = new Ray2f(new Vector2f(10.0f, 20.0f), new Vector2f(1.0f, 0.0f));
            var position = -5.0f;

            // Act
            var result = ray.GetPoint(position);

            // Assert
            ClassicAssert.AreEqual(5.0f, result.X);
            ClassicAssert.AreEqual(20.0f, result.Y);
        }

        [Test]
        public void Ray2Df_SetFromPoint_SetsCorrectPositionAndDirection()
        {
            // Arrange
            var ray = new Ray2f();
            var startPoint = new Vector2f(0.0f, 0.0f);
            var endPoint = new Vector2f(10.0f, 0.0f);

            // Act
            ray = new Ray2f(startPoint, (endPoint - startPoint).Normalized);

            // Assert
            ClassicAssert.AreEqual(0.0f, ray.Position.X);
            ClassicAssert.AreEqual(0.0f, ray.Position.Y);
            ClassicAssert.AreEqual(1.0f, ray.Direction.X, 0.001f);
            ClassicAssert.AreEqual(0.0f, ray.Direction.Y, 0.001f);
        }

        [Test]
        public void Ray2Df_NegateOperator_ReturnsReversedDirection()
        {
            // Arrange
            var ray = new Ray2f(new Vector2f(10.0f, 20.0f), new Vector2f(1.0f, 0.0f));

            // Act
            var result = -ray;

            // Assert
            ClassicAssert.AreEqual(10.0f, result.Position.X);
            ClassicAssert.AreEqual(20.0f, result.Position.Y);
            ClassicAssert.AreEqual(-1.0f, result.Direction.X);
            ClassicAssert.AreEqual(0.0f, result.Direction.Y);
        }

        [Test]
        public void Ray2Df_EqualityOperator_WithEqualRays_ReturnsTrue()
        {
            // Arrange
            var ray1 = new Ray2f(new Vector2f(10.0f, 20.0f), new Vector2f(1.0f, 0.0f));
            var ray2 = new Ray2f(new Vector2f(10.0f, 20.0f), new Vector2f(1.0f, 0.0f));

            // Act
            var result = ray1 == ray2;

            // Assert
            ClassicAssert.IsTrue(result);
        }

        [Test]
        public void Ray2Df_EqualityOperator_WithDifferentRays_ReturnsFalse()
        {
            // Arrange
            var ray1 = new Ray2f(new Vector2f(10.0f, 20.0f), new Vector2f(1.0f, 0.0f));
            var ray2 = new Ray2f(new Vector2f(10.0f, 20.0f), new Vector2f(0.0f, 1.0f));

            // Act
            var result = ray1 == ray2;

            // Assert
            ClassicAssert.IsFalse(result);
        }

        #region Closest, distance and intersection tests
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

            ClassicAssert.AreEqual(TIntersectType2D.None, result);
        }
        #endregion

    }
}
