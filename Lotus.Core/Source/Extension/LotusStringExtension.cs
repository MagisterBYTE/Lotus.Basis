using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Text;

namespace Lotus.Core
{
    /** \addtogroup CoreExtension
    *@{*/
    /// <summary>
    /// Компаратор для сортировки списка файлов и директорий.
    /// </summary>
    /// <remarks>
    /// Файлы (с расширением) располагаются выше директорий (без расширения), внутри групп — по длине и лексикографически.
    /// </remarks>
    public class CFileNameComparer : Comparer<string>
    {
        #region IComparer methods
        /// <summary>
        /// Сравнение строк для упорядочивания.
        /// </summary>
        /// <param name="x">Первая строка.</param>
        /// <param name="y">Вторая строка.</param>
        /// <returns>Статус сравнения строк.</returns>
        public override int Compare(string? x, string? y)
        {
            if (ReferenceEquals(x, y))
            {
                return 0;
            }
            if (string.IsNullOrEmpty(x))
            {
                return -1;
            }
            if (string.IsNullOrEmpty(y))
            {
                return 1;
            }

            var hasExtX = Path.HasExtension(x);
            var hasExtY = Path.HasExtension(y);

            if (hasExtX != hasExtY)
            {
                return hasExtX ? -1 : 1;
            }

            var lengthDiff = x.Length.CompareTo(y.Length);
            return lengthDiff != 0 ? lengthDiff : string.CompareOrdinal(x, y);
        }
        #endregion
    }

    /// <summary>
    /// Статический класс, реализующий методы расширений строкового типа для .NET 10.
    /// </summary>
    public static class XStringExtension
    {
        #region Fields
        /// <summary>
        /// Формат предоставления десятичных чисел с точкой в качестве разделителя.
        /// </summary>
        public static readonly NumberFormatInfo NumberFormatInfo = new()
        {
            NumberDecimalSeparator = "."
        };

        /// <summary>
        /// Векторизованный набор символов точки и запятой для SIMD-поиска.
        /// </summary>
        private static readonly SearchValues<char> DotOrCommaValues = SearchValues.Create(['.', ',']);
        #endregion

        #region Check methods
        /// <summary>
        /// Проверка на нулевое значение строки.
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Статус нулевого значения строки.</returns>
        public static bool IsNull([NotNullWhen(false)] this string? str)
        {
            return str is null;
        }

        /// <summary>
        /// Проверка на существование данных строки (не <see langword="null"/> и не пустая строка).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Статус существования данных строки.</returns>
        public static bool IsExists([NotNullWhen(true)] this string? str)
        {
            return !string.IsNullOrEmpty(str);
        }

        /// <summary>
        /// Проверка на содержание в строке символов основной латиницы (U+0000..U+007F).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Статус наличия символов латиницы.</returns>
        public static bool IsLatinSymbols(this string? str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return false;
            }

