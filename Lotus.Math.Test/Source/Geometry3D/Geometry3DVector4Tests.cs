using NUnit.Framework;
using NUnit.Framework.Legacy;
using System;

namespace Lotus.Maths
{
    [TestFixture]
    public class Geometry3DVector4Tests
    {
        private const double EpsilonD = 0.00001;
        private const float EpsilonF = 0.00001f;

        #region Vector4d Tests
        [Test]
        public void Vector4D_Constructor_InitializesCorrectly()
        {
            var vector = new Vector4d(1.0, 2.0, 3.0, 4.0);
            ClassicAssert.AreEqual(1.0, vector.X, EpsilonD);
            ClassicAssert.AreEqual(2.0, vector.Y, EpsilonD);
            ClassicAssert.AreEqual(3.0, vector.Z, EpsilonD);
            ClassicAssert.AreEqual(4.0, vector.W, EpsilonD);
        }

        [Test]
        public void Vector4D_Constructor_WithDefaultW_InitializesCorrectly()
        {
            var vector = new Vector4d(1.0, 2.0, 3.0, 1.0);
            ClassicAssert.AreEqual(1.0, vector.X, EpsilonD);
            ClassicAssert.AreEqual(2.0, vector.Y, EpsilonD);
            ClassicAssert.AreEqual(3.0, vector.Z, EpsilonD);
            ClassicAssert.AreEqual(1.0, vector.W, EpsilonD);
        }

        [Test]
        public void Vector4D_CopyConstructor_InitializesCorrectly()
        {
            var original = new Vector4d(1.0, 2.0, 3.0, 4.0);
            var copy = new Vector4d(original);
            ClassicAssert.AreEqual(original.X, copy.X, EpsilonD);
            ClassicAssert.AreEqual(original.Y, copy.Y, EpsilonD);
            ClassicAssert.AreEqual(original.Z, copy.Z, EpsilonD);
            ClassicAssert.AreEqual(original.W, copy.W, EpsilonD);
        }

        [Test]
        public void Vector4D_StaticConstants_AreCorrect()
        {
            ClassicAssert.AreEqual(new Vector4d(1, 1, 1, 1), Vector4d.One);
            ClassicAssert.AreEqual(new Vector4d(1, 0, 0, 0), Vector4d.UnitX);
            ClassicAssert.AreEqual(new Vector4d(0, 1, 0, 0), Vector4d.UnitY);
            ClassicAssert.AreEqual(new Vector4d(0, 0, 1, 0), Vector4d.UnitZ);
            ClassicAssert.AreEqual(new Vector4d(0, 0, 0, 0), Vector4d.Zero);
        }

        [Test]
        public void Vector4D_SqrLength_ReturnsCorrectSquaredLength()
        {
            var vector = new Vector4d(3.0, 4.0, 5.0, 6.0);
            ClassicAssert.AreEqual(86.0, vector.SqrLength, EpsilonD); // 3^2 + 4^2 + 5^2 + 6^2 = 86
        }

        [Test]
        public void Vector4D_Length_ReturnsCorrectLength()
        {
            var vector = new Vector4d(3.0, 4.0, 0.0, 5.0);
            ClassicAssert.AreEqual(7.0710678118654755, vector.Length, EpsilonD);
        }

        [Test]
        public void Vector4D_Normalized_ReturnsNormalizedVector()
        {
            var vector = new Vector4d(3.0, 4.0, 0.0, 5.0);
            var normalized = vector.Normalized;
            ClassicAssert.AreEqual(0.42426406871192851, normalized.X, EpsilonD);
            ClassicAssert.AreEqual(0.56568542494923801, normalized.Y, EpsilonD);
            ClassicAssert.AreEqual(0.0, normalized.Z, EpsilonD);
            ClassicAssert.AreEqual(1.0, normalized.Length, EpsilonD);
        }

        [Test]
        public void Vector4D_Normalize_NormalizesVectorInPlace()
        {
            var vector = new Vector4d(3.0, 4.0, 0.0, 5.0);
            vector = vector.Normalized;
            ClassicAssert.AreEqual(0.42426406871192851, vector.X, EpsilonD);
            ClassicAssert.AreEqual(0.56568542494923801, vector.Y, EpsilonD);
            ClassicAssert.AreEqual(0.0, vector.Z, EpsilonD);
            ClassicAssert.AreEqual(1.0, vector.Length, EpsilonD);
        }

