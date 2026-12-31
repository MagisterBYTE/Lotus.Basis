using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Базовый класс модели элементов командной панели с поддержкой <see cref="INotifyPropertyChanged"/>.
    /// </summary>
    public abstract class LotusCommandBarElementBase : INotifyPropertyChanged
    {
        /// <inheritdoc />
        public event PropertyChangedEventHandler? PropertyChanged;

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
    }

    /// <summary>
    /// Реализация элемента команды (кнопки, переключателя, выпадающего списка, разделителя).
    /// </summary>
    public class LotusCommandItem : LotusCommandBarElementBase, ILotusCommandItem
    {
        private readonly List<ILotusCommandItem> _children = new List<ILotusCommandItem>();
        private string _title;
        private string? _inputGestureText;
        private string? _toolTip;
        private string? _iconKey;
        private bool _pinToToolBar;
        private bool _pinToQuickAccess;
        private bool _pinToContextMenu;
        private object? _commandParameter;
        private bool _isChecked;
        private bool _isVisible = true;

        /// <summary>
        /// Инициализирует новый экземпляр элемента команды.
        /// </summary>
        public LotusCommandItem(
            string id,
            string title,
            ICommand? command = null,
            string? iconKey = null,
            LotusCommandSize size = LotusCommandSize.Large,
            LotusCommandItemKind kind = LotusCommandItemKind.Button,
            int order = 0)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            _title = title;
            Command = command;
            _iconKey = iconKey;
            Size = size;
            Kind = kind;
            Order = order;
        }

        /// <summary>
        /// Создает элемент-разделитель для меню или панели инструментов.
        /// </summary>
        public static LotusCommandItem CreateSeparator(int order = 0)
        {
            return new LotusCommandItem(
                id: $"Separator_{Guid.NewGuid():N}",
                title: string.Empty,
                command: null,
                iconKey: null,
                size: LotusCommandSize.Small,
                kind: LotusCommandItemKind.Separator,
                order: order);
        }

        /// <inheritdoc />
        public string Id { get; }

        /// <inheritdoc />
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        /// <inheritdoc />
        public string? InputGestureText
        {
            get => _inputGestureText;
            set => SetProperty(ref _inputGestureText, value);
        }

        /// <inheritdoc />
        public string? ToolTip
        {
            get => _toolTip;
            set => SetProperty(ref _toolTip, value);
        }

        /// <inheritdoc />
        public string? IconKey
        {
            get => _iconKey;
            set => SetProperty(ref _iconKey, value);
        }

        /// <inheritdoc />
        public LotusCommandItemKind Kind { get; }

        /// <inheritdoc />
        public LotusCommandSize Size { get; }

        /// <inheritdoc />
        public int Order { get; }

        /// <inheritdoc />
        public bool PinToToolBar
        {
            get => _pinToToolBar;
            set => SetProperty(ref _pinToToolBar, value);
        }

        /// <inheritdoc />
        public bool PinToQuickAccess
        {
            get => _pinToQuickAccess;
            set => SetProperty(ref _pinToQuickAccess, value);
        }

        /// <inheritdoc />
        public bool PinToContextMenu
        {
            get => _pinToContextMenu;
            set => SetProperty(ref _pinToContextMenu, value);
        }

        /// <inheritdoc />
        public ICommand? Command { get; }

        /// <inheritdoc />
        public object? CommandParameter
        {
            get => _commandParameter;
            set => SetProperty(ref _commandParameter, value);
        }

        /// <inheritdoc />
        public bool IsChecked
        {
            get => _isChecked;
            set => SetProperty(ref _isChecked, value);
        }

        /// <inheritdoc />
        public bool IsVisible
        {
            get => _isVisible;
            set => SetProperty(ref _isVisible, value);
        }

        /// <inheritdoc />
        public IReadOnlyList<ILotusCommandItem> Children => _children;

        /// <summary>
        /// Добавляет дочерний пункт меню или подкоманду с учетом сортировки по <see cref="Order"/>.
        /// </summary>
        public LotusCommandItem AddChild(ILotusCommandItem child)
        {
            if (child == null)
            {
                throw new ArgumentNullException(nameof(child));
            }

            var index = _children.FindIndex(x => x.Order > child.Order);
            if (index < 0)
            {
                _children.Add(child);
            }
            else
            {
                _children.Insert(index, child);
            }

            OnPropertyChanged(nameof(Children));
            return this;
        }
    }

    /// <summary>
    /// Реализация логической группы команд на вкладке Ribbon или в классическом тулбаре.
    /// </summary>
    public class LotusCommandGroup : LotusCommandBarElementBase, ILotusCommandGroup
    {
        private string _title;
        private bool _isVisible = true;

        /// <summary>
        /// Инициализирует новый экземпляр группы команд.
        /// </summary>
        public LotusCommandGroup(string id, string title, int order = 0, string? contextDocumentType = null)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            _title = title;
            Order = order;
            ContextDocumentType = contextDocumentType;
            _isVisible = string.IsNullOrWhiteSpace(contextDocumentType);
            Items = new ObservableCollection<ILotusCommandItem>();
        }

        /// <inheritdoc />
        public string Id { get; }

        /// <inheritdoc />
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        /// <inheritdoc />
        public int Order { get; }

        /// <inheritdoc />
        public string? ContextDocumentType { get; }

        /// <inheritdoc />
        public bool IsVisible
        {
            get => _isVisible;
            set => SetProperty(ref _isVisible, value);
        }

        /// <inheritdoc />
        public ObservableCollection<ILotusCommandItem> Items { get; }

        /// <inheritdoc />
        public ILotusContextMenu BuildContextMenu(object? targetContext = null)
        {
            var menu = new LotusContextMenu($"{Id}.ContextMenu", targetContext);

            foreach (var item in Items.Where(i => i.PinToContextMenu && i.IsVisible))
            {
                menu.AddItem(item);
            }

            return menu;
        }
    }

    /// <summary>
    /// Реализация вкладки Ribbon (в классическом режиме проецируется в пункт главного меню).
    /// </summary>
    public class LotusRibbonTab : LotusCommandBarElementBase, ILotusRibbonTab
    {
        private string _title;
        private bool _isVisible;
        private bool _isSelected;

        /// <summary>
        /// Инициализирует новый экземпляр вкладки Ribbon.
        /// </summary>
        public LotusRibbonTab(string id, string title, int order = 0, string? contextDocumentType = null)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            _title = title;
            Order = order;
            ContextDocumentType = contextDocumentType;
            _isVisible = string.IsNullOrWhiteSpace(contextDocumentType);
            Groups = new ObservableCollection<ILotusCommandGroup>();
        }

        /// <inheritdoc />
        public string Id { get; }

        /// <inheritdoc />
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        /// <inheritdoc />
        public int Order { get; }

        /// <inheritdoc />
        public string? ContextDocumentType { get; }

        /// <inheritdoc />
        public bool IsVisible
        {
            get => _isVisible;
            set => SetProperty(ref _isVisible, value);
        }

        /// <inheritdoc />
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        /// <inheritdoc />
        public ObservableCollection<ILotusCommandGroup> Groups { get; }
    }

    /// <summary>
    /// Универсальная реализация сервиса командной панели, поддерживающего Ribbon, классический ToolBar и компактный режим.
    /// </summary>
    public class LotusCommandBarService : LotusCommandBarElementBase, ILotusCommandBarService
    {
        private LotusCommandBarMode _mode = LotusCommandBarMode.Ribbon;
        private string _applicationMenuTitle = "Файл";

        /// <summary>
        /// Инициализирует новый экземпляр сервиса командной панели.
        /// </summary>
        public LotusCommandBarService(LotusCommandBarMode mode = LotusCommandBarMode.Ribbon)
        {
            _mode = mode;
            ApplicationMenuItems = new ObservableCollection<ILotusCommandItem>();
            QuickAccessItems = new ObservableCollection<ILotusCommandItem>();
            RibbonTabs = new ObservableCollection<ILotusRibbonTab>();
            ToolBarGroups = new ObservableCollection<ILotusCommandGroup>();
        }
        /// 
        public LotusCommandBarMode Mode
        {
            get => _mode;
            set => SetProperty(ref _mode, value);
        }
        /// 
        public string ApplicationMenuTitle
        {
            get => _applicationMenuTitle;
            set => SetProperty(ref _applicationMenuTitle, value);
        }
        /// 
        public ObservableCollection<ILotusCommandItem> ApplicationMenuItems { get; }
        /// 
        public ObservableCollection<ILotusCommandItem> QuickAccessItems { get; }
        /// 
        public ObservableCollection<ILotusRibbonTab> RibbonTabs { get; }
        /// 
        public ObservableCollection<ILotusCommandGroup> ToolBarGroups { get; }
        /// 
        public void RegisterApplicationMenuItem(ILotusCommandItem item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }
            InsertSorted(ApplicationMenuItems, item, x => x.Order);
            if (item.PinToQuickAccess && QuickAccessItems.All(x => x.Id != item.Id))
            {
                InsertSorted(QuickAccessItems, item, x => x.Order);
            }
        }
        /// 
        public ILotusRibbonTab GetOrCreateTab(string id, string title, int order = 0, string? contextDocumentType = null)
        {
            var existing = RibbonTabs.FirstOrDefault(t => string.Equals(t.Id, id, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                return existing;
            }
            var tab = new LotusRibbonTab(id, title, order, contextDocumentType);
            InsertSorted(RibbonTabs, tab, x => x.Order);
            if (RibbonTabs.Count == 1 && tab.IsVisible)
            {
                tab.IsSelected = true;
            }
            return tab;
        }
        /// 
        public ILotusCommandGroup GetOrCreateGroup(
        string tabId,
        string groupId,
        string title,
        int order = 0,
        string? contextDocumentType = null)
        {
            var tab = GetOrCreateTab(tabId, tabId);
            var existing = tab.Groups.FirstOrDefault(g => string.Equals(g.Id, groupId, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                return existing;
            }
            var group = new LotusCommandGroup(groupId, title, order, contextDocumentType);
            InsertSorted(tab.Groups, group, x => x.Order);
            return group;
        }
        /// 
        public void RegisterCommand(string tabId, string groupId, ILotusCommandItem item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }
            var group = GetOrCreateGroup(tabId, groupId, groupId);
            if (group.Items.All(x => x.Id != item.Id))
            {
                InsertSorted(group.Items, item, x => x.Order);
            }
            if (item.PinToQuickAccess && QuickAccessItems.All(x => x.Id != item.Id))
            {
                InsertSorted(QuickAccessItems, item, x => x.Order);
            }
            if (item.PinToToolBar)
            {
                var toolBarGroup = GetOrCreateToolBarGroup(group);
                if (toolBarGroup.Items.All(x => x.Id != item.Id))
                {
                    InsertSorted(toolBarGroup.Items, item, x => x.Order);
                }
            }
        }
        /// 
        public void UpdateContext(ILotusDocument? activeDocument)
        {
            var docType = activeDocument?.DocumentType;
            foreach (var tab in RibbonTabs)
            {
                if (!string.IsNullOrWhiteSpace(tab.ContextDocumentType))
                {
                    var shouldBeVisible = string.Equals(tab.ContextDocumentType, docType, StringComparison.OrdinalIgnoreCase);
                    tab.IsVisible = shouldBeVisible;
                    if (!shouldBeVisible && tab.IsSelected)
                    {
                        tab.IsSelected = false;
                        var fallbackTab = RibbonTabs.FirstOrDefault(t => t.IsVisible);
                        if (fallbackTab != null)
                        {
                            fallbackTab.IsSelected = true;
                        }
                    }
                }
                foreach (var group in tab.Groups)
                {
                    if (!string.IsNullOrWhiteSpace(group.ContextDocumentType))
                    {
                        group.IsVisible = string.Equals(group.ContextDocumentType, docType, StringComparison.OrdinalIgnoreCase);
                    }
                }
            }
            foreach (var tbGroup in ToolBarGroups)
            {
                if (!string.IsNullOrWhiteSpace(tbGroup.ContextDocumentType))
                {
                    tbGroup.IsVisible = string.Equals(tbGroup.ContextDocumentType, docType, StringComparison.OrdinalIgnoreCase);
                }
            }
        }
        private ILotusCommandGroup GetOrCreateToolBarGroup(ILotusCommandGroup sourceGroup)
        {
            var existing = ToolBarGroups.FirstOrDefault(g => string.Equals(g.Id, sourceGroup.Id, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                return existing;
            }
            var tbGroup = new LotusCommandGroup(
            sourceGroup.Id,
            sourceGroup.Title,
            sourceGroup.Order,
            sourceGroup.ContextDocumentType);
            InsertSorted(ToolBarGroups, tbGroup, x => x.Order);
            return tbGroup;
        }
        private static void InsertSorted<T>(ObservableCollection<T> collection, T item, Func<T, int> orderSelector)
        {
            var itemOrder = orderSelector(item);
            for (var i = 0; i < collection.Count; i++)
            {
                if (orderSelector(collection[i]) > itemOrder)
                {
                    collection.Insert(i, item);
                    return;
                }
            }
            collection.Add(item);
        }
    }
}