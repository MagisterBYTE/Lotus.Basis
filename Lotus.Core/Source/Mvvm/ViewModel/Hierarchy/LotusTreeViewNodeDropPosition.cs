namespace Lotus.Core
{
    /** \addtogroup CoreViewModel
    *@{*/
    /// <summary>
    /// Позиция вставки при перетаскивании узла дерева.
    /// </summary>
    public enum TTreeViewNodeDropPosition
    {
        /// <summary>
        /// Вставить перед целевым узлом.
        /// </summary>
        Before,

        /// <summary>
        /// Вставить после целевого узла.
        /// </summary>
        After,

        /// <summary>
        /// Вставить внутрь целевого узла (как дочерний).
        /// </summary>
        Into
    }
    /**@}*/
}
