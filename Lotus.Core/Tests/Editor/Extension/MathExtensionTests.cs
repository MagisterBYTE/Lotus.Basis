using System.Globalization;

using NUnit.Framework;

using UnityEngine;
using UnityEngine.TestTools.Utils;

namespace Lotus.Core.Extension
{
    /// <summary>
    /// Тесты расширений векторов и кватерниона.
    /// </summary>
    public class MathExtensionTests
    {
        #region Main methods
        /// <summary>
        /// Векторы и кватернион записываются через точку с запятой.
        /// </summary>
        [Test]
        public void SerializeToString_FormatsComponents()
        {
            Assert.That(new Vector2(1.5f, -2f).SerializeToString(), Is.EqualTo("1.5;-2"));
            Assert.That(new Vector2Int(3, -4).SerializeToString(), Is.EqualTo("3;-4"));
            Assert.That(new Vector3(1f, 2.5f, 3f).SerializeToString(), Is.EqualTo("1;2.5;3"));
            Assert.That(new Vector3Int(-1, 0, 7).SerializeToString(), Is.EqualTo("-1;0;7"));
            Assert.That(new Vector4(1f, 2f, 3f, 4.25f).SerializeToString(), Is.EqualTo("1;2;3;4.25"));
            Assert.That(new Quaternion(0f, 0.5f, 0f, 1f).SerializeToString(), Is.EqualTo("0;0.5;0;1"));
        }

        /// <summary>
        /// Записанные значения читаются обратно без потерь.
        /// </summary>
        [Test]
        public void SerializeToString_RoundTrips()
        {
            var v2 = new Vector2(0.1f, -123.456f);
            var v2i = new Vector2Int(int.MinValue, int.MaxValue);
            var v3 = new Vector3(0.3f, 1e-7f, 98765.43f);
            var v3i = new Vector3Int(-5, 6, 7);
            var v4 = new Vector4(0.7f, -0.9f, 1f / 3f, float.MaxValue);
            var q = Quaternion.Euler(10f, 20f, 30f);

            Assert.That(XUnityVector2.DeserializeFromString(v2.SerializeToString()), Is.EqualTo(v2));
            Assert.That(XUnityVector2Int.DeserializeFromString(v2i.SerializeToString()), Is.EqualTo(v2i));
            Assert.That(XUnityVector3.DeserializeFromString(v3.SerializeToString()), Is.EqualTo(v3));
            Assert.That(XUnityVector3Int.DeserializeFromString(v3i.SerializeToString()), Is.EqualTo(v3i));
            Assert.That(XUnityVector4.DeserializeFromString(v4.SerializeToString()), Is.EqualTo(v4));
            Assert.That(XUnityQuaternion.DeserializeFromString(q.SerializeToString()), Is.EqualTo(q));
        }

        /// <summary>
        /// Формат записи не зависит от текущей культуры.
        /// </summary>
        [Test]
        public void SerializeToString_IgnoresCurrentCulture()
        {
            var previous = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("ru-RU");

                Assert.That(new Vector2(1.5f, 2.5f).SerializeToString(), Is.EqualTo("1.5;2.5"));
                Assert.That(new Vector3(1.5f, 2.5f, 3.5f).SerializeToString(), Is.EqualTo("1.5;2.5;3.5"));
                Assert.That(new Vector4(1.5f, 2.5f, 3.5f, 4.5f).SerializeToString(), Is.EqualTo("1.5;2.5;3.5;4.5"));
                Assert.That(new Quaternion(0.5f, 0.5f, 0.5f, 0.5f).SerializeToString(), Is.EqualTo("0.5;0.5;0.5;0.5"));
                Assert.That(new Vector2Int(-1, 2).SerializeToString(), Is.EqualTo("-1;2"));
                Assert.That(new Vector3Int(-1, 2, 3).SerializeToString(), Is.EqualTo("-1;2;3"));
            }
            finally
            {
                CultureInfo.CurrentCulture = previous;
            }
        }

        /// <summary>
        /// Двухмерные векторы равны в пределах погрешности.
        /// </summary>
        [Test]
        public void Approximately_Vector2_UsesEpsilon()
        {
            var vector = new Vector2(1f, 1f);

            Assert.That(vector.Approximately(new Vector2(1.005f, 0.995f)), Is.True);
            Assert.That(vector.Approximately(new Vector2(1.1f, 1f)), Is.False);
            Assert.That(vector.Approximately(new Vector2(1f, 1.1f)), Is.False);
            Assert.That(vector.Approximately(new Vector2(1.1f, 1f), 0.5f), Is.True);
        }

