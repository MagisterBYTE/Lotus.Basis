using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;


namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Режим отображения командной панели в рабочей среде.
    /// </summary>
    public enum LotusCommandBarMode
    {
        /// <summary>
        /// Современный ленточный интерфейс (Ribbon + кнопка «Файл» + панель быстрого доступа).
        /// </summary>
        Ribbon = 0,

        /// <summary>
        /// Классический интерфейс (главное меню + панель инструментов ToolBar).
        /// </summary>
        ClassicToolBar = 1,

        /// <summary>
        /// Минималистичный режим для простых просмотрщиков (только компактный тулбар).
        /// </summary>
        CompactToolBar = 2
    }

    /// <summary>
    /// Тип элемента на панели инструментов или в Ribbon.
    /// </summary>
    public enum LotusCommandItemKind
    {
        /// <summary>
        /// Обычная кнопка действия.
        /// </summary>
        Button = 0,

        /// <summary>
        /// Кнопка-переключатель (флажок / ToggleButton).
        /// </summary>
        Toggle = 1,

        /// <summary>
        /// Кнопка с выпадающим списком подкоманд (DropDown / SplitButton).
        /// </summary>
        DropDown = 2,

        /// <summary>
        /// Разделитель между элементами.
        /// </summary>
        Separator = 3
    }

    /// <summary>
    /// Предпочитаемый размер отображения кнопки.
    /// </summary>
    public enum LotusCommandSize
    {
        /// <summary>
        /// Маленькая иконка (обычно без текста в тулбаре или с текстом справа в меню/ленте).
        /// </summary>
        Small = 0,

        /// <summary>
        /// Большая кнопка с иконкой сверху и подписью снизу.
        /// </summary>
        Large = 1
    }

    /// <summary>
    /// Контракт отдельного элемента команды (кнопки, переключателя, выпадающего меню).
    /// </summary>
    public interface ILotusCommandItem : INotifyPropertyChanged
    {
        /// <summary>
        /// Уникальный идентификатор команды (например, "Project.Save", "Estimate.AddRow").
        /// </summary>
        string Id { get; }

        /// <summary>
        /// Отображаемый текст кнопки или пункта меню.
        /// </summary>
        string Title { get; set; }

        /// <summary>
        /// Текстовое представление горячей клавиши для отображения в меню и подсказках (например, "Ctrl+S").
        /// </summary>
        string? InputGestureText { get; set; }

        /// <summary>
        /// Всплывающая подсказка (описание действия).
        /// </summary>
        string? ToolTip { get; set; }

        /// <summary>
        /// Ключ иконки для резолвинга на платформе.
        /// </summary>
        string? IconKey { get; set; }

        /// <summary>
        /// Тип элемента управления.
        /// </summary>
        LotusCommandItemKind Kind { get; }

        /// <summary>
        /// Предпочитаемый размер кнопки в Ribbon.
        /// </summary>
        LotusCommandSize Size { get; }

        /// <summary>
        /// Порядок сортировки внутри группы или меню.
        /// </summary>
        int Order { get; }

        /// <summary>
        /// Признак того, что команда должна дублироваться на классической панели инструментов (ToolBar).
        /// </summary>
        bool PinToToolBar { get; set; }

        /// <summary>
        /// Признак того, что команда закреплена на панели быстрого доступа (Quick Access Toolbar).
        /// </summary>
        bool PinToQuickAccess { get; set; }

        /// <summary>
        /// Признак того, что команда включается в контекстное меню объекта/дерева при его формировании.
        /// </summary>
        bool PinToContextMenu { get; set; }

        /// <summary>
        /// Выполняемая команда.
        /// </summary>
        ICommand? Command { get; }

        /// <summary>
        /// Параметр, передаваемый в команду.
        /// </summary>
        object? CommandParameter { get; set; }

        /// <summary>
        /// Состояние нажатия (актуально для LotusCommandItemKind.Toggle).
        /// </summary>
        bool IsChecked { get; set; }

        /// <summary>
        /// Видимость элемента в интерфейсе.
        /// </summary>
        bool IsVisible { get; set; }

        /// <summary>
        /// Дочерние элементы (для выпадающих меню, SplitButton и подменю).
        /// </summary>
        IReadOnlyList<ILotusCommandItem> Children { get; }
    }

    /// <summary>
    /// Контракт логической сущности контекстного меню (заменяет устаревший CUIContextMenu).
    /// Используется для построения всплывающих меню в деревьях, таблицах, вьюпортах и на вкладках.
    /// </summary>
    public interface ILotusContextMenu : INotifyPropertyChanged
    {
        /// <summary>
        /// Уникальный идентификатор или ключ контекстного меню (опционально).
        /// </summary>
        string Id { get; }

        /// <summary>
        /// Целевой объект контекста (например, узел дерева, строка сметы или список выделенных объектов),
        /// который автоматически пробрасывается в CommandParameter пунктов меню, если у них не задан свой параметр.
        /// </summary>
        object? TargetContext { get; set; }

        /// <summary>
        /// Упорядоченная коллекция пунктов верхнего уровня контекстного меню.
        /// </summary>
        ObservableCollection<ILotusCommandItem> Items { get; }

        /// <summary>
        /// Добавляет пункт команды в контекстное меню с учетом сортировки по Order.
        /// </summary>
        ILotusContextMenu AddItem(ILotusCommandItem item);

        /// <summary>
        /// Добавляет разделитель в контекстное меню.
        /// </summary>
        ILotusContextMenu AddSeparator(int order = 0);

        /// <summary>
        /// Очищает все пункты контекстного меню.
        /// </summary>
        void Clear();
    }

    /// <summary>
    /// Контракт логической группы команд внутри вкладки Ribbon, классического тулбара или меню.
    /// </summary>
    public interface ILotusCommandGroup : INotifyPropertyChanged
    {
        /// <summary>
        /// Уникальный идентификатор группы.
        /// </summary>
        string Id { get; }

        /// <summary>
        /// Заголовок группы (например, "Файл", "Правка", "Расчеты").
        /// </summary>
        string Title { get; set; }

        /// <summary>
        /// Порядок отображения группы.
        /// </summary>
        int Order { get; }

        /// <summary>
        /// Тип документа (ILotusDocument.DocumentType), для которого группа актуальна (null — глобальная).
        /// </summary>
        string? ContextDocumentType { get; }

        /// <summary>
        /// Видимость группы.
        /// </summary>
        bool IsVisible { get; set; }

        /// <summary>
        /// Коллекция элементов команд внутри группы.
        /// </summary>
        ObservableCollection<ILotusCommandItem> Items { get; }

        /// <summary>
        /// Формирует экземпляр контекстного меню из элементов группы, у которых выставлен флаг PinToContextMenu.
        /// </summary>
        ILotusContextMenu BuildContextMenu(object? targetContext = null);
    }

    /// <summary>
    /// Контракт вкладки Ribbon (в классическом режиме проецируется в пункт главного меню).
    /// </summary>
    public interface ILotusRibbonTab : INotifyPropertyChanged
    {
        /// <summary>
        /// Уникальный идентификатор вкладки (например, "Home", "View", "EstimateTools").
        /// </summary>
        string Id { get; }

        /// <summary>
        /// Заголовок вкладки.
        /// </summary>
        string Title { get; set; }

        /// <summary>
        /// Порядок отображения вкладки слева направо.
        /// </summary>
        int Order { get; }

        /// <summary>
        /// Тип документа (ILotusDocument.DocumentType), для которого эта вкладка является контекстной.
        /// Если null — вкладка глобальная и отображается всегда.
        /// </summary>
        string? ContextDocumentType { get; }

        /// <summary>
        /// Видимость вкладки.
        /// </summary>
        bool IsVisible { get; set; }

        /// <summary>
        /// Признак того, что вкладка выбрана в данный момент.
        /// </summary>
        bool IsSelected { get; set; }

        /// <summary>
        /// Коллекция групп команд на вкладке.
        /// </summary>
        ObservableCollection<ILotusCommandGroup> Groups { get; }
    }

    /// <summary>
    /// Универсальный сервис командной панели, поддерживающий как Ribbon, так и классические Menu + ToolBar.
    /// </summary>
    public interface ILotusCommandBarService : INotifyPropertyChanged
    {
        /// <summary>
        /// Текущий режим отображения командной панели (Ribbon, ClassicToolBar или CompactToolBar).
        /// </summary>
        LotusCommandBarMode Mode { get; set; }

        /// <summary>
        /// Заголовок кнопки меню приложения в Ribbon (по умолчанию "Файл").
        /// </summary>
        string ApplicationMenuTitle { get; set; }

        /// <summary>
        /// Элементы меню приложения / кнопки «Файл» (Создать, Открыть, Сохранить, Недавние, Выход).
        /// </summary>
        ObservableCollection<ILotusCommandItem> ApplicationMenuItems { get; }

        /// <summary>
        /// Элементы панели быстрого доступа (Quick Access Toolbar в шапке Ribbon).
        /// </summary>
        ObservableCollection<ILotusCommandItem> QuickAccessItems { get; }

        /// <summary>
        /// Вкладки Ribbon (в режиме ClassicToolBar используются для построения главного меню).
        /// </summary>
        ObservableCollection<ILotusRibbonTab> RibbonTabs { get; }

        /// <summary>
        /// Группы команд для классической панели инструментов (ToolBar), сформированные из закрепленных команд.
        /// </summary>
        ObservableCollection<ILotusCommandGroup> ToolBarGroups { get; }

        /// <summary>
        /// Регистрирует команду в меню «Файл» (Application Menu).
        /// </summary>
        void RegisterApplicationMenuItem(ILotusCommandItem item);

        /// <summary>
        /// Находит или создает вкладку Ribbon (пункт главного меню) по идентификатору.
        /// </summary>
        ILotusRibbonTab GetOrCreateTab(string id, string title, int order = 0, string? contextDocumentType = null);

        /// <summary>
        /// Находит или создает группу команд на указанной вкладке.
        /// </summary>
        ILotusCommandGroup GetOrCreateGroup(string tabId, string groupId, string title, int order = 0, string? contextDocumentType = null);

        /// <summary>
        /// Регистрирует команду в указанной вкладке и группе (при наличии флагов автоматически добавляет в QAT и ToolBar).
        /// </summary>
        void RegisterCommand(string tabId, string groupId, ILotusCommandItem item);

        /// <summary>
        /// Обновляет видимость контекстных вкладок и групп при смене активного документа.
        /// </summary>
        void UpdateContext(ILotusDocument? activeDocument);
    }
}
