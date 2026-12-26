using System;
using System.Collections;
using System.Collections.Generic;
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
        /// Статус элемента ViewModel, который не имеет дочерних элементов ViewModel.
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
        /// Получение количества выделенных элементов ViewModel, включая дочерние.
        /// </summary>
        /// <returns>Количество выделенных элементов ViewModel.</returns>
        int GetCountChecked();

        /// <summary>
        /// Проверка на поддержку элемента ViewModel.
        /// </summary>
        /// <param name="viewModel">Элемент ViewModel.</param>
        /// <returns>Статус поддержки.</returns>
        bool IsSupportViewModel(ILotusViewModelHierarchy viewModel);

        /// <summary>
        /// Проверка возможности принять дочерний элемент ViewModel.
        /// </summary>
        /// <param name="viewModel">Элемент ViewModel.</param>
        /// <returns>Статус возможности принятия дочернего элемента.</returns>
        bool CanAcceptChildViewModel(ILotusViewModelHierarchy viewModel);

        /// <summary>
        /// Выключение выбора всех элементов ViewModel, кроме исключаемого.
        /// </summary>
        /// <param name="exclude">Исключаемый элемент ViewModel.</param>
        void UnsetAllSelected(ILotusViewModelHierarchy? exclude);

        /// <summary>
        /// Выключение презентации всех элементов ViewModel, кроме исключаемого.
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
    /// Шаблон элемента ViewModel с поддержкой иерархии и интеграцией с <see cref="ILotusTreeNode"/>.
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
        /// Построение дерева элементов ViewModel по корневой модели.
        /// </summary>
        /// <param name="rootModel">Корневая модель.</param>
        /// <param name="owner">Коллекция-владелец.</param>
        /// <returns>Элемент ViewModel.</returns>
        public static ViewModelHierarchy<TModel> Build(TModel rootModel, ILotusCollectionViewModelHierarchy owner)
        {
            return Build(rootModel, null, owner);
        }

        /// <summary>
        /// Построение дерева элементов ViewModel.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <param name="parent">Родительский элемент ViewModel.</param>
        /// <param name="owner">Коллекция-владелец.</param>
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
        /// Построение отфильтрованного дерева элементов ViewModel.
        /// </summary>
        /// <param name="rootModel">Корневая модель.</param>
        /// <param name="filter">Предикат фильтрации.</param>
        /// <param name="owner">Коллекция-владелец.</param>
        /// <returns>Элемент ViewModel.</returns>
        public static ViewModelHierarchy<TModel> BuildFilter(TModel rootModel, Predicate<TModel?> filter, ILotusCollectionViewModelHierarchy owner)
        {
            return BuildFilter(rootModel, null, filter, owner);
        }

        /// <summary>
        /// Построение отфильтрованного дерева элементов ViewModel.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <param name="parent">Родительский элемент ViewModel.</param>
        /// <param name="filter">Предикат фильтрации.</param>
        /// <param name="owner">Коллекция-владелец.</param>
        /// <returns>Элемент ViewModel.</returns>
        public static ViewModelHierarchy<TModel> BuildFilter(TModel model, ILotusViewModelHierarchy? parent,
            Predicate<TModel?> filter, ILotusCollectionViewModelHierarchy owner)
        {
            var nodeRootView = (ViewModelHierarchy<TModel>)owner.CreateViewModelHierarchy(model, parent);
            nodeRootView.IParent = parent;
            nodeRootView.IOwner = owner;

            var isMatched = IsModelOrDescendantMatched(model, filter);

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
        /// Проверка соответствия модели или её потомков предикату.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <param name="filter">Предикат.</param>
        /// <returns>Статус соответствия.</returns>
        private static bool IsModelOrDescendantMatched(TModel model, Predicate<TModel?> filter)
        {
            if (model is ILotusCheckOne<TModel> typedCheck)
            {
                return typedCheck.CheckOne(filter);
            }

            if (model is ILotusCheckOne<ILotusTreeNode> treeCheck)
            {
                return treeCheck.CheckOne(node => node is TModel typedNode && filter(typedNode));
            }

            if (model is ILotusTreeNode treeNode)
            {
                if (filter(model)) return true;

                var found = treeNode.FindDescendants(node => node is TModel typedNode && filter(typedNode));
                return found != null;
            }

            return filter(model);
        }

        /// <summary>
        /// Заполнение дочерних элементов ViewModel согласно модели (поддерживает <see cref="ILotusTreeNode"/>,
        /// <see cref="ILotusViewModelBuilder"/>, <see cref="IList"/> и <see cref="IEnumerable"/>).
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <param name="parentNode">Родительский элемент ViewModel.</param>
        /// <param name="filter">Предикат фильтрации.</param>
        /// <param name="owner">Коллекция-владелец.</param>
        private static void PopulateChildren(TModel model, ILotusViewModelHierarchy parentNode,
            Predicate<TModel?>? filter, ILotusCollectionViewModelHierarchy owner)
        {
            // 1) Приоритет: модель реализует ILotusTreeNode (первичная модель дерева в Lotus.Core)
            if (model is ILotusTreeNode treeNode)
            {
                if (treeNode.IChildNodes != null)
                {
                    foreach (var child in treeNode.IChildNodes)
                    {
                        if (child is TModel nodeData)
                        {
                            if (filter != null)
                                BuildFilter(nodeData, parentNode, filter, owner);
                            else
                                Build(nodeData, parentNode, owner);
                        }
                    }
                }
                return;
            }

            // 2) Модель реализует ILotusViewModelBuilder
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
                return;
            }

            // 3) Модель является списком IList
            if (model is IList list)
            {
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
                return;
            }

            // 4) Модель является перечислением IEnumerable
            if (model is IEnumerable enumerable)
            {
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

        // Подписки на модель
        private INotifyCollectionChanged? _subscribedCollection;
        private bool _isSyncingStateFromModel;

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
        object? ILotusViewModel.Model => _model;

        /// <summary>
        /// Модель.
        /// </summary>
        public TModel Model => _model;

        /// <summary>
        /// Уровень вложенности элемента ViewModel.
        /// </summary>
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
        /// Статус элемента ViewModel, который не имеет дочерних элементов ViewModel.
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

                    if (!_isSyncingStateFromModel && _model is ILotusTreeNodeState nodeState)
                    {
                        nodeState.IsExpanded = value;
                    }

                    if (!_isExpanded && _count > 0)
                    {
                        UnsetSelectedDescendants();
                    }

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
                    if (value && !CanSelect())
                    {
                        return;
                    }

                    if (_owner != null && !_owner.OnNotifyUpdating(this, value, nameof(IsSelected)))
                    {
                        return;
                    }

                    _isSelected = value;

                    if (_model is ILotusModelSelected viewSelected)
                    {
                        viewSelected.SetModelSelected(this, value);
                    }

                    if (!_isSyncingStateFromModel && _model is ILotusTreeNodeState nodeState)
                    {
                        nodeState.IsSelected = value;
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

                    if (!_isEnabled && _isSelected)
                    {
                        IsSelected = false;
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

                    if (!_isSyncingStateFromModel && _model is ILotusTreeNodeState nodeState)
                    {
                        nodeState.IsChecked = value;
                    }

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
        /// Статус элемента, находящегося в режиме редактирования.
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
        /// Элемент пользовательского интерфейса, который непосредственно представляет данный элемент ViewModel.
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
        /// Генерация события изменения имени элемента ViewModel.
        /// </summary>
        protected virtual void RaiseNameChanged()
        {
        }

        /// <summary>
        /// Генерация события изменения статуса выбора элемента ViewModel.
        /// </summary>
        protected virtual void RaiseIsSelectedChanged()
        {
            _owner?.OnNotifyUpdated(this, IsSelected, nameof(IsSelected));
        }

        /// <summary>
        /// Генерация события изменения статуса доступности элемента ViewModel.
        /// </summary>
        protected virtual void RaiseIsEnabledChanged()
        {
            _owner?.OnNotifyUpdated(this, IsEnabled, nameof(IsEnabled));
        }

        /// <summary>
        /// Генерация события изменения статуса отметки элемента ViewModel.
        /// </summary>
        protected virtual void RaiseIsCheckedChanged()
        {
            _owner?.OnNotifyUpdated(this, IsChecked, nameof(IsChecked));
        }

        /// <summary>
        /// Генерация события изменения статуса отображения элемента ViewModel.
        /// </summary>
        protected virtual void RaiseIsPresentedChanged()
        {
            _owner?.OnNotifyUpdated(this, IsPresented, nameof(IsPresented));
        }

        /// <summary>
        /// Снятие выделения со всех дочерних и вложенных элементов при сворачивании узла.
        /// </summary>
        protected virtual void UnsetSelectedDescendants()
        {
            var stack = new Stack<ILotusViewModelHierarchy>();
            var visited = new HashSet<ILotusViewModelHierarchy> { this };

            for (var i = _count - 1; i >= 0; i--)
            {
                if (_arrayOfItems[i] != null && visited.Add(_arrayOfItems[i]!))
                {
                    stack.Push(_arrayOfItems[i]!);
                }
            }

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                if (current.IsSelected)
                {
                    current.IsSelected = false;
                }

                var children = current.IViewModels;
                for (var i = children.Count - 1; i >= 0; i--)
                {
                    if (children[i] is ILotusViewModelHierarchy child && visited.Add(child))
                    {
                        stack.Push(child);
                    }
                }
            }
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
            if (ownedObject is ViewModelHierarchy<TModel> viewModel)
            {
                if (viewModel.IParent != null && !ReferenceEquals(viewModel.IParent, this))
                {
                    viewModel.IParent.DetachOwnedObject(viewModel, add);
                }

                viewModel.IParent = this;
                viewModel.IOwner = _owner;
                viewModel.Level = _level + 1;

                if (add)
                {
                    Add(viewModel);
                }

                if (viewModel.IsSelected)
                {
                    _owner?.OnNotifyUpdated(viewModel, true, nameof(IsSelected));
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
            if (ownedObject is ViewModelHierarchy<TModel> viewModel)
            {
                viewModel.UnsetSelectedDescendants();
                if (viewModel.IsSelected)
                {
                    viewModel.IsSelected = false;
                }

                viewModel.IParent = null;
                if (remove)
                {
                    var index = IndexOf(viewModel);
                    if (index != -1)
                    {
                        RemoveAt(index);
                    }
                }
            }
        }

        /// <summary>
        /// Итеративное обновление связей для зависимых объектов.
        /// </summary>
        public virtual void UpdateOwnedObjects()
        {
            var stack = new Stack<ILotusViewModelHierarchy>();
            var visited = new HashSet<ILotusViewModelHierarchy> { this };
            stack.Push(this);

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                var children = current.IViewModels;
                for (var i = 0; i < children.Count; i++)
                {
                    if (children[i] is ILotusViewModelHierarchy child && visited.Add(child))
                    {
                        child.IParent = current;
                        child.IOwner = _owner;
                        child.Level = current.Level + 1;
                        stack.Push(child);
                    }
                }
            }
        }

        /// <summary>
        /// Обработка уведомления об обновлении статуса элемента ViewModel.
        /// </summary>
        /// <param name="ownedObject">Объект.</param>
        /// <param name="data">Данные.</param>
        /// <param name="dataName">Имя данных.</param>
        /// <returns>Статус обработки.</returns>
        public virtual bool OnNotifyUpdating(ILotusOwnedObject ownedObject, object? data, string dataName)
        {
            if (_owner != null)
            {
                return _owner.OnNotifyUpdating(ownedObject, data, dataName);
            }

            return true;
        }

        /// <summary>
        /// Обработка уведомления об обновлении статуса элемента ViewModel.
        /// </summary>
        /// <param name="ownedObject">Объект.</param>
        /// <param name="data">Данные.</param>
        /// <param name="dataName">Имя данных.</param>
        public virtual void OnNotifyUpdated(ILotusOwnedObject ownedObject, object? data, string dataName)
        {
            _owner?.OnNotifyUpdated(ownedObject, data, dataName);
        }
        #endregion

        #region ILotusViewModel methods
        /// <summary>
        /// Проверка возможности выбора элемента ViewModel.
        /// </summary>
        /// <returns>Статус возможности выбора.</returns>
        public virtual bool CanSelect()
        {
            if (!_isEnabled)
            {
                return false;
            }

            if (_model is ILotusModelSelected modelSelected)
            {
                return modelSelected.CanModelSelected(this);
            }

            return true;
        }

        /// <summary>
        /// Установка статуса выбора без уведомления владельца (для внутренней синхронизации коллекцией).
        /// </summary>
        /// <param name="selected">Статус выбора.</param>
        /// <param name="notifyModel">Уведомлять ли модель через <see cref="ILotusModelSelected"/>.</param>
        public virtual void SetSelectedSilent(bool selected, bool notifyModel = true)
        {
            if (_isSelected == selected)
            {
                return;
            }

            if (selected && !CanSelect())
            {
                return;
            }

            _isSelected = selected;

            if (notifyModel && _model is ILotusModelSelected viewSelected)
            {
                viewSelected.SetModelSelected(this, selected);
            }

            if (!_isSyncingStateFromModel && _model is ILotusTreeNodeState nodeState)
            {
                nodeState.IsSelected = selected;
            }

            NotifyPropertyChanged(PropertyArgsIsSelected);
        }

        /// <summary>
        /// Открытие контекстного меню элемента ViewModel.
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
        /// <returns>Элемент ViewModel.</returns>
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
        /// Итеративное раскрытие текущего элемента ViewModel и всех его потомков.
        /// </summary>
        public virtual void Expanded()
        {
            var stack = new Stack<ILotusViewModelHierarchy>();
            var visited = new HashSet<ILotusViewModelHierarchy> { this };
            stack.Push(this);

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                current.IsExpanded = true;

                var children = current.IViewModels;
                for (var i = children.Count - 1; i >= 0; i--)
                {
                    if (children[i] is ILotusViewModelHierarchy child && visited.Add(child))
                    {
                        stack.Push(child);
                    }
                }
            }
        }

        /// <summary>
        /// Итеративное сворачивание текущего элемента ViewModel и всех его потомков.
        /// </summary>
        public virtual void Collapsed()
        {
            var stack = new Stack<ILotusViewModelHierarchy>();
            var visited = new HashSet<ILotusViewModelHierarchy> { this };
            stack.Push(this);

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                current.IsExpanded = false;

                var children = current.IViewModels;
                for (var i = children.Count - 1; i >= 0; i--)
                {
                    if (children[i] is ILotusViewModelHierarchy child && visited.Add(child))
                    {
                        stack.Push(child);
                    }
                }
            }
        }

        /// <summary>
        /// Итеративный подсчёт количества отмеченных элементов ViewModel, включая дочерние.
        /// </summary>
        /// <returns>Количество отмеченных элементов ViewModel.</returns>
        public virtual int GetCountChecked()
        {
            var count = 0;
            var stack = new Stack<ILotusViewModelHierarchy>();
            var visited = new HashSet<ILotusViewModelHierarchy> { this };
            stack.Push(this);

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                if (current is ILotusViewModel viewModel && viewModel.IsChecked == true)
                {
                    count++;
                }

                var children = current.IViewModels;
                for (var i = children.Count - 1; i >= 0; i--)
                {
                    if (children[i] is ILotusViewModelHierarchy child && visited.Add(child))
                    {
                        stack.Push(child);
                    }
                }
            }

            return count;
        }

        /// <summary>
        /// Проверка поддержки элемента ViewModel.
        /// </summary>
        /// <param name="viewModel">Элемент ViewModel.</param>
        /// <returns>Статус поддержки.</returns>
        public virtual bool IsSupportViewModel(ILotusViewModelHierarchy viewModel) => false;

        /// <summary>
        /// Проверка возможности принятия дочернего элемента ViewModel.
        /// </summary>
        /// <param name="viewModel">Элемент ViewModel.</param>
        /// <returns>Статус возможности принятия дочернего элемента.</returns>
        public virtual bool CanAcceptChildViewModel(ILotusViewModelHierarchy viewModel) => false;

        /// <summary>
        /// Итеративное выключение выбора всех дочерних элементов ViewModel, кроме исключаемого.
        /// </summary>
        /// <param name="exclude">Исключаемый элемент ViewModel.</param>
        public virtual void UnsetAllSelected(ILotusViewModelHierarchy? exclude)
        {
            var stack = new Stack<ILotusViewModelHierarchy>();
            var visited = new HashSet<ILotusViewModelHierarchy> { this };

            for (var i = _count - 1; i >= 0; i--)
            {
                if (_arrayOfItems[i] != null && visited.Add(_arrayOfItems[i]!))
                {
                    stack.Push(_arrayOfItems[i]!);
                }
            }

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                if (!ReferenceEquals(current, exclude))
                {
                    current.IsSelected = false;
                }

                var children = current.IViewModels;
                for (var i = children.Count - 1; i >= 0; i--)
                {
                    if (children[i] is ILotusViewModelHierarchy child && visited.Add(child))
                    {
                        stack.Push(child);
                    }
                }
            }
        }

        /// <summary>
        /// Итеративное выключение презентации всех дочерних элементов ViewModel, кроме исключаемого.
        /// </summary>
        /// <param name="exclude">Исключаемый элемент ViewModel.</param>
        /// <param name="parameters">Параметры контекста исключения.</param>
        public virtual void UnsetAllPresent(ILotusViewModelHierarchy? exclude, CParameters? parameters = null)
        {
            var presentType = parameters?.GetValueOfType<Type>();
            var stack = new Stack<ILotusViewModelHierarchy>();
            var visited = new HashSet<ILotusViewModelHierarchy> { this };

            for (var i = _count - 1; i >= 0; i--)
            {
                if (_arrayOfItems[i] != null && visited.Add(_arrayOfItems[i]!))
                {
                    stack.Push(_arrayOfItems[i]!);
                }
            }

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                if (!ReferenceEquals(current, exclude))
                {
                    if (presentType == null || presentType.IsInstanceOfType(current) || (current.Model != null && presentType.IsInstanceOfType(current.Model)))
                    {
                        current.IsPresented = false;
                    }
                }

                var children = current.IViewModels;
                for (var i = children.Count - 1; i >= 0; i--)
                {
                    if (children[i] is ILotusViewModelHierarchy child && visited.Add(child))
                    {
                        stack.Push(child);
                    }
                }
            }
        }

        /// <summary>
        /// Итеративное посещение элементов ViewModel с указанным предикатом (если предикат вернул <c>false</c>, ветка ниже не обходится).
        /// </summary>
        /// <param name="match">Предикат обхода.</param>
        public virtual void Visit(Predicate<ILotusViewModelHierarchy> match)
        {
            ArgumentNullException.ThrowIfNull(match);

            var stack = new Stack<ILotusViewModelHierarchy>();
            var visited = new HashSet<ILotusViewModelHierarchy> { this };
            stack.Push(this);

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                if (!match(current))
                {
                    continue;
                }

                var children = current.IViewModels;
                for (var i = children.Count - 1; i >= 0; i--)
                {
                    if (children[i] is ILotusViewModelHierarchy child && visited.Add(child))
                    {
                        stack.Push(child);
                    }
                }
            }
        }

        /// <summary>
        /// Построение дочерней иерархии согласно модели (поддерживает <see cref="ILotusTreeNode"/>).
        /// </summary>
        public virtual void BuildFromModel()
        {
            for (var i = 0; i < _count; i++)
            {
                _arrayOfItems[i]?.Dispose();
            }
            Clear();

            if (_owner != null && _model != null)
            {
                PopulateChildren(_model, this, null, _owner);
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Установка модели и подписка на её изменения.
        /// </summary>
        public virtual void SetModel()
        {
            UnsetModel();

            if (_model == null) return;

            if (string.IsNullOrEmpty(_name))
            {
                _name = _model is ILotusNameable nameable
                    ? nameable.Name
                    : _model.ToString() ?? string.Empty;
            }

            // Синхронизация начального состояния отображения из ILotusTreeNodeState
            if (_model is ILotusTreeNodeState nodeState)
            {
                _isSyncingStateFromModel = true;
                try
                {
                    _isExpanded = nodeState.IsExpanded;
                    _isSelected = nodeState.IsSelected;
                    _isChecked = nodeState.IsChecked;
                }
                finally
                {
                    _isSyncingStateFromModel = false;
                }
            }

            if (_model is ILotusViewModelOwner viewItemOwner)
            {
                viewItemOwner.OwnerViewModel = this;
            }

            // Подписываемся на коллекцию дочерних узлов (если модель ILotusTreeNode) либо на саму модель
            INotifyCollectionChanged? targetCollection = null;
            if (_model is ILotusTreeNode treeNode && treeNode.IChildNodes is INotifyCollectionChanged childCollection)
            {
                targetCollection = childCollection;
            }
            else if (_model is INotifyCollectionChanged selfCollection)
            {
                targetCollection = selfCollection;
            }

            if (targetCollection != null)
            {
                _subscribedCollection = targetCollection;
                _subscribedCollection.CollectionChanged += OnCollectionChangedHandler;
            }
        }

        /// <summary>
        /// Очистка модели и отписка от её событий.
        /// </summary>
        public virtual void UnsetModel()
        {
            if (_subscribedCollection != null)
            {
                _subscribedCollection.CollectionChanged -= OnCollectionChangedHandler;
                _subscribedCollection = null;
            }

            if (_model is ILotusViewModelOwner viewItemOwner && ReferenceEquals(viewItemOwner.OwnerViewModel, this))
            {
                viewItemOwner.OwnerViewModel = null!;
            }
        }
        #endregion

        #region Event handler methods
        /// <summary>
        /// Изменение дочерней коллекции модели.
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
                                var viewModel = Search(item => ReferenceEquals(item?.Model, model));
                                if (viewModel != null)
                                {
                                    viewModel.UnsetSelectedDescendants();
                                    if (viewModel.IsSelected)
                                    {
                                        viewModel.IsSelected = false;
                                    }

                                    viewModel.Dispose();
                                    Remove(viewModel);
                                }
                            }
                        }
                    }
                    break;

                case NotifyCollectionChangedAction.Replace:
                    if (args.OldItems != null)
                    {
                        for (var i = 0; i < args.OldItems.Count; i++)
                        {
                            if (args.OldItems[i] is TModel oldModel)
                            {
                                var oldVm = Search(item => ReferenceEquals(item?.Model, oldModel));
                                if (oldVm != null)
                                {
                                    oldVm.UnsetSelectedDescendants();
                                    if (oldVm.IsSelected)
                                    {
                                        oldVm.IsSelected = false;
                                    }

                                    oldVm.Dispose();
                                    Remove(oldVm);
                                }
                            }
                        }
                    }
                    if (args.NewItems != null)
                    {
                        var startIndex = args.NewStartingIndex;
                        for (var i = 0; i < args.NewItems.Count; i++)
                        {
                            if (args.NewItems[i] is TModel newModel)
                            {
                                var viewModel = (ViewModelHierarchy<TModel>)CreateViewModelHierarchy(newModel, this);
                                viewModel.IOwner = _owner;
                                viewModel.IParent = this;
                                viewModel.Level = _level + 1;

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

                case NotifyCollectionChangedAction.Move:
                    if (args.OldStartingIndex >= 0 && args.NewStartingIndex >= 0)
                    {
                        Move(args.OldStartingIndex, args.NewStartingIndex);
                    }
                    break;

                case NotifyCollectionChangedAction.Reset:
                    for (var i = 0; i < _count; i++)
                    {
                        if (_arrayOfItems[i] != null)
                        {
                            _arrayOfItems[i]!.UnsetSelectedDescendants();
                            if (_arrayOfItems[i]!.IsSelected)
                            {
                                _arrayOfItems[i]!.IsSelected = false;
                            }

                            _arrayOfItems[i]!.Dispose();
                        }
                    }
                    Clear();
                    break;
            }
        }
        #endregion
    }
    /**@}*/
}
