using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Базовая реализация проекта-контейнера, объединяющего файл на диске и набор виртуальных документов.
    /// </summary>
    public abstract class LotusProjectBase : ILotusProject
    {
        private readonly ILotusDialogService? _dialogService;
        private readonly List<ILotusDocument> _documents = new List<ILotusDocument>();
        private string _name;
        private string? _filePath;
        private bool _isDirty;
        private bool _isDisposed;

        /// <summary>
        /// Инициализирует новый экземпляр проекта.
        /// </summary>
        /// <param name="name">Отображаемое имя проекта.</param>
        /// <param name="mementoManager">Менеджер истории изменений проекта (если null — создается стандартный LotusMementoManager).</param>
        /// <param name="dialogService">Сервис диалогов для подтверждения сохранения и выбора пути файла.</param>
        protected LotusProjectBase(
            string name = "Новый проект",
            ILotusMementoManager? mementoManager = null,
            ILotusDialogService? dialogService = null)
        {
            _name = name;
            MementoManager = mementoManager ?? new MementoManager();
            _dialogService = dialogService;
        }

        /// <inheritdoc />
        public virtual string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        /// <inheritdoc />
        public virtual string? FilePath
        {
            get => _filePath;
            protected set
            {
                if (SetProperty(ref _filePath, value) && !string.IsNullOrWhiteSpace(value))
                {
                    Name = Path.GetFileNameWithoutExtension(value);
                }
            }
        }

        /// <inheritdoc />
        public virtual bool IsDirty
        {
            get => _isDirty;
            set => SetProperty(ref _isDirty, value);
        }

        /// <inheritdoc />
        public ILotusMementoManager MementoManager { get; }

        /// <inheritdoc />
        public IReadOnlyList<ILotusDocument> Documents => _documents;

        /// <summary>
        /// Признак того, что проект уже освобожден.
        /// </summary>
        protected bool IsDisposed => _isDisposed;

        /// <inheritdoc />
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Регистрирует виртуальный документ в составе проекта и отслеживает его флаг <see cref="ILotusDocument.IsDirty"/>.
        /// </summary>
        protected void RegisterDocument(ILotusDocument document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }

            if (_documents.Contains(document))
            {
                return;
            }

            _documents.Add(document);
            document.PropertyChanged += OnChildDocumentPropertyChanged;
            OnPropertyChanged(nameof(Documents));
        }

        /// <summary>
        /// Удаляет виртуальный документ из состава проекта и отписывается от его событий.
        /// </summary>
        protected bool UnregisterDocument(ILotusDocument document)
        {
            if (document == null || !_documents.Remove(document))
            {
                return false;
            }

            document.PropertyChanged -= OnChildDocumentPropertyChanged;
            OnPropertyChanged(nameof(Documents));
            return true;
        }

        /// <summary>
        /// Ищет уже созданный виртуальный документ по типу или ключу.
        /// </summary>
        protected TDocument? FindDocument<TDocument>(Func<TDocument, bool>? predicate = null)
            where TDocument : class, ILotusDocument
        {
            return predicate == null
                ? _documents.OfType<TDocument>().FirstOrDefault()
                : _documents.OfType<TDocument>().FirstOrDefault(predicate);
        }

        /// <inheritdoc />
        public abstract ILotusDocument? OpenDocument(string documentKey);

        /// <inheritdoc />
        public virtual async Task LoadAsync(string filePath, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Путь к файлу проекта не может быть пустым.", nameof(filePath));
            }

            await OnLoadAsync(filePath, cancellationToken);
            FilePath = filePath;
            ResetDirtyState();
        }

        /// <inheritdoc />
        public virtual async Task<bool> SaveAsync(string? filePath = null, CancellationToken cancellationToken = default)
        {
            var targetPath = filePath ?? FilePath;

            if (string.IsNullOrWhiteSpace(targetPath))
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

            // Предварительно даем возможность всем виртуальным документам зафиксировать данные в модель проекта
            foreach (var doc in _documents)
            {
                if (doc.IsDirty)
                {
                    await doc.SaveAsync(null, cancellationToken);
                }
            }

            var saved = await OnSaveAsync(targetPath, cancellationToken);
            if (saved)
            {
                FilePath = targetPath;
                ResetDirtyState();
            }

            return saved;
        }

        /// <inheritdoc />
        public virtual async Task<bool> CanCloseAsync(CancellationToken cancellationToken = default)
        {
            if (!IsDirty || _dialogService == null)
            {
                return true;
            }

            var result = await _dialogService.ConfirmSaveAsync(
                "Сохранение проекта",
                $"Сохранить изменения в проекте «{Name}» перед закрытием?",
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

        /// <summary>
        /// Сбрасывает флаг несохраненных изменений у проекта и всех его виртуальных документов.
        /// </summary>
        protected void ResetDirtyState()
        {
            foreach (var doc in _documents)
            {
                doc.IsDirty = false;
            }

            IsDirty = false;
        }

        /// <summary>
        /// Формирует настройки диалога сохранения для нового проекта (переопределяется в наследниках для указания расширения).
        /// </summary>
        protected virtual LotusFileDialogOptions CreateSaveFileDialogOptions()
        {
            return new LotusFileDialogOptions
            {
                Title = "Сохранить проект",
                DefaultFileName = Name
            };
        }

        /// <summary>
        /// Реализует непосредственную загрузку данных проекта из файла.
        /// </summary>
        protected abstract Task OnLoadAsync(string filePath, CancellationToken cancellationToken);

        /// <summary>
        /// Реализует непосредственную сериализацию модели проекта в файл.
        /// </summary>
        protected abstract Task<bool> OnSaveAsync(string filePath, CancellationToken cancellationToken);

        private void OnChildDocumentPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ILotusDocument.IsDirty) &&
                sender is ILotusDocument doc &&
                doc.IsDirty)
            {
                IsDirty = true;
            }
        }

        /// <summary>
        /// Устанавливает значение свойства и уведомляет подписчиков.
        /// </summary>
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

        /// <summary>
        /// Вызывает событие <see cref="PropertyChanged"/>.
        /// </summary>
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Освобождает ресурсы проекта и всех вложенных виртуальных документов.
        /// </summary>
        protected virtual void Dispose(bool disposing)
        {
            if (_isDisposed)
            {
                return;
            }

            if (disposing)
            {
                foreach (var doc in _documents)
                {
                    doc.PropertyChanged -= OnChildDocumentPropertyChanged;
                    doc.Dispose();
                }

                _documents.Clear();
            }

            _isDisposed = true;
        }

        /// <inheritdoc />
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}