using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Lotus.Core
{
    /** \addtogroup CoreViewModel
    *@{*/
    /// <summary>
    /// Интерфейс для определения коллекции элементов ViewModel для иерархических данных.
    /// </summary>
    public interface ILotusCollectionViewModelHierarchy : ILotusCollectionViewModel
    {
        /// <summary>
        /// Создание конкретной ViewModel для указанной модели.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <param name="parent">Родительский элемент ViewModel.</param>
        /// <returns>ViewModel.</returns>
        ILotusViewModelHierarchy CreateViewModelHierarchy(object model, ILotusViewModelHierarchy? parent);

        /// <summary>
        /// Посещение каждого элемента ViewModel с указанным предикатом.
        /// </summary>
        /// <param name="match">Предикат.</param>
        void Visit(Predicate<ILotusViewModelHierarchy> match);

        /// <summary>
        /// Проверка возможности перемещения или копирования группы элементов ViewModel.
        /// </summary>
        /// <param name="sources">Список перемещаемых элементов.</param>
        /// <param name="target">Целевой элемент-ориентир.</param>
        /// <param name="position">Положение вставки относительно <paramref name="target"/>.</param>
        /// <param name="isCopy">Флаг копирования вместо перемещения.</param>
        /// <param name="allowPartial">Политика частичного переноса (<c>false</c> — строгий режим, <c>true</c> — разрешить частичный перенос валидных узлов).</param>
        /// <returns><c>true</c>, если операция допустима согласно политике <paramref name="allowPartial"/>.</returns>
        bool CanMoveNodes(
            IReadOnlyList<ILotusViewModelHierarchy> sources,
            ILotusViewModelHierarchy? target,
            TTreeViewNodeDropPosition? position,
            bool isCopy = false,
            bool allowPartial = false);

        /// <summary>
        /// Перемещение или копирование одного элемента ViewModel.
        /// </summary>
        /// <param name="source">Источник.</param>
        /// <param name="target">Целевой элемент.</param>
        /// <param name="position">Положение.</param>
        /// <param name="isCopy">Флаг копирования.</param>
        /// <returns>Статус перемещения.</returns>
        bool MoveNode(
            ILotusViewModelHierarchy source,
            ILotusViewModelHierarchy? target,
            TTreeViewNodeDropPosition? position,
            bool isCopy = false);

        /// <summary>
        /// Перемещение или копирование группы элементов ViewModel.
        /// </summary>
        /// <param name="sources">Список перемещаемых элементов.</param>
        /// <param name="target">Целевой элемент-ориентир.</param>
        /// <param name="position">Положение вставки относительно <paramref name="target"/>.</param>
        /// <param name="isCopy">Флаг копирования вместо перемещения.</param>
        /// <param name="allowPartial">Политика частичного переноса (<c>false</c> — строгий атомарный режим, <c>true</c> — перенос только валидных узлов).</param>
        /// <returns>Количество успешно перемещённых или скопированных верхнеуровневых узлов.</returns>
        int MoveNodes(
            IReadOnlyList<ILotusViewModelHierarchy> sources,
            ILotusViewModelHierarchy? target,
            TTreeViewNodeDropPosition? position,
            bool isCopy = false,
            bool allowPartial = false);
    }

    /// <summary>
    /// Шаблон коллекции для элементов ViewModel, поддерживающий иерархические данные.
    /// </summary>
    /// <remarks>
    /// Данная коллекция позволяет управлять видимостью данных, обеспечивает их сортировку, группировку, фильтрацию, 
    /// позволяет выбирать данные (включая множественное выделение с учётом раскрытых узлов) и производить над ними групповые операции.
    /// Поддерживает синхронизацию с <see cref="ILotusTreeNode"/>.
    /// </remarks>
    /// <typeparam name="TViewModelHierarchy">Тип элемента ViewModel.</typeparam>
    /// <typeparam name="TModel">Тип модели.</typeparam>
    public class CollectionViewModelHierarchy<TViewModelHierarchy, TModel> : CollectionViewModel<TViewModelHierarchy, TModel>,
        ILotusCollectionViewModelHierarchy,
        ILotusMementoOriginator<TreeNodeSnapshotHierarchy<TModel>>
        where TViewModelHierarchy : class, ILotusViewModelHierarchy
        where TModel : class
    {
        #region Const
        public const string StateHierarchyStructure = nameof(StateHierarchyStructure);
        #endregion

        #region Static methods
        /// <summary>
        /// Рекурсивное создание элементов ViewModel.
        /// </summary>
        /// <param name="rootModel">Корневая модель.</param>
        /// <param name="owner">Коллекция владелец.</param>
        /// <returns>Элемент ViewModel.</returns>
        public static TViewModelHierarchy Build(TModel rootModel, ILotusCollectionViewModelHierarchy owner)
        {
            return (TViewModelHierarchy)(ILotusViewModelHierarchy)ViewModelHierarchy<TModel>.Build(rootModel, owner);
        }

        /// <summary>
        /// Рекурсивное создание элементов ViewModel.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <param name="parent">Родительский элемент ViewModel.</param>
        /// <param name="owner">Коллекция владелец.</param>
        /// <returns>Элемент ViewModel.</returns>
        public static TViewModelHierarchy Build(TModel model, ILotusViewModelHierarchy? parent, ILotusCollectionViewModelHierarchy owner)
        {
            return (TViewModelHierarchy)(ILotusViewModelHierarchy)ViewModelHierarchy<TModel>.Build(model, parent, owner);
        }

        /// <summary>
        /// Рекурсивное создание дочерних элементов ViewModel для родительского узла.
        /// </summary>
        /// <param name="parent">Родительский элемент ViewModel.</param>
        /// <param name="owner">Коллекция владелец.</param>
        public static void BuildFromParent(ILotusViewModelHierarchy? parent, ILotusCollectionViewModelHierarchy owner)
        {
            if (parent?.Model is not TModel data)
            {
                return;
            }

            if (data is ILotusTreeNode treeNode)
            {
                if (treeNode.IChildNodes != null)
                {
                    foreach (var child in treeNode.IChildNodes)
                    {
                        if (child is TModel nodeData)
                        {
                            Build(nodeData, parent, owner);
                        }
                    }
                }
                return;
            }

            if (data is ILotusViewModelBuilder viewBuilder)
            {
                var countChild = viewBuilder.GetCountChildrenNode();
                for (var i = 0; i < countChild; i++)
                {
                    if (viewBuilder.GetChildrenNode(i) is TModel nodeData)
                    {
                        Build(nodeData, parent, owner);
                    }
                }
                return;
            }

            if (data is IList list)
            {
                for (var i = 0; i < list.Count; i++)
                {
                    if (list[i] is TModel nodeData)
                    {
                        Build(nodeData, parent, owner);
                    }
                }
                return;
            }

            if (data is IEnumerable enumerable)
            {
                foreach (var item in enumerable)
                {
                    if (item is TModel nodeData)
                    {
                        Build(nodeData, parent, owner);
                    }
                }
            }
        }

        /// <summary>
        /// Рекурсивное создание отфильтрованных элементов ViewModel.
        /// </summary>
        /// <param name="rootModel">Корневая модель.</param>
        /// <param name="filter">Предикат фильтрации.</param>
        /// <param name="owner">Коллекция владелец.</param>
        /// <returns>Элемент ViewModel.</returns>
        public static TViewModelHierarchy BuildFilter(TModel rootModel, Predicate<TModel?> filter, ILotusCollectionViewModelHierarchy owner)
        {
            return (TViewModelHierarchy)(ILotusViewModelHierarchy)ViewModelHierarchy<TModel>.BuildFilter(rootModel, filter, owner);
        }

        /// <summary>
        /// Рекурсивное создание отфильтрованных элементов ViewModel.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <param name="parent">Родительский элемент ViewModel.</param>
        /// <param name="filter">Предикат фильтрации.</param>
        /// <param name="owner">Коллекция владелец.</param>
        /// <returns>Элемент ViewModel.</returns>
        public static TViewModelHierarchy BuildFilter(TModel model, ILotusViewModelHierarchy? parent,
            Predicate<TModel?> filter, ILotusCollectionViewModelHierarchy owner)
        {
            return (TViewModelHierarchy)(ILotusViewModelHierarchy)ViewModelHierarchy<TModel>.BuildFilter(model, parent, filter, owner);
        }

        /// <summary>
        /// Сборка списка элементов ViewModel из списка узлов иерархии.
        /// </summary>
        /// <param name="items">Список узлов иерархии.</param>
        /// <param name="all">Список элементов ViewModel.</param>
        /// <param name="byModel">Словарь элементов ViewModel по модели.</param>
        private static void CollectViewModels(
            IList items,
            List<TViewModelHierarchy> all,
            Dictionary<TModel, TViewModelHierarchy> byModel)
        {
            for (var i = 0; i < items.Count; i++)
            {
                if (items[i] is not TViewModelHierarchy item)
                {
                    continue;
                }

                all.Add(item);
                if (item.Model is TModel model && !byModel.ContainsKey(model))
                {
                    byModel[model] = item;
                }

                if (item.IViewModels.Count > 0)
                {
                    CollectViewModels(item.IViewModels, all, byModel);
                }
            }
        }

        /// <summary>
        /// Очистка дочерних элементов ViewModel.
        /// </summary>
        /// <param name="node">Узел иерархии.</param>
        private static void ClearViewModelChildren(ILotusViewModelHierarchy node)
        {
            var children = node.IViewModels;
            for (var i = children.Count - 1; i >= 0; i--)
            {
                children.RemoveAt(i);
            }
        }

        /// <summary>
        /// Сортировка элементов ViewModel по порядковому индексу.
        /// </summary>
        /// <param name="items">Список элементов ViewModel.</param>
        private static void SortByOrder(List<(int OrderIndex, TViewModelHierarchy ViewItem)> items)
        {
            items.Sort(static (left, right) => left.OrderIndex.CompareTo(right.OrderIndex));
        }

        /// <summary>
        /// Проверка наличия элемента ViewModel в списке рекурсивно.
        /// </summary>
        /// <param name="items">Список элементов ViewModel.</param>
        /// <param name="viewModel">Элемент ViewModel.</param>
        /// <returns>Статус наличия.</returns>
        private static bool ContainsViewModelRecursive(IList items, TViewModelHierarchy viewModel)
        {
            for (var i = 0; i < items.Count; i++)
            {
                if (items[i] is not TViewModelHierarchy item)
                {
                    continue;
                }

                if (ReferenceEquals(item, viewModel) || ContainsViewModelRecursive(item.IViewModels, viewModel))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Установка или сброс подписок на модели узлов иерархии.
        /// </summary>
        /// <param name="items">Список элементов ViewModel.</param>
        /// <param name="subscribe">Флаг подписки.</param>
        private static void SetHierarchyModelSubscriptions(IList items, bool subscribe)
        {
            for (var i = 0; i < items.Count; i++)
            {
                if (items[i] is not TViewModelHierarchy item)
                {
                    continue;
                }

                if (item is ViewModelHierarchy<TModel> typedItem)
                {
                    if (subscribe)
                    {
                        typedItem.SetModel();
                    }
                    else
                    {
                        typedItem.UnsetModel();
                    }
                }

                if (item.IViewModels.Count > 0)
                {
                    SetHierarchyModelSubscriptions(item.IViewModels, subscribe);
                }
            }
        }
        #endregion

        #region Properties
        /// <summary>
        /// Менеджер истории Undo/Redo для данной иерархии.
        /// </summary>
        public ILotusMementoManager? MementoManager { get; set; }

        /// <summary>
        /// Опорный узел для диапазонного выделения (Shift+Click) в иерархии.
        /// </summary>
        public TViewModelHierarchy? SelectionAnchor
        {
            get => _selectionAnchorViewModel;
            set => _selectionAnchorViewModel = value;
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public CollectionViewModelHierarchy()
            : this(string.Empty)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="name">Имя коллекции.</param>
        public CollectionViewModelHierarchy(string name)
            : base(name)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="name">Имя коллекции.</param>
        /// <param name="source">Источник данных.</param>
        public CollectionViewModelHierarchy(string name, object? source)
            : base(name, source)
        {
        }
        #endregion

        #region System methods
        /// <summary>
        /// Получение копии объекта.
        /// </summary>
        /// <returns>Копия объекта.</returns>
        public override object Clone()
        {
            var clone = new CollectionViewModelHierarchy<TViewModelHierarchy, TModel>(_name);
            for (var i = 0; i < _count; i++)
            {
                if (_arrayOfItems[i] is not null)
                {
                    clone.Add(_arrayOfItems[i]!);
                }
            }

            return clone;
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Имя коллекции.</returns>
        public override string ToString() => _name;
        #endregion

        #region Service methods
        /// <summary>
        /// Проверка, является ли <paramref name="candidate"/> потомком <paramref name="potentialAncestor"/>.
        /// </summary>
        /// <param name="candidate">Элемент ViewModel.</param>
        /// <param name="potentialAncestor">Родительский элемент ViewModel.</param>
        /// <returns>Статус потомка.</returns>
        protected static bool IsDescendantOf(ILotusViewModelHierarchy candidate, ILotusViewModelHierarchy potentialAncestor)
        {
            var current = candidate.IParent;
            while (current != null)
            {
                if (ReferenceEquals(current, potentialAncestor))
                {
                    return true;
                }

                current = current.IParent;
            }

            return false;
        }

        /// <summary>
        /// Сбор всех видимых (раскрытых) узлов дерева в порядке отображения (Pre-Order DFS).
        /// </summary>
        /// <returns>Список видимых узлов дерева.</returns>
        public List<TViewModelHierarchy> GetVisibleNodes()
        {
            var result = new List<TViewModelHierarchy>();
            var stack = new Stack<ILotusViewModelHierarchy>();
            var visited = new HashSet<ILotusViewModelHierarchy>();

            for (var i = _count - 1; i >= 0; i--)
            {
                if (_arrayOfItems[i] is ILotusViewModelHierarchy root && visited.Add(root))
                {
                    stack.Push(root);
                }
            }

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                if (current is TViewModelHierarchy typed)
                {
                    result.Add(typed);
                }

                if (current.IsExpanded)
                {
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

            return result;
        }

        /// <summary>
        /// Получение верхнеуровневых выделенных узлов (исключаются узлы, чьи предки также выделены).
        /// </summary>
        /// <returns>Список верхнеуровневых выделенных узлов.</returns>
        public List<TViewModelHierarchy> GetTopLevelSelectedNodes()
        {
            if (_selectedViewModels.Count == 0)
            {
                return [];
            }

            var topLevel = _selectedViewModels.Cast<ILotusViewModelHierarchy>().FilterTopLevelNodes();
            var result = new List<TViewModelHierarchy>(topLevel.Count);
            for (var i = 0; i < topLevel.Count; i++)
            {
                if (topLevel[i] is TViewModelHierarchy typed)
                {
                    result.Add(typed);
                }
            }

            return result;
        }

        /// <summary>
        /// Синхронизация первичного выделенного элемента <see cref="CollectionViewModel{TViewModel, TModel}.SelectedViewModel"/>
        /// и индекса корневого элемента при изменении состава выделения в иерархии.
        /// </summary>
        protected virtual void SyncPrimarySelectionState()
        {
            var lastSelected = _selectedViewModels.Count > 0
                ? _selectedViewModels[_selectedViewModels.Count - 1]
                : default;

            if (!ReferenceEquals(_selectedViewModel, lastSelected))
            {
                SelectedViewModel = lastSelected;
            }

            var rootIndex = GetRootIndex(lastSelected);
            if (_selectedIndex != rootIndex)
            {
                _prevSelectedIndex = _selectedIndex;
                _selectedIndex = rootIndex;
                RaiseSelectedIndexChanged();
            }

            NotifyPropertyChanged(PropertyArgsCountSelectedViewModels);
            RaiseCurrentItemChanged();
            RaiseSelectionChanged();
        }

        /// <summary>
        /// Синхронизация состояния выделения коллекции при прямом изменении <see cref="ILotusViewModel.IsSelected"/> у узла иерархии.
        /// </summary>
        /// <param name="viewModel">Изменённый элемент ViewModel.</param>
        /// <param name="isSelected">Новое состояние выбора.</param>
        protected override void SyncSelectionFromViewModel(TViewModelHierarchy viewModel, bool isSelected)
        {
            _isUpdatingSelection = true;
            try
            {
                if (isSelected)
                {
                    if (!_isMultiSelected)
                    {
                        UnsetAllSelectedSilent(viewModel);
                        ClearSelectedHierarchyItems();
                    }

                    AddSelectedHierarchyItem(viewModel);
                    _selectionAnchorViewModel = viewModel;
                }
                else
                {
                    RemoveSelectedHierarchyItem(viewModel);
                    if (ReferenceEquals(_selectionAnchorViewModel, viewModel))
                    {
                        _selectionAnchorViewModel = _selectedViewModels.Count > 0
                            ? _selectedViewModels[_selectedViewModels.Count - 1]
                            : default;
                    }
                }

                SyncPrimarySelectionState();
            }
            finally
            {
                _isUpdatingSelection = false;
            }
        }

        /// <summary>
        /// Снятие выделения со всех узлов дерева без повторных уведомлений владельца.
        /// </summary>
        /// <param name="exclude">Исключаемый элемент.</param>
        protected void UnsetAllSelectedSilent(ILotusViewModelHierarchy? exclude)
        {
            var stack = new Stack<ILotusViewModelHierarchy>();
            var visited = new HashSet<ILotusViewModelHierarchy>();

            for (var i = _count - 1; i >= 0; i--)
            {
                if (_arrayOfItems[i] is ILotusViewModelHierarchy root && visited.Add(root))
                {
                    stack.Push(root);
                }
            }

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                if (!ReferenceEquals(current, exclude) && current.IsSelected)
                {
                    current.SetSelectedSilent(false, _isEnabledUnselectingItem);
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
        /// Внутреннее снятие выделения со всех узлов иерархии, кроме исключаемого.
        /// </summary>
        /// <param name="exclude">Исключаемый элемент.</param>
        protected override void UnsetAllSelectedInternal(TViewModelHierarchy? exclude)
        {
            UnsetAllSelectedSilent(exclude);
        }

        /// <summary>
        /// Добавление узла иерархии в списки выделенных ViewModel и моделей.
        /// </summary>
        /// <param name="item">Выделяемый узел.</param>
        protected void AddSelectedHierarchyItem(TViewModelHierarchy item)
        {
            if (_selectedViewModels.Contains(item))
            {
                return;
            }

            _selectedViewModels.Add(item);
            if (item.Model is TModel model && !_selectedItems.Contains(model))
            {
                _selectedItems.Add(model);
            }
        }

        /// <summary>
        /// Удаление узла иерархии из списков выделенных ViewModel и моделей.
        /// </summary>
        /// <param name="item">Узел, с которого снимается выделение.</param>
        protected void RemoveSelectedHierarchyItem(TViewModelHierarchy item)
        {
            _selectedViewModels.Remove(item);
            if (item.Model is TModel model)
            {
                _selectedItems.Remove(model);
            }
        }

        /// <summary>
        /// Очистка списков выделенных ViewModel и моделей иерархии.
        /// </summary>
        protected void ClearSelectedHierarchyItems()
        {
            _selectedViewModels.Clear();
            _selectedItems.Clear();
        }

        /// <summary>
        /// Получение индекса корневого узла, которому принадлежит указанный элемент иерархии.
        /// </summary>
        /// <param name="viewModel">Узел иерархии.</param>
        /// <returns>Индекс корневого узла или <c>-1</c>.</returns>
        protected int GetRootIndex(TViewModelHierarchy? viewModel)
        {
            if (viewModel == null)
            {
                return -1;
            }

            var rootIndex = IndexOf(viewModel);
            if (rootIndex >= 0)
            {
                return rootIndex;
            }

            var current = viewModel.IParent;
            while (current?.IParent != null)
            {
                current = current.IParent;
            }

            return current is TViewModelHierarchy rootVm ? IndexOf(rootVm) : -1;
        }

        /// <summary>
        /// Рекурсивное обновление уровня вложенности <see cref="ILotusViewModelHierarchy.Level"/> и владельца <see cref="ILotusOwnedObject.IOwner"/>.
        /// </summary>
        /// <param name="node">Узел иерархии.</param>
        /// <param name="level">Уровень вложенности.</param>
        protected void UpdateSubtreeLevels(ILotusViewModelHierarchy node, int level)
        {
            node.Level = level;
            node.IOwner = this;

            var children = node.IViewModels;
            for (var i = 0; i < children.Count; i++)
            {
                if (children[i] is ILotusViewModelHierarchy child)
                {
                    child.IParent = node;
                    UpdateSubtreeLevels(child, level + 1);
                }
            }
        }

        /// <summary>
        /// Получение редактируемого списка дочерних моделей для указанного родительского узла (или корня коллекции).
        /// </summary>
        /// <param name="parent">Родительский элемент ViewModel.</param>
        /// <returns>Редактируемый список дочерних моделей.</returns>
        protected virtual IList? GetChildModelList(ILotusViewModelHierarchy? parent)
        {
            if (parent == null)
            {
                if (_source is ILotusTreeNode rootTreeNode)
                {
                    return rootTreeNode.IChildNodes as IList;
                }

                return _source as IList;
            }

            if (parent.Model is ILotusTreeNode treeNode)
            {
                return treeNode.IChildNodes as IList;
            }

            return parent.Model as IList;
        }

        /// <summary>
        /// Синхронизация метаданных узла дерева при перемещении или вставке.
        /// </summary>
        /// <param name="childModel">Модель дочернего узла.</param>
        /// <param name="newParent">Новый родительский элемент ViewModel.</param>
        /// <param name="siblingModels">Список соседних моделей.</param>
        protected virtual void SyncTreeNodeLinks(object? childModel, ILotusViewModelHierarchy? newParent, IList? siblingModels)
        {
            if (childModel is not ILotusTreeNode childTreeNode)
            {
                return;
            }

            var parentTreeNode = newParent?.Model as ILotusTreeNode ?? _source as ILotusTreeNode;
            childTreeNode.IParentTreeNode = parentTreeNode;

            if (childTreeNode is ILotusTreeNode<Guid> guidChild)
            {
                guidChild.ParentId = parentTreeNode is ILotusIdentifierId<Guid> guidParent
                    ? guidParent.Id
                    : Guid.Empty;
            }
            else if (childTreeNode is ILotusTreeNode<int> intChild)
            {
                intChild.ParentId = parentTreeNode is ILotusIdentifierId<int> intParent
                    ? intParent.Id
                    : 0;
            }
            else if (childTreeNode is ILotusTreeNode<long> longChild)
            {
                longChild.ParentId = parentTreeNode is ILotusIdentifierId<long> longParent
                    ? longParent.Id
                    : 0L;
            }

            if (siblingModels != null)
            {
                for (var i = 0; i < siblingModels.Count; i++)
                {
                    if (siblingModels[i] is ILotusTreeNode siblingNode)
                    {
                        siblingNode.Order = i;
                    }
                }
            }
        }

        /// <summary>
        /// Проверка валидности отдельного узла для перемещения или копирования в <paramref name="target"/>.
        /// </summary>
        /// <param name="source">Источник.</param>
        /// <param name="target">Целевой элемент.</param>
        /// <param name="position">Положение.</param>
        /// <param name="isCopy">Флаг копирования.</param>
        /// <returns>Статус валидности.</returns>
        protected virtual bool CanMoveSingleNode(
            ILotusViewModelHierarchy source,
            ILotusViewModelHierarchy target,
            TTreeViewNodeDropPosition position,
            bool isCopy)
        {
            if (source == null || source.Model == null)
            {
                return false;
            }

            if (!isCopy)
            {
                if (ReferenceEquals(source, target) || IsDescendantOf(target, source))
                {
                    return false;
                }
            }
            else if (source.Model is not ILotusDuplicate<TModel>)
            {
                return false;
            }

            if (position == TTreeViewNodeDropPosition.Into)
            {
                return target.CanAcceptChildViewModel(source);
            }

            return target.IsSupportViewModel(source);
        }

        /// <summary>
        /// Фильтрация верхнеуровневых узлов и отбор валидных кандидатов с учётом политики <paramref name="allowPartial"/>.
        /// </summary>
        /// <param name="sources">Список источников.</param>
        /// <param name="target">Целевой элемент.</param>
        /// <param name="position">Положение.</param>
        /// <param name="isCopy">Флаг копирования.</param>
        /// <param name="allowPartial">Политика частичного переноса.</param>
        /// <returns>Список валидных узлов.</returns>
        private List<ILotusViewModelHierarchy> PrepareMovableNodes(
            IReadOnlyList<ILotusViewModelHierarchy>? sources,
            ILotusViewModelHierarchy? target,
            TTreeViewNodeDropPosition? position,
            bool isCopy,
            bool allowPartial)
        {
            if (sources == null || sources.Count == 0 || target == null || position == null)
            {
                return [];
            }

            var topLevelNodes = sources.FilterTopLevelNodes();
            if (topLevelNodes.Count == 0)
            {
                return [];
            }

            var pos = position.Value;
            var validNodes = new List<ILotusViewModelHierarchy>(topLevelNodes.Count);

            for (var i = 0; i < topLevelNodes.Count; i++)
            {
                var node = topLevelNodes[i];
                if (CanMoveSingleNode(node, target, pos, isCopy))
                {
                    validNodes.Add(node);
                }
                else if (!allowPartial)
                {
                    return [];
                }
            }

            return validNodes;
        }
        #endregion

        #region Multi-Selection methods
        /// <summary>
        /// Выделение конкретного узла иерархии с учётом режима мультивыделения.
        /// </summary>
        /// <param name="node">Целевой узел.</param>
        /// <param name="cumulative">Накопительное выделение (Ctrl+Click).</param>
        public virtual void SelectNode(TViewModelHierarchy? node, bool cumulative = false)
        {
            if (node == null)
            {
                if (!cumulative)
                {
                    Unselect();
                }
                return;
            }

            if (!IsMultiSelected || !cumulative)
            {
                _isUpdatingSelection = true;
                try
                {
                    UnsetAllSelectedSilent(node);
                    ClearSelectedHierarchyItems();

                    node.SetSelectedSilent(true, true);
                    if (node.IsSelected)
                    {
                        AddSelectedHierarchyItem(node);
                    }

                    _selectionAnchorViewModel = node;
                    SyncPrimarySelectionState();
                }
                finally
                {
                    _isUpdatingSelection = false;
                }
                return;
            }

            // Режим накопительного выделения (Ctrl+Click): инвертируем состояние
            if (node.IsSelected)
            {
                node.IsSelected = false;
            }
            else
            {
                node.IsSelected = true;
            }
        }

        /// <summary>
        /// Выделение диапазона видимых (раскрытых) узлов от опорного узла (<see cref="SelectionAnchor"/>) до целевого (Shift+Click).
        /// </summary>
        /// <param name="targetNode">Конечный узел диапазона.</param>
        /// <param name="cumulative">Сохранить уже выделенные элементы вне диапазона (Ctrl+Shift+Click).</param>
        public virtual void SelectRangeNodes(TViewModelHierarchy targetNode, bool cumulative = false)
        {
            ArgumentNullException.ThrowIfNull(targetNode);

            if (!IsMultiSelected)
            {
                SelectNode(targetNode, cumulative: false);
                return;
            }

            var visibleNodes = GetVisibleNodes();
            var targetIndex = visibleNodes.IndexOf(targetNode);
            if (targetIndex < 0)
            {
                SelectNode(targetNode, cumulative);
                return;
            }

            var anchor = _selectionAnchorViewModel ?? _selectedViewModel;
            var anchorIndex = anchor != null ? visibleNodes.IndexOf(anchor) : -1;
            if (anchorIndex < 0)
            {
                SelectNode(targetNode, cumulative);
                return;
            }

            var start = Math.Min(anchorIndex, targetIndex);
            var end = Math.Max(anchorIndex, targetIndex);

            _isUpdatingSelection = true;
            try
            {
                if (!cumulative)
                {
                    UnsetAllSelectedSilent(null);
                    ClearSelectedHierarchyItems();
                }

                for (var i = start; i <= end; i++)
                {
                    var item = visibleNodes[i];
                    if (!item.CanSelect())
                    {
                        continue;
                    }

                    item.SetSelectedSilent(true, true);
                    if (item.IsSelected)
                    {
                        AddSelectedHierarchyItem(item);
                    }
                }

                if (_selectionAnchorViewModel == null)
                {
                    _selectionAnchorViewModel = anchor;
                }

                SyncPrimarySelectionState();
            }
            finally
            {
                _isUpdatingSelection = false;
            }
        }

        /// <summary>
        /// Выделение всех видимых (раскрытых) узлов иерархии (Ctrl+A).
        /// </summary>
        public override void SelectAll()
        {
            if (!IsMultiSelected)
            {
                base.SelectAll();
                return;
            }

            var visibleNodes = GetVisibleNodes();
            _isUpdatingSelection = true;
            try
            {
                UnsetAllSelectedSilent(null);
                ClearSelectedHierarchyItems();

                for (var i = 0; i < visibleNodes.Count; i++)
                {
                    var item = visibleNodes[i];
                    if (!item.CanSelect())
                    {
                        continue;
                    }

                    item.SetSelectedSilent(true, true);
                    if (item.IsSelected)
                    {
                        AddSelectedHierarchyItem(item);
                    }
                }

                if (_selectedViewModels.Count > 0 && _selectionAnchorViewModel == null)
                {
                    _selectionAnchorViewModel = _selectedViewModels[0];
                }

                SyncPrimarySelectionState();
            }
            finally
            {
                _isUpdatingSelection = false;
            }
        }

        /// <summary>
        /// Выбор одного элемента ViewModel (со сбросом выделения остальных элементов).
        /// </summary>
        /// <param name="viewModel">Выбираемый элемент ViewModel.</param>
        public override void SelectSingle(ILotusViewModel? viewModel)
        {
            if (viewModel == null)
            {
                Unselect();
                return;
            }

            if (viewModel is TViewModelHierarchy typed)
            {
                SelectNode(typed, cumulative: false);
            }
        }

        /// <summary>
        /// Переключение статуса выделения элемента ViewModel (накопительный выбор / Ctrl+Click).
        /// </summary>
        /// <param name="viewModel">Элемент ViewModel.</param>
        public override void ToggleSelection(ILotusViewModel viewModel)
        {
            if (viewModel is TViewModelHierarchy typed)
            {
                SelectNode(typed, cumulative: IsMultiSelected);
            }
        }

        /// <summary>
        /// Выделение диапазона видимых узлов от якорного до указанного элемента (Shift+Click).
        /// </summary>
        /// <param name="targetViewModel">Конечный элемент диапазона.</param>
        /// <param name="keepExisting">Сохранять ли ранее выделенные элементы вне диапазона.</param>
        public override void SelectRange(ILotusViewModel targetViewModel, bool keepExisting = false)
        {
            if (targetViewModel is TViewModelHierarchy typed)
            {
                SelectRangeNodes(typed, keepExisting);
                return;
            }

            base.SelectRange(targetViewModel, keepExisting);
        }
        #endregion

        #region ILotusCollectionViewModel methods
        /// <summary>
        /// Создание конкретной ViewModel для указанной модели.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <returns>Элемент ViewModel.</returns>
        public override ILotusViewModel CreateViewModel(object model)
        {
            return CreateViewModelHierarchy(model, null);
        }

        /// <summary>
        /// Переустановка источника данных.
        /// </summary>
        public override void ResetSource()
        {
            for (var i = 0; i < _count; i++)
            {
                if (_arrayOfItems[i] is IDisposable disposable)
                {
                    disposable.Dispose();
                }
            }

            Clear();
            _selectedIndex = -1;
            _prevSelectedIndex = -1;
            ClearSelectedHierarchyItems();
            _selectionAnchorViewModel = default;
            SelectedViewModel = default;

            if (_source is TModel data)
            {
                var viewItemHierarchy = _isFiltered && _filter != null
                    ? BuildFilter(data, _filter, this)
                    : Build(data, this);
                Add(viewItemHierarchy);
            }
            else if (_source is IList<TModel> listData)
            {
                for (var i = 0; i < listData.Count; i++)
                {
                    var viewItemHierarchy = _isFiltered && _filter != null
                        ? BuildFilter(listData[i], _filter, this)
                        : Build(listData[i], this);
                    Add(viewItemHierarchy);
                }
            }
            else if (_source is IEnumerable<TModel> enumerableData)
            {
                foreach (var item in enumerableData)
                {
                    var viewItemHierarchy = _isFiltered && _filter != null
                        ? BuildFilter(item, _filter, this)
                        : Build(item, this);
                    Add(viewItemHierarchy);
                }
            }

            SubscribeSource();
            NotifyCollectionReset();
        }

        /// <summary>
        /// Выключение выбора всех элементов ViewModel кроме исключаемого.
        /// </summary>
        /// <param name="exclude">Исключаемый элемент.</param>
        public override void UnsetAllSelected(ILotusViewModel? exclude)
        {
            var excludeHierarchy = exclude as ILotusViewModelHierarchy;
            _isUpdatingSelection = true;
            try
            {
                UnsetAllSelectedSilent(excludeHierarchy);
                ClearSelectedHierarchyItems();
                if (exclude is TViewModelHierarchy typed && typed.IsSelected)
                {
                    AddSelectedHierarchyItem(typed);
                    _selectionAnchorViewModel = typed;
                }
                else
                {
                    _selectionAnchorViewModel = default;
                }

                SyncPrimarySelectionState();
            }
            finally
            {
                _isUpdatingSelection = false;
            }
        }

        /// <summary>
        /// Выключение презентации всех элементов ViewModel кроме исключаемого.
        /// </summary>
        /// <param name="exclude">Исключаемый элемент.</param>
        /// <param name="parameters">Параметры контекста исключения.</param>
        public override void UnsetAllPresent(ILotusViewModel? exclude, CParameters? parameters = null)
        {
            var excludeHierarchy = exclude as ILotusViewModelHierarchy;
            var presentType = parameters?.GetValueOfType<Type>();

            for (var i = 0; i < _count; i++)
            {
                var item = _arrayOfItems[i];
                if (item == null) continue;

                if (!ReferenceEquals(item, exclude))
                {
                    if (presentType == null || presentType.IsInstanceOfType(item) || (item.Model != null && presentType.IsInstanceOfType(item.Model)))
                    {
                        item.IsPresented = false;
                    }
                }

                item.UnsetAllPresent(excludeHierarchy, parameters);
            }

            PresentedViewModel = exclude is TViewModelHierarchy typed ? typed : default;
        }
        #endregion

        #region ILotusCollectionViewModelHierarchy methods
        /// <summary>
        /// Создание конкретной ViewModel для указанной модели.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <param name="parent">Родительский элемент ViewModel.</param>
        /// <returns>Элемент ViewModel.</returns>
        public virtual ILotusViewModelHierarchy CreateViewModelHierarchy(object model, ILotusViewModelHierarchy? parent)
        {
            if (model is TModel typedModel)
            {
                return new ViewModelHierarchy<TModel>(typedModel, parent);
            }

            throw new NotImplementedException("CreateViewModelHierarchy must be implemented for custom model types.");
        }

        /// <summary>
        /// Раскрытие всего элемента ViewModel.
        /// </summary>
        public virtual void Expanded()
        {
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
            for (var i = 0; i < _count; i++)
            {
                _arrayOfItems[i]?.Collapsed();
            }
        }

        /// <summary>
        /// Получение количества выделенных элементов ViewModel, включая дочерние.
        /// </summary>
        /// <returns>Количество выделенных элементов ViewModel, включая дочерние.</returns>
        public virtual int GetCountChecked()
        {
            var count = 0;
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
        /// Посещение каждого элемента ViewModel с указанным предикатом.
        /// </summary>
        /// <param name="match">Предикат.</param>
        public virtual void Visit(Predicate<ILotusViewModelHierarchy> match)
        {
            for (var i = 0; i < _count; ++i)
            {
                _arrayOfItems[i]?.Visit(match);
            }
        }

        /// <summary>
        /// Обработчик события завершения перетаскивания одного или нескольких узлов из <see cref="TreeViewNodeDragEventArgs"/>.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="args">Аргументы события.</param>
        public void OnNodeDropped(object? sender, TreeViewNodeDragEventArgs args)
        {
            MoveNodes(args.Sources, args.Target, args.Position, args.IsCopy, args.AllowPartial);
        }

        /// <summary>
        /// Проверка возможности перемещения или копирования группы элементов ViewModel.
        /// </summary>
        /// <param name="sources">Список источников.</param>
        /// <param name="target">Целевой элемент.</param>
        /// <param name="position">Положение.</param>
        /// <param name="isCopy">Флаг копирования.</param>
        /// <param name="allowPartial">Политика частичного переноса.</param>
        /// <returns>Статус возможности перемещения.</returns>
        public virtual bool CanMoveNodes(
            IReadOnlyList<ILotusViewModelHierarchy> sources,
            ILotusViewModelHierarchy? target,
            TTreeViewNodeDropPosition? position,
            bool isCopy = false,
            bool allowPartial = false)
        {
            return PrepareMovableNodes(sources, target, position, isCopy, allowPartial).Count > 0;
        }

        /// <summary>
        /// Перемещение или копирование одного узла в иерархии.
        /// </summary>
        /// <param name="source">Источник.</param>
        /// <param name="target">Целевой элемент.</param>
        /// <param name="position">Положение.</param>
        /// <param name="isCopy">Флаг копирования.</param>
        /// <returns>Статус перемещения.</returns>
        public virtual bool MoveNode(
            ILotusViewModelHierarchy source,
            ILotusViewModelHierarchy? target,
            TTreeViewNodeDropPosition? position,
            bool isCopy = false)
        {
            if (source == null || target == null || position == null)
            {
                return false;
            }

            return MoveNodes([source], target, position, isCopy, allowPartial: false) > 0;
        }

        /// <summary>
        /// Перемещение или копирование группы узлов в иерархии.
        /// </summary>
        /// <param name="sources">Список источников.</param>
        /// <param name="target">Целевой элемент.</param>
        /// <param name="position">Положение.</param>
        /// <param name="isCopy">Флаг копирования.</param>
        /// <param name="allowPartial">Политика частичного переноса.</param>
        /// <returns>Количество успешно перемещённых или скопированных верхнеуровневых узлов.</returns>
        public virtual int MoveNodes(
            IReadOnlyList<ILotusViewModelHierarchy> sources,
            ILotusViewModelHierarchy? target,
            TTreeViewNodeDropPosition? position,
            bool isCopy = false,
            bool allowPartial = false)
        {
            var validNodes = PrepareMovableNodes(sources, target, position, isCopy, allowPartial);
            if (validNodes.Count == 0 || target == null || position == null)
            {
                return 0;
            }

            var pos = position.Value;
            var newParent = pos == TTreeViewNodeDropPosition.Into
                ? target
                : target.IParent;

            var targetVmList = newParent != null ? newParent.IViewModels : this;
            var targetModelList = GetChildModelList(newParent);

            var preparedNodes = new List<(ILotusViewModelHierarchy Source, ILotusViewModelHierarchy NodeToInsert)>(validNodes.Count);
            for (var i = 0; i < validNodes.Count; i++)
            {
                var src = validNodes[i];
                if (isCopy)
                {
                    if (src.Model is not ILotusDuplicate<TModel> duplicatable)
                    {
                        if (!allowPartial)
                        {
                            return 0;
                        }
                        continue;
                    }

                    var clonedModel = duplicatable.Duplicate();
                    if (clonedModel is not TModel typedClonedModel)
                    {
                        if (!allowPartial)
                        {
                            return 0;
                        }
                        continue;
                    }

                    var clonedVm = Build(typedClonedModel, null, this);
                    preparedNodes.Add((src, clonedVm));
                }
                else
                {
                    preparedNodes.Add((src, src));
                }
            }

            if (preparedNodes.Count == 0)
            {
                return 0;
            }

            int insertIndex;
            if (pos == TTreeViewNodeDropPosition.Into)
            {
                insertIndex = targetVmList.Count;
            }
            else
            {
                var targetIndex = targetVmList.IndexOf(target);
                if (targetIndex < 0)
                {
                    return 0;
                }

                insertIndex = pos == TTreeViewNodeDropPosition.Before ? targetIndex : targetIndex + 1;
            }

            var modifiedOldModelLists = new HashSet<IList>();

            if (!isCopy)
            {
                for (var i = 0; i < preparedNodes.Count; i++)
                {
                    var node = preparedNodes[i].NodeToInsert;
                    var nodeModel = node.Model;
                    var oldParent = node.IParent;
                    var oldVmList = oldParent != null ? oldParent.IViewModels : this;
                    var oldModelList = GetChildModelList(oldParent);

                    var oldIndex = oldVmList.IndexOf(node);
                    if (oldIndex >= 0)
                    {
                        if (ReferenceEquals(oldVmList, targetVmList) && oldIndex < insertIndex)
                        {
                            insertIndex--;
                        }

                        if (nodeModel != null && oldModelList != null && !oldModelList.IsReadOnly && !oldModelList.IsFixedSize)
                        {
                            var modelIdx = oldModelList.IndexOf(nodeModel);
                            if (modelIdx >= 0)
                            {
                                oldModelList.RemoveAt(modelIdx);
                                if (!ReferenceEquals(oldModelList, targetModelList))
                                {
                                    modifiedOldModelLists.Add(oldModelList);
                                }
                            }
                        }

                        if (oldVmList.Contains(node))
                        {
                            oldVmList.Remove(node);
                        }
                    }
                }
            }

            foreach (var oldList in modifiedOldModelLists)
            {
                for (var i = 0; i < oldList.Count; i++)
                {
                    if (oldList[i] is ILotusTreeNode oldSibling)
                    {
                        oldSibling.Order = i;
                    }
                }
            }

            var currentInsertIndex = Math.Clamp(insertIndex, 0, targetVmList.Count);
            var movedCount = 0;

            for (var i = 0; i < preparedNodes.Count; i++)
            {
                var nodeToInsert = preparedNodes[i].NodeToInsert;
                var nodeModel = nodeToInsert.Model;
                if (nodeModel == null)
                {
                    continue;
                }

                if (targetModelList != null && !targetModelList.IsReadOnly && !targetModelList.IsFixedSize)
                {
                    if (!targetModelList.Contains(nodeModel))
                    {
                        var clampedModelIndex = Math.Clamp(currentInsertIndex, 0, targetModelList.Count);
                        targetModelList.Insert(clampedModelIndex, nodeModel);
                    }
                }

                nodeToInsert.IParent = newParent;
                nodeToInsert.IOwner = this;
                UpdateSubtreeLevels(nodeToInsert, newParent != null ? newParent.Level + 1 : 0);

                if (!targetVmList.Contains(nodeToInsert))
                {
                    var clampedVmIndex = Math.Clamp(currentInsertIndex, 0, targetVmList.Count);
                    targetVmList.Insert(clampedVmIndex, nodeToInsert);
                }
                else
                {
                    var currentIdx = targetVmList.IndexOf(nodeToInsert);
                    var clampedVmIndex = Math.Clamp(currentInsertIndex, 0, targetVmList.Count - 1);
                    if (currentIdx != clampedVmIndex)
                    {
                        targetVmList.RemoveAt(currentIdx);
                        targetVmList.Insert(clampedVmIndex, nodeToInsert);
                    }
                }

                SyncTreeNodeLinks(nodeModel, newParent, null);
                currentInsertIndex++;
                movedCount++;
            }

            if (targetModelList != null)
            {
                for (var i = 0; i < targetModelList.Count; i++)
                {
                    if (targetModelList[i] is ILotusTreeNode siblingNode)
                    {
                        siblingNode.Order = i;
                    }
                }
            }

            if (movedCount > 0 && newParent != null && pos == TTreeViewNodeDropPosition.Into)
            {
                newParent.IsExpanded = true;
            }

            return movedCount;
        }

        /// <summary>
        /// Перемещение одного узла с автоматической записью в историю MementoManager.
        /// </summary>
        /// <param name="sourceNode">Источник.</param>
        /// <param name="targetNode">Целевой элемент.</param>
        /// <param name="position">Положение.</param>
        /// <param name="isCopy">Флаг копирования.</param>
        /// <returns>Статус перемещения.</returns>
        public virtual bool MoveNodeWithHistory(
            ILotusViewModelHierarchy sourceNode,
            ILotusViewModelHierarchy? targetNode,
            TTreeViewNodeDropPosition position,
            bool isCopy = false)
        {
            if (sourceNode == null)
            {
                return false;
            }

            return MoveNodesBatchWithHistory([sourceNode], targetNode, position, isCopy, allowPartial: false) > 0;
        }

        /// <summary>
        /// Групповое перемещение нескольких узлов как единое атомарное действие в истории <see cref="MementoManager"/>.
        /// </summary>
        /// <param name="sourceNodes">Список источников.</param>
        /// <param name="targetNode">Целевой элемент.</param>
        /// <param name="position">Положение.</param>
        /// <param name="isCopy">Флаг копирования.</param>
        /// <param name="allowPartial">Политика частичного переноса.</param>
        /// <returns>Количество успешно перемещённых или скопированных верхнеуровневых узлов.</returns>
        public virtual int MoveNodesBatchWithHistory(
            IReadOnlyList<ILotusViewModelHierarchy> sourceNodes,
            ILotusViewModelHierarchy? targetNode,
            TTreeViewNodeDropPosition position,
            bool isCopy = false,
            bool allowPartial = false)
        {
            if (sourceNodes == null || sourceNodes.Count == 0)
            {
                return 0;
            }

            if (MementoManager == null || !MementoManager.IsEnabled)
            {
                return MoveNodes(sourceNodes, targetNode, position, isCopy, allowPartial);
            }

            var caretaker = new MementoCaretakerChanged<TreeNodeSnapshotHierarchy<TModel>>(
                this,
                StateHierarchyStructure);

            var movedCount = MoveNodes(sourceNodes, targetNode, position, isCopy, allowPartial);

            if (movedCount > 0)
            {
                caretaker.CommitAfterState();
                MementoManager.AddStateToHistory(caretaker);
            }

            return movedCount;
        }
        #endregion

        #region ILotusMementoOriginator methods
        /// <summary>
        /// Захват текущего состояния дерева (порядок узлов и связи родитель-потомок).
        /// </summary>
        /// <param name="stateName">Имя состояния.</param>
        /// <returns>Снимок иерархии.</returns>
        public TreeNodeSnapshotHierarchy<TModel> GetMemento(string stateName)
        {
            var snapshots = new List<TreeNodeSnapshotModel<TModel>>();
            CaptureNodesRecursive(this, parentId: null, snapshots);
            return new TreeNodeSnapshotHierarchy<TModel>(snapshots);
        }

        /// <summary>
        /// Восстановление структуры дерева из снимка с пересчетом <see cref="ILotusViewModelHierarchy.IParent"/> и <see cref="ILotusViewModelHierarchy.Level"/>.
        /// </summary>
        /// <param name="memento">Снимок иерархии.</param>
        /// <param name="stateName">Имя состояния.</param>
        public void SetMemento(TreeNodeSnapshotHierarchy<TModel> memento, string stateName)
        {
            if (memento == null)
            {
                return;
            }

            var wasEnabled = MementoManager?.IsEnabled ?? false;
            if (MementoManager != null)
            {
                MementoManager.IsEnabled = false;
            }

            try
            {
                RebuildHierarchyFromSnapshot(memento);
            }
            finally
            {
                if (MementoManager != null)
                {
                    MementoManager.IsEnabled = wasEnabled;
                }
            }
        }

        /// <summary>
        /// Получение модели узла иерархии.
        /// </summary>
        /// <param name="item">Элемент ViewModel.</param>
        /// <returns>Модель узла иерархии.</returns>
        protected virtual TModel? GetHierarchyNodeModel(ILotusViewModelHierarchy item)
        {
            return item.Model as TModel;
        }

        /// <summary>
        /// Получение идентификатора узла для снимка иерархии.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <returns>Идентификатор узла иерархии.</returns>
        protected virtual object GetHierarchyNodeId(TModel model)
        {
            return model switch
            {
                ILotusIdentifierId<Guid> identifierGuid => identifierGuid.Id,
                ILotusIdentifierInt identifierInt => identifierInt.Id,
                ILotusIdentifierLong identifierLong => identifierLong.Id,
                _ => model
            };
        }

        /// <summary>
        /// Захват узлов иерархии рекурсивно.
        /// </summary>
        /// <param name="items">Список элементов ViewModel.</param>
        /// <param name="parentId">Идентификатор родительского узла.</param>
        /// <param name="result">Список снимков узлов.</param>
        private void CaptureNodesRecursive(
            IList items,
            object? parentId,
            List<TreeNodeSnapshotModel<TModel>> result)
        {
            var orderIndex = 0;
            for (var i = 0; i < items.Count; i++)
            {
                if (items[i] is not TViewModelHierarchy item)
                {
                    continue;
                }

                var model = GetHierarchyNodeModel(item);
                if (model == null)
                {
                    continue;
                }

                var id = GetHierarchyNodeId(model);
                result.Add(new TreeNodeSnapshotModel<TModel>(model, parentId, orderIndex++));

                if (item.IViewModels.Count > 0)
                {
                    CaptureNodesRecursive(item.IViewModels, id, result);
                }
            }
        }

        /// <summary>
        /// Восстановление структуры иерархии из снимка.
        /// </summary>
        /// <param name="memento">Снимок иерархии.</param>
        private void RebuildHierarchyFromSnapshot(TreeNodeSnapshotHierarchy<TModel> memento)
        {
            var existingViewModels = new List<TViewModelHierarchy>();
            var existingByModel = new Dictionary<TModel, TViewModelHierarchy>();
            CollectViewModels(this, existingViewModels, existingByModel);

            UnsubscribeSource();
            SetHierarchyModelSubscriptions(this, subscribe: false);

            try
            {
                Clear();

                var lookup = new Dictionary<object, TViewModelHierarchy>();
                var roots = new List<(int OrderIndex, TViewModelHierarchy ViewItem)>();
                var childrenByParent = new Dictionary<object, List<(int OrderIndex, TViewModelHierarchy ViewItem)>>();
                var restoredViewModels = new HashSet<TViewModelHierarchy>();

                var nodes = memento.Nodes;
                if (nodes != null)
                {
                    for (var i = 0; i < nodes.Count; i++)
                    {
                        var node = nodes[i];
                        if (node.Model == null)
                        {
                            continue;
                        }

                        var viewItem = GetOrCreateViewItem(node.Model, existingByModel);
                        restoredViewModels.Add(viewItem);
                        lookup[GetHierarchyNodeId(node.Model)] = viewItem;

                        if (node.ParentId != null)
                        {
                            if (!childrenByParent.TryGetValue(node.ParentId, out var siblings))
                            {
                                siblings = [];
                                childrenByParent[node.ParentId] = siblings;
                            }

                            siblings.Add((node.OrderIndex, viewItem));
                        }
                        else
                        {
                            roots.Add((node.OrderIndex, viewItem));
                        }
                    }
                }

                foreach (var pair in lookup)
                {
                    ClearViewModelChildren(pair.Value);
                }

                SortByOrder(roots);
                for (var i = 0; i < roots.Count; i++)
                {
                    var viewItem = roots[i].ViewItem;
                    viewItem.IParent = null;
                    viewItem.IOwner = this;
                    viewItem.Level = 0;
                    Add(viewItem);
                }

                foreach (var pair in childrenByParent)
                {
                    if (!lookup.TryGetValue(pair.Key, out var parentItem))
                    {
                        var orphanRoots = pair.Value;
                        SortByOrder(orphanRoots);
                        for (var i = 0; i < orphanRoots.Count; i++)
                        {
                            var viewItem = orphanRoots[i].ViewItem;
                            viewItem.IParent = null;
                            viewItem.IOwner = this;
                            viewItem.Level = 0;
                            if (!Contains(viewItem))
                            {
                                Add(viewItem);
                            }
                        }

                        continue;
                    }

                    var children = pair.Value;
                    SortByOrder(children);
                    for (var i = 0; i < children.Count; i++)
                    {
                        var viewItem = children[i].ViewItem;
                        viewItem.IParent = parentItem;
                        viewItem.IOwner = this;
                        parentItem.IViewModels.Add(viewItem);
                    }
                }

                for (var i = 0; i < Count; i++)
                {
                    if (_arrayOfItems[i] is TViewModelHierarchy root)
                    {
                        UpdateSubtreeLevels(root, 0);
                    }
                }

                SynchronizeModelFromHierarchy();

                for (var i = 0; i < existingViewModels.Count; i++)
                {
                    var existing = existingViewModels[i];
                    if (!restoredViewModels.Contains(existing) && existing is IDisposable disposable)
                    {
                        disposable.Dispose();
                    }
                }

                for (var i = _selectedViewModels.Count - 1; i >= 0; i--)
                {
                    var selected = _selectedViewModels[i];
                    if (!ContainsViewModelRecursive(this, selected))
                    {
                        RemoveSelectedHierarchyItem(selected);
                    }
                }

                if (_selectionAnchorViewModel != null && !ContainsViewModelRecursive(this, _selectionAnchorViewModel))
                {
                    _selectionAnchorViewModel = default;
                }

                SyncPrimarySelectionState();
                NotifyCollectionReset();
            }
            finally
            {
                SetHierarchyModelSubscriptions(this, subscribe: true);
                SubscribeSource();
            }
        }

        /// <summary>
        /// Получение или создание элемента ViewModel для модели.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <param name="existingByModel">Словарь существующих элементов ViewModel по модели.</param>
        /// <returns>Элемент ViewModel.</returns>
        private TViewModelHierarchy GetOrCreateViewItem(
            TModel model,
            Dictionary<TModel, TViewModelHierarchy> existingByModel)
        {
            if (existingByModel.TryGetValue(model, out var existing))
            {
                return existing;
            }

            var created = CreateViewModelHierarchy(model, null);
            if (created is not TViewModelHierarchy viewItem)
            {
                throw new InvalidCastException("CreateViewModelHierarchy must return TViewModelHierarchy.");
            }

            viewItem.IOwner = this;
            if (viewItem is ViewModelHierarchy<TModel> typedItem)
            {
                typedItem.UnsetModel();
            }

            existingByModel[model] = viewItem;
            return viewItem;
        }

        /// <summary>
        /// Синхронизация моделей из иерархии.
        /// </summary>
        private void SynchronizeModelFromHierarchy()
        {
            SynchronizeModelList(GetChildModelList(null), this, null);

            for (var i = 0; i < Count; i++)
            {
                if (_arrayOfItems[i] is TViewModelHierarchy root)
                {
                    SynchronizeModelFromHierarchyRecursive(root);
                }
            }
        }

        /// <summary>
        /// Синхронизация моделей из иерархии рекурсивно.
        /// </summary>
        /// <param name="node">Узел иерархии.</param>
        private void SynchronizeModelFromHierarchyRecursive(TViewModelHierarchy node)
        {
            SynchronizeModelList(GetChildModelList(node), node.IViewModels, node);

            var children = node.IViewModels;
            for (var i = 0; i < children.Count; i++)
            {
                if (children[i] is TViewModelHierarchy child)
                {
                    SynchronizeModelFromHierarchyRecursive(child);
                }
            }
        }

        /// <summary>
        /// Синхронизация списка моделей из иерархии.
        /// </summary>
        /// <param name="modelList">Список моделей.</param>
        /// <param name="viewModels">Список элементов ViewModel.</param>
        /// <param name="parentViewModel">Родительский элемент ViewModel.</param>
        private void SynchronizeModelList(IList? modelList, IList viewModels, ILotusViewModelHierarchy? parentViewModel)
        {
            if (modelList == null || modelList.IsReadOnly || modelList.IsFixedSize)
            {
                return;
            }

            modelList.Clear();
            for (var i = 0; i < viewModels.Count; i++)
            {
                if (viewModels[i] is ILotusViewModel viewModel && viewModel.Model != null)
                {
                    modelList.Add(viewModel.Model);
                    SyncTreeNodeLinks(viewModel.Model, parentViewModel, null);
                    if (viewModel.Model is ILotusTreeNode treeNode)
                    {
                        treeNode.Order = i;
                    }
                }
            }
        }
        #endregion

        #region ILotusOwnerObject methods
        /// <summary>
        /// Обновление связей для зависимых объектов.
        /// </summary>
        public override void UpdateOwnedObjects()
        {
            for (var i = 0; i < _count; i++)
            {
                var item = _arrayOfItems[i];
                if (item != null)
                {
                    item.IOwner = this;
                    item.UpdateOwnedObjects();
                }
            }
        }
        #endregion

        #region List & Group Operations
        /// <summary>
        /// Удаление всех выделенных узлов иерархии (с фильтрацией вложенных потомков и синхронизацией моделей).
        /// </summary>
        public override void DeleteSelectedItems()
        {
            var topLevelSelected = GetTopLevelSelectedNodes();
            if (topLevelSelected.Count == 0)
            {
                return;
            }

            var modifiedModelLists = new HashSet<IList>();

            for (var i = 0; i < topLevelSelected.Count; i++)
            {
                var node = topLevelSelected[i];
                var parent = node.IParent;
                var vmList = parent != null ? parent.IViewModels : this;
                var modelList = GetChildModelList(parent);

                node.UnsetAllSelected(null);

                if (node.IsSelected)
                {
                    node.IsSelected = false;
                }

                if (node.Model != null && modelList != null && !modelList.IsReadOnly && !modelList.IsFixedSize)
                {
                    var modelIdx = modelList.IndexOf(node.Model);
                    if (modelIdx >= 0)
                    {
                        modelList.RemoveAt(modelIdx);
                        modifiedModelLists.Add(modelList);
                    }
                }

                if (vmList.Contains(node))
                {
                    vmList.Remove(node);
                }

                if (node is IDisposable disposable)
                {
                    disposable.Dispose();
                }
            }

            foreach (var list in modifiedModelLists)
            {
                for (var i = 0; i < list.Count; i++)
                {
                    if (list[i] is ILotusTreeNode sibling)
                    {
                        sibling.Order = i;
                    }
                }
            }

            Unselect();
        }

        /// <summary>
        /// Дублирование верхнеуровневых выделенных узлов иерархии.
        /// </summary>
        public override void DuplicateSelectedItems()
        {
            var topLevelSelected = GetTopLevelSelectedNodes();
            if (topLevelSelected.Count == 0)
            {
                return;
            }

            var createdNodes = new List<TViewModelHierarchy>();

            for (var i = 0; i < topLevelSelected.Count; i++)
            {
                var source = topLevelSelected[i];
                if (source.Model is not ILotusDuplicate<TModel> duplicatable)
                {
                    continue;
                }

                var clonedModel = duplicatable.Duplicate();
                if (clonedModel is not TModel typedClonedModel)
                {
                    continue;
                }

                var parent = source.IParent;
                var vmList = parent != null ? parent.IViewModels : this;
                var modelList = GetChildModelList(parent);

                var clonedVm = Build(typedClonedModel, null, this);
                clonedVm.IParent = parent;
                clonedVm.IOwner = this;
                UpdateSubtreeLevels(clonedVm, parent != null ? parent.Level + 1 : 0);

                var insertIndex = vmList.IndexOf(source);
                insertIndex = insertIndex >= 0 ? insertIndex + 1 : vmList.Count;

                if (modelList != null && !modelList.IsReadOnly && !modelList.IsFixedSize && !modelList.Contains(typedClonedModel))
                {
                    var modelInsertIdx = Math.Clamp(insertIndex, 0, modelList.Count);
                    modelList.Insert(modelInsertIdx, typedClonedModel);
                }

                if (!vmList.Contains(clonedVm))
                {
                    var vmInsertIdx = Math.Clamp(insertIndex, 0, vmList.Count);
                    vmList.Insert(vmInsertIdx, clonedVm);
                }

                SyncTreeNodeLinks(typedClonedModel, parent, modelList);
                createdNodes.Add(clonedVm);
            }

            if (createdNodes.Count > 0)
            {
                Unselect();
                for (var i = 0; i < createdNodes.Count; i++)
                {
                    createdNodes[i].IsSelected = true;
                }
            }
        }

        /// <summary>
        /// Удаление текущего элемента из списка (удаляется объект).
        /// </summary>
        public override void DeleteSelectedItem()
        {
            if (_selectedViewModels.Count > 0)
            {
                DeleteSelectedItems();
                return;
            }

            if (SelectedViewModel != null && _selectedIndex != -1 && _selectedIndex < Count)
            {
                var indexToRemove = _selectedIndex;
                SelectedIndex = -1;
                RemoveAt(indexToRemove);
            }
        }

        /// <summary>
        /// Перемещение текущего элемента назад.
        /// </summary>
        public override void MoveSelectedBackward()
        {
            if (SelectedViewModel != null && _selectedIndex > 0)
            {
                var targetIndex = _selectedIndex - 1;
                MoveUp(_selectedIndex);
                SetSelectedItem(targetIndex);
            }
        }

        /// <summary>
        /// Перемещение текущего элемента вперед.
        /// </summary>
        public override void MoveSelectedForward()
        {
            if (SelectedViewModel != null && _selectedIndex < Count - 1)
            {
                var targetIndex = _selectedIndex + 1;
                MoveDown(_selectedIndex);
                SetSelectedItem(targetIndex);
            }
        }
        #endregion
    }
    /**@}*/
}