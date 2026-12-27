using System;
using System.Collections;
using System.Collections.Generic;

using Lotus.Core.Serialization;

namespace Lotus.Core
{
    /** \addtogroup CoreViewModel
    *@{*/
    /// <summary>
    /// Класс, инкапсулирующий элемент контекстного меню.
    /// </summary>
    public class CUIContextMenuItem : ILotusNameable, ILotusDuplicate<CUIContextMenuItem>
    {
        #region Fields
        /// <summary>
        /// Имя элемента меню.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Элемент отображения.
        /// </summary>
        public ILotusViewModel? ViewModel;

        /// <summary>
        /// Обработчик события основного действия.
        /// </summary>
        public Action<ILotusViewModel>? OnAction;

        /// <summary>
        /// Дополнительный обработчик события после основного действия.
        /// </summary>
        public Action<ILotusViewModel>? OnAfterAction;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public CUIContextMenuItem()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="viewModel">Элемент отображения.</param>
        public CUIContextMenuItem(ILotusViewModel? viewModel)
            : this(viewModel, string.Empty, null, null)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="viewModel">Элемент отображения.</param>
        /// <param name="name">Имя элемента меню.</param>
        public CUIContextMenuItem(ILotusViewModel? viewModel, string name)
            : this(viewModel, name, null, null)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="name">Имя элемента меню.</param>
        /// <param name="onAction">Обработчик события основного действия.</param>
        public CUIContextMenuItem(string name, Action<ILotusViewModel>? onAction)
            : this(null, name, onAction, null)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="viewModel">Элемент отображения.</param>
        /// <param name="name">Имя элемента меню.</param>
        /// <param name="onAction">Обработчик события основного действия.</param>
        public CUIContextMenuItem(ILotusViewModel? viewModel, string name, Action<ILotusViewModel>? onAction)
            : this(viewModel, name, onAction, null)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="viewModel">Элемент отображения.</param>
        /// <param name="name">Имя элемента меню.</param>
        /// <param name="onAction">Обработчик события основного действия.</param>
        /// <param name="onAfterAction">Дополнительный обработчик события после основного действия.</param>
        public CUIContextMenuItem(ILotusViewModel? viewModel, string name, Action<ILotusViewModel>? onAction,
            Action<ILotusViewModel>? onAfterAction)
        {
            ViewModel = viewModel;
            Name = name;
            OnAction = onAction;
            OnAfterAction = onAfterAction;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Выполнение действия пункта меню для указанной или привязанной ViewModel.
        /// </summary>
        /// <param name="targetViewModel">Целевая ViewModel (если null, используется привязанная ViewModel).</param>
        public virtual void Execute(ILotusViewModel? targetViewModel = null)
        {
            var target = targetViewModel ?? ViewModel;
            if (target == null)
            {
                return;
            }

            OnAction?.Invoke(target);
            OnAfterAction?.Invoke(target);
        }
        #endregion

        #region ILotusDuplicate methods
        /// <summary>
        /// Получение дубликата объекта.
        /// </summary>
        /// <param name="parameters">Параметры дублирования объекта.</param>
        /// <returns>Дубликат объекта.</returns>
        public virtual CUIContextMenuItem Duplicate(CParameters? parameters = null)
        {
            return new CUIContextMenuItem
            {
                Name = Name,
                ViewModel = ViewModel,
                OnAction = OnAction,
                OnAfterAction = OnAfterAction
            };
        }
        #endregion
    }

    /// <summary>
    /// Класс, инкапсулирующий контекстное меню.
    /// </summary>
    public class CUIContextMenu
    {
        #region Static fields
        /// <summary>
        /// Элемент меню — загрузить объект из файла.
        /// </summary>
        public static readonly CUIContextMenuItem Load = new("Загрузить...", OnLoadItemClick);

        /// <summary>
        /// Элемент меню — сохранить объект в файл.
        /// </summary>
        public static readonly CUIContextMenuItem Save = new("Сохранить...", OnSaveItemClick);

