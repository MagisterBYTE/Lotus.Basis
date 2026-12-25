using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Lotus.Core
{
    /** \addtogroup CoreTreeNode
    *@{*/
    /// <summary>
    /// Внутренняя наблюдаемая коллекция дочерних узлов, отслеживающая очистку (<see cref="ClearItems"/>) и замену (<see cref="SetItem"/>)
    /// для корректного сброса <see cref="ILotusTreeNode.IParentTreeNode"/>.
    /// </summary>
    /// <typeparam name="TNode">Тип узла дерева.</typeparam>
    internal sealed class TreeNodeChildCollection<TNode> : ObservableCollection<TNode>
        where TNode : class, ILotusTreeNode
    {
        #region Fields
        private readonly ILotusTreeNode _owner;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор.
        /// </summary>
        /// <param name="owner">Владелец коллекции.</param>
        public TreeNodeChildCollection(ILotusTreeNode owner)
        {
            _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        }
        #endregion

        #region Override methods
        /// <summary>
        /// Вставка элемента в коллекцию.
        /// </summary>
        /// <param name="index">Индекс вставки.</param>
        /// <param name="item">Элемент.</param>
        protected override void InsertItem(int index, TNode item)
        {
            ArgumentNullException.ThrowIfNull(item);

            if (item.IsAncestorOf(_owner))
            {
                throw new InvalidOperationException("Невозможно добавить предка в качестве дочернего узла (обнаружена циклическая ссылка).");
            }

            item.IParentTreeNode = _owner;
            base.InsertItem(index, item);
        }

        /// <summary>
        /// Установка элемента в коллекцию.
        /// </summary>
        /// <param name="index">Индекс установки.</param>
        /// <param name="item">Элемент.</param>
        protected override void SetItem(int index, TNode item)
        {
            ArgumentNullException.ThrowIfNull(item);

            if (item.IsAncestorOf(_owner))
            {
                throw new InvalidOperationException("Невозможно установить предка в качестве дочернего узла (обнаружена циклическая ссылка).");
            }

            var oldItem = this[index];
            if (!ReferenceEquals(oldItem, item) && ReferenceEquals(oldItem.IParentTreeNode, _owner))
            {
                oldItem.IParentTreeNode = null;
            }

            item.IParentTreeNode = _owner;
            base.SetItem(index, item);
        }

        /// <summary>
        /// Удаление элемента из коллекции.
        /// </summary>
        /// <param name="index">Индекс удаления.</param>
        protected override void RemoveItem(int index)
        {
            var oldItem = this[index];
            if (ReferenceEquals(oldItem.IParentTreeNode, _owner))
            {
                oldItem.IParentTreeNode = null;
            }

            base.RemoveItem(index);
        }

        /// <summary>
        /// Очистка коллекции.
        /// </summary>
        protected override void ClearItems()
        {
            for (var i = 0; i < Count; i++)
            {
                var item = this[i];
                if (ReferenceEquals(item.IParentTreeNode, _owner))
                {
                    item.IParentTreeNode = null;
                }
            }

            base.ClearItems();
        }
        #endregion
    }

    /// <summary>
    /// Реализация базового наблюдаемого узла дерева с поддержкой <see cref="INotifyPropertyChanged"/>.
    /// </summary>
    public class LotusTreeNodeObservable : ILotusTreeNodeView, INotifyPropertyChanged
    {
        #region Fields
        protected internal Guid _id = Guid.NewGuid();
        protected internal Guid _parentId = Guid.Empty;
        protected internal string _name = string.Empty;
        protected internal bool _isSelected;
        protected internal bool _isExpanded;
        protected internal bool? _isChecked = false;
        protected internal int _order = -1;
        protected internal ILotusTreeNode? _parentTreeNode;
        protected internal readonly ObservableCollection<LotusTreeNodeObservable> _childNodes;
        protected internal readonly Dictionary<string, object> _attributes;
        private bool _isUpdatingCheckState;
        #endregion

        #region Properties
        /// <summary>
        /// Ключ сущности.
        /// </summary>
        public Guid Id
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Идентификатор родительского узла.
        /// </summary>
        public Guid ParentId
        {
            get => _parentId;
            set
            {
                if (_parentId != value)
                {
                    _parentId = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Отображаемое имя узла (<see cref="ILotusNameable"/>).
        /// </summary>
        public string Name
        {
            get => _name;
            set
            {
                var normalized = value ?? string.Empty;
                if (_name != normalized)
                {
                    _name = normalized;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TextNode));
                }
            }
        }

        /// <summary>
        /// Текст заголовка узла (синоним <see cref="Name"/> для обратной совместимости).
        /// </summary>
        public string TextNode
        {
            get => _name;
            set => Name = value;
        }

        /// <summary>
        /// Статус выбора узла.
        /// </summary>
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Статус выбора узла флажком (с каскадным обновлением родителей и потомков).
        /// </summary>
        public bool? IsChecked
        {
            get => _isChecked;
            set
            {
                if (_isChecked == value) return;

                _isChecked = value;
                OnPropertyChanged();

                if (!_isUpdatingCheckState)
                {
                    try
                    {
                        _isUpdatingCheckState = true;
                        UpdateChildsCheckedStatus();
                        UpdateParentsCheckedStatus();
                    }
                    finally
                    {
                        _isUpdatingCheckState = false;
                    }
                }
            }
        }

        /// <summary>
        /// Статус раскрытия узла.
        /// </summary>
        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                if (_isExpanded != value)
                {
                    _isExpanded = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Порядок следования узла (индекс расположения).
        /// </summary>
        public int Order
        {
            get => _order;
            set
            {
                if (_order != value)
                {
                    _order = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Родительский узел.
        /// </summary>
        public ILotusTreeNode? IParentTreeNode
        {
            get => _parentTreeNode;
            set
            {
                if (!ReferenceEquals(_parentTreeNode, value))
                {
                    _parentTreeNode = value;
                    _parentId = value is ILotusIdentifierId<Guid> parentWithId ? parentWithId.Id : Guid.Empty;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(ParentId));
                }
            }
        }

        /// <summary>
        /// Коллекция дочерних узлов (интерфейсный доступ).
        /// </summary>
        public IEnumerable<ILotusTreeNode>? IChildNodes => _childNodes;

        /// <summary>
        /// Наблюдаемая коллекция дочерних узлов.
        /// </summary>
        public ObservableCollection<LotusTreeNodeObservable> ChildNodes => _childNodes;

        /// <summary>
        /// Набор произвольных атрибутов, связанных с данным узлом.
        /// </summary>
        public Dictionary<string, object> Attributes => _attributes;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор.
        /// </summary>
        public LotusTreeNodeObservable()
        {
            _childNodes = new TreeNodeChildCollection<LotusTreeNodeObservable>(this);
            _attributes = [];
        }
        /// <summary>
        /// Конструктор.
        /// </summary>
        /// <param name="name">Имя узла.</param>
        public LotusTreeNodeObservable(string name) : this()
        {
            Name = name ?? string.Empty;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Преобразование узла в строку.
        /// </summary>
        /// <returns>Имя узла или строковое представление базового класса, если имя не задано.</returns>
        public override string ToString()
        {
            return string.IsNullOrEmpty(_name) ? base.ToString()! : _name;
        }
        #endregion

        #region TreeNodes methods
        /// <summary>
        /// Итеративная проверка узла и его потомков на удовлетворение указанного предиката.
        /// </summary>
        /// <param name="match">Предикат проверки.</param>
        /// <returns>True, если сам узел или хотя бы один из его потомков удовлетворяет условию.</returns>
        public virtual bool CheckOne(Predicate<ILotusTreeNode?> match)
        {
            ArgumentNullException.ThrowIfNull(match);

            if (match(this))
            {
                return true;
            }

            var stack = new Stack<ILotusTreeNode>();
            var visited = new HashSet<ILotusTreeNode> { this };

            for (var i = _childNodes.Count - 1; i >= 0; i--)
            {
                stack.Push(_childNodes[i]);
            }

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                if (!visited.Add(current)) continue;

                if (match(current))
                {
                    return true;
                }

                if (current.IChildNodes != null)
                {
                    foreach (var child in current.IChildNodes)
                    {
                        if (child != null)
                        {
                            stack.Push(child);
                        }
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Установка статуса выбора флажком без запуска каскадного пересчёта родителей и потомков.
        /// </summary>
        /// <param name="isChecked">Статус выбора флажком.</param>
        public virtual void SetCheckedStatus(bool? isChecked)
        {
            if (_isChecked == isChecked) return;

            _isChecked = isChecked;
            OnPropertyChanged(nameof(IsChecked));
        }

        /// <summary>
        /// Итеративно обновляет <see cref="ILotusTreeNodeState.IsChecked"/> всех родителей текущего узла вверх по дереву.
        /// </summary>
        public virtual void UpdateParentsCheckedStatus()
        {
            var visited = new HashSet<ILotusTreeNode> { this };
            var current = _parentTreeNode;

            while (current != null && visited.Add(current))
            {
                if (current is not ILotusTreeNodeState parentState || current.IChildNodes == null)
                {
                    current = current.IParentTreeNode;
                    continue;
                }

                var hasAnyCheckedOrIndeterminate = false;
                var allChecked = true;
                var hasChildren = false;

                foreach (var child in current.IChildNodes)
                {
                    if (child is ILotusTreeNodeState childState)
                    {
                        hasChildren = true;
                        if (childState.IsChecked != false)
                        {
                            hasAnyCheckedOrIndeterminate = true;
                        }
                        if (childState.IsChecked != true)
                        {
                            allChecked = false;
                        }
                    }
                }

                if (!hasChildren)
                {
                    break;
                }

                bool? targetState = hasAnyCheckedOrIndeterminate ? (allChecked ? true : null) : false;

                if (parentState is LotusTreeNodeObservable parentObservable)
                {
                    parentObservable.SetCheckedStatus(targetState);
                }
                else
                {
                    parentState.IsChecked = targetState;
                }

                current = current.IParentTreeNode;
            }
        }

        /// <summary>
        /// Итеративно обновляет статус выбора флажком у всех дочерних узлов и их потомков.
        /// </summary>
        public virtual void UpdateChildsCheckedStatus()
        {
            if (_isChecked == null || IChildNodes == null)
            {
                return;
            }

            var stack = new Stack<ILotusTreeNode>();
            var visited = new HashSet<ILotusTreeNode> { this };

            foreach (var child in IChildNodes)
            {
                if (child != null)
                {
                    stack.Push(child);
                }
            }

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                if (!visited.Add(current)) continue;

                if (current is LotusTreeNodeObservable childObservable)
                {
                    childObservable.SetCheckedStatus(_isChecked);
                }
                else if (current is ILotusTreeNodeState childState)
                {
                    childState.IsChecked = _isChecked;
                }

                if (current.IChildNodes != null)
                {
                    foreach (var grandChild in current.IChildNodes)
                    {
                        if (grandChild != null)
                        {
                            stack.Push(grandChild);
                        }
                    }
                }
            }
        }
        #endregion

        #region Attributes methods
        /// <summary>
        /// Установить атрибут целочисленного типа.
        /// </summary>
        /// <param name="key">Ключ атрибута.</param>
        /// <param name="value">Значение атрибута.</param>
        public void SetCustomAttributeInt(string key, int value)
        {
            _attributes[key] = value;
        }

        /// <summary>
        /// Прочитать значение атрибута целочисленного типа.
        /// </summary>
        /// <param name="key">Ключ атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию, если указанный атрибут не найден.</param>
        /// <returns>Значение атрибута или значение по умолчанию.</returns>
        public int GetCustomAttributeInt(string key, int defaultValue = -1)
        {
            if (_attributes.TryGetValue(key, out var value))
            {
                return Convert.ToInt32(value);
            }

            return defaultValue;
        }
        #endregion

        #region Interface INotifyPropertyChanged
        /// <summary>
        /// Событие срабатывает ПОСЛЕ изменения свойства.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Вспомогательный метод для нотификации изменений свойства.
        /// </summary>
        /// <param name="propertyName">Имя свойства.</param>
        public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Вспомогательный метод для нотификации изменений свойства.
        /// </summary>
        /// <param name="args">Аргументы события.</param>
        public void OnPropertyChanged(PropertyChangedEventArgs args)
        {
            PropertyChanged?.Invoke(this, args);
        }
        #endregion
    }
    /**@}*/
}