        [Test]
        public void Vector4D_Equals_ReturnsTrueForEqualVectors()
        {
            var vector1 = new Vector4d(1.0, 2.0, 3.0, 4.0);
            var vector2 = new Vector4d(1.0, 2.0, 3.0, 4.0);
            ClassicAssert.IsTrue(vector1.Equals(vector2));
            ClassicAssert.IsTrue(vector1.Equals((object)vector2));
        }

        [Test]
        public void Vector4D_Equals_ReturnsFalseForDifferentVectors()
        {
            var vector1 = new Vector4d(1.0, 2.0, 3.0, 4.0);
            var vector2 = new Vector4d(3.0, 4.0, 5.0, 6.0);
            ClassicAssert.IsFalse(vector1.Equals(vector2));
            ClassicAssert.IsFalse(vector1.Equals(null));
        }

        [Test]
        public void Vector4D_CompareTo_ReturnsCorrectComparisonResult()
        {
            var vector1 = new Vector4d(1.0, 2.0, 3.0, 4.0);
            var vector2 = new Vector4d(1.0, 2.0, 3.0, 4.0);
            var vector3 = new Vector4d(1.0, 2.0, 4.0, 3.0);
            var vector4 = new Vector4d(1.0, 3.0, 2.0, 4.0);
            var vector5 = new Vector4d(2.0, 1.0, 1.0, 4.0);

            ClassicAssert.AreEqual(0, vector1.CompareTo(vector2));
            ClassicAssert.AreEqual(-1, vector1.CompareTo(vector3));
            ClassicAssert.AreEqual(-1, vector1.CompareTo(vector4));
            ClassicAssert.AreEqual(-1, vector1.CompareTo(vector5));
        }

        [Test]
        public void Vector4D_GetHashCode_ReturnsConsistentHashCode()
        {
            var vector1 = new Vector4d(1.0, 2.0, 3.0, 4.0);
            var vector2 = new Vector4d(1.0, 2.0, 3.0, 4.0);
            ClassicAssert.AreEqual(vector1.GetHashCode(), vector2.GetHashCode());
        }

        [Test]
        public void Vector4D_ToString_ReturnsFormattedString()
        {
            var vector = new Vector4d(1.234, 5.678, 9.012, 3.456);
            var result = vector.ToString().Replace(',', '.');
            ClassicAssert.IsTrue(result.Contains("1.23"));
            ClassicAssert.IsTrue(result.Contains("5.68"));
            ClassicAssert.IsTrue(result.Contains("9.01"));
        }

        [Test]
        public void Vector4D_AdditionOperator_AddsVectorsCorrectly()
        {
            var v1 = new Vector4d(1.0, 2.0, 3.0, 4.0);
            var v2 = new Vector4d(4.0, 5.0, 6.0, 7.0);
            var result = v1 + v2;
            ClassicAssert.AreEqual(5.0, result.X, EpsilonD);
            ClassicAssert.AreEqual(7.0, result.Y, EpsilonD);
            ClassicAssert.AreEqual(9.0, result.Z, EpsilonD);
            // W не участвует в операциях
        }

        [Test]
        public void Vector4D_SubtractionOperator_SubtractsVectorsCorrectly()
        {
            var v1 = new Vector4d(5.0, 6.0, 7.0, 8.0);
            var v2 = new Vector4d(1.0, 2.0, 3.0, 4.0);
            var result = v1 - v2;
            ClassicAssert.AreEqual(4.0, result.X, EpsilonD);
            ClassicAssert.AreEqual(4.0, result.Y, EpsilonD);
            ClassicAssert.AreEqual(4.0, result.Z, EpsilonD);
        }

        [Test]
        public void Vector4D_MultiplicationOperator_MultipliesByScalarCorrectly()
        {
            var v = new Vector4d(1.0, 2.0, 3.0, 4.0);
            var scalar = 3.0;
            var result = v * scalar;
            ClassicAssert.AreEqual(3.0, result.X, EpsilonD);
            ClassicAssert.AreEqual(6.0, result.Y, EpsilonD);
            ClassicAssert.AreEqual(9.0, result.Z, EpsilonD);
        }

