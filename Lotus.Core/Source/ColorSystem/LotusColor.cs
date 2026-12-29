using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;

using System.Text.Json;

#if !UNITY_2017_1_OR_NEWER
using System.Numerics;
#endif

namespace Lotus.Core
{
    /**
     * \defgroup CoreColorSystem Подсистема цветов
     * \ingroup Core
     * \brief Подсистема цветов реализует концепцию цвета и его представление.
     * @{
     */
    /// <summary>
    /// Структура для представления цвета в формате RGBA (4 байта).
    /// </summary>
    /// <remarks>
    /// Применяется для кроссплатформенной реализации концепции цвета.
    /// Порядок полей в памяти: R (байт 0), G (байт 1), B (байт 2), A (байт 3).
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Size = 4)]
    [JsonConverter(typeof(ColorJsonConverter))]
    public struct TColor : IComparable<TColor>, IEquatable<TColor>, IFormattable
#if !UNITY_2017_1_OR_NEWER
            , ISpanFormattable,
            ISpanParsable<TColor>,
            IAdditionOperators<TColor, TColor, TColor>,
            ISubtractionOperators<TColor, TColor, TColor>,
            IMultiplyOperators<TColor, TColor, TColor>,
            IMultiplyOperators<TColor, float, TColor>,
            IMultiplyOperators<TColor, double, TColor>
