using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Интерфейс проекта-контейнера, объединяющего файл на диске, структуру данных 
    /// и набор связанных виртуальных документов-представлений.
    /// </summary>
    public interface ILotusProject : INotifyPropertyChanged, IDisposable
    {
        /// <summary>
        /// Отображаемое имя проекта (обычно имя файла без расширения или название из метаданных).
        /// </summary>
        string Name { get; set; }

        /// <summary>
        /// Полный путь к файлу проекта на диске (null для нового, еще не сохраненного проекта).
        /// </summary>
        string? FilePath { get; }

        /// <summary>
        /// Признак наличия несохраненных изменений в проекте или в любом из его виртуальных документов.
        /// </summary>
        bool IsDirty { get; set; }

        /// <summary>
        /// Общий менеджер истории изменений (Undo/Redo) на уровне всего проекта.
        /// </summary>
        ILotusMementoManager MementoManager { get; }

        /// <summary>
        /// Список всех виртуальных документов, входящих в состав данного проекта.
        /// </summary>
        IReadOnlyList<ILotusDocument> Documents { get; }

        /// <summary>
        /// Создает или открывает виртуальный документ указанного типа/идентификатора в рамках проекта.
        /// </summary>
        /// <param name="documentKey">Ключ или тип документа внутри проекта (например, "LocalEstimate", "Resources").</param>
        /// <returns>Экземпляр виртуального документа или null, если документ не найден.</returns>
        ILotusDocument? OpenDocument(string documentKey);

        /// <summary>
        /// Загружает проект из файла на диске.
        /// </summary>
        /// <param name="filePath">Путь к файлу проекта.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        Task LoadAsync(string filePath, CancellationToken cancellationToken = default);

        /// <summary>
        /// Сохраняет проект и все его виртуальные документы в файл на диске.
        /// </summary>
        /// <param name="filePath">Новый путь к файлу (при выполнении «Сохранить как») или null для сохранения по текущему пути.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>True, если сохранение прошло успешно.</returns>
        Task<bool> SaveAsync(string? filePath = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Подготавливает проект к закрытию (проверяет несохраненные изменения, освобождает ресурсы).
        /// </summary>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>True, если проект можно безопасно закрыть; иначе False.</returns>
        Task<bool> CanCloseAsync(CancellationToken cancellationToken = default);
    }
}
