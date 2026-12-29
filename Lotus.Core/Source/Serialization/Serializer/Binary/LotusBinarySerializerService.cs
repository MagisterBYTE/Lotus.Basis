using System;
using System.Buffers;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using Lotus.Core;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// Однобайтовый заголовок ссылочного объекта в бинарном потоке.
    /// </summary>
    public enum BinaryReferenceTag : byte
    {
        /// <summary>
        /// Объект равен null (0 байт данных).
        /// </summary>
        Null = 0,

        /// <summary>
        /// Ссылка на уже сериализованный ранее или предзарегистрированный объект (8 байт SerializationId).
        /// </summary>
        Reference = 1,

        /// <summary>
        /// Полное тело объекта, встречающегося впервые (8 байт SerializationId + данные объекта).
        /// </summary>
        InlineObject = 2
    }

    /// <summary>
    /// Потокобезопасный высокопроизводительный сервис бинарной сериализации на базе <see cref="IBufferWriter{T}"/> и <see cref="ReadOnlySpan{T}"/>.
    /// </summary>
    /// <remarks>
    /// Поддерживает как объекты, реализующие <see cref="ILotusBinarySerializable"/>,
    /// так и любые внешние структуры/классы (из самодостаточных модулей), зарегистрированные в <see cref="XBinaryCodecRegistry"/>.
    /// </remarks>
    public class BinarySerializerService : BaseSerializer
    {
        #region Fields
        private readonly Func<Type, object>? _typeFactory;
        private readonly int _initialBufferCapacity;
        #endregion

        #region Properties
        /// <inheritdoc />
        public override SerializationFormat Format => SerializationFormat.Binary;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует сервис бинарной сериализации.
        /// </summary>
        /// <param name="typeFactory">
        /// Необязательная AOT-совместимая фабрика создания экземпляров по <see cref="Type"/>.
        /// Если не задана, используется <see cref="Activator.CreateInstance(Type)"/>.
        /// </param>
        /// <param name="initialBufferCapacity">Начальная емкость буфера сериализации в байтах.</param>
        /// <param name="name">Имя сериализатора.</param>
        public BinarySerializerService(
            Func<Type, object>? typeFactory = null,
            int initialBufferCapacity = 4096,
            string name = "BinarySerializer")
            : base(name)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(initialBufferCapacity);

            _typeFactory = typeFactory;
            _initialBufferCapacity = initialBufferCapacity;
        }
        #endregion

        #region Direct Buffer API (Zero-Allocation)
        /// <summary>
        /// Сериализует объект, реализующий <see cref="ILotusBinarySerializable"/>, напрямую в <see cref="IBufferWriter{T}"/>.
        /// </summary>
        /// <typeparam name="TValue">Тип значения.</typeparam>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="value">Значение для сериализации.</param>
        /// <param name="context">Изолированный контекст одной операции сериализации.</param>
        public void SerializeToBuffer<TValue>(IBufferWriter<byte> writer, TValue? value, SerializationContext? context = null)
            where TValue : class, ILotusBinarySerializable
        {
            ArgumentNullException.ThrowIfNull(writer);

            var ownsContext = context == null;
            var activeContext = context ?? new SerializationContext();

            try
            {
                if (value != null)
                {
                    activeContext.NotifyBeforeSave(value);
                }

                writer.WriteObjectReference(value, activeContext);

                if (value != null)
                {
                    activeContext.NotifyAfterSave(value);
                }
            }
            finally
            {
                if (ownsContext)
                {
                    activeContext.Dispose();
                }
            }
        }

        /// <summary>
        /// Сериализует любое значение или структуру <typeparamref name="TValue"/> (включая типы из внешних самодостаточных модулей)
        /// через зарегистрированный в <see cref="XBinaryCodecRegistry"/> кодек без боксинга.
        /// </summary>
        /// <typeparam name="TValue">Тип значения.</typeparam>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="value">Значение для сериализации.</param>
        /// <param name="context">Изолированный контекст одной операции сериализации.</param>
        public void SerializeValueToBuffer<TValue>(IBufferWriter<byte> writer, in TValue value, SerializationContext? context = null)
        {
            ArgumentNullException.ThrowIfNull(writer);

            writer.WriteValue(in value, context);
        }

        /// <summary>
        /// Десериализует объект, реализующий <see cref="ILotusBinarySerializable"/>, напрямую из <see cref="ReadOnlySpan{T}"/>.
        /// </summary>
        /// <typeparam name="TObject">Тип объекта.</typeparam>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="bytesRead">Количество байтов, фактически прочитанных из <paramref name="source"/>.</param>
        /// <param name="factory">Фабрика создания нового экземпляра, если объект отсутствует в контексте.</param>
        /// <param name="context">Контекст десериализации с реестром объектов.</param>
        /// <returns>Восстановленный или обновленный экземпляр объекта, либо null.</returns>
        public TObject? DeserializeFromSpan<TObject>(
            ReadOnlySpan<byte> source,
            out int bytesRead,
            Func<TObject>? factory,
            SerializationContext? context = null)
            where TObject : class, ILotusBinarySerializable
        {
            var ownsContext = context == null;
            var activeContext = context ?? new SerializationContext();

            try
            {
                var resolvedFactory = factory ?? (() => CreateInstance<TObject>());
                var offset = 0;
                var result = source.ReadObjectReference(ref offset, resolvedFactory, activeContext);
                bytesRead = offset;

                if (result != null)
                {
                    activeContext.NotifyAfterLoad(result);
                }

                return result;
            }
            finally
            {
                if (ownsContext)
                {
                    activeContext.Dispose();
                }
            }
        }

        /// <summary>
        /// Десериализует значение или структуру <typeparamref name="TValue"/> (включая типы из внешних самодостаточных модулей)
        /// через зарегистрированный в <see cref="XBinaryCodecRegistry"/> кодек без боксинга.
        /// </summary>
        /// <typeparam name="TValue">Тип значения.</typeparam>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="bytesRead">Количество байтов, фактически прочитанных из <paramref name="source"/>.</param>
        /// <param name="context">Контекст десериализации с реестром объектов.</param>
        /// <returns>Восстановленное значение.</returns>
        public TValue DeserializeValueFromSpan<TValue>(
            ReadOnlySpan<byte> source,
            out int bytesRead,
            SerializationContext? context = null)
        {
            var offset = 0;
            var result = source.ReadValue<TValue>(ref offset, context);
            bytesRead = offset;
            return result;
        }

        /// <summary>
        /// Обновляет существующий экземпляр объекта напрямую из <see cref="ReadOnlySpan{T}"/>.
        /// </summary>
        /// <typeparam name="TObject">Тип объекта.</typeparam>
        /// <param name="target">Целевой объект.</param>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="bytesRead">Количество байтов, фактически прочитанных из <paramref name="source"/>.</param>
        /// <param name="context">Контекст десериализации с реестром объектов.</param>
        public void PopulateFromSpan<TObject>(
            TObject target,
            ReadOnlySpan<byte> source,
            out int bytesRead,
            SerializationContext? context = null)
            where TObject : class, ILotusBinarySerializable
        {
            ArgumentNullException.ThrowIfNull(target);

            var ownsContext = context == null;
            var activeContext = context ?? new SerializationContext();

            try
            {
                if (target is ILotusSerializableObject serializableTarget)
                {
                    activeContext.Register(serializableTarget);
                }

                activeContext.NotifyBeforeLoad(target);

                var offset = 0;
                var restored = source.ReadObjectReference(ref offset, () => target, activeContext);
                bytesRead = offset;

                if (restored != null && !ReferenceEquals(restored, target))
                {
                    throw new InvalidDataException("Идентификатор объекта в бинарном пакете не совпадает с целевым экземпляром.");
                }

                activeContext.NotifyAfterLoad(target);
            }
            finally
            {
                if (ownsContext)
                {
                    activeContext.Dispose();
                }
            }
        }
        #endregion

        #region BaseSerializer implementation
        /// <inheritdoc />
        public override void Serialize(Stream stream, object? instance, SerializationContext? context = null)
        {
            ArgumentNullException.ThrowIfNull(stream);

            var bufferWriter = new ArrayBufferWriter<byte>(_initialBufferCapacity);
            WriteUntypedToBuffer(bufferWriter, instance, context);

            stream.Write(bufferWriter.WrittenSpan);
        }

        /// <inheritdoc />
        public override async Task SerializeAsync(
            Stream stream,
            object? instance,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(stream);

            var bufferWriter = new ArrayBufferWriter<byte>(_initialBufferCapacity);
            WriteUntypedToBuffer(bufferWriter, instance, context);

            await stream.WriteAsync(bufferWriter.WrittenMemory, cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public override object? Deserialize(Stream stream, Type targetType, SerializationContext? context = null)
        {
            ArgumentNullException.ThrowIfNull(stream);
            ArgumentNullException.ThrowIfNull(targetType);

            var rentedBuffer = ReadStreamToArrayPool(stream, out var length);
            try
            {
                return ReadUntypedFromSpan(rentedBuffer.AsSpan(0, length), targetType, existingTarget: null, context);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(rentedBuffer);
            }
        }

        /// <inheritdoc />
        public override TResult? Deserialize<TResult>(Stream stream, SerializationContext? context = null)
            where TResult : default
        {
            var result = Deserialize(stream, typeof(TResult), context);
            return result is null ? default : (TResult)result;
        }

        /// <inheritdoc />
        public override async Task<TResult?> DeserializeAsync<TResult>(
            Stream stream,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default)
            where TResult : default
        {
            ArgumentNullException.ThrowIfNull(stream);

            var (rentedBuffer, length) = await ReadStreamToArrayPoolAsync(stream, cancellationToken).ConfigureAwait(false);
            try
            {
                var result = ReadUntypedFromSpan(rentedBuffer.AsSpan(0, length), typeof(TResult), existingTarget: null, context);
                return result is null ? default : (TResult)result;
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(rentedBuffer);
            }
        }

        /// <inheritdoc />
        public override void Populate(object instance, Stream stream, SerializationContext? context = null)
        {
            ArgumentNullException.ThrowIfNull(instance);
            ArgumentNullException.ThrowIfNull(stream);

            var rentedBuffer = ReadStreamToArrayPool(stream, out var length);
            try
            {
                ReadUntypedFromSpan(rentedBuffer.AsSpan(0, length), instance.GetType(), instance, context);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(rentedBuffer);
            }
        }

        /// <inheritdoc />
        public override async Task PopulateAsync(
            object instance,
            Stream stream,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(instance);
            ArgumentNullException.ThrowIfNull(stream);

            var (rentedBuffer, length) = await ReadStreamToArrayPoolAsync(stream, cancellationToken).ConfigureAwait(false);
            try
            {
                ReadUntypedFromSpan(rentedBuffer.AsSpan(0, length), instance.GetType(), instance, context);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(rentedBuffer);
            }
        }
        #endregion

        #region Private helpers
        /// <summary>
        /// Записывает любое значение или структуру <paramref name="value"/> (включая типы из внешних самодостаточных модулей)
        /// через зарегистрированный в <see cref="XBinaryCodecRegistry"/> кодек без боксинга.
        /// </summary>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="value">Значение для сериализации.</param>
        /// <param name="context">Изолированный контекст одной операции сериализации.</param>
        private void WriteUntypedToBuffer(
            IBufferWriter<byte> writer,
            object? value,
            SerializationContext? context)
        {
            if (value == null)
            {
                writer.WriteByte((byte)BinaryReferenceTag.Null);
                return;
            }

            if (value is ILotusBinarySerializable binarySerializable)
            {
                var ownsContext = context == null;
                var activeContext = context ?? new SerializationContext();

                try
                {
                    activeContext.NotifyBeforeSave(binarySerializable);
                    writer.WriteObjectReference(binarySerializable, activeContext);
                    activeContext.NotifyAfterSave(binarySerializable);
                }
                finally
                {
                    if (ownsContext)
                    {
                        activeContext.Dispose();
                    }
                }

                return;
            }

            var runtimeType = value.GetType();
            if (XBinaryCodecRegistry.TryGetUntypedCodec(runtimeType, out var codec) && codec != null)
            {
                codec.WriteUntyped(writer, value, context);
                return;
            }

            throw new NotSupportedException(
                $"Тип {runtimeType.FullName} не реализует {nameof(ILotusBinarySerializable)} и не имеет зарегистрированного кодека в {nameof(XBinaryCodecRegistry)}.");
        }

        /// <summary>
        /// Десериализует любое значение или структуру <paramref name="returnType"/> (включая типы из внешних самодостаточных модулей)
        /// через зарегистрированный в <see cref="XBinaryCodecRegistry"/> кодек без боксинга.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="returnType">Тип значения.</param>
        /// <param name="existingTarget">Существующий экземпляр объекта, если он уже был десериализован.</param>
        /// <param name="context">Контекст десериализации с реестром объектов.</param>
        private object? ReadUntypedFromSpan(
            ReadOnlySpan<byte> source,
            Type returnType,
            object? existingTarget,
            SerializationContext? context)
        {
            if (typeof(ILotusBinarySerializable).IsAssignableFrom(returnType))
            {
                var ownsContext = context == null;
                var activeContext = context ?? new SerializationContext();

                try
                {
                    if (existingTarget is ILotusSerializableObject serializableTarget)
                    {
                        activeContext.Register(serializableTarget);
                    }

                    if (existingTarget != null)
                    {
                        activeContext.NotifyBeforeLoad(existingTarget);
                    }

                    var offset = 0;
                    Func<ILotusBinarySerializable> factory = existingTarget != null
                        ? () => (ILotusBinarySerializable)existingTarget
                        : () => (ILotusBinarySerializable)CreateInstance(returnType);

                    var result = source.ReadObjectReference(ref offset, factory, activeContext);

                    if (result != null)
                    {
                        activeContext.NotifyAfterLoad(result);
                    }

                    return result;
                }
                finally
                {
                    if (ownsContext)
                    {
                        activeContext.Dispose();
                    }
                }
            }

            if (existingTarget == null &&
                XBinaryCodecRegistry.TryGetUntypedCodec(returnType, out var codec) &&
                codec != null)
            {
                var offset = 0;
                return codec.ReadUntyped(source, ref offset, context);
            }

            throw new NotSupportedException(
                $"Тип {returnType.FullName} не реализует {nameof(ILotusBinarySerializable)} и не имеет зарегистрированного кодека в {nameof(XBinaryCodecRegistry)}.");
        }

        /// <summary>
        /// Создает экземпляр типа <typeparamref name="T"/> с помощью фабрики или <see cref="Activator.CreateInstance(Type)"/>.
        /// </summary>
        /// <typeparam name="T">Тип экземпляра.</typeparam>
        /// <returns>Созданный экземпляр.</returns>
        private T CreateInstance<T>() where T : class
        {
            return (T)CreateInstance(typeof(T));
        }

        /// <summary>
        /// Создает экземпляр типа <paramref name="type"/> с помощью фабрики или <see cref="Activator.CreateInstance(Type)"/>.
        /// </summary>
        /// <param name="type">Тип экземпляра.</param>
        /// <returns>Созданный экземпляр.</returns>
        private object CreateInstance(Type type)
        {
            if (_typeFactory != null)
            {
                return _typeFactory(type);
            }

            var instance = Activator.CreateInstance(type);
            if (instance == null)
            {
                throw new InvalidOperationException($"Не удалось создать экземпляр типа {type.FullName}.");
            }

            return instance;
        }

        /// <summary>
        /// Читает поток в массив байтов с использованием пула памяти.
        /// </summary>
        /// <param name="stream">Поток для чтения.</param>
        /// <param name="totalBytesRead">Количество байтов, фактически прочитанных из <paramref name="stream"/>.</param>
        /// <returns>Массив байтов.</returns>
        private static byte[] ReadStreamToArrayPool(Stream stream, out int totalBytesRead)
        {
            var initialCapacity = stream.CanSeek ? (int)Math.Max(256, stream.Length - stream.Position) : 4096;
            var buffer = ArrayPool<byte>.Shared.Rent(initialCapacity);
            totalBytesRead = 0;

            try
            {
                while (true)
                {
                    if (totalBytesRead == buffer.Length)
                    {
                        var largerBuffer = ArrayPool<byte>.Shared.Rent(buffer.Length * 2);
                        Buffer.BlockCopy(buffer, 0, largerBuffer, 0, totalBytesRead);
                        ArrayPool<byte>.Shared.Return(buffer);
                        buffer = largerBuffer;
                    }

                    var read = stream.Read(buffer, totalBytesRead, buffer.Length - totalBytesRead);
                    if (read == 0)
                    {
                        break;
                    }

                    totalBytesRead += read;
                }

                return buffer;
            }
            catch
            {
                ArrayPool<byte>.Shared.Return(buffer);
                throw;
            }
        }

        /// <summary>
        /// Читает поток в массив байтов с использованием пула памяти.
        /// </summary>
        /// <param name="stream">Поток для чтения.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>Массив байтов и количество байтов, фактически прочитанных из <paramref name="stream"/>.</returns>
        private static async Task<(byte[] Buffer, int Length)> ReadStreamToArrayPoolAsync(
            Stream stream,
            CancellationToken cancellationToken)
        {
            var initialCapacity = stream.CanSeek ? (int)Math.Max(256, stream.Length - stream.Position) : 4096;
            var buffer = ArrayPool<byte>.Shared.Rent(initialCapacity);
            var totalBytesRead = 0;

            try
            {
                while (true)
                {
                    if (totalBytesRead == buffer.Length)
                    {
                        var largerBuffer = ArrayPool<byte>.Shared.Rent(buffer.Length * 2);
                        Buffer.BlockCopy(buffer, 0, largerBuffer, 0, totalBytesRead);
                        ArrayPool<byte>.Shared.Return(buffer);
                        buffer = largerBuffer;
                    }

                    var read = await stream.ReadAsync(
                        buffer.AsMemory(totalBytesRead, buffer.Length - totalBytesRead),
                        cancellationToken).ConfigureAwait(false);

                    if (read == 0)
                    {
                        break;
                    }

                    totalBytesRead += read;
                }

                return (buffer, totalBytesRead);
            }
            catch
            {
                ArrayPool<byte>.Shared.Return(buffer);
                throw;
            }
        }
        #endregion
    }
    /**@}*/
}
