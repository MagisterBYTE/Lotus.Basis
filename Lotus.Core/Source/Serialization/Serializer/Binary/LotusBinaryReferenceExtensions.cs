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
    /// Методы расширения для записи и чтения ссылочных объектов с разрешением графа ссылок через <see cref="SerializationContext"/>.
    /// </summary>
    public static class XBinaryReferenceExtensions
    {
        /// <summary>
        /// Записывает объект в бинарный буфер с учетом графа ссылок:
        /// если объект уже был записан в текущем <paramref name="context"/>, пишется только 9-байтовая ссылка (тег + ID).
        /// </summary>
        /// <typeparam name="TObject">Тип объекта.</typeparam>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="instance">Объект для записи.</param>
        /// <param name="context">Необязательный контекст сериализации.</param>
        public static void WriteObjectReference<TObject>(
            this IBufferWriter<byte> writer,
            TObject? instance,
            SerializationContext? context = null)
            where TObject : class, ILotusBinarySerializable
        {
            ArgumentNullException.ThrowIfNull(writer);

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
        /// <typeparam name="TObject">Тип объекта.</typeparam>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущее смещение в буфере (увеличивается на число прочитанных байт).</param>
        /// <param name="factory">Фабрика создания нового экземпляра, если объект отсутствует в контексте.</param>
        /// <param name="context">Контекст десериализации с реестром объектов.</param>
        /// <returns>Восстановленный или обновленный экземпляр объекта, либо null.</returns>
        public static TObject? ReadObjectReference<TObject>(
            this ReadOnlySpan<byte> source,
            ref int offset,
            Func<TObject> factory,
            SerializationContext? context = null)
            where TObject : class, ILotusBinarySerializable
        {
            ArgumentNullException.ThrowIfNull(factory);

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

                    if (existingObj is not TObject typedExisting)
                    {
                        throw new InvalidCastException(
                            $"Объект с ID={refId} имеет тип {existingObj!.GetType().Name}, ожидался {typeof(TObject).Name}.");
                    }

                    return typedExisting;
                }

                case BinaryReferenceTag.InlineObject:
                {
                    var objId = source.ReadInt64(ref offset);
                    TObject? instance = null;

                    if (objId != 0 && context != null && context.TryGetObject(objId, out var existingObj))
                    {
                        if (existingObj is not TObject typedExisting)
                        {
                            throw new InvalidCastException(
                                $"Объект с ID={objId} имеет тип {existingObj!.GetType().Name}, ожидался {typeof(TObject).Name}.");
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
    /**@}*/
}