            var span = str.AsSpan();
            for (var i = 0; i < span.Length; i++)
            {
                // Блок Unicode Basic Latin: U+0000..U+007F (полный аналог \p{IsBasicLatin})
                if (span[i] <= '\u007F')
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Проверка на содержание в строке символов кириллицы (U+0400..U+04FF).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Статус наличия символов кириллицы.</returns>
        public static bool IsCyrillicSymbols(this string? str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return false;
            }

            var span = str.AsSpan();
            for (var i = 0; i < span.Length; i++)
            {
                // Блок Unicode Cyrillic: U+0400..U+04FF (полный аналог \p{IsCyrillic})
                var ch = span[i];
                if (ch >= '\u0400' && ch <= '\u04FF')
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Проверка на содержание в строке буквенных символов.
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Статус наличия букв.</returns>
        public static bool IsLetterSymbols(this string? str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return false;
            }

            for (var i = 0; i < str.Length; i++)
            {
                if (char.IsLetter(str[i]))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Проверка на содержание в строке символа запятой или точки.
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Статус наличия символов запятой или точки.</returns>
        public static bool IsDotOrCommaSymbols(this string? str)
        {
            return !string.IsNullOrEmpty(str) && str.AsSpan().ContainsAny(DotOrCommaValues);
        }
        #endregion

        #region Equal methods
        /// <summary>
        /// Проверка на равенство строк с учётом регистра (<see cref="StringComparison.Ordinal"/>).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="other">Сравниваемая строка.</param>
        /// <returns>Статус равенства строк.</returns>
        public static bool Equal(this string? str, string? other)
        {
            return string.Equals(str, other, StringComparison.Ordinal);
        }

        /// <summary>
        /// Проверка на равенство строк без учёта регистра (<see cref="StringComparison.OrdinalIgnoreCase"/>).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="other">Сравниваемая строка.</param>
        /// <returns>Статус равенства строк.</returns>
        public static bool EqualIgnoreCase(this string? str, string? other)
        {
            return string.Equals(str, other, StringComparison.OrdinalIgnoreCase);
        }
        #endregion

        #region Convert methods
        /// <summary>
        /// Конвертация в целочисленный тип (<see cref="int"/>).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="defaultValue">Значение по умолчанию, если преобразовать не удалось.</param>
        /// <returns>Число.</returns>
        public static int ToInt(this string? str, int defaultValue = 0)
        {
            return XNumberConverter.ParseInt(str, defaultValue);
        }

        /// <summary>
        /// Конвертация в целочисленный тип (<see cref="long"/>).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="defaultValue">Значение по умолчанию, если преобразовать не удалось.</param>
        /// <returns>Число.</returns>
        public static long ToLong(this string? str, long defaultValue = 0)
        {
            return XNumberConverter.ParseLong(str, defaultValue);
        }

        /// <summary>
        /// Конвертация в вещественный тип (<see cref="float"/>).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Число.</returns>
        public static float ToFloat(this string? str)
        {
            return XNumberConverter.ParseSingle(str!);
        }

        /// <summary>
        /// Конвертация в вещественный тип двойной точности (<see cref="double"/>).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="defaultValue">Значение по умолчанию, если преобразовать не удалось.</param>
        /// <returns>Число.</returns>
        public static double ToDouble(this string? str, double defaultValue = 0)
        {
            return XNumberConverter.ParseDouble(str, defaultValue);
        }

        /// <summary>
        /// Конвертация в десятичный тип (<see cref="decimal"/>).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="defaultValue">Значение по умолчанию, если преобразовать не удалось.</param>
        /// <returns>Число.</returns>
        public static decimal ToDecimal(this string? str, decimal defaultValue = 0)
        {
            return XNumberConverter.ParseDecimal(str, defaultValue);
        }

        /// <summary>
        /// Быстрая конвертация в вещественный тип (<see cref="float"/>) без выброса исключений.
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="defaultValue">Значение по умолчанию при некорректной строке.</param>
        /// <returns>Распознанное число или <paramref name="defaultValue"/>.</returns>
        public static float ToFloatUnchecked(this string? str, float defaultValue = 0f)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return defaultValue;
            }

            return float.TryParse(str.AsSpan().Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result)
                ? result
                : defaultValue;
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конвертация строки в цвет. Формат строки "RRGGBB" или "#RRGGBB".
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Цвет.</returns>
        public static UnityEngine.Color ToColor24(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return UnityEngine.Color.black;
            }

            var span = str.AsSpan().Trim();
            if (span.StartsWith('#'))
            {
                span = span[1..];
            }

            if (span.Length > 6)
            {
                span = span[..6];
            }

            if (int.TryParse(span, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var data))
            {
                return new UnityEngine.Color(
                    ((data >> 16) & 0xff) / 255f,
                    ((data >> 8) & 0xff) / 255f,
                    (data & 0xff) / 255f,
                    1f);
            }

            return UnityEngine.Color.black;
        }

        /// <summary>
        /// Конвертация строки в цвет. Формат строки "RRGGBBAA" или "#RRGGBBAA".
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Цвет.</returns>
        public static UnityEngine.Color ToColor32(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return UnityEngine.Color.black;
            }

            var span = str.AsSpan().Trim();
            if (span.StartsWith('#'))
            {
                span = span[1..];
            }

            if (span.Length > 8)
            {
                span = span[..8];
            }

            if (uint.TryParse(span, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var data))
            {
                return new UnityEngine.Color(
                    ((data >> 24) & 0xff) / 255f,
                    ((data >> 16) & 0xff) / 255f,
                    ((data >> 8) & 0xff) / 255f,
                    (data & 0xff) / 255f);
            }

            return UnityEngine.Color.black;
        }
#endif
        #endregion

        #region Transform methods
        /// <summary>
        /// Преобразование к вертикальной конфигурации строки (разделение символов символом <c>'\n'</c>).
        /// </summary>
        /// <param name="str">Исходная строка.</param>
        /// <returns>Модифицированная строка.</returns>
        public static string GetVerticalCopy(this string str)
        {
            ArgumentNullException.ThrowIfNull(str);

            if (str.Length <= 1)
            {
                return str;
            }

            return string.Create(str.Length * 2 - 1, str, static (dest, src) =>
            {
                for (var i = 0; i < src.Length - 1; i++)
                {
                    dest[i * 2] = src[i];
                    dest[i * 2 + 1] = '\n';
                }
                dest[^1] = src[^1];
            });
        }

