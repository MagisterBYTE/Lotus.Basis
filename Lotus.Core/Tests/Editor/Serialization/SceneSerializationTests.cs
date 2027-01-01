using System.IO;
using System.Text.Json;

using Lotus.Core.Serialization;

using NUnit.Framework;

using UnityEditor.SceneManagement;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools.Utils;

namespace Lotus.Core.Serialization
{
    /// <summary>
    /// EditMode-тесты сохранения и загрузки данных сцены.
    /// </summary>
    [TestFixture]
    public class SceneSerializationTests
    {
        #region Fields
        private Scene _previousScene;
        private Scene _testScene;
        private string _tempFilePath = string.Empty;
        #endregion

        #region Setup methods
        /// <summary>
        /// Создаёт изолированную аддитивную сцену для теста.
        /// </summary>
        [SetUp]
        public void SetUp()
        {
            _previousScene = SceneManager.GetActiveScene();
            _testScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(_testScene);
            _tempFilePath = Path.Combine(Path.GetTempPath(), "LotusSceneSerializationTests_" + Path.GetRandomFileName() + ".json");
        }

        /// <summary>
        /// Закрывает тестовую сцену и удаляет временный файл.
        /// </summary>
        [TearDown]
        public void TearDown()
        {
            if (_previousScene.IsValid())
            {
                SceneManager.SetActiveScene(_previousScene);
            }

            if (_testScene.IsValid())
            {
                EditorSceneManager.CloseScene(_testScene, true);
            }

            if (!string.IsNullOrEmpty(_tempFilePath) && File.Exists(_tempFilePath))
            {
                File.Delete(_tempFilePath);
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Нулевые и повторяющиеся идентификаторы исправляются при сборе сущностей.
        /// </summary>
        [Test]
        public void CollectAllSceneEntities_RepairsZeroAndDuplicateIds()
        {
            var first = CreateEntity("First", 5);
            var duplicate = CreateEntity("Duplicate", 5);
            var empty = CreateEntity("Empty", 0);

            var entities = SceneSerializationRegistry.CollectAllSceneEntities();

            Assert.AreEqual(3, entities.Count);
            Assert.AreNotEqual(0, first.SerializationId);
            Assert.AreNotEqual(0, duplicate.SerializationId);
            Assert.AreNotEqual(0, empty.SerializationId);
            Assert.AreNotEqual(first.SerializationId, duplicate.SerializationId);
            Assert.AreNotEqual(first.SerializationId, empty.SerializationId);
            Assert.AreNotEqual(duplicate.SerializationId, empty.SerializationId);
        }

        /// <summary>
        /// Следующий идентификатор выделяется больше текущего максимума.
        /// </summary>
        [Test]
        public void AllocateSerializationId_ReturnsNextMaxId()
        {
            CreateEntity("A", 3);
            CreateEntity("B", 8);

            var nextId = SceneSerializationRegistry.AllocateSerializationId();

            Assert.AreEqual(9, nextId);
        }

        /// <summary>
        /// Снимок сохраняет имя, активность, локальный TRS, родителя и состояние компонента.
        /// </summary>
        [Test]
        public void CaptureScene_StoresTransformHierarchyAndComponentState()
        {
            var parent = CreateEntity("Parent", 10);
            parent.transform.localPosition = new Vector3(1f, 2f, 3f);
            parent.transform.localRotation = Quaternion.Euler(10f, 20f, 30f);
            parent.transform.localScale = new Vector3(2f, 2f, 2f);

            var child = CreateEntity("Child", 11);
            child.transform.SetParent(parent.transform, false);
            child.transform.localPosition = new Vector3(-4f, 5f, -6f);
            child.gameObject.SetActive(false);

            var component = child.gameObject.AddComponent<SceneSerializationTestComponent>();
            component.Label = "hero";
            component.Value = 42;
            component.Offset = new Vector3(7f, 8f, 9f);
            component.Target = parent;

            var snapshot = SceneSerializationRegistry.CaptureScene("TestScene", CreateSerializer(true));
            var parentSnapshot = FindEntity(snapshot, 10);
            var childSnapshot = FindEntity(snapshot, 11);

            Assert.AreEqual("TestScene", snapshot.SceneName);
            Assert.AreEqual(2, snapshot.Entities.Count);
            Assert.AreEqual("Parent", parentSnapshot.Name);
            Assert.AreEqual(0, parentSnapshot.ParentSerializationId);
            Assert.That(parentSnapshot.LocalPosition, Is.EqualTo(new Vector3(1f, 2f, 3f)).Using(Vector3EqualityComparer.Instance));
            Assert.That(parentSnapshot.LocalRotation, Is.EqualTo(Quaternion.Euler(10f, 20f, 30f)).Using(QuaternionEqualityComparer.Instance));
            Assert.That(parentSnapshot.LocalScale, Is.EqualTo(new Vector3(2f, 2f, 2f)).Using(Vector3EqualityComparer.Instance));

            Assert.AreEqual("Child", childSnapshot.Name);
            Assert.AreEqual(10, childSnapshot.ParentSerializationId);
            Assert.IsFalse(childSnapshot.Active);
            Assert.AreEqual(1, childSnapshot.Components.Count);
            Assert.AreEqual("SceneSerializationTest", childSnapshot.Components[0].ComponentKey);

            var state = childSnapshot.Components[0].State.Deserialize<SceneSerializationTestState>(CreateSerializer(true).Options);
            Assert.IsNotNull(state);
            Assert.AreEqual("hero", state!.Label);
            Assert.AreEqual(42, state.Value);
            Assert.That(state.Offset, Is.EqualTo(new Vector3(7f, 8f, 9f)).Using(Vector3EqualityComparer.Instance));
            Assert.AreEqual(10, state.TargetEntityId);
        }

        /// <summary>
        /// Снимок проходит JSON round-trip в компактном и объектном формате векторов.
        /// </summary>
        [Test]
        public void SceneSnapshot_JsonRoundTrip_CompactAndObjectFormats(
            [Values(true, false)] bool compactStrings)
        {
            var entity = CreateEntity("Movable", 21);
            entity.transform.localPosition = new Vector3(3f, -2f, 1.5f);
            entity.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            var component = entity.gameObject.AddComponent<SceneSerializationTestComponent>();
            component.Offset = new Vector3(0.25f, 0.5f, 0.75f);

            var serializer = CreateSerializer(compactStrings);
            var snapshot = SceneSerializationRegistry.CaptureScene("JsonScene", serializer);
            var json = serializer.SerializeToString(snapshot);
            var loaded = serializer.DeserializeFromString<SceneSnapshot>(json);

            Assert.IsNotNull(loaded);
            Assert.AreEqual("JsonScene", loaded!.SceneName);
            Assert.AreEqual(1, loaded.Entities.Count);
            Assert.That(loaded.Entities[0].LocalPosition, Is.EqualTo(new Vector3(3f, -2f, 1.5f)).Using(Vector3EqualityComparer.Instance));
            Assert.That(loaded.Entities[0].LocalRotation, Is.EqualTo(Quaternion.Euler(0f, 90f, 0f)).Using(QuaternionEqualityComparer.Instance));

            var state = loaded.Entities[0].Components[0].State.Deserialize<SceneSerializationTestState>(serializer.Options);
            Assert.IsNotNull(state);
            Assert.That(state!.Offset, Is.EqualTo(new Vector3(0.25f, 0.5f, 0.75f)).Using(Vector3EqualityComparer.Instance));
        }

        /// <summary>
        /// Сохранение снимка в файл и последующая загрузка восстанавливают изменённые данные сцены.
        /// </summary>
        [Test]
        public void SaveAndLoadScene_RestoresChangedEntityAndComponent()
        {
            var parent = CreateEntity("Parent", 31);
            var child = CreateEntity("Child", 32);
            child.transform.SetParent(parent.transform, false);
            child.transform.localPosition = new Vector3(1f, 0f, 0f);
            var component = child.gameObject.AddComponent<SceneSerializationTestComponent>();
            component.Label = "before";
            component.Value = 7;
            component.Offset = new Vector3(1f, 2f, 3f);
            component.Target = parent;

            var serializer = CreateSerializer(true);
            var snapshot = SceneSerializationRegistry.CaptureScene("SaveLoad", serializer);
            serializer.SaveToFile(_tempFilePath, snapshot);

            parent.gameObject.name = "ChangedParent";
            child.gameObject.name = "ChangedChild";
            child.transform.SetParent(null, false);
            child.transform.localPosition = new Vector3(9f, 9f, 9f);
            child.gameObject.SetActive(false);
            component.Label = "after";
            component.Value = 99;
            component.Offset = Vector3.zero;
            component.Target = null;

            var loaded = serializer.LoadFromFile<SceneSnapshot>(_tempFilePath);
            Assert.IsNotNull(loaded);
            SceneSerializationRegistry.RestoreScene(loaded!, serializer);

            Assert.AreEqual("Parent", parent.gameObject.name);
            Assert.AreEqual("Child", child.gameObject.name);
            Assert.AreEqual(parent.transform, child.transform.parent);
            Assert.That(child.transform.localPosition, Is.EqualTo(new Vector3(1f, 0f, 0f)).Using(Vector3EqualityComparer.Instance));
            Assert.IsTrue(child.gameObject.activeSelf);
            Assert.AreEqual("before", component.Label);
            Assert.AreEqual(7, component.Value);
            Assert.That(component.Offset, Is.EqualTo(new Vector3(1f, 2f, 3f)).Using(Vector3EqualityComparer.Instance));
            Assert.AreSame(parent, component.Target);
        }

        /// <summary>
        /// Списки идентификаторов пишутся обычным JSON-массивом и восстанавливаются после загрузки.
        /// </summary>
        [Test]
        public void SaveAndLoadScene_RestoresComponentIdList()
        {
            var parent = CreateEntity("Parent", 81);
            var child = CreateEntity("Child", 82);
            var component = child.gameObject.AddComponent<SceneSerializationTestComponent>();
            component.LinkedIds.Add(81);

            var serializer = CreateSerializer(true);
            var snapshot = SceneSerializationRegistry.CaptureScene("IdList", serializer);
            var childSnapshot = FindEntity(snapshot, 82);
            Assert.AreEqual(JsonValueKind.Array, childSnapshot.Components[0].State.GetProperty("linkedIds").ValueKind);

            serializer.SaveToFile(_tempFilePath, snapshot);
            component.LinkedIds.Clear();

            var loaded = serializer.LoadFromFile<SceneSnapshot>(_tempFilePath);
            Assert.IsNotNull(loaded);
            SceneSerializationRegistry.RestoreScene(loaded!, serializer);

            Assert.AreEqual(1, component.LinkedIds.Count);
            Assert.AreEqual(81, component.LinkedIds[0]);
        }

        /// <summary>
        /// Загрузка принимает старый формат списков со ссылочными метаданными $id/$values.
        /// </summary>
        [Test]
        public void RestoreScene_ReadsReferenceStyleComponentIdList()
        {
            var parent = CreateEntity("Parent", 91);
            var child = CreateEntity("Child", 92);
            var component = child.gameObject.AddComponent<SceneSerializationTestComponent>();
            component.Label = "hero";
            component.LinkedIds.Add(91);

            var serializer = CreateSerializer(true);
            var snapshot = SceneSerializationRegistry.CaptureScene("RefList", serializer);
            var childSnapshot = FindEntity(snapshot, 92);
            using (var document = JsonDocument.Parse(
                       "{\"$id\":\"-1\",\"label\":\"hero\",\"value\":0,\"offset\":\"0;0;0\",\"targetEntityId\":0,\"linkedIds\":{\"$id\":\"-2\",\"$values\":[91]}}"))
            {
                childSnapshot.Components[0].State = document.RootElement.Clone();
            }

            component.Label = "changed";
            component.LinkedIds.Clear();
            SceneSerializationRegistry.RestoreScene(snapshot, serializer);

            Assert.AreEqual("hero", component.Label);
            Assert.AreEqual(1, component.LinkedIds.Count);
            Assert.AreEqual(91, component.LinkedIds[0]);
            Assert.IsNotNull(parent);
        }

        /// <summary>
        /// Отсутствующая сущность создаётся стандартной фабрикой при восстановлении.
        /// </summary>
        [Test]
        public void RestoreScene_RecreatesMissingEntityWithDefaultFactory()
        {
            var entity = CreateEntity("Original", 41);
            entity.transform.localPosition = new Vector3(4f, 5f, 6f);
            var serializer = CreateSerializer(true);
            var snapshot = SceneSerializationRegistry.CaptureScene("Missing", serializer);

            Object.DestroyImmediate(entity.gameObject);

            SceneSerializationRegistry.RestoreScene(snapshot, serializer);

            var restored = FindSceneEntity(41);
            Assert.IsNotNull(restored);
            Assert.AreEqual("Original", restored!.gameObject.name);
            Assert.That(restored.transform.localPosition, Is.EqualTo(new Vector3(4f, 5f, 6f)).Using(Vector3EqualityComparer.Instance));
        }

        /// <summary>
        /// Пользовательская фабрика создаёт отсутствующую сущность при восстановлении.
        /// </summary>
        [Test]
        public void RestoreScene_UsesCustomEntityFactory()
        {
            var entity = CreateEntity("FactorySource", 51);
            var serializer = CreateSerializer(true);
            var snapshot = SceneSerializationRegistry.CaptureScene("Factory", serializer);
            Object.DestroyImmediate(entity.gameObject);

            SceneSerializationRegistry.RestoreScene(
                snapshot,
                serializer,
                entityFactory: entitySnapshot =>
                {
                    var created = CreateEntity("FromFactory_" + entitySnapshot.Name, entitySnapshot.SerializationId);
                    return created;
                });

            var restored = FindSceneEntity(51);
            Assert.IsNotNull(restored);
            Assert.AreEqual("FactorySource", restored!.gameObject.name);
        }

        /// <summary>
        /// При включённом флаге сущности, которых нет в снимке, удаляются.
        /// </summary>
        [Test]
        public void RestoreScene_DestroysMissingEntitiesWhenRequested()
        {
            var kept = CreateEntity("Kept", 61);
            var serializer = CreateSerializer(true);
            var snapshot = SceneSerializationRegistry.CaptureScene("DestroyMissing", serializer);
            var extra = CreateEntity("Extra", 62);

            SceneSerializationRegistry.RestoreScene(snapshot, serializer, destroyMissingEntities: true);

            Assert.IsNotNull(kept);
            Assert.IsTrue(kept);
            Assert.IsTrue(extra == null);
            Assert.IsNull(FindSceneEntity(62));
            Assert.IsNotNull(FindSceneEntity(61));
        }

        /// <summary>
        /// Без флагов системные компоненты Unity не попадают в снимок.
        /// </summary>
        [Test]
        public void CaptureScene_WithoutVolumeFlags_SkipsUnityComponents()
        {
            var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = "PlainSphere";
            var entity = sphere.AddComponent<LotusSerializableEntity>();
            entity.SerializationId = 71;
            entity.SerializationVolume = TSceneSerializationVolume.Transform;

            var snapshot = SceneSerializationRegistry.CaptureScene("NoFlags", CreateSerializer(true));
            var entitySnapshot = FindEntity(snapshot, 71);

            Assert.AreEqual(0, entitySnapshot.Components.Count);
            Assert.IsNull(FindComponentSnapshot(entitySnapshot, "Unity.MeshRenderer"));
            Assert.IsNull(FindComponentSnapshot(entitySnapshot, "Unity.SphereCollider"));
        }

        /// <summary>
        /// При выставленных флагах снимок сохраняет enabled рендерера и radius сферы.
        /// </summary>
        [Test]
        public void CaptureScene_WithVolumeFlags_StoresRendererAndColliderState()
        {
            var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = "FlaggedSphere";
            var entity = sphere.AddComponent<LotusSerializableEntity>();
            entity.SerializationId = 72;
            entity.SerializationVolume =
                TSceneSerializationVolume.Transform |
                TSceneSerializationVolume.Renderer |
                TSceneSerializationVolume.Collider3D;

            var renderer = sphere.GetComponent<MeshRenderer>();
            var collider = sphere.GetComponent<SphereCollider>();
            renderer.enabled = false;
            collider.radius = 1.75f;

            var serializer = CreateSerializer(true);
            var snapshot = SceneSerializationRegistry.CaptureScene("Flags", serializer);
            var entitySnapshot = FindEntity(snapshot, 72);
            var rendererSnapshot = FindComponentSnapshot(entitySnapshot, "Unity.MeshRenderer:0");
            var colliderSnapshot = FindComponentSnapshot(entitySnapshot, "Unity.SphereCollider:0");

            Assert.IsNotNull(rendererSnapshot);
            Assert.IsNotNull(colliderSnapshot);

            var rendererState = rendererSnapshot!.State.Deserialize<UnityRendererState>(serializer.Options);
            var colliderState = colliderSnapshot!.State.Deserialize<UnityColliderState>(serializer.Options);
            Assert.IsNotNull(rendererState);
            Assert.IsNotNull(colliderState);
            Assert.IsFalse(rendererState!.Enabled);
            Assert.AreEqual(1.75f, colliderState!.Radius);
        }

        /// <summary>
        /// Загрузка снимка возвращает runtime-состояние рендерера и коллайдера и не меняет sharedMesh.
        /// </summary>
        [Test]
        public void SaveAndLoadScene_RestoresRendererAndColliderWithoutChangingMesh()
        {
            var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = "RestoreSphere";
            var entity = sphere.AddComponent<LotusSerializableEntity>();
            entity.SerializationId = 73;
            entity.SerializationVolume =
                TSceneSerializationVolume.Transform |
                TSceneSerializationVolume.Renderer |
                TSceneSerializationVolume.Collider3D;

            var renderer = sphere.GetComponent<MeshRenderer>();
            var collider = sphere.GetComponent<SphereCollider>();
            var meshFilter = sphere.GetComponent<MeshFilter>();
            var originalMesh = meshFilter.sharedMesh;
            renderer.enabled = false;
            collider.radius = 2.25f;
            collider.isTrigger = true;

            var serializer = CreateSerializer(true);
            var snapshot = SceneSerializationRegistry.CaptureScene("RestoreFlags", serializer);
            serializer.SaveToFile(_tempFilePath, snapshot);

            renderer.enabled = true;
            collider.radius = 0.5f;
            collider.isTrigger = false;

            var loaded = serializer.LoadFromFile<SceneSnapshot>(_tempFilePath);
            Assert.IsNotNull(loaded);
            SceneSerializationRegistry.RestoreScene(loaded!, serializer);

            Assert.IsFalse(renderer.enabled);
            Assert.AreEqual(2.25f, collider.radius);
            Assert.IsTrue(collider.isTrigger);
            Assert.AreSame(originalMesh, meshFilter.sharedMesh);
        }
        #endregion

        #region Helpers
        private static JsonSerializerService CreateSerializer(bool compactStrings)
        {
            var serializer = new JsonSerializerService();
            serializer.AddUnityConverters(compactStrings);
            return serializer;
        }

        private static LotusSerializableEntity CreateEntity(string objectName, long serializationId)
        {
            var entity = new GameObject(objectName).AddComponent<LotusSerializableEntity>();
            entity.SerializationId = serializationId;
            return entity;
        }

        private static SceneComponentSnapshot? FindComponentSnapshot(SceneEntitySnapshot entitySnapshot, string componentKey)
        {
            for (var i = 0; i < entitySnapshot.Components.Count; i++)
            {
                if (entitySnapshot.Components[i].ComponentKey == componentKey)
                {
                    return entitySnapshot.Components[i];
                }
            }

            return null;
        }

        private static SceneEntitySnapshot FindEntity(SceneSnapshot snapshot, long serializationId)
        {
            for (var i = 0; i < snapshot.Entities.Count; i++)
            {
                if (snapshot.Entities[i].SerializationId == serializationId)
                {
                    return snapshot.Entities[i];
                }
            }

            Assert.Fail("Entity snapshot was not found: " + serializationId);
            return null!;
        }

        private static LotusSerializableEntity? FindSceneEntity(long serializationId)
        {
            var entities = SceneSerializationRegistry.CollectAllSceneEntities();
            for (var i = 0; i < entities.Count; i++)
            {
                if (entities[i] != null && entities[i].SerializationId == serializationId)
                {
                    return entities[i];
                }
            }

            return null;
        }
        #endregion
    }
}
