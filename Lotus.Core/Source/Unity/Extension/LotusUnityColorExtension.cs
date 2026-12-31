#if UNITY_2017_1_OR_NEWER
using UnityEngine;

namespace Lotus.Core
{
    /** \addtogroup CoreUnityExtension
    *@{*/
    /// <summary>
    /// Статический класс реализующий методы расширения для типа <see cref="UnityEngine.Color"/>
    /// </summary>
    public static class XUnityColorExtension
    {
        #region Main methods
        /// <summary>
        /// Сериализация цветового значения в строку
        /// </summary>
        /// <param name="this">Цветовое значение</param>
        /// <returns>Строка</returns>
        public static string SerializeToString(this Color @this)
        {
            return @this.ToColor32().SerializeToString();
        }

        /// <summary>
        /// Преобразование к цвету в формате RGBA
        /// </summary>
        /// <param name="this">Цветовое значение</param>
        /// <returns>Цвет в формате RGBA</returns>
        public static int ToRGBA(this Color @this)
        {
            return @this.ToColor32().ToRGBA();
        }

        /// <summary>
        /// Преобразование к 32-битному цветовому значению
        /// </summary>
        /// <param name="this">Цветовое значение</param>
        /// <returns>32-битное цветовое значение</returns>
        public static Color32 ToColor32(this Color @this)
        {
            return new Color32(ToChannelByte(@this.r), ToChannelByte(@this.g), ToChannelByte(@this.b), ToChannelByte(@this.a));
        }

        /// <summary>
        /// Преобразование к 32-битному цветовому значению
        /// </summary>
        /// <param name="this">Цветовое значение</param>
        /// <returns>32-битное цветовое значение</returns>
        public static TColor ToTColor(this Color @this)
        {
            return new TColor(ToChannelByte(@this.r), ToChannelByte(@this.g), ToChannelByte(@this.b), ToChannelByte(@this.a));
        }

        /// <summary>
        /// Аппроксимация равенства цветовых значений
        /// </summary>
        /// <param name="this">Первое значение</param>
        /// <param name="color">Второе значение</param>
        /// <param name="epsilon">Погрешность</param>
        /// <returns>Статус равенства значений</returns>
        public static bool Approximately(this Color @this, Color color, float epsilon)
        {
            if (Mathf.Abs(@this.r - color.r) < epsilon &&
                Mathf.Abs(@this.g - color.g) < epsilon &&
                Mathf.Abs(@this.b - color.b) < epsilon)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Аппроксимация равенства цветовых значений с учетом альфа канала
        /// </summary>
        /// <param name="this">Первое значение</param>
        /// <param name="color">Второе значение</param>
        /// <param name="epsilon">Погрешность</param>
        /// <returns>Статус равенства значений</returns>
        public static bool ApproximatelyWithAlpha(this Color @this, Color color, float epsilon)
        {
            if (Mathf.Abs(@this.r - color.r) < epsilon &&
                Mathf.Abs(@this.g - color.g) < epsilon &&
                Mathf.Abs(@this.b - color.b) < epsilon &&
                Mathf.Abs(@this.a - color.a) < epsilon)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Получение инвертированного цвета без учета альфа канала
        /// </summary>
        /// <param name="this">Цвет</param>
        /// <returns>Инвертированный цвет</returns>
        public static Color Inverted(this Color @this)
        {
            var result = Color.white - @this;
            result.a = @this.a;
            return result;
        }

        /// <summary>
        /// Получение цвети с измененной компонентой красного канала
        /// </summary>
        /// <param name="this">Цвет</param>
        /// <param name="red">Новое значение красной компоненты</param>
        /// <returns>Модифицированный цвет</returns>
        public static Color WithRed(this Color @this, float red)
        {
            return new Color(red, @this.g, @this.b, @this.a);
        }

        /// <summary>
        /// Получение цвети с измененной компонентой зеленого канала
        /// </summary>
        /// <param name="this">Цвет</param>
        /// <param name="green">Новое значение зеленой компоненты</param>
        /// <returns>Модифицированный цвет</returns>
        public static Color WithGreen(this Color @this, float green)
        {
            return new Color(@this.r, green, @this.b, @this.a);
        }

        /// <summary>
        /// Получение цвети с измененной компонентой синего канала
        /// </summary>
        /// <param name="this">Цвет</param>
        /// <param name="blue">Новое значение синий компоненты</param>
        /// <returns>Модифицированный цвет</returns>
        public static Color WithBlue(this Color @this, float blue)
        {
            return new Color(@this.r, @this.g, blue, @this.a);
        }

        /// <summary>
        /// Получение цвети с измененной компонентой альфа канала
        /// </summary>
        /// <param name="this">Цвет</param>
        /// <param name="alpha">Новое значение альфа компоненты</param>
        /// <returns>Модифицированный цвет</returns>
        public static Color WithAlpha(this Color @this, float alpha)
        {
            return new Color(@this.r, @this.g, @this.b, alpha);
        }

        /// <summary>
        /// Преобразование канала цвета в байт с округлением и ограничением диапазона
        /// </summary>
        /// <param name="channel">Значение канала</param>
        /// <returns>Байтовое значение канала</returns>
        private static byte ToChannelByte(float channel)
        {
            if (channel >= 1.0f)
            {
                return 0xff;
            }

            if (channel <= 0.0f)
            {
                return 0x00;
            }

            return (byte)((channel * 255.0f) + 0.5f);
        }
        #endregion
    }

    /// <summary>
    /// Статический класс реализующий методы расширения для типа <see cref="UnityEngine.Color32"/>
    /// </summary>
    public static class XUnityColor32Extension
    {
        #region Main methods
        /// <summary>
        /// Преобразование к цвету в формате RGBA
        /// </summary>
        /// <param name="this">32-битное цветовое значение</param>
        /// <returns>Цвет в формате RGBA</returns>
        public static int ToRGBA(this Color32 @this)
        {
            return (@this.r << 24) | (@this.g << 16) | (@this.b << 8) | @this.a;
        }

        /// <summary>
        /// Преобразование к цветовому значению
        /// </summary>
        /// <param name="this">32-битное цветовое значение</param>
        /// <returns>Цветовое значение</returns>
        public static Color ToColor(this Color32 @this)
        {
            const float factor = 1.0f / 255.0f;
            var color = new Color();
            color.r = @this.r * factor;
            color.g = @this.g * factor;
            color.b = @this.b * factor;
            color.a = @this.a * factor;

            return color;
        }

        /// <summary>
        /// Сериализация цветового значения в строку
        /// </summary>
        /// <param name="this">Цветовое значение</param>
        /// <returns>Строка</returns>
        public static string SerializeToString(this Color32 @this)
        {
            return XStructConverter.Format(@this.r, @this.g, @this.b, @this.a, XStructConverter.CommaSeparator);
        }
        #endregion
    }
    /**@}*/
}
#endif
