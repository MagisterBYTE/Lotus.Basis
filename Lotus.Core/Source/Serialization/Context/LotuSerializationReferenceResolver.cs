using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// Резолвер ссылок для <see cref="System.Text.Json"/>, связывающий объекты графа через <see cref="SerializationContext"/>.
    /// </summary>
    public sealed class SerializationReferenceResolver : ReferenceResolver
    {
        #region Fields
        private readonly SerializationContext _context;
        private readonly Dictionary<string, object> _referenceToObject;
        private readonly Dictionary<object, string> _objectToReference;
        private long _fallbackIdCounter;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует резолвер ссылок на основе указанного контекста.
        /// </summary>
        /// <param name="context">Контекст операции сериализации.</param>
        public SerializationReferenceResolver(SerializationContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _referenceToObject = new Dictionary<string, object>(StringComparer.Ordinal);
            _objectToReference = new Dictionary<object, string>(ReferenceEqualityComparer.Instance);
            _fallbackIdCounter = -1;
        }
        #endregion

        #region ReferenceResolver methods
        /// <summary>
        /// Добавляет ссылку на объект в резолвер.
        /// </summary>
        /// <param name="referenceId">Идентификатор ссылки.</param>
        /// <param name="value">Объект, на который ссылается идентификатор.</param>
        public override void AddReference(string referenceId, object value)
        {
            if (string.IsNullOrEmpty(referenceId) || value == null)
            {
                return;
            }

            _referenceToObject[referenceId] = value;
            _objectToReference[value] = referenceId;

            if (value is ILotusSerializableObject serializable)
            {
                if (long.TryParse(referenceId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedId) && parsedId > 0)
                {
                    serializable.SerializationId = parsedId;
                }

                _context.Register(serializable);
            }
        }

        /// <summary>
        /// Получает идентификатор ссылки для указанного объекта.
        /// </summary>
        /// <param name="value">Объект, для которого нужно получить ссылку.</param>
        /// <param name="alreadyExists">True, если ссылка уже существует; False, если нужно создать новую.</param>
        /// <returns>Идентификатор ссылки.</returns>
        public override string GetReference(object value, out bool alreadyExists)
        {
            if (_objectToReference.TryGetValue(value, out var existingRef))
            {
                alreadyExists = true;
                return existingRef;
            }

            alreadyExists = false;

            string referenceId;
            if (value is ILotusSerializableObject serializable)
            {
                _context.Register(serializable);
                referenceId = serializable.SerializationId != 0
                    ? serializable.SerializationId.ToString(CultureInfo.InvariantCulture)
                    : (_fallbackIdCounter--).ToString(CultureInfo.InvariantCulture);
            }
            else
            {
                referenceId = (_fallbackIdCounter--).ToString(CultureInfo.InvariantCulture);
            }

            _objectToReference[value] = referenceId;
            _referenceToObject[referenceId] = value;
            return referenceId;
        }

        /// <summary>
        /// Разрешает ссылку на объект по его идентификатору.
        /// </summary>
        /// <param name="referenceId">Идентификатор ссылки.</param>
        /// <returns>Объект, на который ссылается идентификатор.</returns>
        /// <exception cref="JsonException">Если не удалось разрешить ссылку на объект с указанным идентификатором.</exception>
        public override object ResolveReference(string referenceId)
        {
            if (_referenceToObject.TryGetValue(referenceId, out var existing))
            {
                return existing;
            }

            if (long.TryParse(referenceId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedId) &&
                _context.TryGetObject(parsedId, out var registeredObject) &&
                registeredObject != null)
            {
                _referenceToObject[referenceId] = registeredObject;
                _objectToReference[registeredObject] = referenceId;
                return registeredObject;
            }

            throw new JsonException($"Не удалось разрешить ссылку на объект с идентификатором '{referenceId}'.");
        }
        #endregion
    }
    /**@}*/
}
