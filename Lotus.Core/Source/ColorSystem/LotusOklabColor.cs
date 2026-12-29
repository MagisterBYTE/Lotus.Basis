using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Lotus.Core
{
    /** \addtogroup CoreColorSystem
    *@{*/
    /// <summary>
    /// Структура для представления цвета в перцептивной модели Oklab.
    /// </summary>
    /// <remarks>
    /// Компонента L задаёт светлоту, A — ось зелёный–красный, B — ось синий–жёлтый.
    /// Для цветов sRGB светлота обычно лежит в диапазоне [0..1], оси A и B могут быть отрицательными.
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public struct TOklabColor : IComparable<TOklabColor>, IEquatable<TOklabColor>, IFormattable
    {
        #region Static fields
        private static readonly float[] _srgbToLinearLut = CreateSrgbToLinearLut();
        #endregion

        #region Static methods
        /// <summary>
        /// Формирование цвета Oklab из структуры <see cref="TColor"/>.
        /// </summary>
        /// <param name="color">Исходный цвет в формате RGBA.</param>
        /// <returns>Цвет в модели Oklab.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TOklabColor FromColor(in TColor color)
        {
            return FromSrgb(color.R, color.G, color.B);
        }

        /// <summary>
        /// Формирование цвета Oklab из 8-битных компонент sRGB.
        /// </summary>
        /// <param name="red">Красная компонента [0..255].</param>
        /// <param name="green">Зеленая компонента [0..255].</param>
        /// <param name="blue">Синяя компонента [0..255].</param>
        /// <returns>Цвет в модели Oklab.</returns>
        public static TOklabColor FromSrgb(byte red, byte green, byte blue)
        {
            return FromLinearRgb(_srgbToLinearLut[red], _srgbToLinearLut[green], _srgbToLinearLut[blue]);
        }

        /// <summary>
        /// Формирование цвета Oklab из нормализованных компонент sRGB [0..1].
        /// </summary>
        /// <param name="red">Красная компонента.</param>
        /// <param name="green">Зеленая компонента.</param>
        /// <param name="blue">Синяя компонента.</param>
        /// <returns>Цвет в модели Oklab.</returns>
        public static TOklabColor FromSrgb(float red, float green, float blue)
        {
            return FromLinearRgb(SrgbToLinear(red), SrgbToLinear(green), SrgbToLinear(blue));
        }

        /// <summary>
        /// Формирование цвета Oklab из линейных компонент RGB.
        /// </summary>
        /// <param name="red">Линейная красная компонента.</param>
        /// <param name="green">Линейная зеленая компонента.</param>
        /// <param name="blue">Линейная синяя компонента.</param>
        /// <returns>Цвет в модели Oklab.</returns>
        public static TOklabColor FromLinearRgb(float red, float green, float blue)
        {
            var l = (0.4122214708f * red) + (0.5363325363f * green) + (0.0514459929f * blue);
            var m = (0.2119034982f * red) + (0.6806995451f * green) + (0.1073969566f * blue);
            var s = (0.0883024619f * red) + (0.2817188376f * green) + (0.6299787005f * blue);

            var lRoot = MathF.Cbrt(l);
            var mRoot = MathF.Cbrt(m);
            var sRoot = MathF.Cbrt(s);

            return new TOklabColor(
                (0.2104542553f * lRoot) + (0.7936177850f * mRoot) - (0.0040720468f * sRoot),
                (1.9779984951f * lRoot) - (2.4285922050f * mRoot) + (0.4505937099f * sRoot),
                (0.0259040371f * lRoot) + (0.7827717662f * mRoot) - (0.8086757660f * sRoot));
        }

        /// <summary>
        /// Преобразование цвета Oklab в структуру <see cref="TColor"/>.
        /// </summary>
        /// <param name="color">Цвет в модели Oklab.</param>
        /// <param name="alpha">Альфа-компонента результата.</param>
        /// <returns>Цвет в формате RGBA.</returns>
        public static TColor ToColor(in TOklabColor color, byte alpha = 255)
        {
            color.ToSrgb(out byte red, out byte green, out byte blue);
            return new TColor(red, green, blue, alpha);
        }

        /// <summary>
        /// Линейная интерполяция между двумя цветами Oklab.
        /// </summary>
        /// <param name="a">Начальный цвет.</param>
        /// <param name="b">Конечный цвет.</param>
        /// <param name="t">Коэффициент интерполяции [0..1].</param>
        /// <returns>Интерполированный цвет.</returns>
        public static TOklabColor Lerp(in TOklabColor a, in TOklabColor b, float t)
        {
            t = t < 0f ? 0f : t > 1f ? 1f : t;
            return new TOklabColor(
                a.L + ((b.L - a.L) * t),
                a.A + ((b.A - a.A) * t),
                a.B + ((b.B - a.B) * t));
        }

        /// <summary>
        /// Преобразование нормализованной компоненты sRGB в линейное значение.
        /// </summary>
        /// <param name="component">Компонента sRGB.</param>
        /// <returns>Линейное значение компоненты.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float SrgbToLinear(float component)
        {
            return component <= 0.04045f
                ? component / 12.92f
                : MathF.Pow((component + 0.055f) / 1.055f, 2.4f);
        }

        /// <summary>
        /// Преобразование линейной компоненты в нормализованное значение sRGB.
        /// </summary>
        /// <param name="component">Линейная компонента.</param>
        /// <returns>Компонента sRGB.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float LinearToSrgb(float component)
        {
            component = component < 0f ? 0f : component > 1f ? 1f : component;
            return component <= 0.0031308f
                ? 12.92f * component
                : (1.055f * MathF.Pow(component, 1f / 2.4f)) - 0.055f;
        }

        /// <summary>
        /// Формирование таблицы преобразования из sRGB в линейный цветовой пространсво.
        /// </summary>
        /// <returns>Таблица преобразования из sRGB в линейный цветовой пространсво.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static float[] CreateSrgbToLinearLut()
        {
            var lut = new float[256];
            for (var i = 0; i < lut.Length; i++)
            {
                lut[i] = SrgbToLinear(i / 255.0f);
            }

            return lut;
        }
        #endregion

        #region Fields
        /// <summary>
        /// Светлота цвета.
        /// </summary>
        public float L;

        /// <summary>
        /// Компонента оси зелёный–красный.
        /// </summary>
        public float A;

        /// <summary>
        /// Компонента оси синий–жёлтый.
        /// </summary>
        public float B;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует цвет указанными компонентами Oklab.
        /// </summary>
        /// <param name="lightness">Светлота.</param>
        /// <param name="a">Компонента оси зелёный–красный.</param>
        /// <param name="b">Компонента оси синий–жёлтый.</param>
        public TOklabColor(float lightness, float a, float b)
        {
            L = lightness;
            A = a;
            B = b;
        }

        /// <summary>
        /// Конструктор инициализирует цвет Oklab из структуры <see cref="TColor"/>.
        /// </summary>
        /// <param name="color">Исходный цвет в формате RGBA.</param>
        public TOklabColor(in TColor color)
        {
            this = FromColor(in color);
        }
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет равенство объектов.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public override readonly bool Equals(object? obj)
        {
            return obj is TOklabColor color && Equals(color);
        }

        /// <summary>
        /// Проверяет равенство объектов.
        /// </summary>
        /// <param name="other">Объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly bool Equals(TOklabColor other)
        {
            return L == other.L && A == other.A && B == other.B;
        }

        /// <summary>
        /// Сравнивает объекты.
        /// </summary>
        /// <param name="other">Объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public readonly int CompareTo(TOklabColor other)
        {
            var result = L.CompareTo(other.L);
            if (result != 0) return result;

            result = A.CompareTo(other.A);
            if (result != 0) return result;

            return B.CompareTo(other.B);
        }

        /// <summary>
        /// Получает хэш-код объекта.
        /// </summary>
        /// <returns>Хэш-код объекта.</returns>
        public override readonly int GetHashCode()
        {
            return HashCode.Combine(L, A, B);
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
        /// </summary>
        /// <param name="format">Формат представления.</param>
        /// <param name="formatProvider">Провайдер формата.</param>
        /// <returns>Текстовое представление цвета.</returns>
        public readonly string ToString(string? format, IFormatProvider? formatProvider)
        {
            formatProvider ??= CultureInfo.InvariantCulture;
            return string.Format(formatProvider, "L:{0} A:{1} B:{2}", L, A, B);
        }
        #endregion

        #region Operators
        /// <summary>
        /// Оператор равенства.
        /// </summary>
        /// <param name="left">Первый цвет.</param>
        /// <param name="right">Второй цвет.</param>
        /// <returns>Статус равенства.</returns>
        public static bool operator ==(TOklabColor left, TOklabColor right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        /// <param name="left">Первый цвет.</param>
        /// <param name="right">Второй цвет.</param>
        /// <returns>Статус неравенства.</returns>
        public static bool operator !=(TOklabColor left, TOklabColor right)
        {
            return !left.Equals(right);
        }
        #endregion

        #region Operators conversion
        /// <summary>
        /// Явное преобразование цвета RGBA в Oklab.
        /// </summary>
        /// <param name="color">Исходный цвет.</param>
        /// <returns>Цвет в модели Oklab.</returns>
        public static explicit operator TOklabColor(TColor color)
        {
            return FromColor(in color);
        }

        /// <summary>
        /// Явное преобразование цвета Oklab в RGBA.
        /// </summary>
        /// <param name="color">Цвет в модели Oklab.</param>
        /// <returns>Цвет в формате RGBA.</returns>
        public static explicit operator TColor(TOklabColor color)
        {
            return ToColor(in color);
        }
        #endregion

        #region Indexer
        /// <summary>
        /// Индексация компонентов цвета (0: L, 1: A, 2: B).
        /// </summary>
        /// <param name="index">Индекс компонента [0..2].</param>
        /// <returns>Компонента цвета.</returns>
        public float this[int index]
        {
            readonly get => index switch
            {
                0 => L,
                1 => A,
                2 => B,
                _ => throw new ArgumentOutOfRangeException(nameof(index), index, "Индекс компонента цвета Oklab должен быть в диапазоне [0..2].")
            };
            set
            {
                switch (index)
                {
                    case 0: L = value; break;
                    case 1: A = value; break;
                    case 2: B = value; break;
                    default: throw new ArgumentOutOfRangeException(nameof(index), index, "Индекс компонента цвета Oklab должен быть в диапазоне [0..2].");
                }
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Преобразование цвета Oklab в линейные компоненты RGB.
        /// </summary>
        /// <param name="red">Линейная красная компонента.</param>
        /// <param name="green">Линейная зеленая компонента.</param>
        /// <param name="blue">Линейная синяя компонента.</param>
        public readonly void ToLinearRgb(out float red, out float green, out float blue)
        {
            var lRoot = L + (0.3963377774f * A) + (0.2158037573f * B);
            var mRoot = L - (0.1055613458f * A) - (0.0638541728f * B);
            var sRoot = L - (0.0894841775f * A) - (1.2914855480f * B);

            var l = lRoot * lRoot * lRoot;
            var m = mRoot * mRoot * mRoot;
            var s = sRoot * sRoot * sRoot;

            red = (4.0767416621f * l) - (3.3077115913f * m) + (0.2309699292f * s);
            green = (-1.2684380046f * l) + (2.6097574011f * m) - (0.3413193965f * s);
            blue = (-0.0041960863f * l) - (0.7034186147f * m) + (1.7076147010f * s);
        }

        /// <summary>
        /// Преобразование цвета Oklab в нормализованные компоненты sRGB [0..1].
        /// </summary>
        /// <param name="red">Красная компонента.</param>
        /// <param name="green">Зеленая компонента.</param>
        /// <param name="blue">Синяя компонента.</param>
        public readonly void ToSrgb(out float red, out float green, out float blue)
        {
            ToLinearRgb(out var linearRed, out var linearGreen, out var linearBlue);
            red = LinearToSrgb(linearRed);
            green = LinearToSrgb(linearGreen);
            blue = LinearToSrgb(linearBlue);
        }

        /// <summary>
        /// Преобразование цвета Oklab в 8-битные компоненты sRGB.
        /// </summary>
        /// <param name="red">Красная компонента [0..255].</param>
        /// <param name="green">Зеленая компонента [0..255].</param>
        /// <param name="blue">Синяя компонента [0..255].</param>
        public readonly void ToSrgb(out byte red, out byte green, out byte blue)
        {
            ToSrgb(out float redNorm, out float greenNorm, out float blueNorm);
            red = TColor.ToByte(redNorm);
            green = TColor.ToByte(greenNorm);
            blue = TColor.ToByte(blueNorm);
        }

        /// <summary>
        /// Преобразование цвета Oklab в структуру <see cref="TColor"/>.
        /// </summary>
        /// <param name="alpha">Альфа-компонента результата.</param>
        /// <returns>Цвет в формате RGBA.</returns>
        public readonly TColor ToColor(byte alpha = 255)
        {
            return ToColor(in this, alpha);
        }

        /// <summary>
        /// Получение насыщенности цвета в модели Oklch.
        /// </summary>
        /// <returns>Насыщенность цвета.</returns>
        public readonly float GetChroma()
        {
            return MathF.Sqrt((A * A) + (B * B));
        }

        /// <summary>
        /// Получение тона цвета в модели Oklch в градусах [0..360).
        /// </summary>
        /// <returns>Тон цвета.</returns>
        public readonly float GetHue()
        {
            if (A == 0f && B == 0f)
            {
                return 0f;
            }

            var hue = MathF.Atan2(B, A) * (180.0f / MathF.PI);
            if (hue < 0f)
            {
                hue += 360.0f;
            }

            return hue;
        }

        /// <summary>
        /// Проверка попадания цвета в цветовой охват sRGB.
        /// </summary>
        /// <returns>Статус попадания цвета в охват sRGB.</returns>
        public readonly bool IsInSrgbGamut()
        {
            ToLinearRgb(out var red, out var green, out var blue);
            return red >= 0f && red <= 1f &&
                   green >= 0f && green <= 1f &&
                   blue >= 0f && blue <= 1f;
        }
        #endregion
    }
    /**@}*/
}
