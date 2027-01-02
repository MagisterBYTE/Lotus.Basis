using NUnit.Framework;
using NUnit.Framework.Legacy;
using System;

namespace Lotus.Maths
{
    [TestFixture]
    public class Geometry3DLineTests
    {
        private const float EpsilonF = 0.00001f;

        [Test]
        public void Line3Df_Constructor_InitializesCorrectly()
        {
            var position = new Vector3f(1.0f, 2.0f, 3.0f);
            var direction = new Vector3f(0.0f, 1.0f, 0.0f);
            var line = new Line3f(position, direction);
            ClassicAssert.AreEqual(position, line.Position);
            ClassicAssert.AreEqual(direction, line.Direction);
        }

        [Test]
        public void Line3Df_CopyConstructor_InitializesCorrectly()
        {
            var original = new Line3f(new Vector3f(1.0f, 2.0f, 3.0f), new Vector3f(0.0f, 1.0f, 0.0f));
            var copy = original;
            ClassicAssert.AreEqual(original.Position, copy.Position);
            ClassicAssert.AreEqual(original.Direction, copy.Direction);
        }

        [Test]
        public void Line3Df_StaticConstants_AreCorrect()
        {
            ClassicAssert.AreEqual(Vector3f.Zero, Line3f.XAxis.Position);
            ClassicAssert.AreEqual(Vector3f.Right, Line3f.XAxis.Direction);
            ClassicAssert.AreEqual(Vector3f.Zero, Line3f.YAxis.Position);
            ClassicAssert.AreEqual(Vector3f.Up, Line3f.YAxis.Direction);
            ClassicAssert.AreEqual(Vector3f.Zero, Line3f.ZAxis.Position);
            ClassicAssert.AreEqual(Vector3f.Forward, Line3f.ZAxis.Direction);
        }

        [Test]
        public void Line3Df_Equals_ReturnsTrueForEqualLines()
        {
            var line1 = new Line3f(new Vector3f(1.0f, 2.0f, 3.0f), new Vector3f(0.0f, 1.0f, 0.0f));
            var line2 = new Line3f(new Vector3f(1.0f, 2.0f, 3.0f), new Vector3f(0.0f, 1.0f, 0.0f));
            ClassicAssert.IsTrue(line1.Equals(line2));
            ClassicAssert.IsTrue(line1.Equals((object)line2));
        }

        [Test]
        public void Line3Df_Equals_ReturnsFalseForDifferentLines()
        {
            var line1 = new Line3f(new Vector3f(1.0f, 2.0f, 3.0f), new Vector3f(0.0f, 1.0f, 0.0f));
            var line2 = new Line3f(new Vector3f(1.0f, 2.0f, 3.0f), new Vector3f(1.0f, 0.0f, 0.0f));
            ClassicAssert.IsFalse(line1.Equals(line2));
            ClassicAssert.IsFalse(line1.Equals(null));
        }

        [Test]
        public void Line3Df_GetHashCode_ReturnsConsistentHashCode()
        {
            var line1 = new Line3f(new Vector3f(1.0f, 2.0f, 3.0f), new Vector3f(0.0f, 1.0f, 0.0f));
            var line2 = new Line3f(new Vector3f(1.0f, 2.0f, 3.0f), new Vector3f(0.0f, 1.0f, 0.0f));
            ClassicAssert.AreEqual(line1.GetHashCode(), line2.GetHashCode());
        }

        [Test]
        public void Line3Df_ToString_ReturnsFormattedString()
        {
            var line = new Line3f(new Vector3f(1.23f, 4.56f, 7.89f), new Vector3f(0.78f, 0.91f, 0.12f));
            var result = line.ToString().Replace(',' , '.');
            ClassicAssert.IsTrue(result.Contains("1.23"));
            ClassicAssert.IsTrue(result.Contains("4.56"));
        }

        [Test]
        public void Line3Df_EqualityOperator_ReturnsTrueForEqualLines()
        {
            var l1 = new Line3f(new Vector3f(1.0f, 2.0f, 3.0f), new Vector3f(0.0f, 1.0f, 0.0f));
            var l2 = new Line3f(new Vector3f(1.0f, 2.0f, 3.0f), new Vector3f(0.0f, 1.0f, 0.0f));
            ClassicAssert.IsTrue(l1 == l2);
        }

        [Test]
        public void Line3Df_InequalityOperator_ReturnsTrueForDifferentLines()
        {
            var l1 = new Line3f(new Vector3f(1.0f, 2.0f, 3.0f), new Vector3f(0.0f, 1.0f, 0.0f));
            var l2 = new Line3f(new Vector3f(1.0f, 2.0f, 3.0f), new Vector3f(1.0f, 0.0f, 0.0f));
            ClassicAssert.IsTrue(l1 != l2);
        }

        [Test]
        public void Line3Df_GetPoint_ReturnsCorrectPointOnLine()
        {
            var line = new Line3f(new Vector3f(0.0f, 0.0f, 0.0f), new Vector3f(1.0f, 0.0f, 0.0f));
            var point = line.GetPoint(5.0f);
            ClassicAssert.AreEqual(new Vector3f(5.0f, 0.0f, 0.0f), point);
        }

        [Test]
        public void Line3Df_SetFromPoint_SetsLineFromTwoPoints()
        {
            var line = new Line3f();
            var startPoint = new Vector3f(0.0f, 0.0f, 0.0f);
            var endPoint = new Vector3f(5.0f, 0.0f, 0.0f);
            line = new Line3f(startPoint, (endPoint - startPoint).Normalized);
            ClassicAssert.AreEqual(startPoint, line.Position);
            ClassicAssert.AreEqual(new Vector3f(1.0f, 0.0f, 0.0f), line.Direction);
        }

        #region Closest, distance and intersection tests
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

        [Test]
        public void Line3f_DistanceToPoint_ReturnsCorrectDistance()
        {
            var point = new Vector3<float>(0.0f, 5.0f, 0.0f);
            var line = new Line3<float>(new Vector3<float>(0.0f, 0.0f, 0.0f), new Vector3<float>(1.0f, 0.0f, 0.0f));

            var distance = line.DistanceToPoint(in point);

            ClassicAssert.AreEqual(5.0f, distance, EpsilonF);
        }

        [Test]
        public void Line3f_Distance_WithSphereIntersection_ReturnsZero()
        {
            var line = new Line3<float>(Vector3<float>.Zero, new Vector3<float>(1.0f, 0.0f, 0.0f));
            var sphere = new Sphere3<float>(new Vector3<float>(5.0f, 0.0f, 0.0f), 1.0f);

            var distance = line.Distance(in sphere);

            ClassicAssert.AreEqual(0.0f, distance, EpsilonF);
        }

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

    }
}
