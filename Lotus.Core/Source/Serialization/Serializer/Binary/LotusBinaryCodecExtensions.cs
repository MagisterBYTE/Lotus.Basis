using System;
using System.Buffers;
using System.Runtime.CompilerServices;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// Методы расширения для записи и чтения любых зарегистрированных типов через <see cref="XBinaryCodecRegistry"/>.
    /// </summary>
    public static class XBinaryCodecExtensions
    {
        /// <summary>
        /// Записывает значение типа <typeparamref name="T"/> с помощью зарегистрированного <see cref="ILotusBinaryCodec{T}"/> (без боксинга).
        /// </summary>
        /// <typeparam name="T">Тип значения.</typeparam>
        /// <param name="writer">Писатель.</param>
        /// <param name="value">Значение.</param>
        /// <param name="context">Контекст сериализации.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteValue<T>(
            this IBufferWriter<byte> writer,
            in T value,
            SerializationContext? context = null)
        {
            var codec = XBinaryCodecRegistry.GetRequiredCodec<T>();
            codec.Write(writer, in value, context);
        }

        /// <summary>
        /// Читает значение типа <typeparamref name="T"/> с помощью зарегистрированного <see cref="ILotusBinaryCodec{T}"/> (без боксинга).
        /// </summary>
        /// <typeparam name="T">Тип значения.</typeparam>
        /// <param name="source">Источник.</param>
        /// <param name="offset">Смещение.</param>
        /// <param name="context">Контекст сериализации.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T ReadValue<T>(
            this ReadOnlySpan<byte> source,
            ref int offset,
            SerializationContext? context = null)
        {
            var codec = XBinaryCodecRegistry.GetRequiredCodec<T>();
            return codec.Read(source, ref offset, context);
        }
    }
    /**@}*/
}
