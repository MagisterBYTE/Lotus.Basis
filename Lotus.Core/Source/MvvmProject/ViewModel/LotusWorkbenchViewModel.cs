using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;


namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Базовая реализация рабочей среды (Workbench), объединяющая проект, открытые документы (MDI),
    /// инструментальные панели, контекст выделения и командную панель.
    /// </summary>
    public class LotusWorkbenchViewModel : ILotusWorkbench
    {
        private readonly string _applicationTitle;
        private readonly ILotusCommandBarService? _commandBarService;
        private readonly ILotusStatusBarService? _statusBarService;
        private string _title;
        private ILotusProject? _currentProject;
        private ILotusDocument? _activeDocument;
        private ILotusMementoManager? _activeMementoManager;
        private IReadOnlyList<object> _selectedObjects = Array.Empty<object>();
        private bool _isDisposed;

        /// <summary>
        /// Инициализирует новый экземпляр рабочей среды.
        /// </summary>
        /// <param name="applicationTitle">Базовое название приложения для заголовка главного окна.</param>
        /// <param name="commandBarService">Опциональный сервис командной панели / Ribbon для автоматического обновления контекста.</param>
        /// <param name="statusBarService">Опциональный сервис строки состояния.</param>
        public LotusWorkbenchViewModel(
            string applicationTitle = "Lotus Studio",
            ILotusCommandBarService? commandBarService = null,
            ILotusStatusBarService? statusBarService = null)
        {
            _applicationTitle = applicationTitle;
            _title = applicationTitle;
            _commandBarService = commandBarService;
            _statusBarService = statusBarService;

            Documents = new ObservableCollection<ILotusDocument>();
            ToolPanes = new ObservableCollection<ILotusToolPane>();
        }

        /// <inheritdoc />
        public virtual string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        /// <inheritdoc />
        public ILotusProject? CurrentProject
        {
            get => _currentProject;
            private set
            {
                if (_currentProject == value)
                {
                    return;
                }

                if (_currentProject != null)
                {
                    _currentProject.PropertyChanged -= OnCurrentProjectPropertyChanged;
                }

                _currentProject = value;

                if (_currentProject != null)
                {
                    _currentProject.PropertyChanged += OnCurrentProjectPropertyChanged;
                }

                OnPropertyChanged();
                UpdateActiveMementoManager();
                UpdateWindowTitle();
            }
        }

        /// <inheritdoc />
        public ObservableCollection<ILotusDocument> Documents { get; }

        /// <inheritdoc />
        public ObservableCollection<ILotusToolPane> ToolPanes { get; }

        /// <inheritdoc />
        public virtual ILotusDocument? ActiveDocument
        {
            get => _activeDocument;
            set
            {
                if (_activeDocument == value)
                {
                    return;
                }

                if (_activeDocument != null)
                {
                    _activeDocument.SelectionChanged -= OnActiveDocumentSelectionChanged;
                    _activeDocument.PropertyChanged -= OnActiveDocumentPropertyChanged;
                    _activeDocument.IsActive = false;
                }

                _activeDocument = value;

                if (_activeDocument != null)
                {
                    _activeDocument.SelectionChanged += OnActiveDocumentSelectionChanged;
                    _activeDocument.PropertyChanged += OnActiveDocumentPropertyChanged;
                    _activeDocument.IsActive = true;
                    _activeDocument.IsSelected = true;
                    SelectedObjects = _activeDocument.SelectedObjects;
                }
                else
                {
                    SelectedObjects = Array.Empty<object>();
                }

                OnPropertyChanged();
                UpdateActiveMementoManager();
                UpdateWindowTitle();
                _commandBarService?.UpdateContext(_activeDocument);
                ActiveDocumentChanged?.Invoke(this, _activeDocument);
            }
        }

        /// <inheritdoc />
        public ILotusMementoManager? ActiveMementoManager
        {
            get => _activeMementoManager;
            private set => SetProperty(ref _activeMementoManager, value);
        }

        /// <inheritdoc />
        public virtual IReadOnlyList<object> SelectedObjects
        {
            get => _selectedObjects;
            set
            {
                var normalized = value ?? Array.Empty<object>();
                if (ReferenceEquals(_selectedObjects, normalized))
                {
                    return;
                }

                _selectedObjects = normalized;
                OnPropertyChanged();
                SelectionChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <inheritdoc />
        public event EventHandler<ILotusDocument?>? ActiveDocumentChanged;

        /// <inheritdoc />
        public event EventHandler? SelectionChanged;

        /// <inheritdoc />
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <inheritdoc />
        public virtual async Task OpenProjectAsync(ILotusProject project, CancellationToken cancellationToken = default)
        {
            if (project == null)
            {
                throw new ArgumentNullException(nameof(project));
            }

            if (CurrentProject != null)
            {
                var closed = await CloseProjectAsync(cancellationToken);
                if (!closed)
                {
                    return;
                }
            }

            CurrentProject = project;
            _statusBarService?.SetStatus($"Проект «{project.Name}» открыт", LotusStatusBarMode.Ready);
        }

        /// <inheritdoc />
        public virtual async Task<bool> CloseProjectAsync(CancellationToken cancellationToken = default)
        {
            if (CurrentProject == null)
            {
                return true;
            }

            if (!await CurrentProject.CanCloseAsync(cancellationToken))
            {
                return false;
            }

            // Закрываем все виртуальные документы в MDI без повторного запроса сохранения
            var virtualDocs = Documents.Where(d => d.IsVirtual).ToList();
            foreach (var doc in virtualDocs)
            {
                if (ActiveDocument == doc)
                {
                    ActiveDocument = null;
                }

                Documents.Remove(doc);
            }

            var projectToDispose = CurrentProject;
            CurrentProject = null;
            projectToDispose.Dispose();

            if (ActiveDocument == null && Documents.Count > 0)
            {
                ActiveDocument = Documents.Last();
            }

            _statusBarService?.SetStatus("Готово", LotusStatusBarMode.Ready);
            return true;
        }

        /// <inheritdoc />
        public virtual void ShowDocument(ILotusDocument document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }

            var existing = Documents.FirstOrDefault(d => d.ContentId == document.ContentId);
            if (existing != null)
            {
                ActiveDocument = existing;
                return;
            }

            Documents.Add(document);
            ActiveDocument = document;
        }

        /// <inheritdoc />
        public virtual async Task<bool> CloseDocumentAsync(ILotusDocument document, CancellationToken cancellationToken = default)
        {
            if (document == null || !Documents.Contains(document))
            {
                return true;
            }

            if (!await document.CanCloseAsync(cancellationToken))
            {
                return false;
            }

            var index = Documents.IndexOf(document);
            var wasActive = ActiveDocument == document;

            Documents.Remove(document);

            // Автономные (не виртуальные) документы при закрытии вкладки освобождают ресурсы
            if (!document.IsVirtual)
            {
                document.OnClosed();
            }

            if (wasActive)
            {
                ActiveDocument = Documents.Count > 0
                    ? Documents[Math.Clamp(index - 1, 0, Documents.Count - 1)]
                    : null;
            }

            return true;
        }

        /// <inheritdoc />
        public virtual async Task<bool> CloseAllDocumentsAsync(CancellationToken cancellationToken = default)
        {
            var snapshot = Documents.ToList();
            foreach (var doc in snapshot)
            {
                if (!await CloseDocumentAsync(doc, cancellationToken))
                {
                    return false;
                }
            }

            return true;
        }

        /// <inheritdoc />
        public TToolPane? GetToolPane<TToolPane>() where TToolPane : class, ILotusToolPane
        {
            return ToolPanes.OfType<TToolPane>().FirstOrDefault();
        }

        /// <inheritdoc />
        public void ShowToolPane<TToolPane>() where TToolPane : class, ILotusToolPane
        {
            var pane = GetToolPane<TToolPane>();
            if (pane != null)
            {
                pane.IsVisible = true;
                pane.IsAutoHidden = false;
                pane.IsSelected = true;
                pane.IsActive = true;
            }
        }
        /// 
        /// Обновляет активный менеджер истории изменений (приоритет у активного документа, затем у проекта).
        /// 
        protected virtual void UpdateActiveMementoManager()
        {
            ActiveMementoManager = ActiveDocument?.MementoManager ?? CurrentProject?.MementoManager;
        }
        /// 
        /// Формирует актуальный заголовок главного окна на основе проекта или активного документа.
        /// 
        protected virtual void UpdateWindowTitle()
        {
            if (CurrentProject != null)
            {
                var dirtyMarker = CurrentProject.IsDirty ? "*" : string.Empty;
                Title = $"{CurrentProject.Name}{dirtyMarker} — {_applicationTitle}";
            }
            else if (ActiveDocument != null)
            {
                Title = $"{ActiveDocument.Title} — {_applicationTitle}";
            }
            else
            {
                Title = _applicationTitle;
            }
        }
        private void OnCurrentProjectPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ILotusProject.Name) ||
            e.PropertyName == nameof(ILotusProject.IsDirty))
            {
                UpdateWindowTitle();
            }
        }
        private void OnActiveDocumentPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ILotusDocument.Title) ||
            e.PropertyName == nameof(ILotusDocument.IsDirty))
            {
                UpdateWindowTitle();
            }
            else if (e.PropertyName == nameof(ILotusDocument.MementoManager))
            {
                UpdateActiveMementoManager();
            }
        }
        private void OnActiveDocumentSelectionChanged(object? sender, EventArgs e)
        {
            if (ActiveDocument != null)
            {
                SelectedObjects = ActiveDocument.SelectedObjects;
            }
        }
        /// 
        /// Устанавливает значение свойства и уведомляет подписчиков.
        /// 
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return false;
            }
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
        /// 
        /// Вызывает событие .
        /// 
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        /// 
        /// Освобождает ресурсы рабочей среды, закрывая проект, документы и инструментальные панели.
        /// 
        protected virtual void Dispose(bool disposing)
        {
            if (_isDisposed)
            {
                return;
            }
            if (disposing)
            {
                if (_activeDocument != null)
                {
                    _activeDocument.SelectionChanged -= OnActiveDocumentSelectionChanged;
                    _activeDocument.PropertyChanged -= OnActiveDocumentPropertyChanged;
                }
                if (_currentProject != null)
                {
                    _currentProject.PropertyChanged -= OnCurrentProjectPropertyChanged;
                    _currentProject.Dispose();
                    _currentProject = null;
                }
                foreach (var doc in Documents.Where(d => !d.IsVirtual))
                {
                    doc.Dispose();
                }
                Documents.Clear();
                foreach (var pane in ToolPanes)
                {
                    pane.Dispose();
                }
                ToolPanes.Clear();
            }
            _isDisposed = true;
        }
        /// 
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
