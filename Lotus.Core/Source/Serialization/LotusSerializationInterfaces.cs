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

    /// <summary>
    /// Основной контракт сериализатора данных.
    /// </summary>
    public interface ILotusSerializer : ILotusNameable
    {
        #region Properties
        /// <summary>
        /// Формат данных, поддерживаемый этим сериализатором.
        /// </summary>
        SerializationFormat Format { get; }

        #endregion

        #region Main methods
        /// <summary>
        /// Сериализует объект в поток.
        /// </summary>
        /// <param name="stream">Целевой поток для записи.</param>
        /// <param name="instance">Сериализуемый объект.</param>
        /// <param name="context">Изолированный контекст операции сериализации.</param>
        void Serialize(Stream stream, object? instance, SerializationContext? context = null);

        /// <summary>
        /// Асинхронно сериализует объект в поток.
        /// </summary>
        /// <param name="stream">Целевой поток для записи.</param>
        /// <param name="instance">Сериализуемый объект.</param>
        /// <param name="context">Изолированный контекст операции сериализации.</param>
        /// <param name="cancellationToken">Токен отмены операции.</param>
        /// <returns>Задача асинхронной записи.</returns>
        Task SerializeAsync(
            Stream stream,
            object? instance,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Десериализует объект указанного типа из потока.
        /// </summary>
        /// <param name="stream">Исходный поток с данными.</param>
        /// <param name="targetType">Целевой тип объекта.</param>
        /// <param name="context">Изолированный контекст операции десериализации.</param>
        /// <returns>Десериализованный объект или null.</returns>
        object? Deserialize(Stream stream, Type targetType, SerializationContext? context = null);

        /// <summary>
        /// Десериализует объект обобщенного типа из потока.
        /// </summary>
        /// <typeparam name="TResult">Целевой тип объекта.</typeparam>
        /// <param name="stream">Исходный поток с данными.</param>
        /// <param name="context">Изолированный контекст операции десериализации.</param>
        /// <returns>Десериализованный объект или значение по умолчанию.</returns>
        TResult? Deserialize<TResult>(Stream stream, SerializationContext? context = null);

        /// <summary>
        /// Асинхронно десериализует объект обобщенного типа из потока.
        /// </summary>
        /// <typeparam name="TResult">Целевой тип объекта.</typeparam>
        /// <param name="stream">Исходный поток с данными.</param>
        /// <param name="context">Изолированный контекст операции десериализации.</param>
        /// <param name="cancellationToken">Токен отмены операции.</param>
        /// <returns>Задача, возвращающая десериализованный объект.</returns>
        Task<TResult?> DeserializeAsync<TResult>(
            Stream stream,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Обновляет состояние существующего экземпляра объекта данными из потока без его пересоздания.
        /// </summary>
        /// <param name="instance">Существующий экземпляр объекта.</param>
        /// <param name="stream">Исходный поток с данными.</param>
        /// <param name="context">Изолированный контекст операции обновления.</param>
        void Populate(object instance, Stream stream, SerializationContext? context = null);

        /// <summary>
        /// Асинхронно обновляет состояние существующего экземпляра объекта данными из потока.
        /// </summary>
        /// <param name="instance">Существующий экземпляр объекта.</param>
        /// <param name="stream">Исходный поток с данными.</param>
        /// <param name="context">Изолированный контекст операции обновления.</param>
        /// <param name="cancellationToken">Токен отмены операции.</param>
        /// <returns>Задача асинхронного обновления.</returns>
        Task PopulateAsync(
            object instance,
            Stream stream,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default);
        #endregion
    }
    /**@}*/
}
