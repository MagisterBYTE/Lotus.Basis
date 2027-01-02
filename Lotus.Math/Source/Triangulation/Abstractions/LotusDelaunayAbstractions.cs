using System.Collections.Generic;

namespace Lotus.Maths
{
    /** \addtogroup MathTriangulation
    *@{*/
    /// <summary>
    /// Результат триангуляции Делоне без привязки к конкретной реализации.
    /// </summary>
    /// <remarks>
    /// Индексация совместима с halfedge-моделью (Delaunator).
    /// </remarks>
    public interface IDelaunay
    {
        /// <summary>
        /// Индексы вершин треугольников: тройки <c>[i0, i1, i2]</c>, длина кратна 3.
        /// </summary>
        int[] Triangles { get; }

        /// <summary>
        /// Парные полурёбра для каждого ребра треугольника; <c>-1</c>, если пары нет.
        /// Длина совпадает с <see cref="Triangles"/>.
        /// </summary>
        int[] Halfedges { get; }
    }

    /// <summary>
    /// Построение триангуляции Делоне по набору точек.
    /// </summary>
    public interface IDelaunayBuilder
    {
        /// <summary>
        /// Строит триангуляцию для указанных точек.
        /// </summary>
        /// <param name="points">Вершины / сайты (включая boundary, если нужны).</param>
        /// <returns>Триангуляция Делоне.</returns>
        IDelaunay Build(IReadOnlyList<Vector2d> points);
    }
    /**@}*/
}
