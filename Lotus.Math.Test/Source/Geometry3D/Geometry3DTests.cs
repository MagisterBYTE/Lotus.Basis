using NUnit.Framework;
using NUnit.Framework.Legacy;
using System;

namespace Lotus.Maths
{
    [TestFixture]
    public class Geometry3DStaticTests
    {
        private const float EpsilonF = 0.00001f;
        private const double EpsilonD = 0.00001;

        #region XGeometry3 Tests
        [Test]
        public void XGeometry3_GetPointOnCircleXZ_ReturnsCorrectPoint()
        {
            var result = XGeometry3.GetPointOnCircleXZ(1.0f, 0.0f);
            ClassicAssert.AreEqual(1.0f, result.X, EpsilonF);
            ClassicAssert.AreEqual(0.0f, result.Y, EpsilonF);
            ClassicAssert.AreEqual(0.0f, result.Z, EpsilonF);

            result = XGeometry3.GetPointOnCircleXZ(1.0f, 90.0f);
            ClassicAssert.AreEqual(0.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, EpsilonF);
            ClassicAssert.AreEqual(1.0f, result.Z, 0.1f);
        }

        [Test]
        public void XGeometry3_GetPointOnCircleZY_ReturnsCorrectPoint()
        {
            var result = XGeometry3.GetPointOnCircleZY(1.0f, 0.0f);
            ClassicAssert.AreEqual(0.0f, result.X, EpsilonF);
            ClassicAssert.AreEqual(0.0f, result.Y, EpsilonF);
            ClassicAssert.AreEqual(1.0f, result.Z, EpsilonF);

            result = XGeometry3.GetPointOnCircleZY(1.0f, 90.0f);
            ClassicAssert.AreEqual(0.0f, result.X, EpsilonF);
            ClassicAssert.AreEqual(1.0f, result.Y, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Z, 0.1f);
        }

        [Test]
        public void XGeometry3_GetPointOnCircleXY_ReturnsCorrectPoint()
        {
            var result = XGeometry3.GetPointOnCircleXY(1.0f, 0.0f);
            ClassicAssert.AreEqual(1.0f, result.X, EpsilonF);
            ClassicAssert.AreEqual(0.0f, result.Y, EpsilonF);
            ClassicAssert.AreEqual(0.0f, result.Z, EpsilonF);

            result = XGeometry3.GetPointOnCircleXY(1.0f, 90.0f);
            ClassicAssert.AreEqual(0.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(1.0f, result.Y, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Z, EpsilonF);
        }

        [Test]
        public void XGeometry3_GeneratePointsOnCircle_ReturnsPointsOnCircle()
        {
            var points = XGeometry3.GeneratePointsOnCircleXZ(2.0, 4);
            ClassicAssert.AreEqual(4, points.Count);
            ClassicAssert.AreEqual(2.0, points[1].Z, EpsilonD);
            ClassicAssert.AreEqual(-2.0, points[2].X, EpsilonD);
            Assert.Throws<ArgumentOutOfRangeException>(() => XGeometry3.GeneratePointsOnCircleXZ(2.0, 0));
        }

        [Test]
        public void XGeometry3_GetPointOnSphere_UsesGeographicAngles()
        {
            var north = XGeometry3.GetPointOnSphere(2.0, 0.0, 90.0);
            ClassicAssert.AreEqual(2.0, north.Y, EpsilonD);

            var equator = XGeometry3.GetPointOnSphere(2.0, 90.0, 0.0);
            ClassicAssert.AreEqual(2.0, equator.X, EpsilonD);
            ClassicAssert.AreEqual(0.0, equator.Y, EpsilonD);
            ClassicAssert.AreEqual(0.0, equator.Z, EpsilonD);
        }

        [Test]
        public void XGeometry3_AngleAroundAxis_ReturnsSignedAngle()
        {
            var x = new Vector3<double>(1.0, 0.0, 0.0);
            var z = new Vector3<double>(0.0, 3.0, 1.0);
            var axis = new Vector3<double>(0.0, 1.0, 0.0);
            ClassicAssert.AreEqual(-90.0, XGeometry3.AngleAroundAxis(in x, in z, in axis), EpsilonD);
            ClassicAssert.AreEqual(90.0, XGeometry3.AngleAroundAxis(in z, in x, in axis), EpsilonD);
        }

        [Test]
        public void XGeometry3_RayToTriangle_HitsTriangle()
        {
            var ray = new Ray3<float>(new Vector3<float>(0.25f, 0.25f, -1.0f), new Vector3<float>(0.0f, 0.0f, 1.0f));
            var p1 = new Vector3<float>(0.0f, 0.0f, 0.0f);
            var p2 = new Vector3<float>(1.0f, 0.0f, 0.0f);
            var p3 = new Vector3<float>(0.0f, 1.0f, 0.0f);

            var type = XGeometry3.RayToTriangle(in ray, in p1, in p2, in p3, out var hit);

            ClassicAssert.AreEqual(TIntersectType3D.Point, type);
            ClassicAssert.AreEqual(TIntersectType3D.Point, hit.IntersectType);
            ClassicAssert.AreEqual(0.25f, hit.Point1.X, 0.001f);
            ClassicAssert.AreEqual(0.25f, hit.Point1.Y, 0.001f);
            ClassicAssert.AreEqual(0.0f, hit.Point1.Z, 0.001f);
        }
        #endregion
    }
}
