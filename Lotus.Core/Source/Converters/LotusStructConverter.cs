using System;
using System.Globalization;
using System.Numerics;

namespace Lotus.Core
{
    /** \addtogroup CoreConverters
    *@{*/
    /// <summary>
    /// Статический класс, реализующий форматирование и разбор структур из 2, 3 и 4 числовых компонентов.
    /// </summary>
    /// <remarks>
    /// Поддерживаются компактный формат <c>"a;b;c;d"</c> и именованный формат <c>"name1=a;name2=b;name3=c;name4=d"</c>.
    /// Разделителем компонентов может быть <c>;</c> или <c>,</c>. Между разделителем и следующим компонентом допускаются пробелы.
    /// Компоненты возвращаются как кортежи <c>X, Y, Z, W</c>.
    /// </remarks>
    public static class XStructConverter
    {
        #region Internal structs
        /// <summary>
        /// Структура компонента.
        /// </summary>
        private readonly struct Component
        {
            #region Fields
            public readonly int NameStart;
            public readonly int NameLength;
            public readonly int ValueStart;
            public readonly int ValueLength;
            public readonly bool Named;
            #endregion

            #region Constructors
            /// <summary>
            /// Конструктор компонента.
            /// </summary>
            /// <param name="nameStart">Начало имени компонента.</param>
            /// <param name="nameLength">Длина имени компонента.</param>
            /// <param name="valueStart">Начало значения компонента.</param>
            /// <param name="valueLength">Длина значения компонента.</param>
            /// <param name="named">Флаг именованного компонента.</param>
            public Component(int nameStart, int nameLength, int valueStart, int valueLength, bool named)
            {
                NameStart = nameStart;
                NameLength = nameLength;
                ValueStart = valueStart;
                ValueLength = valueLength;
                Named = named;
            }
            #endregion

            #region Methods
            /// <summary>
            /// Получение имени компонента.
            /// </summary>
            /// <param name="text">Текст.</param>
            /// <returns>Имя компонента.</returns>
            public ReadOnlySpan<char> GetName(ReadOnlySpan<char> text)
            {
                return Named ? text.Slice(NameStart, NameLength) : ReadOnlySpan<char>.Empty;
            }

            /// <summary>
            /// Получение значения компонента.
            /// </summary>
            /// <param name="text">Текст.</param>
            /// <returns>Значение компонента.</returns>
            public ReadOnlySpan<char> GetValue(ReadOnlySpan<char> text)
            {
                return text.Slice(ValueStart, ValueLength);
            }
            #endregion
        }
        #endregion

        #region Const
        /// <summary>
        /// Разделитель компонентов по умолчанию.
        /// </summary>
        public const char DefaultSeparator = ';';

        /// <summary>
        /// Альтернативный разделитель компонентов.
        /// </summary>
        public const char CommaSeparator = ',';

        private const NumberStyles RealNumberStyles = NumberStyles.AllowLeadingWhite
                                                      | NumberStyles.AllowTrailingWhite
                                                      | NumberStyles.AllowLeadingSign
                                                      | NumberStyles.AllowDecimalPoint
                                                      | NumberStyles.AllowExponent;
        private const NumberStyles IntegerNumberStyles = NumberStyles.Integer;
        #endregion

        #region Format
        /// <summary>
        /// Форматирование двух числовых компонентов в компактную строку.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="x">Компонент X.</param>
        /// <param name="y">Компонент Y.</param>
        /// <param name="separator">Разделитель компонентов.</param>
        /// <returns>Строка формата <c>"x;y"</c>.</returns>
        public static string Format<T>(T x, T y, char separator = DefaultSeparator)
            where T : unmanaged, INumber<T>
        {
            return FormatValues(stackalloc T[] { x, y }, separator);
        }

        /// <summary>
        /// Форматирование трёх числовых компонентов в компактную строку.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="x">Компонент X.</param>
        /// <param name="y">Компонент Y.</param>
        /// <param name="z">Компонент Z.</param>
        /// <param name="separator">Разделитель компонентов.</param>
        /// <returns>Строка формата <c>"x;y;z"</c>.</returns>
        public static string Format<T>(T x, T y, T z, char separator = DefaultSeparator)
            where T : unmanaged, INumber<T>
        {
            return FormatValues(stackalloc T[] { x, y, z }, separator);
        }

