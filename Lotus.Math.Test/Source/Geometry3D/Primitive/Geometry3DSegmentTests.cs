using NUnit.Framework;
using NUnit.Framework.Legacy;
using System;
using System.Globalization;

namespace Lotus.Maths
{
    [TestFixture]
    public class Geometry3DSegmentTests
    {
        private const double EpsilonD = 0.00001;
        private const float EpsilonF = 0.00001f;

        #region Constructors Tests
        [Test]
        public void Segment3_Constructor_InitializesCorrectly()
        {
            var start = new Vector3<float>(0.0f, 0.0f, 0.0f);
            var end = new Vector3<float>(5.0f, 0.0f, 0.0f);
            var segment = new Segment3<float>(start, end);
            ClassicAssert.AreEqual(start, segment.Start);
            ClassicAssert.AreEqual(end, segment.End);
        }

        [Test]
        public void Segment3_Constructor_FromRay_UsesRealLength()
        {
            var ray = new Ray3<double>(1.0, 0.0, 0.0, 0.0, 0.0, 10.0);
            var segment = new Segment3<double>(in ray, 2.0);
            ClassicAssert.AreEqual(new Vector3<double>(1.0, 0.0, 2.0), segment.End);
            ClassicAssert.AreEqual(2.0, segment.Length, EpsilonD);
        }
        #endregion

        #region Properties Tests
        [Test]
        public void Segment3_Center_ReturnsMiddlePoint()
        {
            var segment = new Segment3<float>(0.0f, 0.0f, 0.0f, 10.0f, 4.0f, -2.0f);
            var center = segment.Center;
            ClassicAssert.AreEqual(5.0f, center.X, EpsilonF);
            ClassicAssert.AreEqual(2.0f, center.Y, EpsilonF);
            ClassicAssert.AreEqual(-1.0f, center.Z, EpsilonF);
        }

        [Test]
        public void Segment3_Center_IntegerType_IsNotTruncatedToZero()
        {
            var segment = new Segment3<int>(0, 0, 0, 10, 20, 30);
            ClassicAssert.AreEqual(new Vector3<int>(5, 10, 15), segment.Center);
        }

        [Test]
        public void Segment3_Direction_AndDirectionUnit_AreCorrect()
        {
            var segment = new Segment3<float>(0.0f, 0.0f, 0.0f, 5.0f, 0.0f, 0.0f);
            ClassicAssert.AreEqual(new Vector3<float>(5.0f, 0.0f, 0.0f), segment.Direction);
            ClassicAssert.AreEqual(1.0f, segment.DirectionUnit.X, EpsilonF);
            ClassicAssert.AreEqual(1.0f, segment.DirectionUnit.Length, EpsilonF);
            ClassicAssert.AreEqual(5.0f, segment.Length, EpsilonF);
        }

        [Test]
        public void Segment3_IsDegenerate_DetectsZeroLength()
        {
            ClassicAssert.IsTrue(Segment3<double>.Zero.IsDegenerate);
            ClassicAssert.IsFalse(new Segment3<double>(0.0, 0.0, 0.0, 0.0, 0.0, 1.0).IsDegenerate);
        }
        #endregion

        #region System methods Tests
        [Test]
        public void Segment3_Equals_ReturnsTrueForEqualSegments()
        {
            var segment1 = new Segment3<float>(0.0f, 0.0f, 0.0f, 5.0f, 0.0f, 0.0f);
            var segment2 = new Segment3<float>(0.0f, 0.0f, 0.0f, 5.0f, 0.0f, 0.0f);
            ClassicAssert.IsTrue(segment1.Equals(segment2));
            ClassicAssert.IsTrue(segment1.Equals((object)segment2));
            ClassicAssert.IsTrue(segment1 == segment2);
            ClassicAssert.AreEqual(segment1.GetHashCode(), segment2.GetHashCode());
        }

        [Test]
        public void Segment3_Equals_ReturnsFalseForDifferentSegments()
        {
            var segment1 = new Segment3<float>(0.0f, 0.0f, 0.0f, 5.0f, 0.0f, 0.0f);
            var segment2 = new Segment3<float>(0.0f, 0.0f, 0.0f, 10.0f, 0.0f, 0.0f);
            ClassicAssert.IsFalse(segment1.Equals(segment2));
            ClassicAssert.IsFalse(segment1.Equals(null));
            ClassicAssert.IsTrue(segment1 != segment2);
        }

