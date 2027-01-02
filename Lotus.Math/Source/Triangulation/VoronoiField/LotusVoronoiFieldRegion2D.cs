using System;
using System.Collections.Generic;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Совокупность смежных ячеек <see cref="VoronoiField2D"/> (геометрический регион без атрибутов).
    /// </summary>
    public readonly struct VoronoiFieldRegion2D : IEquatable<VoronoiFieldRegion2D>
    {
        #region Const
        private const string ToStringFormat = "Region #{0} ({1} cells)";
        #endregion

        #region Properties
        /// <summary>
        /// Владеющее поле.
        /// </summary>
        public VoronoiField2D Field { get; }

        /// <summary>
        /// Идентификатор региона (логический, не индекс в поле).
        /// </summary>
        public int Id { get; }

        /// <summary>
        /// Индексы ячеек, входящих в регион.
        /// </summary>
        public int[] CellIds { get; }

        /// <summary>
        /// Число ячеек в регионе.
        /// </summary>
        public int CellCount => CellIds.Length;
        #endregion

        #region Constructors
        /// <summary>
        /// Создаёт регион из набора ячеек поля.
        /// </summary>
        /// <param name="field">Поле Вороного.</param>
        /// <param name="id">Идентификатор региона.</param>
        /// <param name="cellIds">Индексы ячеек региона.</param>
        public VoronoiFieldRegion2D(VoronoiField2D field, int id, int[] cellIds)
        {
            Field = field ?? throw new ArgumentNullException(nameof(field));
            Id = id;
            CellIds = cellIds ?? throw new ArgumentNullException(nameof(cellIds));
        }
        #endregion

        #region System methods
        /// <inheritdoc />
        public bool Equals(VoronoiFieldRegion2D other) =>
            Id == other.Id && ReferenceEquals(Field, other.Field);

        /// <inheritdoc />
        public override bool Equals(object? obj) =>
            obj is VoronoiFieldRegion2D other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode() => HashCode.Combine(Field, Id);

        /// <inheritdoc />
        public override string ToString() =>
            string.Format(ToStringFormat, Id, CellIds.Length);
        #endregion

        #region Operators
        /// <summary>
        /// Сравнение двух регионов.
        /// </summary>
        public static bool operator ==(VoronoiFieldRegion2D left, VoronoiFieldRegion2D right) =>
            left.Equals(right);

        /// <summary>
        /// Сравнение двух регионов.
        /// </summary>
        public static bool operator !=(VoronoiFieldRegion2D left, VoronoiFieldRegion2D right) =>
            !left.Equals(right);
        #endregion

        #region Service methods
        private HashSet<int> CreateCellSet()
        {
            var set = new HashSet<int>(CellIds.Length);
            for (var i = 0; i < CellIds.Length; i++)
            {
                set.Add(CellIds[i]);
            }

            return set;
        }

        private static long MakeEdgeKey(int a, int b)
        {
            var min = a < b ? a : b;
            var max = a < b ? b : a;
            return ((long)min << 32) | (uint)max;
        }

        private static Vector2d GetVertex(Vector2d[] positions, int vertexId)
        {
            if (vertexId < 0 || vertexId >= positions.Length)
            {
                return Vector2d.Zero;
            }

            return positions[vertexId];
        }

        private static double EdgeLength(Vector2d[] positions, int a, int b)
        {
            var pa = GetVertex(positions, a);
            var pb = GetVertex(positions, b);
            var dx = pb.X - pa.X;
            var dy = pb.Y - pa.Y;
            return Math.Sqrt((dx * dx) + (dy * dy));
        }

        private static double ComputeRingArea(Vector2d[] positions, List<int> vertexIds)
        {
            var count = vertexIds.Count;
            if (count < 3 || positions.Length == 0)
            {
                return 0;
            }

            var sum = 0.0;
            for (var i = 0; i < count; i++)
            {
                var a = GetVertex(positions, vertexIds[i]);
                var b = GetVertex(positions, vertexIds[(i + 1) % count]);
                sum += (a.X * b.Y) - (b.X * a.Y);
            }

            return Math.Abs(sum) * 0.5;
        }

        private void CollectBoundaryEdges(
            Vector2d[] positions,
            List<(int From, int To)> boundaryDirected,
            out double perimeter)
        {
            boundaryDirected.Clear();
            perimeter = 0;

            var vertexIdsAll = Field.Cells.VertexIds;
            if (vertexIdsAll.Length == 0 || positions.Length == 0 || CellIds.Length == 0)
            {
                return;
            }

            var counts = new Dictionary<long, int>(CellIds.Length * 4);
            var firstDirected = new Dictionary<long, (int From, int To)>(CellIds.Length * 4);

            for (var c = 0; c < CellIds.Length; c++)
            {
                var cellId = CellIds[c];
                if (cellId < 0 || cellId >= vertexIdsAll.Length)
                {
                    continue;
                }

                var ids = vertexIdsAll[cellId];
                var count = ids.Length;
                if (count < 2)
                {
                    continue;
                }

                for (var i = 0; i < count; i++)
                {
                    var a = ids[i];
                    var b = ids[(i + 1) % count];
                    if (a == b)
                    {
                        continue;
                    }

                    var key = MakeEdgeKey(a, b);
                    if (counts.TryGetValue(key, out var n))
                    {
                        counts[key] = n + 1;
                    }
                    else
                    {
                        counts[key] = 1;
                        firstDirected[key] = (a, b);
                    }
                }
            }

            foreach (var pair in counts)
            {
                if (pair.Value != 1)
                {
                    continue;
                }

                var edge = firstDirected[pair.Key];
                boundaryDirected.Add(edge);
                perimeter += EdgeLength(positions, edge.From, edge.To);
            }
        }

        private static List<List<int>> TraceBoundaryRings(List<(int From, int To)> boundaryDirected)
        {
            var rings = new List<List<int>>();
            if (boundaryDirected.Count == 0)
            {
                return rings;
            }

            var outgoing = new Dictionary<int, List<int>>(boundaryDirected.Count);
            for (var i = 0; i < boundaryDirected.Count; i++)
            {
                var (from, to) = boundaryDirected[i];
                if (!outgoing.TryGetValue(from, out var list))
                {
                    list = new List<int>(2);
                    outgoing[from] = list;
                }

                list.Add(to);
            }

            var used = new HashSet<long>(boundaryDirected.Count);
            for (var i = 0; i < boundaryDirected.Count; i++)
            {
                var startFrom = boundaryDirected[i].From;
                var startTo = boundaryDirected[i].To;
                var startKey = MakeEdgeKey(startFrom, startTo);
                if (!used.Add(startKey))
                {
                    continue;
                }

                var ring = new List<int>(16) { startFrom };
                var current = startTo;
                var guard = 0;
                var maxSteps = boundaryDirected.Count + 2;

                while (current != startFrom && guard < maxSteps)
                {
                    ring.Add(current);
                    if (!outgoing.TryGetValue(current, out var nextList) || nextList.Count == 0)
                    {
                        break;
                    }

                    var advanced = false;
                    for (var n = 0; n < nextList.Count; n++)
                    {
                        var next = nextList[n];
                        var key = MakeEdgeKey(current, next);
                        if (!used.Add(key))
                        {
                            continue;
                        }

                        current = next;
                        advanced = true;
                        break;
                    }

                    if (!advanced)
                    {
                        break;
                    }

                    guard++;
                }

                if (ring.Count >= 3 && current == startFrom)
                {
                    rings.Add(ring);
                }
            }

            return rings;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Проверяет, входит ли ячейка в регион.
        /// </summary>
        public bool Contains(int cellId)
        {
            for (var i = 0; i < CellIds.Length; i++)
            {
                if (CellIds[i] == cellId)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Возвращает ячейки региона.
        /// </summary>
        public VoronoiFieldCell2D[] GetCells()
        {
            var result = new VoronoiFieldCell2D[CellIds.Length];
            for (var i = 0; i < CellIds.Length; i++)
            {
                result[i] = new VoronoiFieldCell2D(Field, CellIds[i]);
            }

            return result;
        }

        /// <summary>
        /// Индексы ячеек, смежных с регионом, но не входящих в него.
        /// </summary>
        public int[] GetNeighborCellIds()
        {
            var cellSet = CreateCellSet();
            var neighborsAll = Field.Cells.Neighbors;
            var resultSet = new HashSet<int>();

            for (var i = 0; i < CellIds.Length; i++)
            {
                var cellId = CellIds[i];
                if (cellId < 0 || cellId >= neighborsAll.Length)
                {
                    continue;
                }

                var neighbors = neighborsAll[cellId];
                for (var n = 0; n < neighbors.Length; n++)
                {
                    var neighborId = neighbors[n];
                    if (!cellSet.Contains(neighborId))
                    {
                        resultSet.Add(neighborId);
                    }
                }
            }

            if (resultSet.Count == 0)
            {
                return [];
            }

            var result = new int[resultSet.Count];
            resultSet.CopyTo(result);
            return result;
        }

        /// <summary>
        /// Площадь региона как сумма площадей ячеек.
        /// </summary>
        public double ComputeArea()
        {
            var sum = 0.0;
            for (var i = 0; i < CellIds.Length; i++)
            {
                sum += new VoronoiFieldCell2D(Field, CellIds[i]).ComputeArea();
            }

            return sum;
        }

        /// <summary>
        /// Периметр внешнего контура региона.
        /// </summary>
        public double ComputePerimeter()
        {
            var boundary = new List<(int From, int To)>();
            CollectBoundaryEdges(Field.Vertices.Positions, boundary, out var perimeter);
            return perimeter;
        }

        /// <summary>
        /// Индексы вершин внешнего контура (кольцо с наибольшей площадью).
        /// </summary>
        public int[] GetOuterRingVertexIds()
        {
            var positions = Field.Vertices.Positions;
            var boundary = new List<(int From, int To)>();
            CollectBoundaryEdges(positions, boundary, out _);
            if (boundary.Count == 0)
            {
                return [];
            }

            var rings = TraceBoundaryRings(boundary);
            if (rings.Count == 0)
            {
                return [];
            }

            var bestIndex = 0;
            var bestArea = -1.0;
            for (var i = 0; i < rings.Count; i++)
            {
                var area = ComputeRingArea(positions, rings[i]);
                if (area > bestArea)
                {
                    bestArea = area;
                    bestIndex = i;
                }
            }

            return rings[bestIndex].ToArray();
        }

        /// <summary>
        /// Внешний полигон региона (кольцо с наибольшей площадью).
        /// </summary>
        public Vector2d[] GetOuterPolygon()
        {
            var positions = Field.Vertices.Positions;
            var vertexIds = GetOuterRingVertexIds();
            if (vertexIds.Length == 0)
            {
                return [];
            }

            var result = new Vector2d[vertexIds.Length];
            for (var i = 0; i < vertexIds.Length; i++)
            {
                result[i] = GetVertex(positions, vertexIds[i]);
            }

            return result;
        }
        #endregion
    }
    /**@}*/
}
