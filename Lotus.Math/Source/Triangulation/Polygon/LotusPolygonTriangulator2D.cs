using System;
using System.Collections.Generic;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Статический класс триангуляции полигонов с отверстиями.
    /// </summary>
    /// <remarks>
    /// Алгоритм: предобработка → Delaunay по всем вершинам → отбрасывание треугольников
    /// вне полигона и внутри отверстий. Подход к constrained-полигонам — по мотивам CDT-пайплайнов
    /// (Poly2Tri / фильтр по принадлежности области).
    /// </remarks>
    public static class XPolygonTriangulator2D
    {
        #region Main methods
        /// <summary>
        /// Триангулирует полигон с отверстиями и внутренними точками.
        /// </summary>
        /// <param name="input">Входные данные.</param>
        /// <param name="epsilon">Допуск предобработки.</param>
        /// <returns>Результирующая сетка.</returns>
        public static Mesh2D Triangulate(PolygonTriangulationInput2D input, double epsilon)
        {
            var prepared = XPolygonPreprocessor.Process(input, epsilon);
            return TriangulatePrepared(prepared, epsilon);
        }

        /// <summary>
        /// Триангулирует уже предобработанный полигон.
        /// </summary>
        /// <param name="prepared">Результат предобработки.</param>
        /// <param name="epsilon">Допуск геометрических проверок.</param>
        /// <returns>Результирующая сетка.</returns>
        public static Mesh2D TriangulatePrepared(PolygonPreprocessResult2D prepared, double epsilon)
        {
            if (prepared == null)
            {
                throw new ArgumentNullException(nameof(prepared));
            }

            if (epsilon <= 0.0)
            {
                epsilon = XMathConstants.Epsilon_D;
            }

            var vertices = new List<Vector2d>();
            AppendUnique(vertices, prepared.OuterContour, epsilon);
            for (var holeIndex = 0; holeIndex < prepared.CountHoles; holeIndex++)
            {
                AppendUnique(vertices, prepared.Holes[holeIndex], epsilon);
            }

            AppendUnique(vertices, prepared.SteinerPoints, epsilon);

            if (vertices.Count < 3)
            {
                throw new ArgumentException(
                    "Polygon has less than 3 unique vertices after cleanup. Code: XPolygonTriangulator2D.TriangulatePrepared.01");
            }

            var coords = new double[vertices.Count * 2];
            for (var i = 0; i < vertices.Count; i++)
            {
                coords[i * 2] = vertices[i].X;
                coords[(i * 2) + 1] = vertices[i].Y;
            }

            var delaunay = XDelaunator2D.Triangulate(coords, epsilon);
            var keptTriangles = new List<Mesh2DTriangle>();
            var triangleCount = delaunay.Triangles.Length / 3;

            for (var t = 0; t < triangleCount; t++)
            {
                var i0 = delaunay.Triangles[t * 3];
                var i1 = delaunay.Triangles[(t * 3) + 1];
                var i2 = delaunay.Triangles[(t * 3) + 2];
                var centroid = ComputeCentroid(vertices[i0], vertices[i1], vertices[i2]);

                if (!IsPointInPolygon(centroid, prepared))
                {
                    continue;
                }

                // Normalize to CCW for a stable mesh orientation.
                if (XGeometry2.Orient2D(vertices[i0], vertices[i1], vertices[i2]) < 0.0)
                {
                    (i1, i2) = (i2, i1);
                }

                keptTriangles.Add(new Mesh2DTriangle(i0, i1, i2));
            }

            if (keptTriangles.Count == 0)
            {
                throw new ArgumentException(
                    "No triangles remain inside the polygon after filtering. Code: XPolygonTriangulator2D.TriangulatePrepared.02");
            }

            // Compact unused vertices (optional but keeps mesh tidy).
            return BuildCompactMesh(vertices, keptTriangles);
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Добавляет уникальные точки в список.
        /// </summary>
        private static void AppendUnique(List<Vector2d> target, IReadOnlyList<Vector2d> source, double epsilon)
        {
            for (var i = 0; i < source.Count; i++)
            {
                var point = source[i];
                var exists = false;
                for (var j = 0; j < target.Count; j++)
                {
                    if (AreNear(point, target[j], epsilon))
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    target.Add(point);
                }
            }
        }

        /// <summary>
        /// Проверяет, лежит ли точка в области полигона (внутри outer и вне holes).
        /// </summary>
        private static bool IsPointInPolygon(in Vector2d point, PolygonPreprocessResult2D prepared)
        {
            if (!XPolygonPreprocessor.IsPointInsideContour(point, prepared.OuterContour))
            {
                return false;
            }

            for (var i = 0; i < prepared.CountHoles; i++)
            {
                if (XPolygonPreprocessor.IsPointInsideContour(point, prepared.Holes[i]))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Вычисляет центроид треугольника.
        /// </summary>
        private static Vector2d ComputeCentroid(in Vector2d a, in Vector2d b, in Vector2d c)
        {
            return new Vector2d((a.X + b.X + c.X) / 3.0, (a.Y + b.Y + c.Y) / 3.0);
        }

        /// <summary>
        /// Строит сетку только из используемых вершин.
        /// </summary>
        private static Mesh2D BuildCompactMesh(List<Vector2d> vertices, List<Mesh2DTriangle> triangles)
        {
            var used = new bool[vertices.Count];
            for (var i = 0; i < triangles.Count; i++)
            {
                used[triangles[i].IndexVertex0] = true;
                used[triangles[i].IndexVertex1] = true;
                used[triangles[i].IndexVertex2] = true;
            }

            var remap = new int[vertices.Count];
            Array.Fill(remap, -1);
            var mesh = new Mesh2D(triangles.Count + 2, triangles.Count);
            for (var i = 0; i < vertices.Count; i++)
            {
                if (!used[i])
                {
                    continue;
                }

                remap[i] = mesh.AddVertex(vertices[i]);
            }

            for (var i = 0; i < triangles.Count; i++)
            {
                var triangle = triangles[i];
                mesh.AddTriangle(
                    remap[triangle.IndexVertex0],
                    remap[triangle.IndexVertex1],
                    remap[triangle.IndexVertex2]);
            }

            return mesh;
        }

        /// <summary>
        /// Сравнивает точки с допуском.
        /// </summary>
        private static bool AreNear(in Vector2d a, in Vector2d b, double epsilon)
        {
            var dx = a.X - b.X;
            var dy = a.Y - b.Y;
            return ((dx * dx) + (dy * dy)) <= (epsilon * epsilon);
        }
        #endregion
    }
    /**@}*/
}
