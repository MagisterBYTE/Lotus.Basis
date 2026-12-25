using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Lotus.Core
{
    /** \addtogroup CoreTypedef
    *@{*/
    /// <summary>
    /// Базовый класс-реестр для формирования константного типа с поддержкой локализуемого имени и быстрого поиска 
    /// по перечислению.
    /// </summary>
    /// <typeparam name="TSelf">Тип конкретного класса-наследника (CRTP).</typeparam>
    /// <typeparam name="TEnum">Тип перечисления.</typeparam>
    public abstract class TypedefRegistry<TSelf, TEnum> : TypedefObjectName<TEnum>
        where TSelf : TypedefRegistry<TSelf, TEnum>
        where TEnum : struct, Enum
    {
        #region Static fields
        private static readonly Dictionary<TEnum, TSelf> _registry = new Dictionary<TEnum, TSelf>();
        private static readonly List<TSelf> _all = new List<TSelf>();
        private static readonly object _syncRoot = new object();
        private static bool _isInitialized;
        #endregion

        #region Static properties
        /// <summary>
        /// Коллекция всех зарегистрированных константных объектов данного типа.
        /// </summary>
        public static IReadOnlyList<TSelf> All
        {
            get
            {
                EnsureInitialized();
                return _all;
            }
        }
        #endregion

        #region Static methods
        /// <summary>
        /// Гарантирует выполнение статического конструктора наследника для регистрации всех статических полей.
        /// </summary>
        private static void EnsureInitialized()
        {
            if (!_isInitialized)
            {
                RuntimeHelpers.RunClassConstructor(typeof(TSelf).TypeHandle);
                _isInitialized = true;
            }
        }

        /// <summary>
        /// Получение константного объекта по значению перечисления.
        /// </summary>
        /// <param name="type">Значение перечисления.</param>
        /// <returns>Найденный экземпляр константного объекта.</returns>
        /// <exception cref="KeyNotFoundException">Выбрасывается, если для указанного значения перечисления не зарегистрирован объект.</exception>
        public static TSelf FromEnum(TEnum type)
        {
            EnsureInitialized();

            lock (_syncRoot)
            {
                if (_registry.TryGetValue(type, out var instance))
                {
                    return instance;
                }
            }

            throw new KeyNotFoundException($"Константный объект типа '{typeof(TSelf).Name}' для значения '{type}' не зарегистрирован.");
        }

        /// <summary>
        /// Попытка получения константного объекта по значению перечисления.
        /// </summary>
        /// <param name="type">Значение перечисления.</param>
        /// <param name="result">Найденный экземпляр или null.</param>
        /// <returns>True, если объект найден; иначе false.</returns>
        public static bool TryFromEnum(TEnum type, [NotNullWhen(true)] out TSelf? result)
        {
            EnsureInitialized();

            lock (_syncRoot)
            {
                return _registry.TryGetValue(type, out result);
            }
        }

        /// <summary>
        /// Проверка наличия зарегистрированного объекта для указанного значения перечисления.
        /// </summary>
        /// <param name="type">Значение перечисления.</param>
        /// <returns>True, если объект зарегистрирован; иначе false.</returns>
        public static bool Contains(TEnum type)
        {
            EnsureInitialized();

            lock (_syncRoot)
            {
                return _registry.ContainsKey(type);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует и регистрирует объект в реестре.
        /// </summary>
        /// <param name="type">Значение перечисления.</param>
        protected TypedefRegistry(TEnum type)
            : base(type)
        {
            Register((TSelf)this);
        }

        /// <summary>
        /// Конструктор инициализирует и регистрирует объект в реестре с указанным именем по умолчанию.
        /// </summary>
        /// <param name="type">Значение перечисления.</param>
        /// <param name="defaultName">Имя по умолчанию.</param>
        protected TypedefRegistry(TEnum type, string defaultName)
            : base(type, defaultName)
        {
            Register((TSelf)this);
        }

        /// <summary>
        /// Конструктор инициализирует и регистрирует объект в реестре с указанным именем по умолчанию и ключом локализации.
        /// </summary>
        /// <param name="type">Значение перечисления.</param>
        /// <param name="defaultName">Имя по умолчанию.</param>
        /// <param name="nameKey">Ключ локализации.</param>
        protected TypedefRegistry(TEnum type, string defaultName, string nameKey)
            : base(type, defaultName, nameKey)
        {
            Register((TSelf)this);
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Регистрация экземпляра в статическом словаре с защитой от дублирования.
        /// </summary>
        /// <param name="instance">Регистрируемый экземпляр.</param>
        private static void Register(TSelf instance)
        {
            lock (_syncRoot)
            {
                if (_registry.ContainsKey(instance.Type))
                {
                    throw new InvalidOperationException(
                        $"Дублирование регистрации в '{typeof(TSelf).Name}': значение '{instance.Type}' уже зарегистрировано.");
                }

                _registry.Add(instance.Type, instance);
                _all.Add(instance);
            }
        }
        #endregion

        #region Operators
        /// <summary>
        /// Неявное преобразование из перечисления в зарегистрированный константный объект.
        /// </summary>
        /// <param name="type">Значение перечисления.</param>
        public static implicit operator TypedefRegistry<TSelf, TEnum>(TEnum type)
        {
            return FromEnum(type);
        }
        #endregion
    }
    /**@}*/
}
