using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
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
    /**@}*/
}
