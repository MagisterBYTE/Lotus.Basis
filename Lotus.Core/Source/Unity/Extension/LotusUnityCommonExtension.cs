#if UNITY_2017_1_OR_NEWER
using System.Collections.Generic;

using UnityEngine;

namespace Lotus.Core
{
    /** 
     * \defgroup CoreUnityExtension Методы расширений Unity
     * \ingroup Core
     * \brief Методы расширения для базовых типов Unity.
     * @{
     */
    /// <summary>
    /// Статический класс реализующий методы расширения для типа <see cref="UnityEngine.LayerMask"/>
    /// </summary>
    public static class XLayerMaskExtension
    {
        #region Main methods
        /// <summary>
        /// Обращение маски слоев
        /// </summary>
        /// <param name="this">Маска слоев</param>
        /// <returns>Маска слоев</returns>
        public static LayerMask Inverse(this LayerMask @this)
        {
            return ~@this;
        }

        /// <summary>
        /// Добавление к маски слоев указанный слоев
        /// </summary>
        /// <param name="this">Маска слоев</param>
        /// <param name="layerNames">Список имен слоев</param>
        /// <returns>Маска слоев</returns>
        public static LayerMask AddToMask(this LayerMask @this, string[] layerNames)
        {
            return @this | XUnityLayerMask.NamesToMask(layerNames);
        }

        /// <summary>
        /// Удаление из маски слоев указанный слоев
        /// </summary>
        /// <param name="this">Маска слоев</param>
        /// <param name="layerNames">Список имен слоев</param>
        /// <returns>Маска слоев</returns>
        public static LayerMask RemoveFromMask(this LayerMask @this, string[] layerNames)
        {
            LayerMask invertedOriginal = ~@this;
            return ~(invertedOriginal | XUnityLayerMask.NamesToMask(layerNames));
        }

        /// <summary>
        /// Удаление из маски слоев указанный слоев
        /// </summary>
        /// <param name="this">Маска слоев</param>
        /// <param name="layers">Список индексов слоев</param>
        /// <returns>Маска слоев</returns>
        public static LayerMask RemoveFromMask(this LayerMask @this, int[] layers)
        {
            var mask = @this.value;
            for (var i = 0; i < layers.Length; i++)
            {
                var layer = layers[i];
                if (layer >= 0 && layer < 32)
                {
                    mask &= ~(1 << layer);
                }
            }

            return mask;
        }

        /// <summary>
        /// Преобразование маски слоев к массиву имен слоев
        /// </summary>
        /// <param name="this">Маска слоев</param>
        /// <returns>Список имен слоев</returns>
        public static string[] MaskToNames(this LayerMask @this)
        {
            var output = new List<string>();

            for (var i = 0; i < 32; ++i)
            {
                var shifted = 1 << i;
                if ((@this & shifted) == shifted)
                {
                    var layerName = LayerMask.LayerToName(i);
                    if (layerName.IsExists())
                    {
                        output.Add(layerName);
                    }
                }
            }
            return output.ToArray();
        }

        /// <summary>
        /// Преобразование маски слоев к текстовому представлению
        /// </summary>
        /// <param name="this">Маска слоев</param>
        /// <returns>Строка с именами слоев</returns>
        public static string MaskToString(this LayerMask @this)
        {
            return MaskToString(@this, ", ");
        }

        /// <summary>
        /// Преобразование маски слоев к текстовому представлению
        /// </summary>
        /// <param name="this">Маска слоев</param>
        /// <param name="delimiter">Разделитель</param>
        /// <returns>Строка с именами слоев</returns>
        public static string MaskToString(this LayerMask @this, string delimiter)
        {
            return string.Join(delimiter, MaskToNames(@this));
        }
        #endregion
    }
    /**@}*/
}
#endif
