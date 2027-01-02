using System;
using System.Buffers;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// Внешний типизированный бинарный кодек для типов из самодостаточных модулей
    /// (математических структур, геометрических примитивов и сторонних классов),
    /// которые не зависят от <c>Lotus.Core</c> и не реализуют <see cref="ILotusBinarySerializable"/>.
    /// </summary>
    /// <typeparam name="TValue">Тип сериализуемого значения или объекта.</typeparam>
    public interface ILotusBinaryCodec<TValue>
    {
        /// <summary>
        /// Записывает значение <paramref name="value"/> в буфер <paramref name="writer"/>.
        /// </summary>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="value">Сериализуемое значение (передается по ссылке для избежания копирования крупных структур).</param>
        /// <param name="context">Необязательный контекст сериализации.</param>
        void Write(IBufferWriter<byte> writer, in TValue value, SerializationContext? context = null);

        /// <summary>
        /// Читает значение типа <typeparamref name="TValue"/> из буфера <paramref name="source"/>,
        /// сдвигая <paramref name="offset"/> на количество прочитанных байт.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущая позиция чтения в буфере.</param>
        /// <param name="context">Необязательный контекст десериализации.</param>
        /// <returns>Десериализованное значение.</returns>
        TValue Read(ReadOnlySpan<byte> source, ref int offset, SerializationContext? context = null);
    }

    /// <summary>
    /// Внутренний нетипизированный адаптер для полиморфного вызова кодека по <see cref="Type"/>.
    /// </summary>
    internal interface ILotusUntypedBinaryCodec
    {
        /// <summary>
        /// Записывает значение <paramref name="value"/> в буфер <paramref name="writer"/>.
        /// </summary>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="value">Сериализуемое значение.</param>
        /// <param name="context">Необязательный контекст сериализации.</param>
        void WriteUntyped(IBufferWriter<byte> writer, object value, SerializationContext? context);

        /// <summary>
        /// Читает значение из буфера <paramref name="source"/>, сдвигая <paramref name="offset"/> на количество прочитанных байт.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущая позиция чтения в буфере.</param>
        /// <param name="context">Необязательный контекст десериализации.</param>
        /// <returns>Десериализованное значение.</returns>
        object? ReadUntyped(ReadOnlySpan<byte> source, ref int offset, SerializationContext? context);
    }

    /// <summary>
    /// Адаптер для типизированного кодека для полиморфного вызова по <see cref="Type"/>.
    /// </summary>
    /// <typeparam name="T">Тип значения.</typeparam>
    internal sealed class BinaryCodecAdapter<T> : ILotusUntypedBinaryCodec
    {
        #region Fields
        /// <summary>
        /// Типизированный кодек.
        /// </summary>
        private readonly ILotusBinaryCodec<T> _codec;

        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор адаптера.
        /// </summary>
        /// <param name="codec">Типизированный кодек.</param>
        public BinaryCodecAdapter(ILotusBinaryCodec<T> codec)
        {
            _codec = codec;
        }

        #endregion

        #region Methods
        /// <summary>
        /// Записывает значение <paramref name="value"/> в буфер <paramref name="writer"/>.
        /// </summary>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="value">Сериализуемое значение.</param>
        /// <param name="context">Необязательный контекст сериализации.</param>
        public void WriteUntyped(IBufferWriter<byte> writer, object value, SerializationContext? context)
        {
            var typed = (T)value;
            _codec.Write(writer, in typed, context);
        }

        /// <summary>
        /// Читает значение из буфера <paramref name="source"/>, сдвигая <paramref name="offset"/> на количество прочитанных байт.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущая позиция чтения в буфере.</param>
        /// <param name="context">Необязательный контекст десериализации.</param>
        /// <returns>Десериализованное значение.</returns>
        public object? ReadUntyped(ReadOnlySpan<byte> source, ref int offset, SerializationContext? context)
        {
            return _codec.Read(source, ref offset, context);
        }
        #endregion
    }
    /**@}*/
}