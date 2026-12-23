using System;

namespace Lotus.Core
{
    /** \addtogroup CoreConverters
    *@{*/
    /// <summary>
    /// Статический класс реализующий конвертацию в логический тип.
    /// </summary>
    public static class XBooleanConverter
    {
        /// <summary>
        /// Текстовые значения логического типа которые означают истинное значение.
        /// </summary>
        public static readonly string[] TrueValues =
        [
            "True",
            "true",
            "1",
            "on",
            "On",
            "yes",
            "Yes",
            "истина",
            "Истина",
            "да",
            "Да"
        ];

        /// <summary>
        /// Преобразование объекта в логическое значение.
        /// </summary>
        /// <param name="value">Объект.</param>
        /// <param name="defaultValue">Значение по умолчанию если преобразовать не удалось.</param>
        /// <returns>Логическое значение.</returns>
        public static bool ToBoolean(object? value, bool defaultValue = false)
        {
            if (value == null) return defaultValue;
            if (value is bool boolValue) return boolValue;
            if (value is byte byteValue) return byteValue != 0;
            if (value is sbyte sbyteValue) return sbyteValue != 0;
            if (value is short shortValue) return shortValue != 0;
            if (value is ushort ushortValue) return ushortValue != 0;
            if (value is int intValue) return intValue != 0;
            if (value is uint uintValue) return uintValue != 0;
            if (value is long longValue) return longValue != 0;
            if (value is ulong ulongValue) return ulongValue != 0;
            if (value is float floatValue) return Math.Abs(floatValue) > float.Epsilon;
            if (value is double doubleValue) return Math.Abs(doubleValue) > double.Epsilon;
            if (value is decimal decimalValue) return decimalValue != 0m;
            if (value is string stringValue) return Parse(stringValue, defaultValue);
            return defaultValue;
        }

        /// <summary>
        /// Преобразование текста в логическое значение.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="defaultValue">Значение по умолчанию если текст пустой.</param>
        /// <returns>Логическое значение.</returns>
        public static bool Parse(string? text, bool defaultValue = false)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return defaultValue;
            }

            return Parse(text.AsSpan());
        }

        /// <summary>
        /// Преобразование диапазона символов в логическое значение без аллокаций.
        /// </summary>
        /// <param name="text">Диапазон символов.</param>
        /// <returns>Логическое значение.</returns>
        public static bool Parse(ReadOnlySpan<char> text)
        {
            var trimmed = text.Trim();
            if (trimmed.IsEmpty)
            {
                return false;
            }

            for (var i = 0; i < TrueValues.Length; i++)
            {
                if (trimmed.Equals(TrueValues[i].AsSpan(), StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
    /**@}*/
}
