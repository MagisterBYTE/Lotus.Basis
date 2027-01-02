using System;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Индексированная топология ячеек Вороного.
    /// </summary>
    [Serializable]
    public class VoronoiCells2D
    {
        #region Properties
        /// <summary>
        /// Индексы ячеек (обычно 0..N-1).
        /// </summary>
        public int[] Indexes { get; set; } = [];

        /// <summary>
        /// Стабильные идентификаторы ячеек (длина = числу сайтов).
        /// Сохраняются при пересборке топологии.
        /// </summary>
        public int[] StableIds { get; set; } = [];

        /// <summary>
        /// Индексы вершин полигона каждой ячейки в <see cref="VoronoiVertices2D.Positions"/>.
        /// </summary>
        public int[][] VertexIds { get; set; } = [];

        /// <summary>
        /// Индексы соседних ячеек для каждой ячейки.
        /// </summary>
        public int[][] Neighbors { get; set; } = [];

        /// <summary>
        /// Признак граничной ячейки: <c>1</c> — на границе, иначе <c>0</c>.
        /// </summary>
        public int[] Border { get; set; } = [];

        /// <summary>
        /// Высота ячеек (длина = числу сайтов). Сохраняется при пересборке топологии.
        /// </summary>
        public float[] Height { get; set; } = [];
        #endregion
    }

    /// <summary>
    /// Индексированная топология вершин Вороного.
    /// </summary>
    [Serializable]
    public class VoronoiVertices2D
    {
        #region Properties
        /// <summary>
        /// Позиции вершин Вороного (обычно circumcenters треугольников Делоне).
        /// </summary>
        public Vector2d[] Positions { get; set; } = [];

        /// <summary>
        /// Соседние вершины Вороного для каждой вершины.
        /// </summary>
        public int[][] NeighborVertices { get; set; } = [];

        /// <summary>
        /// Индексы ячеек (сайтов), смежных с каждой вершиной.
        /// </summary>
        public int[][] AdjacentCells { get; set; } = [];
        #endregion
    }
    /**@}*/
}
