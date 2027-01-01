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
    /// JSON-конвертер для <see cref="Bounds"/> (поддерживает строку "cx;cy;cz;sx;sy;sz" и объект).
    /// </summary>
    public sealed class UnityBoundsJsonConverter : JsonConverter<Bounds>
    {
        #region Static Fields
        public static readonly UnityBoundsJsonConverter CompactInstance = new(compactStrings: true);
        public static readonly UnityBoundsJsonConverter ObjectInstance = new(compactStrings: false);
        #endregion

        #region Fields
        private readonly bool _compactStrings;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует конвертер для указанного режима компактных строк.
        /// </summary>
        /// <param name="compactStrings">True, если используется компактный строковый формат; False, если используется объектный формат.</param>
        public UnityBoundsJsonConverter(bool compactStrings = true)
        {
            _compactStrings = compactStrings;
        }
        #endregion

        #region JsonConverter<Bounds> methods
        /// <summary>
        /// Читает токен Bounds из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <param name="typeToConvert">Тип, который конвертируется.</param>
        /// <param name="options">Опции сериализации.</param>
        /// <returns>Значение Bounds.</returns>
        public override Bounds Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                Span<float> values = stackalloc float[6];
                if (JsonSerializerReaderWriterHelpers.ParseSingles(reader.GetString().AsSpan(), values) < 6)
                {
                    throw new JsonException("Недостаточно компонентов для Bounds (ожидалось 6).");
                }

                return new Bounds(
                    new Vector3(values[0], values[1], values[2]),
                    new Vector3(values[3], values[4], values[5]));
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                var center = Vector3.zero;
                var size = Vector3.zero;
                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndObject)
                    {
                        return new Bounds(center, size);
                    }

                    if (reader.TokenType != JsonTokenType.PropertyName)
                    {
                        throw new JsonException("Ожидалось имя свойства Bounds.");
                    }

                    if (reader.ValueTextEquals("center"u8))
                    {
                        reader.Read();
                        center = UnityJsonReaderWriterHelpers.ReadVector3Token(ref reader);
                    }
                    else if (reader.ValueTextEquals("size"u8))
                    {
                        reader.Read();
                        size = UnityJsonReaderWriterHelpers.ReadVector3Token(ref reader);
                    }
                    else
                    {
                        reader.Skip();
                    }
                }

                throw new JsonException("Неожиданный конец JSON при чтении Bounds.");
            }

            throw new JsonException($"Ожидалась строка или объект Bounds, но получен токен {reader.TokenType}.");
        }

        /// <summary>
        /// Записывает токен Bounds в JSON-писатель.
        /// </summary>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="value">Значение Bounds.</param>
        /// <param name="options">Опции сериализации.</param>
        public override void Write(Utf8JsonWriter writer, Bounds value, JsonSerializerOptions options)
        {
            if (_compactStrings)
            {
                Span<float> values = stackalloc float[6]
                {
                    value.center.x, value.center.y, value.center.z,
                    value.size.x, value.size.y, value.size.z
                };
                JsonSerializerReaderWriterHelpers.WriteFormattedSingles(writer, values);
            }
            else
            {
                writer.WriteStartObject();
                writer.WritePropertyName("center"u8);
                UnityVector3JsonConverter.ObjectInstance.Write(writer, value.center, options);
                writer.WritePropertyName("size"u8);
                UnityVector3JsonConverter.ObjectInstance.Write(writer, value.size, options);
                writer.WriteEndObject();
            }
        }
        #endregion
    }

    /// <summary>
    /// JSON-конвертер для <see cref="BoundsInt"/> (поддерживает строку "px;py;pz;sx;sy;sz" и объект).
    /// </summary>
    public sealed class UnityBoundsIntJsonConverter : JsonConverter<BoundsInt>
    {
        #region Static Fields
        public static readonly UnityBoundsIntJsonConverter CompactInstance = new(compactStrings: true);
        public static readonly UnityBoundsIntJsonConverter ObjectInstance = new(compactStrings: false);
        #endregion

        #region Fields
        private readonly bool _compactStrings;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует конвертер для указанного режима компактных строк.
        /// </summary>
        /// <param name="compactStrings">True, если используется компактный строковый формат; False, если используется объектный формат.</param>
        public UnityBoundsIntJsonConverter(bool compactStrings = true)
        {
            _compactStrings = compactStrings;
        }
        #endregion

        #region JsonConverter<BoundsInt> methods
        /// <summary>
        /// Читает токен BoundsInt из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <param name="typeToConvert">Тип, который конвертируется.</param>
        /// <param name="options">Опции сериализации.</param>
        /// <returns>Значение BoundsInt.</returns>
        public override BoundsInt Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                Span<int> values = stackalloc int[6];
                if (JsonSerializerReaderWriterHelpers.ParseInt32s(reader.GetString().AsSpan(), values) < 6)
                {
                    throw new JsonException("Недостаточно компонентов для BoundsInt (ожидалось 6).");
                }

                return new BoundsInt(
                    new Vector3Int(values[0], values[1], values[2]),
                    new Vector3Int(values[3], values[4], values[5]));
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                var position = Vector3Int.zero;
                var size = Vector3Int.zero;
                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndObject)
                    {
                        return new BoundsInt(position, size);
                    }

                    if (reader.TokenType != JsonTokenType.PropertyName)
                    {
                        throw new JsonException("Ожидалось имя свойства BoundsInt.");
                    }

                    if (reader.ValueTextEquals("position"u8))
                    {
                        reader.Read();
                        position = UnityJsonReaderWriterHelpers.ReadVector3IntToken(ref reader);
                    }
                    else if (reader.ValueTextEquals("size"u8))
                    {
                        reader.Read();
                        size = UnityJsonReaderWriterHelpers.ReadVector3IntToken(ref reader);
                    }
                    else
                    {
                        reader.Skip();
                    }
                }

                throw new JsonException("Неожиданный конец JSON при чтении BoundsInt.");
            }

            throw new JsonException($"Ожидалась строка или объект BoundsInt, но получен токен {reader.TokenType}.");
        }

        /// <summary>
        /// Записывает токен BoundsInt в JSON-писатель.
        /// </summary>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="value">Значение BoundsInt.</param>
        /// <param name="options">Опции сериализации.</param>
        public override void Write(Utf8JsonWriter writer, BoundsInt value, JsonSerializerOptions options)
        {
            if (_compactStrings)
            {
                Span<int> values = stackalloc int[6]
                {
                    value.position.x, value.position.y, value.position.z,
                    value.size.x, value.size.y, value.size.z
                };
                JsonSerializerReaderWriterHelpers.WriteFormattedInt32s(writer, values);
            }
            else
            {
                writer.WriteStartObject();
                writer.WritePropertyName("position"u8);
                UnityVector3IntJsonConverter.ObjectInstance.Write(writer, value.position, options);
                writer.WritePropertyName("size"u8);
                UnityVector3IntJsonConverter.ObjectInstance.Write(writer, value.size, options);
                writer.WriteEndObject();
            }
        }
        #endregion
    }
    /**@}*/
}
#endif
