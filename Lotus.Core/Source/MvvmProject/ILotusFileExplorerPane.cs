using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Lotus.Core.FileSystem;
using Lotus.Core.ViewModel;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Контракт инструментальной панели файлового менеджера (проводника по рабочей директории проекта).
    /// Интегрируется с подсистемой CoreFileSystem и позволяет открывать файлы в рабочей среде.
    /// </summary>
    public interface ILotusFileExplorerPane : ILotusToolPane
    {
        /// <summary>
        /// Полный путь к текущей корневой директории проводника.
        /// </summary>
        string? RootPath { get; }

        /// <summary>
        /// Иерархическая коллекция директорий и файлов для привязки к дереву (LotusTreeView / TreeView).
        /// </summary>
        ILotusCollectionViewModelHierarchy? Items { get; }

        /// <summary>
        /// Текущие выделенные элементы файловой системы в дереве.
        /// </summary>
        IReadOnlyList<ILotusViewModelHierarchy> SelectedItems { get; set; }

        /// <summary>
        /// Фильтр отображаемых файлов по маске расширений (например, "*.glb;*.fbx" или null для всех файлов).
        /// </summary>
        string? FileFilter { get; set; }

        /// <summary>
        /// Текстовый фильтр поиска по именам файлов и папок.
        /// </summary>
        string? SearchText { get; set; }

        /// <summary>
        /// Признак отображения скрытых и системных файлов.
        /// </summary>
        bool ShowHiddenFiles { get; set; }

        /// <summary>
        /// Событие запроса на открытие файла пользователем (по двойному клику или нажатию Enter).
        /// </summary>
        event EventHandler<string>? FileOpenRequested;

        /// <summary>
        /// Открывает указанную директорию на диске в качестве корневой для проводника.
        /// </summary>
        /// <param name="directoryPath">Путь к папке на диске.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        Task OpenDirectoryAsync(string directoryPath, CancellationToken cancellationToken = default);

        /// <summary>
        /// Перечитывает содержимое текущей корневой директории с диска.
        /// </summary>
        /// <param name="cancellationToken">Токен отмены.</param>
        Task RefreshAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Инициирует открытие указанного файла в рабочей среде.
        /// </summary>
        /// <param name="filePath">Полный путь к файлу.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        Task OpenFileAsync(string filePath, CancellationToken cancellationToken = default);
    }
}