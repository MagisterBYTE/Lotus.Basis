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
    /**@}*/
}
#endif
