using System;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Статический класс релаксации Ллойда для облаков точек.
    /// </summary>
    /// <remarks>
    /// Итеративно сдвигает сайты в центроиды ячеек Вороного и перестраивает триангуляцию Делоне.
    /// </remarks>
    public static class XLloydRelaxation
    {
        #region Const
        /// <summary>
        /// Число итераций по умолчанию.
        /// </summary>
        public const int DefaultIterations = 3;
        #endregion

        #region Main methods
        /// <summary>
        /// Выполняет релаксацию Ллойда для набора точек.
        /// </summary>
        /// <param name="points">Исходные точки.</param>
        /// <param name="iterations">Число итераций.</param>
        /// <param name="bounds">Ограничивающий прямоугольник для обрезки ячеек.</param>
        /// <param name="epsilon">Допуск триангуляции.</param>
        /// <returns>Сглаженная сетка.</returns>
        public static Mesh2D Relax(
            ReadOnlySpan<Vector2d> points,
            int iterations = DefaultIterations,
            Rect2d? bounds = null,
            double epsilon = XMathConstants.Epsilon_D)
        {
            if (points.Length < 3)
            {
                throw new ArgumentException("<points> must contain at least 3 points. Code: XLloydRelaxation.Relax.01");
            }

            if (iterations < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(iterations), "<iterations> must be non-negative. Code: XLloydRelaxation.Relax.02");
            }

            var sites = new Vector2d[points.Length];
            points.CopyTo(sites);

            var clip = bounds ?? ComputeBounds(sites);
            Mesh2D mesh = Triangulate(sites, epsilon);

            for (var iteration = 0; iteration < iterations; iteration++)
            {
                var diagram = XVoronoi2D.Build(mesh, clip);
                var moved = new Vector2d[sites.Length];
                Array.Copy(sites, moved, sites.Length);

                for (var i = 0; i < diagram.CountCells; i++)
                {
                    var cell = diagram.Cells[i];
                    if (cell.SiteIndex < 0 || cell.SiteIndex >= moved.Length)
                    {
                        continue;
                    }

                    var centroid = XVoronoi2D.ComputeCellCentroid(cell);
                    moved[cell.SiteIndex] = Clamp(centroid, clip);
                }

                sites = moved;
                mesh = Triangulate(sites, epsilon);
            }

            return mesh;
        }

        /// <summary>
        /// Выполняет релаксацию Ллойда для плоского массива координат.
        /// </summary>
        /// <param name="coords">Чередующиеся XY.</param>
        /// <param name="iterations">Число итераций.</param>
        /// <param name="bounds">Ограничивающий прямоугольник.</param>
        /// <param name="epsilon">Допуск.</param>
        /// <returns>Сглаженная сетка.</returns>
        public static Mesh2D Relax(
            ReadOnlySpan<double> coords,
            int iterations = DefaultIterations,
            Rect2d? bounds = null,
            double epsilon = XMathConstants.Epsilon_D)
        {
            if (coords.Length % 2 != 0)
            {
                throw new ArgumentException("<coords> length must be even. Code: XLloydRelaxation.Relax.03");
            }

            var points = new Vector2d[coords.Length / 2];
            for (var i = 0; i < points.Length; i++)
            {
                points[i] = new Vector2d(coords[i * 2], coords[(i * 2) + 1]);
            }

            return Relax(points, iterations, bounds, epsilon);
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Строит триангуляцию Делоне по текущим сайтам.
        /// </summary>
        /// <remarks>
        /// Сохраняет исходное число вершин. Почти совпадающие точки слегка разводятся,
        /// чтобы Delaunay оставался определённым после прижатия центроидов к границе.
        /// </remarks>
        /// <param name="sites">Массив сайтов.</param>
        /// <param name="epsilon">Допуск совпадения точек.</param>
        /// <returns>Сетка триангуляции.</returns>
        private static Mesh2D Triangulate(Vector2d[] sites, double epsilon)
        {
            var unique = new Vector2d[sites.Length];
            Array.Copy(sites, unique, sites.Length);
            for (var i = 0; i < unique.Length; i++)
            {
                for (var j = 0; j < i; j++)
                {
                    var dx = unique[i].X - unique[j].X;
                    var dy = unique[i].Y - unique[j].Y;
                    if (((dx * dx) + (dy * dy)) <= (epsilon * epsilon))
                    {
                        unique[i] = new Vector2d(unique[i].X + ((i + 1) * epsilon * 10.0), unique[i].Y + ((i + 1) * epsilon * 10.0));
                        break;
                    }
                }
            }

            var coords = new double[unique.Length * 2];
            for (var i = 0; i < unique.Length; i++)
            {
                coords[i * 2] = unique[i].X;
                coords[(i * 2) + 1] = unique[i].Y;
            }

            var result = XDelaunator2D.Triangulate(coords, epsilon);
            return XDelaunator2D.ToMesh(coords, result);
        }

        /// <summary>
        /// Вычисляет ограничивающий прямоугольник по набору сайтов.
        /// </summary>
        /// <param name="sites">Массив сайтов.</param>
        /// <returns>Ограничивающий прямоугольник.</returns>
        private static Rect2d ComputeBounds(Vector2d[] sites)
        {
            var minX = double.PositiveInfinity;
            var minY = double.PositiveInfinity;
            var maxX = double.NegativeInfinity;
            var maxY = double.NegativeInfinity;
            for (var i = 0; i < sites.Length; i++)
            {
                var p = sites[i];
                if (p.X < minX) minX = p.X;
                if (p.Y < minY) minY = p.Y;
                if (p.X > maxX) maxX = p.X;
                if (p.Y > maxY) maxY = p.Y;
            }

            return new Rect2d(minX, minY, Math.Max(maxX - minX, XMathConstants.Epsilon_D), Math.Max(maxY - minY, XMathConstants.Epsilon_D));
        }

        /// <summary>
        /// Прижимает точку к границам заданного прямоугольника.
        /// </summary>
        /// <param name="point">Исходная точка.</param>
        /// <param name="bounds">Прямоугольник ограничения.</param>
        /// <returns>Точка внутри или на границе прямоугольника.</returns>
        private static Vector2d Clamp(in Vector2d point, in Rect2d bounds)
        {
            return new Vector2d(
                Math.Clamp(point.X, bounds.X, bounds.Right),
                Math.Clamp(point.Y, bounds.Y, bounds.Bottom));
        }
        #endregion
    }
    /**@}*/
}
