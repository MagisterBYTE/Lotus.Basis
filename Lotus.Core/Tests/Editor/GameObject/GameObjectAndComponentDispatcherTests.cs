using System.Collections;
using System.Collections.Generic;

using NUnit.Framework;

using UnityEngine;

namespace Lotus.Core.GameObjects
{
    /// <summary>
    /// Набор EditMode unit-тестов для подсистемы игровых объектов и компонентов Unity 7.0
    /// </summary>
    [TestFixture]
    public class GameObjectAndComponentDispatcherTests
    {
        private interface ITestMarker
        {
            int Value { get; }
        }

        private sealed class TestMarkerComponent : MonoBehaviour, ITestMarker
        {
            public int Value { get; set; }
        }

        private sealed class SecondaryComponent : MonoBehaviour
        {
        }

        private readonly List<GameObject> _createdObjects = new List<GameObject>();

        [SetUp]
        public void SetUp()
        {
            XGameObjectDispatcher.OnResetEditor();
            XComponentDispatcher.OnResetEditor();
        }

        [TearDown]
        public void TearDown()
        {
            for (var i = _createdObjects.Count - 1; i >= 0; i--)
            {
                if (_createdObjects[i] != null)
                {
                    Object.DestroyImmediate(_createdObjects[i]);
                }
            }

            _createdObjects.Clear();
            XGameObjectDispatcher.OnResetEditor();
            XComponentDispatcher.OnResetEditor();
        }

        private GameObject CreateTrackedGameObject(string name, bool active = true, string tag = "Untagged")
        {
            var go = new GameObject(name);
            go.tag = tag;
            go.SetActive(active);
            _createdObjects.Add(go);
            return go;
        }

        #region XGameObjectExtension Tests
        [Test]
        public void IsPrefab_And_IsValidSceneObject_BehaveCorrectly()
        {
            var sceneObj = CreateTrackedGameObject("SceneObj");
            Assert.IsFalse(sceneObj.IsPrefab());
            Assert.IsTrue(sceneObj.IsValidSceneObject());

            var hiddenObj = CreateTrackedGameObject("HiddenObj");
            hiddenObj.hideFlags = HideFlags.HideAndDontSave;
            Assert.IsFalse(hiddenObj.IsValidSceneObject());

            var notEditableObj = CreateTrackedGameObject("NotEditableObj");
            notEditableObj.hideFlags = HideFlags.NotEditable;
            Assert.IsFalse(notEditableObj.IsValidSceneObject());

            GameObject nullObj = null;
            Assert.IsFalse(nullObj.IsPrefab());
            Assert.IsFalse(nullObj.IsValidSceneObject());
        }

        [Test]
        public void GetPathScene_And_GetFullPathScene_ReturnFullHierarchyPath()
        {
            var root = CreateTrackedGameObject("Root");
            var child = CreateTrackedGameObject("Child");
            var leaf = CreateTrackedGameObject("Leaf");

            child.transform.SetParent(root.transform, false);
            leaf.transform.SetParent(child.transform, false);

            Assert.AreEqual("Root", root.GetPathScene());
            Assert.AreEqual("/Root", root.GetFullPathScene());

            Assert.AreEqual("Root/Child", child.GetPathScene());
            Assert.AreEqual("Root/Child/Leaf", leaf.GetPathScene());
            Assert.AreEqual("/Root/Child/Leaf", leaf.GetFullPathScene());
        }

        [Test]
        public void EnsureComponent_AddsOnce_AndReturnsExisting()
        {
            var go = CreateTrackedGameObject("ComponentHost");

            var first = go.EnsureComponent<TestMarkerComponent>();
            Assert.IsNotNull(first);

            var second = go.EnsureComponent<TestMarkerComponent>();
            Assert.AreSame(first, second);

            var byType = go.EnsureComponent(typeof(TestMarkerComponent));
            Assert.AreSame(first, byType);
            Assert.AreEqual(1, go.GetComponents<TestMarkerComponent>().Length);
        }

        [Test]
        public void FindInChildren_FindsDirectAndDeepChildren()
        {
            var root = CreateTrackedGameObject("Root");
            var level1 = CreateTrackedGameObject("Level1");
            var level2 = CreateTrackedGameObject("Level2");
            var level3 = CreateTrackedGameObject("Level3");

            level1.transform.SetParent(root.transform, false);
            level2.transform.SetParent(level1.transform, false);
            level3.transform.SetParent(level2.transform, false);

            Assert.AreSame(level1, root.FindInChildren("Level1", recursive: false));
            Assert.IsNull(root.FindInChildren("Level3", recursive: false));
            Assert.AreSame(level3, root.FindInChildren("Level3", recursive: true));
            Assert.IsNull(root.FindInChildren("NonExistent", recursive: true));
        }
        #endregion

