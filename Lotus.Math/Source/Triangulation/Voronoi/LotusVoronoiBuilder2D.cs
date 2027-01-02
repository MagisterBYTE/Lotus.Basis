using System;
using System.Collections.Generic;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Статический класс построения диаграммы Вороного по триангуляции Делоне.
    /// </summary>
    public static class XVoronoi2D
    {
        #region Main methods
        /// <summary>
        /// Строит диаграмму Вороного по сетке.
        /// </summary>
        /// <param name="mesh">Сетка Делоне.</param>
        /// <param name="clipBounds">Прямоугольник обрезки. Если null — расширенный bounding box сетки.</param>
        /// <returns>Диаграмма Вороного.</returns>
        public static VoronoiDiagram2D Build(Mesh2D mesh, Rect2d? clipBounds = null)
        {
            if (mesh == null)
            {
                throw new ArgumentNullException(nameof(mesh));
            }

            if (mesh.CountTriangles == 0)
            {
                throw new ArgumentException("<mesh> must contain at least one triangle. Code: XVoronoi2D.Build.01", nameof(mesh));
            }

            EnsureDelaunayHalfedges(mesh, out var vertices, out var triangles, out var halfedges);

            var bounds = clipBounds ?? ExpandBounds(mesh.Bounds, 0.1);
            var circumcenters = new Vector2d[triangles.Length / 3];
            for (var t = 0; t < circumcenters.Length; t++)
            {
                var i0 = triangles[t * 3];
                var i1 = triangles[(t * 3) + 1];
                var i2 = triangles[(t * 3) + 2];
                circumcenters[t] = ComputeCircumcenter(vertices[i0], vertices[i1], vertices[i2]);
            }

            var diagram = new VoronoiDiagram2D();
            diagram.SetClipBounds(bounds);
            diagram.SetSites(vertices);

            var seen = new HashSet<int>();
            var cellPoints = new List<Vector2d>(8);
            var neighbors = new List<int>(8);
            var vertexIds = new List<int>(8);

            for (var edge = 0; edge < triangles.Length; edge++)
            {
                var siteIndex = triangles[NextHalfedge(edge)];
                if (!seen.Add(siteIndex))
                {
                    continue;
                }

                cellPoints.Clear();
                neighbors.Clear();
                vertexIds.Clear();
                var isBorder = false;

                foreach (var spoke in EdgesAroundPoint(edge, halfedges))
                {
                    var triangleIndex = TriangleOfEdge(spoke);
                    vertexIds.Add(triangleIndex);
                    var center = circumcenters[triangleIndex];
                    var opposite = halfedges[spoke];
                    if (opposite == -1)
                    {
                        isBorder = true;
                        var e0 = triangles[spoke];
                        var e1 = triangles[NextHalfedge(spoke)];
                        var midpoint = new Vector2d(
                            (vertices[e0].X + vertices[e1].X) * 0.5,
                            (vertices[e0].Y + vertices[e1].Y) * 0.5);
                        var clipped = ClipRayToBounds(center, midpoint, bounds);
                        cellPoints.Add(ClampToBounds(center, bounds));
                        cellPoints.Add(clipped);
                    }
                    else
                    {
                        cellPoints.Add(ClampToBounds(center, bounds));
                        var neighborSite = triangles[opposite];
                        if (neighborSite != siteIndex && !neighbors.Contains(neighborSite))
                        {
                            neighbors.Add(neighborSite);
                        }
                    }
                }

                if (cellPoints.Count == 0)
                {
                    continue;
                }

                diagram.AddCell(new VoronoiCell2D(
                    siteIndex,
                    vertices[siteIndex],
                    cellPoints.ToArray(),
                    vertexIds.ToArray(),
                    neighbors.ToArray(),
                    isBorder ? 1 : 0));
            }

            return diagram;
        }

        /// <summary>
        /// Вычисляет центроид ячейки Вороного.
        /// </summary>
        /// <param name="cell">Ячейка.</param>
        /// <returns>Центроид.</returns>
        public static Vector2d ComputeCellCentroid(in VoronoiCell2D cell)
        {
            var points = cell.Vertices;
            if (points == null || points.Length == 0)
            {
                return Vector2d.Zero;
            }

            if (points.Length == 1)
            {
                return points[0];
            }

            if (points.Length == 2)
            {
                return new Vector2d((points[0].X + points[1].X) * 0.5, (points[0].Y + points[1].Y) * 0.5);
            }

            var areaAccum = 0.0;
            var centerX = 0.0;
            var centerY = 0.0;
            for (var i = 0; i < points.Length; i++)
            {
                var j = (i + 1) % points.Length;
                var cross = (points[i].X * points[j].Y) - (points[j].X * points[i].Y);
                areaAccum += cross;
                centerX += (points[i].X + points[j].X) * cross;
                centerY += (points[i].Y + points[j].Y) * cross;
            }

            if (Math.Abs(areaAccum) < XMathConstants.Epsilon_D)
            {
                var sx = 0.0;
                var sy = 0.0;
                for (var i = 0; i < points.Length; i++)
                {
                    sx += points[i].X;
                    sy += points[i].Y;
                }

                return new Vector2d(sx / points.Length, sy / points.Length);
            }

            areaAccum *= 3.0;
            return new Vector2d(centerX / areaAccum, centerY / areaAccum);
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Гарантирует наличие halfedges через повторную триангуляцию при необходимости.
        /// </summary>
        private static void EnsureDelaunayHalfedges(
            Mesh2D mesh,
            out Vector2d[] vertices,
            out int[] triangles,
            out int[] halfedges)
        {
            vertices = new Vector2d[mesh.CountVertices];
            for (var i = 0; i < mesh.CountVertices; i++)
            {
                vertices[i] = mesh.Vertices[i];
            }

            if (mesh.Halfedges != null && mesh.Halfedges.Length == mesh.CountTriangles * 3)
            {
                triangles = new int[mesh.CountTriangles * 3];
                mesh.CopyTrianglesTo(triangles);
                halfedges = (int[])mesh.Halfedges.Clone();
                return;
            }

            var coords = new double[vertices.Length * 2];
            for (var i = 0; i < vertices.Length; i++)
            {
                coords[i * 2] = vertices[i].X;
                coords[(i * 2) + 1] = vertices[i].Y;
            }

            var result = XDelaunator2D.Triangulate(coords);
            triangles = result.Triangles;
            halfedges = result.Halfedges;
        }

        private static IEnumerable<int> EdgesAroundPoint(int start, int[] halfedges)
        {
            var incoming = start;
            do
            {
                yield return incoming;
                var outgoing = NextHalfedge(incoming);
                incoming = halfedges[outgoing];
            }
            while (incoming != -1 && incoming != start);
        }

        private static int NextHalfedge(int edge) => (edge % 3 == 2) ? edge - 2 : edge + 1;

        private static int TriangleOfEdge(int edge) => edge / 3;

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

        private static Rect2d ExpandBounds(in Rect2d bounds, double relativePadding)
        {
            if (bounds.IsEmpty)
            {
                return new Rect2d(-1, -1, 2, 2);
            }

            var padX = Math.Max(bounds.Width * relativePadding, 1e-6);
            var padY = Math.Max(bounds.Height * relativePadding, 1e-6);
            return new Rect2d(bounds.X - padX, bounds.Y - padY, bounds.Width + (2 * padX), bounds.Height + (2 * padY));
        }

        private static Vector2d ClampToBounds(in Vector2d point, in Rect2d bounds)
        {
            var x = Math.Clamp(point.X, bounds.X, bounds.Right);
            var y = Math.Clamp(point.Y, bounds.Y, bounds.Bottom);
            return new Vector2d(x, y);
        }

        private static Vector2d ClipRayToBounds(in Vector2d origin, in Vector2d through, in Rect2d bounds)
        {
            var dirX = through.X - origin.X;
            var dirY = through.Y - origin.Y;
            var length = Math.Sqrt((dirX * dirX) + (dirY * dirY));
            if (length < XMathConstants.Epsilon_D)
            {
                return ClampToBounds(origin, bounds);
            }

            dirX /= length;
            dirY /= length;

            // Large step to guarantee leaving the box, then clamp.
            var far = new Vector2d(
                origin.X + (dirX * (bounds.Width + bounds.Height + 1.0) * 2.0),
                origin.Y + (dirY * (bounds.Width + bounds.Height + 1.0) * 2.0));
            return ClampToBounds(far, bounds);
        }
        #endregion
    }
    /**@}*/
}