        /// <summary>
        /// Элемент меню — удалить объект.
        /// </summary>
        public static readonly CUIContextMenuItem Remove = new("Удалить", OnRemoveItemClick);

        /// <summary>
        /// Элемент меню — дублировать объект.
        /// </summary>
        public static readonly CUIContextMenuItem Duplicate = new("Дублировать", OnDuplicateItemClick);

        /// <summary>
        /// Элемент меню — переместить объект вверх.
        /// </summary>
        public static readonly CUIContextMenuItem MoveUp = new("Переместить вверх", OnMoveUpItemClick);

        /// <summary>
        /// Элемент меню — переместить объект вниз.
        /// </summary>
        public static readonly CUIContextMenuItem MoveDown = new("Переместить вниз", OnMoveDownItemClick);

        /// <summary>
        /// Элемент меню — не учитывать объект в расчетах.
        /// </summary>
        public static readonly CUIContextMenuItem NotCalculation = new("Не учитывать в расчетах", OnNotCalculationItemClick);
        #endregion

        #region Static methods
        /// <summary>
        /// Получение списка целевых элементов ViewModel с учётом режима мультивыделения коллекции-владельца.
        /// </summary>
        /// <param name="viewModel">Инициирующий элемент ViewModel.</param>
        /// <returns>Список элементов ViewModel для выполнения группового действия.</returns>
        public static List<ILotusViewModel> GetTargetViewModels(ILotusViewModel? viewModel)
        {
            if (viewModel == null)
            {
                return new List<ILotusViewModel>(0);
            }

            if (viewModel.IOwner is ILotusCollectionViewModel collectionVm &&
                collectionVm.IsMultiSelected &&
                collectionVm.CountSelectedViewModels > 1 &&
                viewModel.IsSelected)
            {
                var selected = collectionVm.ISelectedViewModels;
                var result = new List<ILotusViewModel>(selected.Count);
                for (var i = 0; i < selected.Count; i++)
                {
                    result.Add(selected[i]);
                }

                return result;
            }

            return new List<ILotusViewModel>(1) { viewModel };
        }

        /// <summary>
        /// Проверка, применяется ли групповая операция коллекции-владельца.
        /// </summary>
        /// <param name="viewModel">Инициирующий элемент ViewModel.</param>
        /// <param name="collectionVm">Коллекция-владелец.</param>
        /// <returns>Статус групповой операции.</returns>
        private static bool IsGroupCollectionOperation(ILotusViewModel viewModel, out ILotusCollectionViewModel collectionVm)
        {
            if (viewModel.IOwner is ILotusCollectionViewModel collection &&
                collection.IsMultiSelected &&
                collection.CountSelectedViewModels > 1 &&
                viewModel.IsSelected)
            {
                collectionVm = collection;
                return true;
            }

            collectionVm = null!;
            return false;
        }

        /// <summary>
        /// Обработка события загрузки объекта из файла.
        /// </summary>
        /// <param name="viewModel">Элемент отображения.</param>
        protected static void OnLoadItemClick(ILotusViewModel? viewModel)
        {
            if (viewModel?.Model == null)
            {
                return;
            }

            var fileName = XFileDialog.Open();
            if (!string.IsNullOrEmpty(fileName) && fileName.IsExists())
            {
                // Уведомляем о начале загрузки
                if (viewModel.Model is ILotusBeforeLoad beforeLoad)
                {
                    beforeLoad.OnBeforeLoad(null);
                }

                SerializationDispatcher.PopulateFromFile(viewModel.Model, fileName);

                if (viewModel.Model is ILotusOwnerObject ownerObject)
                {
                    ownerObject.UpdateOwnedObjects();
                }

                // Уведомляем об окончании загрузки
                if (viewModel.Model is ILotusAfterLoad afterLoad)
                {
                    afterLoad.OnAfterLoad(null);
                }
            }
        }

