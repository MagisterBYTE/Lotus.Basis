using NUnit.Framework;
using NUnit.Framework.Legacy;
using System.Text.Json;

namespace Lotus.Maths
{
    [TestFixture]
    public class MathSerializationJsonTests
    {
        private const float EpsilonF = 0.00001f;
        private const double EpsilonD = 0.00001;

        #region Vector2 tests
        [Test]
        public void Vector2f_Compact_RoundTrip()
        {
            var original = new Vector2f(1.5f, 2.5f);
            var settings = new JsonSerializerOptions().AddMathConverters();

            var json = JsonSerializer.Serialize(original, settings);
            var result = JsonSerializer.Deserialize<Vector2f>(json, settings);

            ClassicAssert.AreEqual("\"1.5;2.5\"", json);
            ClassicAssert.AreEqual(original.X, result.X, EpsilonF);
            ClassicAssert.AreEqual(original.Y, result.Y, EpsilonF);
        }

        [Test]
        public void Vector2d_Object_RoundTrip()
        {
            var original = new Vector2d(1.5, 2.5);
            var settings = new JsonSerializerOptions().AddMathConverters(compactStrings: false);

            var json = JsonSerializer.Serialize(original, settings);
            var result = JsonSerializer.Deserialize<Vector2d>(json, settings);

            ClassicAssert.AreEqual("{\"X\":1.5,\"Y\":2.5}", json);
            ClassicAssert.AreEqual(original.X, result.X, EpsilonD);
            ClassicAssert.AreEqual(original.Y, result.Y, EpsilonD);
        }

        [Test]
        public void Vector2i_CompactWriter_ReadsObject()
        {
            var settings = new JsonSerializerOptions
            {
                Converters = { Vector2JsonConverterFactory.CompactInstance }
            };

            var result = JsonSerializer.Deserialize<Vector2i>("{\"X\":10,\"Y\":20}", settings);

            ClassicAssert.AreEqual(10, result.X);
            ClassicAssert.AreEqual(20, result.Y);
        }

        [Test]
        public void Vector2f_ObjectWriter_ReadsCompactString()
        {
            var settings = new JsonSerializerOptions
            {
                Converters = { Vector2JsonConverterFactory.ObjectInstance }
            };

            var result = JsonSerializer.Deserialize<Vector2f>("\"1.5;2.5\"", settings);

            ClassicAssert.AreEqual(1.5f, result.X, EpsilonF);
            ClassicAssert.AreEqual(2.5f, result.Y, EpsilonF);
        }

        [Test]
        public void Vector2f_ReadsCamelCaseObject()
        {
            var settings = new JsonSerializerOptions().AddMathConverters(compactStrings: false);
            var result = JsonSerializer.Deserialize<Vector2f>("{\"x\":1.5,\"y\":2.5}", settings);

            ClassicAssert.AreEqual(1.5f, result.X, EpsilonF);
            ClassicAssert.AreEqual(2.5f, result.Y, EpsilonF);
        }
        #endregion

        #region Vector3 tests
        [Test]
        public void Vector3f_Compact_RoundTrip()
        {
            var original = new Vector3<float>(1.5f, 2.5f, 3.5f);
            var settings = new JsonSerializerOptions().AddMathConverters();

            var json = JsonSerializer.Serialize(original, settings);
            var result = JsonSerializer.Deserialize<Vector3<float>>(json, settings);

            ClassicAssert.AreEqual("\"1.5;2.5;3.5\"", json);
            ClassicAssert.AreEqual(original.X, result.X, EpsilonF);
            ClassicAssert.AreEqual(original.Y, result.Y, EpsilonF);
            ClassicAssert.AreEqual(original.Z, result.Z, EpsilonF);
        }

        [Test]
        public void Vector3d_Object_RoundTrip()
        {
            var original = new Vector3<double>(1.5, 2.5, 3.5);
            var settings = new JsonSerializerOptions().AddMathConverters(compactStrings: false);

            var json = JsonSerializer.Serialize(original, settings);
            var result = JsonSerializer.Deserialize<Vector3<double>>(json, settings);

            ClassicAssert.AreEqual("{\"X\":1.5,\"Y\":2.5,\"Z\":3.5}", json);
            ClassicAssert.AreEqual(original.X, result.X, EpsilonD);
            ClassicAssert.AreEqual(original.Y, result.Y, EpsilonD);
            ClassicAssert.AreEqual(original.Z, result.Z, EpsilonD);
        }
        #endregion

