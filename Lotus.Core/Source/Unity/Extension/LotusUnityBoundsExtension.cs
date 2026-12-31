#if UNITY_2017_1_OR_NEWER
using System;

using UnityEngine;

namespace Lotus.Core
{
    /** \addtogroup CoreUnityExtension
    *@{*/
    /// <summary>
    /// Статический класс реализующий методы расширения для типа <see cref="UnityEngine.Bounds"/>
    /// </summary>
    public static class XUnityBoundsExtension
    {
        #region Main methods
        /// <summary>
        /// Сериализация прямоугольника AABB в строку
        /// </summary>
        /// <param name="this">Прямоугольник AABB</param>
        /// <returns>Строка данных</returns>
        public static string SerializeToString(this Bounds @this)
        {
            var center = @this.center;
            var extents = @this.extents;
            Span<float> values = stackalloc float[] { center.x, center.y, center.z, extents.x, extents.y, extents.z };
            Span<char> buffer = stackalloc char[128];
            if (XStructConverter.TryFormat<float>(buffer, out var written, values))
            {
                return new string(buffer[..written]);
            }

            return XStructConverter.Format(center.x, center.y, center.z) + XStructConverter.DefaultSeparator
                + XStructConverter.Format(extents.x, extents.y, extents.z);
        }

        /// <summary>
        /// Получение максимальной длины стороны ограничивающего объема
        /// </summary>
        /// <param name="this">Ограничивающий объем</param>
        /// <returns>Максимальная длина стороны</returns>
        public static float GetMaxExtents(this Bounds @this)
        {
            if (@this.extents.x >= @this.extents.y && @this.extents.x >= @this.extents.z)
            {
                return @this.extents.x;
            }
            else
            {
                if (@this.extents.y >= @this.extents.x && @this.extents.y >= @this.extents.z)
                {
                    return @this.extents.y;
                }
                else
                {
                    return @this.extents.z;
                }
            }
        }
        #endregion
    }

    /// <summary>
    /// Статический класс реализующий методы расширения для типа <see cref="UnityEngine.BoundsInt"/>
    /// </summary>
    public static class XUnityBoundsIntExtension
    {
        #region Main methods
        /// <summary>
        /// Сериализация прямоугольника AABB в строку
        /// </summary>
        /// <param name="this">Прямоугольник AABB</param>
        /// <returns>Строка данных</returns>
        public static string SerializeToString(this BoundsInt @this)
        {
            var position = @this.position;
            var size = @this.size;
            Span<int> values = stackalloc int[] { position.x, position.y, position.z, size.x, size.y, size.z };
            Span<char> buffer = stackalloc char[128];
            if (XStructConverter.TryFormat<int>(buffer, out var written, values))
            {
                return new string(buffer[..written]);
            }

            return XStructConverter.Format(position.x, position.y, position.z) + XStructConverter.DefaultSeparator
                + XStructConverter.Format(size.x, size.y, size.z);
        }

        /// <summary>
        /// Получение максимальной длины стороны ограничивающего объема
        /// </summary>
        /// <param name="this">Ограничивающий объем</param>
        /// <returns>Максимальная длина стороны</returns>
        public static float GetMaxExtents(this BoundsInt @this)
        {
            var size = @this.size;
            return Mathf.Max(size.x, Mathf.Max(size.y, size.z)) * 0.5f;
        }
        #endregion
    }
    /**@}*/
}
#endif
