using System.ComponentModel;

namespace Lotus.Core
{
    /** \addtogroup CoreFileSystem
    *@{*/
    /// <summary>
    /// Элемент ViewModel иерархии для сущности файловой системы (<see cref="ILotusFileSystemEntity"/>).
    /// Синхронизирует имя, состояние фоновой загрузки и правила перетаскивания узлов дерева.
    /// </summary>
    public class FileSystemViewModel : ViewModelHierarchy<ILotusFileSystemEntity>
    {
        #region Static fields
        protected static readonly PropertyChangedEventArgs PropertyArgsIsLoading = new(nameof(IsLoading));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsLoaded = new(nameof(IsLoaded));
        protected static readonly PropertyChangedEventArgs PropertyArgsFullName = new(nameof(FullName));
        #endregion

        #region Properties
        /// <summary>
        /// Признак того, что элемент является директорией.
        /// </summary>
        public bool IsDirectory => _model.IsDirectory;

        /// <summary>
        /// Флаг выполнения асинхронной загрузки содержимого директории в фоновом потоке.
        /// </summary>
        public bool IsLoading => _model.IsLoading;

        /// <summary>
        /// Флаг завершения загрузки содержимого директории.
        /// </summary>
        public bool IsLoaded => _model.IsLoaded;

        /// <summary>
        /// Полный путь к элементу в файловой системе.
        /// </summary>
        public string FullName => _model.FullName;

        /// <summary>
        /// Возможность перетаскивать элемент в UI-дереве (запрещено только для корневого узла).
        /// </summary>
        public override bool UIDraggableStatus => !IsRoot;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="model">Модель сущности файловой системы.</param>
        /// <param name="parent">Родительский элемент ViewModel.</param>
        public FileSystemViewModel(ILotusFileSystemEntity model, ILotusViewModelHierarchy? parent)
            : base(model, parent, model.Name)
        {
            if (_model is INotifyPropertyChanged notifyModel)
            {
                notifyModel.PropertyChanged += OnModelPropertyChanged;
            }
        }
        #endregion

        #region ILotusViewModelHierarchy methods
        /// <summary>
        /// Проверка возможности принять дочерний элемент при перетаскивании внутрь (<see cref="TTreeViewNodeDropPosition.Into"/>).
        /// Внутрь можно помещать элементы только если текущий узел является директорией.
        /// </summary>
        /// <param name="viewModel">Перетаскиваемый элемент ViewModel.</param>
        /// <returns><c>true</c>, если текущий узел может принять дочерний элемент.</returns>
        public override bool CanAcceptChildViewModel(ILotusViewModelHierarchy viewModel)
        {
            return _model.IsDirectory && viewModel.Model is ILotusFileSystemEntity;
        }

        /// <summary>
        /// Проверка возможности вставки элемента рядом (<see cref="TTreeViewNodeDropPosition.Before"/> или <see cref="TTreeViewNodeDropPosition.After"/>).
        /// </summary>
        /// <param name="viewModel">Перетаскиваемый элемент ViewModel.</param>
        /// <returns><c>true</c>, если вставка на данном уровне поддерживается.</returns>
        public override bool IsSupportViewModel(ILotusViewModelHierarchy viewModel)
        {
            return IParent?.Model is ILotusFileSystemDirectory && viewModel.Model is ILotusFileSystemEntity;
        }
        #endregion

        #region Event handlers
        /// <summary>
        /// Обработчик события изменения свойств модели.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void OnModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ILotusFileSystemEntity.Name))
            {
                if (_name != _model.Name)
                {
                    _name = _model.Name;
                    NotifyPropertyChanged(PropertyArgsName);
                    RaiseNameChanged();
                }
            }
            else if (e.PropertyName == nameof(ILotusFileSystemEntity.IsLoading))
            {
                NotifyPropertyChanged(PropertyArgsIsLoading);
            }
            else if (e.PropertyName == nameof(ILotusFileSystemEntity.IsLoaded))
            {
                NotifyPropertyChanged(PropertyArgsIsLoaded);
            }
            else if (e.PropertyName == nameof(ILotusFileSystemEntity.FullName))
            {
                NotifyPropertyChanged(PropertyArgsFullName);
            }
        }
        #endregion

        #region IDisposable methods
        /// <summary>
        /// Освобождение управляемых ресурсов и отписка от событий модели.
        /// </summary>
        /// <param name="disposing">Статус освобождения.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && _model is INotifyPropertyChanged notifyModel)
            {
                notifyModel.PropertyChanged -= OnModelPropertyChanged;
            }

            base.Dispose(disposing);
        }
        #endregion
    }
    /**@}*/
}
