using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    [TestFixture]
    public class Geometry3DClosestTests
    {
        #region PointLine Tests
        [Test]
        public void Line3f_ClosestPoint_WithPointOnLine_ReturnsSamePoint()
        {
            var point = new Vector3<float>(5.0f, 0.0f, 0.0f);
            var line = new Line3<float>(new Vector3<float>(0.0f, 0.0f, 0.0f), new Vector3<float>(1.0f, 0.0f, 0.0f));

            var result = line.ClosestPoint(in point);

            ClassicAssert.AreEqual(5.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Z, 0.1f);
        }

        [Test]
        public void Line3f_ClosestPoint_WithPointOffLine_ReturnsProjectedPoint()
        {
            var point = new Vector3<float>(5.0f, 5.0f, 0.0f);
            var line = new Line3<float>(new Vector3<float>(0.0f, 0.0f, 0.0f), new Vector3<float>(1.0f, 0.0f, 0.0f));

            var result = line.ClosestPoint(in point);

            ClassicAssert.AreEqual(5.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Z, 0.1f);
        }
        #endregion

        #region PointRay Tests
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
        #endregion

        #region PointSegment Tests
        [Test]
        public void Segment3f_ClosestPoint_WithPointOnSegment_ReturnsSamePoint()
        {
            var point = new Vector3<float>(5.0f, 0.0f, 0.0f);
            var segment = new Segment3<float>(new Vector3<float>(0.0f, 0.0f, 0.0f), new Vector3<float>(10.0f, 0.0f, 0.0f));

            var result = segment.ClosestPoint(in point);

            ClassicAssert.AreEqual(5.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Z, 0.1f);
        }

        [Test]
        public void Segment3f_ClosestPoint_WithPointBeforeStart_ReturnsStart()
        {
            var point = new Vector3<float>(-5.0f, 5.0f, 0.0f);
            var segment = new Segment3<float>(new Vector3<float>(0.0f, 0.0f, 0.0f), new Vector3<float>(10.0f, 0.0f, 0.0f));

            var result = segment.ClosestPoint(in point);

            ClassicAssert.AreEqual(segment.Start, result);
        }

        [Test]
        public void Segment3f_ClosestPoint_WithPointAfterEnd_ReturnsEnd()
        {
            var point = new Vector3<float>(15.0f, 5.0f, 0.0f);
            var segment = new Segment3<float>(new Vector3<float>(0.0f, 0.0f, 0.0f), new Vector3<float>(10.0f, 0.0f, 0.0f));

            var result = segment.ClosestPoint(in point);

            ClassicAssert.AreEqual(segment.End, result);
        }
        #endregion

        #region PointSphere Tests
        [Test]
        public void Sphere3f_ClosestPoint_WithPointOutsideSphere_ReturnsPointOnSurface()
        {
            var point = new Vector3<float>(10.0f, 0.0f, 0.0f);
            var sphere = new Sphere3<float>(Vector3<float>.Zero, 5.0f);

            var result = sphere.ClosestPoint(in point);

            ClassicAssert.AreEqual(5.0f, result.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Y, 0.1f);
            ClassicAssert.AreEqual(0.0f, result.Z, 0.1f);
        }

        [Test]
        public void Sphere3f_ClosestPoint_WithPointInsideSphere_ReturnsSamePoint()
        {
            var point = new Vector3<float>(2.0f, 0.0f, 0.0f);
            var sphere = new Sphere3<float>(Vector3<float>.Zero, 5.0f);

            var result = sphere.ClosestPoint(in point);

            ClassicAssert.AreEqual(point, result);
        }
        #endregion

        #region LineLine Tests
        [Test]
        public void Line3f_ClosestPoints_WithIntersectingLines_ReturnsIntersectionPoint()
        {
            var lineA = new Line3<float>(Vector3<float>.Zero, new Vector3<float>(1.0f, 0.0f, 0.0f));
            var lineB = new Line3<float>(new Vector3<float>(5.0f, -5.0f, 0.0f), new Vector3<float>(0.0f, 1.0f, 0.0f));

            Line3<float>.ClosestPoints(in lineA, in lineB, out var pointA, out var pointB);

            ClassicAssert.AreEqual(5.0f, pointA.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, pointA.Y, 0.1f);
            ClassicAssert.AreEqual(5.0f, pointB.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, pointB.Y, 0.1f);
        }

        [Test]
        public void Line3f_ClosestPoints_WithParallelLines_ReturnsClosestPoints()
        {
            var lineA = new Line3<float>(Vector3<float>.Zero, new Vector3<float>(1.0f, 0.0f, 0.0f));
            var lineB = new Line3<float>(new Vector3<float>(0.0f, 5.0f, 0.0f), new Vector3<float>(1.0f, 0.0f, 0.0f));

            Line3<float>.ClosestPoints(in lineA, in lineB, out var pointA, out var pointB);

            ClassicAssert.AreEqual(0.0f, pointA.Y, 0.1f);
            ClassicAssert.AreEqual(5.0f, pointB.Y, 0.1f);
            ClassicAssert.AreEqual(5.0f, Vector3<float>.Distance(in pointA, in pointB), 0.1f);
        }
        #endregion

        #region SegmentSegment Tests
        [Test]
        public void Segment3f_ClosestPoints_WithIntersectingSegments_ReturnsIntersectionPoint()
        {
            var segmentA = new Segment3<float>(Vector3<float>.Zero, new Vector3<float>(10.0f, 0.0f, 0.0f));
            var segmentB = new Segment3<float>(new Vector3<float>(5.0f, -5.0f, 0.0f), new Vector3<float>(5.0f, 5.0f, 0.0f));

            Segment3<float>.ClosestPoints(in segmentA, in segmentB, out var pointA, out var pointB);

            ClassicAssert.AreEqual(5.0f, pointA.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, pointA.Y, 0.1f);
            ClassicAssert.AreEqual(5.0f, pointB.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, pointB.Y, 0.1f);
        }
        #endregion

        #region LineSphere Tests
        [Test]
        public void Line3f_ClosestPoints_WithSphere_ReturnsClosestPair()
        {
            var line = new Line3<float>(Vector3<float>.Zero, new Vector3<float>(1.0f, 0.0f, 0.0f));
            var sphere = new Sphere3<float>(new Vector3<float>(0.0f, 5.0f, 0.0f), 1.0f);

            line.ClosestPoints(in sphere, out var linePoint, out var spherePoint);

            ClassicAssert.AreEqual(0.0f, linePoint.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, linePoint.Y, 0.1f);
            ClassicAssert.AreEqual(0.0f, spherePoint.X, 0.1f);
            ClassicAssert.AreEqual(4.0f, spherePoint.Y, 0.1f);
        }
        #endregion

        #region RaySphere Tests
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
        #endregion

        #region SegmentSphere Tests
        [Test]
        public void Segment3f_ClosestPoints_WithSphere_ReturnsClosestPair()
        {
            var segment = new Segment3<float>(new Vector3<float>(-10.0f, 0.0f, 0.0f), new Vector3<float>(10.0f, 0.0f, 0.0f));
            var sphere = new Sphere3<float>(new Vector3<float>(0.0f, 5.0f, 0.0f), 1.0f);

            segment.ClosestPoints(in sphere, out var segmentPoint, out var spherePoint);

            ClassicAssert.AreEqual(0.0f, segmentPoint.X, 0.1f);
            ClassicAssert.AreEqual(0.0f, segmentPoint.Y, 0.1f);
            ClassicAssert.AreEqual(0.0f, spherePoint.X, 0.1f);
            ClassicAssert.AreEqual(4.0f, spherePoint.Y, 0.1f);
        }
        #endregion

        #region SphereSphere Tests
        [Test]
        public void Sphere3f_ClosestPoints_ReturnsSurfacePoints()
        {
            var sphereA = new Sphere3<float>(Vector3<float>.Zero, 2.0f);
            var sphereB = new Sphere3<float>(new Vector3<float>(10.0f, 0.0f, 0.0f), 3.0f);

            Sphere3<float>.ClosestPoints(in sphereA, in sphereB, out var pointA, out var pointB);

            ClassicAssert.AreEqual(2.0f, pointA.X, 0.1f);
            ClassicAssert.AreEqual(7.0f, pointB.X, 0.1f);
        }
        #endregion

        #region PointPlane Tests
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
        #endregion
    }
}