        /// <summary>
        /// Обработка события сохранения объекта в файл.
        /// </summary>
        /// <param name="viewModel">Элемент отображения.</param>
        protected static void OnSaveItemClick(ILotusViewModel? viewModel)
        {
            if (viewModel?.Model == null)
            {
                return;
            }

            var fileName = XFileDialog.Save();
            if (!string.IsNullOrEmpty(fileName))
            {
                // Уведомляем о начале сохранения 
                if (viewModel.Model is ILotusBeforeSave beforeSave)
                {
                    beforeSave.OnBeforeSave(null);
                }

                SerializationDispatcher.SaveToFile(fileName, viewModel.Model);

                // Уведомляем об окончании сохранения 
                if (viewModel.Model is ILotusAfterSave afterSave)
                {
                    afterSave.OnAfterSave(null);
                }
            }
        }

        /// <summary>
        /// Обработка события удаления объекта (или всех выбранных объектов).
        /// </summary>
        /// <param name="viewModel">Элемент отображения.</param>
        protected static void OnRemoveItemClick(ILotusViewModel? viewModel)
        {
            if (viewModel == null)
            {
                return;
            }

            var targets = GetTargetViewModels(viewModel);
            for (var i = 0; i < targets.Count; i++)
            {
                var target = targets[i];

                // Удаляем с отображения
                if (target.IOwner is ILotusOwnerObject owner)
                {
                    owner.DetachOwnedObject(target, true);
                }
                else if (target.IOwner is IList list && list.Contains(target))
                {
                    list.Remove(target);
                }

                // Удаляем реальные данные
                if (target.Model is ILotusOwnedObject ownedModel && ownedModel.IOwner != null)
                {
                    ownedModel.IOwner.DetachOwnedObject(ownedModel, true);
                }
            }
        }

        /// <summary>
        /// Обработка события дублирования объекта (или всех выбранных объектов).
        /// </summary>
        /// <param name="viewModel">Элемент отображения.</param>
        protected static void OnDuplicateItemClick(ILotusViewModel? viewModel)
        {
            if (viewModel?.Model == null)
            {
                return;
            }

            if (IsGroupCollectionOperation(viewModel, out var collectionVm))
            {
                collectionVm.DuplicateSelectedItems();
                return;
            }

            var duplicatedModel = DuplicateModel(viewModel.Model);
            if (duplicatedModel == null)
            {
                return;
            }

            if (viewModel.IOwner is ILotusCollectionViewModel singleCollectionVm)
            {
                var duplicatedVm = singleCollectionVm.CreateViewModel(duplicatedModel);
                duplicatedVm.IOwner = singleCollectionVm;

                var list = singleCollectionVm.IViewModels;
                var index = list.IndexOf(viewModel);
                if (index >= 0 && index < list.Count - 1)
                {
                    list.Insert(index + 1, duplicatedVm);
                }
                else
                {
                    list.Add(duplicatedVm);
                }
            }
        }

        /// <summary>
        /// Обработка события перемещения объекта (или выбранных объектов) вверх.
        /// </summary>
        /// <param name="viewModel">Элемент отображения.</param>
        protected static void OnMoveUpItemClick(ILotusViewModel? viewModel)
        {
            if (viewModel == null)
            {
                return;
            }

            if (IsGroupCollectionOperation(viewModel, out var collectionVm))
            {
                collectionVm.MoveSelectedBackward();
                return;
            }

            if (viewModel.IOwner is IList list)
            {
                var index = list.IndexOf(viewModel);
                if (index > 0)
                {
                    list.MoveObjectUp(index);
                }
            }
        }

        /// <summary>
        /// Обработка события перемещения объекта (или выбранных объектов) вниз.
        /// </summary>
        /// <param name="viewModel">Элемент отображения.</param>
        protected static void OnMoveDownItemClick(ILotusViewModel? viewModel)
        {
            if (viewModel == null)
            {
                return;
            }

            if (IsGroupCollectionOperation(viewModel, out var collectionVm))
            {
                collectionVm.MoveSelectedForward();
                return;
            }

            if (viewModel.IOwner is IList list)
            {
                var index = list.IndexOf(viewModel);
                if (index > -1 && index < list.Count - 1)
                {
                    list.MoveObjectDown(index);
                }
            }
        }

