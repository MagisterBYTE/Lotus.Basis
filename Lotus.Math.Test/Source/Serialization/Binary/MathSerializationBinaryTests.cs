using NUnit.Framework;
using NUnit.Framework.Legacy;
using System.Buffers;
using System.Collections.Generic;
using System.IO;

namespace Lotus.Maths
{
    [TestFixture]
    public class MathSerializationBinaryTests
    {
        private const float EpsilonF = 0.00001f;
        private const double EpsilonD = 0.00001;

        #region Stream Vector2
        [Test]
        public void Vector2d_Stream_RoundTrip()
        {
            var original = new Vector2d(1.5, 2.5);
            var result = StreamRoundTrip(writer => writer.Write(original), reader => reader.ReadVector2<double>());

            ClassicAssert.AreEqual(original.X, result.X, EpsilonD);
            ClassicAssert.AreEqual(original.Y, result.Y, EpsilonD);
        }

        [Test]
        public void Vector2f_Stream_RoundTrip()
        {
            var original = new Vector2f(1.5f, 2.5f);
            var result = StreamRoundTrip(writer => writer.Write(original), reader => reader.ReadVector2<float>());

            ClassicAssert.AreEqual(original.X, result.X, EpsilonF);
            ClassicAssert.AreEqual(original.Y, result.Y, EpsilonF);
        }

        [Test]
        public void Vector2d_StreamList_RoundTrip()
        {
            var original = new List<Vector2d>
            {
                new(1.0, 2.0),
                new(3.0, 4.0),
                new(5.0, 6.0)
            };
            var result = StreamRoundTrip(writer => writer.Write(original), reader => reader.ReadVector2Array<double>());

            ClassicAssert.AreEqual(original.Count, result.Length);
            for (var i = 0; i < original.Count; i++)
            {
                ClassicAssert.AreEqual(original[i].X, result[i].X, EpsilonD);
                ClassicAssert.AreEqual(original[i].Y, result[i].Y, EpsilonD);
            }
        }

        [Test]
        public void Vector2d_StreamNullList_ReturnsEmpty()
        {
            var result = StreamRoundTrip(
                writer => writer.Write((IReadOnlyList<Vector2d>?)null),
                reader => reader.ReadVector2Array<double>());

            ClassicAssert.IsEmpty(result);
        }

        [Test]
        public void Vector2d_StreamEmptyList_ReturnsEmpty()
        {
            var result = StreamRoundTrip(
                writer => writer.Write(new List<Vector2d>()),
                reader => reader.ReadVector2Array<double>());

            ClassicAssert.IsEmpty(result);
        }
        #endregion

        #region Stream Vector3 and Vector4
        [Test]
        public void Vector3f_Stream_RoundTrip()
        {
            var original = new Vector3<float>(1.5f, 2.5f, 3.5f);
            var result = StreamRoundTrip(writer => writer.Write(original), reader => reader.ReadVector3<float>());

            ClassicAssert.AreEqual(original.X, result.X, EpsilonF);
            ClassicAssert.AreEqual(original.Y, result.Y, EpsilonF);
            ClassicAssert.AreEqual(original.Z, result.Z, EpsilonF);
        }

        [Test]
        public void Vector3i_StreamList_RoundTrip()
        {
            var original = new[]
            {
                new Vector3<int>(1, 2, 3),
                new Vector3<int>(4, 5, 6)
            };
            var result = StreamRoundTrip(writer => writer.Write(original), reader => reader.ReadVector3Array<int>());

            ClassicAssert.AreEqual(original.Length, result.Length);
            for (var i = 0; i < original.Length; i++)
            {
                ClassicAssert.AreEqual(original[i].X, result[i].X);
                ClassicAssert.AreEqual(original[i].Y, result[i].Y);
                ClassicAssert.AreEqual(original[i].Z, result[i].Z);
            }
        }

        [Test]
        public void Vector4d_Stream_RoundTrip()
        {
            var original = new Vector4<double>(1.5, 2.5, 3.5, 4.5);
            var result = StreamRoundTrip(writer => writer.Write(original), reader => reader.ReadVector4<double>());

            ClassicAssert.AreEqual(original.X, result.X, EpsilonD);
            ClassicAssert.AreEqual(original.Y, result.Y, EpsilonD);
            ClassicAssert.AreEqual(original.Z, result.Z, EpsilonD);
            ClassicAssert.AreEqual(original.W, result.W, EpsilonD);
        }

