using System;
using System.Collections.Generic;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Треугольник двухмерной полигональной сетки.
    /// </summary>
    [Serializable]
    public struct Mesh2DTriangle : IEquatable<Mesh2DTriangle>, IComparable<Mesh2DTriangle>
    {
        #region Static fields
        /// <summary>
        /// Текстовый формат отображения параметров треугольника.
        /// </summary>
        public static string ToStringFormat = "{0}, {1}, {2}";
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
        /// Индекс третьей вершины.
        /// </summary>
        public int IndexVertex2;
        #endregion

        #region Properties
        /// <summary>
        /// Тип структурного элемента меша.
        /// </summary>
        public readonly TMeshElement2D MeshElement => TMeshElement2D.Triangle;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="indexVertex0">Индекс первой вершины.</param>
        /// <param name="indexVertex1">Индекс второй вершины.</param>
        /// <param name="indexVertex2">Индекс третьей вершины.</param>
        public Mesh2DTriangle(int indexVertex0, int indexVertex1, int indexVertex2)
        {
            IndexVertex0 = indexVertex0;
            IndexVertex1 = indexVertex1;
            IndexVertex2 = indexVertex2;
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
            if (obj is Mesh2DTriangle triangle)
            {
                return Equals(triangle);
            }

            return false;
        }

        /// <summary>
        /// Проверка равенства треугольников по индексам вершин.
        /// </summary>
        /// <param name="other">Сравниваемый треугольник.</param>
        /// <returns>Статус равенства треугольников.</returns>
        public readonly bool Equals(Mesh2DTriangle other)
        {
            return IndexVertex0 == other.IndexVertex0
                && IndexVertex1 == other.IndexVertex1
                && IndexVertex2 == other.IndexVertex2;
        }

        /// <summary>
        /// Сравнение треугольников для упорядочивания.
        /// </summary>
        /// <param name="other">Сравниваемый треугольник.</param>
        /// <returns>Результат сравнения.</returns>
        public readonly int CompareTo(Mesh2DTriangle other)
        {
            var compare0 = IndexVertex0.CompareTo(other.IndexVertex0);
            if (compare0 != 0)
            {
                return compare0;
            }

            var compare1 = IndexVertex1.CompareTo(other.IndexVertex1);
            if (compare1 != 0)
            {
                return compare1;
            }

            return IndexVertex2.CompareTo(other.IndexVertex2);
        }

        /// <summary>
        /// Получает хеш-код объекта.
        /// </summary>
        /// <returns>Хеш-код.</returns>
        public override readonly int GetHashCode()
        {
            return HashCode.Combine(IndexVertex0, IndexVertex1, IndexVertex2);
        }

        /// <summary>
        /// Преобразует объект в строку.
        /// </summary>
        /// <returns>Строка.</returns>
        public override readonly string ToString()
        {
            return string.Format(ToStringFormat, IndexVertex0, IndexVertex1, IndexVertex2);
        }
        #endregion

        #region Operators
        /// <summary>
        /// Проверка равенства треугольников.
        /// </summary>
        public static bool operator ==(Mesh2DTriangle left, Mesh2DTriangle right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Проверка неравенства треугольников.
        /// </summary>
        public static bool operator !=(Mesh2DTriangle left, Mesh2DTriangle right)
        {
            return !left.Equals(right);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Смещает индексы вершин на указанное значение.
        /// </summary>
        /// <param name="vertexOffset">Смещение индексов.</param>
        public void Offset(int vertexOffset)
        {
            IndexVertex0 += vertexOffset;
            IndexVertex1 += vertexOffset;
            IndexVertex2 += vertexOffset;
        }

        /// <summary>
        /// Возвращает треугольник со смещёнными индексами.
        /// </summary>
        /// <param name="vertexOffset">Смещение индексов.</param>
        /// <returns>Новый треугольник.</returns>
        public readonly Mesh2DTriangle GetTriangleOffset(int vertexOffset)
        {
            return new Mesh2DTriangle(
                IndexVertex0 + vertexOffset,
                IndexVertex1 + vertexOffset,
                IndexVertex2 + vertexOffset);
        }

        /// <summary>
        /// Инвертирует ориентацию треугольника.
        /// </summary>
        public void Flip()
        {
            (IndexVertex1, IndexVertex2) = (IndexVertex2, IndexVertex1);
        }

        /// <summary>
        /// Вычисляет удвоенную знаковую площадь треугольника.
        /// </summary>
        /// <param name="vertices">Список позиций вершин.</param>
        /// <returns>Удвоенная знаковая площадь.</returns>
        public readonly double GetSignedArea2(IReadOnlyList<Vector2d> vertices)
        {
            var a = vertices[IndexVertex0];
            var b = vertices[IndexVertex1];
            var c = vertices[IndexVertex2];
            return ((b.X - a.X) * (c.Y - a.Y)) - ((b.Y - a.Y) * (c.X - a.X));
        }

        /// <summary>
        /// Вычисляет знаковую площадь треугольника.
        /// </summary>
        /// <param name="vertices">Список позиций вершин.</param>
        /// <returns>Знаковая площадь.</returns>
        public readonly double GetSignedArea(IReadOnlyList<Vector2d> vertices)
        {
            return GetSignedArea2(vertices) * 0.5;
        }

        /// <summary>
        /// Проверяет, содержит ли треугольник указанный индекс вершины.
        /// </summary>
        /// <param name="vertexIndex">Индекс вершины.</param>
        /// <returns>Статус принадлежности.</returns>
        public readonly bool ContainsVertex(int vertexIndex)
        {
            return IndexVertex0 == vertexIndex
                || IndexVertex1 == vertexIndex
                || IndexVertex2 == vertexIndex;
        }
        #endregion
    }
    /**@}*/
}
