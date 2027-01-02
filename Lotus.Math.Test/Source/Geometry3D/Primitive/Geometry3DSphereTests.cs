using NUnit.Framework;
using NUnit.Framework.Legacy;
using System;
using System.Globalization;

namespace Lotus.Maths
{
    [TestFixture]
    public class Geometry3DSphereTests
    {
        private const double EpsilonD = 0.00001;
        private const float EpsilonF = 0.00001f;

        #region Constructors Tests
        [Test]
        public void Sphere3_Constructor_InitializesCorrectly()
        {
            var center = new Vector3<float>(1.0f, 2.0f, 3.0f);
            var sphere = new Sphere3<float>(center, 5.0f);
            ClassicAssert.AreEqual(center, sphere.Center);
            ClassicAssert.AreEqual(5.0f, sphere.Radius, EpsilonF);
        }

        [Test]
        public void Sphere3_FromDiameter_InitializesCorrectly()
        {
            var sphere = Sphere3<double>.FromDiameter(new Vector3<double>(-2.0, 0.0, 0.0), new Vector3<double>(2.0, 0.0, 0.0));
            ClassicAssert.AreEqual(Vector3<double>.Zero, sphere.Center);
            ClassicAssert.AreEqual(2.0, sphere.Radius, EpsilonD);
        }
        #endregion

        #region Properties Tests
        [Test]
        public void Sphere3_Properties_AreCorrect()
        {
            var sphere = new Sphere3<double>(Vector3<double>.Zero, 2.0);
            ClassicAssert.AreEqual(4.0, sphere.Diameter, EpsilonD);
            ClassicAssert.AreEqual(16.0 * Math.PI, sphere.SurfaceArea, EpsilonD);
            ClassicAssert.AreEqual(32.0 / 3.0 * Math.PI, sphere.Volume, EpsilonD);
            ClassicAssert.IsFalse(sphere.IsEmpty);
            ClassicAssert.IsTrue(Sphere3<double>.Empty.IsEmpty);
        }
        #endregion

        #region System methods Tests
        [Test]
        public void Sphere3_Equals_ReturnsTrueForEqualSpheres()
        {
            var sphere1 = new Sphere3<float>(1.0f, 2.0f, 3.0f, 5.0f);
            var sphere2 = new Sphere3<float>(1.0f, 2.0f, 3.0f, 5.0f);
            ClassicAssert.IsTrue(sphere1.Equals(sphere2));
            ClassicAssert.IsTrue(sphere1.Equals((object)sphere2));
            ClassicAssert.IsTrue(sphere1 == sphere2);
            ClassicAssert.AreEqual(sphere1.GetHashCode(), sphere2.GetHashCode());
        }

        [Test]
        public void Sphere3_Equals_ReturnsFalseForDifferentSpheres()
        {
            var sphere1 = new Sphere3<float>(1.0f, 2.0f, 3.0f, 5.0f);
            var sphere2 = new Sphere3<float>(1.0f, 2.0f, 3.0f, 6.0f);
            ClassicAssert.IsFalse(sphere1.Equals(sphere2));
            ClassicAssert.IsFalse(sphere1.Equals(null));
            ClassicAssert.IsTrue(sphere1 != sphere2);
        }

        [Test]
        public void Sphere3_ToString_ReturnsFormattedString()
        {
            var sphere = new Sphere3<double>(1.23, 4.56, 7.89, 10.12);
            var result = sphere.ToString(null, CultureInfo.InvariantCulture);
            ClassicAssert.AreEqual("Center = 1.23, 4.56, 7.89; Radius = 10.12", result);
        }

        [Test]
        public void Sphere3_Serialization_RoundTrips()
        {
            var sphere = new Sphere3<double>(1.5, -2.25, 3.0, 4.75);
            var restored = Sphere3<double>.DeserializeFromString(sphere.SerializeToString());
            ClassicAssert.AreEqual(sphere, restored);
        }
        #endregion

        #region Main methods Tests
        [Test]
        public void Sphere3_Contains_PointInsideAndOnSurface()
        {
            var sphere = new Sphere3<double>(Vector3<double>.Zero, 2.0);
            ClassicAssert.IsTrue(sphere.Contains(Vector3<double>.Zero));
            ClassicAssert.IsTrue(sphere.Contains(new Vector3<double>(0.0, 2.0, 0.0)));
            ClassicAssert.IsFalse(sphere.Contains(new Vector3<double>(0.0, 2.1, 0.0)));
        }

