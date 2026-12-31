using NUnit.Framework;

using UnityEngine;

namespace Lotus.Core.Components
{
    /// <summary>
    /// Тесты <see cref="XComponentExtension"/> в режиме редактора.
    /// </summary>
    public class ComponentExtensionTests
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
            _root = new GameObject("Root");
        }

        /// <summary>
        /// Удаление корневого объекта после каждого теста.
        /// </summary>
        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Повторный вызов возвращает уже добавленный компонент.
        /// </summary>
        [Test]
        public void EnsureComponent_ReturnsSameInstance()
        {
            var first = _root.transform.EnsureComponent<BoxCollider>();
            var second = _root.transform.EnsureComponent<BoxCollider>();

            Assert.That(first, Is.Not.Null);
            Assert.That(second, Is.SameAs(first));
            Assert.That(_root.GetComponents<BoxCollider>().Length, Is.EqualTo(1));
        }

        /// <summary>
        /// Компонент удаляется с игрового объекта.
        /// </summary>
        [Test]
        public void RemoveComponent_RemovesComponent()
        {
            _root.AddComponent<BoxCollider>();

            _root.transform.RemoveComponent<BoxCollider>();

            Assert.That(_root.GetComponent<BoxCollider>() == null, Is.True);
        }

        /// <summary>
        /// Отсутствующий дочерний объект создаётся со слоем родителя.
        /// </summary>
        [Test]
        public void AddChildComponent_CreatesChildWithParentLayer()
        {
            _root.layer = 2;

            var child = _root.transform.AddChildComponent<BoxCollider>("Child");

            Assert.That(child.transform.parent, Is.SameAs(_root.transform));
            Assert.That(child.name, Is.EqualTo("Child"));
            Assert.That(child.gameObject.layer, Is.EqualTo(2));
            Assert.That(_root.transform.AddChildComponent<BoxCollider>("Child"), Is.SameAs(child));
        }

        /// <summary>
        /// Поиск на втором уровне вложенности выполняется только по флагу.
        /// </summary>
        [Test]
        public void FindComponentInChildren_SearchesSecondLevelOnDemand()
        {
            var child = _root.transform.AddChildComponent<BoxCollider>("Child");
            var nested = child.AddChildComponent<SphereCollider>("Nested");

            Assert.That(_root.transform.FindComponentInChildren<BoxCollider>("Child"), Is.SameAs(child));
            Assert.That(_root.transform.FindComponentInChildren<SphereCollider>("Nested"), Is.Null);
            Assert.That(_root.transform.FindComponentInChildren<SphereCollider>("Nested", true), Is.SameAs(nested));
        }
        #endregion
    }
}
