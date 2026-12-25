using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core
{
    /** \addtogroup CoreFileSystem
    *@{*/
    /// <summary>
    /// Базовый абстрактный класс элемента файловой системы с поддержкой иерархии <see cref="ILotusTreeNode"/>
    /// и синхронизацией операций перемещения, переименования и удаления с диском.
    /// </summary>
    [Serializable]
    public abstract class FileSystemEntity : Nameable, ILotusFileSystemEntity, ILotusOwnedObject
    {
        #region Static fields
        protected static readonly PropertyChangedEventArgs PropertyArgsFullName = new(nameof(FullName));
        protected static readonly PropertyChangedEventArgs PropertyArgsExists = new(nameof(Exists));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsLoading = new(nameof(IsLoading));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsLoaded = new(nameof(IsLoaded));
        protected static readonly PropertyChangedEventArgs PropertyArgsOrder = new(nameof(Order));
        protected static readonly PropertyChangedEventArgs PropertyArgsParentTreeNode = new(nameof(IParentTreeNode));
        #endregion

        #region Fields
        protected internal int _order;
        protected internal ILotusTreeNode? _parentTreeNode;
        protected internal bool _isLoading;
        protected internal bool _isLoaded;
        protected internal bool _isSyncingParentFromMove;
        #endregion

        #region Properties
        /// <summary>
        /// Порядок следования узла среди соседних узлов.
        /// </summary>
        public int Order
        {
            get => _order;
            set
            {
                if (_order != value)
                {
                    _order = value;
                    OnPropertyChanged(PropertyArgsOrder);
                }
            }
        }

        /// <summary>
        /// Родительский узел дерева. При назначении новой директории автоматически синхронизирует
        /// расположение элемента в файловой системе, если не отключена синхронизация.
        /// </summary>
        public ILotusTreeNode? IParentTreeNode
        {
            get => _parentTreeNode;
            set
            {
                if (ReferenceEquals(_parentTreeNode, value))
                {
                    return;
                }

                // Если узел перенесли в другую директорию через дерево и он не находится в процессе MoveTo/Attach
                if (!_isSyncingParentFromMove &&
                    _parentTreeNode != null &&
                    value is ILotusFileSystemDirectory targetDir)
                {
                    var currentParentDir = Path.GetDirectoryName(FullName);
                    var targetPath = targetDir.FullName;

                    if (!string.IsNullOrEmpty(currentParentDir) &&
                        !string.Equals(
                            Path.GetFullPath(currentParentDir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
                            Path.GetFullPath(targetPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
                            StringComparison.OrdinalIgnoreCase))
                    {
                        if (!MoveTo(targetDir))
                        {
                            return;
                        }
                    }
                }

                _parentTreeNode = value;
                OnPropertyChanged(PropertyArgsParentTreeNode);
            }
        }

        /// <summary>
        /// Коллекция дочерних узлов дерева.
        /// </summary>
        public abstract IEnumerable<ILotusTreeNode>? IChildNodes { get; }

        /// <summary>
        /// Родительский объект владелец (зеркалирует <see cref="IParentTreeNode"/>).
        /// </summary>
        public ILotusOwnerObject? IOwner
        {
            get => _parentTreeNode as ILotusOwnerObject;
            set
            {
                if (value is ILotusTreeNode treeNode)
                {
                    IParentTreeNode = treeNode;
                }
                else if (value == null)
                {
                    IParentTreeNode = null;
                }
            }
        }

        /// <summary>
        /// Полный путь к элементу в файловой системе.
        /// </summary>
        public abstract string FullName { get; }

        /// <summary>
        /// Признак того, что элемент является директорией.
        /// </summary>
        public abstract bool IsDirectory { get; }

        /// <summary>
        /// Признак существования элемента в файловой системе.
        /// </summary>
        public abstract bool Exists { get; }

        /// <summary>
        /// Флаг выполнения асинхронной загрузки содержимого в фоновом потоке.
        /// </summary>
        public bool IsLoading
        {
            get => _isLoading;
            protected set
            {
                if (_isLoading != value)
                {
                    _isLoading = value;
                    OnPropertyChanged(PropertyArgsIsLoading);
                }
            }
        }

        /// <summary>
        /// Флаг завершения загрузки содержимого элемента.
        /// </summary>
        public bool IsLoaded
        {
            get => _isLoaded;
            protected set
            {
                if (_isLoaded != value)
                {
                    _isLoaded = value;
                    OnPropertyChanged(PropertyArgsIsLoaded);
                }
            }
        }

        /// <summary>
        /// Родительская директория элемента файловой системы.
        /// </summary>
        public ILotusFileSystemDirectory? ParentDirectory => _parentTreeNode as ILotusFileSystemDirectory;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        protected FileSystemEntity()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанным именем.
        /// </summary>
        /// <param name="name">Наименование элемента.</param>
        protected FileSystemEntity(string name)
            : base(name)
        {
        }
        #endregion

        #region Internal helpers
        /// <summary>
        /// Внутренняя установка родительского узла без запуска перемещения на диске.
        /// </summary>
        /// <param name="parent">Новый родительский узел.</param>
        protected internal void SetParentTreeNodeInternal(ILotusTreeNode? parent)
        {
            if (!ReferenceEquals(_parentTreeNode, parent))
            {
                _parentTreeNode = parent;
                OnPropertyChanged(PropertyArgsParentTreeNode);
            }
        }

        /// <summary>
        /// Нормализация пути для корректной работы в Unity и .NET.
        /// </summary>
        /// <param name="path">Исходный путь.</param>
        /// <returns>Нормализованный путь.</returns>
        protected static string NormalizePath(string path)
        {
#if UNITY_2017_1_OR_NEWER
            return path.Replace(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
#else
            return path.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
#endif
        }

#if UNITY_EDITOR
        /// <summary>
        /// Проверка, находится ли указанный полный путь внутри папки Assets текущего проекта Unity.
        /// </summary>
        /// <param name="fullPath">Полный путь в файловой системе.</param>
        /// <param name="assetRelativePath">Относительный путь формата <c>Assets/...</c>.</param>
        /// <returns><c>true</c>, если путь относится к базе ассетов Unity.</returns>
        protected static bool TryGetUnityAssetPath(string fullPath, out string assetRelativePath)
        {
            assetRelativePath = string.Empty;
            if (string.IsNullOrEmpty(fullPath))
            {
                return false;
            }

            var normalizedFull = Path.GetFullPath(fullPath).Replace('\\', '/');
            var dataPath = Path.GetFullPath(UnityEngine.Application.dataPath).Replace('\\', '/');

            if (normalizedFull.StartsWith(dataPath, StringComparison.OrdinalIgnoreCase))
            {
                var suffix = normalizedFull.Substring(dataPath.Length);
                assetRelativePath = "Assets" + suffix;
                return true;
            }

            return false;
        }
#endif
        #endregion

        #region ILotusFileSystemEntity methods
        /// <summary>
        /// Проверка объекта на удовлетворение указанного предиката.
        /// </summary>
        /// <param name="match">Предикат проверки.</param>
        /// <returns>Статус проверки.</returns>
        public virtual bool CheckOne(Predicate<ILotusFileSystemEntity?> match)
        {
            ArgumentNullException.ThrowIfNull(match);
            return match(this);
        }

        /// <summary>
        /// Переименование элемента в файловой системе.
        /// </summary>
        /// <param name="newName">Новое имя элемента.</param>
        /// <returns><c>true</c>, если переименование выполнено успешно.</returns>
        public abstract bool Rename(string newName);

        /// <summary>
        /// Перемещение элемента в указанную целевую директорию в файловой системе.
        /// </summary>
        /// <param name="targetDirectory">Целевая директория назначения.</param>
        /// <param name="overwrite">Перезаписать существующий элемент при конфликте имён.</param>
        /// <returns><c>true</c>, если перемещение выполнено успешно.</returns>
        public abstract bool MoveTo(ILotusFileSystemDirectory targetDirectory, bool overwrite = false);

        /// <summary>
        /// Копирование элемента в указанную целевую директорию в файловой системе.
        /// </summary>
        /// <param name="targetDirectory">Целевая директория назначения.</param>
        /// <param name="overwrite">Перезаписать существующие файлы.</param>
        /// <returns>Созданная копия элемента или <c>null</c> в случае ошибки.</returns>
        public abstract ILotusFileSystemEntity? CopyTo(ILotusFileSystemDirectory targetDirectory, bool overwrite = false);

        /// <summary>
        /// Удаление элемента из файловой системы и из родительской коллекции узлов.
        /// </summary>
        /// <returns><c>true</c>, если удаление выполнено успешно.</returns>
        public abstract bool Delete();

        /// <summary>
        /// Синхронное обновление информации об элементе с диска.
        /// </summary>
        public abstract void Refresh();

        /// <summary>
        /// Асинхронное обновление информации и дочерних элементов с диска в фоновом потоке.
        /// </summary>
        /// <param name="cancellationToken">Токен отмены операции.</param>
        /// <returns>Задача асинхронного обновления.</returns>
        public virtual Task RefreshAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Refresh();
            return Task.CompletedTask;
        }
        #endregion
    }
    /**@}*/
}
