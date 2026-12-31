#if UNITY_2017_1_OR_NEWER
using UnityEngine;

namespace Lotus.Core
{
    /** \addtogroup CoreUnityHelpers
    *@{*/
    /// <summary>
    /// Статический класс для расширения функциональности типа Bounds
    /// </summary>
    public static class XUnityBounds
    {
        #region Main methods
        /// <summary>
        /// Десереализация прямоугольника AABB из строки
        /// </summary>
        /// <param name="data">Строка данных</param>
        /// <returns>Прямоугольник AABB</returns>
        public static Bounds DeserializeFromString(string data)
        {
            var bounds = new Bounds();
            var rectData = data.Split(';');
            Vector3 center, extents;
            center.x = XNumberConverter.ParseSingle(rectData[0]);
            center.y = XNumberConverter.ParseSingle(rectData[1]);
            center.z = XNumberConverter.ParseSingle(rectData[2]);
            extents.x = XNumberConverter.ParseSingle(rectData[3]);
            extents.y = XNumberConverter.ParseSingle(rectData[4]);
            extents.z = XNumberConverter.ParseSingle(rectData[5]);
            bounds.center = center;
            bounds.extents = extents;
            return bounds;
        }

        /// <summary>
        /// Преобразование в объект AABB из базового объекта
        /// </summary>
        /// <remarks>
        /// Метод анализирует реальный тип объекта и пробует соответственным образом выполнить преобразование
        /// </remarks>
        /// <param name="value">Значение</param>
        /// <returns>AABB</returns>
        public static Bounds ToBounds(object value)
        {
            if (value is Bounds)
            {
                return ((Bounds)value);
            }
            else
            {
                if (value is string)
                {
                    return (DeserializeFromString((string)value));
                }
                else
                {
                    if (value is BoundsInt boundsInt)
                    {
                        return (new Bounds(boundsInt.center, boundsInt.size));
                    }
                }
            }

            return (new Bounds());
        }
        #endregion
    }

    /// <summary>
    /// Статический класс для расширения функциональности типа BoundsInt
    /// </summary>
    public static class XUnityBoundsInt
    {
        #region Main methods
        /// <summary>
        /// Десереализация прямоугольника AABB из строки
        /// </summary>
        /// <param name="data">Строка данных</param>
        /// <returns>Прямоугольник AABB</returns>
        public static BoundsInt DeserializeFromString(string data)
        {
            var bounds = new BoundsInt();
            var rectData = data.Split(';');
            var size = new Vector3Int();
            bounds.x = XNumberConverter.ParseInt(rectData[0]);
            bounds.y = XNumberConverter.ParseInt(rectData[1]);
            bounds.z = XNumberConverter.ParseInt(rectData[2]);
            size.x = XNumberConverter.ParseInt(rectData[3]);
            size.y = XNumberConverter.ParseInt(rectData[4]);
            size.z = XNumberConverter.ParseInt(rectData[5]);
            bounds.size = size;
            return bounds;
        }

        /// <summary>
        /// Преобразование в объект AABB из базового объекта
        /// </summary>
        /// <remarks>
        /// Метод анализирует реальный тип объекта и пробует соответственным образом выполнить преобразование
        /// </remarks>
        /// <param name="value">Значение</param>
        /// <returns>AABB</returns>
        public static BoundsInt ToBounds(object value)
        {
            if (value is BoundsInt)
            {
                return ((BoundsInt)value);
            }
            else
            {
                if (value is string)
                {
                    return (DeserializeFromString((string)value));
                }
                else
                {
                    if (value is Bounds bounds)
                    {
                        return (new BoundsInt(bounds.center.ToInt(), bounds.size.ToInt()));
                    }
                }
            }

            return (new BoundsInt());
        }
        #endregion
    }
    /**@}*/
}
#endif