        /// <summary>
        /// Форматирование четырёх числовых компонентов в компактную строку.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="x">Компонент X.</param>
        /// <param name="y">Компонент Y.</param>
        /// <param name="z">Компонент Z.</param>
        /// <param name="w">Компонент W.</param>
        /// <param name="separator">Разделитель компонентов.</param>
        /// <returns>Строка формата <c>"x;y;z;w"</c>.</returns>
        public static string Format<T>(T x, T y, T z, T w, char separator = DefaultSeparator)
            where T : unmanaged, INumber<T>
        {
            return FormatValues(stackalloc T[] { x, y, z, w }, separator);
        }

        /// <summary>
        /// Форматирование двух числовых компонентов в именованную строку.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="name1">Имя первого компонента.</param>
        /// <param name="x">Компонент X.</param>
        /// <param name="name2">Имя второго компонента.</param>
        /// <param name="y">Компонент Y.</param>
        /// <param name="separator">Разделитель компонентов.</param>
        /// <returns>Строка формата <c>"name1=x;name2=y"</c>.</returns>
        public static string FormatNamed<T>(string name1, T x, string name2, T y, char separator = DefaultSeparator)
            where T : unmanaged, INumber<T>
        {
            return FormatNamedValues(new[] { name1, name2 }, stackalloc T[] { x, y }, separator);
        }

        /// <summary>
        /// Форматирование трёх числовых компонентов в именованную строку.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="name1">Имя первого компонента.</param>
        /// <param name="x">Компонент X.</param>
        /// <param name="name2">Имя второго компонента.</param>
        /// <param name="y">Компонент Y.</param>
        /// <param name="name3">Имя третьего компонента.</param>
        /// <param name="z">Компонент Z.</param>
        /// <param name="separator">Разделитель компонентов.</param>
        /// <returns>Строка формата <c>"name1=x;name2=y;name3=z"</c>.</returns>
        public static string FormatNamed<T>(string name1, T x, string name2, T y, string name3, T z, char separator = DefaultSeparator)
            where T : unmanaged, INumber<T>
        {
            return FormatNamedValues(new[] { name1, name2, name3 }, stackalloc T[] { x, y, z }, separator);
        }

        /// <summary>
        /// Форматирование четырёх числовых компонентов в именованную строку.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="name1">Имя первого компонента.</param>
        /// <param name="x">Компонент X.</param>
        /// <param name="name2">Имя второго компонента.</param>
        /// <param name="y">Компонент Y.</param>
        /// <param name="name3">Имя третьего компонента.</param>
        /// <param name="z">Компонент Z.</param>
        /// <param name="name4">Имя четвёртого компонента.</param>
        /// <param name="w">Компонент W.</param>
        /// <param name="separator">Разделитель компонентов.</param>
        /// <returns>Строка формата <c>"name1=x;name2=y;name3=z;name4=w"</c>.</returns>
        public static string FormatNamed<T>(string name1, T x, string name2, T y, string name3, T z, string name4, T w, char separator = DefaultSeparator)
            where T : unmanaged, INumber<T>
        {
            return FormatNamedValues(new[] { name1, name2, name3, name4 }, stackalloc T[] { x, y, z, w }, separator);
        }

        /// <summary>
        /// Форматирование числовых компонентов в буфер символов.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="destination">Буфер назначения.</param>
        /// <param name="charsWritten">Количество записанных символов.</param>
        /// <param name="values">Компоненты.</param>
        /// <param name="separator">Разделитель компонентов.</param>
        /// <returns>Статус успешности форматирования.</returns>
        public static bool TryFormat<T>(Span<char> destination, out int charsWritten, ReadOnlySpan<T> values, char separator = DefaultSeparator)
            where T : unmanaged, INumber<T>
        {
            return TryFormatValues(destination, out charsWritten, values, separator);
        }
        #endregion

