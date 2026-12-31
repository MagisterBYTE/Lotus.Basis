using NUnit.Framework;

using UnityEngine;

namespace Lotus.Core.Components
{
    /// <summary>
    /// Тесты <see cref="XRendererExtension"/> в режиме редактора.
    /// </summary>
    public class RendererExtensionTests
    {
        #region Fields
        private GameObject _cube;
        private Camera _camera;
        #endregion

        #region Setup methods
        /// <summary>
        /// Создание объекта и камеры перед каждым тестом.
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            _cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _camera = new GameObject("Camera").AddComponent<Camera>();
            _camera.transform.position = new Vector3(0f, 0f, -10f);
        }

        /// <summary>
        /// Удаление объектов после каждого теста.
        /// </summary>
        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_cube);
            UnityEngine.Object.DestroyImmediate(_camera.gameObject);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Объект перед камерой считается видимым.
        /// </summary>
        [Test]
        public void IsVisibleFrom_InFrontOfCamera_ReturnsTrue()
        {
            Assert.That(_cube.GetComponent<Renderer>().IsVisibleFrom(_camera), Is.True);
        }

        /// <summary>
        /// Объект позади камеры считается невидимым.
        /// </summary>
        [Test]
        public void IsVisibleFrom_BehindCamera_ReturnsFalse()
        {
            _cube.transform.position = new Vector3(0f, 0f, -20f);

            Assert.That(_cube.GetComponent<Renderer>().IsVisibleFrom(_camera), Is.False);
        }

        /// <summary>
        /// Изменение прозрачности спрайта сохраняет остальные каналы цвета.
        /// </summary>
        [Test]
        public void SetAlphaColor_ChangesOnlyAlpha()
        {
            var sprite = new GameObject("Sprite").AddComponent<SpriteRenderer>();
            sprite.transform.SetParent(_cube.transform);
            sprite.color = new Color(0.2f, 0.4f, 0.6f, 1f);

            sprite.SetAlphaColor(0.5f);

            Assert.That(sprite.GetAlphaColor(), Is.EqualTo(0.5f));
            Assert.That(sprite.color, Is.EqualTo(new Color(0.2f, 0.4f, 0.6f, 0.5f)));
        }
        #endregion
    }
}
