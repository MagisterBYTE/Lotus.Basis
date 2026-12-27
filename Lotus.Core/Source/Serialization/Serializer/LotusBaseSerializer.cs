using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// Базовый абстрактный сериализатор данных.
    /// </summary>
    public abstract class BaseSerializer : ILotusSerializer
    {
        #region Fields
        protected string _name;
        #endregion

        #region Properties
        /// <inheritdoc />
        public string Name
        {
            get => _name;
            set => _name = value ?? string.Empty;
        }

        /// <inheritdoc />
        public abstract SerializationFormat Format { get; }
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует базовый сериализатор.
        /// </summary>
        /// <param name="name">Имя сериализатора.</param>
        protected BaseSerializer(string name = "")
        {
            _name = name ?? string.Empty;
        }
        #endregion

        #region ILotusSerializer methods
        /// <inheritdoc />
        public abstract void Serialize(Stream stream, object? instance, SerializationContext? context = null);

        /// <inheritdoc />
        public abstract Task SerializeAsync(
            Stream stream,
            object? instance,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default);

        /// <inheritdoc />
        public abstract object? Deserialize(Stream stream, Type targetType, SerializationContext? context = null);

        /// <inheritdoc />
        public abstract TResult? Deserialize<TResult>(Stream stream, SerializationContext? context = null);

        /// <inheritdoc />
        public abstract Task<TResult?> DeserializeAsync<TResult>(
            Stream stream,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default);

        /// <inheritdoc />
        public abstract void Populate(object instance, Stream stream, SerializationContext? context = null);

        /// <inheritdoc />
        public abstract Task PopulateAsync(
            object instance,
            Stream stream,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default);
        #endregion
    }
    /**@}*/
}
