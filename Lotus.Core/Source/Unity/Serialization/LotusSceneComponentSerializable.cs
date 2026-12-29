#if UNITY_2017_1_OR_NEWER
using System.Text.Json;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
     * @{
     */

    /// <summary>
    /// Компонент сцены, который умеет сохранять и восстанавливать своё состояние
    /// в рамках снимка <see cref="LotusSerializableEntity"/>.
    /// </summary>
    public interface ILotusSceneComponentSerializable
    {
        /// <summary>
        /// Ключ компонента в снимке сцены.
        /// </summary>
        string ComponentKey { get; }

        /// <summary>
        /// Формирует состояние компонента для записи в снимок.
        /// </summary>
        /// <param name="context">Контекст текущей операции сериализации.</param>
        /// <returns>Объект состояния или <c>null</c>, если сохранять нечего.</returns>
        object? CaptureState(SerializationContext context);

        /// <summary>
        /// Восстанавливает состояние компонента из JSON-снимка.
        /// </summary>
        /// <param name="stateElement">JSON-состояние компонента.</param>
        /// <param name="options">Настройки JSON-сериализатора.</param>
        /// <param name="context">Контекст текущей операции десериализации.</param>
        void RestoreState(JsonElement stateElement, JsonSerializerOptions options, SerializationContext context);
    }

    /**@}*/
}
#endif
