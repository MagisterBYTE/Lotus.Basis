using System;
using System.Collections.Generic;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Двухмерная полигональная сетка — результат триангуляции.
    /// </summary>
    /// <remarks>
    /// Хранит вершины, треугольники и опционально полурёбра / рёбра в виде индексированных структур.
    /// </remarks>
    [Serializable]
    public class Mesh2D : ICloneable
    {
        #region Fields
        private readonly List<Vector2d> _vertices;
        private readonly List<Mesh2DTriangle> _triangles;
        private int[]? _halfedges;
        private List<Mesh2DEdge>? _edges;
        private Rect2d _bounds;
        private bool _boundsValid;
        #endregion

        #region Properties
        /// <summary>
        /// Тип структурного элемента меша.
        /// </summary>
        public TMeshElement2D MeshElement => TMeshElement2D.Mesh;

        /// <summary>
        /// Список позиций вершин.
        /// </summary>
        public IReadOnlyList<Vector2d> Vertices => _vertices;

        /// <summary>
        /// Список треугольников.
        /// </summary>
        public IReadOnlyList<Mesh2DTriangle> Triangles => _triangles;

        /// <summary>
        /// Массив полурёбер (opposite half-edge или -1).
        /// </summary>
        public int[]? Halfedges => _halfedges;

        /// <summary>
        /// Список рёбер. Строится лениво при первом обращении.
        /// </summary>
        public IReadOnlyList<Mesh2DEdge> Edges
        {
            get
            {
                if (_edges == null)
                {
                    ComputeEdges();
                }

                return _edges!;
            }
        }

        /// <summary>
        /// Количество вершин.
        /// </summary>
        public int CountVertices => _vertices.Count;

        /// <summary>
        /// Количество треугольников.
        /// </summary>
        public int CountTriangles => _triangles.Count;

        /// <summary>
        /// Ограничивающий прямоугольник сетки.
        /// </summary>
        public Rect2d Bounds
        {
            get
            {
                if (!_boundsValid)
                {
                    ComputeLocalBoundingBox();
                }

                return _bounds;
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует пустую сетку.
        /// </summary>
        public Mesh2D()
        {
            _vertices = [];
            _triangles = [];
        }

        /// <summary>
        /// Конструктор инициализирует сетку с заданной ёмкостью.
        /// </summary>
        /// <param name="vertexCapacity">Ёмкость списка вершин.</param>
        /// <param name="triangleCapacity">Ёмкость списка треугольников.</param>
        public Mesh2D(int vertexCapacity, int triangleCapacity)
        {
            _vertices = new List<Vector2d>(Math.Max(0, vertexCapacity));
            _triangles = new List<Mesh2DTriangle>(Math.Max(0, triangleCapacity));
        }
        #endregion

        #region Static methods
        /// <summary>
        /// Создаёт сетку из плоских массивов координат и индексов треугольников.
        /// </summary>
        /// <param name="coords">Чередующиеся координаты XY.</param>
        /// <param name="triangles">Индексы вершин треугольников (тройки).</param>
        /// <param name="halfedges">Опциональный массив полурёбер.</param>
        /// <returns>Сетка.</returns>
        public static Mesh2D FromArrays(ReadOnlySpan<double> coords, ReadOnlySpan<int> triangles, int[]? halfedges = null)
        {
            if (coords.Length % 2 != 0)
            {
                throw new ArgumentException("<coords> length must be even (interleaved XY). Code: Mesh2D.FromArrays.01", nameof(coords));
            }

            if (triangles.Length % 3 != 0)
            {
                throw new ArgumentException("<triangles> length must be a multiple of 3. Code: Mesh2D.FromArrays.02", nameof(triangles));
            }

            var vertexCount = coords.Length / 2;
            var triangleCount = triangles.Length / 3;
            var mesh = new Mesh2D(vertexCount, triangleCount);

            for (var i = 0; i < vertexCount; i++)
            {
                mesh._vertices.Add(new Vector2d(coords[i * 2], coords[(i * 2) + 1]));
            }

            for (var i = 0; i < triangleCount; i++)
            {
                var i0 = triangles[i * 3];
                var i1 = triangles[(i * 3) + 1];
                var i2 = triangles[(i * 3) + 2];
                mesh.ValidateTriangleIndices(i0, i1, i2, vertexCount);
                mesh._triangles.Add(new Mesh2DTriangle(i0, i1, i2));
            }

            if (halfedges != null)
            {
                if (halfedges.Length != triangles.Length)
                {
                    throw new ArgumentException("<halfedges> length must equal <triangles> length. Code: Mesh2D.FromArrays.03", nameof(halfedges));
                }

                mesh._halfedges = (int[])halfedges.Clone();
            }

            return mesh;
        }

        /// <summary>
        /// Создаёт сетку из списка точек и индексов треугольников.
        /// </summary>
        /// <param name="points">Позиции вершин.</param>
        /// <param name="triangles">Индексы вершин треугольников (тройки).</param>
        /// <param name="halfedges">Опциональный массив полурёбер.</param>
        /// <returns>Сетка.</returns>
        public static Mesh2D FromArrays(ReadOnlySpan<Vector2d> points, ReadOnlySpan<int> triangles, int[]? halfedges = null)
        {
            if (triangles.Length % 3 != 0)
            {
                throw new ArgumentException("<triangles> length must be a multiple of 3. Code: Mesh2D.FromArrays.04", nameof(triangles));
            }

            var mesh = new Mesh2D(points.Length, triangles.Length / 3);
            for (var i = 0; i < points.Length; i++)
            {
                mesh._vertices.Add(points[i]);
            }

            var triangleCount = triangles.Length / 3;
            for (var i = 0; i < triangleCount; i++)
            {
                var i0 = triangles[i * 3];
                var i1 = triangles[(i * 3) + 1];
                var i2 = triangles[(i * 3) + 2];
                mesh.ValidateTriangleIndices(i0, i1, i2, points.Length);
                mesh._triangles.Add(new Mesh2DTriangle(i0, i1, i2));
            }

            if (halfedges != null)
            {
                if (halfedges.Length != triangles.Length)
                {
                    throw new ArgumentException("<halfedges> length must equal <triangles> length. Code: Mesh2D.FromArrays.05", nameof(halfedges));
                }

                mesh._halfedges = (int[])halfedges.Clone();
            }

            return mesh;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Создаёт копию сетки.
        /// </summary>
        /// <returns>Копия объекта.</returns>
        public object Clone()
        {
            return Duplicate();
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Очищает сетку.
        /// </summary>
        public void Clear()
        {
            _vertices.Clear();
            _triangles.Clear();
            _halfedges = null;
            _edges = null;
            _bounds = Rect2d.Empty;
            _boundsValid = false;
        }

        /// <summary>
        /// Создаёт глубокую копию сетки.
        /// </summary>
        /// <returns>Копия сетки.</returns>
        public Mesh2D Duplicate()
        {
            var copy = new Mesh2D(_vertices.Count, _triangles.Count);
            copy._vertices.AddRange(_vertices);
            copy._triangles.AddRange(_triangles);
            if (_halfedges != null)
            {
                copy._halfedges = (int[])_halfedges.Clone();
            }

            copy._bounds = _bounds;
            copy._boundsValid = _boundsValid;
            return copy;
        }

        /// <summary>
        /// Добавляет вершину.
        /// </summary>
        /// <param name="position">Позиция вершины.</param>
        /// <returns>Индекс добавленной вершины.</returns>
        public int AddVertex(in Vector2d position)
        {
            _vertices.Add(position);
            InvalidateDerived();
            return _vertices.Count - 1;
        }

        /// <summary>
        /// Добавляет треугольник.
        /// </summary>
        /// <param name="indexVertex0">Индекс первой вершины.</param>
        /// <param name="indexVertex1">Индекс второй вершины.</param>
        /// <param name="indexVertex2">Индекс третьей вершины.</param>
        /// <returns>Индекс добавленного треугольника.</returns>
        public int AddTriangle(int indexVertex0, int indexVertex1, int indexVertex2)
        {
            ValidateTriangleIndices(indexVertex0, indexVertex1, indexVertex2, _vertices.Count);
            _triangles.Add(new Mesh2DTriangle(indexVertex0, indexVertex1, indexVertex2));
            InvalidateDerived();
            return _triangles.Count - 1;
        }

        /// <summary>
        /// Смещает все вершины на указанный вектор.
        /// </summary>
        /// <param name="offset">Вектор смещения.</param>
        public void Move(in Vector2d offset)
        {
            for (var i = 0; i < _vertices.Count; i++)
            {
                _vertices[i] = _vertices[i] + offset;
            }

            InvalidateDerived();
        }

        /// <summary>
        /// Инвертирует ориентацию всех треугольников.
        /// </summary>
        public void Flip()
        {
            for (var i = 0; i < _triangles.Count; i++)
            {
                var triangle = _triangles[i];
                triangle.Flip();
                _triangles[i] = triangle;
            }

            InvalidateDerived();
        }

        /// <summary>
        /// Вычисляет ограничивающий прямоугольник по вершинам.
        /// </summary>
        public void ComputeLocalBoundingBox()
        {
            if (_vertices.Count == 0)
            {
                _bounds = Rect2d.Empty;
                _boundsValid = true;
                return;
            }

            var minX = double.PositiveInfinity;
            var minY = double.PositiveInfinity;
            var maxX = double.NegativeInfinity;
            var maxY = double.NegativeInfinity;

            for (var i = 0; i < _vertices.Count; i++)
            {
                var point = _vertices[i];
                if (point.X < minX) minX = point.X;
                if (point.Y < minY) minY = point.Y;
                if (point.X > maxX) maxX = point.X;
                if (point.Y > maxY) maxY = point.Y;
            }

            _bounds = new Rect2d(minX, minY, maxX - minX, maxY - minY);
            _boundsValid = true;
        }

        /// <summary>
        /// Строит список рёбер по треугольникам.
        /// </summary>
        public void ComputeEdges()
        {
            var edgeMap = new Dictionary<(int, int), Mesh2DEdge>(_triangles.Count * 2);

            for (var triangleIndex = 0; triangleIndex < _triangles.Count; triangleIndex++)
            {
                var triangle = _triangles[triangleIndex];
                AddOrUpdateEdge(edgeMap, triangle.IndexVertex0, triangle.IndexVertex1, triangleIndex);
                AddOrUpdateEdge(edgeMap, triangle.IndexVertex1, triangle.IndexVertex2, triangleIndex);
                AddOrUpdateEdge(edgeMap, triangle.IndexVertex2, triangle.IndexVertex0, triangleIndex);
            }

            _edges = [.. edgeMap.Values];
        }

        /// <summary>
        /// Возвращает список внешних (граничных) рёбер.
        /// </summary>
        /// <returns>Список внешних рёбер.</returns>
        public List<Mesh2DEdge> GetOuterEdges()
        {
            var edges = Edges;
            var result = new List<Mesh2DEdge>();
            for (var i = 0; i < edges.Count; i++)
            {
                if (edges[i].IsOuter)
                {
                    result.Add(edges[i]);
                }
            }

            return result;
        }

        /// <summary>
        /// Вычисляет суммарную абсолютную площадь всех треугольников.
        /// </summary>
        /// <returns>Сумма площадей.</returns>
        public double ComputeTotalArea()
        {
            var area = 0.0;
            for (var i = 0; i < _triangles.Count; i++)
            {
                area += Math.Abs(_triangles[i].GetSignedArea(_vertices));
            }

            return area;
        }

        /// <summary>
        /// Копирует координаты вершин в плоский массив XY.
        /// </summary>
        /// <param name="destination">Целевой буфер.</param>
        /// <returns>Число записанных значений.</returns>
        public int CopyCoordsTo(Span<double> destination)
        {
            var required = _vertices.Count * 2;
            if (destination.Length < required)
            {
                throw new ArgumentException($"<destination> length must be at least {required}. Code: Mesh2D.CopyCoordsTo.01", nameof(destination));
            }

            for (var i = 0; i < _vertices.Count; i++)
            {
                destination[i * 2] = _vertices[i].X;
                destination[(i * 2) + 1] = _vertices[i].Y;
            }

            return required;
        }

        /// <summary>
        /// Копирует индексы треугольников в плоский массив.
        /// </summary>
        /// <param name="destination">Целевой буфер.</param>
        /// <returns>Число записанных значений.</returns>
        public int CopyTrianglesTo(Span<int> destination)
        {
            var required = _triangles.Count * 3;
            if (destination.Length < required)
            {
                throw new ArgumentException($"<destination> length must be at least {required}. Code: Mesh2D.CopyTrianglesTo.01", nameof(destination));
            }

            for (var i = 0; i < _triangles.Count; i++)
            {
                var triangle = _triangles[i];
                destination[i * 3] = triangle.IndexVertex0;
                destination[(i * 3) + 1] = triangle.IndexVertex1;
                destination[(i * 3) + 2] = triangle.IndexVertex2;
            }

            return required;
        }

        /// <summary>
        /// Устанавливает массив полурёбер.
        /// </summary>
        /// <param name="halfedges">Массив полурёбер.</param>
        public void SetHalfedges(int[]? halfedges)
        {
            if (halfedges != null && halfedges.Length != _triangles.Count * 3)
            {
                throw new ArgumentException(
                    $"<halfedges> length must equal triangle index count ({_triangles.Count * 3}). Code: Mesh2D.SetHalfedges.01",
                    nameof(halfedges));
            }

            _halfedges = halfedges == null ? null : (int[])halfedges.Clone();
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Сбрасывает кэш производных данных.
        /// </summary>
        private void InvalidateDerived()
        {
            _edges = null;
            _halfedges = null;
            _boundsValid = false;
        }

        /// <summary>
        /// Проверяет корректность индексов треугольника.
        /// </summary>
        private void ValidateTriangleIndices(int indexVertex0, int indexVertex1, int indexVertex2, int vertexCount)
        {
            if (indexVertex0 < 0 || indexVertex0 >= vertexCount
                || indexVertex1 < 0 || indexVertex1 >= vertexCount
                || indexVertex2 < 0 || indexVertex2 >= vertexCount)
            {
                throw new ArgumentOutOfRangeException(
                    $"Triangle vertex index out of range <{indexVertex0},{indexVertex1},{indexVertex2}> for vertex count {vertexCount}. Code: Mesh2D.ValidateTriangleIndices.01");
            }

            if (indexVertex0 == indexVertex1 || indexVertex1 == indexVertex2 || indexVertex0 == indexVertex2)
            {
                throw new ArgumentException(
                    $"Triangle indices must be distinct <{indexVertex0},{indexVertex1},{indexVertex2}>. Code: Mesh2D.ValidateTriangleIndices.02");
            }
        }

        /// <summary>
        /// Добавляет или обновляет ребро в словаре.
        /// </summary>
        private static void AddOrUpdateEdge(Dictionary<(int, int), Mesh2DEdge> edgeMap, int indexA, int indexB, int triangleIndex)
        {
            var key = indexA < indexB ? (indexA, indexB) : (indexB, indexA);
            if (edgeMap.TryGetValue(key, out var existing))
            {
                existing.IndexTriangle1 = triangleIndex;
                edgeMap[key] = existing;
            }
            else
            {
                edgeMap[key] = new Mesh2DEdge(key.Item1, key.Item2, triangleIndex, Mesh2DEdge.NoTriangle);
            }
        }
        #endregion
    }
    /**@}*/
}
