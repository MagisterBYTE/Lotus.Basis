#if UNITY_2017_1_OR_NEWER
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using UnityEngine;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// JSON-конвертер для <see cref="Keyframe"/>.
    /// </summary>
    public sealed class UnityKeyframeJsonConverter : JsonConverter<Keyframe>
    {
        #region Static Fields
        /// <summary>
        /// Экземпляр конвертера по умолчанию.
        /// </summary>
        public static readonly UnityKeyframeJsonConverter Instance = new();
        #endregion

        #region JsonConverter<Keyframe> methods
        /// <summary>
        /// Читает токен Keyframe из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <param name="typeToConvert">Тип, который конвертируется.</param>
        /// <param name="options">Опции сериализации.</param>
        /// <returns>Значение Keyframe.</returns>
        public override Keyframe Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartObject)
            {
                throw new JsonException($"Ожидался объект Keyframe, но получен токен {reader.TokenType}.");
            }

            var key = new Keyframe();
            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    return key;
                }

                if (reader.TokenType != JsonTokenType.PropertyName)
                {
                    throw new JsonException("Ожидалось имя свойства Keyframe.");
                }

                if (reader.ValueTextEquals("time"u8))
                {
                    key.time = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                }
                else if (reader.ValueTextEquals("value"u8))
                {
                    key.value = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                }
                else if (reader.ValueTextEquals("inTangent"u8))
                {
                    key.inTangent = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                }
                else if (reader.ValueTextEquals("outTangent"u8))
                {
                    key.outTangent = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                }
                else if (reader.ValueTextEquals("inWeight"u8))
                {
                    key.inWeight = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                }
                else if (reader.ValueTextEquals("outWeight"u8))
                {
                    key.outWeight = JsonSerializerReaderWriterHelpers.ReadSingleProperty(ref reader);
                }
                else if (reader.ValueTextEquals("weightedMode"u8))
                {
                    reader.Read();
                    key.weightedMode = ReadWeightedMode(ref reader);
                }
                else
                {
                    reader.Skip();
                }
            }

            throw new JsonException("Неожиданный конец JSON при чтении Keyframe.");
        }

        /// <summary>
        /// Записывает токен Keyframe в JSON-писатель.
        /// </summary>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="value">Значение Keyframe.</param>
        /// <param name="options">Опции сериализации.</param>
        public override void Write(Utf8JsonWriter writer, Keyframe value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteNumber("time"u8, value.time);
            writer.WriteNumber("value"u8, value.value);
            writer.WriteNumber("inTangent"u8, value.inTangent);
            writer.WriteNumber("outTangent"u8, value.outTangent);
            writer.WriteNumber("inWeight"u8, value.inWeight);
            writer.WriteNumber("outWeight"u8, value.outWeight);
            writer.WriteString("weightedMode"u8, value.weightedMode.ToString());
            writer.WriteEndObject();
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Читает значение WeightedMode из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <returns>Значение WeightedMode.</returns>
        private static WeightedMode ReadWeightedMode(ref Utf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                if (Enum.TryParse(reader.GetString(), true, out WeightedMode mode))
                {
                    return mode;
                }

                throw new JsonException("Некорректное значение WeightedMode.");
            }

            if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out var numericMode))
            {
                return (WeightedMode)numericMode;
            }

            throw new JsonException($"Ожидалась строка или число WeightedMode, но получен токен {reader.TokenType}.");
        }
        #endregion
    }

    /// <summary>
    /// JSON-конвертер для <see cref="AnimationCurve"/>.
    /// </summary>
    public sealed class UnityAnimationCurveJsonConverter : JsonConverter<AnimationCurve>
    {
        #region Static Fields
        /// <summary>
        /// Экземпляр конвертера по умолчанию.
        /// </summary>
        public static readonly UnityAnimationCurveJsonConverter Instance = new();
        #endregion

        #region JsonConverter<AnimationCurve> methods
        /// <summary>
        /// Читает токен AnimationCurve из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <param name="typeToConvert">Тип, который конвертируется.</param>
        /// <param name="options">Опции сериализации.</param>
        /// <returns>Значение AnimationCurve.</returns>
        public override AnimationCurve Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return new AnimationCurve();
            }

            if (reader.TokenType != JsonTokenType.StartObject)
            {
                throw new JsonException($"Ожидался объект AnimationCurve, но получен токен {reader.TokenType}.");
            }

            var curve = new AnimationCurve();
            var keys = new List<Keyframe>();
            var preWrapMode = WrapMode.ClampForever;
            var postWrapMode = WrapMode.ClampForever;

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    curve.keys = keys.ToArray();
                    curve.preWrapMode = preWrapMode;
                    curve.postWrapMode = postWrapMode;
                    return curve;
                }

                if (reader.TokenType != JsonTokenType.PropertyName)
                {
                    throw new JsonException("Ожидалось имя свойства AnimationCurve.");
                }

                if (reader.ValueTextEquals("preWrapMode"u8))
                {
                    reader.Read();
                    preWrapMode = ReadWrapMode(ref reader);
                }
                else if (reader.ValueTextEquals("postWrapMode"u8))
                {
                    reader.Read();
                    postWrapMode = ReadWrapMode(ref reader);
                }
                else if (reader.ValueTextEquals("keys"u8))
                {
                    reader.Read();
                    ReadKeys(ref reader, keys, options);
                }
                else
                {
                    reader.Skip();
                }
            }

            throw new JsonException("Неожиданный конец JSON при чтении AnimationCurve.");
        }

        /// <summary>
        /// Записывает токен AnimationCurve в JSON-писатель.
        /// </summary>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="value">Значение AnimationCurve.</param>
        /// <param name="options">Опции сериализации.</param>
        public override void Write(Utf8JsonWriter writer, AnimationCurve value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            writer.WriteStartObject();
            writer.WriteString("preWrapMode"u8, value.preWrapMode.ToString());
            writer.WriteString("postWrapMode"u8, value.postWrapMode.ToString());
            writer.WritePropertyName("keys"u8);
            writer.WriteStartArray();

            var keys = value.keys;
            for (var i = 0; i < keys.Length; i++)
            {
                UnityKeyframeJsonConverter.Instance.Write(writer, keys[i], options);
            }

            writer.WriteEndArray();
            writer.WriteEndObject();
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Читает ключи AnimationCurve из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <param name="keys">Список для хранения ключей.</param>
        /// <param name="options">Опции сериализации.</param>
        private static void ReadKeys(ref Utf8JsonReader reader, List<Keyframe> keys, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartArray)
            {
                throw new JsonException($"Ожидался массив ключей AnimationCurve, но получен токен {reader.TokenType}.");
            }

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndArray)
                {
                    return;
                }

                keys.Add(UnityKeyframeJsonConverter.Instance.Read(ref reader, typeof(Keyframe), options));
            }

            throw new JsonException("Неожиданный конец JSON при чтении ключей AnimationCurve.");
        }

        /// <summary>
        /// Читает значение WrapMode из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <returns>Значение WrapMode.</returns>
        private static WrapMode ReadWrapMode(ref Utf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                if (Enum.TryParse(reader.GetString(), true, out WrapMode mode))
                {
                    return mode;
                }

                throw new JsonException("Некорректное значение WrapMode.");
            }

            if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out var numericMode))
            {
                return (WrapMode)numericMode;
            }

            throw new JsonException($"Ожидалась строка или число WrapMode, но получен токен {reader.TokenType}.");
        }
        #endregion
    }
    /**@}*/
}
#endif
