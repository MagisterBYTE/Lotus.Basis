using System.Collections;
using System.Collections.Generic;

using NUnit.Framework;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Lotus.Core.GameObjects
{
    /// <summary>
    /// Набор PlayMode unit-тестов для подсистемы игровых объектов и компонентов Unity 7.0
    /// </summary>
    [TestFixture]
    public class GameObjectAndComponentDispatcherPlayModeTests
    {
        private interface IPlayModeMarker
        {
            string TagId { get; }
        }

        private sealed class PlayModeMarkerComponent : MonoBehaviour, IPlayModeMarker
        {
            public string TagId { get; set; }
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
                    Object.Destroy(_createdObjects[i]);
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

        [UnityTest]
        public IEnumerator GameObjectDispatcher_Destroy_InPlayMode_RemovesFromCacheImmediately_AndDestroysNextFrame()
        {
            var go = CreateTrackedGameObject("PlayModeVictim", tag: "Player");
            var id = go.GetEntityId();

            XGameObjectDispatcher.OnGameObjectAdded(go);
            Assert.IsTrue(XGameObjectDispatcher.CachedGameObjects.TryGetValue("Player", out var cached));
            Assert.Contains(go, cached);

            XGameObjectDispatcher.Destroy(go);

            // Из кэша объект должен пропасть сразу в том же кадре
            Assert.IsFalse(cached.Contains(go));

            // В PlayMode Unity.Object.Destroy откладывает фактическое уничтожение до конца кадра
            yield return null;

            Assert.IsTrue(go == null);
            Assert.IsNull(XGameObjectDispatcher.Find(id));
        }

        [UnityTest]
        public IEnumerator ComponentDispatcher_Destroy_InPlayMode_DisablesAndDestroysAfterFrame()
        {
            var go = CreateTrackedGameObject("PlayModeCompHost");
            var marker = go.AddComponent<PlayModeMarkerComponent>();
            marker.enabled = true;

            XComponentDispatcher.SetCachedComponents<PlayModeMarkerComponent>();
            Assert.IsTrue(XComponentDispatcher.CachedComponents.TryGetValue(typeof(PlayModeMarkerComponent), out var cached));
            Assert.Contains(marker, cached);

            XComponentDispatcher.Destroy(marker);

            // В PlayMode поведение сразу выключается и удаляется из кэша
            Assert.IsFalse(marker.enabled);
            Assert.IsFalse(cached.Contains(marker));

            yield return null;

            Assert.IsTrue(marker == null);
            Assert.IsNull(XComponentDispatcher.Find<PlayModeMarkerComponent>());
        }

        [UnityTest]
        public IEnumerator ComponentDispatcher_GetAllOfInterface_FindsAcrossAdditiveScenes()
        {
            var mainObj = CreateTrackedGameObject("MainSceneMarker", active: true);
            var mainComp = mainObj.AddComponent<PlayModeMarkerComponent>();
            mainComp.TagId = "Main";

            var additiveScene = SceneManager.CreateScene("LotusAdditiveTestScene");
            var additiveObj = new GameObject("AdditiveSceneInactiveMarker");
            additiveObj.SetActive(false);
            var additiveComp = additiveObj.AddComponent<PlayModeMarkerComponent>();
            additiveComp.TagId = "Additive";
            SceneManager.MoveGameObjectToScene(additiveObj, additiveScene);

            yield return null;

            var allInterfaces = XComponentDispatcher.GetAllOfInterface<IPlayModeMarker>();
            Assert.AreEqual(2, allInterfaces.Count);
            Assert.Contains(mainComp, allInterfaces);
            Assert.Contains(additiveComp, allInterfaces);

            if (additiveScene.IsValid() && additiveScene.isLoaded)
            {
                yield return SceneManager.UnloadSceneAsync(additiveScene);
            }

        }

        [UnityTest]
        public IEnumerator GameObjectDispatcher_OnInit_RebuildsCacheAcrossRuntimeObjects()
        {
            var activeGo = CreateTrackedGameObject("RuntimeActive", active: true, tag: "Respawn");
            var inactiveGo = CreateTrackedGameObject("RuntimeInactive", active: false, tag: "Respawn");

            yield return null;

            XGameObjectDispatcher.OnInit();

            Assert.IsTrue(XGameObjectDispatcher.CachedGameObjects.TryGetValue("Respawn", out var list));
            Assert.Contains(activeGo, list);
            Assert.Contains(inactiveGo, list);
            Assert.AreSame(inactiveGo, XGameObjectDispatcher.Find("RuntimeInactive"));
        }

        [UnityTest]
        public IEnumerator GameObjectDispatcher_FindByEntityId_ResolvesAfterFrameYield()
        {
            var go = CreateTrackedGameObject("PersistentEntity", active: false);
            var marker = go.AddComponent<PlayModeMarkerComponent>();

            yield return null;

            var goId = go.GetEntityId();
            var compId = marker.GetEntityId();

            Assert.AreSame(go, XGameObjectDispatcher.Find(goId));
            Assert.AreSame(marker, XComponentDispatcher.Find<PlayModeMarkerComponent>(goId));
            Assert.AreSame(marker, XComponentDispatcher.Find<PlayModeMarkerComponent>(compId));
        }
    }
}
