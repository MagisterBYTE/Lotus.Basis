using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;

namespace Lotus.Core
{
    /** \addtogroup CoreViewModel
    *@{*/
    /// <summary>
    /// Интерфейс элемента ViewModel, поддерживающего иерархические отношения.
    /// </summary>
    public interface ILotusViewModelHierarchy : ILotusViewModel, ILotusOwnerObject
    {
        #region Properties
        /// <summary>
        /// Уровень вложенности элемента ViewModel.
        /// </summary>
        /// <remarks>
        /// Корневые элементы отображения имеют уровень 0.
        /// </remarks>
        int Level { get; set; }

        /// <summary>
        /// Статус корневого элемента ViewModel.
        /// </summary>
        bool IsRoot { get; }

        /// <summary>
        /// Статус элемента ViewModel который не имеет дочерних элементов ViewModel.
        /// </summary>
        bool IsLeaf { get; }

        /// <summary>
        /// Статус раскрытия элемента ViewModel.
        /// </summary>
        bool IsExpanded { get; set; }

        /// <summary>
        /// Список дочерних элементов ViewModel.
        /// </summary>
        IList IViewModels { get; }

        /// <summary>
        /// Количество дочерних элементов ViewModel.
        /// </summary>
        int CountViewModels { get; }

        /// <summary>
        /// Родительский элемент ViewModel.
        /// </summary>
        ILotusViewModelHierarchy? IParent { get; set; }
        #endregion

        #region Methods 
        /// <summary>
        /// Создание конкретной ViewModel для указанной модели.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <param name="parent">Родительский элемент ViewModel.</param>
        /// <returns>ViewModel.</returns>
        ILotusViewModelHierarchy CreateViewModelHierarchy(object model, ILotusViewModelHierarchy? parent);

        /// <summary>
        /// Раскрытие всего элемента ViewModel.
        /// </summary>
        void Expanded();

        /// <summary>
        /// Сворачивание всего элемента ViewModel.
        /// </summary>
        void Collapsed();

        /// <summary>
        /// Получение количество выделенных элементов ViewModel включая дочерние.
        /// </summary>
        /// <returns>Количество выделенных элементов ViewModel.</returns>
        int GetCountChecked();

        /// <summary>
        /// Проверка на поддержку элемента ViewModel.
        /// </summary>
        /// <param name="viewModel">Элемент ViewModel.</param>
        /// <returns>Статус поддрежки.</returns>
        bool IsSupportViewModel(ILotusViewModelHierarchy viewModel);

        /// <summary>
        /// Проверка возможности принять дочерний элемент ViewModel.
        /// </summary>
        /// <param name="viewModel">Элемент ViewModel.</param>
        /// <returns>Статус возможности принятия дочернего элемента.</returns>
        bool CanAcceptChildViewModel(ILotusViewModelHierarchy viewModel);

        /// <summary>
        /// Выключение выбора всех элементов ViewModel кроме исключаемого.
        /// </summary>
        /// <param name="exclude">Исключаемый элемент ViewModel.</param>
        void UnsetAllSelected(ILotusViewModelHierarchy? exclude);

        /// <summary>
        /// Выключение презентации всех элементов ViewModel кроме исключаемого.
        /// </summary>
        /// <param name="exclude">Исключаемый элемент ViewModel.</param>
        /// <param name="parameters">Параметры контекста исключения.</param>
        void UnsetAllPresent(ILotusViewModelHierarchy? exclude, CParameters? parameters = null);

        /// <summary>
        /// Посещение каждого элемента ViewModel с указанным предикатом.
        /// </summary>
        /// <param name="match">Предикат.</param>
        void Visit(Predicate<ILotusViewModelHierarchy> match);

        /// <summary>
        /// Построение дочерней иерархии согласно источнику данных.
        /// </summary>
        void BuildFromModel();
        #endregion
    }

