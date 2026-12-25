using System;

namespace Lotus.Core
{
    /** \addtogroup CoreViewModel
    *@{*/
    /// <summary>
    /// Аргументы DnD узла иерархического дерева (только уведомление; без перестановки).
    /// </summary>
    public sealed class TreeViewNodeDragEventArgs : EventArgs
    {
        /// <summary>
        /// Создать аргументы события.
        /// </summary>
        /// <param name="source">Перетаскиваемый узел.</param>
        /// <param name="target">Целевой узел.</param>
        /// <param name="position">Позиция относительно целевого узла.</param>
        /// <param name="isCopy">Признак копирования (удержан модификатор Ctrl) вместо перемещения.</param>
        public TreeViewNodeDragEventArgs(
            ILotusViewModelHierarchy source,
            ILotusViewModelHierarchy? target = null,
            TTreeViewNodeDropPosition? position = null,
            bool isCopy = false)
        {
            Source = source;
            Target = target;
            Position = position;
            IsCopy = isCopy;
        }

        /// <summary>
        /// Перетаскиваемый узел.
        /// </summary>
        public ILotusViewModelHierarchy Source { get; }

        /// <summary>
        /// Узел-ориентир (перед/после/внутрь которого вставка), если есть.
        /// </summary>
        public ILotusViewModelHierarchy? Target { get; }

        /// <summary>
        /// Позиция относительно <see cref="Target"/>.
        /// </summary>
        public TTreeViewNodeDropPosition? Position { get; }

        /// <summary>
        /// Признак копирования (true — копирование, false — перемещение).
        /// </summary>
        public bool IsCopy { get; }
    }
    /**@}*/
}