        /// <summary>
        /// Трехмерные векторы равны в пределах погрешности.
        /// </summary>
        [Test]
        public void Approximately_Vector3_UsesEpsilon()
        {
            var vector = Vector3.one;

            Assert.That(vector.Approximately(new Vector3(1.005f, 1f, 0.995f)), Is.True);
            Assert.That(vector.Approximately(new Vector3(1.1f, 1f, 1f)), Is.False);
            Assert.That(vector.Approximately(new Vector3(1f, 1.1f, 1f)), Is.False);
            Assert.That(vector.Approximately(new Vector3(1f, 1f, 1.1f)), Is.False);
        }

        /// <summary>
        /// Сравнение в плоскости XZ не учитывает координату Y.
        /// </summary>
        [Test]
        public void ApproximatelyPlaneXZ_IgnoresY()
        {
            var vector = Vector3.one;

            Assert.That(vector.ApproximatelyPlaneXZ(new Vector3(1f, 100f, 1f)), Is.True);
            Assert.That(vector.ApproximatelyPlaneXZ(new Vector3(2f, 1f, 1f)), Is.False);
            Assert.That(vector.ApproximatelyPlaneXZ(new Vector3(1f, 1f, 2f)), Is.False);
        }

        /// <summary>
        /// Сравнение по углу учитывает допустимый угол и длину векторов.
        /// </summary>
        [Test]
        public void ApproximatelyFromAngle_ChecksAngleAndLength()
        {
            var v2 = Vector2.right;
            var rotated2 = (Vector2)(Quaternion.Euler(0f, 0f, 5f) * Vector3.right);

            Assert.That(v2.ApproximatelyFromAngle(rotated2, 10f), Is.True);
            Assert.That(v2.ApproximatelyFromAngle(rotated2, 2f), Is.False);
            Assert.That(v2.ApproximatelyFromAngle(v2 * 2f, 10f), Is.False);

            var v3 = Vector3.forward;
            var rotated3 = Quaternion.Euler(0f, 5f, 0f) * v3;

            Assert.That(v3.ApproximatelyFromAngle(rotated3, 10f), Is.True);
            Assert.That(v3.ApproximatelyFromAngle(rotated3, 2f), Is.False);
            Assert.That(v3.ApproximatelyFromAngle(v3 * 2f, 10f), Is.False);

            Assert.That(Vector2.zero.ApproximatelyFromAngle(Vector2.zero), Is.True);
            Assert.That(Vector3.zero.ApproximatelyFromAngle(Vector3.zero), Is.True);
        }

        /// <summary>
        /// Перпендикуляры поворачивают вектор на 90 градусов.
        /// </summary>
        [Test]
        public void Perpendiculars_RotateVector()
        {
            var vector = new Vector2(3f, 4f);

            Assert.That(vector.PerpToCCW(), Is.EqualTo(new Vector2(-4f, 3f)));
            Assert.That(vector.PerpToCW(), Is.EqualTo(new Vector2(4f, -3f)));
            Assert.That(vector.UnitPerpToCCW(), Is.EqualTo(new Vector2(-0.8f, 0.6f)).Using(Vector2EqualityComparer.Instance));
            Assert.That(vector.UnitPerpToCW(), Is.EqualTo(new Vector2(0.8f, -0.6f)).Using(Vector2EqualityComparer.Instance));
            Assert.That(Vector2.zero.UnitPerpToCCW(), Is.EqualTo(Vector2.zero));
            Assert.That(Vector2.zero.UnitPerpToCW(), Is.EqualTo(Vector2.zero));
        }

        /// <summary>
        /// Обе перегрузки DotPerp возвращают одинаковый результат.
        /// </summary>
        [Test]
        public void DotPerp_ReturnsCrossProduct()
        {
            var vector = new Vector2(2f, 3f);
            var other = new Vector2(4f, 5f);

            Assert.That(vector.DotPerp(other), Is.EqualTo(-2f));
            Assert.That(vector.DotPerp(ref other), Is.EqualTo(-2f));
        }

        /// <summary>
        /// Перевод в целочисленный вектор отбрасывает дробную часть.
        /// </summary>
        [Test]
        public void ToInt_TruncatesComponents()
        {
            Assert.That(new Vector2(1.9f, -2.9f).ToInt(), Is.EqualTo(new Vector2Int(1, -2)));
            Assert.That(new Vector3(1.9f, -2.9f, 3.1f).ToInt(), Is.EqualTo(new Vector3Int(1, -2, 3)));
        }

        /// <summary>
        /// Компоненты вектора переносятся в стороны RectOffset.
        /// </summary>
        [Test]
        public void ToRectOffset_MapsComponents()
        {
            var offset = new Vector4(1f, 2f, 3f, 4f).ToRectOffset();

            Assert.That(offset.left, Is.EqualTo(1));
            Assert.That(offset.top, Is.EqualTo(2));
            Assert.That(offset.right, Is.EqualTo(3));
            Assert.That(offset.bottom, Is.EqualTo(4));
        }
        #endregion
    }
}