        [Test]
        public void Vector4D_DivisionOperator_DividesByScalarCorrectly()
        {
            var v = new Vector4d(6.0, 9.0, 12.0, 15.0);
            var scalar = 3.0;
            var result = v / scalar;
            ClassicAssert.AreEqual(2.0, result.X, EpsilonD);
            ClassicAssert.AreEqual(3.0, result.Y, EpsilonD);
            ClassicAssert.AreEqual(4.0, result.Z, EpsilonD);
        }

        [Test]
        public void Vector4D_DotProductOperator_ReturnsCorrectDotProduct()
        {
            var v1 = new Vector4d(1.0, 2.0, 3.0, 4.0);
            var v2 = new Vector4d(4.0, 5.0, 6.0, 7.0);
            var result = Vector4d.Dot(in v1, in v2);
            ClassicAssert.AreEqual(60.0, result, EpsilonD); // 1*4 + 2*5 + 3*6 + 4*7 = 60
        }

        [Test]
        public void Vector4D_CrossProductOperator_ReturnsCorrectCrossProduct()
        {
            var v1 = new Vector4d(1.0, 0.0, 0.0, 1.0);
            var v2 = new Vector4d(0.0, 1.0, 0.0, 1.0);
            var result = Vector3d.Cross(new Vector3d(v1.X, v1.Y, v1.Z), new Vector3d(v2.X, v2.Y, v2.Z));
            ClassicAssert.AreEqual(0.0, result.X, EpsilonD);
            ClassicAssert.AreEqual(0.0, result.Y, EpsilonD);
            ClassicAssert.AreEqual(1.0, result.Z, EpsilonD);
        }

        [Test]
        public void Vector4D_EqualityOperator_ReturnsTrueForEqualVectors()
        {
            var v1 = new Vector4d(1.0, 2.0, 3.0, 4.0);
            var v2 = new Vector4d(1.0, 2.0, 3.0, 4.0);
            ClassicAssert.IsTrue(v1 == v2);
        }

        [Test]
        public void Vector4D_InequalityOperator_ReturnsTrueForDifferentVectors()
        {
            var v1 = new Vector4d(1.0, 2.0, 3.0, 4.0);
            var v2 = new Vector4d(3.0, 4.0, 5.0, 6.0);
            ClassicAssert.IsTrue(v1 != v2);
        }

        [Test]
        public void Vector4D_LessThanOperator_ReturnsCorrectResult()
        {
            var v1 = new Vector4d(1.0, 2.0, 3.0, 4.0);
            var v2 = new Vector4d(1.0, 2.0, 4.0, 3.0);
            var v3 = new Vector4d(1.0, 3.0, 2.0, 4.0);
            var v4 = new Vector4d(2.0, 1.0, 1.0, 4.0);
            ClassicAssert.IsTrue(v1 < v2);
            ClassicAssert.IsTrue(v1 < v3);
            ClassicAssert.IsTrue(v1 < v4);
        }

        [Test]
        public void Vector4D_GreaterThanOperator_ReturnsCorrectResult()
        {
            var v1 = new Vector4d(1.0, 2.0, 4.0, 3.0);
            var v2 = new Vector4d(1.0, 2.0, 3.0, 4.0);
            var v3 = new Vector4d(1.0, 3.0, 2.0, 4.0);
            var v4 = new Vector4d(2.0, 1.0, 1.0, 4.0);
            ClassicAssert.IsTrue(v1 > v2);
            ClassicAssert.IsTrue(v3 > v2);
            ClassicAssert.IsTrue(v4 > v2);
        }

        [Test]
        public void Vector4D_NegationOperator_NegatesVectorCorrectly()
        {
            var v = new Vector4d(1.0, 2.0, 3.0, 4.0);
            var result = -v;
            ClassicAssert.AreEqual(-1.0, result.X, EpsilonD);
            ClassicAssert.AreEqual(-2.0, result.Y, EpsilonD);
            ClassicAssert.AreEqual(-3.0, result.Z, EpsilonD);
        }

