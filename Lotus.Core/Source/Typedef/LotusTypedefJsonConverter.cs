using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lotus.Core
{
    /** \addtogroup CoreTypedef
    *@{*/
    /// <summary>
    /// Фабрика JSON-конвертеров для всех производных классов <see cref="TypedefRegistry{TSelf, TEnum}"/>.
    /// Сериализует константные объекты в строковое имя перечисления и восстанавливает их из реестра при десериализации.
    /// </summary>
    public sealed class TypedefJsonConverterFactory : JsonConverterFactory
    {
        #region Main methods
        /// <summary>
        /// Определяет, может ли фабрика создать конвертер для указанного типа.
        /// </summary>
        /// <param name="typeToConvert">Проверяемый тип.</param>
        /// <returns>True, если тип наследуется от <see cref="TypedefRegistry{TSelf, TEnum}"/>; иначе false.</returns>
        public override bool CanConvert(Type typeToConvert)
        {
            return TryGetTypedefTypes(typeToConvert, out _, out _);
        }

        /// <summary>
        /// Создает экземпляр типизированного конвертера для указанного производного класса.
        /// </summary>
        /// <param name="typeToConvert">Целевой тип.</param>
        /// <param name="options">Параметры сериализации.</param>
        /// <returns>Экземпляр <see cref="JsonConverter"/>.</returns>
        public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
            if (!TryGetTypedefTypes(typeToConvert, out var selfType, out var enumType))
            {
                throw new NotSupportedException($"Тип '{typeToConvert.Name}' не наследуется от TypedefRegistry<TSelf, TEnum>.");
            }

            var converterType = typeof(TypedefJsonConverter<,>).MakeGenericType(selfType, enumType);
            return (JsonConverter)Activator.CreateInstance(converterType)!;
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Поиск базового открытого типа <see cref="TypedefRegistry{TSelf, TEnum}"/> в иерархии наследования.
        /// </summary>
        /// <param name="type">Тип для проверки.</param>
        /// <param name="selfType">Базовый открытый тип <see cref="TypedefRegistry{TSelf, TEnum}"/>.</param>
        /// <param name="enumType">Тип базового перечисления.</param>
        /// <returns>True, если тип наследуется от <see cref="TypedefRegistry{TSelf, TEnum}"/>; иначе false.</returns>
        private static bool TryGetTypedefTypes(Type type, out Type selfType, out Type enumType)
        {
            var current = type;
            while (current != null && current != typeof(object))
            {
                if (current.IsGenericType && current.GetGenericTypeDefinition() == typeof(TypedefRegistry<,>))
                {
                    var args = current.GetGenericArguments();
                    selfType = args[0];
                    enumType = args[1];
                    return type == selfType;
                }

                current = current.BaseType;
            }

            selfType = null!;
            enumType = null!;
            return false;
        }
        #endregion
    }

    /// <summary>
    /// Типизированный JSON-конвертер для конкретного наследника <see cref="TypedefRegistry{TSelf, TEnum}"/>.
    /// </summary>
    /// <typeparam name="TSelf">Тип производного константного класса.</typeparam>
    /// <typeparam name="TEnum">Тип базового перечисления.</typeparam>
    public sealed class TypedefJsonConverter<TSelf, TEnum> : JsonConverter<TSelf>
        where TSelf : TypedefRegistry<TSelf, TEnum>
        where TEnum : struct, Enum
    {
        #region Main methods
        /// <summary>
        /// Десериализация константного объекта из строкового имени значения перечисления.
        /// </summary>
        /// <param name="reader">Читатель JSON.</param>
        /// <param name="typeToConvert">Целевой тип.</param>
        /// <param name="options">Параметры сериализации.</param>
        /// <returns>Экземпляр константного объекта из реестра.</returns>
        public override TSelf? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException(
                    $"Ожидалось строковое имя перечисления '{typeof(TEnum).Name}' для типа '{typeof(TSelf).Name}', получен токен '{reader.TokenType}'.");
            }

            var enumName = reader.GetString();
            if (string.IsNullOrWhiteSpace(enumName))
            {
                throw new JsonException($"Пустое строковое значение при десериализации '{typeof(TSelf).Name}'.");
            }

            if (!Enum.TryParse<TEnum>(enumName, ignoreCase: true, out var enumValue))
            {
                throw new JsonException($"Неизвестное значение '{enumName}' для перечисления '{typeof(TEnum).Name}'.");
            }

            if (!TypedefRegistry<TSelf, TEnum>.TryFromEnum(enumValue, out var result))
            {
                throw new JsonException(
                    $"Константный объект '{typeof(TSelf).Name}' для значения '{enumValue}' не зарегистрирован в реестре.");
            }

            return result;
        }

        /// <summary>
        /// Сериализация константного объекта в строковое имя значения перечисления.
        /// </summary>
        /// <param name="writer">Писатель JSON.</param>
        /// <param name="value">Сериализуемый константный объект.</param>
        /// <param name="options">Параметры сериализации.</param>
        public override void Write(Utf8JsonWriter writer, TSelf value, JsonSerializerOptions options)
        {
            if (value is null)
            {
                writer.WriteNullValue();
                return;
            }

            var enumName = Enum.GetName(typeof(TEnum), value.Type);
            if (string.IsNullOrEmpty(enumName))
            {
                throw new JsonException($"Значение '{value.Type}' не имеет строкового имени в перечислении '{typeof(TEnum).Name}'.");
            }

            writer.WriteStringValue(enumName);
        }

        /// <summary>
        /// Поддержка использования константного объекта в качестве ключа словаря (Dictionary&lt;TSelf, TValue&gt;).
        /// </summary>
        /// <param name="reader">Читатель JSON.</param>
        /// <param name="typeToConvert">Целевой тип.</param>
        /// <param name="options">Параметры сериализации.</param>
        /// <returns>Экземпляр константного объекта из реестра.</returns>
        public override TSelf ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var enumName = reader.GetString();
            if (string.IsNullOrWhiteSpace(enumName) || !Enum.TryParse<TEnum>(enumName, ignoreCase: true, out var enumValue))
            {
                throw new JsonException($"Некорректный ключ словаря '{enumName}' для '{typeof(TSelf).Name}'.");
            }

            return TypedefRegistry<TSelf, TEnum>.FromEnum(enumValue);
        }

        /// <summary>
        /// Запись строкового имени перечисления при использовании объекта в качестве ключа словаря.
        /// </summary>
        /// <param name="writer">Писатель JSON.</param>
        /// <param name="value">Сериализуемый константный объект.</param>
        /// <param name="options">Параметры сериализации.</param>
        public override void WriteAsPropertyName(Utf8JsonWriter writer, TSelf value, JsonSerializerOptions options)
        {
            if (value is null)
            {
                throw new JsonException($"Ключ словаря типа '{typeof(TSelf).Name}' не может быть null.");
            }

            var enumName = Enum.GetName(typeof(TEnum), value.Type) ?? value.Type.ToString();
            writer.WritePropertyName(enumName);
        }
        #endregion
    }
    /**@}*/
}
