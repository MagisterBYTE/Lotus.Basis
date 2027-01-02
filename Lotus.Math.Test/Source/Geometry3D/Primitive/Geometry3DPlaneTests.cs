using NUnit.Framework;
using NUnit.Framework.Legacy;
using System;

namespace Lotus.Maths
{
    [TestFixture]
    public class Geometry3DPlaneTests
    {
        private const double EpsilonD = 0.00001;
        private const float EpsilonF = 0.00001f;

        #region Constructors Tests
        [Test]
        public void Plane3_Constructor_WithComponents_InitializesCorrectly()
        {
            var plane = new Plane3<double>(1.0, 2.0, 3.0, 4.0);
            ClassicAssert.AreEqual(1.0, plane.Normal.X, EpsilonD);
            ClassicAssert.AreEqual(2.0, plane.Normal.Y, EpsilonD);
            ClassicAssert.AreEqual(3.0, plane.Normal.Z, EpsilonD);
            ClassicAssert.AreEqual(4.0, plane.Distance, EpsilonD);
        }

        [Test]
        public void Plane3_Constructor_WithPointAndNormal_InitializesCorrectly()
        {
            var point = new Vector3<double>(1.0, 2.0, 3.0);
            var normal = new Vector3<double>(0.0, 1.0, 0.0);
            var plane = new Plane3<double>(in point, in normal);
            ClassicAssert.AreEqual(normal, plane.Normal);
            ClassicAssert.AreEqual(-2.0, plane.Distance, EpsilonD);
        }

        [Test]
        public void Plane3_Constructor_WithThreePoints_InitializesCorrectly()
        {
            var p1 = new Vector3<float>(0.0f, 0.0f, 0.0f);
            var p2 = new Vector3<float>(1.0f, 0.0f, 0.0f);
            var p3 = new Vector3<float>(0.0f, 1.0f, 0.0f);
            var plane = new Plane3<float>(in p1, in p2, in p3);
            ClassicAssert.AreEqual(0.0f, plane.Normal.X, EpsilonF);
            ClassicAssert.AreEqual(0.0f, plane.Normal.Y, EpsilonF);
            ClassicAssert.AreEqual(1.0f, plane.Normal.Z, EpsilonF);
            ClassicAssert.AreEqual(0.0f, plane.Distance, EpsilonF);
        }

        [Test]
        public void Plane3_Constructor_WithShortSpan_Throws()
        {
            Assert.Throws<ArgumentException>(() => _ = new Plane3<float>(new float[] { 1, 2, 3 }));
        }
        #endregion

        #region Main methods Tests
        [Test]
        public void Plane3_DotCoordinate_ReturnsEquationValue()
        {
            var plane = new Plane3<double>(0.0, 2.0, 0.0, -2.0);
            ClassicAssert.AreEqual(8.0, plane.DotCoordinate(new Vector3<double>(0.0, 5.0, 0.0)), EpsilonD);
        }

        [Test]
        public void Plane3_DotNormal_ReturnsDotProduct()
        {
            var plane = new Plane3<float>(0.0f, 1.0f, 0.0f, 0.0f);
            ClassicAssert.AreEqual(2.0f, plane.DotNormal(new Vector3<float>(0.0f, 2.0f, 0.0f)), EpsilonF);
        }

        [Test]
        public void Plane3_SignedDistanceToPoint_IsCorrectForNotNormalizedPlane()
        {
            var plane = new Plane3<double>(0.0, 2.0, 0.0, -2.0);
            ClassicAssert.AreEqual(4.0, plane.SignedDistanceToPoint(new Vector3<double>(3.0, 5.0, 1.0)), EpsilonD);
            ClassicAssert.AreEqual(-1.0, plane.SignedDistanceToPoint(new Vector3<double>(3.0, 0.0, 1.0)), EpsilonD);
            ClassicAssert.AreEqual(1.0, plane.DistanceToPoint(new Vector3<double>(3.0, 0.0, 1.0)), EpsilonD);
        }

        [Test]
        public void Plane3_GetSide_ReturnsCorrectSide()
        {
            var plane = Plane3<double>.XZ;
            ClassicAssert.AreEqual(1, plane.GetSide(new Vector3<double>(0.0, 1.0, 0.0)));
            ClassicAssert.AreEqual(-1, plane.GetSide(new Vector3<double>(0.0, -1.0, 0.0)));
            ClassicAssert.AreEqual(0, plane.GetSide(new Vector3<double>(5.0, 0.0, 7.0)));
        }

        [Test]
        public void Plane3_ClosestPointAndReflect_AreCorrect()
        {
            var plane = new Plane3<double>(0.0, 2.0, 0.0, -2.0);
            var point = new Vector3<double>(3.0, 5.0, 1.0);
            ClassicAssert.AreEqual(new Vector3<double>(3.0, 1.0, 1.0), plane.ClosestPoint(in point));
            ClassicAssert.AreEqual(new Vector3<double>(3.0, -3.0, 1.0), plane.ReflectPoint(in point));
            ClassicAssert.AreEqual(new Vector3<double>(0.0, 1.0, 0.0), plane.Origin);
        }

        [Test]
        public void Plane3_ProjectVector_RemovesNormalComponent()
        {
            var plane = Plane3<double>.XZ;
            ClassicAssert.AreEqual(new Vector3<double>(1.0, 0.0, 3.0), plane.ProjectVector(new Vector3<double>(1.0, 2.0, 3.0)));
        }

