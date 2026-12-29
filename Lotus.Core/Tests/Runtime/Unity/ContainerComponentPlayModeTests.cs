using System.Collections;
using System.Collections.ObjectModel;

using NUnit.Framework;

using UnityEngine;
using UnityEngine.TestTools;

namespace Lotus.Core.Tests
{
    /// <summary>
    /// Тесты <see cref="ContainerComponent{TItem}"/> в игровом режиме.
    /// </summary>
    public class ContainerComponentPlayModeTests
    {
        #region Fields
        private Transform _root;
        private Transform _prefab;
        private ContainerComponent<Transform> _container;
        #endregion

        #region Setup methods
        /// <summary>
        /// Создание контейнера перед каждым тестом.
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Root").transform;
            _prefab = new GameObject("Prefab").transform;
            _container = new ContainerComponent<Transform>
            {
                Parent = _root,
                ItemPrefab = _prefab
            };
        }

        /// <summary>
        /// Удаление созданных объектов после каждого теста.
        /// </summary>
        [TearDown]
        public void TearDown()
        {
            _container.ItemsSource = null;
            Object.Destroy(_root.gameObject);
            Object.Destroy(_prefab.gameObject);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Игровой объект удалённого элемента уничтожается к следующему кадру.
        /// </summary>
        /// <returns>Перечислитель шагов теста.</returns>
        [UnityTest]
        public IEnumerator DeleteItem_DestroysGameObjectNextFrame()
        {
            var item = _container.AddNewItemFromPrefab();

            _container.DeleteItem(item);
            Assert.That(_container.Count, Is.Zero);

            yield return null;

            Assert.That(item == null, Is.True);
            Assert.That(_root.childCount, Is.Zero);
        }

        /// <summary>
        /// После удаления из источника данных порядок в иерархии совпадает со списком.
        /// </summary>
        /// <returns>Перечислитель шагов теста.</returns>
        [UnityTest]
        public IEnumerator ItemsSource_RemoveKeepsHierarchyOrder()
        {
            var source = new ObservableCollection<int> { 1, 2, 3 };
            _container.ItemsSource = source;

            source.RemoveAt(0);
            yield return null;

            Assert.That(_container.Count, Is.EqualTo(2));
            Assert.That(_root.childCount, Is.EqualTo(2));
            for (var i = 0; i < _container.Count; i++)
            {
                Assert.That(_root.GetChild(i), Is.SameAs(_container[i]));
            }
        }
        #endregion
    }
}
