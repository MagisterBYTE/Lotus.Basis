using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Главный интерфейс рабочей среды (Workbench), объединяющий проект, 
    /// открытые документы (MDI), инструментальные панели и контекст выделения.
    /// </summary>
    public interface ILotusWorkbench : INotifyPropertyChanged, IDisposable
    {
        /// <summary>
        /// Заголовок главного окна приложения (обычно формируется из имени приложения, проекта и индикатора IsDirty).
        /// </summary>
        string Title { get; set; }

        /// <summary>
        /// Текущий открытый проект (null, если приложение работает в режиме одиночных файлов/просмотрщика).
        /// </summary>
        ILotusProject? CurrentProject { get; }

        /// <summary>
        /// Коллекция открытых вкладок документов в центральной области (MDI).
        /// </summary>
        ObservableCollection<ILotusDocument> Documents { get; }

        /// <summary>
        /// Коллекция зарегистрированных инструментальных панелей (Обозреватель, Инспектор, Лог и т.д.).
        /// </summary>
        ObservableCollection<ILotusToolPane> ToolPanes { get; }

        /// <summary>
        /// Текущий активный документ в фокусе.
        /// </summary>
        ILotusDocument? ActiveDocument { get; set; }

        /// <summary>
        /// Активный менеджер истории (Undo/Redo) для текущего контекста 
        /// (берется из ActiveDocument.MementoManager, либо из CurrentProject.MementoManager).
        /// </summary>
        ILotusMementoManager? ActiveMementoManager { get; }

        /// <summary>
        /// Текущие выделенные объекты в рабочей среде (транслируются в Инспектор свойств).
        /// </summary>
        IReadOnlyList<object> SelectedObjects { get; set; }

        /// <summary>
        /// Событие изменения активного документа.
        /// </summary>
        event EventHandler<ILotusDocument?>? ActiveDocumentChanged;

        /// <summary>
        /// Событие изменения выделенных объектов в рабочей среде.
        /// </summary>
        event EventHandler? SelectionChanged;

        /// <summary>
        /// Открывает проект и инициализирует его начальные представления в рабочей среде.
        /// </summary>
        /// <param name="project">Экземпляр проекта.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        Task OpenProjectAsync(ILotusProject project, CancellationToken cancellationToken = default);

        /// <summary>
        /// Закрывает текущий проект и все его виртуальные документы с проверкой несохраненных изменений.
        /// </summary>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>True, если проект закрыт; False, если закрытие отменено пользователем.</returns>
        Task<bool> CloseProjectAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Открывает документ во вкладке MDI (или активирует уже открытую вкладку с тем же ContentId).
        /// </summary>
        /// <param name="document">Экземпляр документа.</param>
        void ShowDocument(ILotusDocument document);

        /// <summary>
        /// Закрывает указанный документ с предварительной проверкой CanCloseAsync.
        /// </summary>
        /// <param name="document">Документ для закрытия.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>True, если документ закрыт; иначе False.</returns>
        Task<bool> CloseDocumentAsync(ILotusDocument document, CancellationToken cancellationToken = default);

        /// <summary>
        /// Закрывает все открытые документы с проверкой сохранения.
        /// </summary>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>True, если все документы закрыты.</returns>
        Task<bool> CloseAllDocumentsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Находит зарегистрированную инструментальную панель указанного типа.
        /// </summary>
        /// <typeparam name="TToolPane">Тип интерфейса или класса инструментальной панели.</typeparam>
        /// <returns>Экземпляр панели или null, если панель не зарегистрирована.</returns>
        TToolPane? GetToolPane<TToolPane>() where TToolPane : class, ILotusToolPane;

        /// <summary>
        /// Показывает и активирует указанную инструментальную панель.
        /// </summary>
        /// <typeparam name="TToolPane">Тип инструментальной панели.</typeparam>
        void ShowToolPane<TToolPane>() where TToolPane : class, ILotusToolPane;
    }
}