        #region Parse
        /// <summary>
        /// Разбор строки в два числовых компонента.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="text">Исходная строка.</param>
        /// <returns>Кортеж компонентов X и Y.</returns>
        public static (T X, T Y) Parse2<T>(string? text)
            where T : unmanaged, INumber<T>
        {
            if (TryParse2(text, out (T X, T Y) result))
            {
                return result;
            }

            throw CreateParseException(text, 2, "StructConverter.Parse2");
        }

        /// <summary>
        /// Разбор строки в три числовых компонента.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="text">Исходная строка.</param>
        /// <returns>Кортеж компонентов X, Y и Z.</returns>
        public static (T X, T Y, T Z) Parse3<T>(string? text)
            where T : unmanaged, INumber<T>
        {
            if (TryParse3(text, out (T X, T Y, T Z) result))
            {
                return result;
            }

            throw CreateParseException(text, 3, "StructConverter.Parse3");
        }

        /// <summary>
        /// Разбор строки в четыре числовых компонента.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="text">Исходная строка.</param>
        /// <returns>Кортеж компонентов X, Y, Z и W.</returns>
        public static (T X, T Y, T Z, T W) Parse4<T>(string? text)
            where T : unmanaged, INumber<T>
        {
            if (TryParse4(text, out (T X, T Y, T Z, T W) result))
            {
                return result;
            }

            throw CreateParseException(text, 4, "StructConverter.Parse4");
        }

        /// <summary>
        /// Попытка разбора строки в два числовых компонента.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="text">Исходная строка.</param>
        /// <param name="result">Кортеж компонентов X и Y.</param>
        /// <returns>Статус успешности преобразования.</returns>
        public static bool TryParse2<T>(string? text, out (T X, T Y) result)
            where T : unmanaged, INumber<T>
        {
            Span<T> values = stackalloc T[2];
            if (TryParseExact(text, values))
            {
                result = (values[0], values[1]);
                return true;
            }

            result = default;
            return false;
        }

        /// <summary>
        /// Попытка разбора строки в три числовых компонента.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="text">Исходная строка.</param>
        /// <param name="result">Кортеж компонентов X, Y и Z.</param>
        /// <returns>Статус успешности преобразования.</returns>
        public static bool TryParse3<T>(string? text, out (T X, T Y, T Z) result)
            where T : unmanaged, INumber<T>
        {
            Span<T> values = stackalloc T[3];
            if (TryParseExact(text, values))
            {
                result = (values[0], values[1], values[2]);
                return true;
            }

            result = default;
            return false;
        }

        /// <summary>
        /// Попытка разбора строки в четыре числовых компонента.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="text">Исходная строка.</param>
        /// <param name="result">Кортеж компонентов X, Y, Z и W.</param>
        /// <returns>Статус успешности преобразования.</returns>
        public static bool TryParse4<T>(string? text, out (T X, T Y, T Z, T W) result)
            where T : unmanaged, INumber<T>
        {
            Span<T> values = stackalloc T[4];
            if (TryParseExact(text, values))
            {
                result = (values[0], values[1], values[2], values[3]);
                return true;
            }

            result = default;
            return false;
        }

        /// <summary>
        /// Разбор строки с числовыми компонентами в массив значений.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="text">Исходная строка.</param>
        /// <param name="destination">Буфер для записи компонентов.</param>
        /// <returns>Количество успешно разобранных значений.</returns>
        public static int ParseValues<T>(ReadOnlySpan<char> text, Span<T> destination)
            where T : unmanaged, INumber<T>
        {
            if (destination.IsEmpty)
            {
                return 0;
            }

            Span<Component> components = stackalloc Component[8];
            if (!TryReadComponents(text, components, out var count, exactCount: 0) || count == 0)
            {
                return 0;
            }

            var writeCount = Math.Min(count, destination.Length);
            Span<int> order = stackalloc int[8];
            if (!TryResolveOrder(text, components[..count], writeCount, order))
            {
                for (var i = 0; i < writeCount; i++)
                {
                    order[i] = i;
                }
            }

            for (var i = 0; i < writeCount; i++)
            {
                if (!TryParseComponent(components[order[i]].GetValue(text), out destination[i]))
                {
                    throw new FormatException($"Cannot parse component <{components[order[i]].GetValue(text).ToString()}> in <{text.ToString()}>. Code: StructConverter.ParseValues.");
                }
            }

            return writeCount;
        }
        #endregion

