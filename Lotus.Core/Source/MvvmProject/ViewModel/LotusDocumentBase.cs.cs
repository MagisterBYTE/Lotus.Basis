using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Базовая реализация документа рабочей среды (поддерживает как файловые, так и виртуальные документы проекта).
    /// </summary>
    public abstract class LotusDocumentBase : LotusDockableItemBase, ILotusDocument
    {
        private readonly ILotusDialogService? _dialogService;
        private string _baseTitle;
        private string? _filePath;
        private bool _isDirty;
        private bool _isReadOnly;
        private IReadOnlyList<object> _selectedObjects = Array.Empty<object>();

        /// <summary>
        /// Инициализирует новый экземпляр документа.
        /// </summary>
        /// <param name="documentType">Категория/тип документа (например, "LocalEstimate", "Viewer3D").</param>
        /// <param name="isVirtual">True, если документ является виртуальной вкладкой проекта без отдельного файла.</param>
        /// <param name="contentId">Уникальный идентификатор для раскладки (для виртуальных документов рекомендуется детерминированный ключ).</param>
        /// <param name="title">Базовый заголовок документа без индикатора изменений.</param>
        /// <param name="dialogService">Сервис диалогов для подтверждения сохранения при закрытии файлового документа.</param>
        protected LotusDocumentBase(
            string documentType,
            bool isVirtual = false,
            string? contentId = null,
            string title = "Без имени",
            ILotusDialogService? dialogService = null)
            : base(contentId, title)
        {
            DocumentType = documentType ?? throw new ArgumentNullException(nameof(documentType));
            IsVirtual = isVirtual;
            _baseTitle = title;
            _dialogService = dialogService;
        }

        /// <inheritdoc />
        public string DocumentType { get; }

        /// <inheritdoc />
        public bool IsVirtual { get; }

        /// <summary>
        /// Чистый заголовок документа без символа несохраненных изменений (*).
        /// </summary>
        public string BaseTitle
        {
            get => _baseTitle;
            set
            {
                if (SetProperty(ref _baseTitle, value))
                {
                    OnPropertyChanged(nameof(Title));
                }
            }
        }

        /// <inheritdoc />
        public override string Title
        {
            get => IsDirty ? $"{_baseTitle}*" : _baseTitle;
            set => BaseTitle = value;
        }

        /// <inheritdoc />
        public virtual string? FilePath
        {
            get => _filePath;
            protected set
            {
                if (SetProperty(ref _filePath, value))
                {
                    ToolTip = value;
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        BaseTitle = Path.GetFileName(value);
                    }
                }
            }
        }

        /// <inheritdoc />
        public virtual bool IsDirty
        {
            get => _isDirty;
            set
            {
                if (SetProperty(ref _isDirty, value))
                {
                    OnPropertyChanged(nameof(Title));
                    OnDirtyChanged(_isDirty);
                }
            }
        }

        /// <inheritdoc />
        public virtual bool IsReadOnly
        {
            get => _isReadOnly;
            set => SetProperty(ref _isReadOnly, value);
        }

        /// <inheritdoc />
        public virtual ILotusMementoManager? MementoManager { get; protected set; }

        /// <inheritdoc />
        public IReadOnlyList<object> SelectedObjects => _selectedObjects;

        /// <inheritdoc />
        public event EventHandler? SelectionChanged;

        /// <summary>
        /// Обновляет список выделенных объектов документа и уведомляет подписчиков (Workbench / PropertyInspector).
        /// </summary>
        protected void SetSelectedObjects(IEnumerable<object>? objects)
        {
            _selectedObjects = objects?.ToArray() ?? Array.Empty<object>();
            OnPropertyChanged(nameof(SelectedObjects));
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Вызывается при изменении флага <see cref="IsDirty"/> (удобно переопределять в виртуальных документах, 
        /// чтобы автоматически помечать родительский проект как IsDirty = true).
        /// </summary>
        protected virtual void OnDirtyChanged(bool isDirty)
        {
        }

        /// <inheritdoc />
        public override async Task<bool> CanCloseAsync(CancellationToken cancellationToken = default)
        {
            if (!CanClose)
            {
                return false;
            }

            // Виртуальные документы являются частью проекта: закрытие вкладки не уничтожает данные проекта
            if (IsVirtual || !IsDirty || _dialogService == null)
            {
                return true;
            }

            var result = await _dialogService.ConfirmSaveAsync(
                "Сохранение документа",
                $"Сохранить изменения в файле «{BaseTitle}» перед закрытием?",
                cancellationToken);

            switch (result)
            {
                case LotusDialogResult.Yes:
                    return await SaveAsync(null, cancellationToken);

                case LotusDialogResult.No:
                    return true;

                case LotusDialogResult.Cancel:
                default:
                    return false;
            }
        }

        /// <inheritdoc />
        public virtual async Task LoadAsync(string filePath, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(filePath));
            }

            await OnLoadAsync(filePath, cancellationToken);
            FilePath = filePath;
            IsDirty = false;
        }

        /// <inheritdoc />
        public virtual async Task<bool> SaveAsync(string? filePath = null, CancellationToken cancellationToken = default)
        {
            if (IsReadOnly && string.IsNullOrWhiteSpace(filePath))
            {
                return false;
            }

            var targetPath = filePath ?? FilePath;

            // Для не виртуального документа без пути запрашиваем путь через диалог «Сохранить как»
            if (!IsVirtual && string.IsNullOrWhiteSpace(targetPath))
            {
                if (_dialogService == null)
                {
                    return false;
                }

                var options = CreateSaveFileDialogOptions();
                targetPath = await _dialogService.ShowSaveFileDialogAsync(options, cancellationToken);
                if (string.IsNullOrWhiteSpace(targetPath))
                {
                    return false;
                }
            }

            var saved = await OnSaveAsync(targetPath, cancellationToken);
            if (saved)
            {
                if (!IsVirtual && !string.IsNullOrWhiteSpace(targetPath))
                {
                    FilePath = targetPath;
                }

                IsDirty = false;
            }

            return saved;
        }

        /// <summary>
        /// Формирует настройки диалога сохранения для нового файлового документа (при необходимости переопределяется в наследниках).
        /// </summary>
        protected virtual LotusFileDialogOptions CreateSaveFileDialogOptions()
        {
            return new LotusFileDialogOptions
            {
                Title = "Сохранить файл",
                DefaultFileName = BaseTitle
            };
        }

        /// <summary>
        /// Реализует непосредственную логику загрузки данных из файла.
        /// </summary>
        protected abstract Task OnLoadAsync(string filePath, CancellationToken cancellationToken);

        /// <summary>
        /// Реализует непосредственную логику сохранения данных (в файл или в модель родительского проекта).
        /// </summary>
        protected abstract Task<bool> OnSaveAsync(string? filePath, CancellationToken cancellationToken);
    }
}
