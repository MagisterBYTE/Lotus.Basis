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
    /**@}*/
}
#endif
