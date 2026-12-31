#if UNITY_2017_1_OR_NEWER
using System;

using UnityEngine;

namespace Lotus.Core
{
    /** \addtogroup CoreUnityTween
    *@{*/
    /// <summary>
    /// Центральный диспетчер для хранения и управления ресурсами анимации
    /// </summary>
    [Serializable]
    public class LotusTweenDispatcher : LotusSystemSingleton<LotusTweenDispatcher>, ISerializationCallbackReceiver,
        ILotusMessageHandler
    {
        #region Static properties
        /// <summary>
        /// Хранилище анимационных кривых
        /// </summary>
        public static LotusTweenCurveStorage CurveStorage
        {
            get
            {
                var dispatcher = Instance;
                if (dispatcher != null && dispatcher._curveStorage != null)
                {
                    return dispatcher._curveStorage;
                }

                return LotusTweenCurveStorage.Instance;
            }
        }

        /// <summary>
        /// Хранилище анимационных спрайтов
        /// </summary>
        public static LotusTweenSpriteStorage SpriteStorage
        {
            get
            {
                var dispatcher = Instance;
                if (dispatcher != null && dispatcher._spriteStorage != null)
                {
                    return dispatcher._spriteStorage;
                }

                return LotusTweenSpriteStorage.Instance;
            }
        }
        #endregion

        #region Fields
        [SerializeField]
        internal string _groupMessage = "Tween";

        // Основные параметры
        [SerializeField]
        internal LotusTweenCurveStorage _curveStorage;
        [SerializeField]
        internal LotusTweenSpriteStorage _spriteStorage;
        #endregion

        #region ILotusMessageHandler properties
        /// <summary>
        /// Группа которой принадлежит данный обработчик событий
        /// </summary>
        public string MessageHandlerGroup
        {
            get { return _groupMessage; }
        }
        #endregion

        #region Unity events
        /// <summary>
        /// Включение хранилища
        /// </summary>
        public void OnEnable()
        {
            if (ReferenceEquals(_instance, this))
            {
                XMessageDispatcher.RegisterMessageHandler(this);
            }
        }

        /// <summary>
        /// Отключение хранилища.
        /// </summary>
        public void OnDisable()
        {
            XMessageDispatcher.UnRegisterMessageHandler(this);
        }
        #endregion

        #region ISerializationCallbackReceiver methods
        /// <summary>
        /// Процесс перед сериализацией объекта
        /// </summary>
        public void OnBeforeSerialize()
        {
        }

        /// <summary>
        /// Процесс после сериализацией объекта
        /// </summary>
        public void OnAfterDeserialize()
        {
        }
        #endregion

        #region ILotusMessageHandler methods
        /// <summary>
        /// Основной метод для обработки сообщения
        /// </summary>
        /// <param name="args">Аргументы сообщения</param>
        /// <returns>Статус успешности обработки сообщений</returns>
        public int OnMessageHandler(MessageArgs args)
        {
            return XMessageHandlerResultCode.NOT_PROCESSED;
        }
        #endregion
    }
    /**@}*/
}
#endif