        [Test]
        public void Vector4f_StreamNullList_ReturnsEmpty()
        {
            var result = StreamRoundTrip(
                writer => writer.Write((IReadOnlyList<Vector4<float>>?)null),
                reader => reader.ReadVector4Array<float>());

            ClassicAssert.IsEmpty(result);
        }
        #endregion

        #region Stream Rect2 and Size2
        [Test]
        public void Rect2d_Stream_RoundTrip()
        {
            var original = new Rect2d(1.0, 2.0, 10.0, 20.0);
            var result = StreamRoundTrip(writer => writer.Write(original), reader => reader.ReadRect2<double>());

            ClassicAssert.AreEqual(original.X, result.X, EpsilonD);
            ClassicAssert.AreEqual(original.Y, result.Y, EpsilonD);
            ClassicAssert.AreEqual(original.Width, result.Width, EpsilonD);
            ClassicAssert.AreEqual(original.Height, result.Height, EpsilonD);
        }

        [Test]
        public void Rect2d_StreamList_RoundTrip()
        {
            var original = new List<Rect2d>
            {
                new(1.0, 2.0, 10.0, 20.0),
                new(3.0, 4.0, 30.0, 40.0)
            };
            var result = StreamRoundTrip(writer => writer.Write(original), reader => reader.ReadRect2Array<double>());

            ClassicAssert.AreEqual(original.Count, result.Length);
            for (var i = 0; i < original.Count; i++)
            {
                ClassicAssert.AreEqual(original[i].X, result[i].X, EpsilonD);
                ClassicAssert.AreEqual(original[i].Y, result[i].Y, EpsilonD);
                ClassicAssert.AreEqual(original[i].Width, result[i].Width, EpsilonD);
                ClassicAssert.AreEqual(original[i].Height, result[i].Height, EpsilonD);
            }
        }

        [Test]
        public void Rect2f_StreamEmptyList_ReturnsEmpty()
        {
            var result = StreamRoundTrip(
                writer => writer.Write(new List<Rect2f>()),
                reader => reader.ReadRect2Array<float>());

            ClassicAssert.IsEmpty(result);
        }

        [Test]
        public void Size2f_Stream_RoundTrip()
        {
            var original = new Size2f(10.5f, 20.5f);
            var result = StreamRoundTrip(writer => writer.Write(original), reader => reader.ReadSize2<float>());

            ClassicAssert.AreEqual(original.Width, result.Width, EpsilonF);
            ClassicAssert.AreEqual(original.Height, result.Height, EpsilonF);
        }

        [Test]
        public void Size2i_StreamList_RoundTrip()
        {
            var original = new List<Size2i>
            {
                new(10, 20),
                new(30, 40)
            };
            var result = StreamRoundTrip(writer => writer.Write(original), reader => reader.ReadSize2Array<int>());

            ClassicAssert.AreEqual(original.Count, result.Length);
            ClassicAssert.AreEqual(original[0].Width, result[0].Width);
            ClassicAssert.AreEqual(original[1].Height, result[1].Height);
        }

        [Test]
        public void Size2d_StreamNullList_ReturnsEmpty()
        {
            var result = StreamRoundTrip(
                writer => writer.Write((IReadOnlyList<Size2d>?)null),
                reader => reader.ReadSize2Array<double>());

            ClassicAssert.IsEmpty(result);
        }
        #endregion

        #region Buffer Vector2
        [Test]
        public void Vector2d_Buffer_RoundTrip()
        {
            var original = new Vector2d(1.5, 2.5);
            var buffer = new ArrayBufferWriter<byte>();
            buffer.Write(original);

            var offset = 0;
            var result = ((ReadOnlySpan<byte>)buffer.WrittenSpan).ReadVector2<double>(ref offset);

            ClassicAssert.AreEqual(original.X, result.X, EpsilonD);
            ClassicAssert.AreEqual(original.Y, result.Y, EpsilonD);
            ClassicAssert.AreEqual(buffer.WrittenCount, offset);
        }

        [Test]
        public void Vector2f_BufferList_RoundTrip()
        {
            var original = new[]
            {
                new Vector2f(1.0f, 2.0f),
                new Vector2f(3.0f, 4.0f)
            };
            var buffer = new ArrayBufferWriter<byte>();
            buffer.Write(original);

            var offset = 0;
            var result = ((ReadOnlySpan<byte>)buffer.WrittenSpan).ReadVector2Array<float>(ref offset);

            ClassicAssert.AreEqual(original.Length, result.Length);
            ClassicAssert.AreEqual(original[0].X, result[0].X, EpsilonF);
            ClassicAssert.AreEqual(original[1].Y, result[1].Y, EpsilonF);
            ClassicAssert.AreEqual(buffer.WrittenCount, offset);
        }

