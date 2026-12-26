using System;
using System.Collections;
using System.Collections.Generic;

namespace Lotus.Core
{
    /** \addtogroup CoreComponentModel
    *@{*/
    /// <summary>
    /// Сравнение значений свойств при множественном выборе.
    /// Учитывает массивы и коллекции, для которых <see cref="object.Equals(object, object)"/> даёт ложное расхождение.
    /// </summary>
    public static class MultiValueComparer
    {
        /// <summary>
        /// Проверяет равенство двух значений свойства.
        /// </summary>
        /// <param name="left">Первое значение.</param>
        /// <param name="right">Второе значение.</param>
        /// <returns>True, если значения считаются одинаковыми.</returns>
        public static new bool Equals(object? left, object? right)
        {
            if (ReferenceEquals(left, right))
            {
                return true;
            }

            if (left is null || right is null)
            {
                return false;
            }

            if (left is string || right is string)
            {
                return left.Equals(right);
            }

            if (left is Array leftArray && right is Array rightArray)
            {
                return ArraysEqual(leftArray, rightArray);
            }

            if (left is IEnumerable leftEnum && right is IEnumerable rightEnum &&
                left is not IDictionary && right is not IDictionary)
            {
                return EnumerablesEqual(leftEnum, rightEnum);
            }

            return left.Equals(right);
        }

        /// <summary>
        /// Сравнивает два массива поэлементно.
        /// </summary>
        /// <param name="left">Первый массив.</param>
        /// <param name="right">Второй массив.</param>
        /// <returns>True, если массивы считаются одинаковыми.</returns>
        private static bool ArraysEqual(Array left, Array right)
        {
            if (left.Rank != right.Rank || left.Length != right.Length)
            {
                return false;
            }

            for (var i = 0; i < left.Length; i++)
            {
                if (!Equals(left.GetValue(i), right.GetValue(i)))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Сравнивает две последовательности поэлементно.
        /// </summary>
        /// <param name="left">Первая последовательность.</param>
        /// <param name="right">Вторая последовательность.</param>
        /// <returns>True, если последовательности считаются одинаковыми.</returns>
        private static bool EnumerablesEqual(IEnumerable left, IEnumerable right)
        {
            var leftEnumerator = left.GetEnumerator();
            var rightEnumerator = right.GetEnumerator();
            try
            {
                while (true)
                {
                    var leftMoved = leftEnumerator.MoveNext();
                    var rightMoved = rightEnumerator.MoveNext();
                    if (leftMoved != rightMoved)
                    {
                        return false;
                    }

                    if (!leftMoved)
                    {
                        return true;
                    }

                    if (!Equals(leftEnumerator.Current, rightEnumerator.Current))
                    {
                        return false;
                    }
                }
            }
            finally
            {
                (leftEnumerator as IDisposable)?.Dispose();
                (rightEnumerator as IDisposable)?.Dispose();
            }
        }
    }
    /**@}*/
}
