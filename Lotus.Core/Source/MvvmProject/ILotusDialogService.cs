using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Тип иконки / важности диалогового сообщения.
    /// </summary>
    public enum LotusDialogIcon
    {
        None = 0,
        Information = 1,
        Question = 2,
        Warning = 3,
        Error = 4
    }

    /// <summary>
    /// Результат ответа пользователя в диалоговом окне подтверждения.
    /// </summary>
    public enum LotusDialogResult
    {
        None = 0,
        Ok = 1,
        Cancel = 2,
        Yes = 3,
        No = 4
    }

    /// <summary>
    /// Описание фильтра типов файлов для диалогов открытия и сохранения.
    /// </summary>
    public sealed class LotusFileFilter
    {
        /// <summary>
        /// Отображаемое название фильтра (например, "Файлы смет (*.smeta)").
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Список расширений без точки или со звездочкой (например, new[] { "smeta", "xml" }).
        /// </summary>
        public IReadOnlyList<string> Extensions { get; }

        public LotusFileFilter(string name, params string[] extensions)
        {
            Name = name;
            Extensions = extensions;
        }
    }

    /// <summary>
    /// Настройки для файловых диалогов (открытие / сохранение / выбор папки).
    /// </summary>
    public sealed class LotusFileDialogOptions
    {
        /// <summary>
        /// Заголовок диалогового окна.
        /// </summary>
        public string? Title { get; set; }

        /// <summary>
        /// Начальная директория.
        /// </summary>
        public string? InitialDirectory { get; set; }

        /// <summary>
        /// Имя файла по умолчанию (актуально для сохранения).
        /// </summary>
        public string? DefaultFileName { get; set; }

        /// <summary>
        /// Расширение по умолчанию без точки (например, "smeta").
        /// </summary>
        public string? DefaultExtension { get; set; }

        /// <summary>
        /// Разрешить выбор нескольких файлов (актуально для открытия).
        /// </summary>
        public bool AllowMultiple { get; set; }

        /// <summary>
        /// Список фильтров файлов.
        /// </summary>
        public List<LotusFileFilter> Filters { get; } = new List<LotusFileFilter>();
    }

    /// <summary>
    /// Платформенно-независимый сервис асинхронных диалогов (сообщения, подтверждения, выбор файлов и модальные окна).
    /// </summary>
    public interface ILotusDialogService
    {
        /// <summary>
        /// Показывает информационное сообщение или сообщение об ошибке с кнопкой ОК.
        /// </summary>
        Task ShowMessageAsync(
            string title,
            string message,
            LotusDialogIcon icon = LotusDialogIcon.Information,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Запрашивает у пользователя подтверждение (Да / Нет).
        /// </summary>
        Task<bool> ConfirmAsync(
            string title,
            string message,
            LotusDialogIcon icon = LotusDialogIcon.Question,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Запрашивает у пользователя решение перед закрытием несохраненных данных (Да / Нет / Отмена).
        /// </summary>
        /// <returns>Yes — сохранить и закрыть, No — закрыть без сохранения, Cancel — отменить закрытие.</returns>
        Task<LotusDialogResult> ConfirmSaveAsync(
            string title,
            string message,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Открывает диалог выбора одного файла.
        /// </summary>
        /// <returns>Полный путь к выбранному файлу или null, если пользователь нажал «Отмена».</returns>
        Task<string?> ShowOpenFileDialogAsync(
            LotusFileDialogOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Открывает диалог выбора нескольких файлов.
        /// </summary>
        /// <returns>Список путей к выбранным файлам (пустой, если пользователь нажал «Отмена»).</returns>
        Task<IReadOnlyList<string>> ShowOpenFilesDialogAsync(
            LotusFileDialogOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Открывает диалог сохранения файла.
        /// </summary>
        /// <returns>Полный путь для сохранения файла или null, если пользователь нажал «Отмена».</returns>
        Task<string?> ShowSaveFileDialogAsync(
            LotusFileDialogOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Открывает диалог выбора директории.
        /// </summary>
        /// <returns>Полный путь к выбранной папке или null, если пользователь нажал «Отмена».</returns>
        Task<string?> ShowOpenFolderDialogAsync(
            string? title = null,
            string? initialDirectory = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Открывает кастомное модальное диалоговое окно для указанной ViewModel и возвращает результат.
        /// </summary>
        /// <typeparam name="TViewModel">Тип ViewModel диалога.</typeparam>
        /// <typeparam name="TResult">Тип возвращаемого результата.</typeparam>
        Task<TResult?> ShowCustomDialogAsync<TViewModel, TResult>(
            TViewModel viewModel,
            CancellationToken cancellationToken = default)
            where TViewModel : class;
    }
}
