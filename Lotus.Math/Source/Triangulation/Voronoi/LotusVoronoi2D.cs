using System;
using System.Collections.Generic;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Ячейка диаграммы Вороного.
    /// </summary>
    [Serializable]
    public struct VoronoiCell2D : IEquatable<VoronoiCell2D>
    {
        #region Fields
        /// <summary>
        /// Индекс исходной вершины триангуляции (сайта).
        /// </summary>
        public int SiteIndex;

        /// <summary>
        /// Позиция сайта.
        /// </summary>
        public Vector2d Site;

        /// <summary>
        /// Вершины ячейки в порядке обхода (мировые координаты).
        /// </summary>
        public Vector2d[] Vertices;

        /// <summary>
        /// Индексы вершин в общей таблице вершин Вороного (если построена индексированная топология).
        /// </summary>
        public int[] VertexIds;

        /// <summary>
        /// Индексы соседних ячеек.
        /// </summary>
        public int[] Neighbors;

        /// <summary>
        /// Признак граничной ячейки: <c>1</c> — на границе, иначе <c>0</c>.
        /// </summary>
        public int Border;

        /// <summary>
        /// Высота ячейки (атрибут рельефа / скалярное поле; не геометрия полигона).
        /// </summary>
        public float Height;
        #endregion

        #region Properties
        /// <summary>
        /// Статус граничной ячейки.
        /// </summary>
        public readonly bool IsBorder => Border != 0;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует ячейку индексом сайта и вершинами.
        /// </summary>
        /// <param name="siteIndex">Индекс сайта.</param>
        /// <param name="vertices">Вершины ячейки.</param>
        public VoronoiCell2D(int siteIndex, Vector2d[] vertices)
            : this(siteIndex, default, vertices, [], [], 0, 0f)
        {
        }

        /// <summary>
        /// Конструктор инициализирует полную ячейку.
        /// </summary>
        /// <param name="siteIndex">Индекс сайта.</param>
        /// <param name="site">Позиция сайта.</param>
        /// <param name="vertices">Вершины полигона.</param>
        /// <param name="vertexIds">Индексы вершин.</param>
        /// <param name="neighbors">Соседи.</param>
        /// <param name="border">Признак границы.</param>
        /// <param name="height">Высота ячейки.</param>
        public VoronoiCell2D(
            int siteIndex,
            in Vector2d site,
            Vector2d[] vertices,
            int[] vertexIds,
            int[] neighbors,
            int border,
            float height = 0f)
        {
            SiteIndex = siteIndex;
            Site = site;
            Vertices = vertices ?? throw new ArgumentNullException(nameof(vertices));
            VertexIds = vertexIds ?? [];
            Neighbors = neighbors ?? [];
            Border = border;
            Height = height;
        }
        #endregion

        #region System methods
        /// <inheritdoc />
        public readonly bool Equals(VoronoiCell2D other) => SiteIndex == other.SiteIndex;

        /// <inheritdoc />
        public override readonly bool Equals(object? obj) =>
            obj is VoronoiCell2D other && Equals(other);

        /// <inheritdoc />
        public override readonly int GetHashCode() => SiteIndex;

        /// <inheritdoc />
        public override readonly string ToString() => $"VoronoiCell #{SiteIndex}";
        #endregion

        #region Main methods
        /// <summary>
        /// Возвращает полигон ячейки (копия массива вершин).
        /// </summary>
        /// <returns>Вершины полигона.</returns>
        public readonly Vector2d[] GetPolygon()
        {
            if (Vertices == null || Vertices.Length == 0)
            {
                return [];
            }

            var copy = new Vector2d[Vertices.Length];
            Array.Copy(Vertices, copy, Vertices.Length);
            return copy;
        }

        /// <summary>
        /// Вычисляет площадь полигона ячейки.
        /// </summary>
        /// <returns>Площадь.</returns>
        public readonly double ComputeArea()
        {
            if (Vertices == null || Vertices.Length < 3)
            {
                return 0.0;
            }

            var sum = 0.0;
            for (var i = 0; i < Vertices.Length; i++)
            {
                var a = Vertices[i];
                var b = Vertices[(i + 1) % Vertices.Length];
                sum += (a.X * b.Y) - (b.X * a.Y);
            }

            return Math.Abs(sum) * 0.5;
        }

        /// <summary>
        /// Вычисляет периметр полигона ячейки.
        /// </summary>
        /// <returns>Периметр.</returns>
        public readonly double ComputePerimeter()
        {
            if (Vertices == null || Vertices.Length < 2)
            {
                return 0.0;
            }

            var sum = 0.0;
            for (var i = 0; i < Vertices.Length; i++)
            {
                var a = Vertices[i];
                var b = Vertices[(i + 1) % Vertices.Length];
                var dx = b.X - a.X;
                var dy = b.Y - a.Y;
                sum += Math.Sqrt((dx * dx) + (dy * dy));
            }

            return sum;
        }
        #endregion
    }

    /// <summary>
    /// Диаграмма Вороного, построенная по результату триангуляции Делоне.
    /// </summary>
    [Serializable]
    public sealed class VoronoiDiagram2D
    {
        #region Fields
        private readonly List<VoronoiCell2D> _cells;
        private Rect2d _clipBounds;
        private Vector2d[] _sites;
        #endregion

        #region Properties
        /// <summary>
        /// Ячейки диаграммы.
        /// </summary>
        public IReadOnlyList<VoronoiCell2D> Cells => _cells;

        /// <summary>
        /// Количество ячеек.
        /// </summary>
        public int CountCells => _cells.Count;

        /// <summary>
        /// Прямоугольник обрезки граничных ячеек.
        /// </summary>
        public Rect2d ClipBounds => _clipBounds;

        /// <summary>
        /// Сайты диаграммы (если заданы).
        /// </summary>
        public IReadOnlyList<Vector2d> Sites => _sites;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует пустую диаграмму.
        /// </summary>
        public VoronoiDiagram2D()
        {
            _cells = [];
            _clipBounds = Rect2d.Empty;
            _sites = [];
        }

        /// <summary>
        /// Конструктор инициализирует диаграмму ячейками и границами обрезки.
        /// </summary>
        /// <param name="cells">Ячейки.</param>
        /// <param name="clipBounds">Прямоугольник обрезки.</param>
        public VoronoiDiagram2D(IEnumerable<VoronoiCell2D> cells, in Rect2d clipBounds)
        {
            if (cells == null)
            {
                throw new ArgumentNullException(nameof(cells));
            }

            _cells = [.. cells];
            _clipBounds = clipBounds;
            _sites = [];
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Очищает диаграмму.
        /// </summary>
        public void Clear()
        {
            _cells.Clear();
            _clipBounds = Rect2d.Empty;
            _sites = [];
        }

        /// <summary>
        /// Добавляет ячейку.
        /// </summary>
        /// <param name="cell">Ячейка.</param>
        public void AddCell(in VoronoiCell2D cell)
        {
            _cells.Add(cell);
        }

        /// <summary>
        /// Задаёт прямоугольник обрезки.
        /// </summary>
        /// <param name="clipBounds">Прямоугольник обрезки.</param>
        public void SetClipBounds(in Rect2d clipBounds)
        {
            _clipBounds = clipBounds;
        }

        /// <summary>
        /// Задаёт сайты диаграммы.
        /// </summary>
        /// <param name="sites">Сайты.</param>
        public void SetSites(Vector2d[] sites)
        {
            _sites = sites ?? throw new ArgumentNullException(nameof(sites));
        }
        #endregion
    }
    /**@}*/
}