        [Test]
        public void Segment3_ToString_ReturnsFormattedString()
        {
            var segment = new Segment3<double>(1.23, 4.56, 7.89, 10.12, 13.45, 16.78);
            var result = segment.ToString(null, CultureInfo.InvariantCulture);
            ClassicAssert.AreEqual("Start = 1.23, 4.56, 7.89; End = 10.12, 13.45, 16.78", result);
        }

        [Test]
        public void Segment3_Serialization_RoundTrips()
        {
            var segment = new Segment3<double>(1.5, -2.25, 3.0, 4.0, 5.5, -6.0);
            var restored = Segment3<double>.DeserializeFromString(segment.SerializeToString());
            ClassicAssert.AreEqual(segment, restored);
        }
        #endregion

        #region Main methods Tests
        [Test]
        public void Segment3_ClosestPoint_ClampsToEnds()
        {
            var segment = new Segment3<double>(0.0, 0.0, 0.0, 10.0, 0.0, 0.0);
            ClassicAssert.AreEqual(new Vector3<double>(0.0, 0.0, 0.0), segment.ClosestPoint(new Vector3<double>(-5.0, 1.0, 0.0)));
            ClassicAssert.AreEqual(new Vector3<double>(10.0, 0.0, 0.0), segment.ClosestPoint(new Vector3<double>(15.0, 1.0, 0.0)));
            ClassicAssert.AreEqual(new Vector3<double>(4.0, 0.0, 0.0), segment.ClosestPoint(new Vector3<double>(4.0, 3.0, 0.0)));
        }

        [Test]
        public void Segment3_DistanceToPoint_ReturnsCorrectDistance()
        {
            var segment = new Segment3<double>(0.0, 0.0, 0.0, 10.0, 0.0, 0.0);
            ClassicAssert.AreEqual(3.0, segment.DistanceToPoint(new Vector3<double>(4.0, 3.0, 0.0)), EpsilonD);
            ClassicAssert.AreEqual(5.0, segment.DistanceToPoint(new Vector3<double>(13.0, 4.0, 0.0)), EpsilonD);
        }

        [Test]
        public void Segment3_Contains_PointOnSegment_ReturnsTrue()
        {
            var segment = new Segment3<double>(0.0, 0.0, 0.0, 10.0, 10.0, 10.0);
            ClassicAssert.IsTrue(segment.Contains(new Vector3<double>(5.0, 5.0, 5.0), EpsilonD));
            ClassicAssert.IsFalse(segment.Contains(new Vector3<double>(11.0, 11.0, 11.0), EpsilonD));
        }

        [Test]
        public void Segment3_ClosestPoints_SkewSegments_ReturnsCommonPerpendicular()
        {
            var a = new Segment3<double>(-1.0, 0.0, 0.0, 1.0, 0.0, 0.0);
            var b = new Segment3<double>(0.0, -1.0, 2.0, 0.0, 1.0, 2.0);
            Segment3<double>.ClosestPoints(in a, in b, out var pointOnA, out var pointOnB);
            ClassicAssert.AreEqual(Vector3<double>.Zero, pointOnA);
            ClassicAssert.AreEqual(new Vector3<double>(0.0, 0.0, 2.0), pointOnB);
            ClassicAssert.AreEqual(2.0, a.DistanceToSegment(in b), EpsilonD);
        }

        [Test]
        public void Segment3_ClosestPoints_ClampedToEndpoints()
        {
            var a = new Segment3<double>(0.0, 0.0, 0.0, 1.0, 0.0, 0.0);
            var b = new Segment3<double>(3.0, -1.0, 0.0, 3.0, 1.0, 0.0);
            Segment3<double>.ClosestPoints(in a, in b, out var pointOnA, out var pointOnB);
            ClassicAssert.AreEqual(new Vector3<double>(1.0, 0.0, 0.0), pointOnA);
            ClassicAssert.AreEqual(new Vector3<double>(3.0, 0.0, 0.0), pointOnB);
        }

