using System;

using NUnit.Framework;

using UnityEngine;

using Lotus.Core.Tests;

namespace Lotus.Core.Components
{
    /// <summary>
    /// Тесты <see cref="XMonoBehaviourExtension"/> в режиме редактора.
    /// </summary>
    public class MonoBehaviourExtensionTests
    {
        #region Fields
        private LotusTestBehaviour _behaviour;
        #endregion

        #region Setup methods
        /// <summary>
        /// Создание компонента перед каждым тестом.
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            _behaviour = new GameObject("Behaviour").AddComponent<LotusTestBehaviour>();
        }

        /// <summary>
        /// Удаление компонента после каждого теста.
        /// </summary>
        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_behaviour.gameObject);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Реализованный интерфейс возвращает сам компонент.
        /// </summary>
        [Test]
        public void GetInterface_Implemented_ReturnsComponent()
        {
            Assert.That(_behaviour.GetInterface<ILotusTestBehaviour>(), Is.SameAs(_behaviour));
        }

        /// <summary>
        /// Нереализованный интерфейс возвращает null.
        /// </summary>
        [Test]
        public void GetInterface_NotImplemented_ReturnsNull()
        {
            Assert.That(_behaviour.GetInterface<IDisposable>(), Is.Null);
        }

        /// <summary>
        /// Тип, который не является интерфейсом, возвращает null.
        /// </summary>
        [Test]
        public void GetInterface_NotInterface_ReturnsNull()
        {
            Assert.That(_behaviour.GetInterface<LotusTestBehaviour>(), Is.Null);
        }
        #endregion
    }
}
