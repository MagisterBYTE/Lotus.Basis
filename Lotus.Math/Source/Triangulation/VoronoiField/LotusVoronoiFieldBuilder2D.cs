using System;
using System.Collections.Generic;
using System.Linq;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Статический построитель топологии <see cref="VoronoiField2D"/> из триангуляции Делоне.
    /// </summary>
    public static class XVoronoiFieldBuilder2D
    {
        #region Main methods
        /// <summary>
        /// Пересобирает ячейки и вершины: Sites + Boundary → Делоне → топология Вороного.
        /// </summary>
        /// <param name="field">Целевое поле.</param>
        /// <param name="delaunayBuilder">Реализация триангуляции Делоне.</param>
        public static void Rebuild(VoronoiField2D field, IDelaunayBuilder delaunayBuilder)
        {
            if (field == null)
            {
                throw new ArgumentNullException(nameof(field));
            }

            if (delaunayBuilder == null)
            {
                throw new ArgumentNullException(nameof(delaunayBuilder));
            }

            var siteCount = field.Sites.Length;
            var all = ConcatSitesAndBoundary(field.Sites, field.Boundary);
            var delaunay = delaunayBuilder.Build(all);
            ApplyDelaunay(field, delaunay, all, siteCount);
        }

        /// <summary>
        /// Записывает в поле топологию из готовой триангуляции Делоне.
        /// </summary>
        /// <param name="field">Целевое поле.</param>
        /// <param name="delaunay">Результат Делоне.</param>
        /// <param name="points">Точки: сначала сайты, затем boundary.</param>
        /// <param name="siteCount">Число сайтов без boundary.</param>
        public static void ApplyDelaunay(
            VoronoiField2D field,
            IDelaunay delaunay,
            IReadOnlyList<Vector2d> points,
            int siteCount)
        {
            if (field == null)
            {
                throw new ArgumentNullException(nameof(field));
            }

            if (delaunay == null)
            {
                throw new ArgumentNullException(nameof(delaunay));
            }

            if (points == null)
            {
                throw new ArgumentNullException(nameof(points));
            }

            if (siteCount < 0 || siteCount > points.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(siteCount), "<siteCount> is out of range. Code: XVoronoiFieldBuilder2D.ApplyDelaunay.01");
            }

            var previousStableIds = field.Cells?.StableIds;
            var previousHeight = field.Cells?.Height;
            var (cells, vertices) = BuildTopology(delaunay, points, siteCount);
            if (previousStableIds != null && previousStableIds.Length == siteCount)
            {
                cells.StableIds = previousStableIds;
            }

            if (previousHeight != null && previousHeight.Length == siteCount)
            {
                cells.Height = previousHeight;
            }

            field.Cells = cells;
            field.Vertices = vertices;
            field.EnsureStableIds();
        }

        /// <summary>
        /// Строит топологию Вороного из halfedge-триангуляции Делоне.
        /// </summary>
        /// <param name="delaunay">Триангуляция.</param>
        /// <param name="points">Все точки Делоне.</param>
        /// <param name="siteCount">Число ячеек; индексы ≥ siteCount — boundary.</param>
        /// <returns>Топология ячеек и вершин.</returns>
        public static (VoronoiCells2D Cells, VoronoiVertices2D Vertices) BuildTopology(
            IDelaunay delaunay,
            IReadOnlyList<Vector2d> points,
            int siteCount)
        {
            if (delaunay == null)
            {
                throw new ArgumentNullException(nameof(delaunay));
            }

            if (points == null)
            {
                throw new ArgumentNullException(nameof(points));
            }

            if (siteCount < 0 || siteCount > points.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(siteCount), "<siteCount> is out of range. Code: XVoronoiFieldBuilder2D.BuildTopology.01");
            }

            var triangles = delaunay.Triangles;
            var halfedges = delaunay.Halfedges;

            var cellVertices = new int[siteCount][];
            var cellNeighbors = new int[siteCount][];
            var cellBorder = new int[siteCount];
            var vertexPositions = new Dictionary<int, Vector2d>();
            var vertexNeighbors = new Dictionary<int, int[]>();
            var vertexCells = new Dictionary<int, int[]>();

            for (var e = 0; e < triangles.Length; e++)
            {
                var p = triangles[NextHalfedge(e)];
                if (p < siteCount && cellNeighbors[p] == null)
                {
                    var edges = EdgesAroundPoint(halfedges, e);
                    cellVertices[p] = edges.Select(TriangleOfEdge).ToArray();
                    cellNeighbors[p] = edges
                        .Select(edge => triangles[edge])
                        .Where(c => c < siteCount)
                        .ToArray();
                    cellBorder[p] = edges.Count > cellNeighbors[p].Length ? 1 : 0;
                }

                var t = TriangleOfEdge(e);
                if (!vertexPositions.ContainsKey(t))
                {
                    vertexPositions[t] = TriangleCenter(triangles, points, t);
                    vertexNeighbors[t] = TrianglesAdjacentToTriangle(halfedges, t);
                    vertexCells[t] = PointsOfTriangle(triangles, t);
                }
            }

            for (var i = 0; i < siteCount; i++)
            {
                cellVertices[i] ??= [];
                cellNeighbors[i] ??= [];
            }

            var maxVertex = vertexPositions.Count == 0 ? 0 : vertexPositions.Keys.Max() + 1;
            var vPositions = new Vector2d[maxVertex];
            var vNeighbors = new int[maxVertex][];
            var vCells = new int[maxVertex][];
            for (var i = 0; i < maxVertex; i++)
            {
                vPositions[i] = vertexPositions.TryGetValue(i, out var pos) ? pos : default;
                vNeighbors[i] = vertexNeighbors.TryGetValue(i, out var vn) ? vn : [];
                vCells[i] = vertexCells.TryGetValue(i, out var vc) ? vc : [];
            }

            var cells = new VoronoiCells2D
            {
                Indexes = Enumerable.Range(0, siteCount).ToArray(),
                VertexIds = cellVertices,
                Neighbors = cellNeighbors,
                Border = cellBorder,
                Height = new float[siteCount]
            };

            var vertices = new VoronoiVertices2D
            {
                Positions = vPositions,
                NeighborVertices = vNeighbors,
                AdjacentCells = vCells
            };

            return (cells, vertices);
        }

        /// <summary>
        /// Склеивает сайты и boundary в один массив (сайты идут первыми).
        /// </summary>
        /// <param name="sites">Центры ячеек.</param>
        /// <param name="boundary">Точки границы.</param>
        /// <returns>Объединённый массив.</returns>
        public static Vector2d[] ConcatSitesAndBoundary(Vector2d[] sites, Vector2d[] boundary)
        {
            if (sites == null)
            {
                throw new ArgumentNullException(nameof(sites));
            }

            if (boundary == null)
            {
                throw new ArgumentNullException(nameof(boundary));
            }

            if (boundary.Length == 0)
            {
                return sites;
            }

            var all = new Vector2d[sites.Length + boundary.Length];
            Array.Copy(sites, 0, all, 0, sites.Length);
            Array.Copy(boundary, 0, all, sites.Length, boundary.Length);
            return all;
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Обходит полурёбра вокруг точки.
        /// </summary>
        private static List<int> EdgesAroundPoint(int[] halfedges, int start)
        {
            var result = new List<int>(8);
            var incoming = start;
            do
            {
                result.Add(incoming);
                var outgoing = NextHalfedge(incoming);
                incoming = halfedges[outgoing];
            }
            while (incoming != -1 && incoming != start && result.Count < 32);

            return result;
        }

        /// <summary>
        /// Индексы трёх вершин треугольника.
        /// </summary>
        private static int[] PointsOfTriangle(int[] triangles, int t)
        {
            var e0 = 3 * t;
            return [triangles[e0], triangles[e0 + 1], triangles[e0 + 2]];
        }

        /// <summary>
        /// Индексы треугольников, смежных со сторонами треугольника.
        /// </summary>
        private static int[] TrianglesAdjacentToTriangle(int[] halfedges, int t)
        {
            var result = new int[3];
            for (var i = 0; i < 3; i++)
            {
                var opposite = halfedges[(3 * t) + i];
                result[i] = TriangleOfEdge(opposite);
            }

            return result;
        }

        /// <summary>
        /// Circumcenter треугольника = вершина ячейки Вороного.
        /// </summary>
        private static Vector2d TriangleCenter(int[] triangles, IReadOnlyList<Vector2d> points, int t)
        {
            var ids = PointsOfTriangle(triangles, t);
            return ComputeCircumcenter(points[ids[0]], points[ids[1]], points[ids[2]]);
        }

        /// <summary>
        /// Вычисляет центр описанной окружности; при вырождении — центроид.
        /// </summary>
        private static Vector2d ComputeCircumcenter(in Vector2d a, in Vector2d b, in Vector2d c)
        {
            var dx = b.X - a.X;
            var dy = b.Y - a.Y;
            var ex = c.X - a.X;
            var ey = c.Y - a.Y;
            var bl = (dx * dx) + (dy * dy);
            var cl = (ex * ex) + (ey * ey);
            var cross = (dx * ey) - (dy * ex);
            if (Math.Abs(cross) < XMathConstants.Epsilon_D)
            {
                return new Vector2d((a.X + b.X + c.X) / 3.0, (a.Y + b.Y + c.Y) / 3.0);
            }

            var d = 0.5 / cross;
            return new Vector2d(
                a.X + (((ey * bl) - (dy * cl)) * d),
                a.Y + (((dx * cl) - (ex * bl)) * d));
        }

        /// <summary>
        /// Индекс треугольника по полуребру.
        /// </summary>
        private static int TriangleOfEdge(int e) => e < 0 ? -1 : e / 3;

        /// <summary>
        /// Следующее полуребро в треугольнике.
        /// </summary>
        private static int NextHalfedge(int e) => e % 3 == 2 ? e - 2 : e + 1;
        #endregion
    }
    /**@}*/
}
