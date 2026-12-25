using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core
{
    /**
     * \defgroup CoreFileSystem Подсистема файловой системы
     * \ingroup Core
     * \brief Подсистема файловой системы реализует концепцию элементов файловой системы как иерархическую модель данных,
        синхронизированную с диском и интегрированную с <see cref="ILotusTreeNode"/>.
     * @{
     */
    /// <summary>
    /// Интерфейс, представляющий собой базовую сущность элемента файловой системы (файл или директорию).
    /// </summary>
    public interface ILotusFileSystemEntity : ILotusTreeNode, ILotusNameable, ILotusCheckOne<ILotusFileSystemEntity>
    {
        #region Properties
        /// <summary>
        /// Полный путь к элементу в файловой системе.
        /// </summary>
        string FullName { get; }

        /// <summary>
        /// Признак того, что элемент является директорией.
        /// </summary>
        bool IsDirectory { get; }

        /// <summary>
        /// Признак существования элемента в файловой системе.
        /// </summary>
        bool Exists { get; }

        /// <summary>
        /// Флаг выполнения асинхронной загрузки содержимого в фоновом потоке.
        /// </summary>
        bool IsLoading { get; }

        /// <summary>
        /// Флаг завершения загрузки содержимого элемента.
        /// </summary>
        bool IsLoaded { get; }

        /// <summary>
        /// Родительская директория элемента файловой системы.
        /// </summary>
        ILotusFileSystemDirectory? ParentDirectory { get; }
        #endregion

        #region Methods
        /// <summary>
        /// Переименование элемента в файловой системе.
        /// </summary>
        /// <param name="newName">Новое имя элемента.</param>
        /// <returns><c>true</c>, если переименование выполнено успешно.</returns>
        bool Rename(string newName);

        /// <summary>
        /// Перемещение элемента в указанную целевую директорию в файловой системе.
        /// </summary>
        /// <param name="targetDirectory">Целевая директория назначения.</param>
        /// <param name="overwrite">Перезаписать существующий элемент при конфликте имён.</param>
        /// <returns><c>true</c>, если перемещение выполнено успешно.</returns>
        bool MoveTo(ILotusFileSystemDirectory targetDirectory, bool overwrite = false);

        /// <summary>
        /// Копирование элемента в указанную целевую директорию в файловой системе.
        /// </summary>
        /// <param name="targetDirectory">Целевая директория назначения.</param>
        /// <param name="overwrite">Перезаписать существующие файлы.</param>
        /// <returns>Созданная копия элемента или <c>null</c> в случае ошибки.</returns>
        ILotusFileSystemEntity? CopyTo(ILotusFileSystemDirectory targetDirectory, bool overwrite = false);

        /// <summary>
        /// Удаление элемента из файловой системы и из родительской коллекции узлов.
        /// </summary>
        /// <returns><c>true</c>, если удаление выполнено успешно.</returns>
        bool Delete();

        /// <summary>
        /// Синхронное обновление информации об элементе с диска.
        /// </summary>
        void Refresh();

        /// <summary>
        /// Асинхронное обновление информации и дочерних элементов с диска в фоновом потоке.
        /// </summary>
        /// <param name="cancellationToken">Токен отмены операции.</param>
        /// <returns>Задача асинхронного обновления.</returns>
        Task RefreshAsync(CancellationToken cancellationToken = default);
        #endregion
    }

    /// <summary>
    /// Интерфейс директории файловой системы с поддержкой асинхронной подгрузки содержимого.
    /// </summary>
    public interface ILotusFileSystemDirectory : ILotusFileSystemEntity, ILotusModelExpanded
    {
        #region Methods
        /// <summary>
        /// Асинхронная загрузка дочерних директорий и файлов в фоновом потоке.
        /// </summary>
        /// <param name="forceReload">Принудительно перезагрузить, даже если <see cref="ILotusFileSystemEntity.IsLoaded"/> равен <c>true</c>.</param>
        /// <param name="cancellationToken">Токен отмены операции.</param>
        /// <returns>Задача асинхронной загрузки.</returns>
        Task LoadChildrenAsync(bool forceReload = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// Создание новой вложенной директории на диске и добавление её в дерево.
        /// </summary>
        /// <param name="directoryName">Имя создаваемой директории.</param>
        /// <returns>Созданная директория или <c>null</c> при ошибке.</returns>
        ILotusFileSystemDirectory? CreateSubdirectory(string directoryName);
        #endregion
    }
    /**@}*/
}