        [Test]
        public void Plane3_Normalized_NormalizesPlane()
        {
            var plane = new Plane3<double>(2.0, 0.0, 0.0, 4.0).Normalized();
            ClassicAssert.AreEqual(1.0, plane.Normal.Length, EpsilonD);
            ClassicAssert.AreEqual(2.0, plane.Distance, EpsilonD);
        }

        [Test]
        public void Plane3_TryIntersectLine_ReturnsPoint()
        {
            var plane = new Plane3<double>(0.0, 1.0, 0.0, -2.0);
            var line = new Line3<double>(new Vector3<double>(1.0, 0.0, 0.0), new Vector3<double>(0.0, 0.5, 0.0));
            ClassicAssert.IsTrue(plane.TryIntersectLine(in line, out var point, out var distance));
            ClassicAssert.AreEqual(new Vector3<double>(1.0, 2.0, 0.0), point);
            ClassicAssert.AreEqual(4.0, distance, EpsilonD);
        }

        [Test]
        public void Plane3_TryIntersectLine_WithParallelLine_ReturnsFalse()
        {
            var line = new Line3<double>(new Vector3<double>(0.0, 1.0, 0.0), new Vector3<double>(1.0, 0.0, 0.0));
            ClassicAssert.IsFalse(Plane3<double>.XZ.TryIntersectLine(in line, out _, out _));
        }

        [Test]
        public void Plane3_TryIntersectPlane_ReturnsLine()
        {
            var a = new Plane3<double>(0.0, 1.0, 0.0, -2.0);
            var b = new Plane3<double>(1.0, 0.0, 0.0, -3.0);
            ClassicAssert.IsTrue(a.TryIntersectPlane(in b, out var line));
            ClassicAssert.IsTrue(a.Contains(in line.Position, 1e-9) && b.Contains(in line.Position, 1e-9));
            ClassicAssert.IsTrue(Line3<double>.AreParallel(in line, Line3<double>.ZAxis));
            ClassicAssert.IsFalse(a.TryIntersectPlane(new Plane3<double>(0.0, -3.0, 0.0, 1.0), out _));
        }

        [Test]
        public void Plane3_Transform_MovesPlane()
        {
            var matrix = Matrix4x4<double>.CreateTranslation(0.0, 5.0, 0.0) * Matrix4x4<double>.CreateRotationZ(90.0);
            var plane = Plane3<double>.XZ.Transform(in matrix);
            var source = new Vector3<double>(2.0, 0.0, 3.0);
            ClassicAssert.AreEqual(0.0, plane.DotCoordinate(matrix.TransformPoint(in source)), EpsilonD);
        }

        [Test]
        public void Plane3_Indexer_WithInvalidIndex_Throws()
        {
            var plane = new Plane3<float>(1.0f, 2.0f, 3.0f, 4.0f);
            ClassicAssert.AreEqual(4.0f, plane[3]);
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = plane[4]);
        }
        #endregion

        #region System methods Tests
        [Test]
        public void Plane3_Equals_ReturnsTrueForEqualPlanes()
        {
            var plane1 = new Plane3<float>(1.0f, 2.0f, 3.0f, 4.0f);
            var plane2 = new Plane3<float>(1.0f, 2.0f, 3.0f, 4.0f);
            ClassicAssert.IsTrue(plane1.Equals(plane2));
            ClassicAssert.IsTrue(plane1 == plane2);
            ClassicAssert.AreEqual(plane1.GetHashCode(), plane2.GetHashCode());
        }

        [Test]
        public void Plane3_NumericsConversion_RoundTrips()
        {
            var plane = new Plane3<float>(0.0f, 1.0f, 0.0f, -2.0f);
            System.Numerics.Plane numerics = plane;
            ClassicAssert.AreEqual(plane, (Plane3<float>)numerics);
        }
        #endregion

        #region Closest, distance and intersection tests
        [Test]
        public void Plane3f_ClosestPoint_ReturnsProjectedPoint()
        {
            var plane = Plane3<float>.XZ;
            var point = new Vector3<float>(3.0f, 5.0f, 1.0f);

            var result = plane.ClosestPoint(in point);

            ClassicAssert.AreEqual(3.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
            ClassicAssert.AreEqual(1.0f, result.Z, 0.1f);
        }

        [Test]
        public void Plane3f_DistanceToPoint_ReturnsCorrectDistance()
        {
            var plane = Plane3<float>.XZ;
            var point = new Vector3<float>(3.0f, 5.0f, 1.0f);

            var distance = plane.DistanceToPoint(in point);

            ClassicAssert.AreEqual(5.0f, distance, EpsilonF);
        }

        [Test]
        public void Plane3f_TryIntersectLine_ReturnsPoint()
        {
            var plane = Plane3<float>.XZ;
            var line = new Line3<float>(new Vector3<float>(1.0f, 2.0f, 0.0f), new Vector3<float>(0.0f, -1.0f, 0.0f));

            ClassicAssert.IsTrue(plane.TryIntersectLine(in line, out var point, out var distance));
            ClassicAssert.AreEqual(1.0f, point.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, point.Y, 0.1f);
            ClassicAssert.AreEqual(2.0f, distance, 0.1f);
        }

        [Test]
        public void Plane3f_Contains_WithPointOnPlane_ReturnsTrue()
        {
            var plane = Plane3<float>.XZ;
            var point = new Vector3<float>(3.0f, 0.0f, 1.0f);
            ClassicAssert.IsTrue(plane.Contains(in point, 0.001f));
        }
        #endregion

    }
}