        /// <summary>
        /// Изменение порядка символов в строке на обратный за одну аллокацию.
        /// </summary>
        /// <param name="str">Исходная строка.</param>
        /// <returns>Модифицированная строка.</returns>
        public static string GetReverseCopy(this string str)
        {
            ArgumentNullException.ThrowIfNull(str);

            if (str.Length <= 1)
            {
                return str;
            }

            return string.Create(str.Length, str, static (dest, src) =>
            {
                src.AsSpan().CopyTo(dest);
                dest.Reverse();
            });
        }

        /// <summary>
        /// Вставка определённого количества символов в указанную позицию строки.
        /// </summary>
        /// <param name="str">Исходная строка.</param>
        /// <param name="symbol">Символ для вставки.</param>
        /// <param name="index">Позиция вставки.</param>
        /// <param name="count">Количество символов.</param>
        /// <returns>Модифицированная строка.</returns>
        public static string InsertSymbols(this string str, char symbol, int index, int count = 1)
        {
            ArgumentNullException.ThrowIfNull(str);
            return count <= 0 ? str : str.Insert(index, new string(symbol, count));
        }

        /// <summary>
        /// Установка фиксированной длины строки (обрезка или дополнение символом <paramref name="symbol"/>).
        /// </summary>
        /// <param name="str">Исходная строка.</param>
        /// <param name="length">Требуемая длина строки.</param>
        /// <param name="symbol">Символ для заполнения.</param>
        /// <returns>Модифицированная строка.</returns>
        public static string SetLength(this string str, int length, char symbol)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentOutOfRangeException.ThrowIfNegative(length);

            if (str.Length > length)
            {
                return str[..length];
            }

            if (str.Length < length)
            {
                return str.PadRight(length, symbol);
            }

            return str;
        }

