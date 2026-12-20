using System;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Результат триангуляции Делоне по облаку точек.
    /// </summary>
    public readonly struct DelaunatorResult2D : IDelaunay
    {
        #region Properties
        /// <summary>
        /// Индексы вершин треугольников (тройки).
        /// </summary>
        public int[] Triangles { get; }

        /// <summary>
        /// Полурёбра: противоположное полуребро или -1.
        /// </summary>
        public int[] Halfedges { get; }

        /// <summary>
        /// Индексы вершин выпуклой оболочки по обходу.
        /// </summary>
        public int[] Hull { get; }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="triangles">Индексы треугольников.</param>
        /// <param name="halfedges">Полурёбра.</param>
        /// <param name="hull">Оболочка.</param>
        public DelaunatorResult2D(int[] triangles, int[] halfedges, int[] hull)
        {
            Triangles = triangles ?? throw new ArgumentNullException(nameof(triangles));
            Halfedges = halfedges ?? throw new ArgumentNullException(nameof(halfedges));
            Hull = hull ?? throw new ArgumentNullException(nameof(hull));
        }
        #endregion
    }

    /// <summary>
    /// Статический класс триангуляции Делоне для облака точек.
    /// </summary>
    /// <remarks>
    /// Реализация основана на алгоритме Delaunator (Mapbox / delaunator-sharp), адаптирована под типы Lotus.Math.
    /// </remarks>
    public static class XDelaunator2D
    {
        #region Const
        private const double DefaultEpsilon = 2.2204460492503131e-16; // 2^-52
        private const int EdgeStackSize = 512;
        #endregion

        #region Main methods
        /// <summary>
        /// Выполняет триангуляцию Делоне по плоскому массиву координат XY.
        /// </summary>
        /// <param name="coords">Чередующиеся координаты XY.</param>
        /// <param name="epsilon">Допуск для отбрасывания почти совпадающих точек.</param>
        /// <returns>Результат триангуляции.</returns>
        public static DelaunatorResult2D Triangulate(ReadOnlySpan<double> coords, double epsilon = DefaultEpsilon)
        {
            return Triangulate(coords, null, epsilon);
        }

        /// <summary>
        /// Выполняет триангуляцию Делоне с опциональными переиспользуемыми буферами.
        /// </summary>
        /// <param name="coords">Чередующиеся координаты XY.</param>
        /// <param name="buffers">Переиспользуемые буферы или null.</param>
        /// <param name="epsilon">Допуск для отбрасывания почти совпадающих точек.</param>
        /// <returns>Результат триангуляции.</returns>
        public static DelaunatorResult2D Triangulate(ReadOnlySpan<double> coords, TriangulationBuffers2D? buffers, double epsilon = DefaultEpsilon)
        {
            if (coords.Length % 2 != 0)
            {
                throw new ArgumentException("<coords> length must be even (interleaved XY). Code: XDelaunator2D.Triangulate.01", nameof(coords));
            }

            var pointCount = coords.Length / 2;
            if (pointCount < 3)
            {
                throw new ArgumentException("<coords> must describe at least 3 points. Code: XDelaunator2D.Triangulate.02", nameof(coords));
            }

            if (epsilon < 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(epsilon), "<epsilon> must be non-negative. Code: XDelaunator2D.Triangulate.03");
            }

            var engine = new DelaunatorEngine(coords, buffers, epsilon);
            return engine.Run();
        }

        /// <summary>
        /// Строит <see cref="Mesh2D"/> по результату триангуляции и исходным координатам.
        /// </summary>
        /// <param name="coords">Исходные координаты XY.</param>
        /// <param name="result">Результат триангуляции.</param>
        /// <returns>Сетка.</returns>
        public static Mesh2D ToMesh(ReadOnlySpan<double> coords, in DelaunatorResult2D result)
        {
            return Mesh2D.FromArrays(coords, result.Triangles, result.Halfedges);
        }
        #endregion

        #region Nested types
        /// <summary>
        /// Внутренний движок инкрементальной триангуляции.
        /// </summary>
        private sealed class DelaunatorEngine
        {
            #region Fields
            private readonly double[] _coords;
            private readonly double _epsilon;
            private readonly int[] _edgeStack;
            private readonly int _hashSize;
            private readonly int[] _hullPrev;
            private readonly int[] _hullNext;
            private readonly int[] _hullTri;
            private readonly int[] _hullHash;

            private int[] _triangles;
            private int[] _halfedges;
            private int _trianglesLength;
            private double _centerX;
            private double _centerY;
            private int _hullStart;
            private int _hullSize;
            #endregion

            #region Constructors
            public DelaunatorEngine(ReadOnlySpan<double> coords, TriangulationBuffers2D? buffers, double epsilon)
            {
                var pointCount = coords.Length / 2;
                _coords = new double[coords.Length];
                coords.CopyTo(_coords);
                _epsilon = epsilon <= 0.0 ? DefaultEpsilon : epsilon;
                _edgeStack = new int[EdgeStackSize];

                var maxTriangles = Math.Max(2 * pointCount - 5, 1);
                var triangleIndexCount = maxTriangles * 3;
                if (buffers != null)
                {
                    _triangles = buffers.EnsureTriangles(triangleIndexCount);
                    _halfedges = buffers.EnsureHalfedges(triangleIndexCount);
                    Array.Clear(_triangles, 0, Math.Min(_triangles.Length, triangleIndexCount));
                    Array.Clear(_halfedges, 0, Math.Min(_halfedges.Length, triangleIndexCount));
                }
                else
                {
                    _triangles = new int[triangleIndexCount];
                    _halfedges = new int[triangleIndexCount];
                }

                _hashSize = (int)Math.Ceiling(Math.Sqrt(pointCount));
                _hullPrev = new int[pointCount];
                _hullNext = new int[pointCount];
                _hullTri = new int[pointCount];
                _hullHash = new int[_hashSize];
                Array.Fill(_hullHash, -1);
            }
            #endregion

            #region Main methods
            public DelaunatorResult2D Run()
            {
                var pointCount = _coords.Length / 2;
                var ids = new int[pointCount];

                var minX = double.PositiveInfinity;
                var minY = double.PositiveInfinity;
                var maxX = double.NegativeInfinity;
                var maxY = double.NegativeInfinity;

                for (var i = 0; i < pointCount; i++)
                {
                    var x = _coords[i * 2];
                    var y = _coords[(i * 2) + 1];
                    if (x < minX) minX = x;
                    if (y < minY) minY = y;
                    if (x > maxX) maxX = x;
                    if (y > maxY) maxY = y;
                    ids[i] = i;
                }

                var centerX = (minX + maxX) * 0.5;
                var centerY = (minY + maxY) * 0.5;

                var seed0 = 0;
                var minDistance = double.PositiveInfinity;
                for (var i = 0; i < pointCount; i++)
                {
                    var distance = DistanceSquared(centerX, centerY, _coords[i * 2], _coords[(i * 2) + 1]);
                    if (distance < minDistance)
                    {
                        seed0 = i;
                        minDistance = distance;
                    }
                }

                var seed0X = _coords[seed0 * 2];
                var seed0Y = _coords[(seed0 * 2) + 1];

                var seed1 = 0;
                minDistance = double.PositiveInfinity;
                for (var i = 0; i < pointCount; i++)
                {
                    if (i == seed0)
                    {
                        continue;
                    }

                    var distance = DistanceSquared(seed0X, seed0Y, _coords[i * 2], _coords[(i * 2) + 1]);
                    if (distance > 0.0 && distance < minDistance)
                    {
                        seed1 = i;
                        minDistance = distance;
                    }
                }

                var seed1X = _coords[seed1 * 2];
                var seed1Y = _coords[(seed1 * 2) + 1];

                var seed2 = 0;
                var minRadius = double.PositiveInfinity;
                for (var i = 0; i < pointCount; i++)
                {
                    if (i == seed0 || i == seed1)
                    {
                        continue;
                    }

                    var radius = CircumradiusSquared(seed0X, seed0Y, seed1X, seed1Y, _coords[i * 2], _coords[(i * 2) + 1]);
                    if (radius < minRadius)
                    {
                        seed2 = i;
                        minRadius = radius;
                    }
                }

                if (double.IsPositiveInfinity(minRadius))
                {
                    throw new ArgumentException("No Delaunay triangulation exists for this input (collinear points). Code: XDelaunator2D.Run.01");
                }

                var seed2X = _coords[seed2 * 2];
                var seed2Y = _coords[(seed2 * 2) + 1];

                // Delaunator Orient == standard Orient2D > 0; seed must be clockwise for the hull walk.
                if (XIntersect2D.Orient2D(seed0X, seed0Y, seed1X, seed1Y, seed2X, seed2Y) > 0.0)
                {
                    (seed1, seed2) = (seed2, seed1);
                    (seed1X, seed2X) = (seed2X, seed1X);
                    (seed1Y, seed2Y) = (seed2Y, seed1Y);
                }

                ComputeCircumcenter(seed0X, seed0Y, seed1X, seed1Y, seed2X, seed2Y, out _centerX, out _centerY);

                var distances = new double[pointCount];
                for (var i = 0; i < pointCount; i++)
                {
                    distances[i] = DistanceSquared(_coords[i * 2], _coords[(i * 2) + 1], _centerX, _centerY);
                }

                Quicksort(ids, distances, 0, pointCount - 1);

                _hullStart = seed0;
                _hullSize = 3;
                _hullNext[seed0] = _hullPrev[seed2] = seed1;
                _hullNext[seed1] = _hullPrev[seed0] = seed2;
                _hullNext[seed2] = _hullPrev[seed1] = seed0;

                _hullTri[seed0] = 0;
                _hullTri[seed1] = 1;
                _hullTri[seed2] = 2;

                _hullHash[HashKey(seed0X, seed0Y)] = seed0;
                _hullHash[HashKey(seed1X, seed1Y)] = seed1;
                _hullHash[HashKey(seed2X, seed2Y)] = seed2;

                _trianglesLength = 0;
                AddTriangle(seed0, seed1, seed2, -1, -1, -1);

                var previousX = 0.0;
                var previousY = 0.0;

                for (var k = 0; k < ids.Length; k++)
                {
                    var index = ids[k];
                    var x = _coords[index * 2];
                    var y = _coords[(index * 2) + 1];

                    if (k > 0 && Math.Abs(x - previousX) <= _epsilon && Math.Abs(y - previousY) <= _epsilon)
                    {
                        continue;
                    }

                    previousX = x;
                    previousY = y;

                    if (index == seed0 || index == seed1 || index == seed2)
                    {
                        continue;
                    }

                    var start = 0;
                    for (var j = 0; j < _hashSize; j++)
                    {
                        var key = HashKey(x, y);
                        start = _hullHash[(key + j) % _hashSize];
                        if (start != -1 && start != _hullNext[start])
                        {
                            break;
                        }
                    }

                    start = _hullPrev[start];
                    var edge = start;
                    var next = _hullNext[edge];

                    while (!IsOrientPositive(x, y, _coords[edge * 2], _coords[(edge * 2) + 1], _coords[next * 2], _coords[(next * 2) + 1]))
                    {
                        edge = next;
                        if (edge == start)
                        {
                            edge = int.MaxValue;
                            break;
                        }

                        next = _hullNext[edge];
                    }

                    if (edge == int.MaxValue)
                    {
                        continue;
                    }

                    var triangle = AddTriangle(edge, index, _hullNext[edge], -1, -1, _hullTri[edge]);
                    _hullTri[index] = Legalize(triangle + 2);
                    _hullTri[edge] = triangle;
                    _hullSize++;

                    var current = _hullNext[edge];
                    next = _hullNext[current];
                    while (IsOrientPositive(x, y, _coords[current * 2], _coords[(current * 2) + 1], _coords[next * 2], _coords[(next * 2) + 1]))
                    {
                        triangle = AddTriangle(current, index, next, _hullTri[index], -1, _hullTri[current]);
                        _hullTri[index] = Legalize(triangle + 2);
                        _hullNext[current] = current;
                        _hullSize--;
                        current = next;
                        next = _hullNext[current];
                    }

                    if (edge == start)
                    {
                        next = _hullPrev[edge];
                        while (IsOrientPositive(x, y, _coords[next * 2], _coords[(next * 2) + 1], _coords[edge * 2], _coords[(edge * 2) + 1]))
                        {
                            triangle = AddTriangle(next, index, edge, -1, _hullTri[edge], _hullTri[next]);
                            Legalize(triangle + 2);
                            _hullTri[next] = triangle;
                            _hullNext[edge] = edge;
                            _hullSize--;
                            edge = next;
                            next = _hullPrev[edge];
                        }
                    }

                    _hullStart = _hullPrev[index] = edge;
                    _hullNext[edge] = _hullPrev[current] = index;
                    _hullNext[index] = current;

                    _hullHash[HashKey(x, y)] = index;
                    _hullHash[HashKey(_coords[edge * 2], _coords[(edge * 2) + 1])] = edge;
                }

                var hull = new int[_hullSize];
                var hullIndex = _hullStart;
                for (var i = 0; i < _hullSize; i++)
                {
                    hull[i] = hullIndex;
                    hullIndex = _hullNext[hullIndex];
                }

                var triangles = new int[_trianglesLength];
                var halfedges = new int[_trianglesLength];
                Array.Copy(_triangles, triangles, _trianglesLength);
                Array.Copy(_halfedges, halfedges, _trianglesLength);

                return new DelaunatorResult2D(triangles, halfedges, hull);
            }
            #endregion

            #region Service methods
            private int Legalize(int halfedge)
            {
                var stackIndex = 0;
                var current = halfedge;
                int oppositePair;

                while (true)
                {
                    var opposite = _halfedges[current];
                    var baseA = current - (current % 3);
                    oppositePair = baseA + ((current + 2) % 3);

                    if (opposite == -1)
                    {
                        if (stackIndex == 0)
                        {
                            break;
                        }

                        current = _edgeStack[--stackIndex];
                        continue;
                    }

                    var baseB = opposite - (opposite % 3);
                    var aLeft = baseA + ((current + 1) % 3);
                    var bLeft = baseB + ((opposite + 2) % 3);

                    var p0 = _triangles[oppositePair];
                    var pr = _triangles[current];
                    var pl = _triangles[aLeft];
                    var p1 = _triangles[bLeft];

                    // Mesh triangles are clockwise; convert to CCW for XIntersect2D.InCircle.
                    var illegal = XIntersect2D.InCircle(
                        _coords[p0 * 2], _coords[(p0 * 2) + 1],
                        _coords[pl * 2], _coords[(pl * 2) + 1],
                        _coords[pr * 2], _coords[(pr * 2) + 1],
                        _coords[p1 * 2], _coords[(p1 * 2) + 1]);

                    if (illegal)
                    {
                        _triangles[current] = p1;
                        _triangles[opposite] = p0;

                        var halfedgeBLeft = _halfedges[bLeft];
                        if (halfedgeBLeft == -1)
                        {
                            var edge = _hullStart;
                            do
                            {
                                if (_hullTri[edge] == bLeft)
                                {
                                    _hullTri[edge] = current;
                                    break;
                                }

                                edge = _hullPrev[edge];
                            }
                            while (edge != _hullStart);
                        }

                        Link(current, halfedgeBLeft);
                        Link(opposite, _halfedges[oppositePair]);
                        Link(oppositePair, bLeft);

                        var bRight = baseB + ((opposite + 1) % 3);
                        if (stackIndex < _edgeStack.Length)
                        {
                            _edgeStack[stackIndex++] = bRight;
                        }
                    }
                    else
                    {
                        if (stackIndex == 0)
                        {
                            break;
                        }

                        current = _edgeStack[--stackIndex];
                    }
                }

                return oppositePair;
            }

            private int AddTriangle(int i0, int i1, int i2, int a, int b, int c)
            {
                var t = _trianglesLength;
                _triangles[t] = i0;
                _triangles[t + 1] = i1;
                _triangles[t + 2] = i2;
                Link(t, a);
                Link(t + 1, b);
                Link(t + 2, c);
                _trianglesLength += 3;
                return t;
            }

            private void Link(int a, int b)
            {
                _halfedges[a] = b;
                if (b != -1)
                {
                    _halfedges[b] = a;
                }
            }

            private int HashKey(double x, double y)
            {
                return (int)(Math.Floor(PseudoAngle(x - _centerX, y - _centerY) * _hashSize) % _hashSize);
            }

            private static bool IsOrientPositive(double px, double py, double qx, double qy, double rx, double ry)
            {
                return XIntersect2D.Orient2D(px, py, qx, qy, rx, ry) > 0.0;
            }

            private static double PseudoAngle(double dx, double dy)
            {
                var p = dx / (Math.Abs(dx) + Math.Abs(dy));
                return (dy > 0.0 ? 3.0 - p : 1.0 + p) / 4.0;
            }

            private static double DistanceSquared(double ax, double ay, double bx, double by)
            {
                var dx = ax - bx;
                var dy = ay - by;
                return (dx * dx) + (dy * dy);
            }

            private static double CircumradiusSquared(double ax, double ay, double bx, double by, double cx, double cy)
            {
                var dx = bx - ax;
                var dy = by - ay;
                var ex = cx - ax;
                var ey = cy - ay;
                var bl = (dx * dx) + (dy * dy);
                var cl = (ex * ex) + (ey * ey);
                var cross = (dx * ey) - (dy * ex);
                if (cross == 0.0)
                {
                    return double.PositiveInfinity;
                }

                var d = 0.5 / cross;
                var x = ((ey * bl) - (dy * cl)) * d;
                var y = ((dx * cl) - (ex * bl)) * d;
                return (x * x) + (y * y);
            }

            private static void ComputeCircumcenter(
                double ax, double ay, double bx, double by, double cx, double cy,
                out double centerX, out double centerY)
            {
                var dx = bx - ax;
                var dy = by - ay;
                var ex = cx - ax;
                var ey = cy - ay;
                var bl = (dx * dx) + (dy * dy);
                var cl = (ex * ex) + (ey * ey);
                var d = 0.5 / ((dx * ey) - (dy * ex));
                centerX = ax + (((ey * bl) - (dy * cl)) * d);
                centerY = ay + (((dx * cl) - (ex * bl)) * d);
            }

            private static void Quicksort(int[] ids, double[] distances, int left, int right)
            {
                if (right - left <= 20)
                {
                    for (var i = left + 1; i <= right; i++)
                    {
                        var temp = ids[i];
                        var tempDistance = distances[temp];
                        var j = i - 1;
                        while (j >= left && distances[ids[j]] > tempDistance)
                        {
                            ids[j + 1] = ids[j--];
                        }

                        ids[j + 1] = temp;
                    }
                }
                else
                {
                    var median = (left + right) >> 1;
                    var i = left + 1;
                    var j = right;
                    Swap(ids, median, i);
                    if (distances[ids[left]] > distances[ids[right]]) Swap(ids, left, right);
                    if (distances[ids[i]] > distances[ids[right]]) Swap(ids, i, right);
                    if (distances[ids[left]] > distances[ids[i]]) Swap(ids, left, i);

                    var temp = ids[i];
                    var tempDistance = distances[temp];
                    while (true)
                    {
                        do
                        {
                            i++;
                        }
                        while (distances[ids[i]] < tempDistance);

                        do
                        {
                            j--;
                        }
                        while (distances[ids[j]] > tempDistance);

                        if (j < i)
                        {
                            break;
                        }

                        Swap(ids, i, j);
                    }

                    ids[left + 1] = ids[j];
                    ids[j] = temp;

                    if (right - i + 1 >= j - left)
                    {
                        Quicksort(ids, distances, i, right);
                        Quicksort(ids, distances, left, j - 1);
                    }
                    else
                    {
                        Quicksort(ids, distances, left, j - 1);
                        Quicksort(ids, distances, i, right);
                    }
                }
            }

            private static void Swap(int[] values, int i, int j)
            {
                (values[i], values[j]) = (values[j], values[i]);
            }
            #endregion
        }
        #endregion
    }
    /**@}*/
}
