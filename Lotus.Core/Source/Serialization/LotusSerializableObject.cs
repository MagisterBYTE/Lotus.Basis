using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.Serialization
{
    /**
     * \defgroup CoreSerialization Подсистема сериализации
     * \ingroup Core
     * \brief Подсистема сериализации данных обеспечивает расширенный механизм сериализации и связывания объектов.
     * @{
     */
    /// <summary>
    /// Формат сериализации данных.
    /// </summary>
    public enum SerializationFormat
    {
        /// <summary>
        /// Формат JSON (основной рабочий формат).
        /// </summary>
        Json,

        /// <summary>
        /// Бинарный формат (для высокоскоростного сетевого обмена и компактного хранения).
        /// </summary>
        Binary
    }
    
    /// <summary>
    /// Интерфейс для объектов, поддерживающих идентификацию, связывание ссылок и обновление состояния при десериализации.
    /// </summary>
    public interface ILotusSerializableObject
    {
        /// <summary>
        /// Уникальный постоянный идентификатор объекта в рамках графа сериализации.
        /// </summary>
        long SerializationId { get; set; }
    }
    /**@}*/
}