using System;
using System.Collections.Generic;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Геометрическое поле Вороного: сайты, граница и индексированная топология.
    /// </summary>
    /// <remarks>
    /// Не хранит доменные атрибуты (высоты, биомы и т.п.) — только геометрию сетки.
    /// </remarks>
    [Serializable]
    public sealed class VoronoiField2D
    {
        #region Fields
        private Dictionary<int, int>? _stableIdToIndex;
        private int[]? _stableIdIndexSource;
        #endregion

        #region Properties
        /// <summary>
        /// Ширина мира в координатах карты.
        /// </summary>
        public double Width { get; set; }

        /// <summary>
        /// Высота мира в координатах карты.
        /// </summary>
        public double Height { get; set; }

        /// <summary>
        /// Характерный шаг / плотность сайтов.
        /// </summary>
        public double Spacing { get; set; }

        /// <summary>
        /// Центры ячеек (сайты Вороного).
        /// </summary>
        public Vector2D[] Sites { get; set; } = [];

        /// <summary>
        /// Вспомогательные точки границы (участвуют в Делоне, но не становятся ячейками).
        /// </summary>
        public Vector2D[] Boundary { get; set; } = [];

        /// <summary>
        /// Топология ячеек.
        /// </summary>
        public VoronoiCells2D Cells { get; set; } = new();

        /// <summary>
        /// Топология вершин Вороного.
        /// </summary>
        public VoronoiVertices2D Vertices { get; set; } = new();

        /// <summary>
        /// Число ячеек (сайтов).
        /// </summary>
        public int CellCount => Sites.Length;

        /// <summary>
        /// Канонический прямоугольник мира: <c>(0, 0) – (Width, Height)</c>.
        /// </summary>
        public Rect2D WorldBounds => new(0, 0, Width, Height);

        /// <summary>
        /// Фактический AABB содержимого.
        /// </summary>
        public Rect2D ContentBounds => ComputeContentBounds();
        #endregion

        #region Main methods
        /// <summary>
        /// Вычисляет ограничивающий прямоугольник по сайтам, boundary и вершинам.
        /// </summary>
        /// <returns>AABB содержимого или <see cref="Rect2D.Empty"/>.</returns>
        public Rect2D ComputeContentBounds()
        {
            var minX = double.PositiveInfinity;
            var minY = double.PositiveInfinity;
            var maxX = double.NegativeInfinity;
            var maxY = double.NegativeInfinity;
            var any = false;

            Expand(Sites, ref minX, ref minY, ref maxX, ref maxY, ref any);
            Expand(Boundary, ref minX, ref minY, ref maxX, ref maxY, ref any);
            Expand(Vertices.Positions, ref minX, ref minY, ref maxX, ref maxY, ref any);

            if (!any)
            {
                return Rect2D.Empty;
            }

            return new Rect2D(minX, minY, maxX - minX, maxY - minY);
        }

        /// <summary>
        /// Возвращает ссылку на ячейку по индексу.
        /// </summary>
        /// <param name="cellId">Индекс ячейки.</param>
        /// <returns>Ссылка на ячейку.</returns>
        public VoronoiFieldCell2D GetCell(int cellId)
        {
            if (cellId < 0 || cellId >= Sites.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(cellId), cellId, "<cellId> is out of range. Code: VoronoiField2D.GetCell.01");
            }

            return new VoronoiFieldCell2D(this, cellId);
        }

        /// <summary>
        /// Гарантирует корректный массив <see cref="VoronoiCells2D.StableIds"/>.
        /// </summary>
        public void EnsureStableIds()
        {
            var count = Sites.Length;
            var stable = Cells.StableIds;
            if (stable != null && stable.Length == count)
            {
                InvalidateStableIdIndex();
                return;
            }

            var ids = new int[count];
            for (var i = 0; i < count; i++)
            {
                ids[i] = i;
            }

            Cells.StableIds = ids;
            InvalidateStableIdIndex();
        }

        /// <summary>
        /// Возвращает стабильный id ячейки по runtime-индексу.
        /// </summary>
        /// <param name="index">Индекс ячейки.</param>
        /// <returns>StableId.</returns>
        public int GetStableId(int index)
        {
            EnsureStableIds();
            if (index < 0 || index >= Cells.StableIds.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "<index> is out of range. Code: VoronoiField2D.GetStableId.01");
            }

            return Cells.StableIds[index];
        }

        /// <summary>
        /// Ищет runtime-индекс ячейки по стабильному id.
        /// </summary>
        /// <param name="stableId">Стабильный идентификатор.</param>
        /// <param name="index">Индекс в <see cref="Sites"/>.</param>
        /// <returns>Статус нахождения.</returns>
        public bool TryGetIndexByStableId(int stableId, out int index)
        {
            EnsureStableIds();
            return GetStableIdIndex().TryGetValue(stableId, out index);
        }

        /// <summary>
        /// Преобразует массив StableId в runtime-индексы.
        /// </summary>
        /// <param name="stableIds">Стабильные идентификаторы.</param>
        /// <returns>Индексы.</returns>
        public int[] ResolveStableIdsToIndexes(int[] stableIds)
        {
            if (stableIds == null)
            {
                throw new ArgumentNullException(nameof(stableIds));
            }

            EnsureStableIds();
            var map = GetStableIdIndex();
            var list = new List<int>(stableIds.Length);
            for (var i = 0; i < stableIds.Length; i++)
            {
                if (map.TryGetValue(stableIds[i], out var index))
                {
                    list.Add(index);
                }
            }

            return list.ToArray();
        }

        /// <summary>
        /// Сбрасывает кэш StableId → индекс.
        /// </summary>
        public void InvalidateStableIdIndex()
        {
            _stableIdToIndex = null;
            _stableIdIndexSource = null;
        }

        /// <summary>
        /// Находит ячейку с ближайшим сайтом к точке.
        /// </summary>
        /// <param name="worldPoint">Точка в координатах карты.</param>
        /// <returns>Ближайшая ячейка или null.</returns>
        public VoronoiFieldCell2D? FindNearestCell(in Vector2D worldPoint)
        {
            if (Sites.Length == 0)
            {
                return null;
            }

            var best = 0;
            var bestDist = double.MaxValue;
            for (var i = 0; i < Sites.Length; i++)
            {
                var dx = Sites[i].X - worldPoint.X;
                var dy = Sites[i].Y - worldPoint.Y;
                var d = (dx * dx) + (dy * dy);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = i;
                }
            }

            return new VoronoiFieldCell2D(this, best);
        }

        /// <summary>
        /// Перестраивает топологию через билдер Делоне.
        /// </summary>
        /// <param name="delaunayBuilder">Реализация триангуляции Делоне.</param>
        public void Rebuild(IDelaunayBuilder delaunayBuilder)
        {
            XVoronoiFieldBuilder2D.Rebuild(this, delaunayBuilder);
        }

        /// <summary>
        /// Заполняет топологию из готовой триангуляции Делоне.
        /// </summary>
        /// <param name="delaunay">Результат Делоне.</param>
        /// <param name="points">Точки триангуляции (сайты + boundary).</param>
        /// <param name="siteCount">Число сайтов без boundary.</param>
        public void ApplyDelaunay(IDelaunay delaunay, IReadOnlyList<Vector2D> points, int siteCount)
        {
            XVoronoiFieldBuilder2D.ApplyDelaunay(this, delaunay, points, siteCount);
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Возвращает или строит кэш StableId → индекс.
        /// </summary>
        private Dictionary<int, int> GetStableIdIndex()
        {
            var stable = Cells.StableIds;
            if (_stableIdToIndex != null && ReferenceEquals(_stableIdIndexSource, stable))
            {
                return _stableIdToIndex;
            }

            var map = new Dictionary<int, int>(stable.Length);
            for (var i = 0; i < stable.Length; i++)
            {
                map[stable[i]] = i;
            }

            _stableIdToIndex = map;
            _stableIdIndexSource = stable;
            return map;
        }

        /// <summary>
        /// Расширяет AABB по массиву точек.
        /// </summary>
        private static void Expand(
            Vector2D[] points,
            ref double minX,
            ref double minY,
            ref double maxX,
            ref double maxY,
            ref bool any)
        {
            if (points == null || points.Length == 0)
            {
                return;
            }

            for (var i = 0; i < points.Length; i++)
            {
                var p = points[i];
                if (p.X < minX) minX = p.X;
                if (p.Y < minY) minY = p.Y;
                if (p.X > maxX) maxX = p.X;
                if (p.Y > maxY) maxY = p.Y;
                any = true;
            }
        }
        #endregion
    }
    /**@}*/
}
