using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Платформенно-независимый сервис сериализации, восстановления и сброса раскладки 
    /// элементов докинга (AvalonDock в WPF, Dock.Avalonia в Avalonia).
    /// </summary>
    public interface ILotusLayoutSerializer
    {
        /// <summary>
        /// Идентификатор формата раскладки текущей платформы (например, "AvalonDock.Xml" или "DockAvalonia.Json").
        /// Позволяет разделять файлы настроек окон между WPF и Avalonia.
        /// </summary>
        string LayoutFormatId { get; }

        /// <summary>
        /// Признак наличия сохраненной пользовательской раскладки.
        /// </summary>
        bool HasSavedLayout { get; }

        /// <summary>
        /// Сохраняет текущую раскладку панелей и документов в поток.
        /// </summary>
        /// <param name="stream">Поток для записи данных раскладки.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        Task SaveAsync(Stream stream, CancellationToken cancellationToken = default);

        /// <summary>
        /// Восстанавливает раскладку панелей и документов из потока, 
        /// сопоставляя элементы по их ContentId.
        /// </summary>
        /// <param name="stream">Поток с сохраненными данными раскладки.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>True, если раскладка успешно восстановлена; False, если данные повреждены или несовместимы.</returns>
        Task<bool> LoadAsync(Stream stream, CancellationToken cancellationToken = default);

        /// <summary>
        /// Сбрасывает текущую раскладку к состоянию по умолчанию 
        /// (на основе PreferredSide, PreferredWidth и PreferredHeight инструментальных панелей).
        /// </summary>
        /// <param name="cancellationToken">Токен отмены.</param>
        Task ResetToDefaultAsync(CancellationToken cancellationToken = default);
    }
}