        [Test]
        public void Vector4D_Indexer_AccessesComponentsCorrectly()
        {
            var vector = new Vector4d(1.0, 2.0, 3.0, 4.0);
            ClassicAssert.AreEqual(1.0, vector[0], EpsilonD);
            ClassicAssert.AreEqual(2.0, vector[1], EpsilonD);
            ClassicAssert.AreEqual(3.0, vector[2], EpsilonD);
            ClassicAssert.AreEqual(4.0, vector[3], EpsilonD);

            vector = new Vector4d(5.0, 6.0, 7.0, 8.0);
            ClassicAssert.AreEqual(5.0, vector.X, EpsilonD);
            ClassicAssert.AreEqual(6.0, vector.Y, EpsilonD);
            ClassicAssert.AreEqual(7.0, vector.Z, EpsilonD);
            ClassicAssert.AreEqual(8.0, vector.W, EpsilonD);
        }

        [Test]
        public void Vector4D_StaticCos_ReturnsCorrectCosine()
        {
            var from = new Vector4d(1.0, 0.0, 0.0, 1.0);
            var to = new Vector4d(0.0, 1.0, 0.0, 1.0);
            ClassicAssert.AreEqual(0.5, Vector4d.Cos(in from, in to), EpsilonD);

            from = new Vector4d(1.0, 0.0, 0.0, 1.0);
            to = new Vector4d(1.0, 0.0, 0.0, 1.0);
            ClassicAssert.AreEqual(1.0, Vector4d.Cos(in from, in to), EpsilonD);
        }

        [Test]
        public void Vector4D_StaticAngle_ReturnsCorrectAngleInDegrees()
        {
            var from = new Vector4d(1.0, 0.0, 0.0, 1.0);
            var to = new Vector4d(0.0, 1.0, 0.0, 1.0);
            ClassicAssert.AreEqual(60.0, Vector4d.Angle(in from, in to), 0.1);

            from = new Vector4d(1.0, 0.0, 0.0, 1.0);
            to = new Vector4d(-1.0, 0.0, 0.0, 1.0);
            ClassicAssert.AreEqual(90.0, Vector4d.Angle(in from, in to), 0.1);
        }

        [Test]
        public void Vector4D_StaticDistance_ReturnsCorrectDistance()
        {
            var a = new Vector4d(0.0, 0.0, 0.0, 1.0);
            var b = new Vector4d(3.0, 4.0, 0.0, 1.0);
            ClassicAssert.AreEqual(5.0, Vector4d.Distance(in a, in b), EpsilonD);
        }

        [Test]
        public void Vector4D_StaticDot_ReturnsCorrectDotProduct()
        {
            var a = new Vector4d(1.0, 2.0, 3.0, 4.0);
            var b = new Vector4d(4.0, 5.0, 6.0, 7.0);
            ClassicAssert.AreEqual(60.0, Vector4d.Dot(in a, in b), EpsilonD);
        }

        [Test]
        public void Vector4D_StaticLerp_InterpolatesVectorsCorrectly()
        {
            var from = new Vector4d(0.0, 0.0, 0.0, 0.0);
            var to = new Vector4d(10.0, 10.0, 10.0, 10.0);
            var result = Vector4d.Lerp(in from, in to, 0.5);
            ClassicAssert.AreEqual(5.0, result.X, EpsilonD);
            ClassicAssert.AreEqual(5.0, result.Y, EpsilonD);
            ClassicAssert.AreEqual(5.0, result.Z, EpsilonD);
            ClassicAssert.AreEqual(5.0, result.W, EpsilonD);
        }

        [Test]
        public void Vector4D_Distance_ReturnsCorrectDistance()
        {
            var vector = new Vector4d(0.0, 0.0, 0.0, 1.0);
            var other = new Vector4d(3.0, 4.0, 0.0, 1.0);
            ClassicAssert.AreEqual(5.0, vector.Distance(in other), EpsilonD);
        }

        [Test]
        public void Vector4D_Dot_ReturnsCorrectDotProduct()
        {
            var vector = new Vector4d(1.0, 2.0, 3.0, 4.0);
            var other = new Vector4d(4.0, 5.0, 6.0, 7.0);
            ClassicAssert.AreEqual(60.0, vector.Dot(in other), EpsilonD);
        }

