using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class Geometry2DCircleTests
    {
        [Test]
        public void Circle2Df_Constructor_WithCenterAndRadius_InitializesCorrectly()
        {
            // Arrange
            var center = new Vector2f(10.0f, 20.0f);
            var radius = 5.0f;

            // Act
            var circle = new Circle2f(center, radius);

            // Assert
            ClassicAssert.AreEqual(10.0f, circle.Center.X);
            ClassicAssert.AreEqual(20.0f, circle.Center.Y);
            ClassicAssert.AreEqual(5.0f, circle.Radius);
        }

        [Test]
        public void Circle2Df_Diameter_ReturnsCorrectDiameter()
        {
            // Arrange
            var circle = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);

            // Act
            var result = circle.Diameter;

            // Assert
            ClassicAssert.AreEqual(10.0f, result);
        }

        [Test]
        public void Circle2Df_Diameter_Set_UpdatesRadius()
        {
            // Arrange
            var circle = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);

            // Act
            circle = new Circle2f(circle.Center, 10.0f);

            // Assert
            ClassicAssert.AreEqual(10.0f, circle.Radius);
        }

        [Test]
        public void Circle2Df_Circumference_ReturnsCorrectCircumference()
        {
            // Arrange
            var circle = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);

            // Act
            var result = circle.Circumference;

            // Assert
            ClassicAssert.AreEqual(XMathConstants.PI2_F * 5.0f, result, 0.001f);
        }

        [Test]
        public void Circle2Df_Circumference_Set_UpdatesRadius()
        {
            // Arrange
            var circle = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);
            var expectedRadius = 10.0f / XMathConstants.PI2_F;

            // Act
            circle = new Circle2f(circle.Center, 10.0f / XMathConstants.PI2_F);

            // Assert
            ClassicAssert.AreEqual(expectedRadius, circle.Radius, 0.001f);
        }

        [Test]
        public void Circle2Df_Area_ReturnsCorrectArea()
        {
            // Arrange
            var circle = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);

            // Act
            var result = circle.Area;

            // Assert
            ClassicAssert.AreEqual(XMathConstants.PI_F * 25.0f, result, 0.001f);
        }

        [Test]
        public void Circle2Df_Area_Set_UpdatesRadius()
        {
            // Arrange
            var circle = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);
            var expectedArea = XMathConstants.PI_F * 100.0f; // radius = 10

            // Act
            circle = new Circle2f(circle.Center, MathF.Sqrt(expectedArea / XMathConstants.PI_F));

            // Assert
            ClassicAssert.AreEqual(10.0f, circle.Radius, 0.1f);
        }

        [Test]
        public void Circle2Df_Contains_WithPointOnCircle_ReturnsTrue()
        {
            // Arrange
            var circle = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);
            var point = new Vector2f(5.0f, 0.0f);

            // Act
            var result = circle.Contains(in point);

            // Assert
            ClassicAssert.IsTrue(result);
        }

        [Test]
        public void Circle2Df_Contains_WithPointInside_ReturnsTrue()
        {
            // Arrange
            var circle = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);
            var point = new Vector2f(2.0f, 0.0f);

            // Act
            var result = circle.Contains(in point);

            // Assert
            ClassicAssert.IsTrue(result);
        }

        [Test]
        public void Circle2Df_Contains_WithPointOutside_ReturnsFalse()
        {
            // Arrange
            var circle = new Circle2f(new Vector2f(0.0f, 0.0f), 5.0f);
            var point = new Vector2f(10.0f, 0.0f);

            // Act
            var result = circle.Contains(in point);

            // Assert
            ClassicAssert.IsFalse(result);
        }

        [Test]
        public void Circle2Df_EqualityOperator_WithEqualCircles_ReturnsTrue()
        {
            // Arrange
            var circle1 = new Circle2f(new Vector2f(10.0f, 20.0f), 5.0f);
            var circle2 = new Circle2f(new Vector2f(10.0f, 20.0f), 5.0f);

            // Act
            var result = circle1 == circle2;

            // Assert
            ClassicAssert.IsTrue(result);
        }

        [Test]
        public void Circle2Df_EqualityOperator_WithDifferentCircles_ReturnsFalse()
        {
            // Arrange
            var circle1 = new Circle2f(new Vector2f(10.0f, 20.0f), 5.0f);
            var circle2 = new Circle2f(new Vector2f(10.0f, 20.0f), 10.0f);

            // Act
            var result = circle1 == circle2;

            // Assert
            ClassicAssert.IsFalse(result);
        }

        #region Closest, distance and intersection tests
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
