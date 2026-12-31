using NUnit.Framework;

using UnityEngine;

namespace Lotus.Core.Helpers
{
    /// <summary>
    /// Тесты хелперов векторов и кватерниона.
    /// </summary>
    public class MathHelperTests
    {
        #region Main methods
        /// <summary>
        /// Векторы и кватернион читаются из строки с разделителем точка с запятой.
        /// </summary>
        [Test]
        public void DeserializeFromString_ReadsComponents()
        {
            Assert.That(XUnityVector2.DeserializeFromString("1.5;-2"), Is.EqualTo(new Vector2(1.5f, -2f)));
            Assert.That(XUnityVector2Int.DeserializeFromString("3;-4"), Is.EqualTo(new Vector2Int(3, -4)));
            Assert.That(XUnityVector3.DeserializeFromString("1;2.5;3"), Is.EqualTo(new Vector3(1f, 2.5f, 3f)));
            Assert.That(XUnityVector3Int.DeserializeFromString("-1;0;7"), Is.EqualTo(new Vector3Int(-1, 0, 7)));
            Assert.That(XUnityVector4.DeserializeFromString("1;2;3;4.25"), Is.EqualTo(new Vector4(1f, 2f, 3f, 4.25f)));
            Assert.That(XUnityQuaternion.DeserializeFromString("0;0.5;0;1"), Is.EqualTo(new Quaternion(0f, 0.5f, 0f, 1f)));
        }

        /// <summary>
        /// Объект преобразуется в Vector2 или Vector2Int по фактическому типу.
        /// </summary>
        [Test]
        public void ToVector_Vector2_ConvertsSupportedValues()
        {
            var vector = new Vector2(1.9f, -2.1f);
            var vectorInt = new Vector2Int(3, -4);

            Assert.That(XUnityVector2.ToVector(vector), Is.EqualTo(vector));
            Assert.That(XUnityVector2.ToVector("1.5;-2"), Is.EqualTo(new Vector2(1.5f, -2f)));
            Assert.That(XUnityVector2.ToVector(vectorInt), Is.EqualTo(new Vector2(3f, -4f)));
            Assert.That(XUnityVector2.ToVector(null), Is.EqualTo(Vector2.zero));

            Assert.That(XUnityVector2Int.ToVector(vectorInt), Is.EqualTo(vectorInt));
            Assert.That(XUnityVector2Int.ToVector("3;-4"), Is.EqualTo(vectorInt));
            Assert.That(XUnityVector2Int.ToVector(vector), Is.EqualTo(new Vector2Int(1, -2)));
            Assert.That(XUnityVector2Int.ToVector(null), Is.EqualTo(Vector2Int.zero));
        }

        /// <summary>
        /// Объект преобразуется в Vector3 или Vector3Int по фактическому типу.
        /// </summary>
        [Test]
        public void ToVector_Vector3_ConvertsSupportedValues()
        {
            var vector = new Vector3(1.9f, -2.1f, 3.8f);
            var vectorInt = new Vector3Int(-1, 0, 7);

            Assert.That(XUnityVector3.ToVector(vector), Is.EqualTo(vector));
            Assert.That(XUnityVector3.ToVector("1;2.5;3"), Is.EqualTo(new Vector3(1f, 2.5f, 3f)));
            Assert.That(XUnityVector3.ToVector(vectorInt), Is.EqualTo(new Vector3(-1f, 0f, 7f)));
            Assert.That(XUnityVector3.ToVector(null), Is.EqualTo(Vector3.zero));

            Assert.That(XUnityVector3Int.ToVector(vectorInt), Is.EqualTo(vectorInt));
            Assert.That(XUnityVector3Int.ToVector("-1;0;7"), Is.EqualTo(vectorInt));
            Assert.That(XUnityVector3Int.ToVector(vector), Is.EqualTo(new Vector3Int(1, -2, 3)));
            Assert.That(XUnityVector3Int.ToVector(null), Is.EqualTo(Vector3Int.zero));
        }

        /// <summary>
        /// Объект преобразуется в Vector4 или Quaternion по фактическому типу.
        /// </summary>
        [Test]
        public void ToVector_Vector4AndQuaternion_ConvertsSupportedValues()
        {
            var vector4 = new Vector4(1f, 2f, 3f, 4f);
            var vector3 = new Vector3(1f, 2f, 3f);
            var quaternion = new Quaternion(0f, 0.5f, 0f, 1f);

            Assert.That(XUnityVector4.ToVector(vector4), Is.EqualTo(vector4));
            Assert.That(XUnityVector4.ToVector("1;2;3;4.25"), Is.EqualTo(new Vector4(1f, 2f, 3f, 4.25f)));
            Assert.That(XUnityVector4.ToVector(vector3), Is.EqualTo(new Vector4(1f, 2f, 3f, 0f)));
            Assert.That(XUnityVector4.ToVector(null), Is.EqualTo(Vector4.zero));

            Assert.That(XUnityQuaternion.ToQuaternion(quaternion), Is.EqualTo(quaternion));
            Assert.That(XUnityQuaternion.ToQuaternion("0;0.5;0;1"), Is.EqualTo(quaternion));
            Assert.That(XUnityQuaternion.ToQuaternion(vector4), Is.EqualTo(new Quaternion(1f, 2f, 3f, 4f)));
            Assert.That(XUnityQuaternion.ToQuaternion(null), Is.EqualTo(Quaternion.identity));
        }
        #endregion
    }
}