        #region Vector4 tests
        [Test]
        public void Vector4f_Compact_RoundTrip()
        {
            var original = new Vector4<float>(1.5f, 2.5f, 3.5f, 4.5f);
            var settings = new JsonSerializerOptions().AddMathConverters();

            var json = JsonSerializer.Serialize(original, settings);
            var result = JsonSerializer.Deserialize<Vector4<float>>(json, settings);

            ClassicAssert.AreEqual("\"1.5;2.5;3.5;4.5\"", json);
            ClassicAssert.AreEqual(original.X, result.X, EpsilonF);
            ClassicAssert.AreEqual(original.Y, result.Y, EpsilonF);
            ClassicAssert.AreEqual(original.Z, result.Z, EpsilonF);
            ClassicAssert.AreEqual(original.W, result.W, EpsilonF);
        }

        [Test]
        public void Vector4d_Object_RoundTrip()
        {
            var original = new Vector4<double>(1.5, 2.5, 3.5, 4.5);
            var settings = new JsonSerializerOptions().AddMathConverters(compactStrings: false);

            var json = JsonSerializer.Serialize(original, settings);
            var result = JsonSerializer.Deserialize<Vector4<double>>(json, settings);

            ClassicAssert.AreEqual("{\"X\":1.5,\"Y\":2.5,\"Z\":3.5,\"W\":4.5}", json);
            ClassicAssert.AreEqual(original.X, result.X, EpsilonD);
            ClassicAssert.AreEqual(original.Y, result.Y, EpsilonD);
            ClassicAssert.AreEqual(original.Z, result.Z, EpsilonD);
            ClassicAssert.AreEqual(original.W, result.W, EpsilonD);
        }
        #endregion

        #region Rect2 tests
        [Test]
        public void Rect2f_Compact_RoundTrip()
        {
            var original = new Rect2f(1.0f, 2.0f, 10.0f, 20.0f);
            var settings = new JsonSerializerOptions().AddMathConverters();

            var json = JsonSerializer.Serialize(original, settings);
            var result = JsonSerializer.Deserialize<Rect2f>(json, settings);

            ClassicAssert.AreEqual("\"1;2;10;20\"", json);
            ClassicAssert.AreEqual(original.X, result.X, EpsilonF);
            ClassicAssert.AreEqual(original.Y, result.Y, EpsilonF);
            ClassicAssert.AreEqual(original.Width, result.Width, EpsilonF);
            ClassicAssert.AreEqual(original.Height, result.Height, EpsilonF);
        }

        [Test]
        public void Rect2f_Object_RoundTrip()
        {
            var original = new Rect2f(1.0f, 2.0f, 10.0f, 20.0f);
            var settings = new JsonSerializerOptions().AddMathConverters(compactStrings: false);

            var json = JsonSerializer.Serialize(original, settings);
            var result = JsonSerializer.Deserialize<Rect2f>(json, settings);

            ClassicAssert.AreEqual("{\"X\":1,\"Y\":2,\"Width\":10,\"Height\":20}", json);
            ClassicAssert.AreEqual(original.X, result.X, EpsilonF);
            ClassicAssert.AreEqual(original.Y, result.Y, EpsilonF);
            ClassicAssert.AreEqual(original.Width, result.Width, EpsilonF);
            ClassicAssert.AreEqual(original.Height, result.Height, EpsilonF);
        }

        [Test]
        public void Rect2f_ReadsCamelCaseObject()
        {
            var settings = new JsonSerializerOptions().AddMathConverters(compactStrings: false);
            var result = JsonSerializer.Deserialize<Rect2f>("{\"x\":1,\"y\":2,\"width\":10,\"height\":20}", settings);

            ClassicAssert.AreEqual(1.0f, result.X, EpsilonF);
            ClassicAssert.AreEqual(2.0f, result.Y, EpsilonF);
            ClassicAssert.AreEqual(10.0f, result.Width, EpsilonF);
            ClassicAssert.AreEqual(20.0f, result.Height, EpsilonF);
        }
        #endregion

