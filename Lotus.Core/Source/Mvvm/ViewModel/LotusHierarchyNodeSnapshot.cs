using System.Collections.Generic;

namespace Lotus.Core
{
    /** \addtogroup CoreViewModel
    *@{*/
    /// <summary>
    /// Снимок одного узла дерева для восстановления структуры и позиции.
    /// </summary>
    public sealed record HierarchyNodeSnapshot<TModel>(
        TModel Model,
        object? ParentId,
        int OrderIndex);

    /// <summary>
    /// Снимок состояния всей иерархии.
    /// </summary>
    public sealed class HierarchyTreeSnapshot<TModel>
    {
        /// <summary>
        /// Узлы дерева.
        /// </summary>
        public IReadOnlyList<HierarchyNodeSnapshot<TModel>> Nodes { get; }

        public HierarchyTreeSnapshot(IReadOnlyList<HierarchyNodeSnapshot<TModel>> nodes)
        {
            Nodes = nodes;
        }
    }
    /**@}*/
}
