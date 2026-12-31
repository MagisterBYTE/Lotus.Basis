using NUnit.Framework;

using UnityEngine;

namespace Lotus.Core.Components
{
    /// <summary>
    /// Тесты <see cref="XBehaviourExtension"/> в режиме редактора.
    /// </summary>
    public class BehaviourExtensionTests
    {
        #region Fields
        private GameObject _root;
        private Light _light;
        #endregion

        #region Setup methods
        /// <summary>
        /// Создание объекта перед каждым тестом.
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Root");
            _light = _root.AddComponent<Light>();
        }

        /// <summary>
        /// Удаление объекта после каждого теста.
        /// </summary>
        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Состояние включения компонента меняется в обе стороны.
        /// </summary>
        [Test]
        public void EnabledComponent_TogglesComponent()
        {
            var camera = _root.AddComponent<Camera>();

            _light.EnabledComponent<Camera>(false);
            Assert.That(camera.enabled, Is.False);

            _light.EnabledComponent<Camera>(true);
            Assert.That(camera.enabled, Is.True);
        }

        /// <summary>
        /// Отсутствующий компонент не вызывает ошибку.
        /// </summary>
        [Test]
        public void EnabledComponent_WithoutComponent_DoesNothing()
        {
            Assert.DoesNotThrow(() => _light.EnabledComponent<Camera>(false));
            Assert.That(_root.GetComponent<Camera>() == null, Is.True);
        }

        /// <summary>
        /// Компонент добавляется один раз и удаляется при выключении.
        /// </summary>
        [Test]
        public void AutoComponent_AddsAndRemovesComponent()
        {
            _light.AutoComponent<Camera>(true);
            var camera = _root.GetComponent<Camera>();
            Assert.That(camera != null, Is.True);

            _light.AutoComponent<Camera>(true);
            Assert.That(_root.GetComponents<Camera>().Length, Is.EqualTo(1));

            _light.AutoComponent<Camera>(false);
            Assert.That(camera == null, Is.True);
        }

        /// <summary>
        /// Выключение отсутствующего компонента ничего не добавляет.
        /// </summary>
        [Test]
        public void AutoComponent_DisableMissing_DoesNothing()
        {
            _light.AutoComponent<Camera>(false);

            Assert.That(_root.GetComponent<Camera>() == null, Is.True);
        }
        #endregion
    }
}
