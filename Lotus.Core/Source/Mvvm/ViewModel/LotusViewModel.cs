using System.ComponentModel;

namespace Lotus.Core
{
    /** \addtogroup CoreViewModel
    *@{*/
    /// <summary>
    /// Интерфейс ViewModel.
    /// </summary>
    /// <remarks>
    /// ViewModel представляет собой концепцию промежуточного элемента, который хранит ссылку на модель
    /// и дополнительно предоставляет основные параметры просмотра и управления.
    /// </remarks>
    public interface ILotusViewModel : ILotusNameable, ILotusOwnedObject
    {
        #region Properties
        /// <summary>
        /// Модель.
        /// </summary>
        /// <remarks>
        /// Ссылка на данные, которые связаны с данным элементом ViewModel.
        /// </remarks>
        object? Model { get; }

        /// <summary>
        /// Выбор элемента ViewModel.
        /// </summary>
        /// <remarks>
        /// Подразумевает выбор элемента пользователем для просмотра свойств или групповых операций.
        /// В зависимости от настроек коллекции-владельца может быть активировано для одного или нескольких элементов списка.
        /// </remarks>
        bool IsSelected { get; set; }

        /// <summary>
        /// Доступность элемента ViewModel.
        /// </summary>
        /// <remarks>
        /// Подразумевается некая логическая доступность элемента.
        /// Активировано может быть для нескольких элементов списка.
        /// </remarks>
        bool IsEnabled { get; set; }

        /// <summary>
        /// Состояние отметки элемента ViewModel.
        /// </summary>
        /// <remarks>
        /// Подразумевает выбор элемента пользователем для каких-либо действий.
        /// Активировано может быть для нескольких элементов списка.
        /// </remarks>
        bool? IsChecked { get; set; }

        /// <summary>
        /// Отображение элемента ViewModel в отдельном контексте.
        /// </summary>
        /// <remarks>
        /// Подразумевает отображение элемента в отдельном контексте.
        /// По умолчанию может быть активировано только для одного элемента списка.
        /// </remarks>
        bool IsPresented { get; set; }

        /// <summary>
        /// Статус элемента ViewModel, находящегося в режиме редактирования.
        /// </summary>
        /// <remarks>
        /// Реализация зависит от конкретной платформы.
        /// </remarks>
        bool IsEditMode { get; set; }

        /// <summary>
        /// Элемент пользовательского интерфейса, который отображает данную ViewModel.
        /// </summary>
        object? UIElement { get; set; }

        /// <summary>
        /// Контекстное меню элемента ViewModel.
        /// </summary>
        CUIContextMenu? UIContextMenu { get; }

        /// <summary>
        /// Возможность перемещать ViewModel в элементе пользовательского интерфейса.
        /// </summary>
        bool UIDraggableStatus { get; }
        #endregion

        #region Methods 
        /// <summary>
        /// Проверка возможности выбора элемента ViewModel.
        /// </summary>
        /// <returns>Статус возможности выбора.</returns>
        bool CanSelect();

        /// <summary>
        /// Установка статуса выбора без уведомления владельца (для внутренней синхронизации коллекцией).
        /// </summary>
        /// <param name="selected">Статус выбора.</param>
        /// <param name="notifyModel">Уведомлять ли модель через <see cref="ILotusModelSelected"/>.</param>
        void SetSelectedSilent(bool selected, bool notifyModel = true);

        /// <summary>
        /// Открытие контекстного меню.
        /// </summary>
        /// <param name="contextMenu">Контекстное меню.</param>
        void OpenContextMenu(object? contextMenu);
        #endregion
    }

    /// <summary>
    /// Интерфейс ViewModel с конкретным типом модели.
    /// </summary>
    /// <typeparam name="TModel">Тип модели.</typeparam>
    public interface ILotusViewModel<out TModel> : ILotusViewModel
    {
        #region Properties
        /// <summary>
        /// Модель.
        /// </summary>
        /// <remarks>
        /// Ссылка на данные, которые связаны с данным элементом ViewModel.
        /// </remarks>
        new TModel Model { get; }
        #endregion
    }

