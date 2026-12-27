#if UNITY_2017_1_OR_NEWER
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using UnityEngine;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
     * @{
     */

    /// <summary>
    /// Базовый абстрактный класс для компонентов сцены Unity, поддерживающих сериализацию состояния
    /// через <see cref="LotusSerializableEntity"/>.
    /// </summary>
    /// <remarks>
    /// Инкапсулирует типизированную упаковку и распаковку DTO-состояния <typeparamref name="TState"/>,
    /// освобождая наследников от необходимости вручную работать с <see cref="JsonElement"/>.
    /// </remarks>
    /// <typeparam name="TState">Тип объекта состояния или DTO компонента.</typeparam>
    [RequireComponent(typeof(LotusSerializableEntity))]
    public abstract class LotusSerializableComponentBase<TState> : MonoBehaviour, ILotusSceneComponentSerializable
        where TState : class
    {
        #region Properties
        /// <inheritdoc />
        public virtual string ComponentKey => GetType().FullName ?? GetType().Name;
        #endregion

        #region ILotusSceneComponentSerializable
        /// <inheritdoc />
        public object? CaptureState(SerializationContext context)
        {
            return OnCaptureState(context);
        }

        /// <inheritdoc />
        public void RestoreState(JsonElement stateElement, JsonSerializerOptions options, SerializationContext context)
        {
            var state = stateElement.Deserialize<TState>(options);
            if (state != null)
            {
                OnRestoreState(state, context);
            }
        }
        #endregion

        #region Abstract methods
        /// <summary>
        /// Формирует DTO-состояние компонента для записи в JSON.
        /// </summary>
        /// <param name="context">Активный контекст сериализации (содержит реестр всех сущностей сцены).</param>
        /// <returns>Экземпляр <typeparamref name="TState"/> или null, если сохранять нечего.</returns>
        protected abstract TState? OnCaptureState(SerializationContext context);

        /// <summary>
        /// Применяет загруженное DTO-состояние к компоненту.
        /// </summary>
        /// <param name="state">Десериализованное состояние компонента.</param>
        /// <param name="context">Активный контекст десериализации для разрешения ссылок по <see cref="ILotusSerializableObject.SerializationId"/>.</param>
        protected abstract void OnRestoreState(TState state, SerializationContext context);
        #endregion
    }

    #region Example Implementation (Entity Stats, Inventory & Scene References)
    /// <summary>
    /// Пример DTO-состояния игрового персонажа/объекта сцены:
    /// числовые параметры, цвет, полиморфный инвентарь и перекрестные ссылки на другие сущности сцены.
    /// </summary>
    public sealed class WorldActorStateDto
    {
        public string DisplayName { get; set; } = string.Empty;
        public float Health { get; set; }
        public Color TintColor { get; set; } = Color.white;
        public Vector3 PatrolOrigin { get; set; }

        /// <summary>
        /// Идентификатор целевого объекта на сцене (<see cref="LotusSerializableEntity.SerializationId"/>),
        /// на который ссылается данный компонент (0 — если цель не задана).
        /// </summary>
        public long TargetEntityId { get; set; }

        /// <summary>
        /// Список идентификаторов связанных объектов сцены (например, точки маршрута или союзники).
        /// </summary>
        public List<long> WaypointEntityIds { get; set; } = new();

        /// <summary>
        /// Полиморфный список предметов инвентаря (сериализуется с поддержкой <see cref="JsonDerivedTypeAttribute"/>).
        /// </summary>
        public List<ActorInventoryItemDto> Inventory { get; set; } = new();
    }

    [JsonDerivedType(typeof(WeaponInventoryItemDto), "weapon")]
    [JsonDerivedType(typeof(ResourceInventoryItemDto), "resource")]
    public abstract class ActorInventoryItemDto
    {
        public string ItemId { get; set; } = string.Empty;
    }

    public sealed class WeaponInventoryItemDto : ActorInventoryItemDto
    {
        public int Damage { get; set; }
        public float Durability { get; set; }
    }

    public sealed class ResourceInventoryItemDto : ActorInventoryItemDto
    {
        public int Count { get; set; }
    }

    /// <summary>
    /// Пример практического компонента сцены Unity, реализующего сохранение и восстановление:
    /// параметров, структур Unity (<see cref="Color"/>, <see cref="Vector3"/>),
    /// полиморфного инвентаря и ссылок на другие <see cref="LotusSerializableEntity"/> на сцене.
    /// </summary>
    public class WorldActorSerializableComponent : LotusSerializableComponentBase<WorldActorStateDto>
    {
        #region Fields
        [Header("Основные параметры")]
        [SerializeField]
        private string _displayName = "Actor";

        [SerializeField]
        private float _health = 100f;

        [SerializeField]
        private Color _tintColor = Color.white;

        [SerializeField]
        private Vector3 _patrolOrigin;

        [Header("Ссылки на объекты сцены")]
        [SerializeField]
        private LotusSerializableEntity? _targetEntity;

        [SerializeField]
        private List<LotusSerializableEntity> _waypoints = new();

        [Header("Инвентарь")]
        [SerializeReference]
        private List<ActorInventoryItemDto> _inventory = new();
        #endregion

        #region Properties
        public string DisplayName
        {
            get => _displayName;
            set => _displayName = value;
        }

        public float Health
        {
            get => _health;
            set => _health = value;
        }

        public LotusSerializableEntity? TargetEntity
        {
            get => _targetEntity;
            set => _targetEntity = value;
        }

        public List<LotusSerializableEntity> Waypoints => _waypoints;
        public List<ActorInventoryItemDto> Inventory => _inventory;
        #endregion

        #region Serialization methods
        /// <inheritdoc />
        protected override WorldActorStateDto OnCaptureState(SerializationContext context)
        {
            // Гарантируем, что у целевого объекта сцены есть SerializationId и он зарегистрирован в контексте
            long targetId = 0;
            if (_targetEntity != null)
            {
                _targetEntity.EnsureSerializationId();
                context.Register(_targetEntity);
                targetId = _targetEntity.SerializationId;
            }

            // Собираем идентификаторы всех точек маршрута на сцене
            var waypointIds = new List<long>(_waypoints.Count);
            for (var i = 0; i < _waypoints.Count; i++)
            {
                var wp = _waypoints[i];
                if (wp != null)
                {
                    wp.EnsureSerializationId();
                    context.Register(wp);
                    waypointIds.Add(wp.SerializationId);
                }
            }

            return new WorldActorStateDto
            {
                DisplayName = _displayName,
                Health = _health,
                TintColor = _tintColor,
                PatrolOrigin = _patrolOrigin,
                TargetEntityId = targetId,
                WaypointEntityIds = waypointIds,
                Inventory = new List<ActorInventoryItemDto>(_inventory)
            };
        }

        /// <inheritdoc />
        protected override void OnRestoreState(WorldActorStateDto state, SerializationContext context)
        {
            _displayName = state.DisplayName;
            _health = state.Health;
            _tintColor = state.TintColor;
            _patrolOrigin = state.PatrolOrigin;

            // Восстанавливаем ссылку на целевой объект сцены по его SerializationId из контекста
            _targetEntity = null;
            if (state.TargetEntityId != 0 &&
                context.TryGetObject(state.TargetEntityId, out var resolvedTarget) &&
                resolvedTarget is LotusSerializableEntity targetEntity)
            {
                _targetEntity = targetEntity;
            }

            // Восстанавливаем список ссылок на точки маршрута
            _waypoints.Clear();
            if (state.WaypointEntityIds != null)
            {
                for (var i = 0; i < state.WaypointEntityIds.Count; i++)
                {
                    var wpId = state.WaypointEntityIds[i];
                    if (wpId != 0 &&
                        context.TryGetObject(wpId, out var resolvedWp) &&
                        resolvedWp is LotusSerializableEntity wpEntity)
                    {
                        _waypoints.Add(wpEntity);
                    }
                }
            }

            // Восстанавливаем полиморфный инвентарь
            _inventory.Clear();
            if (state.Inventory != null)
            {
                _inventory.AddRange(state.Inventory);
            }

#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                UnityEditor.EditorUtility.SetDirty(this);
            }
#endif
        }
        #endregion
    }
    #endregion

    /**@}*/
}
#endif
