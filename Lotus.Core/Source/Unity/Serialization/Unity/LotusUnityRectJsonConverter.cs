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
    /// JSON-конвертер для <see cref="Rect"/> (поддерживает строку "x;y;width;height" и объект).
    /// </summary>
    public sealed class UnityRectJsonConverter : JsonConverter<Rect>
    {
        #region Static Fields
        public static readonly UnityRectJsonConverter CompactInstance = new(compactStrings: true);
        public static readonly UnityRectJsonConverter ObjectInstance = new(compactStrings: false);
        #endregion

        #region Fields
        private readonly bool _compactStrings;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует конвертер для указанного режима компактных строк.
        /// </summary>
        /// <param name="compactStrings">True, если используется компактный строковый формат; False, если используется объектный формат.</param>
        public UnityRectJsonConverter(bool compactStrings = true)
        {
            _compactStrings = compactStrings;
        }
        #endregion

        #region JsonConverter<Rect> methods
        /// <summary>
        /// Читает токен Rect из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <param name="typeToConvert">Тип, который конвертируется.</param>
        /// <param name="options">Опции сериализации.</param>
        /// <returns>Значение Rect.</returns>
        public override Rect Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                Span<float> values = stackalloc float[4];
                if (JsonSerializerReaderWriterHelpers.ParseSingles(reader.GetString().AsSpan(), values) < 4)
                {
                    throw new JsonException("Недостаточно компонентов для Rect (ожидалось 4).");
                }

                return new Rect(values[0], values[1], values[2], values[3]);
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                float x = 0f, y = 0f, width = 0f, height = 0f;
                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndObject)
                    {
                        return new Rect(x, y, width, height);
                    }

                    if (reader.TokenType != JsonTokenType.PropertyName)
                    {
                        throw new JsonException("Ожидалось имя свойства Rect.");
                    }

                    if (reader.ValueTextEquals("x"u8)) x = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else if (reader.ValueTextEquals("y"u8)) y = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else if (reader.ValueTextEquals("width"u8)) width = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else if (reader.ValueTextEquals("height"u8)) height = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else reader.Skip();
                }

                throw new JsonException("Неожиданный конец JSON при чтении Rect.");
            }

            throw new JsonException($"Ожидалась строка или объект Rect, но получен токен {reader.TokenType}.");
        }

        /// <summary>
        /// Записывает токен Rect в JSON-писатель.
        /// </summary>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="value">Значение Rect.</param>
        /// <param name="options">Опции сериализации.</param>
        public override void Write(Utf8JsonWriter writer, Rect value, JsonSerializerOptions options)
        {
            if (_compactStrings)
            {
                Span<float> values = stackalloc float[4] { value.x, value.y, value.width, value.height };
                JsonSerializerReaderWriterHelpers.WriteFormattedSingles(writer, values);
            }
            else
            {
                writer.WriteStartObject();
                writer.WriteNumber("x"u8, value.x);
                writer.WriteNumber("y"u8, value.y);
                writer.WriteNumber("width"u8, value.width);
                writer.WriteNumber("height"u8, value.height);
                writer.WriteEndObject();
            }
        }
        #endregion
    }
    /**@}*/
}
#endif