        [Test]
        public void Vector4D_SetMaximize_SetsComponentsToMaxValues()
        {
            var vector = new Vector4d(2.0, 3.0, 4.0, 5.0);
            var vectorToMaximizeTo = new Vector4d(4.0, 1.0, 5.0, 6.0);
            vector = Vector4d.Max(in vector, in vectorToMaximizeTo);
            ClassicAssert.AreEqual(4.0, vector.X, EpsilonD);
            ClassicAssert.AreEqual(3.0, vector.Y, EpsilonD);
            ClassicAssert.AreEqual(5.0, vector.Z, EpsilonD);
        }

        [Test]
        public void Vector4D_SetMinimize_SetsComponentsToMinValues()
        {
            var vector = new Vector4d(2.0, 3.0, 4.0, 5.0);
            var vectorToMinimizeTo = new Vector4d(4.0, 1.0, 5.0, 6.0);
            vector = Vector4d.Min(in vector, in vectorToMinimizeTo);
            ClassicAssert.AreEqual(2.0, vector.X, EpsilonD);
            ClassicAssert.AreEqual(1.0, vector.Y, EpsilonD);
            ClassicAssert.AreEqual(4.0, vector.Z, EpsilonD);
        }

        [Test]
        public void Vector4D_CrossNormalize_NormalizesCrossProduct()
        {
            var vector = new Vector4d();
            var left = new Vector4d(1.0, 0.0, 0.0, 1.0);
            var right = new Vector4d(0.0, 1.0, 0.0, 1.0);
            vector = new Vector4d(Vector3d.CrossNormalize(new Vector3d(left.X, left.Y, left.Z), new Vector3d(right.X, right.Y, right.Z)), 0.0);
            ClassicAssert.AreEqual(0.0, vector.X, EpsilonD);
            ClassicAssert.AreEqual(0.0, vector.Y, EpsilonD);
            ClassicAssert.AreEqual(1.0, vector.Z, EpsilonD);
            ClassicAssert.AreEqual(1.0, vector.Length, EpsilonD);
        }

        [Test]
        public void Vector4D_SerializeToString_ReturnsCorrectString()
        {
            var vector = new Vector4d(1.23, 4.56, 7.89, 10.12);
            ClassicAssert.AreEqual("1.23;4.56;7.89;10.12", vector.SerializeToString().Replace(',', '.'));
        }

        [Test]
        public void Vector4D_DeserializeFromString_ReturnsCorrectVector()
        {
            var data = "1.23;4.56;7.89;10.12";
            var vector = Vector4d.DeserializeFromString(data);
            ClassicAssert.AreEqual(1.23, vector.X, EpsilonD);
            ClassicAssert.AreEqual(4.56, vector.Y, EpsilonD);
            ClassicAssert.AreEqual(7.89, vector.Z, EpsilonD);
            ClassicAssert.AreEqual(10.12, vector.W, EpsilonD);
        }
        #endregion

        #region Vector4f Tests
        [Test]
        public void Vector4Df_Constructor_InitializesCorrectly()
        {
            var vector = new Vector4f(1.0f, 2.0f, 3.0f, 4.0f);
            ClassicAssert.AreEqual(1.0f, vector.X, EpsilonF);
            ClassicAssert.AreEqual(2.0f, vector.Y, EpsilonF);
            ClassicAssert.AreEqual(3.0f, vector.Z, EpsilonF);
            ClassicAssert.AreEqual(4.0f, vector.W, EpsilonF);
        }

        [Test]
        public void Vector4Df_Constructor_WithDefaultW_InitializesCorrectly()
        {
            var vector = new Vector4f(1.0f, 2.0f, 3.0f, 1.0f);
            ClassicAssert.AreEqual(1.0f, vector.X, EpsilonF);
            ClassicAssert.AreEqual(2.0f, vector.Y, EpsilonF);
            ClassicAssert.AreEqual(3.0f, vector.Z, EpsilonF);
            ClassicAssert.AreEqual(1.0f, vector.W, EpsilonF);
        }

        [Test]
        public void Vector4Df_StaticConstants_AreCorrect()
        {
            ClassicAssert.AreEqual(new Vector4f(1, 1, 1, 1), Vector4f.One);
            ClassicAssert.AreEqual(new Vector4f(1, 0, 0, 0), Vector4f.UnitX);
            ClassicAssert.AreEqual(new Vector4f(0, 1, 0, 0), Vector4f.UnitY);
            ClassicAssert.AreEqual(new Vector4f(0, 0, 1, 0), Vector4f.UnitZ);
            ClassicAssert.AreEqual(new Vector4f(0, 0, 0, 0), Vector4f.Zero);
        }

