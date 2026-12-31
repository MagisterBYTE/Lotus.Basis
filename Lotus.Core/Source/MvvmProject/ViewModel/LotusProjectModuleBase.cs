using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Базовая реализация модуля рабочей среды (плагина или подсистемы приложения).
    /// Предоставляет удобные вспомогательные методы для регистрации инструментальных панелей и команд.
    /// </summary>
    public abstract class LotusProjectModuleBase : ILotusProjectModule
    {
        private ILotusWorkbench? _workbench;
        private ILotusCommandBarService? _commandBar;

        /// <summary>
        /// Инициализирует новый экземпляр модуля рабочей среды.
        /// </summary>
        /// <param name="id">Уникальный идентификатор модуля (например, "Lotus.Estimate").</param>
        /// <param name="name">Отображаемое имя модуля.</param>
        /// <param name="order">Порядок инициализации модуля (меньшие значения выполняются раньше).</param>
        protected LotusProjectModuleBase(string id, string name, int order = 100)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Order = order;
        }

        /// <inheritdoc />
        public string Id { get; }

        /// <inheritdoc />
        public string Name { get; }

        /// <inheritdoc />
        public int Order { get; }

        /// <summary>
        /// Экземпляр рабочей среды (доступен во время и после вызова <see cref="InitializeAsync"/>).
        /// </summary>
        protected ILotusWorkbench Workbench =>
            _workbench ?? throw new InvalidOperationException($"Модуль «{Id}» еще не инициализирован.");

        /// <summary>
        /// Сервис командной панели / Ribbon (доступен во время и после вызова <see cref="InitializeAsync"/>).
        /// </summary>
        protected ILotusCommandBarService CommandBar =>
            _commandBar ?? throw new InvalidOperationException($"Модуль «{Id}» еще не инициализирован.");

        /// <inheritdoc />
        public virtual async Task InitializeAsync(
            ILotusWorkbench workbench,
            ILotusCommandBarService commandBar,
            CancellationToken cancellationToken = default)
        {
            _workbench = workbench ?? throw new ArgumentNullException(nameof(workbench));
            _commandBar = commandBar ?? throw new ArgumentNullException(nameof(commandBar));

            OnInitialize();
            await OnInitializeAsync(cancellationToken);
        }

        /// <summary>
        /// Синхронная инициализация модуля (регистрация панелей и команд).
        /// </summary>
        protected virtual void OnInitialize()
        {
        }

        /// <summary>
        /// Асинхронная инициализация модуля (загрузка справочников, шаблонов или настроек).
        /// </summary>
        protected virtual Task OnInitializeAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        /// <summary>
        /// Регистрирует инструментальную панель в рабочей среде, если панель с таким <see cref="ILotusDockableItem.ContentId"/> еще не добавлена.
        /// </summary>
        protected void RegisterToolPane(ILotusToolPane toolPane)
        {
            if (toolPane == null)
            {
                throw new ArgumentNullException(nameof(toolPane));
            }

            if (Workbench.ToolPanes.All(p => p.ContentId != toolPane.ContentId))
            {
                Workbench.ToolPanes.Add(toolPane);
            }
        }

        /// <summary>
        /// Регистрирует команду в меню «Файл» (Application Menu).
        /// </summary>
        protected void RegisterFileMenuCommand(ILotusCommandItem item)
        {
            CommandBar.RegisterApplicationMenuItem(item);
        }

        /// <summary>
        /// Регистрирует команду на указанной вкладке и в указанной группе Ribbon / тулбара.
        /// </summary>
        protected void RegisterCommand(string tabId, string groupId, ILotusCommandItem item)
        {
            CommandBar.RegisterCommand(tabId, groupId, item);
        }
    }
}
