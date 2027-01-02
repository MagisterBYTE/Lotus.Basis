using NUnit.Framework;
using NUnit.Framework.Legacy;
using System;
using System.Globalization;

namespace Lotus.Maths
{
    [TestFixture]
    public class Geometry3DRayTests
    {
        private const double EpsilonD = 0.00001;

        #region Constructors Tests
        [Test]
        public void Ray3_Constructor_InitializesCorrectly()
        {
            var position = new Vector3<double>(1.0, 2.0, 3.0);
            var direction = new Vector3<double>(0.0, 1.0, 0.0);
            var ray = new Ray3<double>(position, direction);
            ClassicAssert.AreEqual(position, ray.Position);
            ClassicAssert.AreEqual(direction, ray.Direction);
        }

        [Test]
        public void Ray3_FromPoints_NormalizesDirection()
        {
            var ray = Ray3<double>.FromPoints(new Vector3<double>(1.0, 1.0, 1.0), new Vector3<double>(1.0, 1.0, 6.0));
            ClassicAssert.AreEqual(new Vector3<double>(0.0, 0.0, 1.0), ray.Direction);
        }
        #endregion

        #region System methods Tests
        [Test]
        public void Ray3_Equals_ReturnsTrueForEqualRays()
        {
            var ray1 = new Ray3<double>(1.0, 2.0, 3.0, 0.0, 1.0, 0.0);
            var ray2 = new Ray3<double>(1.0, 2.0, 3.0, 0.0, 1.0, 0.0);
            ClassicAssert.IsTrue(ray1.Equals(ray2));
            ClassicAssert.IsTrue(ray1.Equals((object)ray2));
            ClassicAssert.IsTrue(ray1 == ray2);
            ClassicAssert.AreEqual(ray1.GetHashCode(), ray2.GetHashCode());
        }

        [Test]
        public void Ray3_Equals_ReturnsFalseForDifferentRays()
        {
            var ray1 = new Ray3<double>(1.0, 2.0, 3.0, 0.0, 1.0, 0.0);
            var ray2 = new Ray3<double>(1.0, 2.0, 3.0, 1.0, 0.0, 0.0);
            ClassicAssert.IsFalse(ray1.Equals(ray2));
            ClassicAssert.IsFalse(ray1.Equals(null));
            ClassicAssert.IsTrue(ray1 != ray2);
        }

        [Test]
        public void Ray3_ToString_ReturnsFormattedString()
        {
            var ray = new Ray3<double>(1.23, 4.56, 7.89, 0.78, 0.91, 0.12);
            var result = ray.ToString(null, CultureInfo.InvariantCulture);
            ClassicAssert.AreEqual("Pos = 1.23, 4.56, 7.89; Dir = 0.78, 0.91, 0.12", result);
        }

        [Test]
        public void Ray3_Serialization_RoundTrips()
        {
            var ray = new Ray3<double>(1.5, -2.25, 3.0, 0.0, 0.6, 0.8);
            var restored = Ray3<double>.DeserializeFromString(ray.SerializeToString());
            ClassicAssert.AreEqual(ray, restored);
        }

        [Test]
        public void Ray3_Deserialize_InvalidString_Throws()
        {
            Assert.Throws<FormatException>(() => Ray3<double>.DeserializeFromString("1;2;3"));
        }
        #endregion

        #region Operators Tests
        [Test]
        public void Ray3_NegationOperator_NegatesDirection()
        {
            var ray = new Ray3<double>(1.0, 2.0, 3.0, 1.0, 0.0, 0.0);
            var result = -ray;
            ClassicAssert.AreEqual(ray.Position, result.Position);
            ClassicAssert.AreEqual(new Vector3<double>(-1.0, 0.0, 0.0), result.Direction);
        }
        #endregion

        #region Main methods Tests
        [Test]
        public void Ray3_GetPoint_ReturnsCorrectPointOnRay()
        {
            var ray = Ray3<double>.XAxisPositive;
            ClassicAssert.AreEqual(new Vector3<double>(5.0, 0.0, 0.0), ray.GetPoint(5.0));
        }

        [Test]
        public void Ray3_ClosestPoint_BehindOrigin_ReturnsOrigin()
        {
            var ray = new Ray3<double>(1.0, 0.0, 0.0, 1.0, 0.0, 0.0);
            ClassicAssert.AreEqual(ray.Position, ray.ClosestPoint(new Vector3<double>(-5.0, 3.0, 0.0)));
            ClassicAssert.AreEqual(0.0, ray.ProjectParameter(new Vector3<double>(-5.0, 3.0, 0.0)), EpsilonD);
        }

