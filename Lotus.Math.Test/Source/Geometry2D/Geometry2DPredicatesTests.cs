using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class Geometry2DPredicatesTests
    {
        #region Orient2D
        [Test]
        public void XIntersect2D_Orient2D_WithCounterClockwise_ReturnsPositive()
        {
            // Arrange
            var a = new Vector2D(0, 0);
            var b = new Vector2D(1, 0);
            var c = new Vector2D(0, 1);

            // Act
            var result = XIntersect2D.Orient2D(in a, in b, in c);

            // Assert
            ClassicAssert.Greater(result, 0.0);
        }

        [Test]
        public void XIntersect2D_Orient2D_WithClockwise_ReturnsNegative()
        {
            // Arrange
            var a = new Vector2D(0, 0);
            var b = new Vector2D(0, 1);
            var c = new Vector2D(1, 0);

            // Act
            var result = XIntersect2D.Orient2D(in a, in b, in c);

            // Assert
            ClassicAssert.Less(result, 0.0);
        }

        [Test]
        public void XIntersect2D_Orient2D_WithCollinear_ReturnsNearZero()
        {
            // Arrange
            var a = new Vector2D(0, 0);
            var b = new Vector2D(1, 1);
            var c = new Vector2D(2, 2);

            // Act
            var result = XIntersect2D.Orient2D(in a, in b, in c);

            // Assert
            ClassicAssert.AreEqual(0.0, result, 1e-12);
        }
        #endregion

        #region InCircle
        [Test]
        public void XIntersect2D_InCircle_WithPointInside_ReturnsTrue()
        {
            // Arrange: unit right triangle, point near origin inside circumcircle
            var a = new Vector2D(0, 0);
            var b = new Vector2D(1, 0);
            var c = new Vector2D(0, 1);
            var point = new Vector2D(0.1, 0.1);

            // Act
            var result = XIntersect2D.InCircle(in a, in b, in c, in point);

            // Assert
            ClassicAssert.IsTrue(result);
        }

        [Test]
        public void XIntersect2D_InCircle_WithPointOutside_ReturnsFalse()
        {
            // Arrange
            var a = new Vector2D(0, 0);
            var b = new Vector2D(1, 0);
            var c = new Vector2D(0, 1);
            var point = new Vector2D(2, 2);

            // Act
            var result = XIntersect2D.InCircle(in a, in b, in c, in point);

            // Assert
            ClassicAssert.IsFalse(result);
        }

        [Test]
        public void XIntersect2D_InCircle_WithPointOnCircumcircle_ReturnsFalse()
        {
            // Arrange: square points — D is on circumcircle of ABC for right triangle? 
            // For A(0,0) B(1,0) C(0,1), circumcenter is (0.5,0.5), radius sqrt(0.5).
            // Point (1,1) is exactly on the circle.
            var a = new Vector2D(0, 0);
            var b = new Vector2D(1, 0);
            var c = new Vector2D(0, 1);
            var point = new Vector2D(1, 1);

            // Act
            var result = XIntersect2D.InCircle(in a, in b, in c, in point);

            // Assert — strict interior only
            ClassicAssert.IsFalse(result);
        }
        #endregion
    }
}
