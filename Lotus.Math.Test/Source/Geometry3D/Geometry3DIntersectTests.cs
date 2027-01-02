using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class Geometry3DIntersectTests
    {
        private const float EpsilonF = 0.0001f;

        #region Hit Tests
        [Test]
        public void TIntersectHit3D_None_ReturnsNoneHit()
        {
            var hit = TIntersectHit3D<float>.None();
            ClassicAssert.AreEqual(TIntersectType3D.None, hit.IntersectType);
        }

        [Test]
        public void TIntersectHit3D_Point_ReturnsPointHit()
        {
            var point = new Vector3<float>(1.0f, 2.0f, 3.0f);
            var hit = TIntersectHit3D<float>.Point(in point);
            ClassicAssert.AreEqual(TIntersectType3D.Point, hit.IntersectType);
            ClassicAssert.AreEqual(point, hit.Point1);
        }

        [Test]
        public void TIntersectHit3D_Point_WithDistance_ReturnsPointHitWithDistance()
        {
            var point = new Vector3<float>(1.0f, 2.0f, 3.0f);
            var distance = 5.0f;
            var hit = TIntersectHit3D<float>.Point(in point, distance);
            ClassicAssert.AreEqual(TIntersectType3D.Point, hit.IntersectType);
            ClassicAssert.AreEqual(point, hit.Point1);
            ClassicAssert.AreEqual(distance, hit.Distance, EpsilonF);
        }

        [Test]
        public void TIntersectHit3D_Segment_ReturnsSegmentHit()
        {
            var point1 = new Vector3<float>(0.0f, 0.0f, 0.0f);
            var point2 = new Vector3<float>(5.0f, 0.0f, 0.0f);
            var hit = TIntersectHit3D<float>.Segment(in point1, in point2);
            ClassicAssert.AreEqual(TIntersectType3D.Segment, hit.IntersectType);
            ClassicAssert.AreEqual(point1, hit.Point1);
            ClassicAssert.AreEqual(point2, hit.Point2);
        }
        #endregion

        #region PointLine Tests
        [Test]
        public void Line3f_Contains_WithPointOnLine_ReturnsTrue()
        {
            var point = new Vector3<float>(5.0f, 0.0f, 0.0f);
            var line = new Line3<float>(new Vector3<float>(0.0f, 0.0f, 0.0f), new Vector3<float>(1.0f, 0.0f, 0.0f));
            ClassicAssert.IsTrue(line.Contains(in point, 0.001f));
        }

        [Test]
        public void Line3f_Contains_WithPointOffLine_ReturnsFalse()
        {
            var point = new Vector3<float>(5.0f, 5.0f, 0.0f);
            var line = new Line3<float>(new Vector3<float>(0.0f, 0.0f, 0.0f), new Vector3<float>(1.0f, 0.0f, 0.0f));
            ClassicAssert.IsFalse(line.Contains(in point, 0.001f));
        }
        #endregion

        #region PointSphere Tests
        [Test]
        public void Sphere3f_Contains_WithPointOnSphere_ReturnsTrue()
        {
            var point = new Vector3<float>(5.0f, 0.0f, 0.0f);
            var sphere = new Sphere3<float>(Vector3<float>.Zero, 5.0f);
            ClassicAssert.IsTrue(sphere.Contains(in point));
        }

        [Test]
        public void Sphere3f_Contains_WithPointInsideSphere_ReturnsTrue()
        {
            var point = new Vector3<float>(2.0f, 0.0f, 0.0f);
            var sphere = new Sphere3<float>(Vector3<float>.Zero, 5.0f);
            ClassicAssert.IsTrue(sphere.Contains(in point));
        }

        [Test]
        public void Sphere3f_Contains_WithPointOutsideSphere_ReturnsFalse()
        {
            var point = new Vector3<float>(10.0f, 0.0f, 0.0f);
            var sphere = new Sphere3<float>(Vector3<float>.Zero, 5.0f);
            ClassicAssert.IsFalse(sphere.Contains(in point));
        }
        #endregion

        #region LineSphere Tests
        [Test]
        public void Line3f_TryIntersect_WithSphereIntersection_ReturnsTrue()
        {
            var line = new Line3<float>(Vector3<float>.Zero, new Vector3<float>(1.0f, 0.0f, 0.0f));
            var sphere = new Sphere3<float>(new Vector3<float>(5.0f, 0.0f, 0.0f), 1.0f);
            ClassicAssert.IsTrue(line.TryIntersect(in sphere, out var hit));
            ClassicAssert.AreEqual(TIntersectType3D.Segment, hit.IntersectType);
        }

        [Test]
        public void Line3f_TryIntersect_WithNoSphereIntersection_ReturnsFalse()
        {
            var line = new Line3<float>(new Vector3<float>(0.0f, 10.0f, 0.0f), new Vector3<float>(1.0f, 0.0f, 0.0f));
            var sphere = new Sphere3<float>(Vector3<float>.Zero, 5.0f);
            ClassicAssert.IsFalse(line.TryIntersect(in sphere, out _));
        }
        #endregion

        #region RaySphere Tests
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
        #endregion

        #region LineLine Tests
        [Test]
        public void Line3f_TryIntersect_WithIntersectingLines_ReturnsTrue()
        {
            var lineA = new Line3<float>(Vector3<float>.Zero, new Vector3<float>(1.0f, 0.0f, 0.0f));
            var lineB = new Line3<float>(new Vector3<float>(5.0f, -5.0f, 0.0f), new Vector3<float>(0.0f, 1.0f, 0.0f));

            ClassicAssert.IsTrue(Line3<float>.TryIntersect(in lineA, in lineB, out Vector3<float> intersection));
            ClassicAssert.AreEqual(5.0f, intersection.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, intersection.Y, 0.1f);
        }

        [Test]
        public void Line3f_TryIntersect_WithHit_ReturnsPointHit()
        {
            var lineA = new Line3<float>(Vector3<float>.Zero, new Vector3<float>(1.0f, 0.0f, 0.0f));
            var lineB = new Line3<float>(new Vector3<float>(5.0f, -5.0f, 0.0f), new Vector3<float>(0.0f, 1.0f, 0.0f));

            ClassicAssert.IsTrue(Line3<float>.TryIntersect(in lineA, in lineB, out TIntersectHit3D<float> hit));
            ClassicAssert.AreEqual(TIntersectType3D.Point, hit.IntersectType);
            ClassicAssert.AreEqual(5.0f, hit.Point1.X, 0.1f);
        }

        [Test]
        public void Line3f_TryIntersect_WithCollinearLines_ReturnsParallel()
        {
            var lineA = new Line3<float>(Vector3<float>.Zero, new Vector3<float>(1.0f, 0.0f, 0.0f));
            var lineB = new Line3<float>(new Vector3<float>(5.0f, 0.0f, 0.0f), new Vector3<float>(1.0f, 0.0f, 0.0f));

            ClassicAssert.IsTrue(Line3<float>.TryIntersect(in lineA, in lineB, out TIntersectHit3D<float> hit));
            ClassicAssert.AreEqual(TIntersectType3D.Parallel, hit.IntersectType);
        }
        #endregion

        #region RayRay Tests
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
        #endregion

        #region RayPlane Tests
        [Test]
        public void Ray3f_TryIntersectPlane_InFront_ReturnsPoint()
        {
            var ray = new Ray3<float>(new Vector3<float>(0.0f, 5.0f, 0.0f), new Vector3<float>(0.0f, -1.0f, 0.0f));

            ClassicAssert.IsTrue(ray.TryIntersectPlane(Plane3<float>.XZ, out var point, out var distance));
            ClassicAssert.AreEqual(0.0f, point.Y, 0.1f);
            ClassicAssert.AreEqual(5.0f, distance, 0.1f);
        }
        #endregion

        #region SegmentSphere Tests
        [Test]
        public void Segment3f_TryIntersect_WithSphereIntersection_ReturnsTrue()
        {
            var segment = new Segment3<float>(new Vector3<float>(0.0f, 0.0f, 0.0f), new Vector3<float>(10.0f, 0.0f, 0.0f));
            var sphere = new Sphere3<float>(new Vector3<float>(5.0f, 0.0f, 0.0f), 1.0f);
            ClassicAssert.IsTrue(segment.TryIntersect(in sphere, out var hit));
            ClassicAssert.AreEqual(TIntersectType3D.Segment, hit.IntersectType);
        }

        [Test]
        public void Segment3f_TryIntersectPlane_CrossingSegment_ReturnsPoint()
        {
            var segment = new Segment3<float>(new Vector3<float>(0.0f, -2.0f, 0.0f), new Vector3<float>(0.0f, 2.0f, 0.0f));
            ClassicAssert.IsTrue(segment.TryIntersectPlane(Plane3<float>.XZ, out var point));
            ClassicAssert.AreEqual(0.0f, point.Y, 0.1f);
        }
        #endregion

        #region Plane Tests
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
