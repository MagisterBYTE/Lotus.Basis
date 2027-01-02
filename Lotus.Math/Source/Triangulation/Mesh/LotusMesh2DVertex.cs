using System;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Вершина двухмерной полигональной сетки.
    /// </summary>
    [Serializable]
    public struct Mesh2DVertex : IEquatable<Mesh2DVertex>, IComparable<Mesh2DVertex>
    {
        #region Static fields
        /// <summary>
        /// Текстовый формат отображения параметров вершины.
        /// </summary>
        public static string ToStringFormat = "{0} [{1:0.000}; {2:0.000}]";
        #endregion

        #region Fields
        /// <summary>
        /// Индекс вершины в списке вершин.
        /// </summary>
        public int Index;

        /// <summary>
        /// Позиция вершины.
        /// </summary>
        public Vector2d Position;
        #endregion

        #region Properties
        /// <summary>
        /// Тип структурного элемента меша.
        /// </summary>
        public readonly TMeshElement2D MeshElement => TMeshElement2D.Vertex;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="index">Индекс вершины.</param>
        /// <param name="position">Позиция вершины.</param>
        public Mesh2DVertex(int index, in Vector2d position)
        {
            Index = index;
            Position = position;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="index">Индекс вершины.</param>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        public Mesh2DVertex(int index, double x, double y)
        {
            Index = index;
            Position = new Vector2d(x, y);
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
            if (obj is Mesh2DVertex vertex)
            {
                return Equals(vertex);
            }

            return false;
        }

        /// <summary>
        /// Проверка равенства вершин по позиции.
        /// </summary>
        /// <param name="other">Сравниваемая вершина.</param>
        /// <returns>Статус равенства вершин.</returns>
        public readonly bool Equals(Mesh2DVertex other)
        {
            return Vector2d.Approximately(in Position, in other.Position, XMathConstants.Epsilon_F);
        }

        /// <summary>
        /// Сравнение вершин для упорядочивания.
        /// </summary>
        /// <param name="other">Сравниваемая вершина.</param>
        /// <returns>Результат сравнения индексов.</returns>
        public readonly int CompareTo(Mesh2DVertex other)
        {
            return Index.CompareTo(other.Index);
        }

        /// <summary>
        /// Получает хеш-код объекта.
        /// </summary>
        /// <returns>Хеш-код.</returns>
        public override readonly int GetHashCode()
        {
            return HashCode.Combine(Position.X, Position.Y);
        }

        /// <summary>
        /// Преобразует объект в строку.
        /// </summary>
        /// <returns>Строка.</returns>
        public override readonly string ToString()
        {
            return string.Format(ToStringFormat, Index, Position.X, Position.Y);
        }
        #endregion

        #region Operators
        /// <summary>
        /// Проверка равенства вершин.
        /// </summary>
        public static bool operator ==(Mesh2DVertex left, Mesh2DVertex right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Проверка неравенства вершин.
        /// </summary>
        public static bool operator !=(Mesh2DVertex left, Mesh2DVertex right)
        {
            return !left.Equals(right);
        }
        #endregion
    }
    /**@}*/
}
