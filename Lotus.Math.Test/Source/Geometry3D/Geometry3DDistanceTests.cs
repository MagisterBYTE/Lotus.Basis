using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class Geometry3DDistanceTests
    {
        private const float EpsilonF = 0.0001f;

        #region PointLine Tests
        [Test]
        public void Line3f_DistanceToPoint_ReturnsCorrectDistance()
        {
            var point = new Vector3<float>(0.0f, 5.0f, 0.0f);
            var line = new Line3<float>(new Vector3<float>(0.0f, 0.0f, 0.0f), new Vector3<float>(1.0f, 0.0f, 0.0f));

            var distance = line.DistanceToPoint(in point);

            ClassicAssert.AreEqual(5.0f, distance, EpsilonF);
        }
        #endregion

        #region PointRay Tests
        [Test]
        public void Ray3f_DistanceToPoint_ReturnsCorrectDistance()
        {
            var point = new Vector3<float>(5.0f, 5.0f, 0.0f);
            var ray = new Ray3<float>(new Vector3<float>(0.0f, 0.0f, 0.0f), new Vector3<float>(1.0f, 0.0f, 0.0f));

            var distance = ray.DistanceToPoint(in point);

            ClassicAssert.AreEqual(5.0f, distance, EpsilonF);
        }
        #endregion

        #region PointSegment Tests
        [Test]
        public void Segment3f_DistanceToPoint_ReturnsCorrectDistance()
        {
            var point = new Vector3<float>(5.0f, 5.0f, 0.0f);
            var segment = new Segment3<float>(new Vector3<float>(0.0f, 0.0f, 0.0f), new Vector3<float>(10.0f, 0.0f, 0.0f));

            var distance = segment.DistanceToPoint(in point);

            ClassicAssert.AreEqual(5.0f, distance, EpsilonF);
        }
        #endregion

        #region PointSphere Tests
        [Test]
        public void Sphere3f_SignedDistanceToPoint_ReturnsCorrectDistance()
        {
            var point = new Vector3<float>(10.0f, 0.0f, 0.0f);
            var sphere = new Sphere3<float>(Vector3<float>.Zero, 5.0f);

            var distance = sphere.SignedDistanceToPoint(in point);

            ClassicAssert.AreEqual(5.0f, distance, EpsilonF);
        }

        [Test]
        public void Sphere3f_SignedDistanceToPoint_WithPointInsideSphere_ReturnsNegativeDistance()
        {
            var point = new Vector3<float>(2.0f, 0.0f, 0.0f);
            var sphere = new Sphere3<float>(Vector3<float>.Zero, 5.0f);

            var distance = sphere.SignedDistanceToPoint(in point);

            ClassicAssert.AreEqual(-3.0f, distance, EpsilonF);
        }
        #endregion

        #region LineSphere Tests
        [Test]
        public void Line3f_Distance_WithSphereIntersection_ReturnsZero()
        {
            var line = new Line3<float>(Vector3<float>.Zero, new Vector3<float>(1.0f, 0.0f, 0.0f));
            var sphere = new Sphere3<float>(new Vector3<float>(5.0f, 0.0f, 0.0f), 1.0f);

            var distance = line.Distance(in sphere);

            ClassicAssert.AreEqual(0.0f, distance, EpsilonF);
        }
        #endregion

        #region RaySphere Tests
        [Test]
        public void Ray3f_Distance_WithSphereIntersection_ReturnsZero()
        {
            var ray = new Ray3<float>(Vector3<float>.Zero, new Vector3<float>(1.0f, 0.0f, 0.0f));
            var sphere = new Sphere3<float>(new Vector3<float>(5.0f, 0.0f, 0.0f), 1.0f);

            var distance = ray.Distance(in sphere);

            ClassicAssert.AreEqual(0.0f, distance, EpsilonF);
        }
        #endregion

        #region SegmentSphere Tests
        [Test]
        public void Segment3f_Distance_WithSphereIntersection_ReturnsZero()
        {
            var segment = new Segment3<float>(new Vector3<float>(0.0f, 0.0f, 0.0f), new Vector3<float>(10.0f, 0.0f, 0.0f));
            var sphere = new Sphere3<float>(new Vector3<float>(5.0f, 0.0f, 0.0f), 1.0f);

            var distance = segment.Distance(in sphere);

            ClassicAssert.AreEqual(0.0f, distance, EpsilonF);
        }

        [Test]
        public void Segment3f_Distance_WithSeparatedSphere_ReturnsGap()
        {
            var segment = new Segment3<float>(new Vector3<float>(-10.0f, 0.0f, 0.0f), new Vector3<float>(10.0f, 0.0f, 0.0f));
            var sphere = new Sphere3<float>(new Vector3<float>(0.0f, 5.0f, 0.0f), 1.0f);

            var distance = segment.Distance(in sphere);

            ClassicAssert.AreEqual(4.0f, distance, EpsilonF);
        }
        #endregion

        #region SphereSphere Tests
        [Test]
        public void Sphere3f_Distance_ReturnsCorrectDistance()
        {
            var sphereA = new Sphere3<float>(Vector3<float>.Zero, 2.0f);
            var sphereB = new Sphere3<float>(new Vector3<float>(10.0f, 0.0f, 0.0f), 3.0f);

            var distance = sphereA.Distance(in sphereB);

            ClassicAssert.AreEqual(5.0f, distance, EpsilonF);
        }

        [Test]
        public void Sphere3f_Distance_WithOverlappingSpheres_ReturnsNegativeDistance()
        {
            var sphereA = new Sphere3<float>(Vector3<float>.Zero, 3.0f);
            var sphereB = new Sphere3<float>(new Vector3<float>(4.0f, 0.0f, 0.0f), 3.0f);

            var distance = sphereA.Distance(in sphereB);

            ClassicAssert.AreEqual(-2.0f, distance, EpsilonF);
        }
        #endregion

        #region PointPlane Tests
        [Test]
        public void Plane3f_DistanceToPoint_ReturnsCorrectDistance()
        {
            var plane = Plane3<float>.XZ;
            var point = new Vector3<float>(3.0f, 5.0f, 1.0f);

            var distance = plane.DistanceToPoint(in point);

            ClassicAssert.AreEqual(5.0f, distance, EpsilonF);
        }
        #endregion
    }
}
