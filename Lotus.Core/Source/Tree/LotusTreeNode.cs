using System;
using System.Collections.Generic;

namespace Lotus.Core
{
    /**
     * \defgroup CoreTreeNode Подсистема иерархических данных
     * \ingroup Core
     * \brief Подсистема иерархических данных реализует универсальный тип узла дерева, совокупность которых
        формирует иерархическое дерево.
     * @{
     */

    /// <summary>
    /// Базовый интерфейс узла дерева (уровень модели данных, без привязки к UI).
    /// </summary>
    public interface ILotusTreeNode
    {
        /// <summary>
        /// Порядок следования узла (индекс расположения среди соседних узлов).
        /// </summary>
        int Order { get; set; }

        /// <summary>
        /// Родительский узел.
        /// </summary>
        ILotusTreeNode? IParentTreeNode { get; set; }

        /// <summary>
        /// Коллекция дочерних узлов.
        /// </summary>
        IEnumerable<ILotusTreeNode>? IChildNodes { get; }
    }

    /// <summary>
    /// Обобщённый интерфейс узла дерева с типизированным идентификатором.
    /// </summary>
    /// <typeparam name="TKey">Тип идентификатора узла.</typeparam>
    public interface ILotusTreeNode<TKey> : ILotusTreeNode, ILotusIdentifierId<TKey>
        where TKey : notnull, IEquatable<TKey>
    {
        /// <summary>
        /// Идентификатор родительского узла (удобно для плоских списков и сериализации в БД/API).
        /// </summary>
        TKey? ParentId { get; set; }
    }

    /// <summary>
    /// Интерфейс узла дерева с поддержкой состояния отображения в UI (выбор, флажок, раскрытие).
    /// </summary>
    public interface ILotusTreeNodeState : ILotusTreeNode
    {
        /// <summary>
        /// Статус выбора узла.
        /// </summary>
        bool IsSelected { get; set; }

        /// <summary>
        /// Статус выбора узла флажком (поддерживает неопределённое состояние null).
        /// </summary>
        bool? IsChecked { get; set; }

        /// <summary>
        /// Статус раскрытия узла.
        /// </summary>
        bool IsExpanded { get; set; }
    }

    /// <summary>
    /// Полнофункциональный интерфейс наблюдаемого/интерактивного узла дерева с Guid-идентификатором.
    /// </summary>
    public interface ILotusTreeNodeView : ILotusTreeNode<Guid>, ILotusTreeNodeState, ILotusNameable, ILotusCheckOne<ILotusTreeNode>
    {
    }
    /**@}*/
}