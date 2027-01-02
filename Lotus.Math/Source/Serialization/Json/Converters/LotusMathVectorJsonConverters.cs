using System;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lotus.Maths
{
    /** \addtogroup MathSerialization
    *@{*/
    /// <summary>
    /// Фабрика JSON-конвертеров для <see cref="Vector2{TNumber}"/>.
    /// Поддерживает компактную строку <c>"X;Y"</c> и объект <c>{"X":...,"Y":...}</c>.
    /// </summary>
    public sealed class Vector2JsonConverterFactory : JsonConverterFactory
    {
        #region Const
        /// <summary>
        /// Экземпляр фабрики с компактной строковой записью.
        /// </summary>
        public static readonly Vector2JsonConverterFactory CompactInstance = new(compactStrings: true);

        /// <summary>
        /// Экземпляр фабрики с объектной записью.
        /// </summary>
        public static readonly Vector2JsonConverterFactory ObjectInstance = new(compactStrings: false);
        #endregion

        #region Fields
        private readonly bool _compactStrings;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует фабрику конвертеров с компактной строковой записью.
        /// </summary>
        /// <remarks>
        /// Конструктор без параметров нужен для <see cref="JsonConverterAttribute"/> на типе <see cref="Vector2{TNumber}"/>.
        /// </remarks>
        public Vector2JsonConverterFactory()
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
        public Vector2JsonConverterFactory(bool compactStrings)
        {
            _compactStrings = compactStrings;
        }
        #endregion

        #region JsonConverterFactory methods
        /// <summary>
        /// Определяет, может ли фабрика создать конвертер для указанного типа.
        /// </summary>
        /// <param name="typeToConvert">Проверяемый тип.</param>
        /// <returns><c>true</c>, если тип является <see cref="Vector2{TNumber}"/>; иначе <c>false</c>.</returns>
        public override bool CanConvert(Type typeToConvert)
        {
            return typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(Vector2<>);
        }

        /// <summary>
        /// Создает конвертер для закрытого типа <see cref="Vector2{TNumber}"/>.
        /// </summary>
        /// <param name="typeToConvert">Закрытый тип вектора.</param>
        /// <param name="options">Опции сериализатора JSON.</param>
        /// <returns>Конвертер для указанного типа.</returns>
        public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
            var converterType = typeof(Vector2JsonConverter<>).MakeGenericType(typeToConvert.GetGenericArguments());
            return (JsonConverter)Activator.CreateInstance(converterType, [_compactStrings])!;
        }
        #endregion
    }

    /// <summary>
    /// JSON-конвертер для <see cref="Vector2{TNumber}"/>.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип компонентов вектора.</typeparam>
    internal sealed class Vector2JsonConverter<TNumber> : JsonConverter<Vector2<TNumber>>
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
        public Vector2JsonConverter(bool compactStrings = true)
        {
            _compactStrings = compactStrings;
        }
        #endregion

        #region JsonConverter methods
        /// <summary>
        /// Читает <see cref="Vector2{TNumber}"/> из JSON.
        /// Поддерживаются строковый и объектный форматы.
        /// </summary>
        /// <param name="reader">Читатель JSON.</param>
        /// <param name="typeToConvert">Тип объекта.</param>
        /// <param name="options">Опции сериализатора JSON.</param>
        /// <returns>Прочитанный вектор.</returns>
        public override Vector2<TNumber> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return default;
            }

            if (reader.TokenType == JsonTokenType.String)
            {
                try
                {
                    return Vector2<TNumber>.DeserializeFromString(
                        XMathJsonSerializerReaderWriterHelpers.GetRequiredString(ref reader, $"Vector2<{typeof(TNumber).Name}>").AsSpan());
                }
                catch (Exception exception) when (exception is FormatException or OverflowException)
                {
                    throw new JsonException(exception.Message, exception);
                }
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                var x = TNumber.Zero;
                var y = TNumber.Zero;
                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndObject)
                    {
                        return new Vector2<TNumber>(x, y);
                    }

                    if (reader.TokenType != JsonTokenType.PropertyName)
                    {
                        throw new JsonException("Ожидалось имя свойства Vector2.");
                    }

                    if (XMathJsonSerializerReaderWriterHelpers.IsPropertyName(ref reader, "X"u8, "x"u8))
                    {
                        x = XMathJsonSerializerReaderWriterHelpers.ReadNumberProperty<TNumber>(ref reader);
                    }
                    else if (XMathJsonSerializerReaderWriterHelpers.IsPropertyName(ref reader, "Y"u8, "y"u8))
                    {
                        y = XMathJsonSerializerReaderWriterHelpers.ReadNumberProperty<TNumber>(ref reader);
                    }
                    else
                    {
                        reader.Skip();
                    }
                }

                throw new JsonException("Неожиданный конец JSON при чтении Vector2.");
            }

            throw new JsonException($"Ожидалась строка или объект Vector2, но получен токен {reader.TokenType}.");
        }

        /// <summary>
        /// Записывает <see cref="Vector2{TNumber}"/> в JSON.
        /// </summary>
        /// <param name="writer">Писатель JSON.</param>
        /// <param name="value">Записываемый вектор.</param>
        /// <param name="options">Опции сериализатора JSON.</param>
        public override void Write(Utf8JsonWriter writer, Vector2<TNumber> value, JsonSerializerOptions options)
        {
            if (_compactStrings)
            {
                writer.WriteStringValue(value.SerializeToString());
                return;
            }

            writer.WriteStartObject();
            XMathJsonSerializerReaderWriterHelpers.WriteNumberProperty(writer, "X"u8, value.X);
            XMathJsonSerializerReaderWriterHelpers.WriteNumberProperty(writer, "Y"u8, value.Y);
            writer.WriteEndObject();
        }
        #endregion
    }

    /// <summary>
    /// Фабрика JSON-конвертеров для <see cref="Vector3{TNumber}"/>.
    /// Поддерживает компактную строку <c>"X;Y;Z"</c> и объект <c>{"X":...,"Y":...,"Z":...}</c>.
    /// </summary>
    public sealed class Vector3JsonConverterFactory : JsonConverterFactory
    {
        #region Const
        /// <summary>
        /// Экземпляр фабрики с компактной строковой записью.
        /// </summary>
        public static readonly Vector3JsonConverterFactory CompactInstance = new(compactStrings: true);

        /// <summary>
        /// Экземпляр фабрики с объектной записью.
        /// </summary>
        public static readonly Vector3JsonConverterFactory ObjectInstance = new(compactStrings: false);
        #endregion

        #region Fields
        private readonly bool _compactStrings;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует фабрику конвертеров с компактной строковой записью.
        /// </summary>
        /// <remarks>
        /// Конструктор без параметров нужен для <see cref="JsonConverterAttribute"/> на типе <see cref="Vector3{TNumber}"/>.
        /// </remarks>
        public Vector3JsonConverterFactory()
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
        public Vector3JsonConverterFactory(bool compactStrings)
        {
            _compactStrings = compactStrings;
        }
        #endregion

        #region JsonConverterFactory methods
        /// <summary>
        /// Определяет, может ли фабрика создать конвертер для указанного типа.
        /// </summary>
        /// <param name="typeToConvert">Проверяемый тип.</param>
        /// <returns><c>true</c>, если тип является <see cref="Vector3{TNumber}"/>; иначе <c>false</c>.</returns>
        public override bool CanConvert(Type typeToConvert)
        {
            return typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(Vector3<>);
        }

        /// <summary>
        /// Создает конвертер для закрытого типа <see cref="Vector3{TNumber}"/>.
        /// </summary>
        /// <param name="typeToConvert">Закрытый тип вектора.</param>
        /// <param name="options">Опции сериализатора JSON.</param>
        /// <returns>Конвертер для указанного типа.</returns>
        public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
            var converterType = typeof(Vector3JsonConverter<>).MakeGenericType(typeToConvert.GetGenericArguments());
            return (JsonConverter)Activator.CreateInstance(converterType, [_compactStrings])!;
        }
        #endregion
    }

    /// <summary>
    /// JSON-конвертер для <see cref="Vector3{TNumber}"/>.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип компонентов вектора.</typeparam>
    internal sealed class Vector3JsonConverter<TNumber> : JsonConverter<Vector3<TNumber>>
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
        public Vector3JsonConverter(bool compactStrings = true)
        {
            _compactStrings = compactStrings;
        }
        #endregion

        #region JsonConverter methods
        /// <summary>
        /// Читает <see cref="Vector3{TNumber}"/> из JSON.
        /// Поддерживаются строковый и объектный форматы.
        /// </summary>
        /// <param name="reader">Читатель JSON.</param>
        /// <param name="typeToConvert">Тип объекта.</param>
        /// <param name="options">Опции сериализатора JSON.</param>
        /// <returns>Прочитанный вектор.</returns>
        public override Vector3<TNumber> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return default;
            }

            if (reader.TokenType == JsonTokenType.String)
            {
                try
                {
                    return Vector3<TNumber>.DeserializeFromString(
                        XMathJsonSerializerReaderWriterHelpers.GetRequiredString(ref reader, $"Vector3<{typeof(TNumber).Name}>"));
                }
                catch (Exception exception) when (exception is FormatException or OverflowException)
                {
                    throw new JsonException(exception.Message, exception);
                }
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                var x = TNumber.Zero;
                var y = TNumber.Zero;
                var z = TNumber.Zero;
                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndObject)
                    {
                        return new Vector3<TNumber>(x, y, z);
                    }

                    if (reader.TokenType != JsonTokenType.PropertyName)
                    {
                        throw new JsonException("Ожидалось имя свойства Vector3.");
                    }

                    if (XMathJsonSerializerReaderWriterHelpers.IsPropertyName(ref reader, "X"u8, "x"u8))
                    {
                        x = XMathJsonSerializerReaderWriterHelpers.ReadNumberProperty<TNumber>(ref reader);
                    }
                    else if (XMathJsonSerializerReaderWriterHelpers.IsPropertyName(ref reader, "Y"u8, "y"u8))
                    {
                        y = XMathJsonSerializerReaderWriterHelpers.ReadNumberProperty<TNumber>(ref reader);
                    }
                    else if (XMathJsonSerializerReaderWriterHelpers.IsPropertyName(ref reader, "Z"u8, "z"u8))
                    {
                        z = XMathJsonSerializerReaderWriterHelpers.ReadNumberProperty<TNumber>(ref reader);
                    }
                    else
                    {
                        reader.Skip();
                    }
                }

                throw new JsonException("Неожиданный конец JSON при чтении Vector3.");
            }

            throw new JsonException($"Ожидалась строка или объект Vector3, но получен токен {reader.TokenType}.");
        }

        /// <summary>
        /// Записывает <see cref="Vector3{TNumber}"/> в JSON.
        /// </summary>
        /// <param name="writer">Писатель JSON.</param>
        /// <param name="value">Записываемый вектор.</param>
        /// <param name="options">Опции сериализатора JSON.</param>
        public override void Write(Utf8JsonWriter writer, Vector3<TNumber> value, JsonSerializerOptions options)
        {
            if (_compactStrings)
            {
                writer.WriteStringValue(value.SerializeToString());
                return;
            }

            writer.WriteStartObject();
            XMathJsonSerializerReaderWriterHelpers.WriteNumberProperty(writer, "X"u8, value.X);
            XMathJsonSerializerReaderWriterHelpers.WriteNumberProperty(writer, "Y"u8, value.Y);
            XMathJsonSerializerReaderWriterHelpers.WriteNumberProperty(writer, "Z"u8, value.Z);
            writer.WriteEndObject();
        }
        #endregion
    }

    /// <summary>
    /// Фабрика JSON-конвертеров для <see cref="Vector4{TNumber}"/>.
    /// Поддерживает компактную строку <c>"X;Y;Z;W"</c> и объект <c>{"X":...,"Y":...,"Z":...,"W":...}</c>.
    /// </summary>
    public sealed class Vector4JsonConverterFactory : JsonConverterFactory
    {
        #region Const
        /// <summary>
        /// Экземпляр фабрики с компактной строковой записью.
        /// </summary>
        public static readonly Vector4JsonConverterFactory CompactInstance = new(compactStrings: true);

        /// <summary>
        /// Экземпляр фабрики с объектной записью.
        /// </summary>
        public static readonly Vector4JsonConverterFactory ObjectInstance = new(compactStrings: false);
        #endregion

        #region Fields
        private readonly bool _compactStrings;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует фабрику конвертеров с компактной строковой записью.
        /// </summary>
        /// <remarks>
        /// Конструктор без параметров нужен для <see cref="JsonConverterAttribute"/> на типе <see cref="Vector4{TNumber}"/>.
        /// </remarks>
        public Vector4JsonConverterFactory()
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
        public Vector4JsonConverterFactory(bool compactStrings)
        {
            _compactStrings = compactStrings;
        }
        #endregion

        #region JsonConverterFactory methods
        /// <summary>
        /// Определяет, может ли фабрика создать конвертер для указанного типа.
        /// </summary>
        /// <param name="typeToConvert">Проверяемый тип.</param>
        /// <returns><c>true</c>, если тип является <see cref="Vector4{TNumber}"/>; иначе <c>false</c>.</returns>
        public override bool CanConvert(Type typeToConvert)
        {
            return typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(Vector4<>);
        }

        /// <summary>
        /// Создает конвертер для закрытого типа <see cref="Vector4{TNumber}"/>.
        /// </summary>
        /// <param name="typeToConvert">Закрытый тип вектора.</param>
        /// <param name="options">Опции сериализатора JSON.</param>
        /// <returns>Конвертер для указанного типа.</returns>
        public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
            var converterType = typeof(Vector4JsonConverter<>).MakeGenericType(typeToConvert.GetGenericArguments());
            return (JsonConverter)Activator.CreateInstance(converterType, [_compactStrings])!;
        }
        #endregion
    }

    /// <summary>
    /// JSON-конвертер для <see cref="Vector4{TNumber}"/>.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип компонентов вектора.</typeparam>
    internal sealed class Vector4JsonConverter<TNumber> : JsonConverter<Vector4<TNumber>>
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
        public Vector4JsonConverter(bool compactStrings = true)
        {
            _compactStrings = compactStrings;
        }
        #endregion

        #region JsonConverter methods
        /// <summary>
        /// Читает <see cref="Vector4{TNumber}"/> из JSON.
        /// Поддерживаются строковый и объектный форматы.
        /// </summary>
        /// <param name="reader">Читатель JSON.</param>
        /// <param name="typeToConvert">Тип объекта.</param>
        /// <param name="options">Опции сериализатора JSON.</param>
        /// <returns>Прочитанный вектор.</returns>
        public override Vector4<TNumber> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return default;
            }

            if (reader.TokenType == JsonTokenType.String)
            {
                try
                {
                    return Vector4<TNumber>.DeserializeFromString(
                        XMathJsonSerializerReaderWriterHelpers.GetRequiredString(ref reader, $"Vector4<{typeof(TNumber).Name}>"));
                }
                catch (Exception exception) when (exception is FormatException or OverflowException)
                {
                    throw new JsonException(exception.Message, exception);
                }
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                var x = TNumber.Zero;
                var y = TNumber.Zero;
                var z = TNumber.Zero;
                var w = TNumber.Zero;
                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndObject)
                    {
                        return new Vector4<TNumber>(x, y, z, w);
                    }

                    if (reader.TokenType != JsonTokenType.PropertyName)
                    {
                        throw new JsonException("Ожидалось имя свойства Vector4.");
                    }

                    if (XMathJsonSerializerReaderWriterHelpers.IsPropertyName(ref reader, "X"u8, "x"u8))
                    {
                        x = XMathJsonSerializerReaderWriterHelpers.ReadNumberProperty<TNumber>(ref reader);
                    }
                    else if (XMathJsonSerializerReaderWriterHelpers.IsPropertyName(ref reader, "Y"u8, "y"u8))
                    {
                        y = XMathJsonSerializerReaderWriterHelpers.ReadNumberProperty<TNumber>(ref reader);
                    }
                    else if (XMathJsonSerializerReaderWriterHelpers.IsPropertyName(ref reader, "Z"u8, "z"u8))
                    {
                        z = XMathJsonSerializerReaderWriterHelpers.ReadNumberProperty<TNumber>(ref reader);
                    }
                    else if (XMathJsonSerializerReaderWriterHelpers.IsPropertyName(ref reader, "W"u8, "w"u8))
                    {
                        w = XMathJsonSerializerReaderWriterHelpers.ReadNumberProperty<TNumber>(ref reader);
                    }
                    else
                    {
                        reader.Skip();
                    }
                }

                throw new JsonException("Неожиданный конец JSON при чтении Vector4.");
            }

            throw new JsonException($"Ожидалась строка или объект Vector4, но получен токен {reader.TokenType}.");
        }

        /// <summary>
        /// Записывает <see cref="Vector4{TNumber}"/> в JSON.
        /// </summary>
        /// <param name="writer">Писатель JSON.</param>
        /// <param name="value">Записываемый вектор.</param>
        /// <param name="options">Опции сериализатора JSON.</param>
        public override void Write(Utf8JsonWriter writer, Vector4<TNumber> value, JsonSerializerOptions options)
        {
            if (_compactStrings)
            {
                writer.WriteStringValue(value.SerializeToString());
                return;
            }

            writer.WriteStartObject();
            XMathJsonSerializerReaderWriterHelpers.WriteNumberProperty(writer, "X"u8, value.X);
            XMathJsonSerializerReaderWriterHelpers.WriteNumberProperty(writer, "Y"u8, value.Y);
            XMathJsonSerializerReaderWriterHelpers.WriteNumberProperty(writer, "Z"u8, value.Z);
            XMathJsonSerializerReaderWriterHelpers.WriteNumberProperty(writer, "W"u8, value.W);
            writer.WriteEndObject();
        }
        #endregion
    }
    /**@}*/
}
