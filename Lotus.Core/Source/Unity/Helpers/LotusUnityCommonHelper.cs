#if UNITY_2017_1_OR_NEWER
using System;

using UnityEngine;

namespace Lotus.Core
{
    /** 
     * \defgroup CoreUnityHelpers Вспомогательная подсистема Unity
     * \ingroup Core
     * \brief Вспомогательная подсистема содержит хелперы расширяющие возможности базовых типов Unity.
     * @{
     */
    /// <summary>
    /// Статический класс для расширения функциональности типа LayerMask
    /// </summary>
    public static class XUnityLayerMask
    {
        #region Main methods
        /// <summary>
        /// Создание маски слоев по именам
        /// </summary>
        /// <param name="layerNames">Список имен слоев</param>
        /// <returns>Маска слоев</returns>
        [Obsolete("Дублирующий API. Используйте NamesToMask")]
        public static LayerMask Create(string[] layerNames)
        {
            return NamesToMask(layerNames);
        }

        /// <summary>
        /// Создание маски слоев по индексам
        /// </summary>
        /// <param name="layerNumbers">Список индексов слоев</param>
        /// <returns>Маска слоев</returns>
        [Obsolete("Дублирующий API. Используйте LayerNumbersToMask")]
        public static LayerMask Create(int[] layerNumbers)
        {
            return LayerNumbersToMask(layerNumbers);
        }

        /// <summary>
        /// Создание маски слоев по именам
        /// </summary>
        /// <param name="layerNames">Список имен слоев</param>
        /// <returns>Маска слоев</returns>
        public static LayerMask NamesToMask(string[] layerNames)
        {
            var result = (LayerMask)0;
            for (var i = 0; i < layerNames.Length; i++)
            {
                var name = layerNames[i];
                result |= 1 << LayerMask.NameToLayer(name);
            }
            return result;
        }

        /// <summary>
        /// Создание маски слоев по индексам
        /// </summary>
        /// <param name="layerNumbers">Список индексов слоев</param>
        /// <returns>Маска слоев</returns>
        public static LayerMask LayerNumbersToMask(int[] layerNumbers)
        {
            LayerMask result = 0;
            for (var i = 0; i < layerNumbers.Length; i++)
            {
                var layer = layerNumbers[i];
                result |= 1 << layer;
            }
            return result;
        }

        /// <summary>
        /// Преобразование в объект маски слоев из базового объекта
        /// </summary>
        /// <remarks>
        /// Метод анализирует реальный тип объекта и пробует соответственным образом выполнить преобразование
        /// </remarks>
        /// <param name="value">Значение</param>
        /// <returns>Маска слоев</returns>
        public static LayerMask ToLayerMask(object value)
        {
            if (value is LayerMask)
            {
                return ((LayerMask)value);
            }
            else
            {
                if (value is string)
                {
                    return (LayerMask.NameToLayer((string)value));
                }
                else
                {
                    if (value is int)
                    {
                        return (Convert.ToInt32(value));
                    }
                }
            }

            return (0);
        }
        #endregion
    }
    /**@}*/
}
#endif
