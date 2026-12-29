#if UNITY_2017_1_OR_NEWER
using System;
using UnityEngine;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
     * @{
     */

    /// <summary>
    /// Компонент сцены с постоянным идентификатором для снимков и связывания ссылок.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Lotus/Core/Serialization/Serializable Entity")]
    public class LotusSerializableEntity : MonoBehaviour, ILotusSerializableObject
    {
        #region Fields
        [SerializeField]
        private long _serializationId;
        #endregion

        #region Properties
        /// <inheritdoc />
        public long SerializationId
        {
            get { return _serializationId; }
            set { _serializationId = value; }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Назначает идентификатор, если он ещё не задан.
        /// </summary>
        public void EnsureSerializationId()
        {
            if (_serializationId != 0)
            {
                return;
            }

            _serializationId = SceneSerializationRegistry.AllocateSerializationId();
        }
        #endregion

        #region Unity events
        /// <summary>
        /// Назначает идентификатор при добавлении компонента в редакторе.
        /// </summary>
        private void Reset()
        {
            EnsureSerializationId();
        }

        /// <summary>
        /// Назначает идентификатор при создании объекта.
        /// </summary>
        private void Awake()
        {
            EnsureSerializationId();
        }
        #endregion
    }

    /**@}*/
}
#endif
