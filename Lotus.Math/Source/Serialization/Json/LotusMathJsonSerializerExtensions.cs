using System;
using System.Text.Json;

namespace Lotus.Maths
{
    /** \addtogroup MathSerialization
    *@{*/
    /// <summary>
    /// Методы расширения для быстрой регистрации JSON-конвертеров математических структур Lotus.Math.
    /// </summary>
    public static class LotusMathJsonSerializerExtensions
    {
        #region Methods
        /// <summary>
        /// Регистрирует конвертеры <see cref="Vector2{TNumber}"/>, <see cref="Vector3{TNumber}"/>,
        /// <see cref="Vector4{TNumber}"/>, <see cref="Rect2{TNumber}"/> и <see cref="Size2{TNumber}"/>
        /// в <see cref="JsonSerializerOptions"/>.
        /// </summary>
        /// <param name="options">Опции сериализатора JSON.</param>
        /// <param name="compactStrings">
        /// Если <c>true</c> (по умолчанию), записывает структуры компактно в строку через <c>;</c>
        /// (например, <c>"1.5;2.5"</c>). При чтении поддерживаются оба формата: строка и объект.
        /// </param>
        /// <returns>Те же опции сериализатора JSON.</returns>
        public static JsonSerializerOptions AddMathConverters(this JsonSerializerOptions options, bool compactStrings = true)
        {
            ArgumentNullException.ThrowIfNull(options);

            if (compactStrings)
            {
                options.Converters.Add(Vector2JsonConverterFactory.CompactInstance);
                options.Converters.Add(Vector3JsonConverterFactory.CompactInstance);
                options.Converters.Add(Vector4JsonConverterFactory.CompactInstance);
                options.Converters.Add(Rect2JsonConverterFactory.CompactInstance);
                options.Converters.Add(Size2JsonConverterFactory.CompactInstance);
            }
            else
            {
                options.Converters.Add(Vector2JsonConverterFactory.ObjectInstance);
                options.Converters.Add(Vector3JsonConverterFactory.ObjectInstance);
                options.Converters.Add(Vector4JsonConverterFactory.ObjectInstance);
                options.Converters.Add(Rect2JsonConverterFactory.ObjectInstance);
                options.Converters.Add(Size2JsonConverterFactory.ObjectInstance);
            }

            return options;
        }
        #endregion
    }
    /**@}*/
}
