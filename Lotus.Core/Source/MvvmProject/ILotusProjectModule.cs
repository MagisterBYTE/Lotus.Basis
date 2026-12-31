using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Контракт модуля рабочей среды (плагина или подсистемы приложения).
    /// Не зависит от конкретного DI-контейнера; регистрация сервисов в IServiceCollection 
    /// выполняется через отдельные методы расширения на уровне приложения.
    /// </summary>
    public interface ILotusProjectModule
    {
        /// <summary>
        /// Уникальный идентификатор модуля (например, "Lotus.Estimate", "Lotus.Viewer3D").
        /// </summary>
        string Id { get; }

        /// <summary>
        /// Отображаемое имя модуля.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Порядок инициализации модуля (модули с меньшим значением инициализируются раньше).
        /// </summary>
        int Order { get; }

        /// <summary>
        /// Инициализирует модуль в рабочей среде: регистрирует команды в ILotusCommandBarService,
        /// добавляет инструментальные панели в ILotusWorkbench и настраивает обработчики.
        /// </summary>
        /// <param name="workbench">Экземпляр рабочей среды.</param>
        /// <param name="commandBar">Сервис командной панели / Ribbon.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        Task InitializeAsync(
            ILotusWorkbench workbench,
            ILotusCommandBarService commandBar,
            CancellationToken cancellationToken = default);
    }
}