    /// <summary>
    /// Шаблон, определяющий минимальный ViewModel, который реализует основные параметры просмотра и управления.
    /// </summary>
    /// <typeparam name="TModel">Тип модели.</typeparam>
    public class ViewModel<TModel> : Nameable, ILotusViewModel<TModel>
        where TModel : class
    {
        #region Const
        /// <summary>
        /// Статус реализации модели интерфейса <see cref="ILotusNameable"/>.
        /// </summary>
        public static readonly bool IsSupportNameable = typeof(TModel).IsSupportInterface<ILotusNameable>();

        /// <summary>
        /// Статус реализации модели интерфейса <see cref="ILotusIdentifierInt"/>.
        /// </summary>
        public static readonly bool IsSupportIdentifierInt = typeof(TModel).IsSupportInterface<ILotusIdentifierInt>();

        /// <summary>
        /// Статус реализации модели интерфейса <see cref="ILotusIdentifierLong"/>.
        /// </summary>
        public static readonly bool IsSupportIdentifierLong = typeof(TModel).IsSupportInterface<ILotusIdentifierLong>();

        /// <summary>
        /// Статус реализации модели интерфейса <see cref="ILotusModelSelected"/>.
        /// </summary>
        public static readonly bool IsSupportModelSelected = typeof(TModel).IsSupportInterface<ILotusModelSelected>();

        /// <summary>
        /// Статус реализации модели интерфейса <see cref="ILotusModelEnabled"/>.
        /// </summary>
        public static readonly bool IsSupportModelEnabled = typeof(TModel).IsSupportInterface<ILotusModelEnabled>();
        #endregion

        #region Static fields
        //
        // Константы для информирования об изменении свойств
        //
        protected static readonly PropertyChangedEventArgs PropertyArgsIsSelected = new(nameof(IsSelected));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsEnabled = new(nameof(IsEnabled));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsChecked = new(nameof(IsChecked));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsPresented = new(nameof(IsPresented));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsEditMode = new(nameof(IsEditMode));
        #endregion

        #region Fields
        // Основные параметры
        protected internal ILotusOwnerObject? _owner;
        protected internal TModel _model;
        protected internal bool _isEnabled = true;
        protected internal bool _isSelected;
        protected internal bool? _isChecked;
        protected internal bool _isPresented;
        protected internal bool _isEditMode;

        // Элементы интерфейса
        protected internal object? _elementUI;
        protected internal CUIContextMenu? _contextMenuUI;
        #endregion

        #region Properties
        /// <summary>
        /// Владелец объекта.
        /// </summary>
        public ILotusOwnerObject? IOwner
        {
            get => _owner;
            set => _owner = value;
        }

        /// <summary>
        /// Модель.
        /// </summary>
        /// <remarks>
        /// Ссылка на данные, которые связаны с данным элементом ViewModel.
        /// </remarks>
        object? ILotusViewModel.Model => _model;

        /// <summary>
        /// Модель.
        /// </summary>
        /// <remarks>
        /// Ссылка на данные, которые связаны с данным элементом ViewModel.
        /// </remarks>
        public TModel Model => _model;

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

                    OnPropertyChanged(PropertyArgsIsSelected);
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

                    OnPropertyChanged(PropertyArgsIsEnabled);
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
                    OnPropertyChanged(PropertyArgsIsChecked);
                    RaiseIsCheckedChanged();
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

                    OnPropertyChanged(PropertyArgsIsPresented);
                    RaiseIsPresentedChanged();
                }
            }
        }

        /// <summary>
        /// Статус элемента ViewModel, находящегося в режиме редактирования.
        /// </summary>
        public bool IsEditMode
        {
            get => _isEditMode;
            set
            {
                if (_isEditMode != value)
                {
                    _isEditMode = value;
                    OnPropertyChanged(PropertyArgsIsEditMode);
                }
            }
        }

        /// <summary>
        /// Элемент пользовательского интерфейса, который отображает данную ViewModel.
        /// </summary>
        public object? UIElement
        {
            get => _elementUI;
            set => _elementUI = value;
        }

        /// <summary>
        /// Контекстное меню элемента ViewModel.
        /// </summary>
        public CUIContextMenu? UIContextMenu
        {
            get => _contextMenuUI;
            set => _contextMenuUI = value;
        }

        /// <summary>
        /// Возможность перемещать ViewModel в элементе пользовательского интерфейса.
        /// </summary>
        public virtual bool UIDraggableStatus => false;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <param name="name">Служебное наименование ViewModel.</param>
        public ViewModel(TModel model, string name = "")
            : base(name)
        {
            _model = model;
            SetDataContext();
        }
        #endregion

        #region System methods
        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Служебное наименование ViewModel.</returns>
        public override string ToString() => _name;
        #endregion

        #region Service methods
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
        /// Изменение статуса отображения ViewModel.
        /// Метод автоматически вызывается после установки соответствующего свойства.
        /// </summary>
        protected virtual void RaiseIsPresentedChanged()
        {
            _owner?.OnNotifyUpdated(this, IsPresented, nameof(IsPresented));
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

            OnPropertyChanged(PropertyArgsIsSelected);
        }

        /// <summary>
        /// Открытие контекстного меню.
        /// </summary>
        /// <param name="contextMenu">Контекстное меню.</param>
        public virtual void OpenContextMenu(object? contextMenu)
        {
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Установка данных.
        /// </summary>
        public virtual void SetDataContext()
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
        }

        /// <summary>
        /// Очистка данных.
        /// </summary>
        public virtual void UnsetDataContext()
        {
            if (_model is ILotusViewModelOwner viewItemOwner && ReferenceEquals(viewItemOwner.OwnerViewModel, this))
            {
                viewItemOwner.OwnerViewModel = null!;
            }
        }
        #endregion
    }
    /**@}*/
}