        #region Private helpers
        /// <summary>
        /// Форматирование числовых компонентов в строку.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="values">Компоненты.</param>
        /// <param name="separator">Разделитель компонентов.</param>
        /// <returns>Строка.</returns>
        private static string FormatValues<T>(ReadOnlySpan<T> values, char separator)
            where T : unmanaged, INumber<T>
        {
            EnsureSeparator(separator);

            Span<char> buffer = stackalloc char[128];
            if (TryFormatValues(buffer, out var written, values, separator))
            {
                return new string(buffer[..written]);
            }

            return FormatValuesFallback(values, separator);
        }

        /// <summary>
        /// Форматирование именованных компонентов в строку.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="names">Имена компонентов.</param>
        /// <param name="values">Компоненты.</param>
        /// <param name="separator">Разделитель компонентов.</param>
        /// <returns>Строка.</returns>
        private static string FormatNamedValues<T>(string[] names, ReadOnlySpan<T> values, char separator)
            where T : unmanaged, INumber<T>
        {
            EnsureSeparator(separator);

            var estimated = 8;
            for (var i = 0; i < names.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(names[i]))
                {
                    throw new ArgumentException("Component name cannot be empty. Code: StructConverter.FormatNamedValues.");
                }

                estimated += names[i].Length + 24;
            }

            Span<char> buffer = estimated <= 256 ? stackalloc char[estimated] : new char[estimated];
            if (TryFormatNamedValues(buffer, out var written, names, values, separator))
            {
                return new string(buffer[..written]);
            }

            return FormatNamedValuesFallback(names, values, separator);
        }

        /// <summary>
        /// Попытка форматирования числовых компонентов в буфер символов.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="destination">Буфер назначения.</param>
        /// <param name="charsWritten">Количество записанных символов.</param>
        /// <param name="values">Компоненты.</param>
        /// <param name="separator">Разделитель компонентов.</param>
        /// <returns>Статус успешности форматирования.</returns>
        private static bool TryFormatValues<T>(Span<char> destination, out int charsWritten, ReadOnlySpan<T> values, char separator)
            where T : unmanaged, INumber<T>
        {
            charsWritten = 0;
            if (values.IsEmpty || !IsValidSeparator(separator))
            {
                return false;
            }

            var format = GetFormat<T>();
            var offset = 0;
            for (var i = 0; i < values.Length; i++)
            {
                if (i > 0)
                {
                    if (offset >= destination.Length)
                    {
                        return false;
                    }

                    destination[offset++] = separator;
                }

                if (!values[i].TryFormat(destination.Slice(offset), out var written, format, CultureInfo.InvariantCulture))
                {
                    return false;
                }

                offset += written;
            }

            charsWritten = offset;
            return true;
        }

        /// <summary>
        /// Попытка форматирования именованных компонентов в буфер символов.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="destination">Буфер назначения.</param>
        /// <param name="charsWritten">Количество записанных символов.</param>
        /// <param name="names">Имена компонентов.</param>
        /// <param name="values">Компоненты.</param>
        /// <param name="separator">Разделитель компонентов.</param>
        /// <returns>Статус успешности форматирования.</returns>
        private static bool TryFormatNamedValues<T>(Span<char> destination, out int charsWritten, string[] names, ReadOnlySpan<T> values, char separator)
            where T : unmanaged, INumber<T>
        {
            charsWritten = 0;
            var format = GetFormat<T>();
            var offset = 0;
            for (var i = 0; i < values.Length; i++)
            {
                if (i > 0)
                {
                    if (offset >= destination.Length)
                    {
                        return false;
                    }

                    destination[offset++] = separator;
                }

                var name = names[i].AsSpan();
                if (offset + name.Length + 1 > destination.Length)
                {
                    return false;
                }

                name.CopyTo(destination.Slice(offset));
                offset += name.Length;
                destination[offset++] = '=';

                if (!values[i].TryFormat(destination.Slice(offset), out var written, format, CultureInfo.InvariantCulture))
                {
                    return false;
                }

                offset += written;
            }

            charsWritten = offset;
            return true;
        }

