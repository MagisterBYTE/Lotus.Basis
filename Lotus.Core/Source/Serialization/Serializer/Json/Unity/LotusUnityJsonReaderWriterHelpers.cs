#if UNITY_2017_1_OR_NEWER
using System;
using System.Globalization;
using System.Text.Json;
using UnityEngine;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// Вспомогательные методы чтения и записи базовых типов Unity для <see cref="System.Text.Json"/> без лишних аллокаций.
    /// Поддерживает как компактный строковый формат ("333;333;444"), так и классический объектный формат ({"x":333,"y":333,"z":444}).
    /// </summary>
    internal static class UnityJsonReaderWriterHelpers
    {
        #region Methods
        /// <summary>
        /// Читает свойство с плавающей точкой из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <returns>Значение свойства с плавающей точкой.</returns>
        public static float ReadSingleProperty(ref Utf8JsonReader reader)
        {
            if (!reader.Read() || reader.TokenType != JsonTokenType.Number)
            {
                throw new JsonException($"Ожидалось число с плавающей точкой, но получен токен {reader.TokenType}.");
            }

            return reader.GetSingle();
        }

        /// <summary>
        /// Читает свойство целого числа из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <returns>Значение свойства целого числа.</returns>
        public static int ReadInt32Property(ref Utf8JsonReader reader)
        {
            if (!reader.Read() || reader.TokenType != JsonTokenType.Number)
            {
                throw new JsonException($"Ожидалось целое число, но получен токен {reader.TokenType}.");
            }

            return reader.GetInt32();
        }

        /// <summary>
        /// Читает свойство байта из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <returns>Значение свойства байта.</returns>
        public static byte ReadByteProperty(ref Utf8JsonReader reader)
        {
            if (!reader.Read() || reader.TokenType != JsonTokenType.Number)
            {
                throw new JsonException($"Ожидалось целочисленное значение байта, но получен токен {reader.TokenType}.");
            }

            return reader.GetByte();
        }

        /// <summary>
        /// Парсит строку с плавающими точками в массив значений.
        /// </summary>
        /// <param name="text">Строка с плавающими точками.</param>
        /// <param name="destination">Массив для хранения значений.</param>
        /// <returns>Количество успешно разобранных значений.</returns>
        public static int ParseSingles(ReadOnlySpan<char> text, Span<float> destination)
        {
            var count = 0;
            var remaining = text.Trim();

            while (!remaining.IsEmpty && count < destination.Length)
            {
                var sepIndex = remaining.IndexOf(';');
                ReadOnlySpan<char> part;
                if (sepIndex >= 0)
                {
                    part = remaining.Slice(0, sepIndex).Trim();
                    remaining = remaining.Slice(sepIndex + 1);
                }
                else
                {
                    part = remaining.Trim();
                    remaining = ReadOnlySpan<char>.Empty;
                }

                if (!float.TryParse(part, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var value))
                {
                    throw new JsonException($"Не удалось разобрать число '{part.ToString()}' в строке '{text.ToString()}'.");
                }

                destination[count++] = value;
            }

            return count;
        }

        /// <summary>
        /// Парсит строку с целыми числами в массив значений.
        /// </summary>
        /// <param name="text">Строка с целыми числами.</param>
        /// <param name="destination">Массив для хранения значений.</param>
        /// <returns>Количество успешно разобранных значений.</returns>
        public static int ParseInt32s(ReadOnlySpan<char> text, Span<int> destination)
        {
            var count = 0;
            var remaining = text.Trim();

            while (!remaining.IsEmpty && count < destination.Length)
            {
                var sepIndex = remaining.IndexOf(';');
                ReadOnlySpan<char> part;
                if (sepIndex >= 0)
                {
                    part = remaining.Slice(0, sepIndex).Trim();
                    remaining = remaining.Slice(sepIndex + 1);
                }
                else
                {
                    part = remaining.Trim();
                    remaining = ReadOnlySpan<char>.Empty;
                }

                if (!int.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
                {
                    throw new JsonException($"Не удалось разобрать целое число '{part.ToString()}' в строке '{text.ToString()}'.");
                }

                destination[count++] = value;
            }

            return count;
        }

        /// <summary>
        /// Форматирует массив значений с плавающей точкой в строку.
        /// </summary>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="values">Массив значений с плавающей точкой.</param>
        public static void WriteFormattedSingles(Utf8JsonWriter writer, ReadOnlySpan<float> values)
        {
            Span<char> buffer = stackalloc char[128];
            var offset = 0;

            for (var i = 0; i < values.Length; i++)
            {
                if (i > 0)
                {
                    buffer[offset++] = ';';
                }

                if (!values[i].TryFormat(buffer.Slice(offset), out var written, "G9", CultureInfo.InvariantCulture))
                {
                    writer.WriteStringValue(string.Join(";", values.ToArray()));
                    return;
                }

                offset += written;
            }

            writer.WriteStringValue(buffer.Slice(0, offset));
        }

        /// <summary>
        /// Форматирует массив значений целых чисел в строку.
        /// </summary>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="values">Массив значений целых чисел.</param>
        public static void WriteFormattedInt32s(Utf8JsonWriter writer, ReadOnlySpan<int> values)
        {
            Span<char> buffer = stackalloc char[128];
            var offset = 0;

            for (var i = 0; i < values.Length; i++)
            {
                if (i > 0)
                {
                    buffer[offset++] = ';';
                }

                if (!values[i].TryFormat(buffer.Slice(offset), out var written, default, CultureInfo.InvariantCulture))
                {
                    writer.WriteStringValue(string.Join(";", values.ToArray()));
                    return;
                }

                offset += written;
            }

            writer.WriteStringValue(buffer.Slice(0, offset));
        }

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
                var count = ParseSingles(reader.GetString().AsSpan(), values);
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

                    if (reader.ValueTextEquals("x"u8)) x = ReadSingleProperty(ref reader);
                    else if (reader.ValueTextEquals("y"u8)) y = ReadSingleProperty(ref reader);
                    else if (reader.ValueTextEquals("z"u8)) z = ReadSingleProperty(ref reader);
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
                var count = ParseInt32s(reader.GetString().AsSpan(), values);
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

                    if (reader.ValueTextEquals("x"u8)) x = ReadInt32Property(ref reader);
                    else if (reader.ValueTextEquals("y"u8)) y = ReadInt32Property(ref reader);
                    else if (reader.ValueTextEquals("z"u8)) z = ReadInt32Property(ref reader);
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
