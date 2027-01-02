using System;
using System.Collections.Generic;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Статический класс улучшения качества двухмерной сетки.
    /// </summary>
    /// <remarks>
    /// Итеративно вставляет точки Штейнера (середины длинных рёбер / центры крупных треугольников)
    /// и перестраивает триангуляцию Делоне в пределах исходной области. Идеи — по мотивам Triangle.NET quality refine.
    /// </remarks>
    public static class XMeshQuality2D
    {
        #region Main methods
        /// <summary>
        /// Улучшает качество сетки согласно ограничениям.
        /// </summary>
        /// <param name="mesh">Исходная сетка.</param>
        /// <param name="options">Параметры качества.</param>
        /// <returns>Улучшенная сетка.</returns>
        public static Mesh2D Refine(Mesh2D mesh, in TriangulationOptions2D options)
        {
            if (mesh == null)
            {
                throw new ArgumentNullException(nameof(mesh));
            }

            if (mesh.CountTriangles == 0)
            {
                throw new ArgumentException("<mesh> must contain at least one triangle. Code: XMeshQuality2D.Refine.01", nameof(mesh));
            }

            if (!options.HasQualityConstraints && !options.EnforceQuality)
            {
                return mesh.Duplicate();
            }

            var epsilon = options.Epsilon > 0.0 ? options.Epsilon : XMathConstants.Epsilon_D;
            var steinerLimit = options.MaxSteinerPoints > 0
                ? options.MaxSteinerPoints
                : TriangulationOptions2D.DefaultSteinerLimit;

            var domain = mesh.Duplicate();
            var points = new List<Vector2d>(mesh.CountVertices + steinerLimit);
            for (var i = 0; i < mesh.CountVertices; i++)
            {
                points.Add(mesh.Vertices[i]);
            }

            var current = RetriangulateInDomain(points, domain, epsilon);
            for (var steiner = 0; steiner < steinerLimit; steiner++)
            {
                if (!TryFindInsertionPoint(current, in options, out var insertionPoint))
                {
                    break;
                }

                if (!IsPointInsideMesh(insertionPoint, domain, epsilon))
                {
                    // Fallback: if circumcenter left the domain, skip this candidate by splitting longest edge instead.
                    if (!TryFindLongestEdgeMidpoint(current, in options, out insertionPoint))
                    {
                        break;
                    }

                    if (!IsPointInsideMesh(insertionPoint, domain, epsilon))
                    {
                        break;
                    }
                }

                if (IsNearExisting(insertionPoint, points, epsilon))
                {
                    break;
                }

                points.Add(insertionPoint);
                current = RetriangulateInDomain(points, domain, epsilon);
            }

            return current;
        }

        /// <summary>
        /// Вычисляет метрики треугольника: минимальный угол (°), площадь, максимальную длину ребра.
        /// </summary>
        public static void ComputeTriangleMetrics(
            in Vector2d a,
            in Vector2d b,
            in Vector2d c,
            out double minAngleDegrees,
            out double area,
            out double maxEdgeLength)
        {
            var ab = Distance(a, b);
            var bc = Distance(b, c);
            var ca = Distance(c, a);
            maxEdgeLength = Math.Max(ab, Math.Max(bc, ca));

            var area2 = XGeometry2.Orient2D(in a, in b, in c);
            area = Math.Abs(area2) * 0.5;

            minAngleDegrees = 180.0;
            if (ab > XMathConstants.Epsilon_D && ca > XMathConstants.Epsilon_D)
            {
                minAngleDegrees = Math.Min(minAngleDegrees, AngleDegrees(ab, ca, bc));
            }

            if (ab > XMathConstants.Epsilon_D && bc > XMathConstants.Epsilon_D)
            {
                minAngleDegrees = Math.Min(minAngleDegrees, AngleDegrees(ab, bc, ca));
            }

            if (bc > XMathConstants.Epsilon_D && ca > XMathConstants.Epsilon_D)
            {
                minAngleDegrees = Math.Min(minAngleDegrees, AngleDegrees(bc, ca, ab));
            }
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Перестраивает Delaunay и оставляет треугольники внутри исходной области.
        /// </summary>
        private static Mesh2D RetriangulateInDomain(List<Vector2d> points, Mesh2D domain, double epsilon)
        {
            if (points.Count < 3)
            {
                throw new ArgumentException("<points> must contain at least 3 points. Code: XMeshQuality2D.RetriangulateInDomain.01");
            }

            var coords = new double[points.Count * 2];
            for (var i = 0; i < points.Count; i++)
            {
                coords[i * 2] = points[i].X;
                coords[(i * 2) + 1] = points[i].Y;
            }

            var delaunay = XDelaunator2D.Triangulate(coords, epsilon);
            var mesh = new Mesh2D(points.Count, delaunay.Triangles.Length / 3);
            for (var i = 0; i < points.Count; i++)
            {
                mesh.AddVertex(points[i]);
            }

            var triangleCount = delaunay.Triangles.Length / 3;
            for (var t = 0; t < triangleCount; t++)
            {
                var i0 = delaunay.Triangles[t * 3];
                var i1 = delaunay.Triangles[(t * 3) + 1];
                var i2 = delaunay.Triangles[(t * 3) + 2];
                var centroid = new Vector2d(
                    (points[i0].X + points[i1].X + points[i2].X) / 3.0,
                    (points[i0].Y + points[i1].Y + points[i2].Y) / 3.0);

                if (!IsPointInsideMesh(centroid, domain, epsilon))
                {
                    continue;
                }

                if (XGeometry2.Orient2D(points[i0], points[i1], points[i2]) < 0.0)
                {
                    (i1, i2) = (i2, i1);
                }

                mesh.AddTriangle(i0, i1, i2);
            }

            if (mesh.CountTriangles == 0)
            {
                return XDelaunator2D.ToMesh(coords, delaunay);
            }

            return mesh;
        }

        /// <summary>
        /// Ищет точку вставки для нарушения качества.
        /// </summary>
        private static bool TryFindInsertionPoint(Mesh2D mesh, in TriangulationOptions2D options, out Vector2d point)
        {
            point = Vector2d.Zero;
            var bestScore = 0.0;
            var found = false;

            for (var i = 0; i < mesh.CountTriangles; i++)
            {
                var triangle = mesh.Triangles[i];
                var a = mesh.Vertices[triangle.IndexVertex0];
                var b = mesh.Vertices[triangle.IndexVertex1];
                var c = mesh.Vertices[triangle.IndexVertex2];
                ComputeTriangleMetrics(a, b, c, out var minAngle, out var area, out var maxEdge);

                var candidate = default(Vector2d);
                var score = 0.0;

                if (options.MaximumArea > 0.0 && area > options.MaximumArea)
                {
                    candidate = new Vector2d((a.X + b.X + c.X) / 3.0, (a.Y + b.Y + c.Y) / 3.0);
                    score = area / options.MaximumArea;
                }
                else if (options.MaximumEdgeLength > 0.0 && maxEdge > options.MaximumEdgeLength)
                {
                    candidate = LongestEdgeMidpoint(a, b, c);
                    score = maxEdge / options.MaximumEdgeLength;
                }
                else if (options.MinimumAngle > 0.0 && minAngle < options.MinimumAngle)
                {
                    candidate = LongestEdgeMidpoint(a, b, c);
                    score = options.MinimumAngle / Math.Max(minAngle, 1e-9);
                }
                else
                {
                    continue;
                }

                if (!found || score > bestScore)
                {
                    found = true;
                    bestScore = score;
                    point = candidate;
                }
            }

            return found;
        }

        /// <summary>
        /// Ищет середину самого длинного «плохого» ребра.
        /// </summary>
        private static bool TryFindLongestEdgeMidpoint(Mesh2D mesh, in TriangulationOptions2D options, out Vector2d point)
        {
            point = Vector2d.Zero;
            var bestLength = 0.0;
            var found = false;

            for (var i = 0; i < mesh.CountTriangles; i++)
            {
                var triangle = mesh.Triangles[i];
                var a = mesh.Vertices[triangle.IndexVertex0];
                var b = mesh.Vertices[triangle.IndexVertex1];
                var c = mesh.Vertices[triangle.IndexVertex2];
                ComputeTriangleMetrics(a, b, c, out var minAngle, out var area, out var maxEdge);

                var isBad = (options.MaximumArea > 0.0 && area > options.MaximumArea)
                    || (options.MaximumEdgeLength > 0.0 && maxEdge > options.MaximumEdgeLength)
                    || (options.MinimumAngle > 0.0 && minAngle < options.MinimumAngle);

                if (!isBad)
                {
                    continue;
                }

                if (!found || maxEdge > bestLength)
                {
                    found = true;
                    bestLength = maxEdge;
                    point = LongestEdgeMidpoint(a, b, c);
                }
            }

            return found;
        }

        /// <summary>
        /// Возвращает середину самого длинного ребра треугольника.
        /// </summary>
        private static Vector2d LongestEdgeMidpoint(in Vector2d a, in Vector2d b, in Vector2d c)
        {
            var ab = DistanceSquared(a, b);
            var bc = DistanceSquared(b, c);
            var ca = DistanceSquared(c, a);

            if (ab >= bc && ab >= ca)
            {
                return new Vector2d((a.X + b.X) * 0.5, (a.Y + b.Y) * 0.5);
            }

            if (bc >= ab && bc >= ca)
            {
                return new Vector2d((b.X + c.X) * 0.5, (b.Y + c.Y) * 0.5);
            }

            return new Vector2d((c.X + a.X) * 0.5, (c.Y + a.Y) * 0.5);
        }

        /// <summary>
        /// Проверяет, лежит ли точка внутри хотя бы одного треугольника сетки.
        /// </summary>
        private static bool IsPointInsideMesh(in Vector2d point, Mesh2D mesh, double epsilon)
        {
            for (var i = 0; i < mesh.CountTriangles; i++)
            {
                var triangle = mesh.Triangles[i];
                var a = mesh.Vertices[triangle.IndexVertex0];
                var b = mesh.Vertices[triangle.IndexVertex1];
                var c = mesh.Vertices[triangle.IndexVertex2];
                if (IsPointInTriangle(point, a, b, c, epsilon))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Проверяет попадание точки в треугольник.
        /// </summary>
        private static bool IsPointInTriangle(in Vector2d point, in Vector2d a, in Vector2d b, in Vector2d c, double epsilon)
        {
            var o1 = XGeometry2.Orient2D(in a, in b, in point);
            var o2 = XGeometry2.Orient2D(in b, in c, in point);
            var o3 = XGeometry2.Orient2D(in c, in a, in point);
            var hasNeg = (o1 < -epsilon) || (o2 < -epsilon) || (o3 < -epsilon);
            var hasPos = (o1 > epsilon) || (o2 > epsilon) || (o3 > epsilon);
            return !(hasNeg && hasPos);
        }

        /// <summary>
        /// Проверяет близость к существующим точкам.
        /// </summary>
        private static bool IsNearExisting(in Vector2d point, List<Vector2d> points, double epsilon)
        {
            var threshold = epsilon * epsilon;
            for (var i = 0; i < points.Count; i++)
            {
                if (DistanceSquared(point, points[i]) <= threshold)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Угол при вершине между сторонами adjacentA/adjacentB напротив opposite (°).
        /// </summary>
        private static double AngleDegrees(double adjacentA, double adjacentB, double opposite)
        {
            var cos = ((adjacentA * adjacentA) + (adjacentB * adjacentB) - (opposite * opposite))
                / (2.0 * adjacentA * adjacentB);
            cos = Math.Clamp(cos, -1.0, 1.0);
            return Math.Acos(cos) * XMathConstants.RadianToDegree_D;
        }

        private static double Distance(in Vector2d a, in Vector2d b)
        {
            return Math.Sqrt(DistanceSquared(a, b));
        }

        private static double DistanceSquared(in Vector2d a, in Vector2d b)
        {
            var dx = a.X - b.X;
            var dy = a.Y - b.Y;
            return (dx * dx) + (dy * dy);
        }
        #endregion
    }
    /**@}*/
}