        /// <summary>
        /// Форматирование числовых компонентов в строку с запасным вариантом.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="values">Компоненты.</param>
        /// <param name="separator">Разделитель компонентов.</param>
        /// <returns>Строка.</returns>
        private static string FormatValuesFallback<T>(ReadOnlySpan<T> values, char separator)
            where T : unmanaged, INumber<T>
        {
            var parts = new string[values.Length];
            var formatText = GetFormatText<T>();
            for (var i = 0; i < values.Length; i++)
            {
                parts[i] = values[i].ToString(formatText, CultureInfo.InvariantCulture);
            }

            return string.Join(separator, parts);
        }

        /// <summary>
        /// Форматирование именованных компонентов в строку с запасным вариантом.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="names">Имена компонентов.</param>
        /// <param name="values">Компоненты.</param>
        /// <param name="separator">Разделитель компонентов.</param>
        /// <returns>Строка.</returns>
        private static string FormatNamedValuesFallback<T>(string[] names, ReadOnlySpan<T> values, char separator)
            where T : unmanaged, INumber<T>
        {
            var parts = new string[values.Length];
            var formatText = GetFormatText<T>();
            for (var i = 0; i < values.Length; i++)
            {
                parts[i] = names[i] + "=" + values[i].ToString(formatText, CultureInfo.InvariantCulture);
            }

            return string.Join(separator, parts);
        }

