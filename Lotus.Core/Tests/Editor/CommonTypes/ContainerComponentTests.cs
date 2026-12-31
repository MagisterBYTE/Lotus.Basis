using System.Collections.ObjectModel;

using NUnit.Framework;

using UnityEngine;
using UnityEngine.TestTools;

namespace Lotus.Core.CommonTypes
{
    /// <summary>
    /// Тесты <see cref="ContainerComponent{TItem}"/> в режиме редактора.
    /// </summary>
    public class ContainerComponentTests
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
            _prefab.gameObject.SetActive(false);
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
            Object.DestroyImmediate(_root.gameObject);
            Object.DestroyImmediate(_prefab.gameObject);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Добавленный элемент становится дочерним объектом родителя контейнера.
        /// </summary>
        [Test]
        public void AddExistsItem_ParentsItemToContainerRoot()
        {
            var item = new GameObject("Existing").transform;

            _container.AddExistsItem(item);

            Assert.That(_container.Count, Is.EqualTo(1));
            Assert.That(_container[0], Is.SameAs(item));
            Assert.That(item.parent, Is.SameAs(_root));
            Assert.That(item.name, Is.EqualTo("Item_0"));
        }

        /// <summary>
        /// Элемент из префаба создаётся как новый активный объект.
        /// </summary>
        [Test]
        public void AddNewItemFromPrefab_CreatesActiveCopy()
        {
            var item = _container.AddNewItemFromPrefab();

            Assert.That(item, Is.Not.SameAs(_prefab));
            Assert.That(item.gameObject.activeSelf, Is.True);
            Assert.That(item.parent, Is.SameAs(_root));
            Assert.That(_container.Count, Is.EqualTo(1));
        }

        /// <summary>
        /// Без префаба элемент не создаётся и выводится ошибка.
        /// </summary>
        [Test]
        public void AddNewItemFromPrefab_WithoutPrefab_LogsError()
        {
            _container.ItemPrefab = null;
            LogAssert.Expect(LogType.Error, "ItemPrefab == NULL");

            var item = _container.AddNewItemFromPrefab();

            Assert.That(item, Is.Null);
            Assert.That(_container.Count, Is.Zero);
        }

        /// <summary>
        /// Вставленный элемент занимает ту же позицию в списке и в иерархии.
        /// </summary>
        [Test]
        public void InsertItem_PlacesItemAtIndex()
        {
            CreateItems(2);
            var item = new GameObject("Inserted").transform;

            _container.InsertItem(1, item);

            Assert.That(_container[1], Is.SameAs(item));
            AssertHierarchyMatchesList();
        }

        /// <summary>
        /// Перемещение элемента обновляет порядок в иерархии.
        /// </summary>
        [Test]
        public void MoveItem_UpdatesSiblingOrder()
        {
            CreateItems(3);
            var first = _container[0];

            _container.MoveItem(0, 2);

            Assert.That(_container[2], Is.SameAs(first));
            AssertHierarchyMatchesList();
        }

        /// <summary>
        /// Сортировка элементов обновляет порядок в иерархии.
        /// </summary>
        [Test]
        public void SortItems_UpdatesSiblingOrder()
        {
            CreateItems(3);
            for (var i = 0; i < _container.Count; i++)
            {
                _container[i].localPosition = new Vector3(10 - i, 0f, 0f);
            }

            _container.SortItems((a, b) => a.localPosition.x.CompareTo(b.localPosition.x));

            Assert.That(_container[0].localPosition.x, Is.EqualTo(8f));
            AssertHierarchyMatchesList();
        }

        /// <summary>
        /// Порядок списка можно взять из иерархии.
        /// </summary>
        [Test]
        public void UpdateIndexItems_TakesOrderFromHierarchy()
        {
            CreateItems(3);
            var first = _container[0];
            first.SetAsLastSibling();

            _container.UpdateIndexItems();

            Assert.That(_container[2], Is.SameAs(first));
            AssertHierarchyMatchesList();
        }

        /// <summary>
        /// Удаление из списка сохраняет игровой объект.
        /// </summary>
        [Test]
        public void RemoveItem_KeepsGameObject()
        {
            var item = _container.AddNewItemFromPrefab();

            var removed = _container.RemoveItem(item);

            Assert.That(removed, Is.True);
            Assert.That(_container.Count, Is.Zero);
            Assert.That(item != null, Is.True);
        }

        /// <summary>
        /// Удаление элемента уничтожает его игровой объект.
        /// </summary>
        [Test]
        public void DeleteItem_DestroysGameObject()
        {
            var item = _container.AddNewItemFromPrefab();

            _container.DeleteItem(0);

            Assert.That(_container.Count, Is.Zero);
            Assert.That(item == null, Is.True);
        }

        /// <summary>
        /// Поиск по имени возвращает элемент или null.
        /// </summary>
        [Test]
        public void GetItemFromName_ReturnsMatchingItem()
        {
            CreateItems(2);

            Assert.That(_container.GetItemFromName("Item_1"), Is.SameAs(_container[1]));
            Assert.That(_container.GetItemFromName("Missing"), Is.Null);
        }

        /// <summary>
        /// Контейнер повторяет изменения наблюдаемого источника данных.
        /// </summary>
        [Test]
        public void ItemsSource_TracksObservableCollection()
        {
            var source = new ObservableCollection<int> { 1, 2 };
            _container.ItemConstructor = data =>
            {
                var item = new GameObject().transform;
                item.localPosition = new Vector3((int)data, 0f, 0f);
                return item;
            };
            _container.ItemsSource = source;
            AssertSourceMatches(source);

            source.Add(3);
            AssertSourceMatches(source);

            source.Insert(0, 0);
            AssertSourceMatches(source);

            source[1] = 10;
            AssertSourceMatches(source);

            source.Move(0, 2);
            AssertSourceMatches(source);

            source.RemoveAt(1);
            AssertSourceMatches(source);

            source.Clear();
            AssertSourceMatches(source);
        }

        private void CreateItems(int count)
        {
            for (var i = 0; i < count; i++)
            {
                _container.AddNewItemFromPrefab();
            }
        }

        private void AssertHierarchyMatchesList()
        {
            Assert.That(_root.childCount, Is.EqualTo(_container.Count));
            for (var i = 0; i < _container.Count; i++)
            {
                Assert.That(_root.GetChild(i), Is.SameAs(_container[i]));
            }
        }

        private void AssertSourceMatches(ObservableCollection<int> source)
        {
            Assert.That(_container.Count, Is.EqualTo(source.Count));
            for (var i = 0; i < source.Count; i++)
            {
                Assert.That(_container[i].localPosition.x, Is.EqualTo((float)source[i]));
            }

            AssertHierarchyMatchesList();
        }
        #endregion
    }
}
