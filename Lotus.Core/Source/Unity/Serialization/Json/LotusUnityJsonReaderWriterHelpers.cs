#if UNITY_2017_1_OR_NEWER
using System;
using System.Text.Json;
using UnityEngine;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// Вспомогательные методы чтения базовых типов Unity для <see cref="System.Text.Json"/>.
    /// Поддерживает как компактный строковый формат ("333;333;444"), так и классический объектный формат ({"x":333,"y":333,"z":444}).
    /// </summary>
    internal static class UnityJsonReaderWriterHelpers
    {
        #region Methods
        /// <summary>
        /// Читает токен Vector3 из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <returns>Значение Vector3.</returns>
        public static Vector3 ReadVector3Token(ref Utf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                Span<float> values = stackalloc float[3];
                var count = JsonSerializerReaderWriterHelpers.ParseSingles(reader.GetString().AsSpan(), values);
                if (count < 3)
                {
                    throw new JsonException("Недостаточно компонентов для Vector3 (ожидалось 3).");
                }

                return new Vector3(values[0], values[1], values[2]);
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                float x = 0f, y = 0f, z = 0f;
                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndObject)
                    {
                        return new Vector3(x, y, z);
                    }

                    if (reader.TokenType != JsonTokenType.PropertyName)
                    {
                        throw new JsonException("Ожидалось имя свойства Vector3.");
                    }

                    if (reader.ValueTextEquals("x"u8)) x = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else if (reader.ValueTextEquals("y"u8)) y = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else if (reader.ValueTextEquals("z"u8)) z = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                    else reader.Skip();
                }

                throw new JsonException("Неожиданный конец JSON при чтении Vector3.");
            }

            throw new JsonException($"Ожидалась строка или объект Vector3, но получен токен {reader.TokenType}.");
        }

        /// <summary>
        /// Читает токен Vector3Int из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <returns>Значение Vector3Int.</returns>
        public static Vector3Int ReadVector3IntToken(ref Utf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                Span<int> values = stackalloc int[3];
                var count = JsonSerializerReaderWriterHelpers.ParseInt32s(reader.GetString().AsSpan(), values);
                if (count < 3)
                {
                    throw new JsonException("Недостаточно компонентов для Vector3Int (ожидалось 3).");
                }

                return new Vector3Int(values[0], values[1], values[2]);
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                int x = 0, y = 0, z = 0;
                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndObject)
                    {
                        return new Vector3Int(x, y, z);
                    }

                    if (reader.TokenType != JsonTokenType.PropertyName)
                    {
                        throw new JsonException("Ожидалось имя свойства Vector3Int.");
                    }

                    if (reader.ValueTextEquals("x"u8)) x = JsonSerializerReaderWriterHelpers.ReadInt32Property(ref reader);
                    else if (reader.ValueTextEquals("y"u8)) y = JsonSerializerReaderWriterHelpers.ReadInt32Property(ref reader);
                    else if (reader.ValueTextEquals("z"u8)) z = JsonSerializerReaderWriterHelpers.ReadInt32Property(ref reader);
                    else reader.Skip();
                }

                throw new JsonException("Неожиданный конец JSON при чтении Vector3Int.");
            }

            throw new JsonException($"Ожидалась строка или объект Vector3Int, но получен токен {reader.TokenType}.");
        }
        #endregion
    }
    /**@}*/
}
#endif