        /// <summary>
        /// Обработка события смены статуса учета объекта (или выбранных объектов) в расчетах.
        /// </summary>
        /// <param name="viewModel">Элемент отображения.</param>
        protected static void OnNotCalculationItemClick(ILotusViewModel? viewModel)
        {
            if (viewModel == null)
            {
                return;
            }

            var targets = GetTargetViewModels(viewModel);
            var targetState = viewModel.Model is ILotusNotCalculation primary
                ? !primary.NotCalculation
                : true;

            for (var i = 0; i < targets.Count; i++)
            {
                if (targets[i].Model is ILotusNotCalculation calculation)
                {
                    calculation.NotCalculation = targetState;
                }
            }
        }

        /// <summary>
        /// Получение дубликата модели, если она поддерживает <see cref="ILotusDuplicate{TType}"/>.
        /// </summary>
        /// <param name="model">Модель.</param>
        /// <returns>Дубликат модели или null.</returns>
        private static object? DuplicateModel(object model)
        {
            var interfaces = model.GetType().GetInterfaces();
            for (var i = 0; i < interfaces.Length; i++)
            {
                var iface = interfaces[i];
                if (iface.IsGenericType && iface.GetGenericTypeDefinition() == typeof(ILotusDuplicate<>))
                {
                    var method = iface.GetMethod(nameof(ILotusDuplicate<object>.Duplicate), [typeof(CParameters)]);
                    return method?.Invoke(model, [null]);
                }
            }

            return null;
        }
        #endregion

        #region Fields
        /// <summary>
        /// Элемент отображения.
        /// </summary>
        public ILotusViewModel? ViewModel;

        /// <summary>
        /// Статус создания элементов меню.
        /// </summary>
        public bool? IsCreatedItems;

        /// <summary>
        /// Набор элементов меню.
        /// </summary>
        public List<CUIContextMenuItem> Items;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public CUIContextMenu()
            : this(null, null)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="viewModel">Элемент отображения.</param>
        public CUIContextMenu(ILotusViewModel? viewModel)
            : this(viewModel, null)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="viewModel">Элемент отображения.</param>
        /// <param name="items">Набор элементов меню.</param>
        public CUIContextMenu(ILotusViewModel? viewModel, params CUIContextMenuItem[]? items)
        {
            ViewModel = viewModel;
            Items = items != null && items.Length > 0
                ? new List<CUIContextMenuItem>(items)
                : new List<CUIContextMenuItem>();
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Добавление элемента меню.
        /// </summary>
        /// <param name="menuItem">Элемент меню.</param>
        public void AddItem(CUIContextMenuItem menuItem)
        {
            Items.Add(menuItem);
        }

        /// <summary>
        /// Добавление элементов меню.
        /// </summary>
        /// <param name="items">Набор элементов меню.</param>
        public void AddItem(params CUIContextMenuItem[] items)
        {
            Items.AddRange(items);
        }

        /// <summary>
        /// Добавление элемента меню.
        /// </summary>
        /// <param name="name">Имя элемента меню.</param>
        /// <param name="onAction">Обработчик события основного действия.</param>
        public virtual void AddItem(string name, Action<ILotusViewModel> onAction)
        {
            Items.Add(new CUIContextMenuItem(ViewModel, name, onAction));
        }

        /// <summary>
        /// Добавление элемента меню.
        /// </summary>
        /// <param name="name">Имя элемента меню.</param>
        /// <param name="onAction">Обработчик события основного действия.</param>
        /// <param name="onAfterAction">Дополнительный обработчик события после основного действия.</param>
        public virtual void AddItem(string name, Action<ILotusViewModel> onAction, Action<ILotusViewModel> onAfterAction)
        {
            Items.Add(new CUIContextMenuItem(ViewModel, name, onAction, onAfterAction));
        }

        /// <summary>
        /// Выполнение действия указанного элемента меню с передачей текущего контекста ViewModel.
        /// </summary>
        /// <param name="menuItem">Элемент меню.</param>
        public void ExecuteItem(CUIContextMenuItem menuItem)
        {
            menuItem.Execute(ViewModel);
        }
        #endregion
    }
    /**@}*/
}