    /// <summary>
    /// Шаблон элемента ViewModel с поддержкой иерархии.
    /// </summary>
    /// <typeparam name="TModel">Тип модели.</typeparam>
    public class ViewModelHierarchy<TModel> : ListArray<ViewModelHierarchy<TModel>>, ILotusViewModelHierarchy, IDisposable
        where TModel : class
    {
        #region Static fields
        //
        // Константы для информирования об изменении свойств
        //
        protected static readonly PropertyChangedEventArgs PropertyArgsName = new(nameof(Name));
        protected static readonly PropertyChangedEventArgs PropertyArgsDataContext = new(nameof(Model));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsExpanded = new(nameof(IsExpanded));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsSelected = new(nameof(IsSelected));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsEnabled = new(nameof(IsEnabled));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsChecked = new(nameof(IsChecked));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsPresented = new(nameof(IsPresented));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsEditMode = new(nameof(IsEditMode));
        #endregion

        #region Static methods
        /// <summary>
        /// Рекурсивное создание элементов ViewModel.
        /// </summary>
        /// <param name="rootModel">Корневая модель.</param>
        /// <param name="owner">Коллекция владелец.</param>
        /// <returns>Элемент ViewModel.</returns>
        public static ViewModelHierarchy<TModel> Build(TModel rootModel, ILotusCollectionViewModelHierarchy owner)
        {
            return Build(rootModel, null, owner);
        }

        /// <summary>
        /// Рекурсивное создание элементов ViewModel.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <param name="parent">Родительский элемент ViewModel.</param>
        /// <param name="owner">Коллекция владелец.</param>
        /// <returns>Элемент ViewModel.</returns>
        public static ViewModelHierarchy<TModel> Build(TModel model, ILotusViewModelHierarchy? parent, ILotusCollectionViewModelHierarchy owner)
        {
            var nodeRootView = (ViewModelHierarchy<TModel>)owner.CreateViewModelHierarchy(model, parent);
            nodeRootView.IParent = parent;
            nodeRootView.IOwner = owner;

            if (model is ILotusViewModelOwner viewItemOwner)
            {
                viewItemOwner.OwnerViewModel = nodeRootView;
            }

            if (parent != null)
            {
                nodeRootView.Level = parent.Level + 1;
                parent.IViewModels.Add(nodeRootView);
            }

            PopulateChildren(model, nodeRootView, null, owner);
            return nodeRootView;
        }

        /// <summary>
        /// Рекурсивное создание элементов ViewModel.
        /// </summary>
        /// <param name="rootModel">Корневая модель.</param>
        /// <param name="filter">Предикат фильтрации.</param>
        /// <param name="owner">Коллекция владелец.</param>
        /// <returns>Элемент ViewModel.</returns>
        public static ViewModelHierarchy<TModel> BuildFilter(TModel rootModel, Predicate<TModel?> filter, ILotusCollectionViewModelHierarchy owner)
        {
            return BuildFilter(rootModel, null, filter, owner);
        }

        /// <summary>
        /// Рекурсивное создание элементов ViewModel.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <param name="parent">Родительский элемент ViewModel.</param>
        /// <param name="filter">Предикат фильтрации.</param>
        /// <param name="owner">Коллекция владелец.</param>
        /// <returns>Элемент ViewModel.</returns>
        public static ViewModelHierarchy<TModel> BuildFilter(TModel model, ILotusViewModelHierarchy? parent,
            Predicate<TModel?> filter, ILotusCollectionViewModelHierarchy owner)
        {
            var nodeRootView = (ViewModelHierarchy<TModel>)owner.CreateViewModelHierarchy(model, parent);
            nodeRootView.IParent = parent;
            nodeRootView.IOwner = owner;

            var isMatched = model is ILotusCheckOne<TModel> check
                ? check.CheckOne(filter)
                : filter(model);

            if (isMatched)
            {
                if (model is ILotusViewModelOwner viewItemOwner)
                {
                    viewItemOwner.OwnerViewModel = nodeRootView;
                }

                if (parent != null)
                {
                    nodeRootView.Level = parent.Level + 1;
                    parent.IViewModels.Add(nodeRootView);
                }

                PopulateChildren(model, nodeRootView, filter, owner);
            }

            return nodeRootView;
        }

        /// <summary>
        /// Заполнение дочерних элементов ViewModel согласно модели.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <param name="parentNode">Родительский элемент ViewModel.</param>
        /// <param name="filter">Предикат фильтрации.</param>
        /// <param name="owner">Коллекция владелец.</param>
        private static void PopulateChildren(TModel model, ILotusViewModelHierarchy parentNode,
            Predicate<TModel?>? filter, ILotusCollectionViewModelHierarchy owner)
        {
            // 1) Проверяем в порядке приоритета
            // Если есть поддержка интерфеса для построения используем его
            if (model is ILotusViewModelBuilder viewBuilder)
            {
                var countChild = viewBuilder.GetCountChildrenNode();
                for (var i = 0; i < countChild; i++)
                {
                    if (viewBuilder.GetChildrenNode(i) is TModel nodeData)
                    {
                        if (filter != null)
                            BuildFilter(nodeData, parentNode, filter, owner);
                        else
                            Build(nodeData, parentNode, owner);
                    }
                }
            }
            else if (model is IList list)
            {
                // 2) Проверяем на обобщенный список
                for (var i = 0; i < list.Count; i++)
                {
                    if (list[i] is TModel nodeData)
                    {
                        if (filter != null)
                            BuildFilter(nodeData, parentNode, filter, owner);
                        else
                            Build(nodeData, parentNode, owner);
                    }
                }
            }
            else if (model is IEnumerable enumerable)
            {
                // 3) Проверяем на обобщенное перечисление
                foreach (var item in enumerable)
                {
                    if (item is TModel nodeData)
                    {
                        if (filter != null)
                            BuildFilter(nodeData, parentNode, filter, owner);
                        else
                            Build(nodeData, parentNode, owner);
                    }
                }
            }
        }
        #endregion

        #region Fields
        // Основные параметры
        protected internal string _name = string.Empty;
        protected internal ILotusCollectionViewModelHierarchy? _owner;
        protected internal ILotusViewModelHierarchy? _parent;
        protected internal TModel _model;
        protected internal int _level;
        protected internal bool _isExpanded;
        protected internal bool _isEnabled = true;
        protected internal bool _isSelected;
        protected internal bool? _isChecked = false;
        protected internal bool _isPresented;
        protected internal bool _isEditMode;

        // Элементы интерфейса
        protected internal CUIContextMenu? _contextMenuUI;
        protected internal object? _elementUI;

        // Группирование
        protected internal bool _isGroupProperty;
        protected internal string? _groupPropertyName;
        #endregion

        #region Properties
        /// <summary>
        /// Наименование элемента ViewModel.
        /// </summary>
        public virtual string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    NotifyPropertyChanged(PropertyArgsName);
                    RaiseNameChanged();
                }
            }
        }

        /// <summary>
        /// Владелец объекта.
        /// </summary>
        public ILotusOwnerObject? IOwner
        {
            get => _owner;
            set => _owner = value as ILotusCollectionViewModelHierarchy;
        }

        /// <summary>
        /// Модель.
        /// </summary>
        /// <remarks>
        /// Ссылка на данные которые связаны с данным элементом ViewModel.
        /// </remarks>
        object? ILotusViewModel.Model => _model;

        /// <summary>
        /// Модель.
        /// </summary>
        /// <remarks>
        /// Ссылка на данные которые связаны с данным элементом ViewModel.
        /// </remarks>
        public TModel Model => _model;

        /// <summary>
        /// Уровень вложенности элемента ViewModel.
        /// </summary>
        /// <remarks>
        /// Корневые элементы отображения имеют уровень 0.
        /// </remarks>
        public int Level
        {
            get => _level;
            set => _level = value;
        }

        /// <summary>
        /// Статус корневого элемента ViewModel.
        /// </summary>
        public bool IsRoot => _parent == null;

        /// <summary>
        /// Статус элемента ViewModel который не имеет дочерних элементов ViewModel.
        /// </summary>
        public bool IsLeaf => Count == 0;

        /// <summary>
        /// Статус раскрытия элемента ViewModel.
        /// </summary>
        public virtual bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                if (_isExpanded != value)
                {
                    if (_model is ILotusModelExpanded viewExpanded)
                    {
                        viewExpanded.SetModelExpanded(this, value);
                    }

                    _isExpanded = value;
                    NotifyPropertyChanged(PropertyArgsIsExpanded);
                }
            }
        }

        /// <summary>
        /// Выбор элемента ViewModel.
        /// </summary>
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    if (_model is ILotusModelSelected viewSelected)
                    {
                        if (!viewSelected.CanModelSelected(this))
                        {
                            return;
                        }

                        _isSelected = value;
                        viewSelected.SetModelSelected(this, value);
                    }
                    else
                    {
                        _isSelected = value;
                    }

                    NotifyPropertyChanged(PropertyArgsIsSelected);
                    RaiseIsSelectedChanged();
                }
            }
        }

        /// <summary>
        /// Доступность элемента ViewModel.
        /// </summary>
        public bool IsEnabled
        {
            get => _isEnabled;
            set
            {
                if (_isEnabled != value)
                {
                    _isEnabled = value;
                    if (_model is ILotusModelEnabled viewEnabled)
                    {
                        viewEnabled.SetModelEnabled(this, value);
                    }

                    NotifyPropertyChanged(PropertyArgsIsEnabled);
                    RaiseIsEnabledChanged();
                }
            }
        }

        /// <summary>
        /// Состояние отметки элемента ViewModel.
        /// </summary>
        public bool? IsChecked
        {
            get => _isChecked;
            set
            {
                if (_isChecked != value)
                {
                    _isChecked = value;
                    NotifyPropertyChanged(PropertyArgsIsChecked);
                    RaiseIsCheckedChanged();

                    if (_isChecked.HasValue)
                    {
                        for (var i = 0; i < _count; i++)
                        {
                            if (_arrayOfItems[i] != null)
                            {
                                _arrayOfItems[i]!.IsChecked = value;
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Отображение элемента ViewModel в отдельном контексте.
        /// </summary>
        public bool IsPresented
        {
            get => _isPresented;
            set
            {
                if (_isPresented != value)
                {
                    _isPresented = value;
                    if (_model is ILotusModelPresented viewPresented)
                    {
                        viewPresented.SetModelPresented(this, value);
                    }

                    NotifyPropertyChanged(PropertyArgsIsPresented);
                    RaiseIsPresentedChanged();
                }
            }
        }

        /// <summary>
        /// Статус элемента находящегося в режиме редактирования.
        /// </summary>
        public bool IsEditMode
        {
            get => _isEditMode;
            set
            {
                if (_isEditMode != value)
                {
                    _isEditMode = value;
                    NotifyPropertyChanged(PropertyArgsIsEditMode);
                }
            }
        }

        /// <summary>
        /// Список дочерних элементов ViewModel.
        /// </summary>
        public IList IViewModels => this;

        /// <summary>
        /// Количество дочерних элементов ViewModel.
        /// </summary>
        public int CountViewModels => _count;

        /// <summary>
        /// Родительский элемент ViewModel.
        /// </summary>
        public ILotusViewModelHierarchy? IParent
        {
            get => _parent;
            set => _parent = value;
        }

        /// <summary>
        /// Элемент пользовательского интерфейса который непосредственно представляет данный элемент ViewModel.
        /// </summary>
        public object? UIElement
        {
            get => _elementUI;
            set => _elementUI = value;
        }

        /// <summary>
        /// Контекстное меню.
        /// </summary>
        public CUIContextMenu? UIContextMenu
        {
            get => _contextMenuUI;
            set => _contextMenuUI = value;
        }

        /// <summary>
        /// Возможность перемещать элемент ViewModel в элементе пользовательского интерфейса.
        /// </summary>
        public virtual bool UIDraggableStatus => false;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <param name="parentItem">Родительский узел.</param>
        /// <param name="name">Наименование элемента ViewModel.</param>
        public ViewModelHierarchy(TModel model, ILotusViewModelHierarchy? parentItem, string name = "")
        {
            _parent = parentItem;
            _model = model;
            _name = name;
            SetModel();
        }
        #endregion

        #region System methods
        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Имя элемента ViewModel.</returns>
        public override string ToString() => _name;
        #endregion

        #region IDisposable methods
        /// <summary>
        /// Освобождение управляемых ресурсов.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Освобождение управляемых ресурсов.
        /// </summary>
        /// <param name="disposing">Статус освобождения.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                UnsetModel();
                for (var i = 0; i < _count; i++)
                {
                    _arrayOfItems[i]?.Dispose();
                }
            }
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Изменение имени элемента ViewModel.
        /// Метод автоматически вызывается после установки соответствующего свойства.
        /// </summary>
        protected virtual void RaiseNameChanged()
        {
        }

        /// <summary>
        /// Изменение выбора элемента ViewModel.
        /// Метод автоматически вызывается после установки соответствующего свойства.
        /// </summary>
        protected virtual void RaiseIsSelectedChanged()
        {
            _owner?.OnNotifyUpdated(this, IsSelected, nameof(IsSelected));
        }

        /// <summary>
        /// Изменение доступности элемента ViewModel.
        /// Метод автоматически вызывается после установки соответствующего свойства.
        /// </summary>
        protected virtual void RaiseIsEnabledChanged()
        {
            _owner?.OnNotifyUpdated(this, IsEnabled, nameof(IsEnabled));
        }

        /// <summary>
        /// Изменение выбора элемента ViewModel.
        /// Метод автоматически вызывается после установки соответствующего свойства.
        /// </summary>
        protected virtual void RaiseIsCheckedChanged()
        {
            _owner?.OnNotifyUpdated(this, IsChecked, nameof(IsChecked));
        }

        /// <summary>
        /// Изменение статуса отображения элемента.
        /// Метод автоматически вызывается после установки соответствующего свойства.
        /// </summary>
        protected virtual void RaiseIsPresentedChanged()
        {
            _owner?.OnNotifyUpdated(this, IsPresented, nameof(IsPresented));
        }
        #endregion

        #region ILotusOwnerObject methods
        /// <summary>
        /// Присоединение указанного зависимого объекта.
        /// </summary>
        /// <param name="ownedObject">Объект.</param>
        /// <param name="add">Статус добавления в коллекцию.</param>
        public virtual void AttachOwnedObject(ILotusOwnedObject ownedObject, bool add)
        {
            // Присоединять можем только объекты
            if (ownedObject is ViewModelHierarchy<TModel> viewModel)
            {
                // Если родитель есть и он не равен текущему
                if (viewModel.IParent != null && !ReferenceEquals(viewModel.IParent, this))
                {
                    // Отсоединяем
                    viewModel.IParent.DetachOwnedObject(viewModel, add);
                }

                viewModel.IParent = this;
                viewModel.IOwner = _owner;
                viewModel.Level = _level + 1;

                if (add)
                {
                    Add(viewModel);
                }
            }
        }

        /// <summary>
        /// Отсоединение указанного зависимого объекта.
        /// </summary>
        /// <param name="ownedObject">Объект.</param>
        /// <param name="remove">Статус удаления из коллекции.</param>
        public virtual void DetachOwnedObject(ILotusOwnedObject ownedObject, bool remove)
        {
            // Отсоединять можем только объекты
            if (ownedObject is ViewModelHierarchy<TModel> viewModel)
            {
                viewModel.IParent = null;
                if (remove)
                {
                    // Ищем его
                    var index = IndexOf(viewModel);
                    if (index != -1)
                    {
                        // Удаляем
                        RemoveAt(index);
                    }
                }
            }
        }

        /// <summary>
        /// Обновление связей для зависимых объектов.
        /// </summary>
        public virtual void UpdateOwnedObjects()
        {
            for (var i = 0; i < _count; i++)
            {
                var child = _arrayOfItems[i];
                if (child != null)
                {
                    child.IParent = this;
                    child.IOwner = _owner;
                    child.Level = _level + 1;
                    child.UpdateOwnedObjects();
                }
            }
        }

        /// <summary>
        /// Информирование данного объекта о начале изменения данных указанного зависимого объекта.
        /// </summary>
        /// <param name="ownedObject">Зависимый объект.</param>
        /// <param name="data">Объект, данные которого будут меняться.</param>
        /// <param name="dataName">Имя данных.</param>
        /// <returns>Статус разрешения/согласования изменения данных.</returns>
        public virtual bool OnNotifyUpdating(ILotusOwnedObject ownedObject, object? data, string dataName) => true;

        /// <summary>
        /// Информирование данного объекта об окончании изменении данных указанного объекта.
        /// </summary>
        /// <param name="ownedObject">Зависимый объект.</param>
        /// <param name="data">Объект, данные которого изменились.</param>
        /// <param name="dataName">Имя данных.</param>
        public virtual void OnNotifyUpdated(ILotusOwnedObject ownedObject, object? data, string dataName)
        {
            _owner?.OnNotifyUpdated(this, ownedObject, dataName);
        }
        #endregion

        #region ILotusViewModel methods
        /// <summary>
        /// Открытие контекстного меню.
        /// </summary>
        /// <param name="contextMenu">Контекстное меню.</param>
        public virtual void OpenContextMenu(object? contextMenu)
        {
        }
        #endregion

        #region ILotusViewModelHierarchy methods
        /// <summary>
        /// Создание конкретной ViewModel для указанной модели.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <param name="parent">Родительский элемент ViewModel.</param>
        /// <returns>ViewModel.</returns>
        public virtual ILotusViewModelHierarchy CreateViewModelHierarchy(object model, ILotusViewModelHierarchy? parent)
        {
            if (_owner != null)
            {
                return _owner.CreateViewModelHierarchy(model, parent);
            }

            if (model is TModel typedModel)
            {
                return new ViewModelHierarchy<TModel>(typedModel, parent);
            }

            throw new NotImplementedException("CreateViewModelHierarchy must be implemented.");
        }

        /// <summary>
        /// Раскрытие всего элемента ViewModel.
        /// </summary>
        public virtual void Expanded()
        {
            IsExpanded = true;
            for (var i = 0; i < _count; i++)
            {
                _arrayOfItems[i]?.Expanded();
            }
        }

        /// <summary>
        /// Сворачивание всего элемента ViewModel.
        /// </summary>
        public virtual void Collapsed()
        {
            IsExpanded = false;
            for (var i = 0; i < _count; i++)
            {
                _arrayOfItems[i]?.Collapsed();
            }
        }

        /// <summary>
        /// Получение количество выделенных элементов ViewModel включая дочерние.
        /// </summary>
        /// <returns>Количество выделенных элементов ViewModel.</returns>
        public virtual int GetCountChecked()
        {
            var count = IsChecked == true ? 1 : 0;
            for (var i = 0; i < _count; i++)
            {
                if (_arrayOfItems[i] != null)
                {
                    count += _arrayOfItems[i]!.GetCountChecked();
                }
            }

            return count;
        }

        /// <summary>
        /// Проверка на поддержку элемента ViewModel.
        /// </summary>
        /// <param name="viewModel">Элемент ViewModel.</param>
        /// <returns>Статус поддрежки.</returns>
        public virtual bool IsSupportViewModel(ILotusViewModelHierarchy viewModel) => false;

        /// <summary>
        /// Проверка возможности принять дочерний элемент ViewModel.
        /// </summary>
        /// <param name="viewModel">Элемент ViewModel.</param>
        /// <returns>Статус возможности принятия дочернего элемента.</returns>
        public virtual bool CanAcceptChildViewModel(ILotusViewModelHierarchy viewModel) => false;

        /// <summary>
        /// Выключение выбора всех элементов ViewModel кроме исключаемого.
        /// </summary>
        /// <param name="exclude">Исключаемый элемент ViewModel.</param>
        public virtual void UnsetAllSelected(ILotusViewModelHierarchy? exclude)
        {
            for (var i = 0; i < _count; i++)
            {
                var child = _arrayOfItems[i];
                if (child == null) continue;

                if (!ReferenceEquals(child, exclude))
                {
                    child.IsSelected = false;
                }

                child.UnsetAllSelected(exclude);
            }
        }

        /// <summary>
        /// Выключение презентации всех элементов ViewModel кроме исключаемого.
        /// </summary>
        /// <param name="exclude">Исключаемый элемент ViewModel.</param>
        /// <param name="parameters">Параметры контекста исключения.</param>
        public virtual void UnsetAllPresent(ILotusViewModelHierarchy? exclude, CParameters? parameters = null)
        {
            var presentType = parameters?.GetValueOfType<Type>();

            for (var i = 0; i < _count; i++)
            {
                var child = _arrayOfItems[i];
                if (child == null) continue;

                if (!ReferenceEquals(child, exclude))
                {
                    if (presentType == null || presentType.IsInstanceOfType(child) || (child.Model != null && presentType.IsInstanceOfType(child.Model)))
                    {
                        child.IsPresented = false;
                    }
                }

                child.UnsetAllPresent(exclude, parameters);
            }
        }

        /// <summary>
        /// Посещение каждого элемента ViewModel с указанным предикатом.
        /// </summary>
        /// <param name="match">Предикат.</param>
        public virtual void Visit(Predicate<ILotusViewModelHierarchy> match)
        {
            if (match(this))
            {
                for (var i = 0; i < _count; ++i)
                {
                    _arrayOfItems[i]?.Visit(match);
                }
            }
        }

        /// <summary>
        /// Построение дочерней иерархии согласно модели.
        /// </summary>
        public virtual void BuildFromModel()
        {
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Установка модели.
        /// </summary>
        public virtual void SetModel()
        {
            if (string.IsNullOrEmpty(_name) && _model != null)
            {
                _name = _model is ILotusNameable nameable
                    ? nameable.Name
                    : _model.ToString() ?? string.Empty;
            }

            if (_model is ILotusViewModelOwner viewItemOwner)
            {
                viewItemOwner.OwnerViewModel = this;
            }

            if (_model is INotifyCollectionChanged collectionChanged)
            {
                collectionChanged.CollectionChanged -= OnCollectionChangedHandler;
                collectionChanged.CollectionChanged += OnCollectionChangedHandler;
            }
        }

        /// <summary>
        /// Очистка модели.
        /// </summary>
        public virtual void UnsetModel()
        {
            if (_model is INotifyCollectionChanged collectionChanged)
            {
                collectionChanged.CollectionChanged -= OnCollectionChangedHandler;
            }

            if (_model is ILotusViewModelOwner viewItemOwner && ReferenceEquals(viewItemOwner.OwnerViewModel, this))
            {
                viewItemOwner.OwnerViewModel = null!;
            }
        }
        #endregion

        #region Event handler methods
        /// <summary>
        /// Изменение коллекции.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="args">Аргументы события.</param>
        private void OnCollectionChangedHandler(object? sender, NotifyCollectionChangedEventArgs args)
        {
            switch (args.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    if (args.NewItems != null)
                    {
                        var startIndex = args.NewStartingIndex;
                        for (var i = 0; i < args.NewItems.Count; i++)
                        {
                            if (args.NewItems[i] is not TModel model)
                            {
                                continue;
                            }

                            // Проверяем на дубликаты
                            var isDuplicate = false;
                            for (var j = 0; j < Count; j++)
                            {
                                if (ReferenceEquals(_arrayOfItems[j]?.Model, model))
                                {
                                    isDuplicate = true;
                                    break;
                                }
                            }

                            if (!isDuplicate)
                            {
                                var viewModel = (ViewModelHierarchy<TModel>)CreateViewModelHierarchy(model, this);
                                viewModel.IOwner = _owner;
                                viewModel.IParent = this;
                                viewModel.Level = _level + 1;

                                if (model is ILotusViewModelOwner viewItemOwner)
                                {
                                    viewItemOwner.OwnerViewModel = viewModel;
                                }

                                if (startIndex >= 0 && startIndex + i <= Count)
                                {
                                    Insert(startIndex + i, viewModel);
                                }
                                else
                                {
                                    Add(viewModel);
                                }
                            }
                        }
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    if (args.OldItems != null)
                    {
                        for (var i = 0; i < args.OldItems.Count; i++)
                        {
                            if (args.OldItems[i] is TModel model)
                            {
                                // Находим элемент с данным контекстом
                                var viewModel = Search(item => ReferenceEquals(item?.Model, model));
                                if (viewModel != null)
                                {
                                    viewModel.Dispose();
                                    Remove(viewModel);
                                }
                            }
                        }
                    }
                    break;

                case NotifyCollectionChangedAction.Move:
                    if (args.OldStartingIndex >= 0 && args.NewStartingIndex >= 0)
                    {
                        Move(args.OldStartingIndex, args.NewStartingIndex);
                    }
                    break;

                case NotifyCollectionChangedAction.Reset:
                    for (var i = 0; i < _count; i++)
                    {
                        _arrayOfItems[i]?.Dispose();
                    }
                    Clear();
                    break;
            }
        }
        #endregion
    }
    /**@}*/
}