        #region XGameObjectDispatcher Tests
        [Test]
        public void GameObjectDispatcher_FindByEntityId_ReturnsObjectInO1()
        {
            var go = CreateTrackedGameObject("TargetById", active: false);
            var id = go.GetEntityId();

            Assert.AreNotEqual(EntityId.None, id);
            Assert.AreSame(go, XGameObjectDispatcher.Find(id));
            Assert.AreSame(go, XGameObjectDispatcher.Find(id, "TargetById"));
            Assert.IsNull(XGameObjectDispatcher.Find(id, "WrongName"));
            Assert.IsNull(XGameObjectDispatcher.Find(EntityId.None));
        }

        [Test]
        public void GameObjectDispatcher_FindByNameAndPath_FindsInactiveObjects()
        {
            var root = CreateTrackedGameObject("EnvRoot", active: true);
            var inactiveChild = CreateTrackedGameObject("SecretDoor", active: false);
            inactiveChild.transform.SetParent(root.transform, false);

            XGameObjectDispatcher.UpdateCached();

            Assert.AreSame(inactiveChild, XGameObjectDispatcher.Find("SecretDoor"));
            Assert.AreSame(inactiveChild, XGameObjectDispatcher.Find("EnvRoot/SecretDoor"));
            Assert.AreSame(inactiveChild, XGameObjectDispatcher.Find("/EnvRoot/SecretDoor"));
            Assert.AreSame(inactiveChild, XGameObjectDispatcher.FindMatch("cretDo"));
        }

        [Test]
        public void GameObjectDispatcher_FindByTagAndPath_ResolvesCorrectObject()
        {
            var rootA = CreateTrackedGameObject("GroupA");
            var rootB = CreateTrackedGameObject("GroupB");

            var playerA = CreateTrackedGameObject("Unit", active: false, tag: "Player");
            var playerB = CreateTrackedGameObject("Unit", active: false, tag: "Player");

            playerA.transform.SetParent(rootA.transform, false);
            playerB.transform.SetParent(rootB.transform, false);

            XGameObjectDispatcher.UpdateCached();

            Assert.AreSame(playerB, XGameObjectDispatcher.Find("GroupB/Unit", "Unit", "Player"));
            Assert.AreSame(playerA, XGameObjectDispatcher.Find(playerA.GetEntityId(), "GroupB/Unit", "Unit", "Player"));
        }

        [Test]
        public void GameObjectDispatcher_BuildHierarchy_SetsParentsByEntityId()
        {
            var parent = CreateTrackedGameObject("ParentNode");
            var child = CreateTrackedGameObject("ChildNode");

            var hierarchy = new List<TGameObjectHierarchy>
            {
                new TGameObjectHierarchy { Id = parent.GetEntityId(), ParentId = EntityId.None, Object = parent.transform },
                new TGameObjectHierarchy { Id = child.GetEntityId(), ParentId = parent.GetEntityId(), Object = child.transform }
            };

            XGameObjectDispatcher.BuildHierarchy(hierarchy);

            Assert.AreSame(parent.transform, child.transform.parent);
        }

        [Test]
        public void GameObjectDispatcher_OnGameObjectAddedRemoved_And_Destroy_MaintainCache()
        {
            var go = CreateTrackedGameObject("DynamicObj", tag: "MainCamera");

            XGameObjectDispatcher.OnGameObjectAdded(go);
            Assert.IsTrue(XGameObjectDispatcher.CachedGameObjects.TryGetValue("MainCamera", out var list));
            Assert.Contains(go, list);

            XGameObjectDispatcher.Destroy(go);
            Assert.IsFalse(list.Contains(go));
            Assert.IsTrue(go == null);
        }

        [Test]
        public void GameObjectDispatcher_FindInList_WorksForIdNameAndMatch()
        {
            var go1 = CreateTrackedGameObject("Alpha_01");
            var go2 = CreateTrackedGameObject("Beta_02");
            var list = new ArrayList { go1, go2, "not_a_gameobject" };

            Assert.AreSame(go2, XGameObjectDispatcher.FindInList(go2.GetEntityId(), list));
            Assert.AreSame(go1, XGameObjectDispatcher.FindInList("Alpha_01", list));
            Assert.AreSame(go2, XGameObjectDispatcher.FindInListMatch("ta_0", list));
        }
        #endregion

