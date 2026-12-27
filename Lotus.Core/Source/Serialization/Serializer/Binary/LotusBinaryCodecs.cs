using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// Внешний типизированный бинарный кодек для типов из самодостаточных модулей
    /// (математических структур, геометрических примитивов и сторонних классов),
    /// которые не зависят от <c>Lotus.Core</c> и не реализуют <see cref="ILotusBinarySerializable"/>.
    /// </summary>
    /// <typeparam name="T">Тип сериализуемого значения или объекта.</typeparam>
    public interface ILotusBinaryCodec<T>
    {
        /// <summary>
        /// Записывает значение <paramref name="value"/> в буфер <paramref name="writer"/>.
        /// </summary>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="value">Сериализуемое значение (передается по ссылке для избежания копирования крупных структур).</param>
        /// <param name="context">Необязательный контекст сериализации.</param>
        void Write(IBufferWriter<byte> writer, in T value, SerializationContext? context = null);

        /// <summary>
        /// Читает значение типа <typeparamref name="T"/> из буфера <paramref name="source"/>,
        /// сдвигая <paramref name="offset"/> на количество прочитанных байт.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущая позиция чтения в буфере.</param>
        /// <param name="context">Необязательный контекст десериализации.</param>
        /// <returns>Десериализованное значение.</returns>
        T Read(ReadOnlySpan<byte> source, ref int offset, SerializationContext? context = null);
    }

    /// <summary>
    /// Внутренний нетипизированный адаптер для полиморфного вызова кодека по <see cref="Type"/>.
    /// </summary>
    internal interface ILotusUntypedBinaryCodec
    {
        void WriteUntyped(IBufferWriter<byte> writer, object value, SerializationContext? context);
        object? ReadUntyped(ReadOnlySpan<byte> source, ref int offset, SerializationContext? context);
    }

    internal sealed class BinaryCodecAdapter<T> : ILotusUntypedBinaryCodec
    {
        private readonly ILotusBinaryCodec<T> _codec;

        public BinaryCodecAdapter(ILotusBinaryCodec<T> codec)
        {
            _codec = codec;
        }

        public void WriteUntyped(IBufferWriter<byte> writer, object value, SerializationContext? context)
        {
            var typed = (T)value;
            _codec.Write(writer, in typed, context);
        }

        public object? ReadUntyped(ReadOnlySpan<byte> source, ref int offset, SerializationContext? context)
        {
            return _codec.Read(source, ref offset, context);
        }
    }

    /// <summary>
    /// Потокобезопасный реестр внешних бинарных кодеков <see cref="ILotusBinaryCodec{T}"/>.
    /// Использует статический кэш обобщений для zero-allocation доступа к кодекам без боксинга структур.
    /// </summary>
    public static class XBinaryCodecRegistry
    {
        private static class CodecSlot<T>
        {
            public static volatile ILotusBinaryCodec<T>? Instance;
        }

        private static readonly ConcurrentDictionary<Type, ILotusUntypedBinaryCodec> _untypedCodecs = new();

        /// <summary>
        /// Регистрирует внешний бинарный кодек для типа <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">Целевой тип.</typeparam>
        /// <param name="codec">Экземпляр кодека.</param>
        public static void Register<T>(ILotusBinaryCodec<T> codec)
        {
            if (codec == null)
            {
                throw new ArgumentNullException(nameof(codec));
            }

            CodecSlot<T>.Instance = codec;
            _untypedCodecs[typeof(T)] = new BinaryCodecAdapter<T>(codec);
        }

        /// <summary>
        /// Проверяет, зарегистрирован ли кодек для типа <typeparamref name="T"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsRegistered<T>() => CodecSlot<T>.Instance != null;

        /// <summary>
        /// Возвращает зарегистрированный кодек для типа <typeparamref name="T"/> или выбросит исключение, если он не найден.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ILotusBinaryCodec<T> GetRequiredCodec<T>()
        {
            var codec = CodecSlot<T>.Instance;
            if (codec == null)
            {
                throw new NotSupportedException(
                    $"Бинарный кодек для типа {typeof(T).FullName} не зарегистрирован. " +
                    $"Вызовите LotusBinaryCodecRegistry.Register(new ...Codec()) при инициализации приложения.");
            }

            return codec;
        }

        /// <summary>
        /// Пытается получить нетипизированный адаптер кодека по <see cref="Type"/>.
        /// </summary>
        internal static bool TryGetUntypedCodec(Type type, out ILotusUntypedBinaryCodec? codec)
        {
            return _untypedCodecs.TryGetValue(type, out codec);
        }
    }

    /// <summary>
    /// Методы расширения для записи и чтения любых зарегистрированных типов через <see cref="XBinaryCodecRegistry"/>.
    /// </summary>
    public static class LotusBinaryCodecExtensions
    {
        /// <summary>
        /// Записывает значение типа <typeparamref name="T"/> с помощью зарегистрированного <see cref="ILotusBinaryCodec{T}"/> (без боксинга).
        /// </summary>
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
