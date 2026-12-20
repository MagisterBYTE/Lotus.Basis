using System;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Ребро двухмерной полигональной сетки.
    /// </summary>
    [Serializable]
    public struct Mesh2DEdge : IEquatable<Mesh2DEdge>, IComparable<Mesh2DEdge>
    {
        #region Const
        /// <summary>
        /// Значение индекса, означающее отсутствие смежного треугольника.
        /// </summary>
        public const int NoTriangle = -1;
        #endregion

        #region Static fields
        /// <summary>
        /// Текстовый формат отображения параметров ребра.
        /// </summary>
        public static string ToStringFormat = "{0}-{1} t[{2},{3}]";
        #endregion

        #region Fields
        /// <summary>
        /// Индекс первой вершины.
        /// </summary>
        public int IndexVertex0;

        /// <summary>
        /// Индекс второй вершины.
        /// </summary>
        public int IndexVertex1;

        /// <summary>
        /// Индекс первого треугольника, которому принадлежит ребро.
        /// </summary>
        public int IndexTriangle0;

        /// <summary>
        /// Индекс второго треугольника, которому принадлежит ребро.
        /// </summary>
        public int IndexTriangle1;
        #endregion

        #region Properties
        /// <summary>
        /// Тип структурного элемента меша.
        /// </summary>
        public readonly TMeshElement2D MeshElement => TMeshElement2D.Edge;

        /// <summary>
        /// Статус внешнего (граничного) ребра.
        /// </summary>
        public readonly bool IsOuter => IndexTriangle1 == NoTriangle;

        /// <summary>
        /// Статус внутреннего ребра, принадлежащего двум треугольникам.
        /// </summary>
        public readonly bool IsShared => IndexTriangle0 != NoTriangle && IndexTriangle1 != NoTriangle;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="indexVertex0">Индекс первой вершины.</param>
        /// <param name="indexVertex1">Индекс второй вершины.</param>
        /// <param name="indexTriangle0">Индекс первого треугольника.</param>
        /// <param name="indexTriangle1">Индекс второго треугольника.</param>
        public Mesh2DEdge(int indexVertex0, int indexVertex1, int indexTriangle0 = NoTriangle, int indexTriangle1 = NoTriangle)
        {
            IndexVertex0 = indexVertex0;
            IndexVertex1 = indexVertex1;
            IndexTriangle0 = indexTriangle0;
            IndexTriangle1 = indexTriangle1;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет равен ли текущий объект другому объекту того же типа.
        /// </summary>
        /// <param name="obj">Сравниваемый объект.</param>
        /// <returns>Статус равенства объектов.</returns>
        public override readonly bool Equals(object? obj)
        {
            if (obj is Mesh2DEdge edge)
            {
                return Equals(edge);
            }

            return false;
        }

        /// <summary>
        /// Проверка равенства рёбер без учёта направления.
        /// </summary>
        /// <param name="other">Сравниваемое ребро.</param>
        /// <returns>Статус равенства рёбер.</returns>
        public readonly bool Equals(Mesh2DEdge other)
        {
            return (IndexVertex0 == other.IndexVertex0 && IndexVertex1 == other.IndexVertex1)
                || (IndexVertex0 == other.IndexVertex1 && IndexVertex1 == other.IndexVertex0);
        }

        /// <summary>
        /// Сравнение рёбер для упорядочивания.
        /// </summary>
        /// <param name="other">Сравниваемое ребро.</param>
        /// <returns>Результат сравнения.</returns>
        public readonly int CompareTo(Mesh2DEdge other)
        {
            var minA = Math.Min(IndexVertex0, IndexVertex1);
            var maxA = Math.Max(IndexVertex0, IndexVertex1);
            var minB = Math.Min(other.IndexVertex0, other.IndexVertex1);
            var maxB = Math.Max(other.IndexVertex0, other.IndexVertex1);

            var compareMin = minA.CompareTo(minB);
            if (compareMin != 0)
            {
                return compareMin;
            }

            return maxA.CompareTo(maxB);
        }

        /// <summary>
        /// Получает хеш-код объекта.
        /// </summary>
        /// <returns>Хеш-код.</returns>
        public override readonly int GetHashCode()
        {
            var min = Math.Min(IndexVertex0, IndexVertex1);
            var max = Math.Max(IndexVertex0, IndexVertex1);
            return HashCode.Combine(min, max);
        }

        /// <summary>
        /// Преобразует объект в строку.
        /// </summary>
        /// <returns>Строка.</returns>
        public override readonly string ToString()
        {
            return string.Format(ToStringFormat, IndexVertex0, IndexVertex1, IndexTriangle0, IndexTriangle1);
        }
        #endregion

        #region Operators
        /// <summary>
        /// Проверка равенства рёбер.
        /// </summary>
        public static bool operator ==(Mesh2DEdge left, Mesh2DEdge right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Проверка неравенства рёбер.
        /// </summary>
        public static bool operator !=(Mesh2DEdge left, Mesh2DEdge right)
        {
            return !left.Equals(right);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Проверяет, содержит ли ребро указанный индекс вершины.
        /// </summary>
        /// <param name="vertexIndex">Индекс вершины.</param>
        /// <returns>Статус принадлежности.</returns>
        public readonly bool ContainsVertex(int vertexIndex)
        {
            return IndexVertex0 == vertexIndex || IndexVertex1 == vertexIndex;
        }
        #endregion
    }
    /**@}*/
}
