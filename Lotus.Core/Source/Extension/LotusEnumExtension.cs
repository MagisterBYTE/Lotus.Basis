using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Lotus.Core
{
    /** \addtogroup CoreExtension
    *@{*/
    /// <summary>
    /// Статический класс, реализующий методы расширения для перечислений (<see cref="Enum"/>).
    /// Оптимизирован под .NET 10 (zero-allocation битовые операции через <see cref="Unsafe"/> и кэширование рефлексии).
    /// </summary>
    public static class XEnumExtension
    {
        #region Fields
        /// <summary>
        /// Кэш атрибутов перечисления.
        /// </summary>
        private static readonly ConcurrentDictionary<(Type EnumType, object Value, Type AttrType), Attribute?> _attributeCache = new();
        #endregion

        #region Flags (Zero-Allocation)
        /// <summary>
        /// Проверка, что в перечислении установлены все биты указанного флага (аналог <see cref="Enum.HasFlag"/> без boxing).
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="value">Значение перечисления.</param>
        /// <param name="flag">Проверяемый флаг (одиночный или составной).</param>
        /// <returns><see langword="true"/>, если все биты <paramref name="flag"/> установлены в <paramref name="value"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsFlagSet<TEnum>(this TEnum value, TEnum flag)
            where TEnum : struct, Enum
        {
            var rawValue = ToUInt64Unchecked(value);
            var rawFlag = ToUInt64Unchecked(flag);
            return (rawValue & rawFlag) == rawFlag;
        }

        /// <summary>
        /// Проверка, что в перечислении установлен хотя бы один бит из указанного флага.
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="value">Значение перечисления.</param>
        /// <param name="flags">Проверяемая маска флагов.</param>
        /// <returns><see langword="true"/>, если пересечение масок не равно нулю.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasAnyFlag<TEnum>(this TEnum value, TEnum flags)
            where TEnum : struct, Enum
        {
            var rawValue = ToUInt64Unchecked(value);
            var rawFlags = ToUInt64Unchecked(flags);
            return (rawValue & rawFlags) != 0;
        }

        /// <summary>
        /// Установка или сброс указанных флагов в перечислении без аллокаций и приведения типов.
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="value">Исходное значение перечисления.</param>
        /// <param name="flags">Устанавливаемые или сбрасываемые флаги.</param>
        /// <param name="on"><see langword="true"/> для установки флагов, <see langword="false"/> для сброса.</param>
        /// <returns>Обновлённое значение перечисления.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TEnum SetFlags<TEnum>(this TEnum value, TEnum flags, bool on)
            where TEnum : struct, Enum
        {
            var rawValue = ToUInt64Unchecked(value);
            var rawFlags = ToUInt64Unchecked(flags);

            var updated = on
                ? (rawValue | rawFlags)
                : (rawValue & ~rawFlags);

            return FromUInt64Unchecked<TEnum>(updated);
        }

        /// <summary>
        /// Установка указанных флагов в перечислении.
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="value">Исходное значение перечисления.</param>
        /// <param name="flags">Устанавливаемые флаги.</param>
        /// <returns>Обновлённое значение перечисления.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TEnum SetFlags<TEnum>(this TEnum value, TEnum flags)
            where TEnum : struct, Enum
        {
            return value.SetFlags(flags, true);
        }

        /// <summary>
        /// Сброс указанных флагов в перечислении.
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="value">Исходное значение перечисления.</param>
        /// <param name="flags">Сбрасываемые флаги.</param>
        /// <returns>Обновлённое значение перечисления.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TEnum ClearFlags<TEnum>(this TEnum value, TEnum flags)
            where TEnum : struct, Enum
        {
            return value.SetFlags(flags, false);
        }

        /// <summary>
        /// Инвертирование (переключение) указанных флагов в перечислении.
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="value">Исходное значение перечисления.</param>
        /// <param name="flags">Переключаемые флаги.</param>
        /// <returns>Обновлённое значение перечисления.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TEnum ToggleFlags<TEnum>(this TEnum value, TEnum flags)
            where TEnum : struct, Enum
        {
            var rawValue = ToUInt64Unchecked(value);
            var rawFlags = ToUInt64Unchecked(flags);
            return FromUInt64Unchecked<TEnum>(rawValue ^ rawFlags);
        }
        #endregion

        #region Metadata & Attributes
        /// <summary>
        /// Получение кэшированного атрибута члена перечисления.
        /// </summary>
        /// <typeparam name="TAttribute">Тип искомого атрибута.</typeparam>
        /// <param name="enumValue">Экземпляр перечисления.</param>
        /// <returns>Найденный атрибут или <see langword="null"/>, если атрибут отсутствует или значение не является именованным членом.</returns>
        public static TAttribute? GetAttributeOfType<TAttribute>(this Enum enumValue)
            where TAttribute : Attribute
        {
            ArgumentNullException.ThrowIfNull(enumValue);

            var enumType = enumValue.GetType();
            var attrType = typeof(TAttribute);

            var cached = _attributeCache.GetOrAdd((enumType, enumValue, attrType), static key =>
            {
                var name = Enum.GetName(key.EnumType, key.Value);
                if (string.IsNullOrEmpty(name))
                {
                    return null;
                }

                var field = key.EnumType.GetField(name, BindingFlags.Public | BindingFlags.Static);
                return field?.GetCustomAttribute(key.AttrType, inherit: false);
            });

            return (TAttribute?)cached;
        }

        /// <summary>
        /// Получение описания либо имени указанного перечисления.
        /// </summary>
        /// <remarks>
        /// Если атрибут <see cref="DescriptionAttribute"/> отсутствует, возвращается строковое представление значения.
        /// Для составных флагов возвращается результат <see cref="Enum.ToString()"/>.
        /// </remarks>
        /// <param name="enumValue">Экземпляр перечисления.</param>
        /// <returns>Описание либо имя перечисления.</returns>
        public static string GetDescriptionOrName(this Enum enumValue)
        {
            ArgumentNullException.ThrowIfNull(enumValue);

            var description = enumValue.GetAttributeOfType<DescriptionAttribute>()?.Description;
            if (!string.IsNullOrEmpty(description))
            {
                return description;
            }

            return enumValue.ToString() ?? string.Empty;
        }

        /// <summary>
        /// Получение списка описаний элементов перечисления.
        /// </summary>
        /// <remarks>
        /// Если описание элемента отсутствует, используется его имя.
        /// </remarks>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <returns>Список описаний элементов перечисления.</returns>
        public static IReadOnlyList<string> GetDescriptions<TEnum>()
            where TEnum : struct, Enum
        {
            var values = Enum.GetValues<TEnum>();
            var descriptions = new string[values.Length];
            for (var i = 0; i < values.Length; i++)
            {
                descriptions[i] = values[i].GetDescriptionOrName();
            }

            return descriptions;
        }

        /// <summary>
        /// Получение списка описаний элементов перечисления.
        /// </summary>
        /// <remarks>
        /// Если описание элемента отсутствует, используется его имя.
        /// </remarks>
        /// <param name="enumType">Тип перечисления.</param>
        /// <returns>Список описаний элементов перечисления.</returns>
        public static List<string> GetDescriptions(Type enumType)
        {
            ArgumentNullException.ThrowIfNull(enumType);
            if (!enumType.IsEnum)
            {
                throw new ArgumentException("Тип должен быть перечислением.", nameof(enumType));
            }

            var values = Enum.GetValues(enumType);
            var descriptions = new List<string>(values.Length);
            foreach (var value in values)
            {
                descriptions.Add(((Enum)value!).GetDescriptionOrName());
            }

            return descriptions;
        }
        #endregion

        #region Conversion & Validation
        /// <summary>
        /// Преобразование одного типа перечисления к другому по имени члена.
        /// </summary>
        /// <typeparam name="TInEnum">Исходный тип перечисления.</typeparam>
        /// <typeparam name="TOutEnum">Целевой тип перечисления.</typeparam>
        /// <param name="enumValue">Экземпляр перечисления исходного типа.</param>
        /// <param name="ignoreCase">Игнорировать ли регистр символов при сопоставлении имён.</param>
        /// <returns>Экземпляр перечисления целевого типа.</returns>
        /// <exception cref="InvalidOperationException">Выбрасывается, если в <typeparamref name="TOutEnum"/> отсутствует член с таким именем.</exception>
        public static TOutEnum Cast<TInEnum, TOutEnum>(this TInEnum enumValue, bool ignoreCase = false)
            where TInEnum : struct, Enum
            where TOutEnum : struct, Enum
        {
            if (TryCast<TInEnum, TOutEnum>(enumValue, out var result, ignoreCase))
            {
                return result;
            }

            throw new InvalidOperationException(
                $"Невозможно преобразовать значение '{enumValue}' типа '{typeof(TInEnum).Name}' в перечисление '{typeof(TOutEnum).Name}'.");
        }

        /// <summary>
        /// Безопасная попытка преобразования одного типа перечисления к другому по имени члена.
        /// </summary>
        /// <typeparam name="TInEnum">Исходный тип перечисления.</typeparam>
        /// <typeparam name="TOutEnum">Целевой тип перечисления.</typeparam>
        /// <param name="enumValue">Экземпляр перечисления исходного типа.</param>
        /// <param name="result">Преобразованное значение целевого перечисления.</param>
        /// <param name="ignoreCase">Игнорировать ли регистр символов при сопоставлении имён.</param>
        /// <returns><see langword="true"/>, если преобразование выполнено успешно; иначе <see langword="false"/>.</returns>
        public static bool TryCast<TInEnum, TOutEnum>(this TInEnum enumValue, out TOutEnum result, bool ignoreCase = false)
            where TInEnum : struct, Enum
            where TOutEnum : struct, Enum
        {
            var name = Enum.GetName(enumValue);
            if (!string.IsNullOrEmpty(name) && Enum.TryParse(name, ignoreCase, out result))
            {
                return true;
            }

            result = default;
            return false;
        }

        /// <summary>
        /// Преобразование перечисления в 32-битное целое число без boxing.
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="enumValue">Экземпляр перечисления.</param>
        /// <returns>Целое значение (<see cref="int"/>).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int ToInt<TEnum>(this TEnum enumValue)
            where TEnum : struct, Enum
        {
            return Unsafe.SizeOf<TEnum>() switch
            {
                1 => Unsafe.As<TEnum, byte>(ref enumValue),
                2 => Unsafe.As<TEnum, short>(ref enumValue),
                4 => Unsafe.As<TEnum, int>(ref enumValue),
                8 => unchecked((int)Unsafe.As<TEnum, long>(ref enumValue)),
                _ => Convert.ToInt32(enumValue)
            };
        }

        /// <summary>
        /// Преобразование перечисления в 64-битное целое число без boxing.
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="enumValue">Экземпляр перечисления.</param>
        /// <returns>Целое значение (<see cref="long"/>).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long ToLong<TEnum>(this TEnum enumValue)
            where TEnum : struct, Enum
        {
            return Unsafe.SizeOf<TEnum>() switch
            {
                1 => Unsafe.As<TEnum, byte>(ref enumValue),
                2 => Unsafe.As<TEnum, short>(ref enumValue),
                4 => Unsafe.As<TEnum, int>(ref enumValue),
                8 => Unsafe.As<TEnum, long>(ref enumValue),
                _ => Convert.ToInt64(enumValue)
            };
        }

        /// <summary>
        /// Проверка, что значение перечисления определено среди объявленных констант (для одиночных значений).
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="enumValue">Экземпляр перечисления.</param>
        /// <returns><see langword="true"/>, если константа определена в <typeparamref name="TEnum"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsDefined<TEnum>(this TEnum enumValue)
            where TEnum : struct, Enum
        {
            return Enum.IsDefined(enumValue);
        }

        /// <summary>
        /// Попытка преобразования описания или имени в значение перечисления.
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="value">Описание либо имя перечисления.</param>
        /// <param name="result">Найденное значение перечисления.</param>
        /// <returns><see langword="true"/>, если преобразование выполнено успешно.</returns>
        public static bool TryParseDescriptionOrName<TEnum>(string? value, out TEnum result)
            where TEnum : struct, Enum
        {
            result = default;
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            var trimmed = value.Trim();
            foreach (var enumValue in Enum.GetValues<TEnum>())
            {
                if (string.Equals(enumValue.GetDescriptionOrName(), trimmed, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(Enum.GetName(enumValue), trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    result = enumValue;
                    return true;
                }
            }

            return Enum.TryParse(trimmed, ignoreCase: true, out result);
        }

        /// <summary>
        /// Попытка преобразования описания или имени в значение перечисления указанного типа.
        /// </summary>
        /// <param name="enumType">Тип перечисления.</param>
        /// <param name="value">Описание либо имя перечисления.</param>
        /// <param name="result">Найденное значение перечисления.</param>
        /// <returns><see langword="true"/>, если преобразование выполнено успешно.</returns>
        public static bool TryParseDescriptionOrName(Type enumType, string? value, out Enum? result)
        {
            result = null;
            ArgumentNullException.ThrowIfNull(enumType);

            if (!enumType.IsEnum || string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            var trimmed = value.Trim();
            foreach (var rawValue in Enum.GetValues(enumType))
            {
                if (rawValue is not Enum enumValue)
                {
                    continue;
                }

                if (string.Equals(enumValue.GetDescriptionOrName(), trimmed, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(Enum.GetName(enumType, enumValue), trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    result = enumValue;
                    return true;
                }
            }

            if (Enum.TryParse(enumType, trimmed, ignoreCase: true, out var parsed) && parsed is Enum parsedEnum)
            {
                result = parsedEnum;
                return true;
            }

            return false;
        }
        #endregion

        #region Helper methods
        /// <summary>
        /// Преобразование перечисления в 64-битное целое число без boxing.
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="value">Экземпляр перечисления.</param>
        /// <returns>Целое значение (<see cref="ulong"/>).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ulong ToUInt64Unchecked<TEnum>(TEnum value)
            where TEnum : struct, Enum
        {
            return Unsafe.SizeOf<TEnum>() switch
            {
                1 => Unsafe.As<TEnum, byte>(ref value),
                2 => Unsafe.As<TEnum, ushort>(ref value),
                4 => Unsafe.As<TEnum, uint>(ref value),
                8 => Unsafe.As<TEnum, ulong>(ref value),
                _ => throw new NotSupportedException($"Неподдерживаемый размер перечисления: {Unsafe.SizeOf<TEnum>()}")
            };
        }

        /// <summary>
        /// Преобразование 64-битного целого числа в перечисление без boxing.
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="rawValue">64-битное целое число.</param>
        /// <returns>Экземпляр перечисления.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static TEnum FromUInt64Unchecked<TEnum>(ulong rawValue)
            where TEnum : struct, Enum
        {
            switch (Unsafe.SizeOf<TEnum>())
            {
                case 1:
                    var b = (byte)rawValue;
                    return Unsafe.As<byte, TEnum>(ref b);
                case 2:
                    var us = (ushort)rawValue;
                    return Unsafe.As<ushort, TEnum>(ref us);
                case 4:
                    var ui = (uint)rawValue;
                    return Unsafe.As<uint, TEnum>(ref ui);
                case 8:
                    return Unsafe.As<ulong, TEnum>(ref rawValue);
                default:
                    throw new NotSupportedException($"Неподдерживаемый размер перечисления: {Unsafe.SizeOf<TEnum>()}");
            }
        }
        #endregion
    }
    /**@}*/
}