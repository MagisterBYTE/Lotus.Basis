#if UNITY_2017_1_OR_NEWER
using System;
using System.Collections.Generic;
using System.Text.Json;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
     * @{
     */
    /// <summary>
    /// Снимок состояния одной сущности сцены.
    /// </summary>
    public sealed class SceneEntitySnapshot
    {
        /// <summary>
        /// Постоянный идентификатор сущности.
        /// </summary>
        public long SerializationId { get; set; }

        /// <summary>
        /// Идентификатор родительской сущности или 0, если родителя нет.
        /// </summary>
        public long ParentSerializationId { get; set; }

        /// <summary>
        /// Имя игрового объекта.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Ключ префаба: путь ассета или имя ресурса.
        /// </summary>
        public string PrefabKey { get; set; } = string.Empty;

        /// <summary>
        /// Активность игрового объекта.
        /// </summary>
        public bool Active { get; set; } = true;

        /// <summary>
        /// Локальная позиция.
        /// </summary>
        public Vector3 LocalPosition { get; set; }

        /// <summary>
        /// Локальный поворот.
        /// </summary>
        public Quaternion LocalRotation { get; set; } = Quaternion.identity;

        /// <summary>
        /// Локальный масштаб.
        /// </summary>
        public Vector3 LocalScale { get; set; } = Vector3.one;

        /// <summary>
        /// Состояния пользовательских и выбранных системных компонентов.
        /// </summary>
        public List<SceneComponentSnapshot> Components { get; set; } = new();
    }

    /// <summary>
    /// Снимок состояния одного сериализуемого компонента.
    /// </summary>
    public sealed class SceneComponentSnapshot
    {
        /// <summary>
        /// Ключ компонента.
        /// </summary>
        public string ComponentKey { get; set; } = string.Empty;

        /// <summary>
        /// JSON-состояние компонента.
        /// </summary>
        public JsonElement State { get; set; }
    }

    /// <summary>
    /// Снимок активной сцены.
    /// </summary>
    public sealed class SceneSnapshot
    {
        /// <summary>
        /// Имя сцены.
        /// </summary>
        public string SceneName { get; set; } = string.Empty;

        /// <summary>
        /// Сущности сцены.
        /// </summary>
        public List<SceneEntitySnapshot> Entities { get; set; } = new();
    }

    /// <summary>
    /// Сбор, сохранение и восстановление сущностей сцены.
    /// </summary>
    public static class SceneSerializationRegistry
    {
        #region Collect methods
        /// <summary>
        /// Собирает все <see cref="LotusSerializableEntity"/> активной сцены
        /// и исправляет нулевые или повторяющиеся идентификаторы.
        /// </summary>
        /// <returns>Список сущностей сцены.</returns>
        public static List<LotusSerializableEntity> CollectAllSceneEntities()
        {
            var entities = FindSceneEntities();
            RepairSerializationIds(entities);
            return entities;
        }

        /// <summary>
        /// Выделяет свободный идентификатор сериализации на текущей сцене.
        /// </summary>
        /// <returns>Новый ненулевой идентификатор.</returns>
        public static long AllocateSerializationId()
        {
            var entities = FindSceneEntities();
            long maxId = 0;
            for (var i = 0; i < entities.Count; i++)
            {
                if (entities[i] != null && entities[i].SerializationId > maxId)
                {
                    maxId = entities[i].SerializationId;
                }
            }

            return maxId + 1;
        }
        #endregion

        #region Capture methods
        /// <summary>
        /// Формирует снимок активной сцены.
        /// </summary>
        /// <param name="sceneName">Имя сцены.</param>
        /// <param name="serializer">JSON-сериализатор для состояний компонентов.</param>
        /// <returns>Снимок сцены.</returns>
        public static SceneSnapshot CaptureScene(string sceneName, JsonSerializerService serializer)
        {
            ArgumentNullException.ThrowIfNull(serializer);

            var context = new SerializationContext();
            var entities = CollectAllSceneEntities();
            var snapshot = new SceneSnapshot
            {
                SceneName = sceneName ?? string.Empty
            };

            for (var i = 0; i < entities.Count; i++)
            {
                var entity = entities[i];
                if (entity == null)
                {
                    continue;
                }

                context.Register(entity);
            }

            for (var i = 0; i < entities.Count; i++)
            {
                var entity = entities[i];
                if (entity == null)
                {
                    continue;
                }

                snapshot.Entities.Add(CaptureEntity(entity, serializer, context));
            }

            return snapshot;
        }
        #endregion

        #region Restore methods
        /// <summary>
        /// Восстанавливает активную сцену из снимка.
        /// </summary>
        /// <param name="snapshot">Загруженный снимок.</param>
        /// <param name="serializer">JSON-сериализатор для состояний компонентов.</param>
        /// <param name="entityFactory">Фабрика создания отсутствующих сущностей, обычно из префаба.</param>
        /// <param name="destroyMissingEntities">Удалять сущности, которых нет в снимке.</param>
        public static void RestoreScene(
            SceneSnapshot snapshot,
            JsonSerializerService serializer,
            Func<SceneEntitySnapshot, LotusSerializableEntity?>? entityFactory = null,
            bool destroyMissingEntities = false)
        {
            ArgumentNullException.ThrowIfNull(snapshot);
            ArgumentNullException.ThrowIfNull(serializer);

            var existing = CollectAllSceneEntities();
            var entitiesById = new Dictionary<long, LotusSerializableEntity>();
            for (var i = 0; i < existing.Count; i++)
            {
                var entity = existing[i];
                if (entity != null && entity.SerializationId != 0)
                {
                    entitiesById[entity.SerializationId] = entity;
                }
            }

            var snapshotIds = new HashSet<long>();
            for (var i = 0; i < snapshot.Entities.Count; i++)
            {
                var entitySnapshot = snapshot.Entities[i];
                if (entitySnapshot == null || entitySnapshot.SerializationId == 0)
                {
                    continue;
                }

                snapshotIds.Add(entitySnapshot.SerializationId);
                if (!entitiesById.TryGetValue(entitySnapshot.SerializationId, out var entity) || entity == null)
                {
                    entity = entityFactory?.Invoke(entitySnapshot) ?? CreateEntity(entitySnapshot);
                    entity.SerializationId = entitySnapshot.SerializationId;
                    entitiesById[entitySnapshot.SerializationId] = entity;
                }
            }

            var context = new SerializationContext();
            foreach (var pair in entitiesById)
            {
                if (snapshotIds.Contains(pair.Key) && pair.Value != null)
                {
                    context.Register(pair.Value);
                }
            }

            var restoreOptions = serializer.CreateOptions(context);
            for (var i = 0; i < snapshot.Entities.Count; i++)
            {
                var entitySnapshot = snapshot.Entities[i];
                if (entitySnapshot == null ||
                    !entitiesById.TryGetValue(entitySnapshot.SerializationId, out var entity) ||
                    entity == null)
                {
                    continue;
                }

                RestoreEntity(entity, entitySnapshot, entitiesById, restoreOptions, context);
            }

            if (destroyMissingEntities)
            {
                for (var i = 0; i < existing.Count; i++)
                {
                    var entity = existing[i];
                    if (entity != null && !snapshotIds.Contains(entity.SerializationId))
                    {
                        DestroyEntity(entity);
                    }
                }
            }
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Находит все сущности сцены.
        /// </summary>
        /// <returns>Список сущностей сцены.</returns>
        private static List<LotusSerializableEntity> FindSceneEntities()
        {
            var found =
#if UNITY_6000_0_OR_NEWER
                UnityEngine.Object.FindObjectsByType<LotusSerializableEntity>(FindObjectsInactive.Include);
#elif UNITY_2020_1_OR_NEWER
                UnityEngine.Object.FindObjectsByType<LotusSerializableEntity>(
                    FindObjectsInactive.Include,
                    FindObjectsSortMode.None);
#else
                UnityEngine.Object.FindObjectsOfType<LotusSerializableEntity>();
#endif
            var result = new List<LotusSerializableEntity>(found.Length);
            var activeScene = SceneManager.GetActiveScene();
            for (var i = 0; i < found.Length; i++)
            {
                var entity = found[i];
                if (entity != null && entity.gameObject.scene == activeScene)
                {
                    result.Add(entity);
                }
            }

            return result;
        }

        /// <summary>
        /// Исправляет идентификаторы сериализации сущностей сцены.
        /// </summary>
        /// <param name="entities">Список сущностей сцены.</param>
        private static void RepairSerializationIds(List<LotusSerializableEntity> entities)
        {
            var used = new HashSet<long>();
            long maxId = 0;
            for (var i = 0; i < entities.Count; i++)
            {
                var entity = entities[i];
                if (entity == null)
                {
                    continue;
                }

                var id = entity.SerializationId;
                if (id != 0 && used.Add(id))
                {
                    if (id > maxId)
                    {
                        maxId = id;
                    }

                    continue;
                }

                entity.SerializationId = 0;
            }

            for (var i = 0; i < entities.Count; i++)
            {
                var entity = entities[i];
                if (entity == null || entity.SerializationId != 0)
                {
                    continue;
                }

                maxId++;
                entity.SerializationId = maxId;
                used.Add(maxId);
            }
        }

        /// <summary>
        /// Формирует снимок состояния одной сущности сцены.
        /// </summary>
        /// <param name="entity">Сущность сцены.</param>
        /// <param name="serializer">JSON-сериализатор для состояний компонентов.</param>
        /// <param name="context">Контекст текущей операции сериализации.</param>
        /// <returns>Снимок состояния сущности сцены.</returns>
        private static SceneEntitySnapshot CaptureEntity(
            LotusSerializableEntity entity,
            JsonSerializerService serializer,
            SerializationContext context)
        {
            var transform = entity.transform;
            var parentEntity = transform.parent != null
                ? transform.parent.GetComponentInParent<LotusSerializableEntity>()
                : null;

            var snapshot = new SceneEntitySnapshot
            {
                SerializationId = entity.SerializationId,
                ParentSerializationId = parentEntity != null && parentEntity != entity
                    ? parentEntity.SerializationId
                    : 0,
                Name = entity.gameObject.name,
                PrefabKey = GetPrefabKey(entity.gameObject),
                Active = entity.gameObject.activeSelf,
                LocalPosition = transform.localPosition,
                LocalRotation = transform.localRotation,
                LocalScale = transform.localScale
            };

            var behaviours = entity.GetComponents<MonoBehaviour>();
            for (var i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is not ILotusSceneComponentSerializable component)
                {
                    continue;
                }

                var state = component.CaptureState(context);
                snapshot.Components.Add(new SceneComponentSnapshot
                {
                    ComponentKey = component.ComponentKey,
                    State = SerializeState(serializer, state)
                });
            }

            XUnityComponentCapture.Capture(
                entity,
                snapshot,
                state => SerializeState(serializer, state),
                context);

            return snapshot;
        }

        /// <summary>
        /// Восстанавливает состояние одной сущности сцены из снимка.
        /// </summary>
        /// <param name="entity">Сущность сцены.</param>
        /// <param name="snapshot">Снимок состояния сущности сцены.</param>
        /// <param name="entitiesById">Словарь сущностей сцены по идентификаторам.</param>
        /// <param name="options">Настройки JSON-сериализатора для состояний компонентов.</param>
        /// <param name="context">Контекст текущей операции десериализации.</param>
        private static void RestoreEntity(
            LotusSerializableEntity entity,
            SceneEntitySnapshot snapshot,
            Dictionary<long, LotusSerializableEntity> entitiesById,
            JsonSerializerOptions options,
            SerializationContext context)
        {
            entity.gameObject.name = snapshot.Name ?? string.Empty;
            entity.gameObject.SetActive(snapshot.Active);

            var transform = entity.transform;
            if (snapshot.ParentSerializationId != 0 &&
                entitiesById.TryGetValue(snapshot.ParentSerializationId, out var parent) &&
                parent != null)
            {
                transform.SetParent(parent.transform, false);
            }
            else
            {
                transform.SetParent(null, false);
            }

            transform.localPosition = snapshot.LocalPosition;
            transform.localRotation = snapshot.LocalRotation;
            transform.localScale = snapshot.LocalScale;

            if (snapshot.Components == null)
            {
                return;
            }

            for (var i = 0; i < snapshot.Components.Count; i++)
            {
                var componentSnapshot = snapshot.Components[i];
                if (componentSnapshot == null || string.IsNullOrEmpty(componentSnapshot.ComponentKey))
                {
                    continue;
                }

                if (XUnityComponentCapture.IsUnityComponentKey(componentSnapshot.ComponentKey))
                {
                    XUnityComponentCapture.Restore(
                        entity,
                        componentSnapshot.ComponentKey,
                        componentSnapshot.State,
                        options,
                        context);
                    continue;
                }

                var component = FindComponent(entity, componentSnapshot.ComponentKey);
                if (component == null)
                {
                    continue;
                }

                component.RestoreState(componentSnapshot.State, options, context);
            }
        }

        /// <summary>
        /// Находит компонент по ключу в сущности сцены.
        /// </summary>
        /// <param name="entity">Сущность сцены.</param>
        /// <param name="componentKey">Ключ компонента.</param>
        /// <returns>Компонент или <c>null</c>, если компонент не найден.</returns>
        private static ILotusSceneComponentSerializable? FindComponent(
            LotusSerializableEntity entity,
            string componentKey)
        {
            var behaviours = entity.GetComponents<MonoBehaviour>();
            for (var i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is ILotusSceneComponentSerializable component &&
                    string.Equals(component.ComponentKey, componentKey, StringComparison.Ordinal))
                {
                    return component;
                }
            }

            return null;
        }

        /// <summary>
        /// Создает новую сущность сцены из снимка.
        /// </summary>
        /// <param name="snapshot">Снимок состояния сущности сцены.</param>
        /// <returns>Созданная сущность сцены.</returns>
        private static LotusSerializableEntity CreateEntity(SceneEntitySnapshot snapshot)
        {
            var go = new GameObject(string.IsNullOrEmpty(snapshot.Name) ? "Entity" : snapshot.Name);
            return go.AddComponent<LotusSerializableEntity>();
        }

        /// <summary>
        /// Уничтожает сущность сцены.
        /// </summary>
        /// <param name="entity">Сущность сцены.</param>
        private static void DestroyEntity(LotusSerializableEntity entity)
        {
            if (Application.isPlaying)
            {
                UnityEngine.Object.Destroy(entity.gameObject);
            }
            else
            {
                UnityEngine.Object.DestroyImmediate(entity.gameObject);
            }
        }

        /// <summary>
        /// Сериализует состояние компонента в JSON-элемент.
        /// </summary>
        /// <param name="serializer">JSON-сериализатор для состояний компонентов.</param>
        /// <param name="state">Состояние компонента.</param>
        /// <returns>JSON-элемент состояния компонента.</returns>
        private static JsonElement SerializeState(
            JsonSerializerService serializer,
            object? state)
        {
            if (state == null)
            {
                return default;
            }

            // Состояние компонента — обычный DTO: ссылки на сущности уже записаны как SerializationId.
            // Контекст здесь включать нельзя: ReferenceHandler превращает списки в объекты $id/$values.
            var json = serializer.SerializeToString(state);
            if (string.IsNullOrWhiteSpace(json))
            {
                return default;
            }

            using var document = JsonDocument.Parse(json);
            return document.RootElement.Clone();
        }

        private static string GetPrefabKey(GameObject gameObject)
        {
#if UNITY_EDITOR
            var path = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(gameObject);
            if (!string.IsNullOrEmpty(path))
            {
                return path;
            }
#endif
            return string.Empty;
        }
        #endregion
    }
    /**@}*/
}
#endif
