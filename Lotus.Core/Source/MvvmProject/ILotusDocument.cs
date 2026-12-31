using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Интерфейс документа, отображаемого в центральной области (MDI) рабочей среды.
    /// Поддерживает как файловые документы, так и виртуальные представления внутри единого проекта.
    /// </summary>
    public interface ILotusDocument : ILotusDockableItem
    {
        /// <summary>
        /// Тип или категория документа (например, "LocalEstimate", "ResourceSummary", "Viewer3D").
        /// Используется для контекстных вкладок Ribbon и восстановления раскладки.
        /// </summary>
        string DocumentType { get; }

        /// <summary>
        /// Признак виртуального документа, не привязанного напрямую к отдельному файлу на диске 
        /// (является частью составного проекта).
        /// </summary>
        bool IsVirtual { get; }

        /// <summary>
        /// Полный путь к файлу на диске (null для виртуальных или еще не сохраненных документов).
        /// </summary>
        string? FilePath { get; }

        /// <summary>
        /// Признак наличия несохраненных изменений в документе.
        /// </summary>
        bool IsDirty { get; set; }

        /// <summary>
        /// Режим «Только для чтения».
        /// </summary>
        bool IsReadOnly { get; set; }

        /// <summary>
        /// Менеджер истории изменений (Undo/Redo) для данного документа.
        /// Может быть локальным для вкладки или общим для всего проекта.
        /// </summary>
        ILotusMementoManager? MementoManager { get; }

        /// <summary>
        /// Текущие выделенные объекты внутри документа для отображения в инспекторе свойств.
        /// </summary>
        IReadOnlyList<object> SelectedObjects { get; }

        /// <summary>
        /// Событие изменения выделенных объектов внутри документа.
        /// </summary>
        event EventHandler? SelectionChanged;

        /// <summary>
        /// Загружает содержимое документа из указанного файла (для файловых документов).
        /// </summary>
        /// <param name="filePath">Путь к файлу.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        Task LoadAsync(string filePath, CancellationToken cancellationToken = default);

        /// <summary>
        /// Сохраняет изменения документа (в файл или фиксирует изменения в модели проекта).
        /// </summary>
        /// <param name="filePath">Новый путь к файлу (при выполнении «Сохранить как») или null для сохранения по текущему пути.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>True, если сохранение прошло успешно.</returns>
        Task<bool> SaveAsync(string? filePath = null, CancellationToken cancellationToken = default);
    }
}
