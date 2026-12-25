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
        /// Перемещение элемента ViewModel.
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
    }

    /// <summary>
    /// Шаблон коллекции для элементов ViewModel, поддерживающий иерархические данные.
    /// </summary>
    /// <remarks>
    /// Данная коллекция позволяет управлять видимостью данных, обеспечивает их сортировку, группировку, фильтрацию, 
    /// позволяет выбирать данные и производить над ними операции. Поддерживает синхронизацию с <see cref="ILotusTreeNode"/>.
    /// </remarks>
    /// <typeparam name="TViewModelHierarchy">Тип элемента ViewModel.</typeparam>
    /// <typeparam name="TModel">Тип модели.</typeparam>
    public class CollectionViewModelHierarchy<TViewModelHierarchy, TModel> : CollectionViewModel<TViewModelHierarchy, TModel>,
        ILotusCollectionViewModelHierarchy,
        ILotusMementoOriginator<TreeNodeSnapshotHierarchy<TModel>>
        where TViewModelHierarchy : ILotusViewModelHierarchy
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

            // 1) Приоритет: модель реализует ILotusTreeNode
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

            // 2) Модель реализует ILotusViewModelBuilder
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

            // 3) Модель является обобщенным списком IList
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

            // 4) Модель является перечислением IEnumerable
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
        #endregion

        #region Properties
        /// <summary>
        /// Менеджер истории Undo/Redo для данной иерархии.
        /// </summary>
        public ILotusMementoManager? MementoManager { get; set; }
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
        /// <param name="candidate">Проверяемый узел.</param>
        /// <param name="potentialAncestor">Предполагаемый предок.</param>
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
        /// Рекурсивное обновление уровня вложенности <see cref="ILotusViewModelHierarchy.Level"/> и владельца <see cref="ILotusOwnedObject.IOwner"/>.
        /// </summary>
        /// <param name="node">Узел иерархии.</param>
        /// <param name="level">Новый уровень вложенности.</param>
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
        /// Поддерживает <see cref="ILotusTreeNode.IChildNodes"/> и <see cref="IList"/>.
        /// </summary>
        /// <param name="parent">Родительский узел или <c>null</c> для корня коллекции.</param>
        /// <returns>Список дочерних моделей.</returns>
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
        /// Синхронизация метаданных узла дерева (<see cref="ILotusTreeNode.IParentTreeNode"/>, <see cref="ILotusTreeNode{TKey}.ParentId"/> и <see cref="ILotusTreeNode.Order"/>) при перемещении или вставке.
        /// </summary>
        /// <param name="childModel">Модель перемещаемого дочернего узла.</param>
        /// <param name="newParent">Новый родительский элемент ViewModel или <c>null</c> для корня.</param>
        /// <param name="siblingModels">Коллекция моделей на уровне вставки для обновления <see cref="ILotusTreeNode.Order"/>.</param>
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
        #endregion

        #region ILotusCollectionViewModel methods
        /// <summary>
        /// Создание конкретной ViewModel для указанной модели.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <returns>ViewModel.</returns>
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
            _selectedItems.Clear();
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
        /// <param name="exclude">Исключаемый элемент ViewModel.</param>
        public override void UnsetAllSelected(ILotusViewModel? exclude)
        {
            var excludeHierarchy = exclude as ILotusViewModelHierarchy;
            for (var i = 0; i < _count; i++)
            {
                var item = _arrayOfItems[i];
                if (item == null) continue;

                if (!ReferenceEquals(item, exclude))
                {
                    item.IsSelected = false;
                }

                item.UnsetAllSelected(excludeHierarchy);
            }

            SelectedViewModel = exclude is TViewModelHierarchy typed ? typed : default;
        }

        /// <summary>
        /// Выключение презентации всех элементов ViewModel кроме исключаемого.
        /// </summary>
        /// <param name="exclude">Исключаемый элемент ViewModel.</param>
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
        /// <param name="parent">Родительская модель.</param>
        /// <returns>ViewModel.</returns>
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
        /// <returns>Количество выделенных элементов ViewModel.</returns>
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
        /// Обработчик события завершения перетаскивания узла из <see cref="TreeViewNodeDragEventArgs"/>.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="args">Аргументы перетаскивания узла.</param>
        public void OnNodeDropped(object? sender, TreeViewNodeDragEventArgs args)
        {
            MoveNode(args.Source, args.Target, args.Position, args.IsCopy);
        }

        /// <summary>
        /// Перемещение или копирование узла в иерархии с пересчётом <see cref="ILotusViewModelHierarchy.IParent"/>,
        /// <see cref="ILotusViewModelHierarchy.Level"/> и синхронизацией дочерних коллекций моделей (<see cref="ILotusTreeNode"/>).
        /// </summary>
        /// <param name="source">Перетаскиваемый узел.</param>
        /// <param name="target">Целевой узел-ориентир.</param>
        /// <param name="position">Позиция вставки относительно <paramref name="target"/>.</param>
        /// <param name="isCopy">Признак копирования вместо перемещения.</param>
        /// <returns><c>true</c>, если операция выполнена успешно.</returns>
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

            if (ReferenceEquals(source, target) || IsDescendantOf(target, source))
            {
                return false;
            }

            var pos = position.Value;
            if (pos == TTreeViewNodeDropPosition.Into && !target.CanAcceptChildViewModel(source))
            {
                return false;
            }

            if (pos != TTreeViewNodeDropPosition.Into && !target.IsSupportViewModel(source))
            {
                return false;
            }

            // Определяем нового родителя и целевую коллекцию ViewModel
            var newParent = pos == TTreeViewNodeDropPosition.Into
                ? target
                : target.IParent;

            var targetVmList = newParent != null ? newParent.IViewModels : this;
            var targetModelList = GetChildModelList(newParent);

            // Подготавливаем узел для вставки (копия или исходный)
            ILotusViewModelHierarchy nodeToInsert;
            if (isCopy)
            {
                if (source.Model is not ILotusDuplicate<TModel> duplicatable)
                {
                    return false;
                }

                var clonedModel = duplicatable.Duplicate();
                if (clonedModel is not TModel typedClonedModel)
                {
                    return false;
                }

                nodeToInsert = Build(typedClonedModel, null, this);
            }
            else
            {
                nodeToInsert = source;
            }

            var nodeModel = nodeToInsert.Model;
            if (nodeModel == null)
            {
                return false;
            }

            // Вычисляем индекс вставки до удаления исходного узла, чтобы учесть сдвиг внутри одного родителя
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
                    return false;
                }

                insertIndex = pos == TTreeViewNodeDropPosition.Before ? targetIndex : targetIndex + 1;
            }

            // Если это перемещение — извлекаем узел из старого родителя
            IList? oldModelList = null;
            if (!isCopy)
            {
                var oldParent = source.IParent;
                var oldVmList = oldParent != null ? oldParent.IViewModels : this;
                oldModelList = GetChildModelList(oldParent);

                var oldIndex = oldVmList.IndexOf(source);
                if (oldIndex >= 0)
                {
                    if (ReferenceEquals(oldVmList, targetVmList) && oldIndex < insertIndex)
                    {
                        insertIndex--;
                    }

                    // Если модель подписана на INotifyCollectionChanged, синхронизируем аккуратно без дублей
                    if (oldModelList != null && !oldModelList.IsReadOnly && !oldModelList.IsFixedSize)
                    {
                        var modelIdx = oldModelList.IndexOf(nodeModel);
                        if (modelIdx >= 0)
                        {
                            oldModelList.RemoveAt(modelIdx);
                        }
                    }

                    if (oldVmList.Contains(source))
                    {
                        oldVmList.Remove(source);
                    }
                }
            }

            // Синхронизируем модель в новом родителе
            if (targetModelList != null && !targetModelList.IsReadOnly && !targetModelList.IsFixedSize)
            {
                if (!targetModelList.Contains(nodeModel))
                {
                    var clampedModelIndex = Math.Clamp(insertIndex, 0, targetModelList.Count);
                    targetModelList.Insert(clampedModelIndex, nodeModel);
                }
            }

            // Обновляем связи и порядок в ILotusTreeNode (IParentTreeNode, ParentId, Order)
            if (oldModelList != null && !ReferenceEquals(oldModelList, targetModelList))
            {
                for (var i = 0; i < oldModelList.Count; i++)
                {
                    if (oldModelList[i] is ILotusTreeNode oldSibling)
                    {
                        oldSibling.Order = i;
                    }
                }
            }
            SyncTreeNodeLinks(nodeModel, newParent, targetModelList);

            // Обновляем связи и уровни вложенности у вставляемого поддерева ViewModel
            nodeToInsert.IParent = newParent;
            nodeToInsert.IOwner = this;
            UpdateSubtreeLevels(nodeToInsert, newParent != null ? newParent.Level + 1 : 0);

            // Вставляем ViewModel, если она ещё не была добавлена автоматически через INotifyCollectionChanged
            if (!targetVmList.Contains(nodeToInsert))
            {
                var clampedVmIndex = Math.Clamp(insertIndex, 0, targetVmList.Count);
                targetVmList.Insert(clampedVmIndex, nodeToInsert);
            }
            else
            {
                var currentIdx = targetVmList.IndexOf(nodeToInsert);
                var clampedVmIndex = Math.Clamp(insertIndex, 0, targetVmList.Count - 1);
                if (currentIdx != clampedVmIndex)
                {
                    targetVmList.RemoveAt(currentIdx);
                    targetVmList.Insert(clampedVmIndex, nodeToInsert);
                }
            }

            if (newParent != null && pos == TTreeViewNodeDropPosition.Into)
            {
                newParent.IsExpanded = true;
            }

            return true;
        }

        /// <summary>
        /// Перемещение одного узла с автоматической записью в историю MementoManager.
        /// </summary>
        /// <param name="sourceNode">Перетаскиваемый узел.</param>
        /// <param name="targetNode">Целевой узел-ориентир.</param>
        /// <param name="position">Позиция вставки относительно <paramref name="targetNode"/>.</param>
        /// <param name="isCopy">Признак копирования вместо перемещения.</param>
        public virtual void MoveNodeWithHistory(
            ILotusViewModelHierarchy sourceNode,
            ILotusViewModelHierarchy? targetNode,
            TTreeViewNodeDropPosition position,
            bool isCopy = false)
        {
            MementoCaretakerChanged<TreeNodeSnapshotHierarchy<TModel>>? caretaker = null;

            if (MementoManager is { IsEnabled: true })
            {
                // Захватываем состояние ДО перемещения
                caretaker = new MementoCaretakerChanged<TreeNodeSnapshotHierarchy<TModel>>(
                    this,
                    StateHierarchyStructure);
            }

            // Выполняем саму операцию перемещения / копирования
            var moved = MoveNode(sourceNode, targetNode, position, isCopy);

            if (moved && caretaker != null && MementoManager != null)
            {
                // Фиксируем состояние ПОСЛЕ перемещения и отправляем в менеджер
                // (если открыта транзакция — добавится в буфер транзакции)
                caretaker.CommitAfterState();
                MementoManager.AddStateToHistory(caretaker);
            }
        }

        /// <summary>
        /// Групповое перемещение нескольких узлов как единое транзакционное действие.
        /// </summary>
        /// <param name="sourceNodes">Перетаскиваемые узлы.</param>
        /// <param name="targetNode">Целевой узел-ориентир.</param>
        /// <param name="position">Позиция вставки относительно <paramref name="targetNode"/>.</param>
        /// <param name="isCopy">Признак копирования вместо перемещения.</param>
        public virtual void MoveNodesBatchWithHistory(
            IReadOnlyList<ILotusViewModelHierarchy> sourceNodes,
            ILotusViewModelHierarchy? targetNode,
            TTreeViewNodeDropPosition position,
            bool isCopy = false)
        {
            if (sourceNodes == null || sourceNodes.Count == 0)
            {
                return;
            }

            if (MementoManager == null || !MementoManager.IsEnabled)
            {
                foreach (var node in sourceNodes)
                {
                    MoveNode(node, targetNode, position, isCopy);
                }
                return;
            }

            // Открываем транзакцию: все вызовы AddStateToHistory внутри блока
            // объединятся в один CompositeMementoState при выходе из using
            using var transaction = MementoManager.BeginTransaction(
                $"Перемещение узлов ({sourceNodes.Count} шт.)");

            try
            {
                foreach (var node in sourceNodes)
                {
                    MoveNodeWithHistory(node, targetNode, position, isCopy);
                }

                // Явный Commit (можно не вызывать — Dispose сделает его автоматически)
                transaction.Commit();
            }
            catch
            {
                // При любой ошибке откатываем все уже перемещенные в цикле узлы,
                // в историю ничего не попадет
                transaction.Rollback();
                throw;
            }
        }
        #endregion

        #region ILotusMementoOriginator methods
        /// <summary>
        /// Захват текущего состояния дерева (порядок узлов и связи родитель-потомок).
        /// </summary>
        /// <param name="stateName">Наименование состояния объекта.</param>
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
        /// <param name="stateName">Наименование состояния объекта.</param>
        public void SetMemento(TreeNodeSnapshotHierarchy<TModel> memento, string stateName)
        {
            if (memento == null)
            {
                return;
            }

            // Временно отключаем запись в историю на время восстановления,
            // чтобы внутренние операции коллекции не порождали лишних шагов Undo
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
        /// <param name="item">Узел иерархии.</param>
        /// <returns>Модель узла.</returns>
        protected virtual TModel? GetHierarchyNodeModel(ILotusViewModelHierarchy item)
        {
            return item.Model as TModel;
        }

        /// <summary>
        /// Получение идентификатора узла для снимка иерархии.
        /// </summary>
        /// <param name="model">Модель узла.</param>
        /// <returns>Идентификатор модели либо сама модель.</returns>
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
        /// <param name="items">Список узлов.</param>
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
        /// Восстановление структуры дерева из снимка с пересчетом <see cref="ILotusViewModelHierarchy.IParent"/> и <see cref="ILotusViewModelHierarchy.Level"/>.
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

                if (SelectedViewModel != null && !ContainsViewModelRecursive(this, SelectedViewModel))
                {
                    SelectedViewModel = default;
                    SelectedIndex = -1;
                }

                NotifyCollectionReset();
            }
            finally
            {
                SetHierarchyModelSubscriptions(this, subscribe: true);
                SubscribeSource();
            }
        }

        /// <summary>
        /// Получение или создание узла иерархии.
        /// </summary>
        /// <param name="model">Модель узла.</param>
        /// <param name="existingByModel">Словарь узлов иерархии по модели.</param>
        /// <returns>Узел иерархии.</returns>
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
        /// Сборка списка узлов иерархии рекурсивно.
        /// </summary>
        /// <param name="items">Список узлов.</param>
        /// <param name="all">Список всех узлов.</param>
        /// <param name="byModel">Словарь узлов иерархии по модели.</param>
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
        /// Очистка дочерних узлов иерархии.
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
        /// Сортировка списка узлов иерархии по порядковому индексу.
        /// </summary>
        /// <param name="items">Список узлов.</param>
        private static void SortByOrder(List<(int OrderIndex, TViewModelHierarchy ViewItem)> items)
        {
            items.Sort(static (left, right) => left.OrderIndex.CompareTo(right.OrderIndex));
        }

        /// <summary>
        /// Проверка наличия узла иерархии в списке рекурсивно.
        /// </summary>
        /// <param name="items">Список узлов.</param>
        /// <param name="viewModel">Узел иерархии.</param>
        /// <returns>Признак наличия узла иерархии в списке.</returns>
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
        /// Установка или снятие подписки на модель узлов иерархии.
        /// </summary>
        /// <param name="items">Список узлов.</param>
        /// <param name="subscribe">Признак установки подписки.</param>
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

        /// <summary>
        /// Синхронизация списка моделей со списком узлов иерархии.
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
        /// Синхронизация списка моделей со списком узлов иерархии рекурсивно.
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
        /// Синхронизация списка моделей со списком узлов иерархии и обновление связей <see cref="ILotusTreeNode"/>.
        /// </summary>
        /// <param name="modelList">Список моделей.</param>
        /// <param name="viewModels">Список узлов иерархии.</param>
        /// <param name="parentViewModel">Родительский узел ViewModel.</param>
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

        #region List methods
        /// <summary>
        /// Удаление текущего элемента из списка (удаляется объект).
        /// </summary>
        public override void DeleteSelectedItem()
        {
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