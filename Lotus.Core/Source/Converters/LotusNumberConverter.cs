using System;
using System.Globalization;

namespace Lotus.Core
{
    /**
     * \defgroup CoreConverters Подсистема конвертации данных
     * \ingroup Core
     * \brief Подсистема конвертации и преобразования данных обеспечивает единый механизм и точку входа для 
        преобразования объекта в нужный тип. 
     * \details Преобразование происходит на основе детальной информации об объекте который надо преобразовать в нужный тип, 
        поддерживается конвертация в том числе из строки или путём преобразования из объектов смежного типа.
     * @{
     */
    /// <summary>
    /// Статический класс реализующий конвертацию в числовые типы.
    /// </summary>
    public static class XNumberConverter
    {
        #region Const
        private const NumberStyles RealNumberStyles = NumberStyles.AllowExponent
                                                      | NumberStyles.AllowDecimalPoint
                                                      | NumberStyles.AllowLeadingSign
                                                      | NumberStyles.Float
                                                      | NumberStyles.AllowThousands;
        #endregion

        #region Span Helpers
        private static int ExtractIntegerChars(ReadOnlySpan<char> text, Span<char> destination)
        {
            if (text.IsEmpty || destination.IsEmpty)
            {
                return 0;
            }

            var hasDot = false;
            var commaCount = 0;
            for (var i = 0; i < text.Length; i++)
            {
                if (text[i] == '.') hasDot = true;
                else if (text[i] == ',') commaCount++;
            }

            var enFormat = hasDot;
            var ruFormat = !hasDot && commaCount == 1;

            var written = 0;
            var hasMinus = false;
            var hasDigit = false;

            for (var i = 0; i < text.Length && written < destination.Length; i++)
            {
                var c = text[i];

                if (c == '-' && !hasDigit && !hasMinus && i < text.Length - 1)
                {
                    destination[written++] = c;
                    hasMinus = true;
                    continue;
                }

                if (c is >= '0' and <= '9')
                {
                    destination[written++] = c;
                    hasDigit = true;
                    continue;
                }

                if (c == '.' && hasDigit && enFormat)
                {
                    break;
                }

                if (c == ',' && hasDigit && ruFormat)
                {
                    break;
                }
            }

            return written;
        }

        private static int ExtractRealChars(ReadOnlySpan<char> text, Span<char> destination)
        {
            if (text.IsEmpty || destination.IsEmpty)
            {
                return 0;
            }

            var hasDot = false;
            var commaCount = 0;
            for (var i = 0; i < text.Length; i++)
            {
                if (text[i] == '.') hasDot = true;
                else if (text[i] == ',') commaCount++;
            }

            var enFormat = hasDot;
            var ruFormat = !hasDot && commaCount == 1;

            var written = 0;
            var hasSign = false;
            var hasDigit = false;
            var hasDecimalSeparator = false;
            var exponentIndex = -1;
            var hasExponentSign = false;

            for (var i = 0; i < text.Length && written < destination.Length; i++)
            {
                var c = text[i];

                if ((c == '-' || c == '+') && i < text.Length - 1)
                {
                    if (exponentIndex >= 0 && i == exponentIndex + 1 && !hasExponentSign)
                    {
                        destination[written++] = c;
                        hasExponentSign = true;
                        continue;
                    }

                    if (!hasDigit && !hasSign && exponentIndex < 0)
                    {
                        destination[written++] = c;
                        hasSign = true;
                        continue;
                    }
                }

                if (((c == ',' && ruFormat) || (c == '.' && enFormat)) &&
                    !hasDecimalSeparator && exponentIndex < 0 && i < text.Length - 1)
                {
                    destination[written++] = '.';
                    hasDecimalSeparator = true;
                    continue;
                }

                if (c is >= '0' and <= '9')
                {
                    destination[written++] = c;
                    hasDigit = true;
                    continue;
                }

                if ((c == 'E' || c == 'e') && hasDigit && exponentIndex < 0 && i < text.Length - 1)
                {
                    destination[written++] = c;
                    exponentIndex = i;
                }
            }

            return written;
        }
        #endregion

