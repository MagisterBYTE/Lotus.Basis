using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class Geometry2DPredicatesTests
    {
        #region Orient2D
        [Test]
        public void XGeometry2_Orient2D_WithCounterClockwise_ReturnsPositive()
        {
            var a = new Vector2d(0, 0);
            var b = new Vector2d(1, 0);
            var c = new Vector2d(0, 1);

            var result = XGeometry2.Orient2D(in a, in b, in c);

            ClassicAssert.Greater(result, 0.0);
        }

        [Test]
        public void XGeometry2_Orient2D_WithClockwise_ReturnsNegative()
        {
            var a = new Vector2d(0, 0);
            var b = new Vector2d(0, 1);
            var c = new Vector2d(1, 0);

            var result = XGeometry2.Orient2D(in a, in b, in c);

            ClassicAssert.Less(result, 0.0);
        }

        [Test]
        public void XGeometry2_Orient2D_WithCollinear_ReturnsNearZero()
        {
            var a = new Vector2d(0, 0);
            var b = new Vector2d(1, 1);
            var c = new Vector2d(2, 2);

            var result = XGeometry2.Orient2D(in a, in b, in c);

            ClassicAssert.AreEqual(0.0, result, 1e-12);
        }
        #endregion

        #region InCircle
        [Test]
        public void XGeometry2_InCircle_WithPointInside_ReturnsTrue()
        {
            // Unit right triangle, point near origin inside circumcircle
            var a = new Vector2d(0, 0);
            var b = new Vector2d(1, 0);
            var c = new Vector2d(0, 1);
            var point = new Vector2d(0.1, 0.1);

            var result = XGeometry2.InCircle(in a, in b, in c, in point);

            ClassicAssert.IsTrue(result);
        }

        [Test]
        public void XGeometry2_InCircle_WithPointOutside_ReturnsFalse()
        {
            var a = new Vector2d(0, 0);
            var b = new Vector2d(1, 0);
            var c = new Vector2d(0, 1);
            var point = new Vector2d(2, 2);

            var result = XGeometry2.InCircle(in a, in b, in c, in point);

            ClassicAssert.IsFalse(result);
        }

        [Test]
        public void XGeometry2_InCircle_WithPointOnCircumcircle_ReturnsFalse()
        {
            // For A(0,0) B(1,0) C(0,1), circumcenter is (0.5,0.5), radius sqrt(0.5).
            // Point (1,1) is exactly on the circle.
            var a = new Vector2d(0, 0);
            var b = new Vector2d(1, 0);
            var c = new Vector2d(0, 1);
            var point = new Vector2d(1, 1);

            var result = XGeometry2.InCircle(in a, in b, in c, in point);

            ClassicAssert.IsFalse(result);
        }
        #endregion
    }
}
