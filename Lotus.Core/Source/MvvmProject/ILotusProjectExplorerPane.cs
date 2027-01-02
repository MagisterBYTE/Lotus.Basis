using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;


namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Контракт инструментальной панели обозревателя проекта.
    /// Отображает иерархическую структуру текущего проекта, синхронизирует выделение 
    /// с рабочей средой и открывает виртуальные документы по запросу пользователя.
    /// </summary>
    public interface ILotusProjectExplorerPane : ILotusToolPane
    {
        /// <summary>
        /// Текущий проект, структура которого отображается в обозревателе.
        /// </summary>
        ILotusProject? CurrentProject { get; }

        /// <summary>
        /// Иерархическая коллекция узлов проекта для привязки к LotusTreeView / TreeView.
        /// </summary>
        ILotusCollectionViewModelHierarchy? Nodes { get; }

        /// <summary>
        /// Текущие выделенные узлы в дереве проекта (поддержка множественного выделения).
        /// </summary>
        IReadOnlyList<ILotusViewModelHierarchy> SelectedNodes { get; set; }

        /// <summary>
        /// Текстовый фильтр поиска по узлам дерева проекта.
        /// </summary>
        string? SearchText { get; set; }

        /// <summary>
        /// Перестраивает дерево обозревателя для указанного проекта.
        /// </summary>
        /// <param name="project">Новый активный проект или null при закрытии проекта.</param>
        void BindProject(ILotusProject? project);

        /// <summary>
        /// Раскрывает все узлы в дереве проекта.
        /// </summary>
        void ExpandAll();

        /// <summary>
        /// Сворачивает все узлы в дереве проекта.
        /// </summary>
        void CollapseAll();

        /// <summary>
        /// Активирует или открывает документ/представление, связанное с указанным узлом дерева 
        /// (обычно вызывается по двойному клику или нажатию Enter).
        /// </summary>
        /// <param name="node">Узел дерева проекта.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        Task OpenNodeAsync(ILotusViewModelHierarchy node, CancellationToken cancellationToken = default);
    }
}