        /// <summary>
        /// Установка визуальной длины строки с учётом ширины знака табуляции (<paramref name="tabWidth"/>).
        /// </summary>
        /// <param name="str">Исходная строка.</param>
        /// <param name="length">Требуемая визуальная длина строки.</param>
        /// <param name="symbol">Символ для заполнения.</param>
        /// <param name="tabWidth">Визуальная ширина одной табуляции в символах (по умолчанию 4).</param>
        /// <returns>Модифицированная строка.</returns>
        public static string SetLengthTabs(this string str, int length, char symbol, int tabWidth = 4)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentOutOfRangeException.ThrowIfNegative(length);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tabWidth);

            var visualLength = 0;
            var cutIndex = str.Length;

            for (var i = 0; i < str.Length; i++)
            {
                var charWidth = str[i] == '\t' ? tabWidth : 1;
                if (visualLength + charWidth > length)
                {
                    cutIndex = i;
                    break;
                }
                visualLength += charWidth;
            }

            if (cutIndex < str.Length)
            {
                var truncated = str[..cutIndex];
                var remainingPad = length - visualLength;
                return remainingPad > 0 ? truncated + new string(symbol, remainingPad) : truncated;
            }

            if (visualLength < length)
            {
                return str + new string(symbol, length - visualLength);
            }

            return str;
        }
        #endregion

        #region Calc methods
        /// <summary>
        /// Получение количества указанных символов в строке.
        /// </summary>
        /// <param name="str">Исходная строка.</param>
        /// <param name="symbol">Искомый символ.</param>
        /// <returns>Количество символов.</returns>
        public static int GetCountSymbol(this string? str, char symbol)
        {
            if (string.IsNullOrEmpty(str))
            {
                return 0;
            }

            return str.AsSpan().Count(symbol);
        }

        /// <summary>
        /// Получение количества символов новой линии (<c>'\n'</c>).
        /// </summary>
        /// <param name="str">Исходная строка.</param>
        /// <returns>Количество символов новой линии.</returns>
        public static int GetCountNewLine(this string? str)
        {
            return str.GetCountSymbol('\n');
        }

        /// <summary>
        /// Получение количества символов табуляции (<c>'\t'</c>).
        /// </summary>
        /// <param name="str">Исходная строка.</param>
        /// <returns>Количество символов табуляции.</returns>
        public static int GetCountTab(this string? str)
        {
            return str.GetCountSymbol('\t');
        }
        #endregion

        #region Find methods
        /// <summary>
        /// Проверка вхождения подстроки с указанным режимом сравнения.
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="check">Искомая строка.</param>
        /// <param name="comparer">Режим сравнения.</param>
        /// <returns>Статус вхождения.</returns>
        public static bool Contains(this string str, string check, StringComparison comparer)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentNullException.ThrowIfNull(check);

            return str.IndexOf(check, comparer) >= 0;
        }

        /// <summary>
        /// Поиск первого вхождения в строку любой подстроки из списка.
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="list">Список искомых строк.</param>
        /// <param name="comparison">Режим сравнения (по умолчанию <see cref="StringComparison.Ordinal"/>).</param>
        /// <returns>Минимальная позиция вхождения или <c>-1</c>, если ничего не найдено.</returns>
        public static int IndexOf(this string str, IList<string> list, StringComparison comparison = StringComparison.Ordinal)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentNullException.ThrowIfNull(list);

            for (var i = 0; i < list.Count; i++)
            {
                var result = str.IndexOf(list[i], comparison);
                if (result > -1)
                {
                    return result;
                }
            }

            return -1;
        }

        /// <summary>
        /// Проверка соответствия строки условию поиска с учётом регистра (<see cref="StringComparison.Ordinal"/>).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="check">Искомая строка.</param>
        /// <param name="searchOption">Опции поиска строки.</param>
        /// <returns>Статус соответствия.</returns>
        public static bool FindFromSearchOption(this string str, string check, TStringSearchOption searchOption)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentNullException.ThrowIfNull(check);

            return searchOption switch
            {
                TStringSearchOption.Start => str.StartsWith(check, StringComparison.Ordinal),
                TStringSearchOption.End => str.EndsWith(check, StringComparison.Ordinal),
                TStringSearchOption.Contains => str.Contains(check, StringComparison.Ordinal),
                TStringSearchOption.Equal => string.Equals(str, check, StringComparison.Ordinal),
                _ => false
            };
        }

        /// <summary>
        /// Проверка соответствия строки условию поиска без учёта регистра (<see cref="StringComparison.OrdinalIgnoreCase"/>).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="check">Искомая строка.</param>
        /// <param name="searchOption">Опции поиска строки.</param>
        /// <returns>Статус соответствия.</returns>
        public static bool FindFromSearchOptionIgnoreCase(this string str, string check, TStringSearchOption searchOption)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentNullException.ThrowIfNull(check);

            return searchOption switch
            {
                TStringSearchOption.Start => str.StartsWith(check, StringComparison.OrdinalIgnoreCase),
                TStringSearchOption.End => str.EndsWith(check, StringComparison.OrdinalIgnoreCase),
                TStringSearchOption.Contains => str.Contains(check, StringComparison.OrdinalIgnoreCase),
                TStringSearchOption.Equal => string.Equals(str, check, StringComparison.OrdinalIgnoreCase),
                _ => false
            };
        }
        #endregion

        #region Remove methods
        /// <summary>
        /// Удаление символов от начала до первого совпадения указанной подстроки (не включая её).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="what">Заданная строка.</param>
        /// <returns>Модифицированная строка.</returns>
        public static string RemoveTo(this string str, string what)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentNullException.ThrowIfNull(what);

            var index = str.IndexOf(what, StringComparison.Ordinal);
            return index > -1 ? str[index..] : str;
        }

        /// <summary>
        /// Удаление символов от начала до первого совпадения указанной подстроки включительно.
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="what">Заданная строка.</param>
        /// <returns>Модифицированная строка.</returns>
        public static string RemoveToWith(this string str, string what)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentNullException.ThrowIfNull(what);

            var index = str.IndexOf(what, StringComparison.Ordinal);
            return index > -1 ? str[(index + what.Length)..] : str;
        }

        /// <summary>
        /// Удаление символов после конца первого совпадения указанной подстроки.
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="what">Заданная строка.</param>
        /// <returns>Модифицированная строка.</returns>
        public static string RemoveFrom(this string str, string what)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentNullException.ThrowIfNull(what);

            var index = str.IndexOf(what, StringComparison.Ordinal);
            return index > -1 ? str[..(index + what.Length)] : str;
        }

        /// <summary>
        /// Удаление первого совпадения указанной подстроки из исходной строки.
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="what">Заданная строка.</param>
        /// <returns>Модифицированная строка.</returns>
        public static string RemoveFirstMatch(this string str, string what)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentNullException.ThrowIfNull(what);

            var index = str.IndexOf(what, StringComparison.Ordinal);
            return index > -1 ? str.Remove(index, what.Length) : str;
        }

        /// <summary>
        /// Удаление последнего совпадения заданной подстроки из исходной строки.
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="what">Заданная строка.</param>
        /// <returns>Модифицированная строка.</returns>
        public static string RemoveLastMatch(this string str, string what)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentNullException.ThrowIfNull(what);

            var index = str.LastIndexOf(what, StringComparison.Ordinal);
            return index > -1 ? str.Remove(index, what.Length) : str;
        }

        /// <summary>
        /// Удаление расширения файла из исходной строки (по последней точке).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Модифицированная строка.</returns>
        public static string RemoveExtension(this string str)
        {
            ArgumentNullException.ThrowIfNull(str);

            var index = str.LastIndexOf('.');
            return index > -1 ? str[..index] : str;
        }

        /// <summary>
        /// Удаление из строки массива токенов.
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="tokens">Массив токенов.</param>
        /// <returns>Модифицированная строка.</returns>
        public static string RemoveTokens(this string str, params ReadOnlySpan<string> tokens)
        {
            ArgumentNullException.ThrowIfNull(str);

            var result = str;
            for (var i = 0; i < tokens.Length; i++)
            {
                if (!string.IsNullOrEmpty(tokens[i]))
                {
                    result = result.Replace(tokens[i], string.Empty, StringComparison.Ordinal);
                }
            }

            return result;
        }

        /// <summary>
        /// Удаление всех символов между указанными ограничителями (оставляя сами ограничители).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="left">Ограничитель слева.</param>
        /// <param name="right">Ограничитель справа.</param>
        /// <returns>Модифицированная строка.</returns>
        public static string RemoveAllBetweenSymbol(this string str, char left, char right)
        {
            ArgumentNullException.ThrowIfNull(str);

            if (str.Length == 0)
            {
                return str;
            }

            var builder = new StringBuilder(str.Length);
            var inside = false;

            for (var i = 0; i < str.Length; i++)
            {
                var ch = str[i];
                if (!inside)
                {
                    builder.Append(ch);
                    if (ch == left)
                    {
                        inside = true;
                    }
                }
                else if (ch == right)
                {
                    inside = false;
                    builder.Append(ch);
                }
            }

            return builder.ToString();
        }

        /// <summary>
        /// Удаление всех символов между указанными ограничителями вместе с самими ограничителями.
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="left">Ограничитель слева.</param>
        /// <param name="right">Ограничитель справа.</param>
        /// <returns>Модифицированная строка.</returns>
        public static string RemoveAllBetweenSymbolWithSymbols(this string str, char left, char right)
        {
            ArgumentNullException.ThrowIfNull(str);

            if (str.Length == 0)
            {
                return str;
            }

            var builder = new StringBuilder(str.Length);
            var inside = false;

            for (var i = 0; i < str.Length; i++)
            {
                var ch = str[i];
                if (!inside)
                {
                    if (ch == left)
                    {
                        inside = true;
                    }
                    else
                    {
                        builder.Append(ch);
                    }
                }
                else if (ch == right)
                {
                    inside = false;
                }
            }

            return builder.ToString();
        }

        /// <summary>
        /// Удаление вхождения строки с указанными опциями поиска.
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="check">Искомая строка.</param>
        /// <param name="searchOption">Опции поиска строки.</param>
        /// <returns>Модифицированная строка.</returns>
        public static string RemoveFromSearchOption(this string str, string check, TStringSearchOption searchOption)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentNullException.ThrowIfNull(check);

            switch (searchOption)
            {
                case TStringSearchOption.Start:
                    return str.StartsWith(check, StringComparison.Ordinal) ? str[check.Length..] : str;

                case TStringSearchOption.End:
                    return str.EndsWith(check, StringComparison.Ordinal) ? str[..^check.Length] : str;

                case TStringSearchOption.Contains:
                    {
                        var index = str.IndexOf(check, StringComparison.Ordinal);
                        return index > -1 ? str.Remove(index, check.Length) : str;
                    }

                case TStringSearchOption.Equal:
                    return string.Equals(str, check, StringComparison.Ordinal) ? string.Empty : str;

                default:
                    return str;
            }
        }
        #endregion

        #region Extract methods
        /// <summary>
        /// Получение подстроки от начала до первого вхождения указанной строки.
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="what">Заданная строка.</param>
        /// <param name="include">Включать ли заданную строку в результат.</param>
        /// <returns>Найденная подстрока или исходная строка.</returns>
        public static string SubstringTo(this string str, string what, bool include)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentNullException.ThrowIfNull(what);

            var index = str.IndexOf(what, StringComparison.Ordinal);
            if (index > -1)
            {
                return include ? str[..(index + what.Length)] : str[..index];
            }

            return str;
        }

        /// <summary>
        /// Получение подстроки от первого вхождения указанной строки и до конца строки.
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="what">Заданная строка.</param>
        /// <param name="include">Включать ли заданную строку в результат.</param>
        /// <returns>Найденная подстрока или исходная строка.</returns>
        public static string SubstringFrom(this string str, string what, bool include)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentNullException.ThrowIfNull(what);

            var index = str.IndexOf(what, StringComparison.Ordinal);
            if (index > -1)
            {
                return include ? str[index..] : str[(index + what.Length)..];
            }

            return str;
        }

        /// <summary>
        /// Извлечение первого целого числа из строки (поиск от начала).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="defaultValue">Значение по умолчанию, если число не найдено.</param>
        /// <returns>Найденное число или <paramref name="defaultValue"/>.</returns>
        public static int ExtractNumberFirst(this string? str, int defaultValue = -1)
        {
            if (string.IsNullOrEmpty(str))
            {
                return defaultValue;
            }

            var span = str.AsSpan();
            var start = -1;
            var end = -1;

            for (var i = 0; i < span.Length; i++)
            {
                if (char.IsAsciiDigit(span[i]))
                {
                    if (start == -1)
                    {
                        start = i;
                    }
                    end = i + 1;
                }
                else if (start != -1)
                {
                    break;
                }
            }

            if (start == -1)
            {
                return defaultValue;
            }

            return int.TryParse(span[start..end], NumberStyles.None, CultureInfo.InvariantCulture, out var result)
                ? result
                : defaultValue;
        }

        /// <summary>
        /// Извлечение последнего целого числа из строки (поиск от конца).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="defaultValue">Значение по умолчанию, если число не найдено.</param>
        /// <returns>Найденное число или <paramref name="defaultValue"/>.</returns>
        public static int ExtractNumberLast(this string? str, int defaultValue = -1)
        {
            if (string.IsNullOrEmpty(str))
            {
                return defaultValue;
            }

            var span = str.AsSpan();
            var end = -1;
            var start = -1;

            for (var i = span.Length - 1; i >= 0; i--)
            {
                if (char.IsAsciiDigit(span[i]))
                {
                    if (end == -1)
                    {
                        end = i + 1;
                    }
                    start = i;
                }
                else if (end != -1)
                {
                    break;
                }
            }

            if (start == -1)
            {
                return defaultValue;
            }

            return int.TryParse(span[start..end], NumberStyles.None, CultureInfo.InvariantCulture, out var result)
                ? result
                : defaultValue;
        }

        /// <summary>
        /// Извлечение подстроки, заключённой между <paramref name="begin"/> и <paramref name="end"/> (поиск от начала).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="begin">Начальный маркер.</param>
        /// <param name="end">Конечный маркер.</param>
        /// <returns>Извлечённая строка или <see cref="string.Empty"/>.</returns>
        public static string ExtractStringFirst(this string str, string begin, string end)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentNullException.ThrowIfNull(begin);
            ArgumentNullException.ThrowIfNull(end);

            var posBegin = str.IndexOf(begin, StringComparison.Ordinal);
            if (posBegin > -1)
            {
                var start = posBegin + begin.Length;
                var posEnd = str.IndexOf(end, start, StringComparison.Ordinal);
                if (posEnd > start)
                {
                    return str[start..posEnd];
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// Извлечение последней подстроки, заключённой между <paramref name="begin"/> и <paramref name="end"/> (поиск от конца).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="begin">Начальный маркер.</param>
        /// <param name="end">Конечный маркер.</param>
        /// <returns>Извлечённая строка или <see cref="string.Empty"/>.</returns>
        public static string ExtractStringLast(this string str, string begin, string end)
        {
            ArgumentNullException.ThrowIfNull(str);
            ArgumentNullException.ThrowIfNull(begin);
            ArgumentNullException.ThrowIfNull(end);

            var posEnd = str.LastIndexOf(end, StringComparison.Ordinal);
            if (posEnd <= 0)
            {
                return string.Empty;
            }

            var posBegin = str.LastIndexOf(begin, posEnd - 1, StringComparison.Ordinal);
            if (posBegin > -1)
            {
                var start = posBegin + begin.Length;
                if (posEnd > start)
                {
                    return str[start..posEnd];
                }
            }

            return string.Empty;
        }
        #endregion

        #region Word methods
        /// <summary>
        /// Преобразование первой буквы строки в верхний регистр (<c>value => Value</c>).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Преобразованная строка.</returns>
        public static string ToWordUpper(this string str)
        {
            ArgumentNullException.ThrowIfNull(str);

            for (var i = 0; i < str.Length; i++)
            {
                if (char.IsLetter(str[i]))
                {
                    var upper = char.ToUpperInvariant(str[i]);
                    if (upper == str[i])
                    {
                        return str;
                    }

                    return string.Create(str.Length, (str, i, upper), static (dest, state) =>
                    {
                        state.str.AsSpan().CopyTo(dest);
                        dest[state.i] = state.upper;
                    });
                }
            }

            return str;
        }

        /// <summary>
        /// Преобразование первой буквы строки в нижний регистр (<c>Value => value</c>).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Преобразованная строка.</returns>
        public static string ToWordLower(this string str)
        {
            ArgumentNullException.ThrowIfNull(str);

            for (var i = 0; i < str.Length; i++)
            {
                if (char.IsLetter(str[i]))
                {
                    var lower = char.ToLowerInvariant(str[i]);
                    if (lower == str[i])
                    {
                        return str;
                    }

                    return string.Create(str.Length, (str, i, lower), static (dest, state) =>
                    {
                        state.str.AsSpan().CopyTo(dest);
                        dest[state.i] = state.lower;
                    });
                }
            }

            return str;
        }

        /// <summary>
        /// Преобразование строки к допустимому имени переменной (удаление пробелов).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Преобразованная строка.</returns>
        public static string ToVarName(this string str)
        {
            ArgumentNullException.ThrowIfNull(str);
            return str.Replace(" ", string.Empty, StringComparison.Ordinal);
        }

        /// <summary>
        /// Преобразование строки из <c>SNAKE_CASE</c> в <c>PascalCase</c> (<c>MY_INT_VALUE => MyIntValue</c>).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Преобразованная строка.</returns>
        public static string ToTitleCase(this string str)
        {
            ArgumentNullException.ThrowIfNull(str);

            if (str.Length == 0)
            {
                return str;
            }

            var builder = new StringBuilder(str.Length);
            var makeUpper = true;

            for (var i = 0; i < str.Length; i++)
            {
                var current = str[i];
                if (current == '_')
                {
                    makeUpper = true;
                    continue;
                }

                builder.Append(makeUpper ? char.ToUpperInvariant(current) : char.ToLowerInvariant(current));
                makeUpper = false;
            }

            return builder.ToString();
        }

        /// <summary>
        /// Преобразование строки из <c>PascalCase</c>/<c>camelCase</c> в <c>UPPER_SNAKE_CASE</c> (<c>MyIntValue => MY_INT_VALUE</c>).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Преобразованная строка.</returns>
        public static string ToConstCase(this string str)
        {
            ArgumentNullException.ThrowIfNull(str);

            if (str.Length == 0)
            {
                return str;
            }

            var builder = new StringBuilder(str.Length + 4);
            for (var i = 0; i < str.Length; i++)
            {
                var current = str[i];
                if (current == ' ')
                {
                    continue;
                }

                if (char.IsUpper(current))
                {
                    if (i > 0 && (char.IsLower(str[i - 1]) || str[i - 1] == ' '))
                    {
                        builder.Append('_');
                    }
                    builder.Append(current);
                }
                else
                {
                    builder.Append(char.ToUpperInvariant(current));
                }
            }

            return builder.ToString();
        }

        /// <summary>
        /// Преобразование строки к заглавным первым буквам каждого слова (<c>"tHiS is a sTring TesT" -> "This Is A String Test"</c>).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Преобразованная строка.</returns>
        public static string ToProperCase(this string str)
        {
            ArgumentNullException.ThrowIfNull(str);
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(str.ToLower(CultureInfo.CurrentCulture));
        }

        /// <summary>
        /// Разделение <c>camelCase</c>/<c>PascalCase</c> пробелами (<c>"thisIsCamelCase" -> "this Is Camel Case"</c>, <c>"XMLParser" -> "XML Parser"</c>).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Преобразованная строка.</returns>
        public static string SplitCamelCase(this string str)
        {
            ArgumentNullException.ThrowIfNull(str);

            if (str.Length <= 1)
            {
                return str;
            }

            // 1. Считаем точное количество пробелов для вставки (аналог "([a-z](?=[A-Z])|[A-Z](?=[A-Z][a-z]))")
            var span = str.AsSpan();
            var spaceCount = 0;

            for (var i = 0; i < span.Length - 1; i++)
            {
                var curr = span[i];
                var next = span[i + 1];

                var isLowerBeforeUpper = char.IsAsciiLetterLower(curr) && char.IsAsciiLetterUpper(next);
                var isAcronymEnd = i + 2 < span.Length
                                   && char.IsAsciiLetterUpper(curr)
                                   && char.IsAsciiLetterUpper(next)
                                   && char.IsAsciiLetterLower(span[i + 2]);

                if (isLowerBeforeUpper || isAcronymEnd)
                {
                    spaceCount++;
                }
            }

            if (spaceCount == 0)
            {
                return str;
            }

            // 2. Формируем итоговую строку за одну аллокацию без Regex
            return string.Create(str.Length + spaceCount, str, static (dest, src) =>
            {
                var s = src.AsSpan();
                var writeIndex = 0;

                for (var i = 0; i < s.Length; i++)
                {
                    var curr = s[i];
                    dest[writeIndex++] = curr;

                    if (i < s.Length - 1)
                    {
                        var next = s[i + 1];
                        var isLowerBeforeUpper = char.IsAsciiLetterLower(curr) && char.IsAsciiLetterUpper(next);
                        var isAcronymEnd = i + 2 < s.Length
                                           && char.IsAsciiLetterUpper(curr)
                                           && char.IsAsciiLetterUpper(next)
                                           && char.IsAsciiLetterLower(s[i + 2]);

                        if (isLowerBeforeUpper || isAcronymEnd)
                        {
                            dest[writeIndex++] = ' ';
                        }
                    }
                }
            });
        }

        /// <summary>
        /// Разделение <c>camelCase</c>/<c>PascalCase</c> пробелами с переводом первой буквы в верхний регистр
        /// (<c>"thisIsCamelCase" -> "This Is Camel Case"</c>).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Преобразованная строка.</returns>
        public static string SplitPascalCase(this string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return str;
            }

            return str.SplitCamelCase().ToWordUpper();
        }

        /// <summary>
        /// Разбивка строки на токены по словам, начинающимся с заглавной буквы.
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Список токенов.</returns>
        public static List<string> SplitToTokensFromWord(this string str)
        {
            ArgumentNullException.ThrowIfNull(str);

            var tokens = new List<string>();
            if (str.Length == 0)
            {
                return tokens;
            }

            var start = 0;
            for (var i = 1; i < str.Length; i++)
            {
                if (char.IsUpper(str[i]))
                {
                    tokens.Add(str[start..i]);
                    start = i;
                }
            }

            tokens.Add(str[start..]);
            return tokens;
        }

        /// <summary>
        /// Объединение последовательных элементов списка токенов, совпадающих с переданной последовательностью <paramref name="sequence"/>.
        /// </summary>
        /// <param name="tokens">Список токенов.</param>
        /// <param name="sequence">Последовательность токенов для объединения (минимум 2 элемента).</param>
        public static void JoinTokens(this List<string> tokens, params string[] sequence)
        {
            ArgumentNullException.ThrowIfNull(tokens);

            if (sequence == null || sequence.Length < 2 || tokens.Count < sequence.Length)
            {
                return;
            }

            for (var i = 0; i <= tokens.Count - sequence.Length; i++)
            {
                var matched = true;
                for (var j = 0; j < sequence.Length; j++)
                {
                    if (!string.Equals(tokens[i + j], sequence[j], StringComparison.Ordinal))
                    {
                        matched = false;
                        break;
                    }
                }

                if (matched)
                {
                    tokens[i] = string.Concat(sequence);
                    tokens.RemoveRange(i + 1, sequence.Length - 1);
                    return;
                }
            }
        }
        #endregion

        #region Format HTML methods
        /// <summary>
        /// Форматирование строки к жирному отображению (<c>&lt;b&gt;...&lt;/b&gt;</c>).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Отформатированная строка.</returns>
        public static string ToDrawBold(this string str)
        {
            ArgumentNullException.ThrowIfNull(str);
            return $"<b>{str}</b>";
        }

        /// <summary>
        /// Форматирование строки к цветному отображению (<c>&lt;color=#RRGGBBAA&gt;...&lt;/color&gt;</c>).
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <param name="color">Цвет строки.</param>
        /// <returns>Отформатированная строка.</returns>
        public static string ToDrawColor(this string str, TColor color)
        {
            ArgumentNullException.ThrowIfNull(str);
            return $"<color=#{color.ToStringHEX()}>{str}</color>";
        }
        #endregion

        #region Decode methods
        /// <summary>
        /// Безопасное декодирование unicode escape-последовательностей (<c>\uXXXX</c> и <c>\UXXXXXXXX</c>) в обычную строку.
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Декодированная строка.</returns>
        public static string DecodeUnicode(this string str)
        {
            if (string.IsNullOrEmpty(str) || !str.Contains("\\u", StringComparison.OrdinalIgnoreCase))
            {
                return str;
            }

            var sb = new StringBuilder(str.Length);
            var span = str.AsSpan();

            for (var i = 0; i < span.Length; i++)
            {
                if (span[i] == '\\' && i + 5 < span.Length && span[i + 1] == 'u')
                {
                    var hex = span.Slice(i + 2, 4);
                    if (ushort.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var codeUnit))
                    {
                        sb.Append((char)codeUnit);
                        i += 5;
                        continue;
                    }
                }
                else if (span[i] == '\\' && i + 9 < span.Length && span[i + 1] == 'U')
                {
                    var hex = span.Slice(i + 2, 8);
                    if (int.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var codePoint) &&
                        Rune.TryCreate(codePoint, out var rune))
                    {
                        sb.Append(rune.ToString());
                        i += 9;
                        continue;
                    }
                }

                sb.Append(span[i]);
            }

            return sb.ToString();
        }
        #endregion
    }
    /**@}*/
}