        [Test]
        public void Sphere3_IsOnSurface_ChecksDistanceToSurface()
        {
            var sphere = new Sphere3<double>(Vector3<double>.Zero, 2.0);
            ClassicAssert.IsTrue(sphere.IsOnSurface(new Vector3<double>(0.0, 0.0, 2.0), EpsilonD));
            ClassicAssert.IsFalse(sphere.IsOnSurface(Vector3<double>.Zero, EpsilonD));
        }

        [Test]
        public void Sphere3_Contains_Sphere()
        {
            var sphere = new Sphere3<double>(Vector3<double>.Zero, 5.0);
            ClassicAssert.IsTrue(sphere.Contains(new Sphere3<double>(2.0, 0.0, 0.0, 3.0)));
            ClassicAssert.IsFalse(sphere.Contains(new Sphere3<double>(3.0, 0.0, 0.0, 3.0)));
            ClassicAssert.IsFalse(sphere.Contains(new Sphere3<double>(0.0, 0.0, 0.0, 6.0)));
        }

        [Test]
        public void Sphere3_IntersectsWith_Sphere()
        {
            var sphere = new Sphere3<double>(Vector3<double>.Zero, 2.0);
            ClassicAssert.IsTrue(sphere.IntersectsWith(new Sphere3<double>(3.0, 0.0, 0.0, 1.0)));
            ClassicAssert.IsFalse(sphere.IntersectsWith(new Sphere3<double>(3.5, 0.0, 0.0, 1.0)));
        }

        [Test]
        public void Sphere3_IntersectsWith_Plane()
        {
            var sphere = new Sphere3<double>(0.0, 3.0, 0.0, 2.0);
            ClassicAssert.IsFalse(sphere.IntersectsWith(Plane3<double>.XZ));
            ClassicAssert.IsTrue(sphere.Inflate(1.0).IntersectsWith(Plane3<double>.XZ));
        }

        [Test]
        public void Sphere3_ClosestPoint_ProjectsOutsidePointToSurface()
        {
            var sphere = new Sphere3<double>(1.0, 0.0, 0.0, 2.0);
            ClassicAssert.AreEqual(new Vector3<double>(3.0, 0.0, 0.0), sphere.ClosestPoint(new Vector3<double>(10.0, 0.0, 0.0)));
            ClassicAssert.AreEqual(new Vector3<double>(1.5, 0.0, 0.0), sphere.ClosestPoint(new Vector3<double>(1.5, 0.0, 0.0)));
        }

        [Test]
        public void Sphere3_SignedDistanceToPoint_IsNegativeInside()
        {
            var sphere = new Sphere3<double>(Vector3<double>.Zero, 2.0);
            ClassicAssert.AreEqual(-2.0, sphere.SignedDistanceToPoint(Vector3<double>.Zero), EpsilonD);
            ClassicAssert.AreEqual(3.0, sphere.SignedDistanceToPoint(new Vector3<double>(0.0, 0.0, 5.0)), EpsilonD);
        }

        [Test]
        public void Sphere3_Encapsulate_ContainsBothSphereAndPoint()
        {
            var sphere = new Sphere3<double>(Vector3<double>.Zero, 1.0);
            var point = new Vector3<double>(5.0, 0.0, 0.0);
            var result = sphere.Encapsulate(in point);
            ClassicAssert.AreEqual(3.0, result.Radius, EpsilonD);
            ClassicAssert.AreEqual(new Vector3<double>(2.0, 0.0, 0.0), result.Center);
            ClassicAssert.IsTrue(result.Contains(in sphere));
        }

        [Test]
        public void Sphere3_GetPointOnSurface_ReturnsPointAtRadius()
        {
            var sphere = new Sphere3<double>(1.0, 2.0, 3.0, 2.0);
            var point = sphere.GetPointOnSurface(0.0, 90.0);
            ClassicAssert.AreEqual(1.0, point.X, EpsilonD);
            ClassicAssert.AreEqual(4.0, point.Y, EpsilonD);
            ClassicAssert.AreEqual(3.0, point.Z, EpsilonD);
        }
        #endregion
    }
}
