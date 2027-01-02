using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Базовая реализация инструментальной панели обозревателя проекта.
    /// По умолчанию прикрепляется к левой стороне рабочей среды, отслеживает CurrentProject 
    /// и транслирует выделенные узлы дерева в ILotusWorkbench.SelectedObjects.
    /// </summary>
    public class LotusProjectExplorerPaneViewModel : LotusToolPaneBase, ILotusProjectExplorerPane
    {
        /// <summary>
        /// Фиксированный идентификатор панели обозревателя проекта для сохранения раскладки окон.
        /// </summary>
        public const string DefaultContentId = "Lotus.ToolPane.ProjectExplorer";

        private readonly ILotusWorkbench? _workbench;
        private ILotusProject? _currentProject;
        private ILotusCollectionViewModelHierarchy? _nodes;
        private IReadOnlyList<ILotusViewModelHierarchy> _selectedNodes = Array.Empty<ILotusViewModelHierarchy>();
        private string? _searchText;

        /// <summary>
        /// Инициализирует новый экземпляр панели обозревателя проекта.
        /// </summary>
        /// <param name="workbench">Опциональный экземпляр рабочей среды для автоматического отслеживания проекта и выделения.</param>
        /// <param name="contentId">Фиксированный идентификатор панели.</param>
        /// <param name="title">Заголовок вкладки.</param>
        /// <param name="preferredWidth">Начальная ширина панели в пикселях.</param>
        public LotusProjectExplorerPaneViewModel(
            ILotusWorkbench? workbench = null,
            string contentId = DefaultContentId,
            string title = "Обозреватель проекта",
            double preferredWidth = 280.0)
            : base(
                contentId: contentId,
                title: title,
                preferredSide: LotusDockSide.Left,
                preferredWidth: preferredWidth,
                preferredHeight: 400.0,
                isVisible: true)
        {
            IconKey = "Icon.ProjectExplorer";
            _workbench = workbench;

            if (_workbench != null)
            {
                _workbench.PropertyChanged += OnWorkbenchPropertyChanged;
                BindProject(_workbench.CurrentProject);
            }
        }

        /// <summary>
        /// Экземпляр рабочей среды (если передан при создании).
        /// </summary>
        protected ILotusWorkbench? Workbench => _workbench;

        /// <inheritdoc />
        public ILotusProject? CurrentProject
        {
            get => _currentProject;
            private set => SetProperty(ref _currentProject, value);
        }

        /// <inheritdoc />
        public ILotusCollectionViewModelHierarchy? Nodes
        {
            get => _nodes;
            protected set => SetProperty(ref _nodes, value);
        }

        /// <inheritdoc />
        public IReadOnlyList<ILotusViewModelHierarchy> SelectedNodes
        {
            get => _selectedNodes;
            set
            {
                var normalized = value ?? Array.Empty<ILotusViewModelHierarchy>();
                if (ReferenceEquals(_selectedNodes, normalized))
                {
                    return;
                }

                _selectedNodes = normalized;
                OnPropertyChanged();
                OnSelectedNodesChanged(_selectedNodes);

                if (_workbench != null && _selectedNodes.Count > 0)
                {
                    _workbench.SelectedObjects = ExtractInspectableObjects(_selectedNodes);
                }
            }
        }

        /// <inheritdoc />
        public string? SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    OnSearchTextChanged(_searchText);
                }
            }
        }

        /// <inheritdoc />
        public virtual void BindProject(ILotusProject? project)
        {
            if (ReferenceEquals(_currentProject, project))
            {
                return;
            }

            SelectedNodes = Array.Empty<ILotusViewModelHierarchy>();
            CurrentProject = project;
            Nodes = project != null ? BuildProjectTree(project) : null;
        }

        /// <inheritdoc />
        public virtual void ExpandAll()
        {
            if (Nodes == null)
            {
                return;
            }

            foreach (var root in Nodes.OfType<ILotusViewModelHierarchy>())
            {
                SetExpandedRecursive(root, true);
            }
        }

        /// <inheritdoc />
        public virtual void CollapseAll()
        {
            if (Nodes == null)
            {
                return;
            }

            foreach (var root in Nodes.OfType<ILotusViewModelHierarchy>())
            {
                SetExpandedRecursive(root, false);
            }
        }

        /// <inheritdoc />
        public virtual Task OpenNodeAsync(ILotusViewModelHierarchy node, CancellationToken cancellationToken = default)
        {
            if (node == null || CurrentProject == null || _workbench == null)
            {
                return Task.CompletedTask;
            }

            var documentKey = ResolveDocumentKey(node);
            if (!string.IsNullOrWhiteSpace(documentKey))
            {
                var document = CurrentProject.OpenDocument(documentKey);
                if (document != null)
                {
                    _workbench.ShowDocument(document);
                }
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// Строит иерархическую коллекцию узлов для указанного проекта (переопределяется в прикладных редакторах).
        /// </summary>
        protected virtual ILotusCollectionViewModelHierarchy? BuildProjectTree(ILotusProject project)
        {
            return null;
        }

        /// <summary>
        /// Извлекает объекты для отображения в инспекторе свойств из выделенных узлов дерева.
        /// По умолчанию возвращает вложенные модели (Model), если они есть, либо сами ViewModel узлов.
        /// </summary>
        protected virtual IReadOnlyList<object> ExtractInspectableObjects(IReadOnlyList<ILotusViewModelHierarchy> nodes)
        {
            var result = new List<object>(nodes.Count);
            foreach (var node in nodes)
            {
                if (node is ILotusViewModel vm && vm.Model != null)
                {
                    result.Add(vm.Model);
                }
                else
                {
                    result.Add(node);
                }
            }

            return result;
        }

        /// <summary>
        /// Определяет ключ виртуального документа проекта по узлу дерева при двойном клике (переопределяется в наследниках).
        /// </summary>
        protected virtual string? ResolveDocumentKey(ILotusViewModelHierarchy node)
        {
            return null;
        }

        /// <summary>
        /// Вызывается при изменении списка выделенных узлов в обозревателе.
        /// </summary>
        protected virtual void OnSelectedNodesChanged(IReadOnlyList<ILotusViewModelHierarchy> selectedNodes)
        {
        }

        /// <summary>
        /// Вызывается при изменении строки фильтрации дерева.
        /// </summary>
        protected virtual void OnSearchTextChanged(string? searchText)
        {
        }

        private static void SetExpandedRecursive(ILotusViewModelHierarchy node, bool isExpanded)
        {
            node.IsExpanded = isExpanded;
            foreach (var child in node.ChildNodes.OfType<ILotusViewModelHierarchy>())
            {
                SetExpandedRecursive(child, isExpanded);
            }
        }

        private void OnWorkbenchPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ILotusWorkbench.CurrentProject) && _workbench != null)
            {
                BindProject(_workbench.CurrentProject);
            }
        }

        /// <inheritdoc />
        protected override void Dispose(bool disposing)
        {
            if (disposing && _workbench != null)
            {
                _workbench.PropertyChanged -= OnWorkbenchPropertyChanged;
            }

            base.Dispose(disposing);
        }
    }
}