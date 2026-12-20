using System;
using System.Collections;
using System.Collections.Generic;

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
    /// Данная коллекции позволяет управлять видимостью данных, обеспечивает их сортировку, группировку, фильтрацию, 
    /// позволяет выбирать данные и производить над ними операции.
    /// </remarks>
    /// <typeparam name="TViewModelHierarchy">Тип элемента ViewModel.</typeparam>
    /// <typeparam name="TModel">Тип модели.</typeparam>
    public class CollectionViewModelHierarchy<TViewModelHierarchy, TModel> : CollectionViewModel<TViewModelHierarchy, TModel>,
        ILotusCollectionViewModelHierarchy
        where TViewModelHierarchy : ILotusViewModelHierarchy
        where TModel : class
    {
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
        /// Рекурсивное создание элементов ViewModel.
        /// </summary>
        /// <param name="parent">Родительский элемент ViewModel.</param>
        /// <param name="owner">Коллекция владелец.</param>
        public static void BuildFromParent(ILotusViewModelHierarchy? parent, ILotusCollectionViewModelHierarchy owner)
        {
            if (parent?.Model is not TModel data)
            {
                return;
            }

            // 1) Проверяем в порядке приоритета
            // Если есть поддержка интерфеса для построения используем его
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
            }
            else if (data is System.Collections.IList list)
            {
                // 2) Проверяем на обобщенный список
                for (var i = 0; i < list.Count; i++)
                {
                    if (list[i] is TModel nodeData)
                    {
                        Build(nodeData, parent, owner);
                    }
                }
            }
            else if (data is System.Collections.IEnumerable enumerable)
            {
                // 3) Проверяем на обобщенное перечисление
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
        /// Рекурсивное создание элементов ViewModel.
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
        /// Рекурсивное создание элементов ViewModel.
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
        /// Получение количество выделенных элементов ViewModel включая дочерние.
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
        /// <see cref="ILotusViewModelHierarchy.Level"/> и синхронизацией дочерних коллекций моделей.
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
            ILotusViewModelHierarchy? newParent = pos == TTreeViewNodeDropPosition.Into
                ? target
                : target.IParent;

            IList targetVmList = newParent != null ? newParent.IViewModels : this;
            IList? targetModelList = GetChildModelList(newParent);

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
            if (!isCopy)
            {
                var oldParent = source.IParent;
                IList oldVmList = oldParent != null ? oldParent.IViewModels : this;
                IList? oldModelList = GetChildModelList(oldParent);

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

            // Обновляем связи и уровни вложенности у вставляемого поддерева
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
        /// </summary>
        /// <param name="parent">Родительский узел или <c>null</c> для корня коллекции.</param>
        /// <returns>Список дочерних моделей.</returns>
        protected virtual IList? GetChildModelList(ILotusViewModelHierarchy? parent)
        {
            if (parent == null)
            {
                return _source as IList;
            }

            return parent.Model as IList;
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
