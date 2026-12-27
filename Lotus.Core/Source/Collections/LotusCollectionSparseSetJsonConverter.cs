using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lotus.Core
{
    /** \addtogroup CoreCollections
    *@{*/
    /// <summary>
    /// JSON-конвертер для коллекции <see cref="SparseSet"/> (сериализуется как массив целых чисел).
    /// </summary>
    public sealed class SparseSetJsonConverter : JsonConverter<SparseSet>
    {
        /// <summary>
        /// Чтение коллекции <see cref="SparseSet"/> из JSON.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <param name="typeToConvert">Тип коллекции.</param>
        /// <param name="options">Опции сериализации.</param>
        /// <returns>Коллекция <see cref="SparseSet"/>.</returns>
        public override SparseSet? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            if (reader.TokenType != JsonTokenType.StartArray)
            {
                throw new JsonException($"Expected StartArray token, got {reader.TokenType}.");
            }

            var set = new SparseSet();

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndArray)
                {
                    return set;
                }

                if (reader.TokenType != JsonTokenType.Number || !reader.TryGetInt32(out var value))
                {
                    throw new JsonException("Expected non-negative integer value in SparseSet array.");
                }

                if (value < 0)
                {
                    throw new JsonException($"SparseSet cannot contain negative value: {value}.");
                }

                set.Add(value);
            }

            throw new JsonException("Unexpected end of JSON while reading SparseSet.");
        }

        /// <summary>
        /// Запись коллекции <see cref="SparseSet"/> в JSON.
        /// </summary>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="value">Коллекция <see cref="SparseSet"/>.</param>
        /// <param name="options">Опции сериализации.</param>
        public override void Write(Utf8JsonWriter writer, SparseSet value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            writer.WriteStartArray();

            var span = value.AsSpan();
            for (var i = 0; i < span.Length; i++)
            {
                writer.WriteNumberValue(span[i]);
            }

            writer.WriteEndArray();
        }
    }

    /// <summary>
    /// JSON-конвертер для коллекции <see cref="SparseSet{TItem}"/> (сериализуется как JSON-объект "ID": TItem).
    /// </summary>
    /// <typeparam name="TItem">Тип элемента коллекции.</typeparam>
    public sealed class SparseSetJsonConverter<TItem> : JsonConverter<SparseSet<TItem>>
    {
        #region Fields
        private readonly JsonConverter<TItem>? _itemConverter;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public SparseSetJsonConverter()
        {
        }
    
        /// <summary>
        /// Конструктор с опциями сериализации.
        /// </summary>
        /// <param name="options">Опции сериализации.</param>
        public SparseSetJsonConverter(JsonSerializerOptions options)
        {
            if (options != null && typeof(TItem) != typeof(object))
            {
                _itemConverter = (JsonConverter<TItem>)options.GetConverter(typeof(TItem));
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Чтение коллекции <see cref="SparseSet{TItem}"/> из JSON.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <param name="typeToConvert">Тип коллекции.</param>
        /// <param name="options">Опции сериализации.</param>
        /// <returns>Коллекция <see cref="SparseSet{TItem}"/>.</returns>
        public override SparseSet<TItem>? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            if (reader.TokenType != JsonTokenType.StartObject)
            {
                throw new JsonException($"Expected StartObject token, got {reader.TokenType}.");
            }

            var set = new SparseSet<TItem>();

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    return set;
                }

                if (reader.TokenType != JsonTokenType.PropertyName)
                {
                    throw new JsonException($"Expected PropertyName token, got {reader.TokenType}.");
                }

                if (!int.TryParse(reader.GetString(), out var sparseIndex) || sparseIndex < 0)
                {
                    throw new JsonException($"Invalid sparse index key: '{reader.GetString()}'. Expected non-negative integer.");
                }

                reader.Read();

                TItem item;
                if (_itemConverter != null)
                {
                    item = _itemConverter.Read(ref reader, typeof(TItem), options)!;
                }
                else
                {
                    item = JsonSerializer.Deserialize<TItem>(ref reader, options)!;
                }

                set.AddOrUpdate(sparseIndex, item);
            }

            throw new JsonException("Unexpected end of JSON while reading SparseSet<TItem>.");
        }

        /// <summary>
        /// Запись коллекции <see cref="SparseSet{TItem}"/> в JSON.
        /// </summary>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="value">Коллекция <see cref="SparseSet{TItem}"/>.</param>
        /// <param name="options">Опции сериализации.</param>
        public override void Write(Utf8JsonWriter writer, SparseSet<TItem> value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            writer.WriteStartObject();

            var itemsSpan = value.AsSpan();
            var idsSpan = value.GetSparseIndexesSpan();

            for (var i = 0; i < itemsSpan.Length; i++)
            {
                writer.WritePropertyName(idsSpan[i].ToString());

                if (_itemConverter != null)
                {
                    _itemConverter.Write(writer, itemsSpan[i], options);
                }
                else
                {
                    JsonSerializer.Serialize(writer, itemsSpan[i], options);
                }
            }

            writer.WriteEndObject();
        }
        #endregion
    }

    /// <summary>
    /// Фабрика JSON-конвертеров для автоматической регистрации <see cref="SparseSet"/> и <see cref="SparseSet{TItem}"/>.
    /// </summary>
    public sealed class SparseSetJsonConverterFactory : JsonConverterFactory
    {
        #region Main methods
        /// <summary>
        /// Проверка возможности конвертации указанного типа.
        /// </summary>
        /// <param name="typeToConvert">Тип для проверки.</param>
        /// <returns>True, если конвертация возможна; False, если невозможна.</returns>
        public override bool CanConvert(Type typeToConvert)
        {
            if (typeToConvert == typeof(SparseSet))
            {
                return true;
            }

            return typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(SparseSet<>);
        }

        /// <summary>
        /// Создание JSON-конвертера для указанного типа.
        /// </summary>
        /// <param name="typeToConvert">Тип для конвертации.</param>
        /// <param name="options">Опции сериализации.</param>
        /// <returns>JSON-конвертер.</returns>
        public override JsonConverter? CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
            if (typeToConvert == typeof(SparseSet))
            {
                return new SparseSetJsonConverter();
            }

            var itemType = typeToConvert.GetGenericArguments()[0];
            var converterType = typeof(SparseSetJsonConverter<>).MakeGenericType(itemType);
            return (JsonConverter?)Activator.CreateInstance(converterType, options);
        }
        #endregion
    }
    /**@}*/
}