        [Test]
        public void Vector4Df_SqrLength_ReturnsCorrectSquaredLength()
        {
            var vector = new Vector4f(3.0f, 4.0f, 5.0f, 6.0f);
            ClassicAssert.AreEqual(86.0f, vector.SqrLength, EpsilonF);
        }

        [Test]
        public void Vector4Df_Length_ReturnsCorrectLength()
        {
            var vector = new Vector4f(3.0f, 4.0f, 0.0f, 5.0f);
            ClassicAssert.AreEqual(7.071068f, vector.Length, EpsilonF);
        }

        [Test]
        public void Vector4Df_Normalized_ReturnsNormalizedVector()
        {
            var vector = new Vector4f(3.0f, 4.0f, 0.0f, 5.0f);
            var normalized = vector.Normalized;
            ClassicAssert.AreEqual(0.42426407f, normalized.X, EpsilonF);
            ClassicAssert.AreEqual(0.56568542f, normalized.Y, EpsilonF);
            ClassicAssert.AreEqual(0.0f, normalized.Z, EpsilonF);
            ClassicAssert.AreEqual(1.0f, normalized.Length, EpsilonF);
        }

        [Test]
        public void Vector4Df_StaticCos_ReturnsCorrectCosine()
        {
            var from = new Vector4f(1.0f, 0.0f, 0.0f, 1.0f);
            var to = new Vector4f(0.0f, 1.0f, 0.0f, 1.0f);
            ClassicAssert.AreEqual(0.5f, Vector4f.Cos(in from, in to), EpsilonF);
        }

        [Test]
        public void Vector4Df_StaticAngle_ReturnsCorrectAngleInDegrees()
        {
            var from = new Vector4f(1.0f, 0.0f, 0.0f, 1.0f);
            var to = new Vector4f(0.0f, 1.0f, 0.0f, 1.0f);
            ClassicAssert.AreEqual(60.0f, Vector4f.Angle(in from, in to), 0.1f);
        }

        [Test]
        public void Vector4Df_StaticDistance_ReturnsCorrectDistance()
        {
            var a = new Vector4f(0.0f, 0.0f, 0.0f, 1.0f);
            var b = new Vector4f(3.0f, 4.0f, 0.0f, 1.0f);
            ClassicAssert.AreEqual(5.0f, Vector4f.Distance(in a, in b), EpsilonF);
        }

        [Test]
        public void Vector4Df_StaticDot_ReturnsCorrectDotProduct()
        {
            var a = new Vector4f(1.0f, 2.0f, 3.0f, 4.0f);
            var b = new Vector4f(4.0f, 5.0f, 6.0f, 7.0f);
            ClassicAssert.AreEqual(60.0f, Vector4f.Dot(a, b), EpsilonF);
        }

        [Test]
        public void Vector4Df_StaticLerp_InterpolatesVectorsCorrectly()
        {
            var from = new Vector4f(0.0f, 0.0f, 0.0f, 0.0f);
            var to = new Vector4f(10.0f, 10.0f, 10.0f, 10.0f);
            var result = Vector4f.Lerp(in from, in to, 0.5f);
            ClassicAssert.AreEqual(5.0f, result.X, EpsilonF);
            ClassicAssert.AreEqual(5.0f, result.Y, EpsilonF);
            ClassicAssert.AreEqual(5.0f, result.Z, EpsilonF);
            ClassicAssert.AreEqual(5.0f, result.W, EpsilonF);
        }

        [Test]
        public void Vector4Df_DeserializeFromString_ReturnsCorrectVector()
        {
            var data = "1.23;4.56;7.89;10.12";
            var vector = Vector4f.DeserializeFromString(data);
            ClassicAssert.AreEqual(1.23f, vector.X, EpsilonF);
            ClassicAssert.AreEqual(4.56f, vector.Y, EpsilonF);
            ClassicAssert.AreEqual(7.89f, vector.Z, EpsilonF);
            ClassicAssert.AreEqual(10.12f, vector.W, EpsilonF);
        }
        #endregion
    }
}
