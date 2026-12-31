#if UNITY_2017_1_OR_NEWER
using System;
using System.Text.Json;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// Методы расширения для быстрой регистрации всех стандартных JSON-конвертеров Unity.
    /// </summary>
    public static class UnityJsonSerializerExtensions
    {
        #region Methods
        /// <summary>
        /// Регистрирует конвертеры базовых математических и графических структур Unity в <see cref="JsonSerializerOptions"/>.
        /// </summary>
        /// <param name="options">Опции сериализатора JSON.</param>
        /// <param name="compactStrings">
        /// Если true (по умолчанию), записывает структуры компактно в строку через ';' (например, "333;333;444").
        /// При чтении поддерживаются оба формата (и строка, и объект).
        /// </param>
        /// <returns>Те же опции сериализатора JSON.</returns>
        public static JsonSerializerOptions AddUnityConverters(this JsonSerializerOptions options, bool compactStrings = true)
        {
            if (options == null)
            {
                throw new ArgumentNullException(nameof(options));
            }

            if (compactStrings)
            {
                options.Converters.Add(UnityVector2JsonConverter.CompactInstance);
                options.Converters.Add(UnityVector3JsonConverter.CompactInstance);
                options.Converters.Add(UnityVector4JsonConverter.CompactInstance);
                options.Converters.Add(UnityVector2IntJsonConverter.CompactInstance);
                options.Converters.Add(UnityVector3IntJsonConverter.CompactInstance);
                options.Converters.Add(UnityQuaternionJsonConverter.CompactInstance);
                options.Converters.Add(UnityColorJsonConverter.CompactInstance);
                options.Converters.Add(UnityColor32JsonConverter.CompactInstance);
                options.Converters.Add(UnityRectJsonConverter.CompactInstance);
                options.Converters.Add(UnityRectIntJsonConverter.CompactInstance);
                options.Converters.Add(UnityBoundsJsonConverter.CompactInstance);
                options.Converters.Add(UnityBoundsIntJsonConverter.CompactInstance);
                options.Converters.Add(UnityKeyframeJsonConverter.Instance);
                options.Converters.Add(UnityAnimationCurveJsonConverter.Instance);
            }
            else
            {
                options.Converters.Add(UnityVector2JsonConverter.ObjectInstance);
                options.Converters.Add(UnityVector3JsonConverter.ObjectInstance);
                options.Converters.Add(UnityVector4JsonConverter.ObjectInstance);
                options.Converters.Add(UnityVector2IntJsonConverter.ObjectInstance);
                options.Converters.Add(UnityVector3IntJsonConverter.ObjectInstance);
                options.Converters.Add(UnityQuaternionJsonConverter.ObjectInstance);
                options.Converters.Add(UnityColorJsonConverter.ObjectInstance);
                options.Converters.Add(UnityColor32JsonConverter.ObjectInstance);
                options.Converters.Add(UnityRectJsonConverter.ObjectInstance);
                options.Converters.Add(UnityRectIntJsonConverter.ObjectInstance);
                options.Converters.Add(UnityBoundsJsonConverter.ObjectInstance);
                options.Converters.Add(UnityBoundsIntJsonConverter.ObjectInstance);
                options.Converters.Add(UnityKeyframeJsonConverter.Instance);
                options.Converters.Add(UnityAnimationCurveJsonConverter.Instance);
            }

            return options;
        }

        /// <summary>
        /// Регистрирует конвертеры базовых математических и графических структур Unity в <see cref="JsonSerializerService"/>.
        /// </summary>
        /// <param name="service">Сервис JSON-сериализации.</param>
        /// <param name="compactStrings">
        /// Если true (по умолчанию), записывает структуры компактно в строку через ';' (например, "333;333;444").
        /// </param>
        /// <returns>Тот же сервис JSON-сериализации.</returns>
        public static JsonSerializerService AddUnityConverters(this JsonSerializerService service, bool compactStrings = true)
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            service.Options.AddUnityConverters(compactStrings);
            return service;
        }
        #endregion
    }
    /**@}*/
}
#endif
