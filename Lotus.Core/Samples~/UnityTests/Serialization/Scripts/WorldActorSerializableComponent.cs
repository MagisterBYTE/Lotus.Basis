using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

using Lotus.Core.Serialization;

using UnityEngine;

namespace Lotus.Core.UnityTests
{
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

    [Serializable]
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
            long targetId = 0;
            if (_targetEntity != null)
            {
                _targetEntity.EnsureSerializationId();
                context.Register(_targetEntity);
                targetId = _targetEntity.SerializationId;
            }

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

            _targetEntity = null;
            if (state.TargetEntityId != 0 &&
                context.TryGetObject(state.TargetEntityId, out var resolvedTarget) &&
                resolvedTarget is LotusSerializableEntity targetEntity)
            {
                _targetEntity = targetEntity;
            }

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
}
