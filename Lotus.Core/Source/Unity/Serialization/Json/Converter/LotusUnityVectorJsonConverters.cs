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
    /// JSON-конвертер для <see cref="Vector2"/> (поддерживает строку "x;y" и объект {"x":...,"y":...}).
    /// </summary>
    public sealed class UnityVector2JsonConverter : JsonConverter<Vector2>
    {
        #region Static Fields
        public static readonly UnityVector2JsonConverter CompactInstance = new(compactStrings: true);
        public static readonly UnityVector2JsonConverter ObjectInstance = new(compactStrings: false);
        #endregion

        #region Fields
        private readonly bool _compactStrings;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует конвертер для указанного режима компактных строк.
        /// </summary>
        /// <param name="compactStrings">True, если используется компактный строковый формат; False, если используется объектный формат.</param>
        public UnityVector2JsonConverter(bool compactStrings = true)
        {
            _compactStrings = compactStrings;
        }
        #endregion

        #region JsonConverter<Vector2> methods
        /// <summary>
        /// Читает токен Vector2 из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <param name="typeToConvert">Тип, который конвертируется.</param>
        /// <param name="options">Опции сериализации.</param>
        /// <returns>Значение Vector2.</returns>
        public override Vector2 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                Span<float> values = stackalloc float[2];
                if (JsonSerializerReaderWriterHelpers.ParseSingles(reader.GetString().AsSpan(), values) < 2)
                {
                    throw new JsonException("Недостаточно компонентов для Vector2 (ожидалось 2).");
                }

                return new Vector2(values[0], values[1]);
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                float x = 0f, y = 0f;
                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndObject)
                    {
                        return new Vector2(x, y);
                    }

                    if (reader.TokenType != JsonTokenType.PropertyName)
                    {
                        throw new JsonException("Ожидалось имя свойства Vector2.");
                    }

                    if (reader.ValueTextEquals("x"u8)) x = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else if (reader.ValueTextEquals("y"u8)) y = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else reader.Skip();
                }

                throw new JsonException("Неожиданный конец JSON при чтении Vector2.");
            }

            throw new JsonException($"Ожидалась строка или объект Vector2, но получен токен {reader.TokenType}.");
        }

        /// <summary>
        /// Записывает токен Vector2 в JSON-писатель.
        /// </summary>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="value">Значение Vector2.</param>
        /// <param name="options">Опции сериализации.</param>
        public override void Write(Utf8JsonWriter writer, Vector2 value, JsonSerializerOptions options)
        {
            if (_compactStrings)
            {
                Span<float> values = stackalloc float[2] { value.x, value.y };
                JsonSerializerReaderWriterHelpers.WriteFormattedSingles(writer, values);
            }
            else
            {
                writer.WriteStartObject();
                writer.WriteNumber("x"u8, value.x);
                writer.WriteNumber("y"u8, value.y);
                writer.WriteEndObject();
            }
        }
        #endregion
    }

    /// <summary>
    /// JSON-конвертер для <see cref="Vector3"/> (поддерживает строку "x;y;z" и объект {"x":...,"y":...,"z":...}).
    /// </summary>
    public sealed class UnityVector3JsonConverter : JsonConverter<Vector3>
    {
        #region Static Fields
        public static readonly UnityVector3JsonConverter CompactInstance = new(compactStrings: true);
        public static readonly UnityVector3JsonConverter ObjectInstance = new(compactStrings: false);
        #endregion

        #region Fields
        private readonly bool _compactStrings;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует конвертер для указанного режима компактных строк.
        /// </summary>
        /// <param name="compactStrings">True, если используется компактный строковый формат; False, если используется объектный формат.</param>
        public UnityVector3JsonConverter(bool compactStrings = true)
        {
            _compactStrings = compactStrings;
        }
        #endregion

        #region JsonConverter<Vector3> methods
        /// <summary>
        /// Читает токен Vector3 из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <param name="typeToConvert">Тип, который конвертируется.</param>
        /// <param name="options">Опции сериализации.</param>
        /// <returns>Значение Vector3.</returns>
        public override Vector3 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return UnityJsonReaderWriterHelpers.ReadVector3Token(ref reader);
        }

        /// <summary>
        /// Записывает токен Vector3 в JSON-писатель.
        /// </summary>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="value">Значение Vector3.</param>
        /// <param name="options">Опции сериализации.</param>
        public override void Write(Utf8JsonWriter writer, Vector3 value, JsonSerializerOptions options)
        {
            if (_compactStrings)
            {
                Span<float> values = stackalloc float[3] { value.x, value.y, value.z };
                JsonSerializerReaderWriterHelpers.WriteFormattedSingles(writer, values);
            }
            else
            {
                writer.WriteStartObject();
                writer.WriteNumber("x"u8, value.x);
                writer.WriteNumber("y"u8, value.y);
                writer.WriteNumber("z"u8, value.z);
                writer.WriteEndObject();
            }
        }
        #endregion
    }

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

    /// <summary>
    /// JSON-конвертер для <see cref="Vector2Int"/> (поддерживает строку "x;y" и объект).
    /// </summary>
    public sealed class UnityVector2IntJsonConverter : JsonConverter<Vector2Int>
    {
        #region Static Fields
        public static readonly UnityVector2IntJsonConverter CompactInstance = new(compactStrings: true);
        public static readonly UnityVector2IntJsonConverter ObjectInstance = new(compactStrings: false);
        #endregion

        #region Fields
        private readonly bool _compactStrings;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует конвертер для указанного режима компактных строк.
        /// </summary>
        /// <param name="compactStrings">True, если используется компактный строковый формат; False, если используется объектный формат.</param>
        public UnityVector2IntJsonConverter(bool compactStrings = true)
        {
            _compactStrings = compactStrings;
        }
        #endregion

        #region JsonConverter<Vector2Int> methods
        /// <summary>
        /// Читает токен Vector2Int из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <param name="typeToConvert">Тип, который конвертируется.</param>
        /// <param name="options">Опции сериализации.</param>
        /// <returns>Значение Vector2Int.</returns>
        public override Vector2Int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                Span<int> values = stackalloc int[2];
                if (JsonSerializerReaderWriterHelpers.ParseInt32s(reader.GetString().AsSpan(), values) < 2)
                {
                    throw new JsonException("Недостаточно компонентов для Vector2Int (ожидалось 2).");
                }

                return new Vector2Int(values[0], values[1]);
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                int x = 0, y = 0;
                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndObject)
                    {
                        return new Vector2Int(x, y);
                    }

                    if (reader.TokenType != JsonTokenType.PropertyName)
                    {
                        throw new JsonException("Ожидалось имя свойства Vector2Int.");
                    }

                    if (reader.ValueTextEquals("x"u8)) x = JsonSerializerReaderWriterHelpers.ReadInt32Property(ref reader);
                    else if (reader.ValueTextEquals("y"u8)) y = JsonSerializerReaderWriterHelpers.ReadInt32Property(ref reader);
                    else reader.Skip();
                }

                throw new JsonException("Неожиданный конец JSON при чтении Vector2Int.");
            }

            throw new JsonException($"Ожидалась строка или объект Vector2Int, но получен токен {reader.TokenType}.");
        }

        /// <summary>
        /// Записывает токен Vector2Int в JSON-писатель.
        /// </summary>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="value">Значение Vector2Int.</param>
        /// <param name="options">Опции сериализации.</param>
        public override void Write(Utf8JsonWriter writer, Vector2Int value, JsonSerializerOptions options)
        {
            if (_compactStrings)
            {
                Span<int> values = stackalloc int[2] { value.x, value.y };
                JsonSerializerReaderWriterHelpers.WriteFormattedInt32s(writer, values);
            }
            else
            {
                writer.WriteStartObject();
                writer.WriteNumber("x"u8, value.x);
                writer.WriteNumber("y"u8, value.y);
                writer.WriteEndObject();
            }
        }
        #endregion
    }

    /// <summary>
    /// JSON-конвертер для <see cref="Vector3Int"/> (поддерживает строку "x;y;z" и объект).
    /// </summary>
    public sealed class UnityVector3IntJsonConverter : JsonConverter<Vector3Int>
    {
        #region Static Fields
        public static readonly UnityVector3IntJsonConverter CompactInstance = new(compactStrings: true);
        public static readonly UnityVector3IntJsonConverter ObjectInstance = new(compactStrings: false);
        #endregion

        #region Fields
        private readonly bool _compactStrings;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует конвертер для указанного режима компактных строк.
        /// </summary>
        /// <param name="compactStrings">True, если используется компактный строковый формат; False, если используется объектный формат.</param>
        public UnityVector3IntJsonConverter(bool compactStrings = true)
        {
            _compactStrings = compactStrings;
        }
        #endregion

        #region JsonConverter<Vector3Int> methods
        /// <summary>
        /// Читает токен Vector3Int из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <param name="typeToConvert">Тип, который конвертируется.</param>
        /// <param name="options">Опции сериализации.</param>
        /// <returns>Значение Vector3Int.</returns>
        public override Vector3Int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return UnityJsonReaderWriterHelpers.ReadVector3IntToken(ref reader);
        }

        /// <summary>
        /// Записывает токен Vector3Int в JSON-писатель.
        /// </summary>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="value">Значение Vector3Int.</param>
        /// <param name="options">Опции сериализации.</param>
        public override void Write(Utf8JsonWriter writer, Vector3Int value, JsonSerializerOptions options)
        {
            if (_compactStrings)
            {
                Span<int> values = stackalloc int[3] { value.x, value.y, value.z };
                JsonSerializerReaderWriterHelpers.WriteFormattedInt32s(writer, values);
            }
            else
            {
                writer.WriteStartObject();
                writer.WriteNumber("x"u8, value.x);
                writer.WriteNumber("y"u8, value.y);
                writer.WriteNumber("z"u8, value.z);
                writer.WriteEndObject();
            }
        }
        #endregion
    }

    /// <summary>
    /// JSON-конвертер для <see cref="Quaternion"/> (поддерживает строку "x;y;z;w" и объект).
    /// </summary>
    public sealed class UnityQuaternionJsonConverter : JsonConverter<Quaternion>
    {
        #region Static Fields
        public static readonly UnityQuaternionJsonConverter CompactInstance = new(compactStrings: true);
        public static readonly UnityQuaternionJsonConverter ObjectInstance = new(compactStrings: false);
        #endregion

        #region Fields
        private readonly bool _compactStrings;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует конвертер для указанного режима компактных строк.
        /// </summary>
        /// <param name="compactStrings">True, если используется компактный строковый формат; False, если используется объектный формат.</param>
        public UnityQuaternionJsonConverter(bool compactStrings = true)
        {
            _compactStrings = compactStrings;
        }
        #endregion

        #region JsonConverter<Quaternion> methods
        /// <summary>
        /// Читает токен Quaternion из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <param name="typeToConvert">Тип, который конвертируется.</param>
        /// <param name="options">Опции сериализации.</param>
        /// <returns>Значение Quaternion.</returns>
        public override Quaternion Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                Span<float> values = stackalloc float[4];
                if (JsonSerializerReaderWriterHelpers.ParseSingles(reader.GetString().AsSpan(), values) < 4)
                {
                    throw new JsonException("Недостаточно компонентов для Quaternion (ожидалось 4).");
                }

                return new Quaternion(values[0], values[1], values[2], values[3]);
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                float x = 0f, y = 0f, z = 0f, w = 1f;
                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndObject)
                    {
                        return new Quaternion(x, y, z, w);
                    }

                    if (reader.TokenType != JsonTokenType.PropertyName)
                    {
                        throw new JsonException("Ожидалось имя свойства Quaternion.");
                    }

                    if (reader.ValueTextEquals("x"u8)) x = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else if (reader.ValueTextEquals("y"u8)) y = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else if (reader.ValueTextEquals("z"u8)) z = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else if (reader.ValueTextEquals("w"u8)) w = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else reader.Skip();
                }

                throw new JsonException("Неожиданный конец JSON при чтении Quaternion.");
            }

            throw new JsonException($"Ожидалась строка или объект Quaternion, но получен токен {reader.TokenType}.");
        }

        /// <summary>
        /// Записывает токен Quaternion в JSON-писатель.
        /// </summary>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="value">Значение Quaternion.</param>
        /// <param name="options">Опции сериализации.</param>
        public override void Write(Utf8JsonWriter writer, Quaternion value, JsonSerializerOptions options)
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
