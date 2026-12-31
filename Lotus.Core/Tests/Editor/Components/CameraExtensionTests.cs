using NUnit.Framework;

using UnityEngine;

namespace Lotus.Core.Components
{
    /// <summary>
    /// Тесты <see cref="XCameraExtension"/> в режиме редактора.
    /// </summary>
    public class CameraExtensionTests
    {
        #region Fields
        private Camera _camera;
        #endregion

        #region Setup methods
        /// <summary>
        /// Создание камеры перед каждым тестом.
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            _camera = new GameObject("Camera").AddComponent<Camera>();
        }

        /// <summary>
        /// Удаление камеры после каждого теста.
        /// </summary>
        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_camera.gameObject);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Слой добавляется в маску видимости без изменения остальных слоёв.
        /// </summary>
        [Test]
        public void LayerAdd_AddsLayerToCullingMask()
        {
            _camera.cullingMask = 1 << 1;

            _camera.LayerAdd(3);

            Assert.That(_camera.cullingMask, Is.EqualTo((1 << 1) | (1 << 3)));
        }

        /// <summary>
        /// Слой удаляется из маски видимости без изменения остальных слоёв.
        /// </summary>
        [Test]
        public void LayerRemove_RemovesLayerFromCullingMask()
        {
            _camera.cullingMask = (1 << 1) | (1 << 3);

            _camera.LayerRemove(3);

            Assert.That(_camera.cullingMask, Is.EqualTo(1 << 1));
        }

        /// <summary>
        /// Размер ортографической камеры считается по высоте экрана.
        /// </summary>
        [Test]
        public void SetOrthoSize_UsesScreenHeight()
        {
            var height = LotusSystemSettingsService.Instance.ScreenHeight;

            _camera.SetOrthoSize(100f, 2f);

            Assert.That(_camera.orthographicSize, Is.EqualTo(height / 2f / 100f / 2f).Within(0.0001f));
        }

        /// <summary>
        /// Высота и ширина ортографической камеры соответствуют её размеру и пропорциям.
        /// </summary>
        [Test]
        public void GetOrthoSize_ReturnsHeightAndWidth()
        {
            _camera.orthographicSize = 5f;
            _camera.aspect = 2f;

            Assert.That(_camera.GetOrthoHeight(), Is.EqualTo(5f));
            Assert.That(_camera.GetOrthoWidth(), Is.EqualTo(10f).Within(0.0001f));
        }
        #endregion
    }
}