        [Test]
        public void Segment3_ClosestPoints_ParallelSegments_ReturnsCorrectDistance()
        {
            var a = new Segment3<double>(0.0, 0.0, 0.0, 10.0, 0.0, 0.0);
            var b = new Segment3<double>(2.0, 3.0, 0.0, 5.0, 3.0, 0.0);
            ClassicAssert.AreEqual(3.0, a.DistanceToSegment(in b), EpsilonD);
        }

        [Test]
        public void Segment3_ClosestPoints_DegenerateSegments_Work()
        {
            var point = new Segment3<double>(0.0, 5.0, 0.0, 0.0, 5.0, 0.0);
            var segment = new Segment3<double>(-1.0, 0.0, 0.0, 1.0, 0.0, 0.0);
            ClassicAssert.AreEqual(5.0, point.DistanceToSegment(in segment), EpsilonD);
            ClassicAssert.AreEqual(5.0, segment.DistanceToSegment(in point), EpsilonD);
        }

        [Test]
        public void Segment3_TryIntersect_CrossingSegments_ReturnsPoint()
        {
            var a = new Segment3<double>(-1.0, 0.0, 0.0, 1.0, 0.0, 0.0);
            var b = new Segment3<double>(0.0, -1.0, 0.0, 0.0, 1.0, 0.0);
            ClassicAssert.IsTrue(Segment3<double>.TryIntersect(in a, in b, out var point));
            ClassicAssert.AreEqual(Vector3<double>.Zero, point);
        }

        [Test]
        public void Segment3_TryIntersect_SkewSegments_ReturnsFalse()
        {
            var a = new Segment3<double>(-1.0, 0.0, 0.0, 1.0, 0.0, 0.0);
            var b = new Segment3<double>(0.0, -1.0, 1.0, 0.0, 1.0, 1.0);
            ClassicAssert.IsFalse(Segment3<double>.TryIntersect(in a, in b, out _));
        }

        [Test]
        public void Segment3_TryIntersectPlane_CrossingSegment_ReturnsPoint()
        {
            var segment = new Segment3<double>(1.0, -2.0, 0.0, 1.0, 6.0, 0.0);
            ClassicAssert.IsTrue(segment.TryIntersectPlane(Plane3<double>.XZ, out var point));
            ClassicAssert.AreEqual(new Vector3<double>(1.0, 0.0, 0.0), point);
        }

        [Test]
        public void Segment3_TryIntersectPlane_OneSide_ReturnsFalse()
        {
            var segment = new Segment3<double>(1.0, 2.0, 0.0, 1.0, 6.0, 0.0);
            ClassicAssert.IsFalse(segment.TryIntersectPlane(Plane3<double>.XZ, out _));
        }

        [Test]
        public void Segment3_IntersectsWith_Sphere()
        {
            var sphere = new Sphere3<double>(Vector3<double>.Zero, 1.0);
            ClassicAssert.IsTrue(new Segment3<double>(-5.0, 0.5, 0.0, 5.0, 0.5, 0.0).IntersectsWith(in sphere));
            ClassicAssert.IsFalse(new Segment3<double>(-5.0, 2.0, 0.0, 5.0, 2.0, 0.0).IntersectsWith(in sphere));
            ClassicAssert.IsFalse(new Segment3<double>(2.0, 0.0, 0.0, 5.0, 0.0, 0.0).IntersectsWith(in sphere));
        }

        [Test]
        public void Segment3_Split_ReturnsTwoHalves()
        {
            var segment = new Segment3<double>(0.0, 0.0, 0.0, 10.0, 0.0, 0.0);
            var (first, second) = segment.Split(0.3);
            ClassicAssert.AreEqual(new Vector3<double>(3.0, 0.0, 0.0), first.End);
            ClassicAssert.AreEqual(first.End, second.Start);
            ClassicAssert.AreEqual(segment.End, second.End);
        }

        [Test]
        public void Segment3_GetPointAtDistance_ReturnsPoint()
        {
            var segment = new Segment3<double>(0.0, 0.0, 0.0, 0.0, 0.0, 10.0);
            ClassicAssert.AreEqual(new Vector3<double>(0.0, 0.0, 4.0), segment.GetPointAtDistance(4.0));
        }
        #endregion
    }
}
