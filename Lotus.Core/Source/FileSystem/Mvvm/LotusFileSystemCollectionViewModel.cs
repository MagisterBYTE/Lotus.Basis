using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core
{
    /** \addtogroup CoreFileSystem
    *@{*/
    /// <summary>
    /// Коллекция элементов ViewModel для отображения и управления иерархией файловой системы.
    /// Обеспечивает асинхронную загрузку дерева, синхронизацию перетаскивания, копирования и удаления с диском.
    /// </summary>
    public class FileSystemCollectionViewModel : CollectionViewModelHierarchy<FileSystemViewModel, ILotusFileSystemEntity>
    {
        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует коллекцию файловой системы.
        /// </summary>
        public FileSystemCollectionViewModel()
            : base("FileSystemTree")
        {
        }

        /// <summary>
        /// Конструктор инициализирует коллекцию с указанным именем.
        /// </summary>
        /// <param name="name">Наименование коллекции.</param>
        public FileSystemCollectionViewModel(string name)
            : base(name)
        {
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Асинхронная инициализация дерева по корневому пути без блокировки UI-потока.
        /// </summary>
        /// <param name="rootPath">Путь к корневой директории.</param>
        /// <param name="expandRoot">Автоматически раскрыть корневой узел после загрузки.</param>
        /// <param name="cancellationToken">Токен отмены операции.</param>
        /// <returns>Задача асинхронной загрузки.</returns>
        public async Task LoadRootAsync(string rootPath, bool expandRoot = true, CancellationToken cancellationToken = default)
        {
            var rootDirectory = await FileSystemDirectory.BuildAsync(rootPath, cancellationToken);
            Source = rootDirectory;

            if (expandRoot && Count > 0 && _arrayOfItems[0] != null)
            {
                _arrayOfItems[0]!.IsExpanded = true;
            }
        }
        #endregion

        #region ILotusCollectionViewModelHierarchy methods
        /// <summary>
        /// Создание экземпляра <see cref="FileSystemViewModel"/> для указанной сущности файловой системы.
        /// </summary>
        /// <param name="model">Модель сущности.</param>
        /// <param name="parent">Родительский элемент ViewModel.</param>
        /// <returns>Созданный элемент <see cref="FileSystemViewModel"/>.</returns>
        public override ILotusViewModelHierarchy CreateViewModelHierarchy(object model, ILotusViewModelHierarchy? parent)
        {
            if (model is ILotusFileSystemEntity entity)
            {
                return new FileSystemViewModel(entity, parent);
            }

            return base.CreateViewModelHierarchy(model, parent);
        }

        /// <summary>
        /// Перемещение или копирование узла в дереве с реальным отражением операции в файловой системе.
        /// </summary>
        /// <param name="source">Перетаскиваемый узел.</param>
        /// <param name="target">Целевой узел-ориентир.</param>
        /// <param name="position">Позиция вставки относительно <paramref name="target"/>.</param>
        /// <param name="isCopy">Признак копирования вместо перемещения.</param>
        /// <returns><c>true</c>, если операция выполнена успешно.</returns>
        public override bool MoveNode(
            ILotusViewModelHierarchy source,
            ILotusViewModelHierarchy? target,
            TTreeViewNodeDropPosition? position,
            bool isCopy = false)
        {
            if (source == null || target == null || position == null)
            {
                return false;
            }

            // При копировании (Ctrl + Drag) дублируем файл или директорию на диске через CopyTo
            if (isCopy)
            {
                var targetParent = position.Value == TTreeViewNodeDropPosition.Into
                    ? target
                    : target.IParent;

                if (source.Model is ILotusFileSystemEntity srcEntity &&
                    targetParent?.Model is ILotusFileSystemDirectory dstDir)
                {
                    var copied = srcEntity.CopyTo(dstDir);
                    if (copied != null && targetParent is FileSystemViewModel parentVm && position.Value == TTreeViewNodeDropPosition.Into)
                    {
                        parentVm.IsExpanded = true;
                    }
                    return copied != null;
                }

                return false;
            }

            // При перемещении CollectionViewModelHierarchy переносит узел,
            // а FileSystemDirectory синхронизирует MoveTo с диском
            return base.MoveNode(source, target, position, isCopy: false);
        }
        #endregion

        #region List methods
        /// <summary>
        /// Удаление выбранного элемента из дерева и из файловой системы.
        /// </summary>
        public override void DeleteSelectedItem()
        {
            if (SelectedViewModel?.Model is not ILotusFileSystemEntity entity)
            {
                return;
            }

            // Запрещаем удаление корневого узла дерева
            if (SelectedViewModel.IsRoot)
            {
                return;
            }

            SelectedViewModel = null;
            SelectedIndex = -1;

            entity.Delete();
        }
        #endregion
    }
    /**@}*/
}