        #region XComponentDispatcher Tests
        [Test]
        public void ComponentDispatcher_SetCachedComponents_DoesNotDuplicateOnRepeatedCalls()
        {
            var go1 = CreateTrackedGameObject("CompHost1", active: true);
            var go2 = CreateTrackedGameObject("CompHost2", active: false);
            var c1 = go1.AddComponent<TestMarkerComponent>();
            var c2 = go2.AddComponent<TestMarkerComponent>();

            XComponentDispatcher.SetCachedComponents<TestMarkerComponent>();
            XComponentDispatcher.SetCachedComponents<TestMarkerComponent>();

            Assert.IsTrue(XComponentDispatcher.CachedComponents.TryGetValue(typeof(TestMarkerComponent), out var cached));
            Assert.AreEqual(2, cached.Count);
            Assert.Contains(c1, cached);
            Assert.Contains(c2, cached);
        }

        [Test]
        public void ComponentDispatcher_GetAll_And_GetAllWithPredicate_IncludeInactive()
        {
            var go1 = CreateTrackedGameObject("Marker1", active: true);
            var go2 = CreateTrackedGameObject("Marker2", active: false);

            var c1 = go1.AddComponent<TestMarkerComponent>();
            c1.Value = 10;

            var c2 = go2.AddComponent<TestMarkerComponent>();
            c2.Value = 25;

            var all = XComponentDispatcher.GetAll<TestMarkerComponent>();
            Assert.AreEqual(2, all.Count);

            var filtered = XComponentDispatcher.GetAll<TestMarkerComponent>(m => m.Value > 15);
            Assert.AreEqual(1, filtered.Count);
            Assert.AreSame(c2, filtered[0]);
        }

        [Test]
        public void ComponentDispatcher_GetAllOfInterface_FindsAcrossActiveAndInactiveObjects()
        {
            var go1 = CreateTrackedGameObject("InterfaceActive", active: true);
            var go2 = CreateTrackedGameObject("InterfaceInactive", active: false);

            var c1 = go1.AddComponent<TestMarkerComponent>();
            var c2 = go2.AddComponent<TestMarkerComponent>();

            var found = XComponentDispatcher.GetAllOfInterface<ITestMarker>();
            Assert.AreEqual(2, found.Count);
            Assert.Contains(c1, found);
            Assert.Contains(c2, found);
        }

        [Test]
        public void ComponentDispatcher_GetAllFromList_DeduplicatesMixedItems()
        {
            var go = CreateTrackedGameObject("MixedHost");
            var marker = go.AddComponent<TestMarkerComponent>();
            var secondary = go.AddComponent<SecondaryComponent>();

            var mixedList = new ArrayList { go, marker, secondary };
            var result = XComponentDispatcher.GetAll<TestMarkerComponent>(mixedList);

            Assert.AreEqual(1, result.Count);
            Assert.AreSame(marker, result[0]);
        }

        [Test]
        public void ComponentDispatcher_FindOverloads_ResolveByEntityIdNameAndList()
        {
            var go = CreateTrackedGameObject("HeroUnit", active: false);
            var marker = go.AddComponent<TestMarkerComponent>();
            var secondary = go.AddComponent<SecondaryComponent>();

            XGameObjectDispatcher.UpdateCached();

            Assert.AreSame(marker, XComponentDispatcher.Find<TestMarkerComponent>());
            Assert.AreSame(marker, XComponentDispatcher.Find<TestMarkerComponent>(go.GetEntityId()));
            Assert.AreSame(marker, XComponentDispatcher.Find<TestMarkerComponent>(marker.GetEntityId()));
            Assert.AreSame(marker, XComponentDispatcher.Find<TestMarkerComponent>("HeroUnit"));
            Assert.AreSame(marker, XComponentDispatcher.FindMatch<TestMarkerComponent>("eroUn"));

            var list = new ArrayList { secondary };
            Assert.AreSame(marker, XComponentDispatcher.FindInList<TestMarkerComponent>("HeroUnit", list));
            Assert.AreSame(marker, XComponentDispatcher.FindInList<TestMarkerComponent>(go.GetEntityId(), list));
        }

        [Test]
        public void ComponentDispatcher_Destroy_RemovesFromCacheAndDestroysComponent()
        {
            var go = CreateTrackedGameObject("DestroyCompHost");
            var marker = go.AddComponent<TestMarkerComponent>();

            XComponentDispatcher.SetCachedComponents<TestMarkerComponent>();
            XComponentDispatcher.Destroy(marker);

            Assert.IsTrue(XComponentDispatcher.CachedComponents.TryGetValue(typeof(TestMarkerComponent), out var cached));
            Assert.IsFalse(cached.Contains(marker));
            Assert.IsTrue(marker == null);
        }
        #endregion
    }
}
