using System.Collections.Generic;
using System.Text.Json;

using Lotus.Core.Serialization;

using UnityEngine;

namespace Lotus.Core.Serialization
{
    /// <summary>
    /// Тестовое состояние компонента сцены.
    /// </summary>
    public sealed class SceneSerializationTestState
    {
        /// <summary>
        /// Текстовая метка.
        /// </summary>
        public string Label { get; set; } = string.Empty;

        /// <summary>
        /// Числовое значение.
        /// </summary>
        public int Value { get; set; }

        /// <summary>
        /// Смещение.
        /// </summary>
        public Vector3 Offset { get; set; }

        /// <summary>
        /// Идентификатор связанной сущности.
        /// </summary>
        public long TargetEntityId { get; set; }

        /// <summary>
        /// Список идентификаторов связанных сущностей.
        /// </summary>
        public List<long> LinkedIds { get; set; } = new();
    }

    /// <summary>
    /// Тестовый компонент для проверки сохранения и восстановления состояния сцены.
    /// </summary>
    public sealed class SceneSerializationTestComponent : MonoBehaviour, ILotusSceneComponentSerializable
    {
        #region Fields
        /// <summary>
        /// Текстовая метка.
        /// </summary>
        public string Label = string.Empty;

        /// <summary>
        /// Числовое значение.
        /// </summary>
        public int Value;

        /// <summary>
        /// Смещение.
        /// </summary>
        public Vector3 Offset;

        /// <summary>
        /// Связанная сущность сцены.
        /// </summary>
        public LotusSerializableEntity? Target;

        /// <summary>
        /// Идентификаторы связанных сущностей.
        /// </summary>
        public List<long> LinkedIds = new();
        #endregion

        #region Properties
        /// <inheritdoc />
        public string ComponentKey => "SceneSerializationTest";
        #endregion

        #region Interface ILotusSceneComponentSerializable
        /// <inheritdoc />
        public object? CaptureState(SerializationContext context)
        {
            long targetId = 0;
            if (Target != null)
            {
                Target.EnsureSerializationId();
                context.Register(Target);
                targetId = Target.SerializationId;
            }

            return new SceneSerializationTestState
            {
                Label = Label,
                Value = Value,
                Offset = Offset,
                TargetEntityId = targetId,
                LinkedIds = new List<long>(LinkedIds)
            };
        }

        /// <inheritdoc />
        public void RestoreState(JsonElement stateElement, JsonSerializerOptions options, SerializationContext context)
        {
            var state = stateElement.Deserialize<SceneSerializationTestState>(options);
            if (state == null)
            {
                return;
            }

            Label = state.Label;
            Value = state.Value;
            Offset = state.Offset;
            Target = null;
            if (state.TargetEntityId != 0 &&
                context.TryGetObject(state.TargetEntityId, out var resolved) &&
                resolved is LotusSerializableEntity entity)
            {
                Target = entity;
            }

            LinkedIds.Clear();
            if (state.LinkedIds != null)
            {
                LinkedIds.AddRange(state.LinkedIds);
            }
        }
        #endregion
    }
}
