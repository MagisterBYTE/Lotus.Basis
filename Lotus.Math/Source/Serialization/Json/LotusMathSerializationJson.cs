using System;
using System.Drawing;
using System.Text.Json;
using System.Text.Json.Serialization;


namespace Lotus.Maths
{
    /** \addtogroup MathSerialization
	*@{*/
    /// <summary>
    /// Реализация конвертера для типа <see cref="Vector2d"/>.
    /// </summary>
    public class Vector2DfConverter : JsonConverter<Vector2d>
    {
        #region Const
        /// <summary>
        /// Глобальный экземпляр конвертера.
        /// </summary>
        public static readonly Vector2DfConverter Instance = new();
        #endregion

        #region Override methods
        /// <summary>
        /// Чтение свойства.
        /// </summary>
        /// <param name="reader">Читатель Json.</param>
        /// <param name="typeToConvert">Тип объекта.</param>
        /// <param name="options">Опции сериализатора Json.</param>
        /// <returns>Значение свойства.</returns>
        public override Vector2d Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // Если токен равен null, возвращаем значение по умолчанию (аналог existingValue в старой реализации)
            if (reader.TokenType == JsonTokenType.Null)
            {
                return default;
            }

            // Получаем строковое значение из JSON
            var value = reader.GetString();

            if (!string.IsNullOrEmpty(value))
            {
                return Vector2d.DeserializeFromString(value);
            }

            return default;
        }

        /// <summary>
        /// Запись свойства.
        /// </summary>
        /// <param name="writer">Писатель Json.</param>
        /// <param name="value">Значение свойства.</param>
        /// <param name="options">Опции сериализатора Json.</param>
        public override void Write(Utf8JsonWriter writer, Vector2d value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.SerializeToString());
        }
        #endregion
    }

    /// <summary>
    /// Реализация конвертера для типа <see cref="Vector2d"/>.
    /// </summary>
    public class Vector2DConverter : JsonConverter<Vector2d>
    {
        #region Const
        /// <summary>
        /// Глобальный экземпляр конвертера.
        /// </summary>
        public static readonly Vector2DConverter Instance = new();
        #endregion

        #region Override methods 
        /// <summary>
        /// Чтение свойства.
        /// </summary>
        /// <param name="reader">Читатель Json.</param>
        /// <param name="typeToConvert">Тип объекта.</param>
        /// <param name="options">Опции сериализатора Json.</param>
        /// <returns>Значение свойства.</returns>
        public override Vector2d Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // Если токен равен null, возвращаем значение по умолчанию (аналог existingValue в старой реализации)
            if (reader.TokenType == JsonTokenType.Null)
            {
                return default;
            }

            // Получаем строковое значение из JSON
            var value = reader.GetString();

            if (!string.IsNullOrEmpty(value))
            {
                return Vector2d.DeserializeFromString(value);
            }

            return default;
        }

        /// <summary>
        /// Запись свойства.
        /// </summary>
        /// <param name="writer">Писатель Json.</param>
        /// <param name="value">Значение свойства.</param>
        /// <param name="options">Опции сериализатора Json.</param>
        public override void Write(Utf8JsonWriter writer, Vector2d value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.SerializeToString());
        }
        #endregion
    }

    /// <summary>
    /// Реализация конвертера для типа <see cref="Vector2i"/>.
    /// </summary>
    public class Vector2DiConverter : JsonConverter<Vector2i>
    {
        #region Const
        /// <summary>
        /// Глобальный экземпляр конвертера.
        /// </summary>
        public static readonly Vector2DiConverter Instance = new();
        #endregion

        #region Override methods 
        /// <summary>
        /// Чтение свойства.
        /// </summary>
        /// <param name="reader">Читатель Json.</param>
        /// <param name="typeToConvert">Тип объекта.</param>
        /// <param name="options">Опции сериализатора Json.</param>
        /// <returns>Значение свойства.</returns>
        public override Vector2i Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // Если токен равен null, возвращаем значение по умолчанию (аналог existingValue в старой реализации)
            if (reader.TokenType == JsonTokenType.Null)
            {
                return default;
            }

            // Получаем строковое значение из JSON
            var value = reader.GetString();

            if (!string.IsNullOrEmpty(value))
            {
                return Vector2i.DeserializeFromString(value);
            }

            return default;
        }

        /// <summary>
        /// Запись свойства.
        /// </summary>
        /// <param name="writer">Писатель Json.</param>
        /// <param name="value">Значение свойства.</param>
        /// <param name="options">Опции сериализатора Json.</param>
        public override void Write(Utf8JsonWriter writer, Vector2i value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.SerializeToString());
        }
        #endregion
    }

    /// <summary>
    /// Реализация конвертера для типа <see cref="Vector3f"/>.
    /// </summary>
    public class Vector3DfConverter : JsonConverter<Vector3f>
    {
        #region Const
        /// <summary>
        /// Глобальный экземпляр конвертера.
        /// </summary>
        public static readonly Vector3DfConverter Instance = new();
        #endregion

        #region Override methods 
        /// <summary>
        /// Чтение свойства.
        /// </summary>
        /// <param name="reader">Читатель Json.</param>
        /// <param name="typeToConvert">Тип объекта.</param>
        /// <param name="options">Опции сериализатора Json.</param>
        /// <returns>Значение свойства.</returns>
        public override Vector3f Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // Если токен равен null, возвращаем значение по умолчанию (аналог existingValue в старой реализации)
            if (reader.TokenType == JsonTokenType.Null)
            {
                return default;
            }

            // Получаем строковое значение из JSON
            var value = reader.GetString();

            if (!string.IsNullOrEmpty(value))
            {
                return Vector3f.DeserializeFromString(value);
            }

            return default;
        }

        /// <summary>
        /// Запись свойства.
        /// </summary>
        /// <param name="writer">Писатель Json.</param>
        /// <param name="value">Значение свойства.</param>
        /// <param name="options">Опции сериализатора Json.</param>
        public override void Write(Utf8JsonWriter writer, Vector3f value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.SerializeToString());
        }
        #endregion
    }

    /// <summary>
    /// Реализация конвертера для типа <see cref="Vector3d"/>.
    /// </summary>
    public class Vector3DConverter : JsonConverter<Vector3d>
    {
        #region Const
        /// <summary>
        /// Глобальный экземпляр конвертера.
        /// </summary>
        public static readonly Vector3DConverter Instance = new();
        #endregion

        #region Override methods 
        /// <summary>
        /// Чтение свойства.
        /// </summary>
        /// <param name="reader">Читатель Json.</param>
        /// <param name="typeToConvert">Тип объекта.</param>
        /// <param name="options">Опции сериализатора Json.</param>
        /// <returns>Значение свойства.</returns>
        public override Vector3d Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // Если токен равен null, возвращаем значение по умолчанию (аналог existingValue в старой реализации)
            if (reader.TokenType == JsonTokenType.Null)
            {
                return default;
            }

            // Получаем строковое значение из JSON
            var value = reader.GetString();

            if (!string.IsNullOrEmpty(value))
            {
                return Vector3d.DeserializeFromString(value);
            }

            return default;
        }

        /// <summary>
        /// Запись свойства.
        /// </summary>
        /// <param name="writer">Писатель Json.</param>
        /// <param name="value">Значение свойства.</param>
        /// <param name="options">Опции сериализатора Json.</param>
        public override void Write(Utf8JsonWriter writer, Vector3d value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.SerializeToString());
        }
        #endregion
    }
    /**@}*/
}