        #region Int32
        /// <summary>
        /// Преобразование в текст который можно сконвертировать в целый тип.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="max">Максимальное кол-во символов для анализа.</param>
        /// <returns>Текст.</returns>
        public static string ParsableTextInteger(string? text, int max)
        {
            if (string.IsNullOrEmpty(text) || max <= 0)
            {
                return string.Empty;
            }

            var buffer = max <= 64 ? stackalloc char[max] : new char[max];
            var written = ExtractIntegerChars(text.AsSpan(), buffer);
            return new string(buffer[..written]);
        }

        /// <summary>
        /// Преобразование объекта в целочисленное значение.
        /// </summary>
        /// <param name="value">Объект.</param>
        /// <param name="defaultValue">Значение по умолчанию если преобразовать не удалось.</param>
        /// <returns>Целочисленное значение.</returns>
        public static int ToInt(object? value, int defaultValue = 0)
        {
            if (value == null) return defaultValue;
            if (value is int intValue) return intValue;
            if (value is byte byteValue) return byteValue;
            if (value is sbyte sbyteValue) return sbyteValue;
            if (value is short shortValue) return shortValue;
            if (value is ushort ushortValue) return ushortValue;
            if (value is uint uintValue) return uintValue <= int.MaxValue ? (int)uintValue : defaultValue;
            if (value is long longValue) return longValue is >= int.MinValue and <= int.MaxValue ? (int)longValue : defaultValue;
            if (value is ulong ulongValue) return ulongValue <= int.MaxValue ? (int)ulongValue : defaultValue;
            if (value is float floatValue) return floatValue is >= int.MinValue and <= int.MaxValue ? (int)floatValue : defaultValue;
            if (value is double doubleValue) return doubleValue is >= int.MinValue and <= int.MaxValue ? (int)doubleValue : defaultValue;
            if (value is decimal decimalValue) return decimalValue is >= int.MinValue and <= int.MaxValue ? (int)decimalValue : defaultValue;
            if (value is bool boolValue) return boolValue ? 1 : 0;
            if (value is string stringValue) return ParseInt(stringValue, defaultValue);
            return defaultValue;
        }

        /// <summary>
        /// Преобразование в текст который можно сконвертировать в целый тип.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <returns>Текст.</returns>
        public static string ParsableTextInt(string? text)
        {
            return ParsableTextInteger(text, 11);
        }

        /// <summary>
        /// Преобразование текста в число.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="defaultValue">Значение по умолчанию если преобразовать не удалось.</param>
        /// <returns>Целочисленное значение.</returns>
        public static int ParseInt(string? text, int defaultValue = 0)
        {
            return TryParseInt(text, out var resultValue) ? resultValue : defaultValue;
        }

        /// <summary>
        /// Преобразование текста в число.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="result">Значение.</param>
        /// <returns>Статус успешности преобразования.</returns>
        public static bool TryParseInt(string? text, out int result)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                result = 0;
                return false;
            }

