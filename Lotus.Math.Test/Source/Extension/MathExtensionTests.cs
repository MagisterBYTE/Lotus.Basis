#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
#endif
using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace Lotus.Maths
{
    /// <summary>
    /// Статический класс для тестирования методов математического модуля.
    /// </summary>
    public static class XMathExtensionTests
    {
        /// <summary>
        /// Тестирование методов <see cref="XMath"/>.
        /// </summary>
        [Test]
        public static void TestMath()
        {
            ClassicAssert.AreEqual(true, (0.00000000002).IsZeroWithEpsilon());
            ClassicAssert.AreEqual(true, (0.000000002f).IsZeroWithEpsilon());

            ClassicAssert.AreEqual(true, (1.00000000002).IsOneWithEpsilon());
            ClassicAssert.AreEqual(true, (1.000000002f).IsOneWithEpsilon());

            ClassicAssert.AreEqual(0, (-000002).Clamp01());
            ClassicAssert.AreEqual(0, (-1.000002f).Clamp01());
            ClassicAssert.AreEqual(1, (2.00002).Clamp01());
            ClassicAssert.AreEqual(1, (1.000002f).Clamp01());

            ClassicAssert.AreEqual(50.0, (550.0).Clamp(20.0, 50.0));
            ClassicAssert.AreEqual(50.0f, (550.0f).Clamp(20.0f, 50.0f));
            ClassicAssert.AreEqual(50, (550).Clamp(20, 50));

            ClassicAssert.AreEqual(20.0, (-550.0).Clamp(20.0, 50.0));
            ClassicAssert.AreEqual(20.0f, (-550.0f).Clamp(20.0f, 50.0f));
            ClassicAssert.AreEqual(20, (-550).Clamp(20, 50));

            ClassicAssert.AreEqual(true, (200.003).Approximately(200.0033, 0.001));
            ClassicAssert.AreEqual(true, (200.003f).Approximately(200.0033f, 0.001f));

            double x1 = 2;
            double x2 = 5;
            double y1 = 0;
            double y2 = 6;
            double px = 4;
            ClassicAssert.AreEqual(4, (px).Remap(x1, x2, y1, y2));

            x1 = 0;
            x2 = 10;
            y1 = 8;
            y2 = 0;
            px = 6;
            ClassicAssert.AreEqual(3.2, (px).Remap(x1, x2, y1, y2), 0.001);


            ClassicAssert.AreEqual(2335.0, (2335.0233).RoundToNearest(1));
            ClassicAssert.AreEqual(2336.0, (2335.0233).RoundToNearest(2));
            ClassicAssert.AreEqual(2340.0, (2335.0233).RoundToNearest(10));
            ClassicAssert.AreEqual(2300.0, (2330.0233).RoundToNearest(100));

            ClassicAssert.AreEqual(1782.6f, (1782.56f).RoundToNearest<float>(0.2f));
            ClassicAssert.AreEqual(1782.4f, (1782.5f).RoundToNearest<float>(0.2f));
            ClassicAssert.AreEqual(1782.4f, (1782.41f).RoundToNearest<float>(0.2f));
        }

        /// <summary>
        /// Тестирование методов <see cref="XMathAngle"/>.
        /// </summary>
        [Test]
        public static void TestMathAngle()
        {
            ClassicAssert.AreEqual(20.0, (20.0).AngleNormalizationFull());
            ClassicAssert.AreEqual(359.0, (359.0).AngleNormalizationFull());
            ClassicAssert.AreEqual(0.0, (360.0).AngleNormalizationFull());
            ClassicAssert.AreEqual(1.0, (361.0).AngleNormalizationFull());
            ClassicAssert.AreEqual(358.0, (-2.0).AngleNormalizationFull());
            ClassicAssert.AreEqual(180.0, (-180.0).AngleNormalizationFull());

            ClassicAssert.AreEqual(20.0f, (20.0f).AngleNormalizationFull<float, float>());
            ClassicAssert.AreEqual(359.0f, (359.0f).AngleNormalizationFull<float, float>());
            ClassicAssert.AreEqual(0.0f, (360.0f).AngleNormalizationFull<float, float>());
            ClassicAssert.AreEqual(1.0f, (361.0f).AngleNormalizationFull<float, float>());
            ClassicAssert.AreEqual(358.0f, (-2.0f).AngleNormalizationFull<float, float>());
            ClassicAssert.AreEqual(180.0f, (-180.0f).AngleNormalizationFull<float, float>());

            ClassicAssert.AreEqual(20.0, (20.0).AngleNormalizationHalf());
            ClassicAssert.AreEqual(-1.0, (359.0).AngleNormalizationHalf());
            ClassicAssert.AreEqual(0.0, (360.0).AngleNormalizationHalf());
            ClassicAssert.AreEqual(1.0, (361.0).AngleNormalizationHalf());
            ClassicAssert.AreEqual(-2.0, (-2.0).AngleNormalizationHalf());
            ClassicAssert.AreEqual(180.0, (-180.0).AngleNormalizationHalf());
            ClassicAssert.AreEqual(-90.0, (270.0).AngleNormalizationHalf());

            ClassicAssert.AreEqual(20.0f, (20.0f).AngleNormalizationHalf<float, float>());
            ClassicAssert.AreEqual(-1.0f, (359.0f).AngleNormalizationHalf<float, float>());
            ClassicAssert.AreEqual(0.0f, (360.0f).AngleNormalizationHalf<float, float>());
            ClassicAssert.AreEqual(1.0f, (361.0f).AngleNormalizationHalf<float, float>());
            ClassicAssert.AreEqual(-2.0f, (-2.0f).AngleNormalizationHalf<float, float>());
            ClassicAssert.AreEqual(180.0f, (-180.0f).AngleNormalizationHalf<float, float>());
            ClassicAssert.AreEqual(-90.0f, (270.0f).AngleNormalizationHalf<float, float>());
        }

        /// <summary>
        /// Тестирование методов ближайшей точки прямой и отрезка.
        /// </summary>
        [Test]
        public static void TestMathClosest2D()
        {
            var linePos = new Vector2f(0, 8);
            var lineDir = new Vector2f(1, -1).Normalized;
            var line = new Line2f(linePos, lineDir);
            var point = new Vector2f(4, 2);
            var result = line.ClosestPoint(in point);
            var distance = line.DistanceToPoint(in point);
            ClassicAssert.AreEqual(true, Vector2f.Approximately(result, new Vector2f(5, 3), 0.1f));
            ClassicAssert.AreEqual(true, (distance).Approximately(1.414f, 0.1f));

            point = new Vector2f(2, 5);
            result = line.ClosestPoint(in point);
            distance = line.DistanceToPoint(in point);
            ClassicAssert.AreEqual(true, Vector2f.Approximately(result, new Vector2f(2.5f, 5.5f), 0.1f));
            ClassicAssert.AreEqual(true, (distance).Approximately(0.707f, 0.1f));

            var segment = new Segment2f(linePos, new Vector2f(8, 0));
            result = segment.ClosestPoint(in point);
            var normalizeDistance = segment.ProjectParameter(in point);
            ClassicAssert.AreEqual(true, Vector2f.Approximately(result, new Vector2f(2.5f, 5.5f), 0.1f));
            ClassicAssert.AreEqual(true, (normalizeDistance).Approximately(0.3f, 0.1f));

            point = new Vector2f(2.5f, 5.5f);
            result = segment.ClosestPoint(in point);
            normalizeDistance = segment.ProjectParameter(in point);
            ClassicAssert.AreEqual(true, Vector2f.Approximately(result, new Vector2f(2.5f, 5.5f), 0.1f));
            ClassicAssert.AreEqual(true, (normalizeDistance).Approximately(0.315f, 0.01f));
        }
    }
}