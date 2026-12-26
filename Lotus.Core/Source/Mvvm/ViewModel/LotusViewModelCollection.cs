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
    /// Интерфейс для определения коллекции ViewModel.
    /// </summary>
    public interface ILotusCollectionViewModel : ILotusOwnerObject
    {
        #region Properties
        //
        // ОСНОВНЫЕ ПАРАМЕТРЫ
        //
        /// <summary>
        /// Источник данных.
        /// </summary>
        object? Source { get; set; }

        /// <summary>
        /// Список элементов ViewModel.
        /// </summary>
        IList IViewModels { get; }

        /// <summary>
        /// Количество элементов ViewModel.
        /// </summary>
        int CountViewModels { get; }

        //
        // ВЫБРАННЫЙ ЭЛЕМЕНТ
        //
        /// <summary>
        /// Выбранный индекс элемента ViewModel, -1 выбора нет.
        /// </summary>
        /// <remarks>
        /// При множественном выборе индекс последнего выбранного элемента ViewModel.
        /// </remarks>
        int SelectedIndex { get; set; }

        /// <summary>
        /// Предпоследний выбранный индекс элемента ViewModel, -1 выбора нет.
        /// </summary>
        int PrevSelectedIndex { get; }

        /// <summary>
        /// Текущий выбранный элемент ViewModel.
        /// </summary>
        ILotusViewModel? ISelectedViewModel { get; set; }

        /// <summary>
        /// Текущий элемент ViewModel для отображения в отдельном контексте.
        /// </summary>
        ILotusViewModel? IPresentedViewModel { get; set; }

        //
        // ПАРАМЕТРЫ ФИЛЬТРАЦИИ
        //
        /// <summary>
        /// Статус фильтрации коллекции.
        /// </summary>
        bool IsFiltered { get; set; }

        //
        // ПАРАМЕТРЫ СОРТИРОВКИ
        //
        /// <summary>
        /// Статус сортировки коллекции.
        /// </summary>
        bool IsSorted { get; set; }

        /// <summary>
        /// Статус сортировки коллекции по возрастанию.
        /// </summary>
        bool IsAscendingSorted { get; set; }

        //
        // МНОЖЕСТВЕННЫЙ ВЫБОР
        //
        /// <summary>
        /// Возможность выбора нескольких элементов ViewModel.
        /// </summary>
        bool IsMultiSelected { get; set; }

        /// <summary>
        /// Режим выбора нескольких элементов ViewModel (первый раз выделение, второй раз снятие выделения).
        /// </summary>
        bool ModeSelectAddRemove { get; set; }

        /// <summary>
        /// При множественном выборе всегда должен быть выбран хотя бы один элемент.
        /// </summary>
        bool AlwaysSelectedItem { get; set; }

        /// <summary>
        /// Режим включения отмены выделения элемента ViewModel.
        /// </summary>
        /// <remarks>
        /// При его включении будет вызваться метод элемента <see cref="ILotusModelSelected.SetModelSelected(ILotusViewModel, bool)"/>.
        /// Это может не понадобиться, если, например, режим визуального реагирования как у кнопки.
        /// </remarks>
        bool IsEnabledUnselectingItem { get; set; }

        /// <summary>
        /// Список текущих выбранных элементов ViewModel.
        /// </summary>
        IReadOnlyList<ILotusViewModel> ISelectedViewModels { get; }

        /// <summary>
        /// Количество выбранных элементов ViewModel.
        /// </summary>
        int CountSelectedViewModels { get; }
        #endregion

        #region Methods 
        /// <summary>
        /// Создание конкретной ViewModel для указанной модели.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <returns>ViewModel.</returns>
        ILotusViewModel CreateViewModel(object model);

        /// <summary>
        /// Переустановка источника данных.
        /// </summary>
        void ResetSource();

        /// <summary>
        /// Выбор одного элемента ViewModel (со сбросом выделения остальных элементов).
        /// </summary>
        /// <param name="viewModel">Выбираемый элемент ViewModel.</param>
        void SelectSingle(ILotusViewModel? viewModel);

        /// <summary>
        /// Переключение статуса выделения элемента ViewModel (накопительный выбор / Ctrl+Click).
        /// </summary>
        /// <param name="viewModel">Элемент ViewModel.</param>
        void ToggleSelection(ILotusViewModel viewModel);

        /// <summary>
        /// Выделение диапазона элементов от якорного до указанного элемента (Shift+Click).
        /// </summary>
        /// <param name="targetViewModel">Конечный элемент диапазона.</param>
        /// <param name="keepExisting">Сохранять ли ранее выделенные элементы вне диапазона.</param>
        void SelectRange(ILotusViewModel targetViewModel, bool keepExisting = false);

        /// <summary>
        /// Выделение всех доступных элементов ViewModel.
        /// </summary>
        void SelectAll();

        /// <summary>
        /// Выключение выбора всех элементов ViewModel кроме исключаемого.
        /// </summary>
        /// <param name="exclude">Исключаемый элемент ViewModel.</param>
        void UnsetAllSelected(ILotusViewModel? exclude);

        /// <summary>
        /// Выключение презентации всех элементов ViewModel кроме исключаемого.
        /// </summary>
        /// <param name="exclude">Исключаемый элемент ViewModel.</param>
        /// <param name="parameters">Параметры контекста исключения.</param>
        void UnsetAllPresent(ILotusViewModel? exclude, CParameters? parameters = null);

        /// <summary>
        /// Дублирование выбранных элементов ViewModel.
        /// </summary>
        void DuplicateSelectedItems();

        /// <summary>
        /// Удаление выбранных элементов ViewModel.
        /// </summary>
        void DeleteSelectedItems();

        /// <summary>
        /// Перемещение выбранных элементов ViewModel назад (вверх).
        /// </summary>
        void MoveSelectedBackward();

        /// <summary>
        /// Перемещение выбранных элементов ViewModel вперёд (вниз).
        /// </summary>
        void MoveSelectedForward();
        #endregion
    }

    /// <summary>
    /// Шаблон коллекции для элементов ViewModel, поддерживающий просмотр, фильтрацию, сортировку и выбор элементов.
    /// </summary>
    /// <remarks>
    /// Данная коллекция позволяет управлять видимостью данных, обеспечивает их сортировку, группировку, фильтрацию, 
    /// позволяет выбирать данные и производить над ними операции.
    /// </remarks>
    /// <typeparam name="TViewModel">Тип элемента ViewModel.</typeparam>
    /// <typeparam name="TModel">Тип модели.</typeparam>
    public class CollectionViewModel<TViewModel, TModel> : ListArray<TViewModel>, ILotusNameable, ILotusCollectionViewModel, IDisposable
        where TViewModel : class, ILotusViewModel
        where TModel : class
    {
        #region Inner types
        /// <summary>
        /// Компаратор для сортировки элементов ViewModel по возрастанию.
        /// </summary>
        protected sealed class ComparerAscending : IComparer<TViewModel>
        {
            /// <summary>
            /// Глобальный экземпляр.
            /// </summary>
            public static readonly ComparerAscending Instance = new();

            /// <summary>
            /// Сравнение элементов ViewModel по возрастанию.
            /// </summary>
            /// <param name="x">Первый объект.</param>
            /// <param name="y">Второй объект.</param>
            /// <returns>Статус сравнения.</returns>
            public int Compare(TViewModel? x, TViewModel? y)
            {
                return CompareOfAscending(x, y);
            }
        }

        /// <summary>
        /// Компаратор для сортировки элементов ViewModel по убыванию.
        /// </summary>
        protected sealed class ComparerDescending : IComparer<TViewModel>
        {
            /// <summary>
            /// Глобальный экземпляр.
            /// </summary>
            public static readonly ComparerDescending Instance = new();

            /// <summary>
            /// Сравнение элементов ViewModel по убыванию.
            /// </summary>
            /// <param name="x">Первый объект.</param>
            /// <param name="y">Второй объект.</param>
            /// <returns>Статус сравнения.</returns>
            public int Compare(TViewModel? x, TViewModel? y)
            {
                return -CompareOfAscending(x, y);
            }
        }
        #endregion

        #region Const
        /// <summary>
        /// Статус реализации типом интерфейса <see cref="ILotusNameable"/>.
        /// </summary>
        public static readonly bool IsSupportNameable = typeof(TModel).IsSupportInterface<ILotusNameable>();

        /// <summary>
        /// Статус реализации типом интерфейса <see cref="ILotusIdentifierInt"/>.
        /// </summary>
        public static readonly bool IsSupportIdentifierInt = typeof(TModel).IsSupportInterface<ILotusIdentifierInt>();

        /// <summary>
        /// Статус реализации типом интерфейса <see cref="ILotusModelSelected"/>.
        /// </summary>
        public static readonly bool IsSupportModelSelected = typeof(TModel).IsSupportInterface<ILotusModelSelected>();

        /// <summary>
        /// Статус реализации типом интерфейса <see cref="ILotusModelEnabled"/>.
        /// </summary>
        public static readonly bool IsSupportModelEnabled = typeof(TModel).IsSupportInterface<ILotusModelEnabled>();
        #endregion

        #region Static fields
        //
        // Константы для информирования об изменении свойств
        //
        // Идентификация
        protected static readonly PropertyChangedEventArgs PropertyArgsName = new(nameof(Name));
        protected static readonly PropertyChangedEventArgs PropertyArgsSelectedViewModel = new(nameof(SelectedViewModel));
        protected static readonly PropertyChangedEventArgs PropertyArgsPresentedViewModel = new(nameof(PresentedViewModel));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsFiltered = new(nameof(IsFiltered));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsSorted = new(nameof(IsSorted));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsAscendingSorted = new(nameof(IsAscendingSorted));

        // Множественный выбор
        protected static readonly PropertyChangedEventArgs PropertyArgsIsMultiSelected = new(nameof(IsMultiSelected));
        protected static readonly PropertyChangedEventArgs PropertyArgsModeSelectAddRemove = new(nameof(ModeSelectAddRemove));
        protected static readonly PropertyChangedEventArgs PropertyArgsAlwaysSelectedItem = new(nameof(AlwaysSelectedItem));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsEnabledUnselectingItem = new(nameof(IsEnabledUnselectingItem));
        protected static readonly PropertyChangedEventArgs PropertyArgsCountSelectedViewModels = new(nameof(CountSelectedViewModels));
        #endregion

        #region Static methods
        /// <summary>
        /// Сравнение элементов ViewModel по возрастанию.
        /// </summary>
        /// <param name="left">Первый объект.</param>
        /// <param name="right">Второй объект.</param>
        /// <returns>Статус сравнения.</returns>
        public static int CompareOfAscending(TViewModel? left, TViewModel? right)
        {
            if (ReferenceEquals(left, right)) return 0;
            if (left is null) return 1;
            if (right is null) return -1;

            if (left.Model is TModel leftModel && right.Model is TModel rightModel)
            {
                if (leftModel is IComparable<TModel> comparableModel)
                {
                    return comparableModel.CompareTo(rightModel);
                }
            }

            if (left is IComparable leftComparable)
            {
                return leftComparable.CompareTo(right);
            }

            return 0;
        }
        #endregion

        #region Fields
        // Основные параметры
        protected internal string _name = string.Empty;
        protected internal object? _source;
        protected internal INotifyCollectionChanged? _subscribedSource;

        // Выбранный элемент
        protected internal int _selectedIndex = -1;
        protected internal int _prevSelectedIndex = -1;
        protected internal TViewModel? _selectedViewModel;
        protected internal TViewModel? _presentedViewModel;

        // Параметры фильтрации
        protected internal bool _isFiltered;
        protected internal Predicate<TModel?>? _filter;

        // Параметры сортировки
        protected internal bool _isSorted;
        protected internal bool _isAscendingSorted;

        // Множественный выбор
        protected internal bool _isMultiSelected;
        protected internal bool _modeSelectAddRemove = true;
        protected internal bool _alwaysSelectedItem;
        protected internal bool _isEnabledUnselectingItem = true;
        protected internal readonly ListArray<TModel> _selectedItems = new();
        protected internal readonly List<TViewModel> _selectedViewModels = new();
        protected internal TViewModel? _selectionAnchorViewModel;
        protected internal bool _isUpdatingSelection;
        #endregion

        #region Events
        //
        // СОБЫТИЯ
        //
        /// <summary>
        /// Событие для нотификации об изменении текущего выбранного элемента.
        /// </summary>
        public event Action? OnCurrentItemChanged;

        /// <summary>
        /// Событие для нотификации об изменении индекса выбранного элемента. Аргумент - индекс выбранного элемента.
        /// </summary>
        public event Action<int>? OnSelectedIndexChanged;

        /// <summary>
        /// Событие для нотификации о добавлении элемента к списку выделенных (после добавления). Аргумент - индекс (позиция) добавляемого элемента.
        /// </summary>
        public event Action<int>? OnSelectionAddItem;

        /// <summary>
        /// Событие для нотификации об удалении элемента из списка выделенных (после удаления). Аргумент - индекс (позиция) удаляемого элемента.
        /// </summary>
        public event Action<int>? OnSelectionRemovedItem;

        /// <summary>
        /// Событие для нотификации об изменении списка выделенных элементов.
        /// </summary>
        public event Action? OnSelectionChanged;

        /// <summary>
        /// Событие для нотификации о выборе элемента.
        /// </summary>
        /// <remarks>
        /// В основном применяется (должно применяться) для служебных целей.
        /// </remarks>
        public event Action<TViewModel>? OnSelectedItem;

        /// <summary>
        /// Событие для нотификации об активации элемента.
        /// </summary>
        /// <remarks>
        /// В основном применяется (должно применяться) для служебных целей.
        /// </remarks>
        public event Action<TViewModel>? OnActivatedItem;
        #endregion

        #region Properties
        //
        // ОСНОВНЫЕ ПАРАМЕТРЫ
        //
        /// <summary>
        /// Наименование коллекции.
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
        /// Источник данных.
        /// </summary>
        public object? Source
        {
            get => _source;
            set
            {
                if (!ReferenceEquals(_source, value))
                {
                    UnsubscribeSource();
                    _source = value;
                    ResetSource();
                }
            }
        }

        /// <summary>
        /// Список элементов ViewModel.
        /// </summary>
        public IList IViewModels => this;

        /// <summary>
        /// Количество элементов ViewModel.
        /// </summary>
        public int CountViewModels => _count;

        //
        // ВЫБРАННЫЙ ЭЛЕМЕНТ
        //
        /// <summary>
        /// Выбранный индекс элемента ViewModel, -1 выбора нет.
        /// </summary>
        /// <remarks>
        /// При множественном выборе индекс последнего выбранного элемента ViewModel.
        /// </remarks>
        public int SelectedIndex
        {
            get => _selectedIndex;
            set => SetSelectedItem(value);
        }

        /// <summary>
        /// Предпоследний выбранный индекс элемента ViewModel, -1 выбора нет.
        /// </summary>
        public int PrevSelectedIndex => _prevSelectedIndex;

        /// <summary>
        /// Текущий выбранный элемент ViewModel.
        /// </summary>
        public ILotusViewModel? ISelectedViewModel
        {
            get => _selectedViewModel;
            set => SelectedViewModel = value is TViewModel typed ? typed : default;
        }

        /// <summary>
        /// Текущий выбранный элемент ViewModel.
        /// </summary>
        public TViewModel? SelectedViewModel
        {
            get => _selectedViewModel;
            set
            {
                if (!ReferenceEquals(_selectedViewModel, value))
                {
                    _selectedViewModel = value;
                    NotifyPropertyChanged(PropertyArgsSelectedViewModel);
                }
            }
        }

        /// <summary>
        /// Текущий элемент ViewModel для отображения в отдельном контексте.
        /// </summary>
        public ILotusViewModel? IPresentedViewModel
        {
            get => _presentedViewModel;
            set => PresentedViewModel = value is TViewModel typed ? typed : default;
        }

        /// <summary>
        /// Текущий элемент ViewModel для отображения в отдельном контексте.
        /// </summary>
        public TViewModel? PresentedViewModel
        {
            get => _presentedViewModel;
            set
            {
                if (!ReferenceEquals(_presentedViewModel, value))
                {
                    _presentedViewModel = value;
                    NotifyPropertyChanged(PropertyArgsPresentedViewModel);
                }
            }
        }

        //
        // ПАРАМЕТРЫ ФИЛЬТРАЦИИ
        //
        /// <summary>
        /// Статус фильтрации коллекции.
        /// </summary>
        public bool IsFiltered
        {
            get => _isFiltered;
            set
            {
                if (_isFiltered != value)
                {
                    _isFiltered = value;
                    NotifyPropertyChanged(PropertyArgsIsFiltered);
                    RaiseIsFilteredChanged();
                }
            }
        }

        /// <summary>
        /// Функтор, осуществляющий фильтрацию данных.
        /// </summary>
        public Predicate<TModel?>? Filter
        {
            get => _filter;
            set
            {
                if (_filter != value)
                {
                    _filter = value;
                    _isFiltered = _filter != null;
                    NotifyPropertyChanged(PropertyArgsIsFiltered);
                    ResetSource();
                }
            }
        }

        //
        // ПАРАМЕТРЫ СОРТИРОВКИ
        //
        /// <summary>
        /// Статус сортировки коллекции.
        /// </summary>
        public bool IsSorted
        {
            get => _isSorted;
            set
            {
                if (_isSorted != value)
                {
                    _isSorted = value;
                    NotifyPropertyChanged(PropertyArgsIsSorted);
                }
            }
        }

        /// <summary>
        /// Статус сортировки коллекции по возрастанию.
        /// </summary>
        public bool IsAscendingSorted
        {
            get => _isAscendingSorted;
            set
            {
                if (_isAscendingSorted != value)
                {
                    _isAscendingSorted = value;
                    NotifyPropertyChanged(PropertyArgsIsAscendingSorted);
                }
            }
        }

        //
        // МНОЖЕСТВЕННЫЙ ВЫБОР
        //
        /// <summary>
        /// Возможность выбора нескольких элементов ViewModel.
        /// </summary>
        public bool IsMultiSelected
        {
            get => _isMultiSelected;
            set
            {
                if (_isMultiSelected != value)
                {
                    _isMultiSelected = value;
                    if (!_isMultiSelected && _selectedViewModels.Count > 1)
                    {
                        var keep = _selectedViewModel ?? _selectedViewModels[_selectedViewModels.Count - 1];
                        SelectSingle(keep);
                    }

                    NotifyPropertyChanged(PropertyArgsIsMultiSelected);
                }
            }
        }

        /// <summary>
        /// Режим выбора нескольких элементов ViewModel (первый раз выделение, второй раз снятие выделения).
        /// </summary>
        public bool ModeSelectAddRemove
        {
            get => _modeSelectAddRemove;
            set
            {
                if (_modeSelectAddRemove != value)
                {
                    _modeSelectAddRemove = value;
                    NotifyPropertyChanged(PropertyArgsModeSelectAddRemove);
                }
            }
        }

        /// <summary>
        /// При множественном выборе всегда должен быть выбран хотя бы один элемент.
        /// </summary>
        public bool AlwaysSelectedItem
        {
            get => _alwaysSelectedItem;
            set
            {
                if (_alwaysSelectedItem != value)
                {
                    _alwaysSelectedItem = value;
                    NotifyPropertyChanged(PropertyArgsAlwaysSelectedItem);
                }
            }
        }

        /// <summary>
        /// Режим включения отмены выделения элемента.
        /// </summary>
        /// <remarks>
        /// При его включении будет вызваться метод элемента <see cref="ILotusModelSelected.SetModelSelected(ILotusViewModel, bool)"/>.
        /// Это может не понадобиться, если, например, режим визуального реагирования как у кнопки.
        /// </remarks>
        public bool IsEnabledUnselectingItem
        {
            get => _isEnabledUnselectingItem;
            set
            {
                if (_isEnabledUnselectingItem != value)
                {
                    _isEnabledUnselectingItem = value;
                    NotifyPropertyChanged(PropertyArgsIsEnabledUnselectingItem);
                }
            }
        }

        /// <summary>
        /// Список текущих выбранных элементов ViewModel.
        /// </summary>
        public IReadOnlyList<ILotusViewModel> ISelectedViewModels => (IReadOnlyList<ILotusViewModel>)_selectedViewModels;

        /// <summary>
        /// Список текущих выбранных элементов ViewModel.
        /// </summary>
        public IReadOnlyList<TViewModel> SelectedViewModels => _selectedViewModels;

        /// <summary>
        /// Список текущих выбранных моделей.
        /// </summary>
        public ListArray<TModel> SelectedModels => _selectedItems;

        /// <summary>
        /// Количество выбранных элементов ViewModel.
        /// </summary>
        public int CountSelectedViewModels => _selectedViewModels.Count;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public CollectionViewModel()
            : this(string.Empty)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="name">Имя коллекции.</param>
        public CollectionViewModel(string name)
        {
            _name = name;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="name">Имя коллекции.</param>
        /// <param name="source">Источник данных.</param>
        public CollectionViewModel(string name, object? source)
        {
            _name = name;
            _source = source;
            ResetSource();
        }
        #endregion

        #region System methods
        /// <summary>
        /// Получение копии объекта.
        /// </summary>
        /// <returns>Копия объекта.</returns>
        public virtual object Clone()
        {
            var clone = new CollectionViewModel<TViewModel, TModel>(_name);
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
                UnsubscribeSource();
                _selectedViewModels.Clear();
                _selectedItems.Clear();
                _selectionAnchorViewModel = default;
            }
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Изменение имени коллекции.
        /// Метод автоматически вызывается после установки соответствующего свойства.
        /// </summary>
        protected virtual void RaiseNameChanged()
        {
        }

        /// <summary>
        /// Изменение статуса фильтрации коллекции.
        /// Метод автоматически вызывается после установки соответствующего свойства.
        /// </summary>
        protected virtual void RaiseIsFilteredChanged()
        {
            if (_filter != null)
            {
                ResetSource();
            }
        }

        /// <summary>
        /// Подписка на изменение источника данных.
        /// </summary>
        protected void SubscribeSource()
        {
            UnsubscribeSource();
            if (_source is INotifyCollectionChanged collectionChanged)
            {
                _subscribedSource = collectionChanged;
                _subscribedSource.CollectionChanged += OnCollectionChangedHandler;
            }
        }

        /// <summary>
        /// Отписка от изменения источника данных.
        /// </summary>
        protected void UnsubscribeSource()
        {
            if (_subscribedSource != null)
            {
                _subscribedSource.CollectionChanged -= OnCollectionChangedHandler;
                _subscribedSource = null;
            }
        }

        /// <summary>
        /// Получение отсортированного по возрастанию списка индексов выделенных элементов.
        /// </summary>
        /// <returns>Список индексов выделенных элементов.</returns>
        protected List<int> GetSortedSelectedIndices()
        {
            var indices = new List<int>(_selectedViewModels.Count);
            for (var i = 0; i < _selectedViewModels.Count; i++)
            {
                var idx = IndexOf(_selectedViewModels[i]);
                if (idx >= 0)
                {
                    indices.Add(idx);
                }
            }

            indices.Sort();
            return indices;
        }

        /// <summary>
        /// Внутреннее снятие выделения со всех элементов, кроме исключаемого, без генерации внешних событий.
        /// </summary>
        /// <param name="exclude">Исключаемый элемент.</param>
        protected virtual void UnsetAllSelectedInternal(TViewModel? exclude)
        {
            for (var i = 0; i < _selectedViewModels.Count; i++)
            {
                var item = _selectedViewModels[i];
                if (item != null && !ReferenceEquals(item, exclude))
                {
                    item.SetSelectedSilent(false, _isEnabledUnselectingItem);
                }
            }
        }

        /// <summary>
        /// Синхронизация состояния выделения коллекции при прямом изменении <see cref="ILotusViewModel.IsSelected"/> у элемента.
        /// </summary>
        /// <param name="viewModel">Изменённый элемент ViewModel.</param>
        /// <param name="isSelected">Новое состояние выбора.</param>
        protected virtual void SyncSelectionFromViewModel(TViewModel viewModel, bool isSelected)
        {
            _isUpdatingSelection = true;
            try
            {
                if (isSelected)
                {
                    if (!_isMultiSelected)
                    {
                        UnsetAllSelectedInternal(viewModel);
                        _selectedViewModels.Clear();
                        _selectedItems.Clear();
                    }

                    if (!_selectedViewModels.Contains(viewModel))
                    {
                        _selectedViewModels.Add(viewModel);
                        if (viewModel.Model is TModel model && !_selectedItems.Contains(model))
                        {
                            _selectedItems.Add(model);
                        }
                    }

                    var index = IndexOf(viewModel);
                    _prevSelectedIndex = _selectedIndex;
                    _selectedIndex = index;
                    _selectionAnchorViewModel = viewModel;
                    SelectedViewModel = viewModel;

                    NotifyPropertyChanged(PropertyArgsCountSelectedViewModels);
                    OnSelectedIndexChanged?.Invoke(_selectedIndex);
                    OnCurrentItemChanged?.Invoke();
                    OnSelectedItem?.Invoke(viewModel);
                    if (index >= 0)
                    {
                        OnSelectionAddItem?.Invoke(index);
                    }
                    OnSelectionChanged?.Invoke();
                }
                else
                {
                    var removedIndex = IndexOf(viewModel);
                    _selectedViewModels.Remove(viewModel);
                    if (viewModel.Model is TModel model)
                    {
                        _selectedItems.Remove(model);
                    }

                    if (ReferenceEquals(_selectedViewModel, viewModel))
                    {
                        var next = _selectedViewModels.Count > 0 ? _selectedViewModels[_selectedViewModels.Count - 1] : default;
                        _prevSelectedIndex = _selectedIndex;
                        _selectedIndex = next != null ? IndexOf(next) : -1;
                        SelectedViewModel = next;

                        OnSelectedIndexChanged?.Invoke(_selectedIndex);
                        OnCurrentItemChanged?.Invoke();
                    }

                    NotifyPropertyChanged(PropertyArgsCountSelectedViewModels);
                    if (removedIndex >= 0)
                    {
                        OnSelectionRemovedItem?.Invoke(removedIndex);
                    }
                    OnSelectionChanged?.Invoke();
                }
            }
            finally
            {
                _isUpdatingSelection = false;
            }
        }
        #endregion

        #region ILotusCollectionViewModel methods
        /// <summary>
        /// Создание конкретной ViewModel для указанной модели.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <returns>ViewModel.</returns>
        public virtual ILotusViewModel CreateViewModel(object model)
        {
            throw new NotImplementedException("CreateViewModel must be implemented.");
        }

        /// <summary>
        /// Выбор одного элемента ViewModel (со сбросом выделения остальных элементов).
        /// </summary>
        /// <param name="viewModel">Выбираемый элемент ViewModel.</param>
        public virtual void SelectSingle(ILotusViewModel? viewModel)
        {
            if (viewModel == null)
            {
                Unselect();
                return;
            }

            if (viewModel is not TViewModel typed || !typed.CanSelect())
            {
                return;
            }

            var index = IndexOf(typed);
            if (index < 0)
            {
                return;
            }

            _isUpdatingSelection = true;
            try
            {
                UnsetAllSelectedInternal(typed);
                _selectedViewModels.Clear();
                _selectedItems.Clear();

                typed.SetSelectedSilent(true, true);
                _selectedViewModels.Add(typed);
                if (typed.Model is TModel model)
                {
                    _selectedItems.Add(model);
                }

                _prevSelectedIndex = _selectedIndex;
                _selectedIndex = index;
                _selectionAnchorViewModel = typed;
                SelectedViewModel = typed;

                NotifyPropertyChanged(PropertyArgsCountSelectedViewModels);
                OnSelectedIndexChanged?.Invoke(_selectedIndex);
                OnCurrentItemChanged?.Invoke();
                OnSelectedItem?.Invoke(typed);
                OnSelectionAddItem?.Invoke(index);
                OnSelectionChanged?.Invoke();
            }
            finally
            {
                _isUpdatingSelection = false;
            }
        }

        /// <summary>
        /// Переключение статуса выделения элемента ViewModel (накопительный выбор / Ctrl+Click).
        /// </summary>
        /// <param name="viewModel">Элемент ViewModel.</param>
        public virtual void ToggleSelection(ILotusViewModel viewModel)
        {
            if (viewModel is not TViewModel typed)
            {
                return;
            }

            var index = IndexOf(typed);
            if (index < 0)
            {
                return;
            }

            SetSelectedItem(index);
        }

        /// <summary>
        /// Выделение диапазона элементов от якорного до указанного элемента (Shift+Click).
        /// </summary>
        /// <param name="targetViewModel">Конечный элемент диапазона.</param>
        /// <param name="keepExisting">Сохранять ли ранее выделенные элементы вне диапазона.</param>
        public virtual void SelectRange(ILotusViewModel targetViewModel, bool keepExisting = false)
        {
            if (!_isMultiSelected || targetViewModel is not TViewModel target)
            {
                SelectSingle(targetViewModel);
                return;
            }

            var endIdx = IndexOf(target);
            if (endIdx < 0 || !target.CanSelect())
            {
                return;
            }

            var anchor = _selectionAnchorViewModel ?? _selectedViewModel ?? target;
            var startIdx = IndexOf(anchor);
            if (startIdx < 0)
            {
                startIdx = endIdx;
            }

            var minIdx = Math.Min(startIdx, endIdx);
            var maxIdx = Math.Max(startIdx, endIdx);

            _isUpdatingSelection = true;
            try
            {
                if (!keepExisting)
                {
                    UnsetAllSelectedInternal(null);
                    _selectedViewModels.Clear();
                    _selectedItems.Clear();
                }

                for (var i = minIdx; i <= maxIdx; i++)
                {
                    var item = _arrayOfItems[i];
                    if (item == null || !item.CanSelect())
                    {
                        continue;
                    }

                    item.SetSelectedSilent(true, true);
                    if (!_selectedViewModels.Contains(item))
                    {
                        _selectedViewModels.Add(item);
                        if (item.Model is TModel model && !_selectedItems.Contains(model))
                        {
                            _selectedItems.Add(model);
                        }
                    }
                }

                if (_selectionAnchorViewModel == null)
                {
                    _selectionAnchorViewModel = anchor;
                }

                _prevSelectedIndex = _selectedIndex;
                _selectedIndex = endIdx;
                SelectedViewModel = target;

                NotifyPropertyChanged(PropertyArgsCountSelectedViewModels);
                OnSelectedIndexChanged?.Invoke(_selectedIndex);
                OnCurrentItemChanged?.Invoke();
                OnSelectedItem?.Invoke(target);
                OnSelectionChanged?.Invoke();
            }
            finally
            {
                _isUpdatingSelection = false;
            }
        }

        /// <summary>
        /// Выделение всех доступных элементов ViewModel.
        /// </summary>
        public virtual void SelectAll()
        {
            if (!_isMultiSelected)
            {
                return;
            }

            _isUpdatingSelection = true;
            try
            {
                var changed = false;
                for (var i = 0; i < _count; i++)
                {
                    var item = _arrayOfItems[i];
                    if (item == null || !item.CanSelect())
                    {
                        continue;
                    }

                    if (!item.IsSelected)
                    {
                        item.SetSelectedSilent(true, true);
                        changed = true;
                    }

                    if (!_selectedViewModels.Contains(item))
                    {
                        _selectedViewModels.Add(item);
                        changed = true;
                    }

                    if (item.Model is TModel model && !_selectedItems.Contains(model))
                    {
                        _selectedItems.Add(model);
                    }
                }

                if (_selectedViewModel == null && _selectedViewModels.Count > 0)
                {
                    var last = _selectedViewModels[_selectedViewModels.Count - 1];
                    _selectedIndex = IndexOf(last);
                    _selectionAnchorViewModel ??= _selectedViewModels[0];
                    SelectedViewModel = last;
                    OnSelectedIndexChanged?.Invoke(_selectedIndex);
                    OnCurrentItemChanged?.Invoke();
                }

                if (changed)
                {
                    NotifyPropertyChanged(PropertyArgsCountSelectedViewModels);
                    OnSelectionChanged?.Invoke();
                }
            }
            finally
            {
                _isUpdatingSelection = false;
            }
        }

        /// <summary>
        /// Выключение выбора всех элементов ViewModel кроме исключаемого.
        /// </summary>
        /// <param name="exclude">Исключаемый элемент ViewModel.</param>
        public virtual void UnsetAllSelected(ILotusViewModel? exclude)
        {
            if (_alwaysSelectedItem && exclude == null && _count > 0)
            {
                return;
            }

            _isUpdatingSelection = true;
            try
            {
                for (var i = 0; i < _count; i++)
                {
                    var item = _arrayOfItems[i];
                    if (item != null && !ReferenceEquals(item, exclude))
                    {
                        item.SetSelectedSilent(false, _isEnabledUnselectingItem);
                    }
                }

                _selectedViewModels.Clear();
                _selectedItems.Clear();

                if (exclude is TViewModel typed && Contains(typed))
                {
                    typed.SetSelectedSilent(true, true);
                    _selectedViewModels.Add(typed);
                    if (typed.Model is TModel model)
                    {
                        _selectedItems.Add(model);
                    }

                    _prevSelectedIndex = _selectedIndex;
                    _selectedIndex = IndexOf(typed);
                    _selectionAnchorViewModel = typed;
                    SelectedViewModel = typed;
                }
                else
                {
                    _prevSelectedIndex = _selectedIndex;
                    _selectedIndex = -1;
                    _selectionAnchorViewModel = default;
                    SelectedViewModel = default;
                }

                NotifyPropertyChanged(PropertyArgsCountSelectedViewModels);
                OnSelectedIndexChanged?.Invoke(_selectedIndex);
                OnCurrentItemChanged?.Invoke();
                OnSelectionChanged?.Invoke();
            }
            finally
            {
                _isUpdatingSelection = false;
            }
        }

        /// <summary>
        /// Выключение презентации всех элементов ViewModel кроме исключаемого.
        /// </summary>
        /// <param name="exclude">Исключаемый элемент ViewModel.</param>
        /// <param name="parameters">Параметры контекста исключения.</param>
        public virtual void UnsetAllPresent(ILotusViewModel? exclude, CParameters? parameters = null)
        {
            var presentType = parameters?.GetValueOfType<Type>();

            for (var i = 0; i < _count; i++)
            {
                var item = _arrayOfItems[i];
                if (item == null || ReferenceEquals(item, exclude))
                {
                    continue;
                }

                if (presentType == null || presentType.IsInstanceOfType(item) || (item.Model != null && presentType.IsInstanceOfType(item.Model)))
                {
                    item.IsPresented = false;
                }
            }

            PresentedViewModel = exclude is TViewModel typed ? typed : default;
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
            if (ownedObject is TViewModel viewModel)
            {
                if (ownedObject.IOwner != null && !ReferenceEquals(ownedObject.IOwner, this))
                {
                    ownedObject.IOwner.DetachOwnedObject(ownedObject, add);
                }

                viewModel.IOwner = this;
                if (add)
                {
                    Add(viewModel);
                }

                if (viewModel.IsSelected && !_selectedViewModels.Contains(viewModel))
                {
                    SyncSelectionFromViewModel(viewModel, true);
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
            if (ownedObject is TViewModel viewModel)
            {
                if (viewModel.IsSelected || _selectedViewModels.Contains(viewModel))
                {
                    _isUpdatingSelection = true;
                    try
                    {
                        viewModel.SetSelectedSilent(false, _isEnabledUnselectingItem);
                    }
                    finally
                    {
                        _isUpdatingSelection = false;
                    }

                    SyncSelectionFromViewModel(viewModel, false);
                }

                ownedObject.IOwner = null;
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
        /// Обновление связей для зависимых объектов.
        /// </summary>
        public virtual void UpdateOwnedObjects()
        {
            for (var i = 0; i < _count; i++)
            {
                if (_arrayOfItems[i] != null)
                {
                    _arrayOfItems[i]!.IOwner = this;
                }
            }
        }

        /// <summary>
        /// Информирование данного объекта о начале изменения данных указанного объекта.
        /// </summary>
        /// <param name="ownedObject">Зависимый объект.</param>
        /// <param name="data">Объект, данные которого будут меняться.</param>
        /// <param name="dataName">Имя данных.</param>
        /// <returns>Статус разрешения/согласования изменения данных.</returns>
        public virtual bool OnNotifyUpdating(ILotusOwnedObject ownedObject, object? data, string dataName)
        {
            if (!_isUpdatingSelection &&
                dataName == nameof(ILotusViewModel.IsSelected) &&
                ownedObject is TViewModel viewModel &&
                data is bool isSelected &&
                !isSelected)
            {
                if (_alwaysSelectedItem && _selectedViewModels.Count <= 1 && _selectedViewModels.Contains(viewModel))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Информирование данного объекта об окончании изменения данных указанного объекта.
        /// </summary>
        /// <param name="ownedObject">Зависимый объект.</param>
        /// <param name="data">Объект, данные которого изменились.</param>
        /// <param name="dataName">Имя данных.</param>
        public virtual void OnNotifyUpdated(ILotusOwnedObject ownedObject, object? data, string dataName)
        {
            if (_isUpdatingSelection || dataName != nameof(ILotusViewModel.IsSelected))
            {
                return;
            }

            if (ownedObject is TViewModel viewModel && data is bool isSelected)
            {
                SyncSelectionFromViewModel(viewModel, isSelected);
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Инициализация коллекции посредством указанного обобщённого списка.
        /// </summary>
        /// <param name="list">Обобщенный список.</param>
        protected virtual void CreateFromList(IList list)
        {
            if (_count > 0)
            {
                Clear();
            }

            _isReadOnly = list.IsReadOnly;
            _isFixedSize = list.IsFixedSize;

            var useFilter = _filter != null && _isFiltered;

            for (var i = 0; i < list.Count; i++)
            {
                if (list[i] is TModel model)
                {
                    if (useFilter && !_filter!(model))
                    {
                        continue;
                    }

                    var viewModel = (TViewModel)CreateViewModel(model);
                    viewModel.IOwner = this;

                    if (model is ILotusViewModelOwner viewItemOwner)
                    {
                        viewItemOwner.OwnerViewModel = viewModel;
                    }

                    Add(viewModel);
                }
            }
        }

        /// <summary>
        /// Переустановка источника данных.
        /// </summary>
        public virtual void ResetSource()
        {
            _selectedIndex = -1;
            _prevSelectedIndex = -1;
            _selectedViewModels.Clear();
            _selectedItems.Clear();
            _selectionAnchorViewModel = default;
            SelectedViewModel = default;
            NotifyPropertyChanged(PropertyArgsCountSelectedViewModels);

            if (_source == null)
            {
                if (_count > 0)
                {
                    Clear();
                }

                _isReadOnly = false;
                _isFixedSize = false;
                UnsubscribeSource();
                return;
            }

            if (_source is IList list)
            {
                CreateFromList(list);
            }

            SubscribeSource();
        }

        /// <summary>
        /// Сортировка списка по возрастанию.
        /// </summary>
        public override void SortAscending()
        {
            Sort(ComparerAscending.Instance);
            if (_selectedViewModel != null)
            {
                _selectedIndex = IndexOf(_selectedViewModel);
            }
        }

        /// <summary>
        /// Сортировка списка по убыванию.
        /// </summary>
        public override void SortDescending()
        {
            Sort(ComparerDescending.Instance);
            if (_selectedViewModel != null)
            {
                _selectedIndex = IndexOf(_selectedViewModel);
            }
        }

        /// <summary>
        /// Генерация события изменения индекса выбранного элемента.
        /// </summary>
        protected virtual void RaiseSelectedIndexChanged()
        {
            OnSelectedIndexChanged?.Invoke(_selectedIndex);
        }

        /// <summary>
        /// Генерация события изменения текущего выбранного элемента.
        /// </summary>
        protected virtual void RaiseCurrentItemChanged()
        {
            OnCurrentItemChanged?.Invoke();
        }

        /// <summary>
        /// Генерация события изменения состава выделенных элементов.
        /// </summary>
        protected virtual void RaiseSelectionChanged()
        {
            OnSelectionChanged?.Invoke();
        }

        /// <summary>
        /// Сброс выделения списка.
        /// </summary>
        public void Unselect()
        {
            if (_alwaysSelectedItem && _count > 0)
            {
                return;
            }

            if (_selectedIndex == -1 && _selectedViewModels.Count == 0 && _selectedViewModel == null)
            {
                return;
            }

            _isUpdatingSelection = true;
            try
            {
                UnsetAllSelectedInternal(null);
                _selectedViewModels.Clear();
                _selectedItems.Clear();
                _selectionAnchorViewModel = default;

                _prevSelectedIndex = _selectedIndex;
                _selectedIndex = -1;
                SelectedViewModel = default;

                NotifyPropertyChanged(PropertyArgsCountSelectedViewModels);
                OnSelectedIndexChanged?.Invoke(_selectedIndex);
                OnCurrentItemChanged?.Invoke();
                OnSelectionChanged?.Invoke();
            }
            finally
            {
                _isUpdatingSelection = false;
            }
        }
        #endregion

        #region List methods
        /// <summary>
        /// Активация элемента списка.
        /// </summary>
        /// <param name="item">Элемент списка.</param>
        internal void ActivatedItemDirect(ILotusModelSelected item)
        {
            for (var i = 0; i < Count; i++)
            {
                if (_arrayOfItems[i] != null && Equals(_arrayOfItems[i]!.Model, item))
                {
                    SetSelectedItem(i);
                    OnActivatedItem?.Invoke(_arrayOfItems[i]!);
                    break;
                }
            }
        }

        /// <summary>
        /// Установка выбранного элемента (в режиме мультивыделения работает как накопительный переключатель).
        /// </summary>
        /// <param name="index">Индекс выбранного элемента.</param>
        internal void SetSelectedItem(int index)
        {
            if (index < 0)
            {
                Unselect();
                return;
            }

            if (index >= Count)
            {
                return;
            }

            var currentVm = _arrayOfItems[index];
            if (currentVm == null || !currentVm.CanSelect())
            {
                return;
            }

            _isUpdatingSelection = true;
            try
            {
                if (!_isMultiSelected)
                {
                    if (_selectedIndex == index && currentVm.IsSelected)
                    {
                        return;
                    }

                    UnsetAllSelectedInternal(currentVm);
                    _selectedViewModels.Clear();
                    _selectedItems.Clear();

                    currentVm.SetSelectedSilent(true, true);
                    _selectedViewModels.Add(currentVm);
                    if (currentVm.Model is TModel singleModel)
                    {
                        _selectedItems.Add(singleModel);
                    }

                    _prevSelectedIndex = _selectedIndex;
                    _selectedIndex = index;
                    _selectionAnchorViewModel = currentVm;
                    SelectedViewModel = currentVm;

                    NotifyPropertyChanged(PropertyArgsCountSelectedViewModels);
                    OnSelectedIndexChanged?.Invoke(_selectedIndex);
                    OnCurrentItemChanged?.Invoke();
                    OnSelectedItem?.Invoke(currentVm);
                    OnSelectionAddItem?.Invoke(index);
                    OnSelectionChanged?.Invoke();
                    return;
                }

                // Режим множественного выделения (накопительный клик: если нет — добавить, если есть — удалить)
                var alreadySelected = _selectedViewModels.Contains(currentVm);
                if (alreadySelected)
                {
                    if (_modeSelectAddRemove)
                    {
                        if (!_alwaysSelectedItem || _selectedViewModels.Count > 1)
                        {
                            currentVm.SetSelectedSilent(false, _isEnabledUnselectingItem);
                            _selectedViewModels.Remove(currentVm);
                            if (currentVm.Model is TModel typedModel)
                            {
                                _selectedItems.Remove(typedModel);
                            }

                            if (ReferenceEquals(_selectedViewModel, currentVm))
                            {
                                var next = _selectedViewModels.Count > 0
                                    ? _selectedViewModels[_selectedViewModels.Count - 1]
                                    : default;
                                _prevSelectedIndex = _selectedIndex;
                                _selectedIndex = next != null ? IndexOf(next) : -1;
                                SelectedViewModel = next;

                                OnSelectedIndexChanged?.Invoke(_selectedIndex);
                                OnCurrentItemChanged?.Invoke();
                            }

                            NotifyPropertyChanged(PropertyArgsCountSelectedViewModels);
                            OnSelectionRemovedItem?.Invoke(index);
                            OnSelectionChanged?.Invoke();
                        }
                        else
                        {
#if UNITY_EDITOR
                            UnityEngine.Debug.Log("At least one element must be selected");
#else
                            XLogger.LogInfo("At least one element must be selected");
#endif
                        }
                    }
                }
                else
                {
                    currentVm.SetSelectedSilent(true, true);
                    _selectedViewModels.Add(currentVm);
                    if (currentVm.Model is TModel typedModel && !_selectedItems.Contains(typedModel))
                    {
                        _selectedItems.Add(typedModel);
                    }

                    _prevSelectedIndex = _selectedIndex;
                    _selectedIndex = index;
                    _selectionAnchorViewModel = currentVm;
                    SelectedViewModel = currentVm;

                    NotifyPropertyChanged(PropertyArgsCountSelectedViewModels);
                    OnSelectedIndexChanged?.Invoke(_selectedIndex);
                    OnCurrentItemChanged?.Invoke();
                    OnSelectedItem?.Invoke(currentVm);
                    OnSelectionAddItem?.Invoke(index);
                    OnSelectionChanged?.Invoke();
                }
            }
            finally
            {
                _isUpdatingSelection = false;
            }
        }

        /// <summary>
        /// Дублирование текущего элемента и добавление элемента в список элементов.
        /// </summary>
        public virtual void DuplicateSelectedItem()
        {
            if (_selectedIndex != -1 && _selectedIndex < Count)
            {
                var current = _arrayOfItems[_selectedIndex];
                if (current?.Model is ILotusDuplicate<TModel> duplicatable)
                {
                    var duplicatedModel = duplicatable.Duplicate();
                    if (_source is IList sourceList && !sourceList.IsReadOnly)
                    {
                        sourceList.Insert(_selectedIndex + 1, duplicatedModel);
                    }
                    else
                    {
                        var vm = (TViewModel)CreateViewModel(duplicatedModel);
                        vm.IOwner = this;
                        Insert(_selectedIndex + 1, vm);
                    }
                }
            }
        }

        /// <summary>
        /// Дублирование всех выбранных элементов (или текущего элемента при одиночном выборе).
        /// </summary>
        public virtual void DuplicateSelectedItems()
        {
            if (_selectedViewModels.Count <= 1)
            {
                DuplicateSelectedItem();
                return;
            }

            var indices = GetSortedSelectedIndices();
            var insertedOffset = 0;

            for (var i = 0; i < indices.Count; i++)
            {
                var currentIndex = indices[i] + insertedOffset;
                if (currentIndex < 0 || currentIndex >= Count)
                {
                    continue;
                }

                var current = _arrayOfItems[currentIndex];
                if (current?.Model is ILotusDuplicate<TModel> duplicatable)
                {
                    var duplicatedModel = duplicatable.Duplicate();
                    if (_source is IList sourceList && !sourceList.IsReadOnly)
                    {
                        sourceList.Insert(currentIndex + 1, duplicatedModel);
                    }
                    else
                    {
                        var vm = (TViewModel)CreateViewModel(duplicatedModel);
                        vm.IOwner = this;
                        Insert(currentIndex + 1, vm);
                    }

                    insertedOffset++;
                }
            }
        }

        /// <summary>
        /// Удаление текущего элемента из списка (удаляется объект).
        /// </summary>
        public virtual void DeleteSelectedItem()
        {
            if (_selectedIndex != -1 && _selectedIndex < Count)
            {
                var indexToRemove = _selectedIndex;
                var vmToRemove = _arrayOfItems[indexToRemove];
                if (vmToRemove != null)
                {
                    DetachOwnedObject(vmToRemove, true);
                }
                else
                {
                    SelectedIndex = -1;
                    RemoveAt(indexToRemove);
                }
            }
        }

        /// <summary>
        /// Удаление всех выбранных элементов из списка.
        /// </summary>
        public virtual void DeleteSelectedItems()
        {
            if (_selectedViewModels.Count == 0)
            {
                DeleteSelectedItem();
                return;
            }

            var toDelete = new List<TViewModel>(_selectedViewModels);
            for (var i = 0; i < toDelete.Count; i++)
            {
                var vm = toDelete[i];
                if (vm == null)
                {
                    continue;
                }

                if (_source is IList sourceList && !sourceList.IsReadOnly && vm.Model != null && sourceList.Contains(vm.Model))
                {
                    DetachOwnedObject(vm, false);
                    sourceList.Remove(vm.Model);
                }
                else
                {
                    DetachOwnedObject(vm, true);
                }
            }
        }

        /// <summary>
        /// Перемещение выбранных элементов назад (вверх).
        /// </summary>
        public virtual void MoveSelectedBackward()
        {
            if (!_isMultiSelected || _selectedViewModels.Count <= 1)
            {
                if (SelectedViewModel != null && _selectedIndex > 0)
                {
                    var targetIndex = _selectedIndex - 1;
                    MoveUp(_selectedIndex);
                    _prevSelectedIndex = _selectedIndex;
                    _selectedIndex = targetIndex;
                    OnSelectedIndexChanged?.Invoke(_selectedIndex);
                }

                return;
            }

            var indices = GetSortedSelectedIndices();
            if (indices.Count == 0 || indices[0] <= 0)
            {
                return;
            }

            for (var i = 0; i < indices.Count; i++)
            {
                MoveUp(indices[i]);
            }

            if (_selectedViewModel != null)
            {
                _prevSelectedIndex = _selectedIndex;
                _selectedIndex = IndexOf(_selectedViewModel);
                OnSelectedIndexChanged?.Invoke(_selectedIndex);
            }
        }

        /// <summary>
        /// Перемещение выбранных элементов вперёд (вниз).
        /// </summary>
        public virtual void MoveSelectedForward()
        {
            if (!_isMultiSelected || _selectedViewModels.Count <= 1)
            {
                if (SelectedViewModel != null && _selectedIndex >= 0 && _selectedIndex < Count - 1)
                {
                    var targetIndex = _selectedIndex + 1;
                    MoveDown(_selectedIndex);
                    _prevSelectedIndex = _selectedIndex;
                    _selectedIndex = targetIndex;
                    OnSelectedIndexChanged?.Invoke(_selectedIndex);
                }

                return;
            }

            var indices = GetSortedSelectedIndices();
            if (indices.Count == 0 || indices[indices.Count - 1] >= Count - 1)
            {
                return;
            }

            for (var i = indices.Count - 1; i >= 0; i--)
            {
                MoveDown(indices[i]);
            }

            if (_selectedViewModel != null)
            {
                _prevSelectedIndex = _selectedIndex;
                _selectedIndex = IndexOf(_selectedViewModel);
                OnSelectedIndexChanged?.Invoke(_selectedIndex);
            }
        }

        /// <summary>
        /// Служебный метод.
        /// </summary>
        /// <returns>Список выделенных индексов.</returns>
        public string GetSelectedIndexes()
        {
            var result = "{" + _selectedViewModels.Count + "} ";
            for (var i = 0; i < _selectedViewModels.Count; i++)
            {
                var idx = IndexOf(_selectedViewModels[i]);
                if (idx >= 0)
                {
                    result += idx + "; ";
                }
            }

            return result;
        }
        #endregion

        #region Event handler methods
        /// <summary>
        /// Обработчик события изменения данных источника привязки.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="args">Аргументы события.</param>
        protected virtual void OnCollectionChangedHandler(object? sender, NotifyCollectionChangedEventArgs args)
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
                                var viewModel = (TViewModel)CreateViewModel(model);
                                viewModel.IOwner = this;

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

                case NotifyCollectionChangedAction.Move:
                    if (args.OldStartingIndex >= 0 && args.NewStartingIndex >= 0)
                    {
                        Move(args.OldStartingIndex, args.NewStartingIndex);
                        if (_selectedViewModel != null)
                        {
                            _selectedIndex = IndexOf(_selectedViewModel);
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
                                    DetachOwnedObject(viewModel, true);
                                }
                                else
                                {
                                    _selectedItems.Remove(model);
                                }
                            }
                        }
                    }
                    break;

                case NotifyCollectionChangedAction.Replace:
                    if (args.OldStartingIndex >= 0 && args.NewItems != null && args.NewItems.Count > 0)
                    {
                        for (var i = 0; i < args.NewItems.Count; i++)
                        {
                            var idx = args.OldStartingIndex + i;
                            if (idx < Count && args.NewItems[i] is TModel newModel)
                            {
                                var oldVm = _arrayOfItems[idx];
                                if (oldVm != null)
                                {
                                    DetachOwnedObject(oldVm, false);
                                }

                                var viewModel = (TViewModel)CreateViewModel(newModel);
                                viewModel.IOwner = this;
                                this[idx] = viewModel;
                            }
                        }
                    }
                    break;

                case NotifyCollectionChangedAction.Reset:
                    ResetSource();
                    break;
            }
        }
        #endregion
    }
    /**@}*/
}