        [Test]
        public void Vector2d_BufferNullList_ReturnsEmpty()
        {
            var buffer = new ArrayBufferWriter<byte>();
            buffer.Write((IReadOnlyList<Vector2d>?)null);

            var offset = 0;
            var result = ((ReadOnlySpan<byte>)buffer.WrittenSpan).ReadVector2Array<double>(ref offset);

            ClassicAssert.IsEmpty(result);
            ClassicAssert.AreEqual(sizeof(int), offset);
        }
        #endregion

        #region Buffer Vector3, Vector4, Rect2, Size2
        [Test]
        public void Vector3d_Buffer_RoundTrip()
        {
            var original = new Vector3<double>(1.5, 2.5, 3.5);
            var buffer = new ArrayBufferWriter<byte>();
            buffer.Write(original);

            var offset = 0;
            var result = ((ReadOnlySpan<byte>)buffer.WrittenSpan).ReadVector3<double>(ref offset);

            ClassicAssert.AreEqual(original.X, result.X, EpsilonD);
            ClassicAssert.AreEqual(original.Y, result.Y, EpsilonD);
            ClassicAssert.AreEqual(original.Z, result.Z, EpsilonD);
        }

        [Test]
        public void Vector4f_BufferList_RoundTrip()
        {
            var original = new List<Vector4<float>>
            {
                new(1.0f, 2.0f, 3.0f, 4.0f),
                new(5.0f, 6.0f, 7.0f, 8.0f)
            };
            var buffer = new ArrayBufferWriter<byte>();
            buffer.Write(original);

            var offset = 0;
            var result = ((ReadOnlySpan<byte>)buffer.WrittenSpan).ReadVector4Array<float>(ref offset);

            ClassicAssert.AreEqual(original.Count, result.Length);
            ClassicAssert.AreEqual(original[0].W, result[0].W, EpsilonF);
            ClassicAssert.AreEqual(original[1].X, result[1].X, EpsilonF);
        }

        [Test]
        public void Rect2d_Buffer_RoundTrip()
        {
            var original = new Rect2d(1.0, 2.0, 10.0, 20.0);
            var buffer = new ArrayBufferWriter<byte>();
            buffer.Write(original);

            var offset = 0;
            var result = ((ReadOnlySpan<byte>)buffer.WrittenSpan).ReadRect2<double>(ref offset);

            ClassicAssert.AreEqual(original.X, result.X, EpsilonD);
            ClassicAssert.AreEqual(original.Y, result.Y, EpsilonD);
            ClassicAssert.AreEqual(original.Width, result.Width, EpsilonD);
            ClassicAssert.AreEqual(original.Height, result.Height, EpsilonD);
        }

        [Test]
        public void Rect2i_BufferNullList_ReturnsEmpty()
        {
            var buffer = new ArrayBufferWriter<byte>();
            buffer.Write((IReadOnlyList<Rect2i>?)null);

            var offset = 0;
            var result = ((ReadOnlySpan<byte>)buffer.WrittenSpan).ReadRect2Array<int>(ref offset);

            ClassicAssert.IsEmpty(result);
        }

        [Test]
        public void Size2d_Buffer_RoundTrip()
        {
            var original = new Size2d(10.5, 20.5);
            var buffer = new ArrayBufferWriter<byte>();
            buffer.Write(original);

            var offset = 0;
            var result = ((ReadOnlySpan<byte>)buffer.WrittenSpan).ReadSize2<double>(ref offset);

            ClassicAssert.AreEqual(original.Width, result.Width, EpsilonD);
            ClassicAssert.AreEqual(original.Height, result.Height, EpsilonD);
        }

        [Test]
        public void Size2f_BufferEmptyList_ReturnsEmpty()
        {
            var buffer = new ArrayBufferWriter<byte>();
            buffer.Write(new List<Size2f>());

            var offset = 0;
            var result = ((ReadOnlySpan<byte>)buffer.WrittenSpan).ReadSize2Array<float>(ref offset);

            ClassicAssert.IsEmpty(result);
        }
        #endregion

        #region Helpers
        private static T StreamRoundTrip<T>(Action<BinaryWriter> write, Func<BinaryReader, T> read)
        {
            using var stream = new MemoryStream();
            using (var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, leaveOpen: true))
            {
                write(writer);
            }

            stream.Position = 0;
            using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, leaveOpen: true);
            return read(reader);
        }
        #endregion
    }
}
