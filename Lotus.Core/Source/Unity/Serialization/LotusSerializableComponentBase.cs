#if UNITY_2017_1_OR_NEWER
using System.Text.Json;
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

        #region Interface ILotusSceneComponentSerializable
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
    /**@}*/
}
#endif
