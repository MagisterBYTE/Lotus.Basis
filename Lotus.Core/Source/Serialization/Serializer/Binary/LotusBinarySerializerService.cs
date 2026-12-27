using System;
using System.Buffers;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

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
    /// Методы расширения для записи и чтения ссылочных объектов с разрешением графа ссылок через <see cref="SerializationContext"/>.
    /// </summary>
    public static class LotusBinaryReferenceExtensions
    {
        /// <summary>
        /// Записывает объект в бинарный буфер с учетом графа ссылок:
        /// если объект уже был записан в текущем <paramref name="context"/>, пишется только 9-байтовая ссылка (тег + ID).
        /// </summary>
        public static void WriteObjectReference<T>(
            this IBufferWriter<byte> writer,
            T? instance,
            SerializationContext? context = null)
            where T : class, ILotusBinarySerializable
        {
            if (writer == null)
            {
                throw new ArgumentNullException(nameof(writer));
            }

            if (instance == null)
            {
                writer.WriteByte((byte)BinaryReferenceTag.Null);
                return;
            }

            if (instance is ILotusSerializableObject serializableObj)
            {
                if (context != null)
                {
                    if (context.TryGetId(serializableObj, out var existingId))
                    {
                        writer.WriteByte((byte)BinaryReferenceTag.Reference);
                        writer.WriteInt64(existingId);
                        return;
                    }

                    context.Register(serializableObj);
                }

                writer.WriteByte((byte)BinaryReferenceTag.InlineObject);
                writer.WriteInt64(serializableObj.SerializationId);
                instance.WriteToBuffer(writer, context);
            }
            else
            {
                writer.WriteByte((byte)BinaryReferenceTag.InlineObject);
                writer.WriteInt64(0L);
                instance.WriteToBuffer(writer, context);
            }
        }

        /// <summary>
        /// Читает объект из бинарного буфера с восстановлением ссылок и обновлением существующих экземпляров из <paramref name="context"/>.
        /// </summary>
        /// <typeparam name="T">Тип объекта.</typeparam>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущее смещение в буфере (увеличивается на число прочитанных байт).</param>
        /// <param name="factory">Фабрика создания нового экземпляра, если объект отсутствует в контексте.</param>
        /// <param name="context">Контекст десериализации с реестром объектов.</param>
        /// <returns>Восстановленный или обновленный экземпляр объекта, либо null.</returns>
        public static T? ReadObjectReference<T>(
            this ReadOnlySpan<byte> source,
            ref int offset,
            Func<T> factory,
            SerializationContext? context = null)
            where T : class, ILotusBinarySerializable
        {
            if (factory == null)
            {
                throw new ArgumentNullException(nameof(factory));
            }

            var tag = (BinaryReferenceTag)source.ReadByte(ref offset);

            switch (tag)
            {
                case BinaryReferenceTag.Null:
                    return null;

                case BinaryReferenceTag.Reference:
                {
                    var refId = source.ReadInt64(ref offset);
                    if (context == null)
                    {
                        throw new InvalidDataException(
                            $"Обнаружена бинарная ссылка на объект с ID={refId}, но SerializationContext не передан.");
                    }

                    if (!context.TryGetObject(refId, out var existingObj))
                    {
                        throw new InvalidDataException(
                            $"Не удалось разрешить бинарную ссылку: объект с ID={refId} не найден в SerializationContext.");
                    }

                    if (existingObj is not T typedExisting)
                    {
                        throw new InvalidCastException(
                            $"Объект с ID={refId} имеет тип {existingObj.GetType().Name}, ожидался {typeof(T).Name}.");
                    }

                    return typedExisting;
                }

                case BinaryReferenceTag.InlineObject:
                {
                    var objId = source.ReadInt64(ref offset);
                    T? instance = null;

                    if (objId != 0 && context != null && context.TryGetObject(objId, out var existingObj))
                    {
                        if (existingObj is not T typedExisting)
                        {
                            throw new InvalidCastException(
                                $"Объект с ID={objId} имеет тип {existingObj.GetType().Name}, ожидался {typeof(T).Name}.");
                        }

                        instance = typedExisting;
                    }

                    if (instance == null)
                    {
                        instance = factory();
                        if (instance is ILotusSerializableObject serializableObj)
                        {
                            if (objId != 0)
                            {
                                serializableObj.SerializationId = objId;
                            }

                            context?.Register(serializableObj);
                        }
                    }

                    var payloadSlice = source.Slice(offset);
                    instance.ReadFromSpan(payloadSlice, out var bytesRead, context);
                    offset += bytesRead;

                    return instance;
                }

                default:
                    throw new InvalidDataException($"Неизвестный тег бинарной ссылки: {(byte)tag}.");
            }
        }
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
            if (initialBufferCapacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(initialBufferCapacity));
            }

            _typeFactory = typeFactory;
            _initialBufferCapacity = initialBufferCapacity;
        }
        #endregion

        #region Direct Buffer API (Zero-Allocation)
        /// <summary>
        /// Сериализует объект, реализующий <see cref="ILotusBinarySerializable"/>, напрямую в <see cref="IBufferWriter{T}"/>.
        /// </summary>
        public void SerializeToBuffer<T>(IBufferWriter<byte> writer, T? value, SerializationContext? context = null)
            where T : class, ILotusBinarySerializable
        {
            if (writer == null)
            {
                throw new ArgumentNullException(nameof(writer));
            }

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
        /// Сериализует любое значение или структуру <typeparamref name="T"/> (включая типы из внешних самодостаточных модулей)
        /// через зарегистрированный в <see cref="XBinaryCodecRegistry"/> кодек без боксинга.
        /// </summary>
        public void SerializeValueToBuffer<T>(IBufferWriter<byte> writer, in T value, SerializationContext? context = null)
        {
            if (writer == null)
            {
                throw new ArgumentNullException(nameof(writer));
            }

            writer.WriteValue(in value, context);
        }

        /// <summary>
        /// Десериализует объект, реализующий <see cref="ILotusBinarySerializable"/>, напрямую из <see cref="ReadOnlySpan{T}"/>.
        /// </summary>
        public T? DeserializeFromSpan<T>(
            ReadOnlySpan<byte> source,
            out int bytesRead,
            Func<T>? factory = null,
            SerializationContext? context = null)
            where T : class, ILotusBinarySerializable
        {
            var ownsContext = context == null;
            var activeContext = context ?? new SerializationContext();

            try
            {
                var resolvedFactory = factory ?? (() => CreateInstance<T>());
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
        /// Десериализует значение или структуру <typeparamref name="T"/> (включая типы из внешних самодостаточных модулей)
        /// через зарегистрированный в <see cref="XBinaryCodecRegistry"/> кодек без боксинга.
        /// </summary>
        public T DeserializeValueFromSpan<T>(
            ReadOnlySpan<byte> source,
            out int bytesRead,
            SerializationContext? context = null)
        {
            var offset = 0;
            var result = source.ReadValue<T>(ref offset, context);
            bytesRead = offset;
            return result;
        }

        /// <summary>
        /// Обновляет существующий экземпляр объекта напрямую из <see cref="ReadOnlySpan{T}"/>.
        /// </summary>
        public void PopulateFromSpan<T>(
            T target,
            ReadOnlySpan<byte> source,
            out int bytesRead,
            SerializationContext? context = null)
            where T : class, ILotusBinarySerializable
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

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
        public override void Serialize(Stream stream, object? value, Type inputType, SerializationContext? context = null)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            var bufferWriter = new ArrayBufferWriter<byte>(_initialBufferCapacity);
            WriteUntypedToBuffer(bufferWriter, value, inputType, context);

            stream.Write(bufferWriter.WrittenSpan);
        }

        /// <inheritdoc />
        public override async Task SerializeAsync(
            Stream stream,
            object? value,
            Type inputType,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            var bufferWriter = new ArrayBufferWriter<byte>(_initialBufferCapacity);
            WriteUntypedToBuffer(bufferWriter, value, inputType, context);

            await stream.WriteAsync(bufferWriter.WrittenMemory, cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public override object? Deserialize(Stream stream, Type returnType, SerializationContext? context = null)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            if (returnType == null)
            {
                throw new ArgumentNullException(nameof(returnType));
            }

            var rentedBuffer = ReadStreamToArrayPool(stream, out var length);
            try
            {
                return ReadUntypedFromSpan(rentedBuffer.AsSpan(0, length), returnType, existingTarget: null, context);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(rentedBuffer);
            }
        }

        /// <inheritdoc />
        public override async Task<object?> DeserializeAsync(
            Stream stream,
            Type returnType,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            if (returnType == null)
            {
                throw new ArgumentNullException(nameof(returnType));
            }

            var (rentedBuffer, length) = await ReadStreamToArrayPoolAsync(stream, cancellationToken).ConfigureAwait(false);
            try
            {
                return ReadUntypedFromSpan(rentedBuffer.AsSpan(0, length), returnType, existingTarget: null, context);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(rentedBuffer);
            }
        }

        /// <inheritdoc />
        public override void Populate(object target, Stream stream, SerializationContext? context = null)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            var rentedBuffer = ReadStreamToArrayPool(stream, out var length);
            try
            {
                ReadUntypedFromSpan(rentedBuffer.AsSpan(0, length), target.GetType(), target, context);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(rentedBuffer);
            }
        }
        #endregion

        #region Private helpers
        private void WriteUntypedToBuffer(
            IBufferWriter<byte> writer,
            object? value,
            Type inputType,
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

            if (inputType != runtimeType &&
                XBinaryCodecRegistry.TryGetUntypedCodec(inputType, out var declaredCodec) &&
                declaredCodec != null)
            {
                declaredCodec.WriteUntyped(writer, value, context);
                return;
            }

            throw new NotSupportedException(
                $"Тип {runtimeType.FullName} не реализует {nameof(ILotusBinarySerializable)} и не имеет зарегистрированного кодека в {nameof(XBinaryCodecRegistry)}.");
        }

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

        private T CreateInstance<T>() where T : class
        {
            return (T)CreateInstance(typeof(T));
        }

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
