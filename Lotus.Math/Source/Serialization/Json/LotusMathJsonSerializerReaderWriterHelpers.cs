using System;
using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Json;

namespace Lotus.Maths
{
    /** \addtogroup MathCommon
    *@{*/
    /// <summary>
    /// Вспомогательные методы чтения и записи JSON для математических структур Lotus.Math.
    /// </summary>
    /// <remarks>
    /// Поддерживает компактный строковый формат компонентов через <c>;</c> и объектный формат с ключами полей типов.
    /// На чтении имена свойств сравниваются без учёта регистра.
    /// </remarks>
    internal static class XMathJsonSerializerReaderWriterHelpers
    {
        #region Methods
        /// <summary>
        /// Проверяет, что текущее имя свойства совпадает с одним из допустимых вариантов без учёта регистра.
        /// </summary>
        /// <param name="reader">Читатель JSON.</param>
        /// <param name="pascalName">Имя свойства в PascalCase.</param>
        /// <param name="camelName">Имя свойства в camelCase.</param>
        /// <returns><c>true</c>, если имя свойства совпало; иначе <c>false</c>.</returns>
        public static bool IsPropertyName(ref Utf8JsonReader reader, ReadOnlySpan<byte> pascalName, ReadOnlySpan<byte> camelName)
        {
            return reader.ValueTextEquals(pascalName) || reader.ValueTextEquals(camelName);
        }

        /// <summary>
        /// Читает числовое значение свойства в тип <typeparamref name="TNumber"/>.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонента.</typeparam>
        /// <param name="reader">Читатель JSON.</param>
        /// <returns>Прочитанное числовое значение.</returns>
        public static TNumber ReadNumberProperty<TNumber>(ref Utf8JsonReader reader)
            where TNumber : unmanaged, INumber<TNumber>
        {
            if (!reader.Read() || reader.TokenType != JsonTokenType.Number)
            {
                throw new JsonException($"Ожидалось числовое значение, но получен токен {reader.TokenType}.");
            }

            return ReadNumber<TNumber>(ref reader);
        }

        /// <summary>
        /// Преобразует текущий числовой токен в тип <typeparamref name="TNumber"/>.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонента.</typeparam>
        /// <param name="reader">Читатель JSON.</param>
        /// <returns>Прочитанное числовое значение.</returns>
        public static TNumber ReadNumber<TNumber>(ref Utf8JsonReader reader)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var utf8 = reader.ValueSpan;
            Span<char> chars = stackalloc char[64];
            if (utf8.Length <= chars.Length)
            {
                var charCount = Encoding.UTF8.GetChars(utf8, chars);
                if (TNumber.TryParse(chars[..charCount], NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed))
                {
                    return parsed;
                }
            }
            else
            {
                var text = Encoding.UTF8.GetString(utf8);
                if (TNumber.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed))
                {
                    return parsed;
                }
            }

            throw new JsonException($"Невозможно преобразовать числовой токен в {typeof(TNumber).Name}.");
        }

        /// <summary>
        /// Записывает числовое свойство объекта.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонента.</typeparam>
        /// <param name="writer">Писатель JSON.</param>
        /// <param name="propertyName">Имя свойства в UTF-8.</param>
        /// <param name="value">Значение свойства.</param>
        public static void WriteNumberProperty<TNumber>(Utf8JsonWriter writer, ReadOnlySpan<byte> propertyName, TNumber value)
            where TNumber : unmanaged, INumber<TNumber>
        {
            writer.WritePropertyName(propertyName);

            Span<char> chars = stackalloc char[64];
            if (!value.TryFormat(chars, out var charsWritten, default, CultureInfo.InvariantCulture))
            {
                throw new JsonException($"Невозможно записать значение типа {typeof(TNumber).Name} в JSON.");
            }

            Span<byte> utf8 = stackalloc byte[128];
            var bytesWritten = Encoding.UTF8.GetBytes(chars[..charsWritten], utf8);
            writer.WriteRawValue(utf8[..bytesWritten], skipInputValidation: true);
        }

        /// <summary>
        /// Возвращает строку компактного JSON-значения или выбрасывает исключение, если токен не является строкой.
        /// </summary>
        /// <param name="reader">Читатель JSON.</param>
        /// <param name="typeName">Имя целевого типа для сообщения об ошибке.</param>
        /// <returns>Строковое представление значения.</returns>
        public static string GetRequiredString(ref Utf8JsonReader reader, string typeName)
        {
            var value = reader.GetString();
            if (string.IsNullOrEmpty(value))
            {
                throw new JsonException($"Пустая строка не может быть преобразована в {typeName}.");
            }

            return value;
        }
        #endregion
    }
    /**@}*/
}
