using System;
using System.Collections.Generic;
using System.Linq;

namespace Lotus.Core
{
    /** \addtogroup CoreViewModel
    *@{*/
    /// <summary>
    /// Аргументы DnD узла или группы узлов иерархического дерева (только уведомление; без перестановки).
    /// </summary>
    public sealed class TreeViewNodeDragEventArgs : EventArgs
    {
        /// <summary>
        /// Первый (основной) перетаскиваемый узел.
        /// </summary>
        public ILotusViewModelHierarchy Source { get; }

        /// <summary>
        /// Полный список перетаскиваемых узлов.
        /// </summary>
        public IReadOnlyList<ILotusViewModelHierarchy> Sources { get; }

        /// <summary>
        /// Признак группового перетаскивания (более одного узла).
        /// </summary>
        public bool IsMultiDrag => Sources.Count > 1;

        /// <summary>
        /// Узел-ориентир (перед/после/внутрь которого вставка), если есть.
        /// </summary>
        public ILotusViewModelHierarchy? Target { get; }

        /// <summary>
        /// Позиция относительно <see cref="Target"/>.
        /// </summary>
        public TTreeViewNodeDropPosition? Position { get; }

        /// <summary>
        /// Признак копирования (<c>true</c> — копирование, <c>false</c> — перемещение).
        /// </summary>
        public bool IsCopy { get; }

        /// <summary>
        /// Политика частичного переноса при групповом перетаскивании:
        /// <c>false</c> — строгий режим (если хотя бы один узел невалиден, операция запрещена),
        /// <c>true</c> — перенос всех подходящих узлов с пропуском неподходящих.
        /// </summary>
        public bool AllowPartial { get; }

        /// <summary>
        /// Создать аргументы события для одного перетаскиваемого узла.
        /// </summary>
        /// <param name="source">Перетаскиваемый узел.</param>
        /// <param name="target">Целевой узел.</param>
        /// <param name="position">Позиция относительно целевого узла.</param>
        /// <param name="isCopy">Признак копирования (удержан модификатор Ctrl) вместо перемещения.</param>
        /// <param name="allowPartial">Политика частичного переноса: <c>false</c> — атомарный перенос всех узлов, <c>true</c> — перенос только валидных узлов.</param>
        public TreeViewNodeDragEventArgs(
            ILotusViewModelHierarchy source,
            ILotusViewModelHierarchy? target = null,
            TTreeViewNodeDropPosition? position = null,
            bool isCopy = false,
            bool allowPartial = false)
        {
            ArgumentNullException.ThrowIfNull(source);

            Source = source;
            Sources = [source];
            Target = target;
            Position = position;
            IsCopy = isCopy;
            AllowPartial = allowPartial;
        }

        /// <summary>
        /// Создать аргументы события для группы перетаскиваемых узлов.
        /// </summary>
        /// <param name="sources">Коллекция перетаскиваемых узлов.</param>
        /// <param name="target">Целевой узел.</param>
        /// <param name="position">Позиция относительно целевого узла.</param>
        /// <param name="isCopy">Признак копирования (удержан модификатор Ctrl) вместо перемещения.</param>
        /// <param name="allowPartial">Политика частичного переноса: <c>false</c> — атомарный перенос всех узлов, <c>true</c> — перенос только валидных узлов.</param>
        public TreeViewNodeDragEventArgs(
            IEnumerable<ILotusViewModelHierarchy> sources,
            ILotusViewModelHierarchy? target = null,
            TTreeViewNodeDropPosition? position = null,
            bool isCopy = false,
            bool allowPartial = false)
        {
            ArgumentNullException.ThrowIfNull(sources);

            var list = sources.Where(static item => item != null).Distinct().ToArray();
            if (list.Length == 0)
            {
                throw new ArgumentException("Коллекция перетаскиваемых узлов не должна быть пустой.", nameof(sources));
            }

            Source = list[0];
            Sources = list;
            Target = target;
            Position = position;
            IsCopy = isCopy;
            AllowPartial = allowPartial;
        }
    }
    /**@}*/
}
