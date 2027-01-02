using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Базовая реализация инструментальной панели файлового менеджера (проводника).
    /// По умолчанию прикрепляется к левой стороне рабочей среды и работает поверх CoreFileSystem.
    /// </summary>
    public class LotusFileExplorerPaneViewModel : LotusToolPaneBase, ILotusFileExplorerPane
    {
        /// <summary>
        /// Фиксированный идентификатор панели файлового менеджера для сохранения раскладки окон.
        /// </summary>
        public const string DefaultContentId = "Lotus.ToolPane.FileExplorer";

        private readonly ILotusWorkbench? _workbench;
        private string? _rootPath;
        private ILotusCollectionViewModelHierarchy? _items;
        private IReadOnlyList<ILotusViewModelHierarchy> _selectedItems = Array.Empty<ILotusViewModelHierarchy>();
        private string? _fileFilter;
        private string? _searchText;
        private bool _showHiddenFiles;
        private bool _syncWithProjectDirectory = true;

        /// <summary>
        /// Инициализирует новый экземпляр панели файлового менеджера.
        /// </summary>
        /// <param name="workbench">Опциональный экземпляр рабочей среды для синхронизации с папкой проекта и выделением.</param>
        /// <param name="contentId">Фиксированный идентификатор панели.</param>
        /// <param name="title">Заголовок вкладки.</param>
        /// <param name="preferredWidth">Начальная ширина панели в пикселях.</param>
        public LotusFileExplorerPaneViewModel(
            ILotusWorkbench? workbench = null,
            string contentId = DefaultContentId,
            string title = "Файлы",
            double preferredWidth = 280.0)
            : base(
                contentId: contentId,
                title: title,
                preferredSide: LotusDockSide.Left,
                preferredWidth: preferredWidth,
                preferredHeight: 400.0,
                isVisible: true)
        {
            IconKey = "Icon.FileExplorer";
            _workbench = workbench;

            if (_workbench != null)
            {
                _workbench.PropertyChanged += OnWorkbenchPropertyChanged;
            }
        }

        /// <summary>
        /// Экземпляр рабочей среды (если передан при создании).
        /// </summary>
        protected ILotusWorkbench? Workbench => _workbench;

        /// <summary>
        /// Автоматически переключать корневую папку проводника на директорию открытого проекта.
        /// </summary>
        public bool SyncWithProjectDirectory
        {
            get => _syncWithProjectDirectory;
            set => SetProperty(ref _syncWithProjectDirectory, value);
        }

        /// <inheritdoc />
        public string? RootPath
        {
            get => _rootPath;
            private set => SetProperty(ref _rootPath, value);
        }

        /// <inheritdoc />
        public ILotusCollectionViewModelHierarchy? Items
        {
            get => _items;
            protected set => SetProperty(ref _items, value);
        }

        /// <inheritdoc />
        public IReadOnlyList<ILotusViewModelHierarchy> SelectedItems
        {
            get => _selectedItems;
            set
            {
                var normalized = value ?? Array.Empty<ILotusViewModelHierarchy>();
                if (ReferenceEquals(_selectedItems, normalized))
                {
                    return;
                }

                _selectedItems = normalized;
                OnPropertyChanged();

                if (_workbench != null && _selectedItems.Count > 0)
                {
                    _workbench.SelectedObjects = ExtractInspectableObjects(_selectedItems);
                }
            }
        }

        /// <inheritdoc />
        public string? FileFilter
        {
            get => _fileFilter;
            set
            {
                if (SetProperty(ref _fileFilter, value))
                {
                    OnFilterChanged();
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
                    OnFilterChanged();
                }
            }
        }

        /// <inheritdoc />
        public bool ShowHiddenFiles
        {
            get => _showHiddenFiles;
            set
            {
                if (SetProperty(ref _showHiddenFiles, value))
                {
                    OnFilterChanged();
                }
            }
        }

        /// <inheritdoc />
        public event EventHandler<string>? FileOpenRequested;

        /// <inheritdoc />
        public virtual async Task OpenDirectoryAsync(string directoryPath, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(directoryPath))
            {
                throw new ArgumentException("Путь к директории не может быть пустым.", nameof(directoryPath));
            }

            if (!Directory.Exists(directoryPath))
            {
                return;
            }

            SelectedItems = Array.Empty<ILotusViewModelHierarchy>();
            RootPath = directoryPath;
            ToolTip = directoryPath;
            Items = await BuildFileSystemTreeAsync(directoryPath, cancellationToken);
        }

        /// <inheritdoc />
        public virtual async Task RefreshAsync(CancellationToken cancellationToken = default)
        {
            if (!string.IsNullOrWhiteSpace(RootPath) && Directory.Exists(RootPath))
            {
                await OpenDirectoryAsync(RootPath, cancellationToken);
            }
        }

        /// <inheritdoc />
        public virtual async Task OpenFileAsync(string filePath, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                return;
            }

            await OnOpenFileAsync(filePath, cancellationToken);
            FileOpenRequested?.Invoke(this, filePath);
        }

        /// <summary>
        /// Создает и загружает иерархическую коллекцию элементов файловой системы для указанной папки 
        /// (переопределяется для связывания с FileSystemDirectory / LotusFileSystemCollectionViewModel).
        /// </summary>
        protected virtual Task<ILotusCollectionViewModelHierarchy?> BuildFileSystemTreeAsync(
            string directoryPath,
            CancellationToken cancellationToken)
        {
            return Task.FromResult<ILotusCollectionViewModelHierarchy?>(null);
        }

        /// <summary>
        /// Выполняет логику открытия файла в редакторе (переопределяется в наследниках).
        /// </summary>
        protected virtual Task OnOpenFileAsync(string filePath, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        /// <summary>
        /// Извлекает объекты для отображения в инспекторе свойств из выделенных узлов файловой системы.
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
        /// Вызывается при изменении параметров фильтрации (<see cref="FileFilter"/>, <see cref="SearchText"/>, <see cref="ShowHiddenFiles"/>).
        /// </summary>
        protected virtual void OnFilterChanged()
        {
        }

        private async void OnWorkbenchPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (!SyncWithProjectDirectory || _workbench == null)
            {
                return;
            }

            if (e.PropertyName == nameof(ILotusWorkbench.CurrentProject))
            {
                var projectPath = _workbench.CurrentProject?.FilePath;
                if (!string.IsNullOrWhiteSpace(projectPath))
                {
                    var dir = Path.GetDirectoryName(projectPath);
                    if (!string.IsNullOrWhiteSpace(dir))
                    {
                        await OpenDirectoryAsync(dir);
                    }
                }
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