        /// <summary>
        /// Попытка разбора точного количества компонентов.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="text">Текст.</param>
        /// <param name="destination">Буфер назначения.</param>
        /// <returns>Статус успешности разбора.</returns>
        private static bool TryParseExact<T>(string? text, Span<T> destination)
            where T : unmanaged, INumber<T>
        {
            var span = text.AsSpan();
            Span<Component> components = stackalloc Component[4];
            if (!TryReadComponents(span, components, out var count, exactCount: destination.Length) || count != destination.Length)
            {
                return false;
            }

            Span<int> order = stackalloc int[4];
            if (!TryResolveOrder(span, components[..count], destination.Length, order))
            {
                return false;
            }

            for (var i = 0; i < destination.Length; i++)
            {
                if (!TryParseComponent(components[order[i]].GetValue(span), out destination[i]))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Попытка чтения компонентов из текста.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="components">Буфер компонентов.</param>
        /// <param name="count">Количество найденных компонентов.</param>
        /// <param name="exactCount">Требуемое количество компонентов.</param>
        /// <returns>Статус успешности чтения компонентов.</returns>
        private static bool TryReadComponents(ReadOnlySpan<char> text, Span<Component> components, out int count, int exactCount)
        {
            count = 0;
            var start = 0;
            var end = text.Length;
            while (start < end && char.IsWhiteSpace(text[start]))
            {
                start++;
            }

            while (end > start && char.IsWhiteSpace(text[end - 1]))
            {
                end--;
            }

            if (start >= end)
            {
                return false;
            }

            var body = text.Slice(start, end - start);
            var named = body.Contains('=');
            var separator = DetectSeparator(body);
            var pos = start;

            while (pos < end && count < components.Length)
            {
                while (pos < end && char.IsWhiteSpace(text[pos]))
                {
                    pos++;
                }

                if (pos >= end)
                {
                    break;
                }

                var partStart = pos;
                var separatorOffset = text.Slice(pos, end - pos).IndexOf(separator);
                int partEnd;
                if (separatorOffset >= 0)
                {
                    partEnd = pos + separatorOffset;
                    pos = partEnd + 1;
                }
                else
                {
                    partEnd = end;
                    pos = end;
                }

                while (partEnd > partStart && char.IsWhiteSpace(text[partEnd - 1]))
                {
                    partEnd--;
                }

                if (partEnd <= partStart)
                {
                    return false;
                }

                if (named)
                {
                    var part = text.Slice(partStart, partEnd - partStart);
                    var eqIndex = part.IndexOf('=');
                    if (eqIndex <= 0 || eqIndex == part.Length - 1)
                    {
                        return false;
                    }

                    var nameStart = partStart;
                    var nameEnd = partStart + eqIndex;
                    while (nameEnd > nameStart && char.IsWhiteSpace(text[nameEnd - 1]))
                    {
                        nameEnd--;
                    }

                    var valueStart = partStart + eqIndex + 1;
                    var valueEnd = partEnd;
                    while (valueStart < valueEnd && char.IsWhiteSpace(text[valueStart]))
                    {
                        valueStart++;
                    }

                    if (nameEnd <= nameStart || valueStart >= valueEnd)
                    {
                        return false;
                    }

                    components[count++] = new Component(nameStart, nameEnd - nameStart, valueStart, valueEnd - valueStart, true);
                }
                else
                {
                    components[count++] = new Component(0, 0, partStart, partEnd - partStart, false);
                }

                if (exactCount > 0 && count > exactCount)
                {
                    return false;
                }
            }

            if (exactCount > 0)
            {
                return count == exactCount && pos >= end;
            }

            return count > 0;
        }

        /// <summary>
        /// Попытка определения порядка компонентов.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="components">Компоненты.</param>
        /// <param name="expectedCount">Требуемое количество компонентов.</param>
        /// <param name="order">Буфер порядка компонентов.</param>
        /// <returns>Статус успешности определения порядка компонентов.</returns>
        private static bool TryResolveOrder(ReadOnlySpan<char> text, ReadOnlySpan<Component> components, int expectedCount, Span<int> order)
        {
            if (components.Length < expectedCount || expectedCount <= 0)
            {
                return false;
            }

            if (!components[0].Named)
            {
                for (var i = 0; i < expectedCount; i++)
                {
                    order[i] = i;
                }

                return true;
            }

            Span<int> mapped = stackalloc int[4];
            mapped.Fill(-1);
            var allKnown = true;

            for (var i = 0; i < components.Length; i++)
            {
                var nameIndex = MapComponentName(components[i].GetName(text), expectedCount);
                if (nameIndex < 0)
                {
                    allKnown = false;
                    break;
                }

                if (mapped[nameIndex] >= 0)
                {
                    return false;
                }

                mapped[nameIndex] = i;
            }

            if (allKnown)
            {
                for (var i = 0; i < expectedCount; i++)
                {
                    if (mapped[i] < 0)
                    {
                        return false;
                    }

                    order[i] = mapped[i];
                }

                return true;
            }

            for (var i = 0; i < expectedCount; i++)
            {
                order[i] = i;
            }

            return true;
        }

        /// <summary>
        /// Определение индекса компонента по имени.
        /// </summary>
        /// <param name="name">Имя компонента.</param>
        /// <param name="expectedCount">Требуемое количество компонентов.</param>
        /// <returns>Индекс компонента или -1.</returns>
        private static int MapComponentName(ReadOnlySpan<char> name, int expectedCount)
        {
            if (name.Equals("x", StringComparison.OrdinalIgnoreCase) || name.Equals("a", StringComparison.OrdinalIgnoreCase))
            {
                return 0;
            }

            if (name.Equals("y", StringComparison.OrdinalIgnoreCase) || name.Equals("b", StringComparison.OrdinalIgnoreCase))
            {
                return expectedCount >= 2 ? 1 : -1;
            }

            if (name.Equals("z", StringComparison.OrdinalIgnoreCase) || name.Equals("c", StringComparison.OrdinalIgnoreCase))
            {
                return expectedCount >= 3 ? 2 : -1;
            }

            if (name.Equals("w", StringComparison.OrdinalIgnoreCase) || name.Equals("d", StringComparison.OrdinalIgnoreCase))
            {
                return expectedCount >= 4 ? 3 : -1;
            }

            return -1;
        }

        /// <summary>
        /// Попытка разбора одного числового компонента.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="text">Текст.</param>
        /// <param name="value">Значение компонента.</param>
        /// <returns>Статус успешности разбора.</returns>
        private static bool TryParseComponent<T>(ReadOnlySpan<char> text, out T value)
            where T : unmanaged, INumber<T>
        {
            var trimmed = text.Trim();
            if (trimmed.IsEmpty)
            {
                value = T.Zero;
                return false;
            }

            if (T.TryParse(trimmed, GetNumberStyles<T>(), CultureInfo.InvariantCulture, out value))
            {
                return true;
            }

            if (!IsFloatingPointType<T>())
            {
                return false;
            }

            Span<char> buffer = stackalloc char[trimmed.Length];
            if (!TryNormalizeCommaDecimal(trimmed, buffer, out var length))
            {
                return false;
            }

            return T.TryParse(buffer[..length], RealNumberStyles, CultureInfo.InvariantCulture, out value);
        }

        /// <summary>
        /// Попытка нормализации десятичной запятой в точку.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="buffer">Буфер назначения.</param>
        /// <param name="length">Длина нормализованного текста.</param>
        /// <returns>Статус успешности нормализации.</returns>
        private static bool TryNormalizeCommaDecimal(ReadOnlySpan<char> text, Span<char> buffer, out int length)
        {
            length = 0;
            if (text.Contains('.') || !text.Contains(','))
            {
                return false;
            }

            var commaCount = 0;
            for (var i = 0; i < text.Length; i++)
            {
                if (text[i] == ',')
                {
                    commaCount++;
                }
            }

            if (commaCount != 1 || buffer.Length < text.Length)
            {
                return false;
            }

            text.CopyTo(buffer);
            for (var i = 0; i < text.Length; i++)
            {
                if (buffer[i] == ',')
                {
                    buffer[i] = '.';
                    break;
                }
            }

            length = text.Length;
            return true;
        }

        /// <summary>
        /// Получение формата записи компонента.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <returns>Формат записи.</returns>
        private static ReadOnlySpan<char> GetFormat<T>()
            where T : unmanaged, INumber<T>
        {
            if (typeof(T) == typeof(float))
            {
                return "G9";
            }

            if (typeof(T) == typeof(double))
            {
                return "G17";
            }

            return default;
        }

        /// <summary>
        /// Получение текстового формата записи компонента.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <returns>Формат записи или <see langword="null"/>.</returns>
        private static string? GetFormatText<T>()
            where T : unmanaged, INumber<T>
        {
            var format = GetFormat<T>();
            return format.IsEmpty ? null : format.ToString();
        }

        /// <summary>
        /// Получение стиля разбора компонента.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <returns>Стиль разбора числа.</returns>
        private static NumberStyles GetNumberStyles<T>()
            where T : unmanaged, INumber<T>
        {
            return IsFloatingPointType<T>() ? RealNumberStyles : IntegerNumberStyles;
        }

        /// <summary>
        /// Проверка, является ли тип компонентом с плавающей точкой.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <returns>Статус проверки.</returns>
        private static bool IsFloatingPointType<T>()
            where T : unmanaged, INumber<T>
        {
            return typeof(T) == typeof(float)
                   || typeof(T) == typeof(double)
                   || typeof(T) == typeof(decimal)
                   || typeof(T) == typeof(Half);
        }

        /// <summary>
        /// Определение разделителя компонентов.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <returns>Разделитель.</returns>
        private static char DetectSeparator(ReadOnlySpan<char> text)
        {
            return text.Contains(DefaultSeparator) ? DefaultSeparator : CommaSeparator;
        }

        /// <summary>
        /// Проверка, является ли разделитель допустимым.
        /// </summary>
        /// <param name="separator">Разделитель.</param>
        /// <returns>Статус проверки.</returns>
        private static bool IsValidSeparator(char separator)
        {
            return separator is DefaultSeparator or CommaSeparator;
        }

        /// <summary>
        /// Убеждение в том, что разделитель допустим.
        /// </summary>
        /// <param name="separator">Разделитель.</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если разделитель не допустим.</exception>
        private static void EnsureSeparator(char separator)
        {
            if (!IsValidSeparator(separator))
            {
                throw new ArgumentOutOfRangeException(nameof(separator), separator, "Separator must be ';' or ','. Code: StructConverter.EnsureSeparator.");
            }
        }

        /// <summary>
        /// Создание исключения формата при разборе компонента.
        /// </summary>
        /// <param name="text">Текст.</param>
        /// <param name="count">Количество компонентов.</param>
        /// <param name="code">Код ошибки.</param>
        /// <returns>Исключение формата.</returns>
        private static FormatException CreateParseException(string? text, int count, string code)
        {
            return new FormatException($"Cannot parse <{text ?? "null"}> as a {count}-component numeric value. Code: {code}.");
        }
        #endregion
    }
    /**@}*/
}