#endif
    {
        #region Static methods
        /// <summary>
        /// Преобразование нормализованного значения [0..1] к допустимому значению компоненты цвета [0..255].
        /// </summary>
        /// <param name="component">Нормализованное значение компоненты.</param>
        /// <returns>Значение компоненты цвета в диапазоне [0..255].</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte ToByte(double component)
        {
            var value = (int)Math.Round(component * 255.0);
            return ToByte(value);
        }

        /// <summary>
        /// Преобразование нормализованного значения [0..1] к допустимому значению компоненты цвета [0..255].
        /// </summary>
        /// <param name="component">Нормализованное значение компоненты.</param>
        /// <returns>Значение компоненты цвета в диапазоне [0..255].</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte ToByte(float component)
        {
            var value = (int)Math.Round(component * 255.0f);
            return ToByte(value);
        }

        /// <summary>
        /// Ограничение целого значения к допустимому значению компоненты цвета [0..255].
        /// </summary>
        /// <param name="value">Значение.</param>
        /// <returns>Значение компоненты цвета в диапазоне [0..255].</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte ToByte(int value)
        {
            return (byte)(value < 0 ? 0 : value > 255 ? 255 : value);
        }

        /// <summary>
        /// Покомпонентное сложение цветов с насыщением [0..255].
        /// </summary>
        /// <param name="a">Первый цвет.</param>
        /// <param name="b">Второй цвет.</param>
        /// <param name="result">Результирующий цвет.</param>
        public static void Add(in TColor a, in TColor b, out TColor result)
        {
            result = new TColor(
                ToByte(a.R + b.R),
                ToByte(a.G + b.G),
                ToByte(a.B + b.B),
                ToByte(a.A + b.A));
        }

        /// <summary>
        /// Покомпонентное сложение цветов с насыщением [0..255].
        /// </summary>
        /// <param name="a">Первый цвет.</param>
        /// <param name="b">Второй цвет.</param>
        /// <returns>Результирующий цвет.</returns>
        public static TColor Add(TColor a, TColor b)
        {
            return new TColor(
                ToByte(a.R + b.R),
                ToByte(a.G + b.G),
                ToByte(a.B + b.B),
                ToByte(a.A + b.A));
        }

        /// <summary>
        /// Покомпонентное вычитание цветов с насыщением [0..255].
        /// </summary>
        /// <param name="a">Первый цвет.</param>
        /// <param name="b">Второй цвет.</param>
        /// <param name="result">Результирующий цвет.</param>
        public static void Subtract(in TColor a, in TColor b, out TColor result)
        {
            result = new TColor(
                ToByte(a.R - b.R),
                ToByte(a.G - b.G),
                ToByte(a.B - b.B),
                ToByte(a.A - b.A));
        }

        /// <summary>
        /// Покомпонентное вычитание цветов с насыщением [0..255].
        /// </summary>
        /// <param name="a">Первый цвет.</param>
        /// <param name="b">Второй цвет.</param>
        /// <returns>Результирующий цвет.</returns>
        public static TColor Subtract(TColor a, TColor b)
        {
            return new TColor(
                ToByte(a.R - b.R),
                ToByte(a.G - b.G),
                ToByte(a.B - b.B),
                ToByte(a.A - b.A));
        }

        /// <summary>
        /// Модуляция (умножение) цветов.
        /// </summary>
        /// <param name="a">Первый цвет.</param>
        /// <param name="b">Второй цвет.</param>
        /// <param name="result">Результирующий цвет.</param>
        public static void Modulate(in TColor a, in TColor b, out TColor result)
        {
            result = new TColor(
                ToByte((a.R * b.R) / 255),
                ToByte((a.G * b.G) / 255),
                ToByte((a.B * b.B) / 255),
                ToByte((a.A * b.A) / 255));
        }

        /// <summary>
        /// Модуляция (умножение) цветов.
        /// </summary>
        /// <param name="a">Первый цвет.</param>
        /// <param name="b">Второй цвет.</param>
        /// <returns>Результирующий цвет.</returns>
        public static TColor Modulate(TColor a, TColor b)
        {
            return new TColor(
                ToByte((a.R * b.R) / 255),
                ToByte((a.G * b.G) / 255),
                ToByte((a.B * b.B) / 255),
                ToByte((a.A * b.A) / 255));
        }

        /// <summary>
        /// Масштабирование компонентов цвета.
        /// </summary>
        /// <param name="value">Цвет.</param>
        /// <param name="scale">Коэффициент масштаба.</param>
        /// <param name="result">Результирующий цвет.</param>
        public static void Scale(in TColor value, float scale, out TColor result)
        {
            result = new TColor(
                ToByte((int)Math.Round(value.R * scale)),
                ToByte((int)Math.Round(value.G * scale)),
                ToByte((int)Math.Round(value.B * scale)),
                ToByte((int)Math.Round(value.A * scale)));
        }

        /// <summary>
        /// Масштабирование компонентов цвета.
        /// </summary>
        /// <param name="value">Цвет.</param>
        /// <param name="scale">Коэффициент масштаба.</param>
        /// <returns>Результирующий цвет.</returns>
        public static TColor Scale(TColor value, float scale)
        {
            return new TColor(
                ToByte((int)Math.Round(value.R * scale)),
                ToByte((int)Math.Round(value.G * scale)),
                ToByte((int)Math.Round(value.B * scale)),
                ToByte((int)Math.Round(value.A * scale)));
        }

        /// <summary>
        /// Линейная интерполяция между двумя цветами.
        /// </summary>
        /// <param name="a">Начальный цвет.</param>
        /// <param name="b">Конечный цвет.</param>
        /// <param name="t">Коэффициент интерполяции [0..1].</param>
        /// <returns>Интерполированный цвет.</returns>
        public static TColor Lerp(in TColor a, in TColor b, float t)
        {
            t = t < 0f ? 0f : t > 1f ? 1f : t;
            return new TColor(
                ToByte((int)Math.Round(a.R + ((b.R - a.R) * t))),
                ToByte((int)Math.Round(a.G + ((b.G - a.G) * t))),
                ToByte((int)Math.Round(a.B + ((b.B - a.B) * t))),
                ToByte((int)Math.Round(a.A + ((b.A - a.A) * t))));
        }

        /// <summary>
        /// Инвертированный цвет (включая альфа-канал).
        /// </summary>
        /// <param name="value">Цвет.</param>
        /// <param name="result">Результирующий цвет.</param>
        public static void Negate(in TColor value, out TColor result)
        {
            result = new TColor(
                (byte)(255 - value.R),
                (byte)(255 - value.G),
                (byte)(255 - value.B),
                (byte)(255 - value.A));
        }

        /// <summary>
        /// Инвертированный цвет (включая альфа-канал).
        /// </summary>
        /// <param name="value">Цвет.</param>
        /// <returns>Результирующий цвет.</returns>
        public static TColor Negate(TColor value)
        {
            return new TColor(
                (byte)(255 - value.R),
                (byte)(255 - value.G),
                (byte)(255 - value.B),
                (byte)(255 - value.A));
        }

        /// <summary>
        /// Ограничение компонентов цвета в пределах указанного диапазона.
        /// </summary>
        /// <param name="value">Цвет.</param>
        /// <param name="min">Минимальное значение.</param>
        /// <param name="max">Максимальное значение.</param>
        /// <param name="result">Результирующий цвет.</param>
        public static void Clamp(in TColor value, in TColor min, in TColor max, out TColor result)
        {
            var r = value.R > max.R ? max.R : value.R < min.R ? min.R : value.R;
            var g = value.G > max.G ? max.G : value.G < min.G ? min.G : value.G;
            var b = value.B > max.B ? max.B : value.B < min.B ? min.B : value.B;
            var a = value.A > max.A ? max.A : value.A < min.A ? min.A : value.A;

            result = new TColor(r, g, b, a);
        }

        /// <summary>
        /// Регулировка контрастности цвета.
        /// </summary>
        /// <param name="value">Цвет.</param>
        /// <param name="contrast">Коэффициент контраста.</param>
        /// <param name="result">Результирующий цвет.</param>
        public static void AdjustContrast(in TColor value, float contrast, out TColor result)
        {
            result = new TColor(
                ToByte(0.5f + (contrast * ((value.R / 255.0f) - 0.5f))),
                ToByte(0.5f + (contrast * ((value.G / 255.0f) - 0.5f))),
                ToByte(0.5f + (contrast * ((value.B / 255.0f) - 0.5f))),
                value.A);
        }

        /// <summary>
        /// Регулировка контрастности цвета.
        /// </summary>
        /// <param name="value">Цвет.</param>
        /// <param name="contrast">Коэффициент контраста.</param>
        /// <returns>Результирующий цвет.</returns>
        public static TColor AdjustContrast(TColor value, float contrast)
        {
            return new TColor(
                ToByte(0.5f + (contrast * ((value.R / 255.0f) - 0.5f))),
                ToByte(0.5f + (contrast * ((value.G / 255.0f) - 0.5f))),
                ToByte(0.5f + (contrast * ((value.B / 255.0f) - 0.5f))),
                value.A);
        }

        /// <summary>
        /// Регулировка насыщенности цвета.
        /// </summary>
        /// <param name="value">Цвет.</param>
        /// <param name="saturation">Коэффициент насыщенности.</param>
        /// <param name="result">Результирующий цвет.</param>
        public static void AdjustSaturation(in TColor value, float saturation, out TColor result)
        {
            var grey = (value.R / 255.0f * 0.2125f) + (value.G / 255.0f * 0.7154f) + (value.B / 255.0f * 0.0721f);

            result = new TColor(
                ToByte(grey + (saturation * ((value.R / 255.0f) - grey))),
                ToByte(grey + (saturation * ((value.G / 255.0f) - grey))),
                ToByte(grey + (saturation * ((value.B / 255.0f) - grey))),
                value.A);
        }

        /// <summary>
        /// Регулировка насыщенности цвета.
        /// </summary>
        /// <param name="value">Цвет.</param>
        /// <param name="saturation">Коэффициент насыщенности.</param>
        /// <returns>Результирующий цвет.</returns>
        public static TColor AdjustSaturation(TColor value, float saturation)
        {
            var grey = (value.R / 255.0f * 0.2125f) + (value.G / 255.0f * 0.7154f) + (value.B / 255.0f * 0.0721f);

            return new TColor(
                ToByte(grey + (saturation * ((value.R / 255.0f) - grey))),
                ToByte(grey + (saturation * ((value.G / 255.0f) - grey))),
                ToByte(grey + (saturation * ((value.B / 255.0f) - grey))),
                value.A);
        }

        /// <summary>
        /// Аппроксимация равенства значений цвета.
        /// </summary>
        /// <param name="a">Первое значение.</param>
        /// <param name="b">Второе значение.</param>
        /// <param name="epsilon">Допустимая погрешность по каналам.</param>
        /// <param name="includeAlpha">Учитывать ли альфа-канал при сравнении.</param>
        /// <returns>Статус равенства значений цвета.</returns>
        public static bool Approximately(in TColor a, in TColor b, int epsilon = 1, bool includeAlpha = false)
        {
            var rgbEqual = Math.Abs(a.R - b.R) <= epsilon &&
                           Math.Abs(a.G - b.G) <= epsilon &&
                           Math.Abs(a.B - b.B) <= epsilon;

            return includeAlpha ? rgbEqual && Math.Abs(a.A - b.A) <= epsilon : rgbEqual;
        }

        /// <summary>
        /// Десериализация цвета из строки формата "R,G,B,A" или HEX ("#RRGGBBAA").
        /// </summary>
        /// <param name="data">Строка данных.</param>
        /// <returns>Цвет.</returns>
        public static TColor DeserializeFromString(string data)
        {
            if (TryParse(data, out var color))
            {
                return color;
            }

            throw new FormatException($"Невозможно преобразовать строку '{data}' в {nameof(TColor)}.");
        }

        /// <summary>
        /// Попытка разбора цвета из строки формата "#RGB", "#RGBA", "#RRGGBB", "#RRGGBBAA" или "R,G,B[,A]".
        /// </summary>
        /// <param name="text">Входная строка.</param>
        /// <param name="color">Разобранный цвет.</param>
        /// <returns>Статус успешности разбора.</returns>
        public static bool TryParse(string? text, out TColor color)
        {
            return TryParse(text.AsSpan(), out color);
        }

        /// <summary>
        /// Попытка разбора цвета из диапазона символов формата "#RGB", "#RGBA", "#RRGGBB", "#RRGGBBAA" или "R,G,B[,A]".
        /// </summary>
        /// <param name="text">Диапазон символов.</param>
        /// <param name="color">Разобранный цвет.</param>
        /// <returns>Статус успешности разбора.</returns>
        public static bool TryParse(ReadOnlySpan<char> text, out TColor color)
        {
            color = default;
            text = text.Trim();
            if (text.IsEmpty)
            {
                return false;
            }

            if (text[0] == '#' || text.IndexOf(',') < 0)
            {
                return TryParseHex(text, out color);
            }

            // Разбор CSV формата: R,G,B или R,G,B,A
            var firstComma = text.IndexOf(',');
            if (firstComma < 0) return false;
            if (!byte.TryParse(text.Slice(0, firstComma).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var r))
                return false;

            var rest = text.Slice(firstComma + 1);
            var secondComma = rest.IndexOf(',');
            if (secondComma < 0) return false;
            if (!byte.TryParse(rest.Slice(0, secondComma).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var g))
                return false;

            rest = rest.Slice(secondComma + 1);
            var thirdComma = rest.IndexOf(',');
            if (thirdComma < 0)
            {
                if (!byte.TryParse(rest.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var b))
                    return false;

                color = new TColor(r, g, b, 255);
                return true;
            }
            else
            {
                if (!byte.TryParse(rest.Slice(0, thirdComma).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var b))
                    return false;

                if (!byte.TryParse(rest.Slice(thirdComma + 1).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var a))
                    return false;

                color = new TColor(r, g, b, a);
                return true;
            }
        }

        /// <summary>
        /// Разбор HEX строки в формате #RGB / #RGBA / #RRGGBB / #RRGGBBAA.
        /// </summary>
        /// <param name="text">Строка HEX.</param>
        /// <param name="color">Разобранный цвет.</param>
        /// <returns>Статус успешности разбора.</returns>
        public static bool TryParseHex(string? text, out TColor color)
        {
            return TryParseHex(text.AsSpan(), out color);
        }

        /// <summary>
        /// Разбор HEX диапазона символов в формате #RGB / #RGBA / #RRGGBB / #RRGGBBAA.
        /// </summary>
        /// <param name="text">Диапазон символов HEX.</param>
        /// <param name="color">Разобранный цвет.</param>
        /// <returns>Статус успешности разбора.</returns>
        public static bool TryParseHex(ReadOnlySpan<char> text, out TColor color)
        {
            color = default;
            var hex = text.Trim();
            if (hex.IsEmpty)
            {
                return false;
            }

            if (hex[0] == '#')
            {
                hex = hex.Slice(1);
            }

            if (hex.Length == 3 || hex.Length == 4)
            {
                if (!TryParseHexNibble(hex[0], out var r) ||
                    !TryParseHexNibble(hex[1], out var g) ||
                    !TryParseHexNibble(hex[2], out var b))
                {
                    return false;
                }

                byte a = 255;
                if (hex.Length == 4)
                {
                    if (!TryParseHexNibble(hex[3], out a))
                    {
                        return false;
                    }

                    a = (byte)(a * 17);
                }

                color = new TColor((byte)(r * 17), (byte)(g * 17), (byte)(b * 17), a);
                return true;
            }

            if (hex.Length == 6 || hex.Length == 8)
            {
                if (!byte.TryParse(hex.Slice(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var r) ||
                    !byte.TryParse(hex.Slice(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var g) ||
                    !byte.TryParse(hex.Slice(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var b))
                {
                    return false;
                }

                byte a = 255;
                if (hex.Length == 8 &&
                    !byte.TryParse(hex.Slice(6, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out a))
                {
                    return false;
                }

                color = new TColor(r, g, b, a);
                return true;
            }

            return false;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool TryParseHexNibble(char c, out byte value)
        {
            if (c >= '0' && c <= '9')
            {
                value = (byte)(c - '0');
                return true;
            }
            if (c >= 'a' && c <= 'f')
            {
                value = (byte)(c - 'a' + 10);
                return true;
            }
            if (c >= 'A' && c <= 'F')
            {
                value = (byte)(c - 'A' + 10);
                return true;
            }

            value = 0;
            return false;
        }
        #endregion

        #region Create methods
        /// <summary>
        /// Формирование цвета из упакованного формата BGRA целого числа (0xBBGGRRAA).
        /// </summary>
        /// <param name="color">Значение цвета в BGRA формате целого числа.</param>
        /// <returns>Цвет.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TColor FromBGRA(int color)
        {
            var b = (byte)(color >> 24);
            var g = (byte)(color >> 16);
            var r = (byte)(color >> 8);
            var a = (byte)(color & 0xFF);

            return new TColor(r, g, b, a);
        }

        /// <summary>
        /// Формирование цвета из упакованного формата BGRA беззнакового целого числа (0xBBGGRRAA).
        /// </summary>
        /// <param name="color">Значение цвета в BGRA формате.</param>
        /// <returns>Цвет.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TColor FromBGRA(uint color)
        {
            var b = (byte)(color >> 24);
            var g = (byte)(color >> 16);
            var r = (byte)(color >> 8);
            var a = (byte)(color & 0xFF);

            return new TColor(r, g, b, a);
        }

        /// <summary>
        /// Формирование цвета из упакованного формата ABGR целого числа (0xAABBGGRR).
        /// </summary>
        /// <param name="color">Значение цвета в ABGR формате целого числа.</param>
        /// <returns>Цвет.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TColor FromABGR(int color)
        {
            var a = (byte)(color >> 24);
            var b = (byte)(color >> 16);
            var g = (byte)(color >> 8);
            var r = (byte)(color & 0xFF);

            return new TColor(r, g, b, a);
        }

        /// <summary>
        /// Формирование цвета из упакованного формата ARGB целого числа (0xAARRGGBB).
        /// </summary>
        /// <param name="color">Значение цвета в ARGB формате целого числа.</param>
        /// <returns>Цвет.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TColor FromARGB(int color)
        {
            var a = (byte)(color >> 24);
            var r = (byte)(color >> 16);
            var g = (byte)(color >> 8);
            var b = (byte)(color & 0xFF);

            return new TColor(r, g, b, a);
        }

        /// <summary>
        /// Формирование цвета из упакованного формата RGBA целого числа (0xRRGGBBAA).
        /// </summary>
        /// <param name="color">Значение цвета в RGBA формате целого числа.</param>
        /// <returns>Цвет.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TColor FromRGBA(int color)
        {
            var r = (byte)(color >> 24);
            var g = (byte)(color >> 16);
            var b = (byte)(color >> 8);
            var a = (byte)(color & 0xFF);

            return new TColor(r, g, b, a);
        }

        /// <summary>
        /// Формирование цвета из компонент модели HSL.
        /// </summary>
        /// <param name="h">Тон в градусах.</param>
        /// <param name="s">Насыщенность [0..1].</param>
        /// <param name="l">Светлота [0..1].</param>
        /// <param name="a">Прозрачность.</param>
        /// <returns>Цвет.</returns>
        public static TColor FromHsl(double h, double s, double l, byte a = 255)
        {
            h = ((h % 360.0) + 360.0) % 360.0;
            s = s < 0.0 ? 0.0 : s > 1.0 ? 1.0 : s;
            l = l < 0.0 ? 0.0 : l > 1.0 ? 1.0 : l;

            var c = (1.0 - Math.Abs((2.0 * l) - 1.0)) * s;
            var x = c * (1.0 - Math.Abs(((h / 60.0) % 2.0) - 1.0));
            var m = l - (c * 0.5);

            ComputeHueRgb(h, c, x, out var r1, out var g1, out var b1);

            return new TColor(
                ToByte(r1 + m),
                ToByte(g1 + m),
                ToByte(b1 + m),
                a);
        }

        /// <summary>
        /// Формирование цвета из компонент модели HSB.
        /// </summary>
        /// <param name="h">Тон в градусах.</param>
        /// <param name="s">Насыщенность [0..1].</param>
        /// <param name="b">Яркость [0..1].</param>
        /// <param name="a">Прозрачность.</param>
        /// <returns>Цвет.</returns>
        public static TColor FromHsb(double h, double s, double b, byte a = 255)
        {
            h = ((h % 360.0) + 360.0) % 360.0;
            s = s < 0.0 ? 0.0 : s > 1.0 ? 1.0 : s;
            b = b < 0.0 ? 0.0 : b > 1.0 ? 1.0 : b;

            var c = b * s;
            var x = c * (1.0 - Math.Abs(((h / 60.0) % 2.0) - 1.0));
            var m = b - c;

            ComputeHueRgb(h, c, x, out var r1, out var g1, out var b1);

            return new TColor(
                ToByte(r1 + m),
                ToByte(g1 + m),
                ToByte(b1 + m),
                a);
        }

        /// <summary>
        /// Вычисление промежуточных RGB-компонент по тону без смещения яркости.
        /// </summary>
        /// <param name="h">Тон в градусах [0..360).</param>
        /// <param name="c">Хроматическая компонента.</param>
        /// <param name="x">Промежуточная компонента.</param>
        /// <param name="r">Красная компонента.</param>
        /// <param name="g">Зеленая компонента.</param>
        /// <param name="b">Синяя компонента.</param>
        private static void ComputeHueRgb(double h, double c, double x, out double r, out double g, out double b)
        {
            if (h < 60.0)
            {
                r = c; g = x; b = 0.0;
            }
            else if (h < 120.0)
            {
                r = x; g = c; b = 0.0;
            }
            else if (h < 180.0)
            {
                r = 0.0; g = c; b = x;
            }
            else if (h < 240.0)
            {
                r = 0.0; g = x; b = c;
            }
            else if (h < 300.0)
            {
                r = x; g = 0.0; b = c;
            }
            else
            {
                r = c; g = 0.0; b = x;
            }
        }
        #endregion

        #region Fields
        /// <summary>
        /// Красная компонента цвета.
        /// </summary>
        public byte R;

        /// <summary>
        /// Зеленая компонента цвета.
        /// </summary>
        public byte G;

        /// <summary>
        /// Синяя компонента цвета.
        /// </summary>
        public byte B;

        /// <summary>
        /// Альфа компонента цвета.
        /// </summary>
        public byte A;
        #endregion

        #region Properties
        /// <summary>
        /// Нормализованная красная компонента цвета [0..1].
        /// </summary>
        public float RedComponent
        {
            readonly get => R / 255.0f;
            set => R = ToByte(value);
        }

        /// <summary>
        /// Нормализованная зеленая компонента цвета [0..1].
        /// </summary>
        public float GreenComponent
        {
            readonly get => G / 255.0f;
            set => G = ToByte(value);
        }

        /// <summary>
        /// Нормализованная синяя компонента цвета [0..1].
        /// </summary>
        public float BlueComponent
        {
            readonly get => B / 255.0f;
            set => B = ToByte(value);
        }

        /// <summary>
        /// Нормализованная альфа компонента цвета [0..1].
        /// </summary>
        public float AlphaComponent
        {
            readonly get => A / 255.0f;
            set => A = ToByte(value);
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует оттенок серого с указанным значением для всех каналов (включая альфа).
        /// </summary>
        /// <param name="value">Компонент цвета.</param>
        public TColor(byte value)
        {
            A = R = G = B = value;
        }

        /// <summary>
        /// Конструктор инициализирует объект структуры указанными компонентами цвета.
        /// </summary>
        /// <param name="red">Красная компонента цвета.</param>
        /// <param name="green">Зеленая компонента цвета.</param>
        /// <param name="blue">Синяя компонента цвета.</param>
        /// <param name="alpha">Альфа компонента цвета.</param>
        public TColor(byte red, byte green, byte blue, byte alpha = 255)
        {
            R = red;
            G = green;
            B = blue;
            A = alpha;
        }

        /// <summary>
        /// Конструктор инициализирует объект структуры указанными нормализованными компонентами цвета [0..1].
        /// </summary>
        /// <param name="red">Красная компонента цвета.</param>
        /// <param name="green">Зеленая компонента цвета.</param>
        /// <param name="blue">Синяя компонента цвета.</param>
        /// <param name="alpha">Альфа компонента цвета.</param>
        public TColor(float red, float green, float blue, float alpha = 1.0f)
        {
            R = ToByte(red);
            G = ToByte(green);
            B = ToByte(blue);
            A = ToByte(alpha);
        }

        /// <summary>
        /// Конструктор инициализирует объект структуры из упакованного целого числа в формате RGBA (0xRRGGBBAA).
        /// </summary>
        /// <param name="rgba">Значение цвета в RGBA формате целого числа (0xRRGGBBAA).</param>
        public TColor(int rgba)
        {
            R = (byte)((rgba >> 24) & 0xFF);
            G = (byte)((rgba >> 16) & 0xFF);
            B = (byte)((rgba >> 8) & 0xFF);
            A = (byte)(rgba & 0xFF);
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Конструктор инициализирует объект структуры из цвета UnityEngine.
        /// </summary>
        /// <param name="color">Цвет UnityEngine.</param>
        public TColor(UnityEngine.Color color)
        {
            R = ToByte(color.r);
            G = ToByte(color.g);
            B = ToByte(color.b);
            A = ToByte(color.a);
        }

        /// <summary>
        /// Конструктор инициализирует объект структуры из цвета UnityEngine.Color32.
        /// </summary>
        /// <param name="color">Цвет UnityEngine.Color32.</param>
        public TColor(UnityEngine.Color32 color)
        {
            R = color.r;
            G = color.g;
            B = color.b;
            A = color.a;
        }
#endif
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет равенство объектов.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public override readonly bool Equals(object? obj)
        {
            return obj is TColor color && Equals(color);
        }

        /// <summary>
        /// Проверяет равенство объектов.
        /// </summary>
        /// <param name="other">Объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly bool Equals(TColor other)
        {
            return R == other.R && G == other.G && B == other.B && A == other.A;
        }

        /// <summary>
        /// Сравнивает объекты.
        /// </summary>
        /// <param name="other">Объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public readonly int CompareTo(TColor other)
        {
            var result = R.CompareTo(other.R);
            if (result != 0) return result;

            result = G.CompareTo(other.G);
            if (result != 0) return result;

            result = B.CompareTo(other.B);
            if (result != 0) return result;

            return A.CompareTo(other.A);
        }

        /// <summary>
        /// Получает хэш-код объекта.
        /// </summary>
        /// <returns>Хэш-код объекта.</returns>
        public override readonly int GetHashCode()
        {
            return HashCode.Combine(R, G, B, A);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление цвета с указанием значений компонентов.</returns>
        public override readonly string ToString()
        {
            return ToString(null, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Преобразование к текстовому представлению с учетом формата.
        /// Поддерживаемые форматы: "G" (по умолчанию: "A:255 R:255 G:255 B:255"), "HEX" / "RGBA" ("#RRGGBBAA"), "RGB" ("#RRGGBB"), "CSV" ("R,G,B,A").
        /// </summary>
        public readonly string ToString(string? format, IFormatProvider? formatProvider)
        {
            if (string.IsNullOrEmpty(format) || format.Equals("G", StringComparison.OrdinalIgnoreCase))
            {
                return $"A:{A} R:{R} G:{G} B:{B}";
            }

            if (format.Equals("HEX", StringComparison.OrdinalIgnoreCase) ||
                format.Equals("RGBA", StringComparison.OrdinalIgnoreCase))
            {
                return ToHexRgba();
            }

            if (format.Equals("RGB", StringComparison.OrdinalIgnoreCase))
            {
                return ToHexRgb();
            }

            if (format.Equals("CSV", StringComparison.OrdinalIgnoreCase))
            {
                return SerializeToString();
            }

            throw new FormatException($"Неизвестный формат '{format}' для {nameof(TColor)}.");
        }

#if !UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Проверяет возможность преобразования в строку.
        /// </summary>
        /// <param name="destination">Строка для преобразования.</param>
        /// <param name="charsWritten">Количество символов, записанных в строку.</param>
        /// <param name="format">Формат преобразования.</param>
        /// <param name="provider">Поставщик формата.</param>
        /// <returns>Результат преобразования.</returns>
        public readonly bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            if (format.IsEmpty || format.Equals("G", StringComparison.OrdinalIgnoreCase))
            {
                return destination.TryWrite(CultureInfo.InvariantCulture, $"A:{A} R:{R} G:{G} B:{B}", out charsWritten);
            }

            if (format.Equals("HEX", StringComparison.OrdinalIgnoreCase) ||
                format.Equals("RGBA", StringComparison.OrdinalIgnoreCase))
            {
                return destination.TryWrite(CultureInfo.InvariantCulture, $"#{R:X2}{G:X2}{B:X2}{A:X2}", out charsWritten);
            }

            if (format.Equals("RGB", StringComparison.OrdinalIgnoreCase))
            {
                return destination.TryWrite(CultureInfo.InvariantCulture, $"#{R:X2}{G:X2}{B:X2}", out charsWritten);
            }

            if (format.Equals("CSV", StringComparison.OrdinalIgnoreCase))
            {
                return destination.TryWrite(CultureInfo.InvariantCulture, $"{R},{G},{B},{A}", out charsWritten);
            }

            charsWritten = 0;
            return false;
        }

        /// <summary>
        /// Преобразует строку в цвет.
        /// </summary>
        /// <param name="str">Строка для преобразования.</param>
        /// <param name="provider">Поставщик формата.</param>
        /// <returns>Цвет.</returns>
        public static TColor Parse(string str, IFormatProvider? provider)
        {
            ArgumentNullException.ThrowIfNull(str);
            return Parse(str.AsSpan(), provider);
        }

        /// <summary>
        /// Проверяет возможность преобразования строки в цвет.
        /// </summary>
        /// <param name="str">Строка для преобразования.</param>
        /// <param name="provider">Поставщик формата.</param>
        /// <param name="result">Результат преобразования.</param>
        /// <returns>Результат преобразования.</returns>
        public static bool TryParse(string? str, IFormatProvider? provider, out TColor result)
        {
            if (str is null)
            {
                result = default;
                return false;
            }
            return TryParse(str.AsSpan(), provider, out result);
        }

        /// <summary>
        /// Преобразует строку в цвет.
        /// </summary>
        /// <param name="str">Строка для преобразования.</param>
        /// <param name="provider">Поставщик формата.</param>
        /// <returns>Цвет.</returns>
        public static TColor Parse(ReadOnlySpan<char> str, IFormatProvider? provider)
        {
            if (TryParse(str, out var result))
            {
                return result;
            }
            throw new FormatException($"Невозможно преобразовать '{str}' в {nameof(TColor)}.");
        }

        /// <summary>
        /// Проверяет возможность преобразования строки в цвет.
        /// </summary>
        /// <param name="str">Строка для преобразования.</param>
        /// <param name="provider">Поставщик формата.</param>
        /// <param name="result">Результат преобразования.</param>
        /// <returns>Результат преобразования.</returns>
        public static bool TryParse(ReadOnlySpan<char> str, IFormatProvider? provider, out TColor result)
        {
            return TryParse(str, out result);
        }
#endif
        #endregion

        #region Operators
        /// <summary>
        /// Проверяет равенство объектов.
        /// </summary>
        /// <param name="left">Левый объект для сравнения.</param>
        /// <param name="right">Правый объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(TColor left, TColor right) => left.Equals(right);

        /// <summary>
        /// Проверяет неравенство объектов.
        /// </summary>
        /// <param name="left">Левый объект для сравнения.</param>
        /// <param name="right">Правый объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(TColor left, TColor right) => !left.Equals(right);

        /// <summary>
        /// Складывает два цвета.
        /// </summary>
        /// <param name="left">Левый цвет.</param>
        /// <param name="right">Правый цвет.</param>
        /// <returns>Результат сложения.</returns>
        public static TColor operator +(TColor left, TColor right) => Add(left, right);

        /// <summary>
        /// Вычитает один цвет из другого.
        /// </summary>
        /// <param name="left">Левый цвет.</param>
        /// <param name="right">Правый цвет.</param>
        /// <returns>Результат вычитания.</returns>
        public static TColor operator -(TColor left, TColor right) => Subtract(left, right);

        /// <summary>
        /// Модулирует два цвета.
        /// </summary>
        /// <param name="left">Левый цвет.</param>
        /// <param name="right">Правый цвет.</param>
        /// <returns>Результат модуляции.</returns>
        public static TColor operator *(TColor left, TColor right) => Modulate(left, right);

        /// <summary>
        /// Масштабирует цвет на указанное значение.
        /// </summary>
        /// <param name="left">Левый цвет.</param>
        /// <param name="right">Значение масштабирования.</param>
        /// <returns>Результат масштабирования.</returns>
        public static TColor operator *(TColor left, float right) => Scale(left, right);

        /// <summary>
        /// Масштабирует цвет на указанное значение.
        /// </summary>
        /// <param name="left">Левый цвет.</param>
        /// <param name="right">Значение масштабирования.</param>
        /// <returns>Результат масштабирования.</returns>
        public static TColor operator *(TColor left, double right) => Scale(left, (float)right);
        #endregion

        #region Operators conversion
#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Неявное преобразование в объект типа <see cref="UnityEngine.Color32"/>.
        /// </summary>
        /// <param name="color">Цвет для преобразования.</param>
        /// <returns>Объект типа <see cref="UnityEngine.Color32"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator UnityEngine.Color32(TColor color)
        {
            return new UnityEngine.Color32(color.R, color.G, color.B, color.A);
        }

        /// <summary>
        /// Неявное преобразование в объект типа <see cref="UnityEngine.Color"/>.
        /// </summary>
        /// <param name="color">Цвет для преобразования.</param>
        /// <returns>Объект типа <see cref="UnityEngine.Color"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator UnityEngine.Color(TColor color)
        {
            return new UnityEngine.Color(color.R / 255.0f, color.G / 255.0f, color.B / 255.0f, color.A / 255.0f);
        }
#endif
        #endregion

        #region Indexer
        /// <summary>
        /// Индексация компонентов цвета (0: R, 1: G, 2: B, 3: A).
        /// </summary>
        /// <param name="index">Индекс компонента [0..3].</param>
        /// <returns>Компонента цвета.</returns>
        public byte this[int index]
        {
            readonly get => index switch
            {
                0 => R,
                1 => G,
                2 => B,
                3 => A,
                _ => throw new ArgumentOutOfRangeException(nameof(index), index, "Индекс компонента цвета должен быть в диапазоне [0..3].")
            };
            set
            {
                switch (index)
                {
                    case 0: R = value; break;
                    case 1: G = value; break;
                    case 2: B = value; break;
                    case 3: A = value; break;
                    default: throw new ArgumentOutOfRangeException(nameof(index), index, "Индекс компонента цвета должен быть в диапазоне [0..3].");
                }
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Получение яркости цвета в модели HSL [0..1].
        /// </summary>
        /// <returns>Яркость цвета.</returns>
        public readonly float GetBrightness()
        {
            var r = R / 255.0f;
            var g = G / 255.0f;
            var b = B / 255.0f;

            var max = Math.Max(r, Math.Max(g, b));
            var min = Math.Min(r, Math.Min(g, b));

            return (max + min) / 2.0f;
        }

        /// <summary>
        /// Получение оттенка цвета в градусах [0..360).
        /// </summary>
        /// <returns>Оттенок цвета.</returns>
        public readonly float GetHue()
        {
            if (R == G && G == B)
            {
                return 0f;
            }

            var r = R / 255.0f;
            var g = G / 255.0f;
            var b = B / 255.0f;

            var max = Math.Max(r, Math.Max(g, b));
            var min = Math.Min(r, Math.Min(g, b));
            var delta = max - min;

            float hue;
            if (r == max)
            {
                hue = (g - b) / delta;
            }
            else if (g == max)
            {
                hue = 2f + ((b - r) / delta);
            }
            else
            {
                hue = 4f + ((r - g) / delta);
            }

            hue *= 60f;
            if (hue < 0.0f)
            {
                hue += 360.0f;
            }

            return hue;
        }

        /// <summary>
        /// Получение насыщенности цвета в модели HSL [0..1].
        /// </summary>
        /// <returns>Насыщенность цвета.</returns>
        public readonly float GetSaturation()
        {
            var r = R / 255.0f;
            var g = G / 255.0f;
            var b = B / 255.0f;

            var max = Math.Max(r, Math.Max(g, b));
            var min = Math.Min(r, Math.Min(g, b));

            if (max == min)
            {
                return 0f;
            }

            var l = (max + min) / 2.0f;
            return l <= 0.5f
                ? (max - min) / (max + min)
                : (max - min) / (2.0f - max - min);
        }

        /// <summary>
        /// Сериализация цвета в строку формата "R,G,B,A".
        /// </summary>
        /// <returns>Строка данных.</returns>
        public readonly string SerializeToString()
        {
            return $"{R},{G},{B},{A}";
        }

        /// <summary>
        /// Преобразование к упакованному целому числу в формате RGBA (0xRRGGBBAA).
        /// </summary>
        /// <returns>Цвет в формате RGBA.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly int ToRGBA()
        {
            return (R << 24) | (G << 16) | (B << 8) | A;
        }

        /// <summary>
        /// Преобразование к упакованному целому числу в формате ARGB (0xAARRGGBB).
        /// </summary>
        /// <returns>Цвет в формате ARGB.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly int ToARGB()
        {
            return (A << 24) | (R << 16) | (G << 8) | B;
        }

        /// <summary>
        /// Преобразование к упакованному целому числу в формате BGRA (0xBBGGRRAA).
        /// </summary>
        /// <returns>Цвет в формате BGRA.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly int ToBGRA()
        {
            return (B << 24) | (G << 16) | (R << 8) | A;
        }

        /// <summary>
        /// HEX без alpha: #RRGGBB.
        /// </summary>
        /// <returns>Строка HEX в формате #RRGGBB.</returns>
        public readonly string ToHexRgb() => $"#{R:X2}{G:X2}{B:X2}";

        /// <summary>
        /// HEX с alpha в порядке RGBA: #RRGGBBAA.
        /// </summary>
        /// <returns>Строка HEX в формате #RRGGBBAA.</returns>
        public readonly string ToHexRgba() => $"#{R:X2}{G:X2}{B:X2}{A:X2}";

        /// <summary>
        /// Преобразование к текстовому представлению в шестнадцатеричном формате в порядке RRGGBBAA (без решетки).
        /// </summary>
        /// <returns>Текстовое представление цвета.</returns>
        public readonly string ToStringHEX() => $"{R:x2}{G:x2}{B:x2}{A:x2}";
        #endregion

        #region HSL methods
        /// <summary>
        /// Получение тона цвета в модели HSL в градусах [0..360).
        /// </summary>
        /// <returns>Тон цвета.</returns>
        public readonly float GetHSL_Hue()
        {
            ComputeHsl(out var hue, out _, out _);
            return hue;
        }

        /// <summary>
        /// Получение насыщенности цвета в модели HSL [0..1].
        /// </summary>
        /// <returns>Насыщенность цвета.</returns>
        public readonly float GetHSL_Saturation()
        {
            ComputeHsl(out _, out var saturation, out _);
            return saturation;
        }

        /// <summary>
        /// Получение светлоты цвета в модели HSL [0..1].
        /// </summary>
        /// <returns>Светлота цвета.</returns>
        public readonly float GetHSL_Lightness()
        {
            ComputeHsl(out _, out _, out var lightness);
            return lightness;
        }

        /// <summary>
        /// Вычисление компонент модели HSL: тон [0..360), насыщенность [0..1], светлота [0..1].
        /// </summary>
        /// <param name="hue">Тон.</param>
        /// <param name="saturation">Насыщенность.</param>
        /// <param name="lightness">Светлота.</param>
        private readonly void ComputeHsl(out float hue, out float saturation, out float lightness)
        {
            var r = R / 255.0f;
            var g = G / 255.0f;
            var b = B / 255.0f;

            var max = Math.Max(r, Math.Max(g, b));
            var min = Math.Min(r, Math.Min(g, b));
            var delta = max - min;

            lightness = (max + min) * 0.5f;

            if (delta <= 0.0f)
            {
                hue = 0.0f;
                saturation = 0.0f;
                return;
            }

            saturation = lightness <= 0.5f
                ? delta / (max + min)
                : delta / (2.0f - max - min);

            if (R >= G && R >= B)
            {
                hue = (g - b) / delta;
            }
            else if (G >= R && G >= B)
            {
                hue = 2.0f + ((b - r) / delta);
            }
            else
            {
                hue = 4.0f + ((r - g) / delta);
            }

            hue *= 60.0f;
            if (hue < 0.0f)
            {
                hue += 360.0f;
            }
            else if (hue >= 360.0f)
            {
                hue -= 360.0f;
            }
        }
        #endregion

        #region HSB methods
        /// <summary>
        /// Получение тона цвета в модели HSB в градусах [0..360).
        /// </summary>
        /// <returns>Тон цвета.</returns>
        public readonly float GetHSB_Hue()
        {
            ComputeHsb(out var hue, out _, out _);
            return hue;
        }

        /// <summary>
        /// Получение насыщенности цвета в модели HSB [0..1].
        /// </summary>
        /// <returns>Насыщенность цвета.</returns>
        public readonly float GetHSB_Saturation()
        {
            ComputeHsb(out _, out var saturation, out _);
            return saturation;
        }

        /// <summary>
        /// Получение яркости цвета в модели HSB [0..1].
        /// </summary>
        /// <returns>Яркость цвета.</returns>
        public readonly float GetHSB_Brightness()
        {
            ComputeHsb(out _, out _, out var brightness);
            return brightness;
        }

        /// <summary>
        /// Вычисление компонент модели HSB: тон [0..360), насыщенность [0..1], яркость [0..1].
        /// </summary>
        /// <param name="hue">Тон.</param>
        /// <param name="saturation">Насыщенность.</param>
        /// <param name="brightness">Яркость.</param>
        private readonly void ComputeHsb(out float hue, out float saturation, out float brightness)
        {
            var r = R / 255.0f;
            var g = G / 255.0f;
            var b = B / 255.0f;

            var max = Math.Max(r, Math.Max(g, b));
            var min = Math.Min(r, Math.Min(g, b));
            var delta = max - min;

            brightness = max;

            if (delta <= 0.0f)
            {
                hue = 0.0f;
                saturation = 0.0f;
                return;
            }

            saturation = delta / max;

            if (R >= G && R >= B)
            {
                hue = (g - b) / delta;
            }
            else if (G >= R && G >= B)
            {
                hue = 2.0f + ((b - r) / delta);
            }
            else
            {
                hue = 4.0f + ((r - g) / delta);
            }

            hue *= 60.0f;
            if (hue < 0.0f)
            {
                hue += 360.0f;
            }
            else if (hue >= 360.0f)
            {
                hue -= 360.0f;
            }
        }
        #endregion

        #region Oklab methods
        /// <summary>
        /// Формирование цвета из компонент модели Oklab.
        /// </summary>
        /// <param name="color">Цвет в модели Oklab.</param>
        /// <param name="alpha">Альфа-компонента результата.</param>
        /// <returns>Цвет.</returns>
        public static TColor FromOklab(in TOklabColor color, byte alpha = 255)
        {
            return TOklabColor.ToColor(in color, alpha);
        }

        /// <summary>
        /// Формирование цвета из компонент модели Oklab.
        /// </summary>
        /// <param name="lightness">Светлота.</param>
        /// <param name="a">Компонента оси зелёный–красный.</param>
        /// <param name="b">Компонента оси синий–жёлтый.</param>
        /// <param name="alpha">Альфа-компонента результата.</param>
        /// <returns>Цвет.</returns>
        public static TColor FromOklab(float lightness, float a, float b, byte alpha = 255)
        {
            return TOklabColor.ToColor(new TOklabColor(lightness, a, b), alpha);
        }

        /// <summary>
        /// Преобразование цвета в модель Oklab.
        /// </summary>
        /// <returns>Цвет в модели Oklab.</returns>
        public readonly TOklabColor ToOklab()
        {
            return TOklabColor.FromColor(in this);
        }

        /// <summary>
        /// Получение светлоты цвета в модели Oklab.
        /// </summary>
        /// <returns>Светлота цвета.</returns>
        public readonly float GetOklab_Lightness()
        {
            return ToOklab().L;
        }

        /// <summary>
        /// Получение компоненты A цвета в модели Oklab.
        /// </summary>
        /// <returns>Компонента оси зелёный–красный.</returns>
        public readonly float GetOklab_A()
        {
            return ToOklab().A;
        }

        /// <summary>
        /// Получение компоненты B цвета в модели Oklab.
        /// </summary>
        /// <returns>Компонента оси синий–жёлтый.</returns>
        public readonly float GetOklab_B()
        {
            return ToOklab().B;
        }

        /// <summary>
        /// Вычисление компонент модели Oklab: светлота, ось A, ось B.
        /// </summary>
        /// <param name="lightness">Светлота.</param>
        /// <param name="a">Компонента оси зелёный–красный.</param>
        /// <param name="b">Компонента оси синий–жёлтый.</param>
        public readonly void ComputeOklab(out float lightness, out float a, out float b)
        {
            var oklab = ToOklab();
            lightness = oklab.L;
            a = oklab.A;
            b = oklab.B;
        }
        #endregion
    }

    /// <summary>
    /// JSON-конвертер для <see cref="TColor"/>.
    /// Сериализует цвет в HEX-строку "#RRGGBBAA" и поддерживает чтение как из HEX/CSV-строки, так и из JSON-объекта { "r": ..., "g": ..., "b": ..., "a": ... }.
    /// </summary>
    public sealed class ColorJsonConverter : JsonConverter<TColor>
    {
        /// <summary>
        /// Преобразует JSON-строку в цвет.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <param name="typeToConvert">Тип для преобразования.</param>
        /// <param name="options">Опции сериализации.</param>
        /// <returns>Цвет.</returns>
        public override TColor Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                var str = reader.GetString();
                if (TColor.TryParse(str, out var color))
                {
                    return color;
                }
                throw new JsonException($"Не удалось преобразовать строку '{str}' в {nameof(TColor)}.");
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                byte r = 0, g = 0, b = 0, a = 255;

                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndObject)
                    {
                        return new TColor(r, g, b, a);
                    }

                    if (reader.TokenType == JsonTokenType.PropertyName)
                    {
                        var propName = reader.GetString();
                        reader.Read();

                        if (string.Equals(propName, "r", StringComparison.OrdinalIgnoreCase))
                            r = reader.GetByte();
                        else if (string.Equals(propName, "g", StringComparison.OrdinalIgnoreCase))
                            g = reader.GetByte();
                        else if (string.Equals(propName, "b", StringComparison.OrdinalIgnoreCase))
                            b = reader.GetByte();
                        else if (string.Equals(propName, "a", StringComparison.OrdinalIgnoreCase))
                            a = reader.GetByte();
                    }
                }
            }

            throw new JsonException($"Ожидалась строка или объект JSON для десериализации {nameof(TColor)}.");
        }

        /// <summary>
        /// Преобразует цвет в JSON-строку.
        /// </summary>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="value">Цвет для преобразования.</param>
        /// <param name="options">Опции сериализации.</param>
        public override void Write(Utf8JsonWriter writer, TColor value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToHexRgba());
        }
    }
    /**@}*/
}