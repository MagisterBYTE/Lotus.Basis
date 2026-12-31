using NUnit.Framework;

using UnityEngine;

namespace Lotus.Core.Components
{
    /// <summary>
    /// Тесты <see cref="XLightExtension"/> в режиме редактора.
    /// </summary>
    public class LightExtensionTests
    {
        #region Fields
        private Light _light;
        #endregion

        #region Setup methods
        /// <summary>
        /// Создание источника света перед каждым тестом.
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            _light = new GameObject("Light").AddComponent<Light>();
        }

        /// <summary>
        /// Удаление источника света после каждого теста.
        /// </summary>
        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_light.gameObject);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Слой добавляется в маску освещения без изменения остальных слоёв.
        /// </summary>
        [Test]
        public void LayerAdd_AddsLayerToCullingMask()
        {
            _light.cullingMask = 1 << 1;

            _light.LayerAdd(3);

            Assert.That(_light.cullingMask, Is.EqualTo((1 << 1) | (1 << 3)));
        }

        /// <summary>
        /// Слой удаляется из маски освещения без изменения остальных слоёв.
        /// </summary>
        [Test]
        public void LayerRemove_RemovesLayerFromCullingMask()
        {
            _light.cullingMask = (1 << 1) | (1 << 3);

            _light.LayerRemove(3);

            Assert.That(_light.cullingMask, Is.EqualTo(1 << 1));
        }
        #endregion
    }
}
