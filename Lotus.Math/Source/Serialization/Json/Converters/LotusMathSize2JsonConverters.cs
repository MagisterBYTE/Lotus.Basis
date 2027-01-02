using System;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lotus.Maths
{
    /** \addtogroup MathSerialization
    *@{*/
    /// <summary>
    /// Фабрика JSON-конвертеров для <see cref="Size2{TNumber}"/>.
    /// Поддерживает компактную строку <c>"Width;Height"</c> и объект <c>{"Width":...,"Height":...}</c>.
    /// </summary>
    public sealed class Size2JsonConverterFactory : JsonConverterFactory
    {
        #region Const
        /// <summary>
        /// Экземпляр фабрики с компактной строковой записью.
        /// </summary>
        public static readonly Size2JsonConverterFactory CompactInstance = new(compactStrings: true);

        /// <summary>
        /// Экземпляр фабрики с объектной записью.
        /// </summary>
        public static readonly Size2JsonConverterFactory ObjectInstance = new(compactStrings: false);
        #endregion

        #region Fields
        private readonly bool _compactStrings;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует фабрику конвертеров с компактной строковой записью.
        /// </summary>
        /// <remarks>
        /// Конструктор без параметров нужен для <see cref="JsonConverterAttribute"/> на типе <see cref="Size2{TNumber}"/>.
        /// </remarks>
        public Size2JsonConverterFactory()
            : this(compactStrings: true)
        {
        }

        /// <summary>
        /// Инициализирует фабрику конвертеров для указанного режима записи.
        /// </summary>
        /// <param name="compactStrings">
        /// <c>true</c>, если запись выполняется компактной строкой;
        /// <c>false</c>, если запись выполняется объектом.
        /// </param>
        public Size2JsonConverterFactory(bool compactStrings)
        {
            _compactStrings = compactStrings;
        }
        #endregion

        #region JsonConverterFactory methods
        /// <summary>
        /// Определяет, может ли фабрика создать конвертер для указанного типа.
        /// </summary>
        /// <param name="typeToConvert">Проверяемый тип.</param>
        /// <returns><c>true</c>, если тип является <see cref="Size2{TNumber}"/>; иначе <c>false</c>.</returns>
        public override bool CanConvert(Type typeToConvert)
        {
            return typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(Size2<>);
        }

        /// <summary>
        /// Создает конвертер для закрытого типа <see cref="Size2{TNumber}"/>.
        /// </summary>
        /// <param name="typeToConvert">Закрытый тип размера.</param>
        /// <param name="options">Опции сериализатора JSON.</param>
        /// <returns>Конвертер для указанного типа.</returns>
        public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
            var converterType = typeof(Size2JsonConverter<>).MakeGenericType(typeToConvert.GetGenericArguments());
            return (JsonConverter)Activator.CreateInstance(converterType, [_compactStrings])!;
        }
        #endregion
    }

    /// <summary>
    /// JSON-конвертер для <see cref="Size2{TNumber}"/>.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип компонентов размера.</typeparam>
    internal sealed class Size2JsonConverter<TNumber> : JsonConverter<Size2<TNumber>>
        where TNumber : unmanaged, INumber<TNumber>
    {
        #region Fields
        private readonly bool _compactStrings;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует конвертер для указанного режима записи.
        /// </summary>
        /// <param name="compactStrings">
        /// <c>true</c>, если запись выполняется компактной строкой;
        /// <c>false</c>, если запись выполняется объектом.
        /// </param>
        public Size2JsonConverter(bool compactStrings = true)
        {
            _compactStrings = compactStrings;
        }
        #endregion

        #region JsonConverter methods
        /// <summary>
        /// Читает <see cref="Size2{TNumber}"/> из JSON.
        /// Поддерживаются строковый и объектный форматы.
        /// </summary>
        /// <param name="reader">Читатель JSON.</param>
        /// <param name="typeToConvert">Тип объекта.</param>
        /// <param name="options">Опции сериализатора JSON.</param>
        /// <returns>Прочитанный размер.</returns>
        public override Size2<TNumber> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return default;
            }

            if (reader.TokenType == JsonTokenType.String)
            {
                try
                {
                    return Size2<TNumber>.DeserializeFromString(
                        XMathJsonSerializerReaderWriterHelpers.GetRequiredString(ref reader, $"Size2<{typeof(TNumber).Name}>").AsSpan());
                }
                catch (Exception exception) when (exception is FormatException or OverflowException)
                {
                    throw new JsonException(exception.Message, exception);
                }
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                var width = TNumber.Zero;
                var height = TNumber.Zero;
                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndObject)
                    {
                        return new Size2<TNumber>(width, height);
                    }

                    if (reader.TokenType != JsonTokenType.PropertyName)
                    {
                        throw new JsonException("Ожидалось имя свойства Size2.");
                    }

                    if (XMathJsonSerializerReaderWriterHelpers.IsPropertyName(ref reader, "Width"u8, "width"u8))
                    {
                        width = XMathJsonSerializerReaderWriterHelpers.ReadNumberProperty<TNumber>(ref reader);
                    }
                    else if (XMathJsonSerializerReaderWriterHelpers.IsPropertyName(ref reader, "Height"u8, "height"u8))
                    {
                        height = XMathJsonSerializerReaderWriterHelpers.ReadNumberProperty<TNumber>(ref reader);
                    }
                    else
                    {
                        reader.Skip();
                    }
                }

                throw new JsonException("Неожиданный конец JSON при чтении Size2.");
            }

            throw new JsonException($"Ожидалась строка или объект Size2, но получен токен {reader.TokenType}.");
        }

        /// <summary>
        /// Записывает <see cref="Size2{TNumber}"/> в JSON.
        /// </summary>
        /// <param name="writer">Писатель JSON.</param>
        /// <param name="value">Записываемый размер.</param>
        /// <param name="options">Опции сериализатора JSON.</param>
        public override void Write(Utf8JsonWriter writer, Size2<TNumber> value, JsonSerializerOptions options)
        {
            if (_compactStrings)
            {
                writer.WriteStringValue(value.SerializeToString());
                return;
            }

            writer.WriteStartObject();
            XMathJsonSerializerReaderWriterHelpers.WriteNumberProperty(writer, "Width"u8, value.Width);
            XMathJsonSerializerReaderWriterHelpers.WriteNumberProperty(writer, "Height"u8, value.Height);
            writer.WriteEndObject();
        }
        #endregion
    }
    /**@}*/
}