        [Test]
        public void Ray3_DistanceToPoint_ReturnsPerpendicularDistance()
        {
            var ray = Ray3<double>.XAxisPositive;
            ClassicAssert.AreEqual(4.0, ray.DistanceToPoint(new Vector3<double>(5.0, 4.0, 0.0)), EpsilonD);
            ClassicAssert.AreEqual(5.0, ray.DistanceToPoint(new Vector3<double>(-3.0, 4.0, 0.0)), EpsilonD);
        }

        [Test]
        public void Ray3_TryIntersectPlane_InFront_ReturnsPoint()
        {
            var ray = new Ray3<double>(0.0, 5.0, 0.0, 0.0, -1.0, 0.0);
            var result = ray.TryIntersectPlane(Plane3<double>.XZ, out var point, out var distance);
            ClassicAssert.IsTrue(result);
            ClassicAssert.AreEqual(Vector3<double>.Zero, point);
            ClassicAssert.AreEqual(5.0, distance, EpsilonD);
        }

        [Test]
        public void Ray3_TryIntersectPlane_Behind_ReturnsFalse()
        {
            var ray = new Ray3<double>(0.0, 5.0, 0.0, 0.0, 1.0, 0.0);
            ClassicAssert.IsFalse(ray.TryIntersectPlane(Plane3<double>.XZ, out _, out _));
        }

        [Test]
        public void Ray3_TryIntersectSphere_FromOutside_ReturnsNearPoint()
        {
            var ray = new Ray3<double>(-10.0, 0.0, 0.0, 2.0, 0.0, 0.0);
            var sphere = new Sphere3<double>(Vector3<double>.Zero, 2.0);
            var result = ray.TryIntersectSphere(in sphere, out var point, out var distance);
            ClassicAssert.IsTrue(result);
            ClassicAssert.AreEqual(-2.0, point.X, EpsilonD);
            ClassicAssert.AreEqual(4.0, distance, EpsilonD);
        }

        [Test]
        public void Ray3_TryIntersectSphere_FromInside_ReturnsExitPoint()
        {
            var ray = Ray3<double>.XAxisPositive;
            var sphere = new Sphere3<double>(Vector3<double>.Zero, 2.0);
            ClassicAssert.IsTrue(ray.TryIntersectSphere(in sphere, out var point, out _));
            ClassicAssert.AreEqual(2.0, point.X, EpsilonD);
        }

        [Test]
        public void Ray3_TryIntersectSphere_PointingAway_ReturnsFalse()
        {
            var ray = new Ray3<double>(10.0, 0.0, 0.0, 1.0, 0.0, 0.0);
            var sphere = new Sphere3<double>(Vector3<double>.Zero, 2.0);
            ClassicAssert.IsFalse(ray.TryIntersectSphere(in sphere, out _, out _));
        }

        [Test]
        public void Ray3_TryIntersectSphere_Miss_ReturnsFalse()
        {
            var ray = new Ray3<double>(-10.0, 3.0, 0.0, 1.0, 0.0, 0.0);
            var sphere = new Sphere3<double>(Vector3<double>.Zero, 2.0);
            ClassicAssert.IsFalse(ray.TryIntersectSphere(in sphere, out _, out _));
        }

        [Test]
        public void Ray3_Transform_TranslatesPositionOnly()
        {
            var ray = Ray3<double>.XAxisPositive;
            var matrix = Matrix4x4<double>.CreateTranslation(new Vector3<double>(1.0, 2.0, 3.0));
            var result = ray.Transform(in matrix);
            ClassicAssert.AreEqual(new Vector3<double>(1.0, 2.0, 3.0), result.Position);
            ClassicAssert.AreEqual(ray.Direction, result.Direction);
        }

        [Test]
        public void Ray3_ConversionToLine3_PreservesComponents()
        {
            var ray = new Ray3<double>(1.0, 2.0, 3.0, 0.0, 1.0, 0.0);
            Line3<double> line = ray;
            ClassicAssert.AreEqual(ray.Position, line.Position);
            ClassicAssert.AreEqual(ray.Direction, line.Direction);
        }
        #endregion
    }
}
