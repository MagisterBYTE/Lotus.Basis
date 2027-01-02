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

        #region Closest, distance and intersection tests
        [Test]
        public void Ray3f_ClosestPoint_WithPointOnRay_ReturnsProjectedPoint()
        {
            var point = new Vector3<float>(5.0f, 5.0f, 0.0f);
            var ray = new Ray3<float>(new Vector3<float>(0.0f, 0.0f, 0.0f), new Vector3<float>(1.0f, 0.0f, 0.0f));

            var result = ray.ClosestPoint(in point);

            ClassicAssert.AreEqual(5.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Z, 0.1f);
        }

        [Test]
        public void Ray3f_ClosestPoint_WithPointBehindRay_ReturnsRayPosition()
        {
            var point = new Vector3<float>(-5.0f, 5.0f, 0.0f);
            var ray = new Ray3<float>(new Vector3<float>(0.0f, 0.0f, 0.0f), new Vector3<float>(1.0f, 0.0f, 0.0f));

            var result = ray.ClosestPoint(in point);

            ClassicAssert.AreEqual(ray.Position, result);
        }

        [Test]
        public void Ray3f_ClosestPoints_WithSphere_ReturnsClosestPair()
        {
            var ray = new Ray3<float>(Vector3<float>.Zero, new Vector3<float>(1.0f, 0.0f, 0.0f));
            var sphere = new Sphere3<float>(new Vector3<float>(0.0f, 5.0f, 0.0f), 1.0f);

            ray.ClosestPoints(in sphere, out var rayPoint, out var spherePoint);

            ClassicAssert.AreEqual(0.0f, rayPoint.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, rayPoint.Y, 0.1f);
            ClassicAssert.AreEqual(0.0f, spherePoint.X, 0.1f);
            ClassicAssert.AreEqual(4.0f, spherePoint.Y, 0.1f);
        }

        [Test]
        public void Ray3f_DistanceToPoint_ReturnsCorrectDistance()
        {
            var point = new Vector3<float>(5.0f, 5.0f, 0.0f);
            var ray = new Ray3<float>(new Vector3<float>(0.0f, 0.0f, 0.0f), new Vector3<float>(1.0f, 0.0f, 0.0f));

            var distance = ray.DistanceToPoint(in point);

            ClassicAssert.AreEqual(5.0f, distance, 0.0001f);
        }

        [Test]
        public void Ray3f_Distance_WithSphereIntersection_ReturnsZero()
        {
            var ray = new Ray3<float>(Vector3<float>.Zero, new Vector3<float>(1.0f, 0.0f, 0.0f));
            var sphere = new Sphere3<float>(new Vector3<float>(5.0f, 0.0f, 0.0f), 1.0f);

            var distance = ray.Distance(in sphere);

            ClassicAssert.AreEqual(0.0f, distance, 0.0001f);
        }

        [Test]
        public void Ray3f_TryIntersect_WithSphereIntersection_ReturnsTrue()
        {
            var ray = new Ray3<float>(Vector3<float>.Zero, new Vector3<float>(1.0f, 0.0f, 0.0f));
            var sphere = new Sphere3<float>(new Vector3<float>(5.0f, 0.0f, 0.0f), 1.0f);
            ClassicAssert.IsTrue(ray.TryIntersect(in sphere, out TIntersectHit3D<float> _));
        }

        [Test]
        public void Ray3f_TryIntersect_WithNoSphereIntersection_ReturnsFalse()
        {
            var ray = new Ray3<float>(new Vector3<float>(0.0f, 10.0f, 0.0f), new Vector3<float>(1.0f, 0.0f, 0.0f));
            var sphere = new Sphere3<float>(Vector3<float>.Zero, 5.0f);
            ClassicAssert.IsFalse(ray.TryIntersect(in sphere, out TIntersectHit3D<float> _));
        }

        [Test]
        public void Ray3f_TryIntersect_WithIntersectingRays_ReturnsPoint()
        {
            var rayA = new Ray3<float>(Vector3<float>.Zero, new Vector3<float>(1.0f, 0.0f, 0.0f));
            var rayB = new Ray3<float>(new Vector3<float>(5.0f, -5.0f, 0.0f), new Vector3<float>(0.0f, 1.0f, 0.0f));

            var type = Ray3<float>.TryIntersect(in rayA, in rayB, out var point);

            ClassicAssert.AreEqual(TIntersectType3D.Point, type);
            ClassicAssert.AreEqual(5.0f, point.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, point.Y, 0.1f);
        }

        [Test]
        public void Ray3f_TryIntersect_WithRaysPointingAway_ReturnsNone()
        {
            var rayA = new Ray3<float>(Vector3<float>.Zero, new Vector3<float>(1.0f, 0.0f, 0.0f));
            var rayB = new Ray3<float>(new Vector3<float>(5.0f, 5.0f, 0.0f), new Vector3<float>(0.0f, 1.0f, 0.0f));

            var type = Ray3<float>.TryIntersect(in rayA, in rayB, out _);

            ClassicAssert.AreEqual(TIntersectType3D.None, type);
        }

        [Test]
        public void Ray3f_TryIntersect_WithSkewRays_ReturnsNone()
        {
            var rayA = new Ray3<float>(Vector3<float>.Zero, new Vector3<float>(1.0f, 0.0f, 0.0f));
            var rayB = new Ray3<float>(new Vector3<float>(0.0f, 1.0f, 1.0f), new Vector3<float>(0.0f, 1.0f, 0.0f));

            var type = Ray3<float>.TryIntersect(in rayA, in rayB, out _);

            ClassicAssert.AreEqual(TIntersectType3D.None, type);
        }

        [Test]
        public void Ray3f_TryIntersectPlane_InFront_ReturnsPoint()
        {
            var ray = new Ray3<float>(new Vector3<float>(0.0f, 5.0f, 0.0f), new Vector3<float>(0.0f, -1.0f, 0.0f));

            ClassicAssert.IsTrue(ray.TryIntersectPlane(Plane3<float>.XZ, out var point, out var distance));
            ClassicAssert.AreEqual(0.0f, point.Y, 0.1f);
            ClassicAssert.AreEqual(5.0f, distance, 0.1f);
        }
        #endregion

    }
}
