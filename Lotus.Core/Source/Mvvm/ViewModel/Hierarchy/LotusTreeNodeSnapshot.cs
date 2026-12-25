using System.Collections.Generic;

namespace Lotus.Core
{
    /** \addtogroup CoreViewModel
    *@{*/
    /// <summary>
    /// Снимок одного узла дерева для восстановления структуры и позиции.
    /// </summary>
    public sealed record TreeNodeSnapshotModel<TModel>(
        TModel Model,
        object? ParentId,
        int OrderIndex);

    /// <summary>
    /// Снимок состояния всей иерархии.
    /// </summary>
    public sealed class TreeNodeSnapshotHierarchy<TModel>
    {
        /// <summary>
        /// Узлы дерева.
        /// </summary>
        public IReadOnlyList<TreeNodeSnapshotModel<TModel>> Nodes { get; }

        /// <summary>
        /// Конструктор.
        /// </summary>
        /// <param name="nodes">Узлы дерева.</param>
        public TreeNodeSnapshotHierarchy(IReadOnlyList<TreeNodeSnapshotModel<TModel>> nodes)
        {
            Nodes = nodes;
        }
    }
    /**@}*/
}
