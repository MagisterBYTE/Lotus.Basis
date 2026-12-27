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
    /// Фабрика обработчика ссылок, привязанная к конкретному экземпляру <see cref="SerializationContext"/>.
    /// </summary>
    public sealed class SerializationReferenceHandler : ReferenceHandler
    {
        #region Fields
        private readonly SerializationContext _context;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует обработчик ссылок для указанного контекста.
        /// </summary>
        /// <param name="context">Контекст сериализации.</param>
        public SerializationReferenceHandler(SerializationContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        #endregion

        #region ReferenceHandler methods
        /// <summary>
        /// Создает резолвер ссылок для указанного контекста.
        /// </summary>
        /// <returns>Резолвер ссылок.</returns>
        public override ReferenceResolver CreateResolver()
        {
            return new SerializationReferenceResolver(_context);
        }
        #endregion
    }
    /**@}*/
}
