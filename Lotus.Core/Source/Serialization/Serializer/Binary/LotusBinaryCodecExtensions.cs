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
        /// Записывает значение типа <typeparamref name="TValue"/> с помощью зарегистрированного <see cref="ILotusBinaryCodec{T}"/> (без боксинга).
        /// </summary>
        /// <typeparam name="TValue">Тип значения.</typeparam>
        /// <param name="writer">Писатель.</param>
        /// <param name="value">Значение.</param>
        /// <param name="context">Контекст сериализации.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteValue<TValue>(
            this IBufferWriter<byte> writer,
            in TValue value,
            SerializationContext? context = null)
        {
            var codec = XBinaryCodecRegistry.GetRequiredCodec<TValue>();
            codec.Write(writer, in value, context);
        }

        /// <summary>
        /// Читает значение типа <typeparamref name="TValue"/> с помощью зарегистрированного <see cref="ILotusBinaryCodec{T}"/> (без боксинга).
        /// </summary>
        /// <typeparam name="TValue">Тип значения.</typeparam>
        /// <param name="source">Источник.</param>
        /// <param name="offset">Смещение.</param>
        /// <param name="context">Контекст сериализации.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TValue ReadValue<TValue>(
            this ReadOnlySpan<byte> source,
            ref int offset,
            SerializationContext? context = null)
        {
            var codec = XBinaryCodecRegistry.GetRequiredCodec<TValue>();
            return codec.Read(source, ref offset, context);
        }
    }
    /**@}*/
}
