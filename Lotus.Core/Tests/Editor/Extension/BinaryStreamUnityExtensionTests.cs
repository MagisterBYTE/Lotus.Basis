using System;
using System.Collections.Generic;
using System.IO;

using NUnit.Framework;

using UnityEngine;

namespace Lotus.Core.Extension
{
    /// <summary>
    /// Тесты <see cref="XBinaryStreamUnityExtension"/>.
    /// </summary>
    public class BinaryStreamUnityExtensionTests
    {
        #region Delegates
        private delegate void RefWriter<T>(BinaryWriter writer, ref T value);
        private delegate void RefReader<T>(BinaryReader reader, ref T value);
        #endregion

        #region Fields
        private MemoryStream _stream;
        private BinaryWriter _writer;
        private BinaryReader _reader;
        #endregion

        #region Setup methods
        /// <summary>
        /// Создание потока в памяти перед каждым тестом.
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            _stream = new MemoryStream();
            _writer = new BinaryWriter(_stream);
            _reader = new BinaryReader(_stream);
        }

        /// <summary>
        /// Освобождение потока после каждого теста.
        /// </summary>
        [TearDown]
        public void TearDown()
        {
            _writer.Dispose();
            _reader.Dispose();
            _stream.Dispose();
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Vector2 записывается и читается всеми способами.
        /// </summary>
        [Test]
        public void Vector2_RoundTrips()
        {
            Check(new Vector2(1f, 2f), new Vector2(-3f, 4f),
                XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write,
                XBinaryStreamUnityExtension.ReadUnityVector2D, XBinaryStreamUnityExtension.Read, XBinaryStreamUnityExtension.ReadUnityVectors2D);
        }

        /// <summary>
        /// Vector3 записывается и читается всеми способами.
        /// </summary>
        [Test]
        public void Vector3_RoundTrips()
        {
            Check(new Vector3(1f, 2f, 3f), new Vector3(-4f, 5f, 6f),
                XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write,
                XBinaryStreamUnityExtension.ReadUnityVector3D, XBinaryStreamUnityExtension.Read, XBinaryStreamUnityExtension.ReadUnityVectors3D);
        }

        /// <summary>
        /// Vector4 записывается и читается всеми способами.
        /// </summary>
        [Test]
        public void Vector4_RoundTrips()
        {
            Check(new Vector4(1f, 2f, 3f, 4f), new Vector4(-5f, 6f, 7f, 8f),
                XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write,
                XBinaryStreamUnityExtension.ReadUnityVector4D, XBinaryStreamUnityExtension.Read, XBinaryStreamUnityExtension.ReadUnityVectors4D);
        }

        /// <summary>
        /// Quaternion записывается и читается всеми способами.
        /// </summary>
        [Test]
        public void Quaternion_RoundTrips()
        {
            Check(Quaternion.Euler(10f, 20f, 30f), Quaternion.Euler(40f, 50f, 60f),
                XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write,
                XBinaryStreamUnityExtension.ReadUnityQuaternion, XBinaryStreamUnityExtension.Read, XBinaryStreamUnityExtension.ReadUnityQuaternions);
        }

        /// <summary>
        /// Matrix4x4 записывается и читается всеми способами.
        /// </summary>
        [Test]
        public void Matrix4x4_RoundTrips()
        {
            Check(Matrix4x4.TRS(Vector3.one, Quaternion.Euler(10f, 20f, 30f), Vector3.one * 2f), Matrix4x4.Translate(Vector3.up),
                XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write,
                XBinaryStreamUnityExtension.ReadUnityMatrix4D, XBinaryStreamUnityExtension.Read, XBinaryStreamUnityExtension.ReadUnityMatrices4D);
        }

        /// <summary>
        /// Plane записывается и читается всеми способами.
        /// </summary>
        [Test]
        public void Plane_RoundTrips()
        {
            Check(new Plane(Vector3.up, 2f), new Plane(Vector3.right, -3f),
                XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write,
                XBinaryStreamUnityExtension.ReadUnityPlane, XBinaryStreamUnityExtension.Read, XBinaryStreamUnityExtension.ReadUnityPlanes);
        }

        /// <summary>
        /// Ray записывается и читается всеми способами.
        /// </summary>
        [Test]
        public void Ray_RoundTrips()
        {
            Check(new Ray(Vector3.one, Vector3.forward), new Ray(Vector3.left, Vector3.up),
                XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write,
                XBinaryStreamUnityExtension.ReadUnityRay3D, XBinaryStreamUnityExtension.Read, XBinaryStreamUnityExtension.ReadUnityRays3D);
        }

        /// <summary>
        /// Bounds записывается и читается всеми способами.
        /// </summary>
        [Test]
        public void Bounds_RoundTrips()
        {
            Check(new Bounds(Vector3.one, new Vector3(2f, 4f, 6f)), new Bounds(Vector3.up, Vector3.one),
                XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write,
                XBinaryStreamUnityExtension.ReadUnityBounds, XBinaryStreamUnityExtension.Read, XBinaryStreamUnityExtension.ReadUnityBoundsArray);
        }

        /// <summary>
        /// Color записывается и читается всеми способами.
        /// </summary>
        [Test]
        public void Color_RoundTrips()
        {
            Check(new Color(0.1f, 0.2f, 0.3f, 0.4f), Color.red,
                XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write,
                XBinaryStreamUnityExtension.ReadUnityColor, XBinaryStreamUnityExtension.Read, XBinaryStreamUnityExtension.ReadUnityColors);
        }

        /// <summary>
        /// Color32 записывается и читается всеми способами.
        /// </summary>
        [Test]
        public void Color32_RoundTrips()
        {
            Check(new Color32(1, 2, 3, 4), new Color32(255, 128, 64, 0),
                XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write,
                XBinaryStreamUnityExtension.ReadUnityColor32, XBinaryStreamUnityExtension.Read, XBinaryStreamUnityExtension.ReadUnityColor32s);
        }

        /// <summary>
        /// Rect записывается и читается всеми способами.
        /// </summary>
        [Test]
        public void Rect_RoundTrips()
        {
            Check(new Rect(1f, 2f, 3f, 4f), new Rect(-5f, 6f, 7f, 8f),
                XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write, XBinaryStreamUnityExtension.Write,
                XBinaryStreamUnityExtension.ReadUnityRect, XBinaryStreamUnityExtension.Read, XBinaryStreamUnityExtension.ReadUnityRects);
        }
        #endregion

        #region Helper methods
        private void Check<T>(T first, T second,
            Action<BinaryWriter, T> write, RefWriter<T> writeRef, Action<BinaryWriter, IList<T>> writeList,
            Func<BinaryReader, T> read, RefReader<T> readRef, Func<BinaryReader, T[]> readList) where T : struct
        {
            write(_writer, first);
            var byRef = second;
            writeRef(_writer, ref byRef);
            writeList(_writer, new List<T> { first, second });
            writeList(_writer, new List<T>());
            writeList(_writer, null);

            _writer.Flush();
            _stream.Position = 0;

            Assert.That(read(_reader), Is.EqualTo(first));

            var result = default(T);
            readRef(_reader, ref result);
            Assert.That(result, Is.EqualTo(second));

            Assert.That(readList(_reader), Is.EqualTo(new[] { first, second }));
            Assert.That(readList(_reader), Is.Null);
            Assert.That(readList(_reader), Is.Null);
            Assert.That(_stream.Position, Is.EqualTo(_stream.Length));
        }
        #endregion
    }
}
