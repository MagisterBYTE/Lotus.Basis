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
        #region Inner Types
        /// <summary>
        /// Слот для хранения экземпляра кодека.
        /// </summary>
        /// <typeparam name="T">Тип значения.</typeparam>
        private static class CodecSlot<T>
        {
            #region Fields
            public static volatile ILotusBinaryCodec<T>? Instance;
            #endregion
        }
        #endregion

        #region Fields
        /// <summary>
        /// Слот для хранения экземпляра кодека.
        /// </summary>
        private static readonly ConcurrentDictionary<Type, ILotusUntypedBinaryCodec> _untypedCodecs = new();
        #endregion

        #region Methods
        /// <summary>
        /// Регистрирует внешний бинарный кодек для типа <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">Тип значения.</typeparam>
        /// <param name="codec">Экземпляр кодека.</param>
        public static void Register<T>(ILotusBinaryCodec<T> codec)
        {
            ArgumentNullException.ThrowIfNull(codec);

            CodecSlot<T>.Instance = codec;
            _untypedCodecs[typeof(T)] = new BinaryCodecAdapter<T>(codec);
        }

        /// <summary>
        /// Проверяет, зарегистрирован ли кодек для типа <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">Тип значения.</typeparam>
        /// <returns>Статус проверки.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsRegistered<T>() => CodecSlot<T>.Instance != null;

        /// <summary>
        /// Возвращает зарегистрированный кодек для типа <typeparamref name="T"/> или выбросит исключение, если он не найден.
        /// </summary>
        /// <typeparam name="T">Тип значения.</typeparam>
        /// <returns>Экземпляр кодека.</returns>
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
        /// <param name="type">Тип значения.</param>
        /// <param name="codec">Экземпляр кодека.</param>
        /// <returns>Статус проверки.</returns>
        internal static bool TryGetUntypedCodec(Type type, out ILotusUntypedBinaryCodec? codec)
        {
            return _untypedCodecs.TryGetValue(type, out codec);
        }
        #endregion
    }
    /**@}*/
}