        #region Size2 tests
        [Test]
        public void Size2f_Compact_RoundTrip()
        {
            var original = new Size2f(10.0f, 20.0f);
            var settings = new JsonSerializerOptions().AddMathConverters();

            var json = JsonSerializer.Serialize(original, settings);
            var result = JsonSerializer.Deserialize<Size2f>(json, settings);

            ClassicAssert.AreEqual("\"10;20\"", json);
            ClassicAssert.AreEqual(original.Width, result.Width, EpsilonF);
            ClassicAssert.AreEqual(original.Height, result.Height, EpsilonF);
        }

        [Test]
        public void Size2f_Object_RoundTrip()
        {
            var original = new Size2f(10.0f, 20.0f);
            var settings = new JsonSerializerOptions().AddMathConverters(compactStrings: false);

            var json = JsonSerializer.Serialize(original, settings);
            var result = JsonSerializer.Deserialize<Size2f>(json, settings);

            ClassicAssert.AreEqual("{\"Width\":10,\"Height\":20}", json);
            ClassicAssert.AreEqual(original.Width, result.Width, EpsilonF);
            ClassicAssert.AreEqual(original.Height, result.Height, EpsilonF);
        }
        #endregion

        #region Type attribute tests
        [Test]
        public void JsonConverterAttribute_WithoutOptions_UsesCompactFormat()
        {
            var original = new Vector2f(1.5f, 2.5f);

            var json = JsonSerializer.Serialize(original);
            var result = JsonSerializer.Deserialize<Vector2f>(json);

            ClassicAssert.AreEqual("\"1.5;2.5\"", json);
            ClassicAssert.AreEqual(original.X, result.X, EpsilonF);
            ClassicAssert.AreEqual(original.Y, result.Y, EpsilonF);
        }

        [Test]
        public void JsonConverterAttribute_CanBeOverriddenByObjectMode()
        {
            var original = new Rect2f(1.0f, 2.0f, 10.0f, 20.0f);
            var settings = new JsonSerializerOptions().AddMathConverters(compactStrings: false);

            var json = JsonSerializer.Serialize(original, settings);
            var result = JsonSerializer.Deserialize<Rect2f>(json, settings);

            ClassicAssert.AreEqual("{\"X\":1,\"Y\":2,\"Width\":10,\"Height\":20}", json);
            ClassicAssert.AreEqual(original.Width, result.Width, EpsilonF);
            ClassicAssert.AreEqual(original.Height, result.Height, EpsilonF);
        }
        #endregion

        #region Complex Object Tests
        [Test]
        public void AddMathConverters_WithComplexObject_RoundTrip()
        {
            var original = new MathJsonSample
            {
                Vector2f = new Vector2f(1.0f, 2.0f),
                Vector2d = new Vector2d(3.0, 4.0),
                Vector3f = new Vector3<float>(5.0f, 6.0f, 7.0f),
                Vector4d = new Vector4<double>(8.0, 9.0, 10.0, 11.0),
                Rect2f = new Rect2f(1.0f, 2.0f, 3.0f, 4.0f),
                Size2f = new Size2f(5.0f, 6.0f)
            };

            var settings = new JsonSerializerOptions().AddMathConverters();
            var json = JsonSerializer.Serialize(original, settings);
            var result = JsonSerializer.Deserialize<MathJsonSample>(json, settings);

            ClassicAssert.IsNotNull(result);
            ClassicAssert.AreEqual(original.Vector2f.X, result!.Vector2f.X, EpsilonF);
            ClassicAssert.AreEqual(original.Vector2d.Y, result.Vector2d.Y, EpsilonD);
            ClassicAssert.AreEqual(original.Vector3f.Z, result.Vector3f.Z, EpsilonF);
            ClassicAssert.AreEqual(original.Vector4d.W, result.Vector4d.W, EpsilonD);
            ClassicAssert.AreEqual(original.Rect2f.Width, result.Rect2f.Width, EpsilonF);
            ClassicAssert.AreEqual(original.Size2f.Height, result.Size2f.Height, EpsilonF);
        }
        #endregion

        private sealed class MathJsonSample
        {
            public Vector2f Vector2f { get; set; }
            public Vector2d Vector2d { get; set; }
            public Vector3<float> Vector3f { get; set; }
            public Vector4<double> Vector4d { get; set; }
            public Rect2f Rect2f { get; set; }
            public Size2f Size2f { get; set; }
        }
    }
}