            Span<char> buffer = stackalloc char[11];
            var written = ExtractIntegerChars(text.AsSpan(), buffer);
            return int.TryParse(buffer[..written], NumberStyles.Integer, CultureInfo.InvariantCulture, out result);
        }
        #endregion

        #region Int64
        /// <summary>
        /// Преобразование объекта в целочисленное значение.
        /// </summary>
        /// <param name="value">Объект.</param>
        /// <param name="defaultValue">Значение по умолчанию если преобразовать не удалось.</param>
        /// <returns>Целочисленное значение.</returns>
        public static long ToLong(object? value, long defaultValue = 0)
        {
            if (value == null) return defaultValue;
            if (value is long longValue) return longValue;
            if (value is int intValue) return intValue;
            if (value is byte byteValue) return byteValue;
            if (value is sbyte sbyteValue) return sbyteValue;
            if (value is short shortValue) return shortValue;
            if (value is ushort ushortValue) return ushortValue;
            if (value is uint uintValue) return uintValue;
            if (value is ulong ulongValue) return ulongValue <= long.MaxValue ? (long)ulongValue : defaultValue;
            if (value is float floatValue) return floatValue is >= long.MinValue and <= long.MaxValue ? (long)floatValue : defaultValue;
            if (value is double doubleValue) return doubleValue is >= long.MinValue and <= long.MaxValue ? (long)doubleValue : defaultValue;
            if (value is decimal decimalValue) return decimalValue is >= long.MinValue and <= long.MaxValue ? (long)decimalValue : defaultValue;
            if (value is bool boolValue) return boolValue ? 1L : 0L;
            if (value is string stringValue) return ParseLong(stringValue, defaultValue);
            return defaultValue;
        }

        /// <summary>
        /// Преобразование в текст который можно сконвертировать в целый тип.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <returns>Текст.</returns>
        public static string ParsableTextLong(string? text)
        {
            return ParsableTextInteger(text, 20);
        }

        /// <summary>
        /// Преобразование текста в число.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="defaultValue">Значение по умолчанию если преобразовать не удалось.</param>
        /// <returns>Целочисленное значение.</returns>
        public static long ParseLong(string? text, long defaultValue = 0)
        {
            return TryParseLong(text, out var resultValue) ? resultValue : defaultValue;
        }

        /// <summary>
        /// Преобразование текста в беззнаковое целочисленное значение.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="defaultValue">Значение по умолчанию если преобразовать не удалось.</param>
        /// <returns>Беззнаковое целочисленное значение.</returns>
        public static ulong ParseUlong(string? text, ulong defaultValue = 0)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return defaultValue;
            }

            Span<char> buffer = stackalloc char[20];
            var written = ExtractIntegerChars(text.AsSpan(), buffer);
            return ulong.TryParse(buffer[..written], NumberStyles.Integer, CultureInfo.InvariantCulture, out var resultValue)
                ? resultValue
                : defaultValue;
        }

        /// <summary>
        /// Преобразование текста в число.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="result">Значение.</param>
        /// <returns>Статус успешности преобразования.</returns>
        public static bool TryParseLong(string? text, out long result)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                result = 0;
                return false;
            }

            Span<char> buffer = stackalloc char[20];
            var written = ExtractIntegerChars(text.AsSpan(), buffer);
            return long.TryParse(buffer[..written], NumberStyles.Integer, CultureInfo.InvariantCulture, out result);
        }
        #endregion

        #region Single
        /// <summary>
        /// Преобразование в текст который можно сконвертировать в вещественный тип.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <returns>Текст.</returns>
        public static string ParsableTextReal(string? text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }

            var buffer = text.Length <= 64 ? stackalloc char[text.Length] : new char[text.Length];
            var written = ExtractRealChars(text.AsSpan(), buffer);
            return new string(buffer[..written]);
        }

        /// <summary>
        /// Преобразование объекта в вещественное значение одинарной точности.
        /// </summary>
        /// <param name="value">Объект.</param>
        /// <param name="defaultValue">Значение по умолчанию если преобразовать не удалось.</param>
        /// <returns>Вещественное значение одинарной точности.</returns>
        public static float ToSingle(object? value, float defaultValue = 0)
        {
            if (value == null) return defaultValue;
            if (value is float floatValue) return floatValue;
            if (value is int intValue) return intValue;
            if (value is long longValue) return longValue;
            if (value is double doubleValue) return (float)doubleValue;
            if (value is decimal decimalValue) return (float)decimalValue;
            if (value is byte byteValue) return byteValue;
            if (value is sbyte sbyteValue) return sbyteValue;
            if (value is short shortValue) return shortValue;
            if (value is ushort ushortValue) return ushortValue;
            if (value is uint uintValue) return uintValue;
            if (value is ulong ulongValue) return ulongValue;
            if (value is bool boolValue) return boolValue ? 1f : 0f;
            if (value is string stringValue) return ParseSingle(stringValue, defaultValue);
            return defaultValue;
        }

        /// <summary>
        /// Преобразование в текст который можно сконвертировать в вещественный тип.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <returns>Текст.</returns>
        public static string ParsableTextSingle(string? text)
        {
            return ParsableTextReal(text);
        }

        /// <summary>
        /// Преобразование текста в число.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="defaultValue">Значение по умолчанию если преобразовать не удалось.</param>
        /// <returns>Вещественное значение одинарной точности.</returns>
        public static float ParseSingle(string? text, float defaultValue = 0)
        {
            return TryParseSingle(text, out var resultValue) ? resultValue : defaultValue;
        }

        /// <summary>
        /// Преобразование текста в число.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="result">Значение.</param>
        /// <returns>Статус успешности преобразования.</returns>
        public static bool TryParseSingle(string? text, out float result)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                result = 0;
                return false;
            }

            var buffer = text.Length <= 64 ? stackalloc char[text.Length] : new char[text.Length];
            var written = ExtractRealChars(text.AsSpan(), buffer);
            return float.TryParse(buffer[..written], RealNumberStyles, CultureInfo.InvariantCulture, out result);
        }
        #endregion

        #region Double
        /// <summary>
        /// Преобразование объекта в вещественное значение двойной точности.
        /// </summary>
        /// <param name="value">Объект.</param>
        /// <param name="defaultValue">Значение по умолчанию если преобразовать не удалось.</param>
        /// <returns>Вещественное значение двойной точности.</returns>
        public static double ToDouble(object? value, double defaultValue = 0)
        {
            if (value == null) return defaultValue;
            if (value is double doubleValue) return doubleValue;
            if (value is int intValue) return intValue;
            if (value is long longValue) return longValue;
            if (value is float floatValue) return floatValue;
            if (value is decimal decimalValue) return (double)decimalValue;
            if (value is byte byteValue) return byteValue;
            if (value is sbyte sbyteValue) return sbyteValue;
            if (value is short shortValue) return shortValue;
            if (value is ushort ushortValue) return ushortValue;
            if (value is uint uintValue) return uintValue;
            if (value is ulong ulongValue) return ulongValue;
            if (value is bool boolValue) return boolValue ? 1d : 0d;
            if (value is string stringValue) return ParseDouble(stringValue, defaultValue);
            return defaultValue;
        }

        /// <summary>
        /// Преобразование в текст который можно сконвертировать в вещественный тип.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <returns>Текст.</returns>
        public static string ParsableTextDouble(string? text)
        {
            return ParsableTextReal(text);
        }

        /// <summary>
        /// Преобразование текста в число.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="defaultValue">Значение по умолчанию если преобразовать не удалось.</param>
        /// <returns>Вещественное значение двойной точности.</returns>
        public static double ParseDouble(string? text, double defaultValue = 0)
        {
            return TryParseDouble(text, out var resultValue) ? resultValue : defaultValue;
        }

        /// <summary>
        /// Преобразование текста в число.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="result">Значение.</param>
        /// <returns>Статус успешности преобразования.</returns>
        public static bool TryParseDouble(string? text, out double result)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                result = 0;
                return false;
            }

            var buffer = text.Length <= 64 ? stackalloc char[text.Length] : new char[text.Length];
            var written = ExtractRealChars(text.AsSpan(), buffer);
            return double.TryParse(buffer[..written], RealNumberStyles, CultureInfo.InvariantCulture, out result);
        }

        /// <summary>
        /// Попытка преобразования объекта в вещественное значение двойной точности.
        /// </summary>
        /// <param name="value">Объект.</param>
        /// <param name="result">Вещественное значение двойной точности.</param>
        /// <returns>Статус успешности преобразования.</returns>
        public static bool TryToDouble(object? value, out double result)
        {
            if (value == null)
            {
                result = 0;
                return false;
            }

            if (value is double doubleValue)
            {
                result = doubleValue;
                return true;
            }

            if (value is int intValue)
            {
                result = intValue;
                return true;
            }

            if (value is long longValue)
            {
                result = longValue;
                return true;
            }

            if (value is float floatValue)
            {
                result = floatValue;
                return true;
            }

            if (value is decimal decimalValue)
            {
                result = (double)decimalValue;
                return true;
            }

            if (value is byte byteValue)
            {
                result = byteValue;
                return true;
            }

            if (value is sbyte sbyteValue)
            {
                result = sbyteValue;
                return true;
            }

            if (value is short shortValue)
            {
                result = shortValue;
                return true;
            }

            if (value is ushort ushortValue)
            {
                result = ushortValue;
                return true;
            }

            if (value is uint uintValue)
            {
                result = uintValue;
                return true;
            }

            if (value is ulong ulongValue)
            {
                result = ulongValue;
                return true;
            }

            if (value is bool boolValue)
            {
                result = boolValue ? 1d : 0d;
                return true;
            }

            if (value is string stringValue)
            {
                return TryParseDouble(stringValue, out result);
            }

            result = 0;
            return false;
        }
        #endregion

        #region Decimal
        /// <summary>
        /// Преобразование объекта в вещественное значение.
        /// </summary>
        /// <param name="value">Объект.</param>
        /// <param name="defaultValue">Значение по умолчанию если преобразовать не удалось.</param>
        /// <returns>Вещественное значение.</returns>
        public static decimal ToDecimal(object? value, decimal defaultValue = 0)
        {
            if (value == null) return defaultValue;
            if (value is decimal decimalValue) return decimalValue;
            if (value is int intValue) return intValue;
            if (value is long longValue) return longValue;
            if (value is byte byteValue) return byteValue;
            if (value is sbyte sbyteValue) return sbyteValue;
            if (value is short shortValue) return shortValue;
            if (value is ushort ushortValue) return ushortValue;
            if (value is uint uintValue) return uintValue;
            if (value is ulong ulongValue) return ulongValue;
            if (value is float floatValue)
            {
                try { return Convert.ToDecimal(floatValue); }
                catch { return defaultValue; }
            }
            if (value is double doubleValue)
            {
                try { return Convert.ToDecimal(doubleValue); }
                catch { return defaultValue; }
            }
            if (value is bool boolValue) return boolValue ? 1m : 0m;
            if (value is string stringValue) return ParseDecimal(stringValue, defaultValue);
            return defaultValue;
        }

        /// <summary>
        /// Преобразование в текст который можно сконвертировать в вещественный тип.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <returns>Текст.</returns>
        public static string ParsableTextDecimal(string? text)
        {
            return ParsableTextReal(text);
        }

        /// <summary>
        /// Преобразование текста в число.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="defaultValue">Значение по умолчанию если преобразовать не удалось.</param>
        /// <returns>Вещественное значение.</returns>
        public static decimal ParseDecimal(string? text, decimal defaultValue = 0)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return defaultValue;
            }

            var buffer = text.Length <= 64 ? stackalloc char[text.Length] : new char[text.Length];
            var written = ExtractRealChars(text.AsSpan(), buffer);
            if (decimal.TryParse(buffer[..written], RealNumberStyles, CultureInfo.InvariantCulture, out var resultValue))
            {
                return resultValue;
            }

            return defaultValue;
        }

        /// <summary>
        /// Преобразование текста, представленного как отображение валюты, в число.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="defaultValue">Значение по умолчанию если преобразовать не удалось.</param>
        /// <returns>Вещественное значение.</returns>
        public static decimal ParseCurrency(string? text, decimal defaultValue = 0)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return defaultValue;
            }

            var buffer = text.Length <= 64 ? stackalloc char[text.Length] : new char[text.Length];
            var written = ExtractRealChars(text.AsSpan(), buffer);
            if (decimal.TryParse(buffer[..written], NumberStyles.Currency, CultureInfo.InvariantCulture, out var resultValue))
            {
                return resultValue;
            }

            return defaultValue;
        }
        #endregion

        #region ToNumber
        /// <summary>
        /// Преобразование вещественного значения двойной точности в числовой тип указанного типа.
        /// </summary>
        /// <param name="targetType">Целевой числовой тип.</param>
        /// <param name="value">Значение.</param>
        /// <returns>Числовое значение.</returns>
        public static object ToNumber(Type targetType, double value)
        {
            try
            {
                return Type.GetTypeCode(targetType) switch
                {
                    TypeCode.Byte => Convert.ToByte(Math.Clamp(value, byte.MinValue, byte.MaxValue)),
                    TypeCode.SByte => Convert.ToSByte(Math.Clamp(value, sbyte.MinValue, sbyte.MaxValue)),
                    TypeCode.Char => Convert.ToChar(Math.Clamp((int)value, char.MinValue, char.MaxValue)),
                    TypeCode.Int16 => Convert.ToInt16(Math.Clamp(value, short.MinValue, short.MaxValue)),
                    TypeCode.UInt16 => Convert.ToUInt16(Math.Clamp(value, ushort.MinValue, ushort.MaxValue)),
                    TypeCode.Int32 => Convert.ToInt32(Math.Clamp(value, int.MinValue, int.MaxValue)),
                    TypeCode.UInt32 => Convert.ToUInt32(Math.Clamp(value, uint.MinValue, uint.MaxValue)),
                    TypeCode.Int64 => Convert.ToInt64(Math.Clamp(value, long.MinValue, long.MaxValue)),
                    TypeCode.UInt64 => Convert.ToUInt64(Math.Clamp(value, ulong.MinValue, ulong.MaxValue)),
                    TypeCode.Single => Convert.ToSingle(value),
                    TypeCode.Double => value,
                    TypeCode.Decimal => Convert.ToDecimal(value),
                    _ => value
                };
            }
            catch
            {
                return value;
            }
        }

        /// <summary>
        /// Преобразование десятичного числа с плавающей запятой в числовой тип указанного типа.
        /// </summary>
        /// <param name="targetType">Целевой числовой тип.</param>
        /// <param name="value">Значение.</param>
        /// <returns>Числовое значение.</returns>
        public static object ToNumber(Type targetType, decimal value)
        {
            try
            {
                return Type.GetTypeCode(targetType) switch
                {
                    TypeCode.Byte => Convert.ToByte(Math.Clamp(value, byte.MinValue, byte.MaxValue)),
                    TypeCode.SByte => Convert.ToSByte(Math.Clamp(value, sbyte.MinValue, sbyte.MaxValue)),
                    TypeCode.Char => Convert.ToChar(Math.Clamp((int)value, char.MinValue, char.MaxValue)),
                    TypeCode.Int16 => Convert.ToInt16(Math.Clamp(value, short.MinValue, short.MaxValue)),
                    TypeCode.UInt16 => Convert.ToUInt16(Math.Clamp(value, ushort.MinValue, ushort.MaxValue)),
                    TypeCode.Int32 => Convert.ToInt32(Math.Clamp(value, int.MinValue, int.MaxValue)),
                    TypeCode.UInt32 => Convert.ToUInt32(Math.Clamp(value, uint.MinValue, uint.MaxValue)),
                    TypeCode.Int64 => Convert.ToInt64(Math.Clamp(value, long.MinValue, long.MaxValue)),
                    TypeCode.UInt64 => Convert.ToUInt64(Math.Clamp(value, ulong.MinValue, ulong.MaxValue)),
                    TypeCode.Single => Convert.ToSingle(value),
                    TypeCode.Double => Convert.ToDouble(value),
                    TypeCode.Decimal => value,
                    _ => value
                };
            }
            catch
            {
                return value;
            }
        }
        #endregion
    }
    /**@}*/
}
