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
    /// JSON-конвертер для <see cref="Color"/> (поддерживает строку "r;g;b;a" и объект).
    /// </summary>
    public sealed class UnityColorJsonConverter : JsonConverter<Color>
    {
        #region Static Fields
        public static readonly UnityColorJsonConverter CompactInstance = new(compactStrings: true);
        public static readonly UnityColorJsonConverter ObjectInstance = new(compactStrings: false);
        #endregion

        #region Fields
        private readonly bool _compactStrings;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует конвертер для указанного режима компактных строк.
        /// </summary>
        /// <param name="compactStrings">True, если используется компактный строковый формат; False, если используется объектный формат.</param>
        public UnityColorJsonConverter(bool compactStrings = true)
        {
            _compactStrings = compactStrings;
        }
        #endregion

        #region JsonConverter<Color> methods
        /// <summary>
        /// Читает токен Color из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <param name="typeToConvert">Тип, который конвертируется.</param>
        /// <param name="options">Опции сериализации.</param>
        /// <returns>Значение Color.</returns>
        public override Color Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                Span<float> values = stackalloc float[4];
                var count = JsonSerializerReaderWriterHelpers.ParseSingles(reader.GetString().AsSpan(), values);
                if (count < 3)
                {
                    throw new JsonException("Недостаточно компонентов для Color (ожидалось 3 или 4).");
                }

                return new Color(values[0], values[1], values[2], count >= 4 ? values[3] : 1f);
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                float r = 0f, g = 0f, b = 0f, a = 1f;
                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndObject)
                    {
                        return new Color(r, g, b, a);
                    }

                    if (reader.TokenType != JsonTokenType.PropertyName)
                    {
                        throw new JsonException("Ожидалось имя свойства Color.");
                    }

                    if (reader.ValueTextEquals("r"u8)) r = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else if (reader.ValueTextEquals("g"u8)) g = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else if (reader.ValueTextEquals("b"u8)) b = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else if (reader.ValueTextEquals("a"u8)) a = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else reader.Skip();
                }

                throw new JsonException("Неожиданный конец JSON при чтении Color.");
            }

            throw new JsonException($"Ожидалась строка или объект Color, но получен токен {reader.TokenType}.");
        }

        /// <summary>
        /// Записывает токен Color в JSON-писатель.
        /// </summary>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="value">Значение Color.</param>
        /// <param name="options">Опции сериализации.</param>
        public override void Write(Utf8JsonWriter writer, Color value, JsonSerializerOptions options)
        {
            if (_compactStrings)
            {
                Span<float> values = stackalloc float[4] { value.r, value.g, value.b, value.a };
                JsonSerializerReaderWriterHelpers.WriteFormattedSingles(writer, values);
            }
            else
            {
                writer.WriteStartObject();
                writer.WriteNumber("r"u8, value.r);
                writer.WriteNumber("g"u8, value.g);
                writer.WriteNumber("b"u8, value.b);
                writer.WriteNumber("a"u8, value.a);
                writer.WriteEndObject();
            }
        }
        #endregion
    }
    /**@}*/
}
#endif
