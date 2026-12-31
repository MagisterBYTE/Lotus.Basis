using System.Collections;

using NUnit.Framework;

using UnityEngine;
using UnityEngine.TestTools;

namespace Lotus.Core.Components
{
    /// <summary>
    /// Тесты <see cref="XComponentDispatcher"/> в игровом режиме.
    /// </summary>
    public class ComponentDispatcherPlayModeTests
    {
        #region Fields
        private GameObject _root;
        #endregion

        #region Setup methods
        /// <summary>
        /// Создание корневого объекта перед каждым тестом.
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("ComponentDispatcherPlayModeTests");
        }

        /// <summary>
        /// Удаление корневого объекта после каждого теста.
        /// </summary>
        [TearDown]
        public void TearDown()
        {
            // Немедленное удаление, чтобы объект не попал в поиск следующего теста.
            Object.DestroyImmediate(_root);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Удаляемый компонент сразу отключается и уничтожается к следующему кадру.
        /// </summary>
        /// <returns>Перечислитель шагов теста.</returns>
        [UnityTest]
        public IEnumerator Destroy_DisablesAndRemovesComponent()
        {
            var light = _root.AddComponent<Light>();

            XComponentDispatcher.Destroy(light);
#if UNITY_EDITOR
            Assert.That(light.enabled, Is.False);
#endif

            yield return null;

            Assert.That(light == null, Is.True);
            Assert.That(_root != null, Is.True);
        }

        /// <summary>
        /// Компонент находится по имени игрового объекта.
        /// </summary>
        [Test]
        public void Find_ByName_ReturnsComponent()
        {
            var light = _root.AddComponent<Light>();

            Assert.That(XComponentDispatcher.Find<Light>(_root.name), Is.SameAs(light));
        }

        /// <summary>
        /// Список компонентов включает неактивные объекты.
        /// </summary>
        [Test]
        public void GetAll_IncludesInactiveObjects()
        {
            var light = _root.AddComponent<Light>();
            _root.SetActive(false);

            var result = XComponentDispatcher.GetAll<Light>(item => item.gameObject == _root);

            Assert.That(result, Is.EqualTo(new[] { light }));
        }
        #endregion
    }
}
