using System;
using System.IO;
using System.Xml;

using NUnit.Framework;

using UnityEngine;

using Object = UnityEngine.Object;

namespace Lotus.Core.Extension
{
    /// <summary>
    /// Тесты <see cref="XXmlStreamUnityExtension"/>.
    /// </summary>
    public class XmlStreamUnityExtensionTests
    {
        #region Fields
        private const string AttributeName = "value";
        private GameObject _gameObject;
        #endregion

        #region Setup methods
        /// <summary>
        /// Создание игрового объекта перед каждым тестом.
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            _gameObject = new GameObject("Sample") { tag = "Player" };
        }

        /// <summary>
        /// Удаление игрового объекта после каждого теста.
        /// </summary>
        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_gameObject);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Записанные в атрибут значения читаются обратно обеими перегрузками.
        /// </summary>
        [Test]
        public void Values_RoundTrip()
        {
            var v2 = new Vector2(0.1f, 2f);
            var v3 = new Vector3(1f, 0.2f, 3f);
            var v4 = new Vector4(1f, 2f, 0.3f, 4f);
            var q = Quaternion.Euler(10f, 20f, 30f);
            var color = Color.green;
            var rect = new Rect(1f, 2f, 3f, 4f);

            using (var reader = CreateReader(w => w.WriteVector2DToAttribute(AttributeName, v2)))
            {
                Assert.That(reader.ReadUnityVector2DFromAttribute(AttributeName), Is.EqualTo(v2));
                Assert.That(reader.ReadUnityVector2DFromAttribute(AttributeName, Vector2.one), Is.EqualTo(v2));
            }

            using (var reader = CreateReader(w => w.WriteVector3DToAttribute(AttributeName, v3)))
            {
                Assert.That(reader.ReadUnityVector3DFromAttribute(AttributeName), Is.EqualTo(v3));
                Assert.That(reader.ReadUnityVector3DFromAttribute(AttributeName, Vector3.one), Is.EqualTo(v3));
            }

            using (var reader = CreateReader(w => w.WriteVector4DToAttribute(AttributeName, v4)))
            {
                Assert.That(reader.ReadUnityVector4DFromAttribute(AttributeName), Is.EqualTo(v4));
                Assert.That(reader.ReadUnityVector4DFromAttribute(AttributeName, Vector4.one), Is.EqualTo(v4));
            }

            using (var reader = CreateReader(w => w.WriteQuaternionToAttribute(AttributeName, q)))
            {
                Assert.That(reader.ReadUnityQuaternionFromAttribute(AttributeName), Is.EqualTo(q));
                Assert.That(reader.ReadUnityQuaternionFromAttribute(AttributeName, Quaternion.identity), Is.EqualTo(q));
            }

            using (var reader = CreateReader(w => w.WriteColorToAttribute(AttributeName, color)))
            {
                Assert.That(reader.ReadUnityColorFromAttribute(AttributeName), Is.EqualTo(color));
                Assert.That(reader.ReadUnityColorFromAttribute(AttributeName, Color.red), Is.EqualTo(color));
            }

            using (var reader = CreateReader(w => w.WriteRectToAttribute(AttributeName, rect)))
            {
                Assert.That(reader.ReadUnityRectFromAttribute(AttributeName), Is.EqualTo(rect));
                Assert.That(reader.ReadUnityRectFromAttribute(AttributeName, Rect.zero), Is.EqualTo(rect));
            }
        }

        /// <summary>
        /// При отсутствии атрибута возвращаются значения по умолчанию.
        /// </summary>
        [Test]
        public void MissingAttribute_ReturnsDefault()
        {
            using var reader = CreateReader(_ => { });
            var q = Quaternion.Euler(1f, 2f, 3f);
            var rect = new Rect(1f, 1f, 1f, 1f);

            Assert.That(reader.ReadUnityVector2DFromAttribute(AttributeName), Is.EqualTo(Vector2.zero));
            Assert.That(reader.ReadUnityVector2DFromAttribute(AttributeName, Vector2.one), Is.EqualTo(Vector2.one));
            Assert.That(reader.ReadUnityVector3DFromAttribute(AttributeName), Is.EqualTo(Vector3.zero));
            Assert.That(reader.ReadUnityVector3DFromAttribute(AttributeName, Vector3.one), Is.EqualTo(Vector3.one));
            Assert.That(reader.ReadUnityVector4DFromAttribute(AttributeName), Is.EqualTo(Vector4.zero));
            Assert.That(reader.ReadUnityVector4DFromAttribute(AttributeName, Vector4.one), Is.EqualTo(Vector4.one));
            Assert.That(reader.ReadUnityQuaternionFromAttribute(AttributeName), Is.EqualTo(Quaternion.identity));
            Assert.That(reader.ReadUnityQuaternionFromAttribute(AttributeName, q), Is.EqualTo(q));
            Assert.That(reader.ReadUnityColorFromAttribute(AttributeName), Is.EqualTo(Color.black));
            Assert.That(reader.ReadUnityColorFromAttribute(AttributeName, Color.red), Is.EqualTo(Color.red));
            Assert.That(reader.ReadUnityRectFromAttribute(AttributeName), Is.EqualTo(Rect.zero));
            Assert.That(reader.ReadUnityRectFromAttribute(AttributeName, rect), Is.EqualTo(rect));
        }

        /// <summary>
        /// Для компонента записываются данные его объекта и тип.
        /// </summary>
        [Test]
        public void WriteComponentToAttribute_WritesReference()
        {
            var collider = _gameObject.AddComponent<BoxCollider>();

            using var reader = CreateReader(w => w.WriteComponentToAttribute(AttributeName, collider));

            Assert.That(Read(reader, XXmlStreamUnityExtension.ID), Is.EqualTo(_gameObject.GetEntityId().ToString()));
            Assert.That(Read(reader, XXmlStreamUnityExtension.NAME), Is.EqualTo("Sample"));
            Assert.That(Read(reader, XXmlStreamUnityExtension.TAG), Is.EqualTo("Player"));
            Assert.That(Read(reader, XXmlStreamUnityExtension.TYPE), Is.EqualTo(nameof(BoxCollider)));
        }

        /// <summary>
        /// Для игрового объекта записываются идентификатор, имя и тег.
        /// </summary>
        [Test]
        public void WriteGameObjectToAttribute_WritesReference()
        {
            using var reader = CreateReader(w => w.WriteGameObjectToAttribute(AttributeName, _gameObject));

            Assert.That(Read(reader, XXmlStreamUnityExtension.ID), Is.EqualTo(_gameObject.GetEntityId().ToString()));
            Assert.That(Read(reader, XXmlStreamUnityExtension.NAME), Is.EqualTo("Sample"));
            Assert.That(Read(reader, XXmlStreamUnityExtension.TAG), Is.EqualTo("Player"));
        }

        /// <summary>
        /// Для ресурса записываются идентификатор, имя и тип.
        /// </summary>
        [Test]
        public void WriteResourceToAttribute_WritesReference()
        {
            var resource = new TextAsset("data") { name = "Resource" };
            try
            {
                using var reader = CreateReader(w => w.WriteResourceToAttribute(AttributeName, resource));

                Assert.That(Read(reader, XXmlStreamUnityExtension.ID), Is.EqualTo(resource.GetEntityId().ToString()));
                Assert.That(Read(reader, XXmlStreamUnityExtension.NAME), Is.EqualTo("Resource"));
                Assert.That(Read(reader, XXmlStreamUnityExtension.TYPE), Is.EqualTo(nameof(TextAsset)));
            }
            finally
            {
                Object.DestroyImmediate(resource);
            }
        }

        /// <summary>
        /// Пустая ссылка записывается идентификатором -1.
        /// </summary>
        [Test]
        public void NullReferences_WriteMinusOne()
        {
            using var reader = CreateReader(w =>
            {
                w.WriteComponentToAttribute("c", null);
                w.WriteGameObjectToAttribute("g", null);
                w.WriteResourceToAttribute("r", null);
            });

            Assert.That(reader.GetAttribute("c" + XXmlStreamUnityExtension.ID), Is.EqualTo("-1"));
            Assert.That(reader.GetAttribute("g" + XXmlStreamUnityExtension.ID), Is.EqualTo("-1"));
            Assert.That(reader.GetAttribute("r" + XXmlStreamUnityExtension.ID), Is.EqualTo("-1"));
            Assert.That(reader.AttributeCount, Is.EqualTo(3));
        }
        #endregion

        #region Helper methods
        private static XmlReader CreateReader(Action<XmlWriter> write)
        {
            var text = new StringWriter();
            using (var writer = XmlWriter.Create(text))
            {
                writer.WriteStartElement("root");
                write(writer);
                writer.WriteEndElement();
            }

            var reader = XmlReader.Create(new StringReader(text.ToString()));
            reader.MoveToContent();
            return reader;
        }

        private static string Read(XmlReader reader, string suffix)
        {
            return reader.GetAttribute(AttributeName + suffix);
        }
        #endregion
    }
}
