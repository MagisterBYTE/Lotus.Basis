using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;


namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Стандартный базовый модуль рабочей среды.
    /// Создает типовые вкладки и группы команд (Файл, Правка, Вид), 
    /// регистрирует команды сохранения, Undo/Redo, панель вывода и переключатели видимости панелей.
    /// </summary>
    public class LotusCoreWorkbenchModule : LotusProjectModuleBase
    {
        /// <summary>
        /// Идентификатор встроенного базового модуля.
        /// </summary>
        public const string ModuleId = "Lotus.Core.Workbench";

        // Стандартные идентификаторы вкладок и групп для переиспользования в прикладных модулях
        public const string TabHomeId = "Home";
        public const string TabViewId = "View";

        public const string GroupFileId = "File";
        public const string GroupEditId = "Edit";
        public const string GroupPanesId = "Panes";
        public const string GroupLayoutId = "Layout";

        private readonly ILotusOutputPane? _outputPane;
        private readonly ILotusLayoutSerializer? _layoutSerializer;
        private readonly ILotusStatusBarService? _statusBarService;

        private ILotusMementoManager? _trackedMementoManager;
        private ILotusProject? _trackedProject;
        private ILotusDocument? _trackedDocument;

        private LotusAsyncRelayCommand? _saveCommand;
        private LotusAsyncRelayCommand? _saveAsCommand;
        private LotusAsyncRelayCommand? _saveAllCommand;
        private LotusRelayCommand? _undoCommand;
        private LotusRelayCommand? _redoCommand;
        private LotusAsyncRelayCommand? _resetLayoutCommand;

        /// <summary>
        /// Инициализирует новый экземпляр базового модуля рабочей среды.
        /// </summary>
        public LotusCoreWorkbenchModule(
            ILotusOutputPane? outputPane = null,
            ILotusLayoutSerializer? layoutSerializer = null,
            ILotusStatusBarService? statusBarService = null)
            : base(ModuleId, "Базовая рабочая среда", order: 0)
        {
            _outputPane = outputPane;
            _layoutSerializer = layoutSerializer;
            _statusBarService = statusBarService;
        }

        /// <inheritdoc />
        protected override void OnInitialize()
        {
            // 1. Регистрируем панель вывода (если она передана)
            if (_outputPane != null)
            {
                RegisterToolPane(_outputPane);
            }

            // 2. Создаем базовую структуру вкладок и групп
            CommandBar.GetOrCreateTab(TabHomeId, "Главная", order: 0);
            CommandBar.GetOrCreateGroup(TabHomeId, GroupFileId, "Файл", order: 0);
            CommandBar.GetOrCreateGroup(TabHomeId, GroupEditId, "Правка", order: 10);

            CommandBar.GetOrCreateTab(TabViewId, "Вид", order: 100);
            CommandBar.GetOrCreateGroup(TabViewId, GroupPanesId, "Панели", order: 0);
            CommandBar.GetOrCreateGroup(TabViewId, GroupLayoutId, "Раскладка", order: 10);

            // 3. Инициализируем базовые команды
            InitializeCommands();

            // 4. Регистрируем команды в меню «Файл», QAT и на ленте/тулбаре
            RegisterStandardCommands();

            // 5. Подписываемся на изменения состояния рабочей среды и коллекции панелей
            Workbench.PropertyChanged += OnWorkbenchPropertyChanged;
            Workbench.ToolPanes.CollectionChanged += OnToolPanesCollectionChanged;

            foreach (var pane in Workbench.ToolPanes)
            {
                RegisterPaneToggleCommand(pane);
            }

            RebindContextTrackers();
        }

        private void InitializeCommands()
        {
            _saveCommand = new LotusAsyncRelayCommand(ExecuteSaveAsync, CanExecuteSave);
            _saveAsCommand = new LotusAsyncRelayCommand(ExecuteSaveAsAsync, CanExecuteSaveAs);
            _saveAllCommand = new LotusAsyncRelayCommand(ExecuteSaveAllAsync, CanExecuteSaveAll);

            _undoCommand = new LotusRelayCommand(ExecuteUndo, CanExecuteUndo);
            _redoCommand = new LotusRelayCommand(ExecuteRedo, CanExecuteRedo);

            _resetLayoutCommand = new LotusAsyncRelayCommand(
                ExecuteResetLayoutAsync,
                () => _layoutSerializer != null);
        }

        private void RegisterStandardCommands()
        {
            // Команда «Сохранить»
            var saveItem = new LotusCommandItem(
                id: "Workbench.Save",
                title: "Сохранить",
                command: _saveCommand,
                iconKey: "Icon.Save",
                size: LotusCommandSize.Large,
                order: 10)
            {
                InputGestureText = "Ctrl+S",
                ToolTip = "Сохранить текущий проект или активный документ (Ctrl+S)",
                PinToQuickAccess = true,
                PinToToolBar = true
            };

            RegisterFileMenuCommand(saveItem);
            RegisterCommand(TabHomeId, GroupFileId, saveItem);

            // Команда «Сохранить как...»
            var saveAsItem = new LotusCommandItem(
                id: "Workbench.SaveAs",
                title: "Сохранить как...",
                command: _saveAsCommand,
                iconKey: "Icon.SaveAs",
                size: LotusCommandSize.Small,
                order: 11)
            {
                InputGestureText = "Ctrl+Shift+S",
                ToolTip = "Сохранить текущий проект или документ под новым именем"
            };

            RegisterFileMenuCommand(saveAsItem);

            // Команда «Сохранить всё»
            var saveAllItem = new LotusCommandItem(
                id: "Workbench.SaveAll",
                title: "Сохранить всё",
                command: _saveAllCommand,
                iconKey: "Icon.SaveAll",
                size: LotusCommandSize.Small,
                order: 12)
            {
                ToolTip = "Сохранить все открытые документы и проект",
                PinToToolBar = true
            };

            RegisterFileMenuCommand(saveAllItem);
            RegisterCommand(TabHomeId, GroupFileId, saveAllItem);

            // Команда «Отменить (Undo)»
            var undoItem = new LotusCommandItem(
                id: "Workbench.Undo",
                title: "Отменить",
                command: _undoCommand,
                iconKey: "Icon.Undo",
                size: LotusCommandSize.Small,
                order: 10)
            {
                InputGestureText = "Ctrl+Z",
                ToolTip = "Отменить последнее действие (Ctrl+Z)",
                PinToQuickAccess = true,
                PinToToolBar = true
            };

            RegisterCommand(TabHomeId, GroupEditId, undoItem);

            // Команда «Повторить (Redo)»
            var redoItem = new LotusCommandItem(
                id: "Workbench.Redo",
                title: "Повторить",
                command: _redoCommand,
                iconKey: "Icon.Redo",
                size: LotusCommandSize.Small,
                order: 11)
            {
                InputGestureText = "Ctrl+Y",
                ToolTip = "Повторить отмененное действие (Ctrl+Y)",
                PinToQuickAccess = true,
                PinToToolBar = true
            };

            RegisterCommand(TabHomeId, GroupEditId, redoItem);

            // Команда сброса раскладки окон
            if (_layoutSerializer != null)
            {
                var resetLayoutItem = new LotusCommandItem(
                    id: "Workbench.ResetLayout",
                    title: "Сбросить окна",
                    command: _resetLayoutCommand,
                    iconKey: "Icon.ResetLayout",
                    size: LotusCommandSize.Large,
                    order: 10)
                {
                    ToolTip = "Восстановить расположение панелей по умолчанию"
                };

                RegisterCommand(TabViewId, GroupLayoutId, resetLayoutItem);
            }
        }

        private void RegisterPaneToggleCommand(ILotusToolPane pane)
        {
            var toggleItem = new LotusCommandItem(
                id: $"View.TogglePane.{pane.ContentId}",
                title: pane.Title,
                command: new LotusRelayCommand(() =>
                {
                    pane.IsVisible = !pane.IsVisible;
                    if (pane.IsVisible)
                    {
                        pane.IsAutoHidden = false;
                        pane.IsActive = true;
                    }
                }),
                iconKey: pane.IconKey,
                size: LotusCommandSize.Small,
                kind: LotusCommandItemKind.Toggle,
                order: 10)
            {
                IsChecked = pane.IsVisible,
                ToolTip = $"Показать или скрыть панель «{pane.Title}»"
            };

            // Двусторонняя синхронизация галочки в меню/ленте с реальной видимостью панели в докинге
            pane.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(ILotusToolPane.IsVisible))
                {
                    toggleItem.IsChecked = pane.IsVisible;
                }
                else if (e.PropertyName == nameof(ILotusDockableItem.Title))
                {
                    toggleItem.Title = pane.Title;
                }
            };

            RegisterCommand(TabViewId, GroupPanesId, toggleItem);
        }

        private bool CanExecuteSave()
        {
            if (Workbench.CurrentProject != null)
            {
                return Workbench.CurrentProject.IsDirty || string.IsNullOrWhiteSpace(Workbench.CurrentProject.FilePath);
            }

            if (Workbench.ActiveDocument != null && !Workbench.ActiveDocument.IsVirtual)
            {
                return Workbench.ActiveDocument.IsDirty || string.IsNullOrWhiteSpace(Workbench.ActiveDocument.FilePath);
            }
            return false;
        }
        private async Task ExecuteSaveAsync()
        {
            _statusBarService?.SetStatus("Сохранение...", LotusStatusBarMode.Busy);
            bool saved = false;
            if (Workbench.CurrentProject != null)
            {
                saved = await Workbench.CurrentProject.SaveAsync();
            }
            else if (Workbench.ActiveDocument != null && !Workbench.ActiveDocument.IsVirtual)
            {
                saved = await Workbench.ActiveDocument.SaveAsync();
            }
            _statusBarService?.SetStatus(
            saved ? "Сохранено" : "Сохранение отменено",
            LotusStatusBarMode.Ready);
            RaiseCommandsCanExecuteChanged();
        }
        private bool CanExecuteSaveAs()
        {
            return Workbench.CurrentProject != null ||
            (Workbench.ActiveDocument != null && !Workbench.ActiveDocument.IsVirtual);
        }
        private async Task ExecuteSaveAsAsync()
        {
            if (Workbench.CurrentProject != null)
            {
                await Workbench.CurrentProject.SaveAsync(filePath: string.Empty);
            }
            else if (Workbench.ActiveDocument != null && !Workbench.ActiveDocument.IsVirtual)
            {
                await Workbench.ActiveDocument.SaveAsync(filePath: string.Empty);
            }
            RaiseCommandsCanExecuteChanged();
        }
        private bool CanExecuteSaveAll()
        {
            if (Workbench.CurrentProject != null && Workbench.CurrentProject.IsDirty)
            {
                return true;
            }
            return Workbench.Documents.Any(d => !d.IsVirtual && d.IsDirty);
        }
        private async Task ExecuteSaveAllAsync()
        {
            _statusBarService?.SetStatus("Сохранение всех файлов...", LotusStatusBarMode.Busy);
            if (Workbench.CurrentProject != null && Workbench.CurrentProject.IsDirty)
            {
                await Workbench.CurrentProject.SaveAsync();
            }
            foreach (var doc in Workbench.Documents.Where(d => !d.IsVirtual && d.IsDirty).ToList())
            {
                await doc.SaveAsync();
            }
            _statusBarService?.SetStatus("Все изменения сохранены", LotusStatusBarMode.Ready);
            RaiseCommandsCanExecuteChanged();
        }
        private bool CanExecuteUndo() => _trackedMementoManager?.CanUndo ?? false;
        private void ExecuteUndo()
        {
            _trackedMementoManager?.Undo();
            RaiseCommandsCanExecuteChanged();
        }
        private bool CanExecuteRedo() => _trackedMementoManager?.CanRedo ?? false;
        private void ExecuteRedo()
        {
            _trackedMementoManager?.Redo();
            RaiseCommandsCanExecuteChanged();
        }
        private async Task ExecuteResetLayoutAsync()
        {
            if (_layoutSerializer != null)
            {
                await _layoutSerializer.ResetToDefaultAsync();
                _statusBarService?.SetStatus("Раскладка окон восстановлена", LotusStatusBarMode.Ready);
            }
        }
        private void OnToolPanesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (var pane in e.NewItems.OfType<ILotusToolPane>())
                {
                    RegisterPaneToggleCommand(pane);
                }
            }
        }
        private void OnWorkbenchPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ILotusWorkbench.CurrentProject) ||
            e.PropertyName == nameof(ILotusWorkbench.ActiveDocument) ||
            e.PropertyName == nameof(ILotusWorkbench.ActiveMementoManager))
            {
                RebindContextTrackers();
                RaiseCommandsCanExecuteChanged();
            }
        }
        private void RebindContextTrackers()
        {
            if (_trackedProject != null)
            {
                _trackedProject.PropertyChanged -= OnTrackedTargetPropertyChanged;
            }
            _trackedProject = Workbench.CurrentProject;
            if (_trackedProject != null)
            {
                _trackedProject.PropertyChanged += OnTrackedTargetPropertyChanged;
            }
            if (_trackedDocument != null)
            {
                _trackedDocument.PropertyChanged -= OnTrackedTargetPropertyChanged;
            }
            _trackedDocument = Workbench.ActiveDocument;
            if (_trackedDocument != null)
            {
                _trackedDocument.PropertyChanged += OnTrackedTargetPropertyChanged;
            }
            if (_trackedMementoManager is INotifyPropertyChanged oldNotifier)
            {
                oldNotifier.PropertyChanged -= OnTrackedTargetPropertyChanged;
            }
            _trackedMementoManager = Workbench.ActiveMementoManager;
            if (_trackedMementoManager is INotifyPropertyChanged newNotifier)
            {
                newNotifier.PropertyChanged += OnTrackedTargetPropertyChanged;
            }
        }
        private void OnTrackedTargetPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            RaiseCommandsCanExecuteChanged();
        }
        private void RaiseCommandsCanExecuteChanged()
        {
            _saveCommand?.RaiseCanExecuteChanged();
            _saveAsCommand?.RaiseCanExecuteChanged();
            _saveAllCommand?.RaiseCanExecuteChanged();
            _undoCommand?.RaiseCanExecuteChanged();
            _redoCommand?.RaiseCanExecuteChanged();
        }
        /// 
        /// Внутренняя синхронная реализация  без зависимости от WPF/Avalonia.
        /// 
        private sealed class LotusRelayCommand : ICommand
        {
            private readonly Action _execute;
            private readonly Func<bool>? _canExecute;
            public LotusRelayCommand(Action execute, Func<bool>? canExecute = null)
            {
                _execute = execute ?? throw new ArgumentNullException(nameof(execute));
                _canExecute = canExecute;
            }
            public event EventHandler? CanExecuteChanged;
            public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;
            public void Execute(object? parameter) => _execute();
            public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
        /// 
        /// Внутренняя асинхронная реализация  с защитой от повторного запуска.
        /// 
        private sealed class LotusAsyncRelayCommand : ICommand
        {
            private readonly Func<Task> _executeAsync;
            private readonly Func<bool>? _canExecute;
            private bool _isExecuting;
            public LotusAsyncRelayCommand(Func<Task> executeAsync, Func<bool>? canExecute = null)
            {
                _executeAsync = executeAsync ?? throw new ArgumentNullException(nameof(executeAsync));
                _canExecute = canExecute;
            }
            public event EventHandler? CanExecuteChanged;
            public bool CanExecute(object? parameter) => !_isExecuting && (_canExecute?.Invoke() ?? true);
            public async void Execute(object? parameter)
            {
                if (!CanExecute(parameter))
                {
                    return;
                }
                try
                {
                    _isExecuting = true;
                    RaiseCanExecuteChanged();
                    await _executeAsync();
                }
                finally
                {
                    _isExecuting = false;
                    RaiseCanExecuteChanged();
                }
            }
            public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}