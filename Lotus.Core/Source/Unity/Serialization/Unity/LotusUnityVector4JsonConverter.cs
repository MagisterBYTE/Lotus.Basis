#if UNITY_2017_1_OR_NEWER
using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using UnityEngine;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// JSON-конвертер для <see cref="Vector4"/> (поддерживает строку "x;y;z;w" и объект).
    /// </summary>
    public sealed class UnityVector4JsonConverter : JsonConverter<Vector4>
    {
        #region Static Fields
        public static readonly UnityVector4JsonConverter CompactInstance = new(compactStrings: true);
        public static readonly UnityVector4JsonConverter ObjectInstance = new(compactStrings: false);
        #endregion

        #region Fields
        private readonly bool _compactStrings;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует конвертер для указанного режима компактных строк.
        /// </summary>
        /// <param name="compactStrings">True, если используется компактный строковый формат; False, если используется объектный формат.</param>
        public UnityVector4JsonConverter(bool compactStrings = true)
        {
            _compactStrings = compactStrings;
        }
        #endregion

        #region JsonConverter<Vector4> methods
        /// <summary>
        /// Читает токен Vector4 из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <param name="typeToConvert">Тип, который конвертируется.</param>
        /// <param name="options">Опции сериализации.</param>
        /// <returns>Значение Vector4.</returns>
        public override Vector4 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                Span<float> values = stackalloc float[4];
                if (JsonSerializerReaderWriterHelpers.ParseSingles(reader.GetString().AsSpan(), values) < 4)
                {
                    throw new JsonException("Недостаточно компонентов для Vector4 (ожидалось 4).");
                }

                return new Vector4(values[0], values[1], values[2], values[3]);
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                float x = 0f, y = 0f, z = 0f, w = 0f;
                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndObject)
                    {
                        return new Vector4(x, y, z, w);
                    }

                    if (reader.TokenType != JsonTokenType.PropertyName)
                    {
                        throw new JsonException("Ожидалось имя свойства Vector4.");
                    }

                    if (reader.ValueTextEquals("x"u8)) x = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else if (reader.ValueTextEquals("y"u8)) y = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else if (reader.ValueTextEquals("z"u8)) z = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else if (reader.ValueTextEquals("w"u8)) w = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else reader.Skip();
                }

                throw new JsonException("Неожиданный конец JSON при чтении Vector4.");
            }

            throw new JsonException($"Ожидалась строка или объект Vector4, но получен токен {reader.TokenType}.");
        }

        /// <summary>
        /// Записывает токен Vector4 в JSON-писатель.
        /// </summary>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="value">Значение Vector4.</param>
        /// <param name="options">Опции сериализации.</param>
        public override void Write(Utf8JsonWriter writer, Vector4 value, JsonSerializerOptions options)
        {
            if (_compactStrings)
            {
                Span<float> values = stackalloc float[4] { value.x, value.y, value.z, value.w };
                JsonSerializerReaderWriterHelpers.WriteFormattedSingles(writer, values);
            }
            else
            {
                writer.WriteStartObject();
                writer.WriteNumber("x"u8, value.x);
                writer.WriteNumber("y"u8, value.y);
                writer.WriteNumber("z"u8, value.z);
                writer.WriteNumber("w"u8, value.w);
                writer.WriteEndObject();
            }
        }
        #endregion
    }
    /**@}*/
}
#endif
