using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core
{
    /** \addtogroup CoreFileSystem
	*@{*/
    /// <summary>
    /// Элемент файловой системы, представляющий собой директорию.
    /// Поддерживает иерархию <see cref="ILotusTreeNode"/>, асинхронную фоновую загрузку содержимого,
    /// ленивое раскрытие в дереве и синхронизацию операций перетаскивания, переименования и удаления с диском.
    /// </summary>
    [Serializable]
    public class FileSystemDirectory : FileSystemEntity, ILotusFileSystemDirectory, ILotusOwnerObject
    {
        #region Static fields
        protected static readonly PropertyChangedEventArgs PropertyArgsInfo = new(nameof(Info));
        protected static readonly PropertyChangedEventArgs PropertyArgsEntities = new(nameof(Entities));
        #endregion

        #region Static methods
        /// <summary>
        /// Асинхронное построение корневого узла директории с предзагрузкой первого уровня в фоновом потоке.
        /// </summary>
        /// <param name="path">Путь к корневой директории.</param>
        /// <param name="cancellationToken">Токен отмены операции.</param>
        /// <returns>Корневой узел директории с загруженными дочерними элементами.</returns>
        public static async Task<FileSystemDirectory> BuildAsync(string path, CancellationToken cancellationToken = default)
        {
            var dirModel = new FileSystemDirectory(path);
            await dirModel.LoadChildrenAsync(forceReload: true, cancellationToken).ConfigureAwait(false);
            return dirModel;
        }

        /// <summary>
        /// Синхронное рекурсивное построение всего дерева элементов файловой системы по указанному пути.
        /// </summary>
        /// <param name="path">Путь к корневой директории.</param>
        /// <returns>Корневой узел директории.</returns>
        public static FileSystemDirectory BuildRecursive(string path)
        {
            var dirModel = new FileSystemDirectory(path);
            dirModel.LoadRecursiveSync();
            return dirModel;
        }
        #endregion

        #region Fields
        protected internal DirectoryInfo? _info;
        protected internal readonly ObservableCollection<ILotusTreeNode> _entities;
        protected internal CParameters? _parameters;
        private readonly SemaphoreSlim _loadSemaphore = new(1, 1);
        private CancellationTokenSource? _loadCts;
        private bool _isInternalCollectionUpdate;
        #endregion

        #region Properties
        /// <summary>
        /// Наименование директории. При изменении выполняет переименование директории на диске.
        /// </summary>
        public override string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || _name == value)
                {
                    return;
                }

                if (_info != null)
                {
                    Rename(value);
                }
                else
                {
                    _name = value;
                    OnPropertyChanged(PropertyArgsName);
                    RaiseNameChanged();
                }
            }
        }

        /// <summary>
        /// Наблюдаемая коллекция вложенных директорий и файлов.
        /// </summary>
        public ObservableCollection<ILotusTreeNode> Entities => _entities;

        /// <summary>
        /// Коллекция дочерних узлов дерева (<see cref="ILotusTreeNode.IChildNodes"/>).
        /// </summary>
        public override IEnumerable<ILotusTreeNode>? IChildNodes => _entities;

        /// <summary>
        /// Полный путь к директории в файловой системе.
        /// </summary>
        public override string FullName => _info != null ? NormalizePath(_info.FullName) : _name;

        /// <summary>
        /// Признак того, что элемент является директорией (<c>true</c>).
        /// </summary>
        public override bool IsDirectory => true;

        /// <summary>
        /// Признак существования директории на диске.
        /// </summary>
        public override bool Exists
        {
            get
            {
                if (_info == null)
                {
                    return false;
                }

                _info.Refresh();
                return _info.Exists;
            }
        }

        /// <summary>
        /// Информация о директории.
        /// </summary>
        public DirectoryInfo? Info
        {
            get => _info;
            set
            {
                if (!ReferenceEquals(_info, value))
                {
                    _info = value;
                    if (_info != null)
                    {
                        _name = _info.Name;
                    }
                    OnPropertyChanged(PropertyArgsInfo);
                    OnPropertyChanged(PropertyArgsFullName);
                    OnPropertyChanged(PropertyArgsExists);
                }
            }
        }

        /// <summary>
        /// Дополнительные параметры директории (загружаются из <c>Info.json</c> при наличии).
        /// </summary>
        public CParameters? Parameters
        {
            get => _parameters;
            set => _parameters = value;
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="directoryInfo">Информация о директории.</param>
        public FileSystemDirectory(DirectoryInfo directoryInfo)
            : this(directoryInfo?.Name ?? string.Empty, directoryInfo!)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса по полному пути к директории.
        /// </summary>
        /// <param name="fullPath">Полный путь к директории.</param>
        public FileSystemDirectory(string fullPath)
            : this(new DirectoryInfo(fullPath))
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="displayName">Отображаемое имя узла.</param>
        /// <param name="directoryInfo">Информация о директории.</param>
        public FileSystemDirectory(string displayName, DirectoryInfo directoryInfo)
            : base(displayName)
        {
            ArgumentNullException.ThrowIfNull(directoryInfo);

            _info = directoryInfo;
            _entities = new ObservableCollection<ILotusTreeNode>();
            _entities.CollectionChanged += OnEntitiesCollectionChanged;

            LoadMetadataParameters();
        }
        #endregion

        #region System methods
        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Имя директории.</returns>
        public override string ToString() => _name;
        #endregion

        #region Collection synchronization
        /// <summary>
        /// Отслеживание внешних изменений коллекции <see cref="_entities"/> (например, при Drag-and-Drop в дереве).
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="args">Аргументы события.</param>
        private void OnEntitiesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs args)
        {
            if (_isInternalCollectionUpdate)
            {
                return;
            }

            if (args.Action == NotifyCollectionChangedAction.Add && args.NewItems != null)
            {
                for (var i = 0; i < args.NewItems.Count; i++)
                {
                    if (args.NewItems[i] is FileSystemEntity entity)
                    {
                        var entityDir = Path.GetDirectoryName(entity.FullName);
                        var thisDir = FullName;

                        if (!string.IsNullOrEmpty(entityDir) &&
                            !string.Equals(
                                Path.GetFullPath(entityDir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
                                Path.GetFullPath(thisDir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
                                StringComparison.OrdinalIgnoreCase))
                        {
                            // Узел перетащили из другой папки в эту коллекцию — переносим на диске
                            if (!entity.MoveTo(this))
                            {
                                _isInternalCollectionUpdate = true;
                                try
                                {
                                    _entities.Remove(entity);
                                }
                                finally
                                {
                                    _isInternalCollectionUpdate = false;
                                }
                                continue;
                            }
                        }
                        else
                        {
                            entity.SetParentTreeNodeInternal(this);
                        }
                    }
                    else if (args.NewItems[i] is ILotusTreeNode treeNode)
                    {
                        treeNode.IParentTreeNode = this;
                    }
                }

                UpdateChildrenOrder();
            }
            else if (args.Action == NotifyCollectionChangedAction.Move || args.Action == NotifyCollectionChangedAction.Remove)
            {
                UpdateChildrenOrder();
            }
        }

        /// <summary>
        /// Обновление порядковых индексов <see cref="ILotusTreeNode.Order"/> у дочерних элементов.
        /// </summary>
        private void UpdateChildrenOrder()
        {
            for (var i = 0; i < _entities.Count; i++)
            {
                _entities[i].Order = i;
            }
        }
        #endregion

        #region Asynchronous & Lazy loading
        /// <summary>
        /// Обработчик раскрытия узла в UI-дереве (<see cref="ILotusModelExpanded"/>).
        /// Запускает асинхронную фоновую загрузку содержимого директории и предзагрузку дочерних папок без блокировки UI.
        /// </summary>
        /// <param name="viewModel">Элемент ViewModel.</param>
        /// <param name="expanded">Статус раскрытия.</param>
        public void SetModelExpanded(ILotusViewModelHierarchy viewModel, bool expanded)
        {
            if (!expanded)
            {
                return;
            }

            _ = ExpandAndPreloadAsync();
        }

        /// <summary>
        /// Асинхронная загрузка текущей директории (если ещё не загружена) и фоновая предзагрузка дочерних директорий
        /// на один уровень глубже, чтобы в UI сразу отображались стрелки раскрытия у подпапок.
        /// </summary>
        /// <param name="cancellationToken">Токен отмены операции.</param>
        public async Task ExpandAndPreloadAsync(CancellationToken cancellationToken = default)
        {
            if (!_isLoaded)
            {
                await LoadChildrenAsync(forceReload: false, cancellationToken).ConfigureAwait(false);
            }

            // Собираем снимок подпапок для фоновой предзагрузки
            List<FileSystemDirectory>? subDirs = null;
            for (var i = 0; i < _entities.Count; i++)
            {
                if (_entities[i] is FileSystemDirectory subDir && !subDir.IsLoaded && !subDir.IsLoading)
                {
                    subDirs ??= new List<FileSystemDirectory>();
                    subDirs.Add(subDir);
                }
            }

            if (subDirs != null)
            {
                for (var i = 0; i < subDirs.Count; i++)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        break;
                    }

                    await subDirs[i].LoadChildrenAsync(forceReload: false, cancellationToken).ConfigureAwait(false);
                }
            }
        }

        /// <summary>
        /// Асинхронная загрузка дочерних директорий и файлов в фоновом потоке с возвратом обновления коллекции в исходный контекст синхронизации (UI-поток).
        /// </summary>
        /// <param name="forceReload">Принудительно перезагрузить, даже если <see cref="FileSystemEntity.IsLoaded"/> равен <c>true</c>.</param>
        /// <param name="cancellationToken">Токен отмены операции.</param>
        public async Task LoadChildrenAsync(bool forceReload = false, CancellationToken cancellationToken = default)
        {
            if (_info == null)
            {
                return;
            }

            if (!forceReload && (_isLoaded || _isLoading))
            {
                return;
            }

            // Отменяем предыдущую незавершённую загрузку этой папки при принудительном обновлении
            if (forceReload && _loadCts != null)
            {
                _loadCts.Cancel();
                _loadCts.Dispose();
                _loadCts = null;
            }

            var uiContext = SynchronizationContext.Current;

            await _loadSemaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                if (!forceReload && _isLoaded)
                {
                    return;
                }

                _loadCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                var linkedToken = _loadCts.Token;

                SetFlagOnContext(uiContext, () => IsLoading = true);

                var targetDirInfo = _info;

                // Сканируем диск в пуле потоков, не блокируя главный поток UI / Unity
                var scannedItems = await Task.Run(() => ScanDirectoryEntries(targetDirInfo, linkedToken), linkedToken)
                    .ConfigureAwait(false);

                linkedToken.ThrowIfCancellationRequested();

                // Обновляем ObservableCollection строго в контексте UI-потока (если он был захвачен)
                ApplyScannedItemsOnContext(uiContext, scannedItems, () =>
                {
                    IsLoaded = true;
                    IsLoading = false;
                });
            }
            catch (OperationCanceledException)
            {
                SetFlagOnContext(uiContext, () => IsLoading = false);
            }
            catch (Exception exc)
            {
                XLogger.LogException(exc);
                SetFlagOnContext(uiContext, () => IsLoading = false);
            }
            finally
            {
                _loadSemaphore.Release();
            }
        }

        /// <summary>
        /// Сканирование элементов директории в фоновом потоке без доступа к UI-коллекции.
        /// </summary>
        /// <param name="dirInfo">Информация о директории.</param>
        /// <param name="token">Токен отмены операции.</param>
        /// <returns>Список элементов директории.</returns>
        private static List<FileSystemEntity> ScanDirectoryEntries(DirectoryInfo dirInfo, CancellationToken token)
        {
            var result = new List<FileSystemEntity>();

            dirInfo.Refresh();
            if (!dirInfo.Exists)
            {
                return result;
            }

            DirectoryInfo[] subDirs;
            FileInfo[] files;

            try
            {
                subDirs = dirInfo.GetDirectories();
                files = dirInfo.GetFiles();
            }
            catch (UnauthorizedAccessException)
            {
                return result;
            }
            catch (DirectoryNotFoundException)
            {
                return result;
            }

            Array.Sort(subDirs, static (a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
            Array.Sort(files, static (a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));

            var order = 0;

            for (var i = 0; i < subDirs.Length; i++)
            {
                token.ThrowIfCancellationRequested();

                var subDir = subDirs[i];
                if (ShouldIgnoreDirectory(subDir))
                {
                    continue;
                }

                var dirEntity = new FileSystemDirectory(subDir)
                {
                    Order = order++
                };
                result.Add(dirEntity);
            }

            for (var i = 0; i < files.Length; i++)
            {
                token.ThrowIfCancellationRequested();

                var file = files[i];
                if (ShouldIgnoreFile(file))
                {
                    continue;
                }

                var fileEntity = new FileSystemFile(file)
                {
                    Order = order++
                };
                result.Add(fileEntity);
            }

            return result;
        }

        /// <summary>
        /// Применение результатов фонового сканирования в исходном потоке синхронизации.
        /// </summary>
        /// <param name="uiContext">Контекст синхронизации.</param>
        /// <param name="scannedItems">Список элементов директории.</param>
        /// <param name="onCompleted">Действие, выполняемое после завершения применения результатов сканирования.</param>
        private void ApplyScannedItemsOnContext(
            SynchronizationContext? uiContext,
            List<FileSystemEntity> scannedItems,
            Action onCompleted)
        {
            void Apply()
            {
                _isInternalCollectionUpdate = true;
                try
                {
                    for (var i = 0; i < _entities.Count; i++)
                    {
                        if (_entities[i] is FileSystemEntity oldEntity)
                        {
                            oldEntity.SetParentTreeNodeInternal(null);
                        }
                    }

                    _entities.Clear();

                    for (var i = 0; i < scannedItems.Count; i++)
                    {
                        var item = scannedItems[i];
                        item.SetParentTreeNodeInternal(this);
                        _entities.Add(item);
                    }
                }
                finally
                {
                    _isInternalCollectionUpdate = false;
                }

                onCompleted();
            }

            if (uiContext != null && SynchronizationContext.Current != uiContext)
            {
                uiContext.Post(_ => Apply(), null);
            }
            else
            {
                Apply();
            }
        }

        /// <summary>
        /// Установка флага на контексте синхронизации.
        /// </summary>
        /// <param name="uiContext">Контекст синхронизации.</param>
        /// <param name="action">Действие, выполняемое на контексте синхронизации.</param>
        private static void SetFlagOnContext(SynchronizationContext? uiContext, Action action)
        {
            if (uiContext != null && SynchronizationContext.Current != uiContext)
            {
                uiContext.Post(_ => action(), null);
            }
            else
            {
                action();
            }
        }

        /// <summary>
        /// Проверка, нужно ли игнорировать служебную директорию при сканировании.
        /// </summary>
        /// <param name="directoryInfo">Информация о директории.</param>
        /// <returns>Статус проверки.</returns>
        protected virtual bool ShouldIgnoreDirectory(DirectoryInfo directoryInfo)
        {
            var name = directoryInfo.Name;
            return string.Equals(name, ".git", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(name, ".vs", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(name, ".idea", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Проверка, нужно ли игнорировать служебный файл при сканировании.
        /// </summary>
        /// <param name="fileInfo">Информация о файле.</param>
        /// <returns>Статус проверки.</returns>
        protected virtual bool ShouldIgnoreFile(FileInfo fileInfo)
        {
            return string.Equals(fileInfo.Extension, ".meta", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Статическая проверка игнорирования служебных папок для фонового сканирования.
        /// </summary>
        /// <param name="directoryInfo">Информация о директории.</param>
        /// <param name="ignore">Статус проверки.</param>
        /// <returns>Статус проверки.</returns>
        private static bool ShouldIgnoreDirectory(DirectoryInfo directoryInfo, bool ignore = true)
        {
            var name = directoryInfo.Name;
            return string.Equals(name, ".git", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(name, ".vs", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(name, ".idea", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Проверка, нужно ли игнорировать служебный файл при сканировании.
        /// </summary>
        /// <param name="fileInfo">Информация о файле.</param>
        /// <param name="ignore">Статус проверки.</param>
        /// <returns>Статус проверки.</returns>
        private static bool ShouldIgnoreFile(FileInfo fileInfo, bool ignore = true)
        {
            return string.Equals(fileInfo.Extension, ".meta", StringComparison.OrdinalIgnoreCase);
        }
        #endregion

        #region ILotusFileSystemEntity & ILotusFileSystemDirectory methods
        /// <summary>
        /// Проверка объекта и его потомков на удовлетворение указанного предиката.
        /// </summary>
        /// <param name="match">Предикат проверки.</param>
        /// <returns>Статус проверки.</returns>
        public override bool CheckOne(Predicate<ILotusFileSystemEntity?> match)
        {
            ArgumentNullException.ThrowIfNull(match);

            if (match(this))
            {
                return true;
            }

            for (var i = 0; i < _entities.Count; i++)
            {
                if (_entities[i] is ILotusFileSystemEntity entity && entity.CheckOne(match))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Переименование директории в файловой системе с рекурсивным обновлением путей всех загруженных дочерних узлов.
        /// </summary>
        /// <param name="newName">Новое имя директории.</param>
        /// <returns><c>true</c>, если переименование выполнено успешно.</returns>
        public override bool Rename(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName) || _info == null)
            {
                return false;
            }

            try
            {
                var parentDir = _info.Parent?.FullName;
                if (string.IsNullOrEmpty(parentDir))
                {
                    return false;
                }

                var newDirPath = Path.Combine(parentDir, newName);
                if (string.Equals(
                    Path.GetFullPath(_info.FullName).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
                    Path.GetFullPath(newDirPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

#if UNITY_EDITOR
                if (TryGetUnityAssetPath(_info.FullName, out var assetPath))
                {
                    var error = UnityEditor.AssetDatabase.RenameAsset(assetPath, newName);
                    if (!string.IsNullOrEmpty(error))
                    {
                        XLogger.LogError($"Ошибка переименования папки Unity '{assetPath}': {error}");
                        return false;
                    }

                    UnityEditor.AssetDatabase.Refresh();
                    UpdateDirectoryInfoRecursive(new DirectoryInfo(newDirPath));
                    return true;
                }
#endif

                Directory.Move(_info.FullName, newDirPath);

                var oldMeta = _info.FullName + ".meta";
                if (File.Exists(oldMeta))
                {
                    File.Move(oldMeta, newDirPath + ".meta");
                }

                UpdateDirectoryInfoRecursive(new DirectoryInfo(newDirPath));
                return true;
            }
            catch (Exception exc)
            {
                XLogger.LogException(exc);
                return false;
            }
        }

        /// <summary>
        /// Перемещение директории в указанную целевую директорию в файловой системе с защитой от перемещения в саму себя или потомка.
        /// </summary>
        /// <param name="targetDirectory">Целевая директория назначения.</param>
        /// <param name="overwrite">Перезаписать существующую папку при конфликте имён.</param>
        /// <returns><c>true</c>, если перемещение выполнено успешно.</returns>
        public override bool MoveTo(ILotusFileSystemDirectory targetDirectory, bool overwrite = false)
        {
            ArgumentNullException.ThrowIfNull(targetDirectory);

            if (_info == null || !_info.Exists)
            {
                return false;
            }

            // Защита от переноса директории в саму себя или в своего потомка
            if (ReferenceEquals(this, targetDirectory) || this.IsAncestorOf(targetDirectory))
            {
                return false;
            }

            try
            {
                var targetDirPath = Path.Combine(targetDirectory.FullName, _info.Name);
                var normalizedSource = Path.GetFullPath(_info.FullName).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                var normalizedTarget = Path.GetFullPath(targetDirPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

                if (string.Equals(normalizedSource, normalizedTarget, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                if (normalizedTarget.StartsWith(normalizedSource + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                if (Directory.Exists(targetDirPath) && !overwrite)
                {
                    XLogger.LogWarning($"Директория '{targetDirPath}' уже существует в целевой папке.");
                    return false;
                }

#if UNITY_EDITOR
                if (TryGetUnityAssetPath(_info.FullName, out var srcAssetPath) &&
                    TryGetUnityAssetPath(targetDirPath, out var dstAssetPath))
                {
                    if (overwrite && Directory.Exists(targetDirPath))
                    {
                        UnityEditor.AssetDatabase.DeleteAsset(dstAssetPath);
                    }

                    var moveError = UnityEditor.AssetDatabase.MoveAsset(srcAssetPath, dstAssetPath);
                    if (!string.IsNullOrEmpty(moveError))
                    {
                        XLogger.LogError($"Ошибка перемещения папки Unity '{srcAssetPath}' -> '{dstAssetPath}': {moveError}");
                        return false;
                    }

                    UnityEditor.AssetDatabase.Refresh();
                    SyncParentAfterMove(targetDirectory, new DirectoryInfo(targetDirPath));
                    return true;
                }
#endif

                if (overwrite && Directory.Exists(targetDirPath))
                {
                    Directory.Delete(targetDirPath, recursive: true);
                }

                Directory.Move(_info.FullName, targetDirPath);

                var oldMeta = _info.FullName + ".meta";
                if (File.Exists(oldMeta))
                {
                    File.Move(oldMeta, targetDirPath + ".meta", overwrite);
                }

                SyncParentAfterMove(targetDirectory, new DirectoryInfo(targetDirPath));
                return true;
            }
            catch (Exception exc)
            {
                XLogger.LogException(exc);
                return false;
            }
        }

        /// <summary>
        /// Копирование директории и всего её содержимого в целевую директорию.
        /// </summary>
        /// <param name="targetDirectory">Целевая директория назначения.</param>
        /// <param name="overwrite">Перезаписать существующие файлы.</param>
        /// <returns>Созданная копия директории или <c>null</c> при ошибке.</returns>
        public override ILotusFileSystemEntity? CopyTo(ILotusFileSystemDirectory targetDirectory, bool overwrite = false)
        {
            ArgumentNullException.ThrowIfNull(targetDirectory);

            if (_info == null || !_info.Exists)
            {
                return null;
            }

            try
            {
                var targetDirPath = Path.Combine(targetDirectory.FullName, _info.Name);

#if UNITY_EDITOR
                if (TryGetUnityAssetPath(_info.FullName, out var srcAssetPath) &&
                    TryGetUnityAssetPath(targetDirPath, out var dstAssetPath))
                {
                    if (overwrite && Directory.Exists(targetDirPath))
                    {
                        UnityEditor.AssetDatabase.DeleteAsset(dstAssetPath);
                    }

                    if (!UnityEditor.AssetDatabase.CopyAsset(srcAssetPath, dstAssetPath))
                    {
                        XLogger.LogError($"Ошибка копирования папки Unity '{srcAssetPath}' -> '{dstAssetPath}'.");
                        return null;
                    }

                    UnityEditor.AssetDatabase.Refresh();
                    var copiedUnityDir = new FileSystemDirectory(new DirectoryInfo(targetDirPath));
                    targetDirectory.AddTreeNode(copiedUnityDir);
                    return copiedUnityDir;
                }
#endif

                CopyDirectoryRecursive(_info.FullName, targetDirPath, overwrite);

                var copiedDir = new FileSystemDirectory(new DirectoryInfo(targetDirPath));
                targetDirectory.AddTreeNode(copiedDir);
                return copiedDir;
            }
            catch (Exception exc)
            {
                XLogger.LogException(exc);
                return null;
            }
        }

        /// <summary>
        /// Удаление директории со всем её содержимым с диска и из родительской коллекции дерева.
        /// </summary>
        /// <returns><c>true</c>, если удаление выполнено успешно.</returns>
        public override bool Delete()
        {
            if (_info == null)
            {
                return false;
            }

            try
            {
                var fullPath = _info.FullName;

#if UNITY_EDITOR
                if (TryGetUnityAssetPath(fullPath, out var assetPath))
                {
                    if (!UnityEditor.AssetDatabase.DeleteAsset(assetPath))
                    {
                        XLogger.LogError($"Ошибка удаления папки Unity '{assetPath}'.");
                        return false;
                    }

                    UnityEditor.AssetDatabase.Refresh();
                    CleanupAfterDelete();
                    return true;
                }
#endif

                if (Directory.Exists(fullPath))
                {
                    Directory.Delete(fullPath, recursive: true);
                }

                var metaFile = fullPath + ".meta";
                if (File.Exists(metaFile))
                {
                    File.Delete(metaFile);
                }

                CleanupAfterDelete();
                return true;
            }
            catch (Exception exc)
            {
                XLogger.LogException(exc);
                return false;
            }
        }

        /// <summary>
        /// Создание новой вложенной директории на диске и добавление её в дерево.
        /// </summary>
        /// <param name="directoryName">Имя создаваемой директории.</param>
        /// <returns>Созданный узел <see cref="FileSystemDirectory"/> или <c>null</c> при ошибке.</returns>
        public ILotusFileSystemDirectory? CreateSubdirectory(string directoryName)
        {
            if (_info == null || string.IsNullOrWhiteSpace(directoryName))
            {
                return null;
            }

            try
            {
                var newDirPath = Path.Combine(_info.FullName, directoryName);
                var createdInfo = Directory.CreateDirectory(newDirPath);

#if UNITY_EDITOR
                if (TryGetUnityAssetPath(newDirPath, out _))
                {
                    UnityEditor.AssetDatabase.Refresh();
                }
#endif

                var newDirNode = new FileSystemDirectory(createdInfo)
                {
                    IsLoaded = true
                };

                _isInternalCollectionUpdate = true;
                try
                {
                    newDirNode.SetParentTreeNodeInternal(this);
                    newDirNode.Order = _entities.Count;
                    _entities.Add(newDirNode);
                }
                finally
                {
                    _isInternalCollectionUpdate = false;
                }

                return newDirNode;
            }
            catch (Exception exc)
            {
                XLogger.LogException(exc);
                return null;
            }
        }

        /// <summary>
        /// Синхронное обновление метаданных директории и её непосредственных дочерних элементов с диска.
        /// </summary>
        public override void Refresh()
        {
            if (_info == null)
            {
                return;
            }

            _info.Refresh();
            OnPropertyChanged(PropertyArgsExists);

            if (!_info.Exists)
            {
                _isInternalCollectionUpdate = true;
                try
                {
                    _entities.Clear();
                }
                finally
                {
                    _isInternalCollectionUpdate = false;
                }
                IsLoaded = false;
                return;
            }

            var scanned = ScanDirectoryEntries(_info, CancellationToken.None);
            ApplyScannedItemsOnContext(null, scanned, () => IsLoaded = true);
        }

        /// <summary>
        /// Асинхронное обновление содержимого директории с диска в фоновом потоке.
        /// </summary>
        /// <param name="cancellationToken">Токен отмены операции.</param>
        public override Task RefreshAsync(CancellationToken cancellationToken = default)
        {
            return LoadChildrenAsync(forceReload: true, cancellationToken);
        }
        #endregion

        #region Sync & Maintenance methods
        /// <summary>
        /// Синхронное рекурсивное сканирование всей вложенной иерархии директории.
        /// </summary>
        public void LoadRecursiveSync()
        {
            if (_info == null || !_info.Exists)
            {
                return;
            }

            var scanned = ScanDirectoryEntries(_info, CancellationToken.None);
            ApplyScannedItemsOnContext(null, scanned, () => IsLoaded = true);

            for (var i = 0; i < _entities.Count; i++)
            {
                if (_entities[i] is FileSystemDirectory subDir)
                {
                    subDir.LoadRecursiveSync();
                }
            }
        }

        /// <summary>
        /// Рекурсивное обновление <see cref="_info"/> и путей <see cref="FileSystemEntity.FullName"/> у самой директории и всех загруженных потомков.
        /// </summary>
        /// <param name="newDirInfo">Новая информация о директории.</param>
        private void UpdateDirectoryInfoRecursive(DirectoryInfo newDirInfo)
        {
            _info = newDirInfo;
            _name = newDirInfo.Name;
            OnPropertyChanged(PropertyArgsInfo);
            OnPropertyChanged(PropertyArgsName);
            OnPropertyChanged(PropertyArgsFullName);
            OnPropertyChanged(PropertyArgsExists);
            RaiseNameChanged();

            for (var i = 0; i < _entities.Count; i++)
            {
                var child = _entities[i];
                if (child is FileSystemDirectory childDir)
                {
                    childDir.UpdateDirectoryInfoRecursive(new DirectoryInfo(Path.Combine(newDirInfo.FullName, childDir.Name)));
                }
                else if (child is FileSystemFile childFile)
                {
                    childFile.Info = new FileInfo(Path.Combine(newDirInfo.FullName, childFile.Name));
                }
            }
        }

        /// <summary>
        /// Синхронизация дерева узлов после успешного перемещения директории на диске.
        /// </summary>
        /// <param name="targetDirectory">Целевая директория назначения.</param>
        /// <param name="newDirInfo">Новая информация о директории.</param>
        private void SyncParentAfterMove(ILotusFileSystemDirectory targetDirectory, DirectoryInfo newDirInfo)
        {
            _isSyncingParentFromMove = true;
            try
            {
                UpdateDirectoryInfoRecursive(newDirInfo);

                var oldParent = _parentTreeNode;
                if (oldParent != null && !ReferenceEquals(oldParent, targetDirectory))
                {
                    oldParent.RemoveTreeNode(this);
                }

                SetParentTreeNodeInternal(targetDirectory);
                if (targetDirectory.IChildNodes is IList list && !list.Contains(this))
                {
                    list.Add(this);
                }
            }
            finally
            {
                _isSyncingParentFromMove = false;
            }
        }

        /// <summary>
        /// Очистка состояния и удаление узла из родительской директории после удаления с диска.
        /// </summary>
        private void CleanupAfterDelete()
        {
            _isInternalCollectionUpdate = true;
            try
            {
                _entities.Clear();
            }
            finally
            {
                _isInternalCollectionUpdate = false;
            }

            _info = null;
            _isLoaded = false;

            var parent = _parentTreeNode;
            if (parent != null)
            {
                parent.RemoveTreeNode(this);
                SetParentTreeNodeInternal(null);
            }

            OnPropertyChanged(PropertyArgsInfo);
            OnPropertyChanged(PropertyArgsFullName);
            OnPropertyChanged(PropertyArgsExists);
        }

        /// <summary>
        /// Загрузка метаданных параметров директории.
        /// </summary>
        private void LoadMetadataParameters()
        {
            if (_info == null || !_info.Exists)
            {
                return;
            }

            var path = Path.Combine(_info.FullName, "Info.json");
            if (File.Exists(path))
            {
                _parameters = new CParameters();
                _parameters.Load(path);
            }
        }

        /// <summary>
        /// Рекурсивное копирование директории.
        /// </summary>
        /// <param name="sourceDir">Исходная директория.</param>
        /// <param name="targetDir">Целевая директория.</param>
        /// <param name="overwrite">Перезаписать существующие файлы.</param>
        private static void CopyDirectoryRecursive(string sourceDir, string targetDir, bool overwrite)
        {
            Directory.CreateDirectory(targetDir);

            foreach (var dirPath in Directory.GetDirectories(sourceDir, "*", SearchOption.AllDirectories))
            {
                var dirName = Path.GetFileName(dirPath);
                if (string.Equals(dirName, ".git", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(dirName, ".vs", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                Directory.CreateDirectory(dirPath.Replace(sourceDir, targetDir));
            }

            foreach (var filePath in Directory.GetFiles(sourceDir, "*.*", SearchOption.AllDirectories))
            {
                if (filePath.EndsWith(".meta", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var destPath = filePath.Replace(sourceDir, targetDir);
                var destParent = Path.GetDirectoryName(destPath);
                if (!string.IsNullOrEmpty(destParent) && !Directory.Exists(destParent))
                {
                    Directory.CreateDirectory(destParent);
                }

                File.Copy(filePath, destPath, overwrite);
            }
        }

        /// <summary>
        /// Поиск дочерней директории по имени среди уже загруженных элементов.
        /// </summary>
        /// <param name="directoryName">Имя директории.</param>
        /// <returns>Найденная директория или <c>null</c>.</returns>
        public FileSystemDirectory? FindChildDirectory(string directoryName)
        {
            for (var i = 0; i < _entities.Count; i++)
            {
                if (_entities[i] is FileSystemDirectory dir &&
                    string.Equals(dir.Name, directoryName, StringComparison.OrdinalIgnoreCase))
                {
                    return dir;
                }
            }

            return null;
        }

        /// <summary>
        /// Поиск дочернего файла по имени среди уже загруженных элементов.
        /// </summary>
        public FileSystemFile? FindChildFile(string fileName)
        {
            for (var i = 0; i < _entities.Count; i++)
            {
                if (_entities[i] is FileSystemFile file &&
                    string.Equals(file.Name, fileName, StringComparison.OrdinalIgnoreCase))
                {
                    return file;
                }
            }

            return null;
        }
        #endregion

        #region ILotusOwnerObject methods
        /// <summary>
        /// Прикрепление объекта к директории.
        /// </summary>
        /// <param name="ownedObject">Прикрепляемый объект.</param>
        /// <param name="add">Добавить объект в коллекцию.</param>
        public void AttachOwnedObject(ILotusOwnedObject ownedObject, bool add)
        {
            if (ownedObject is ILotusTreeNode treeNode)
            {
                if (add && !_entities.Contains(treeNode))
                {
                    _entities.Add(treeNode);
                }
                else
                {
                    treeNode.IParentTreeNode = this;
                }
            }
        }

        /// <summary>
        /// Открепление объекта от директории.
        /// </summary>
        /// <param name="ownedObject">Открепляемый объект.</param>
        /// <param name="remove">Удалить объект из коллекции.</param>
        public void DetachOwnedObject(ILotusOwnedObject ownedObject, bool remove)
        {
            if (ownedObject is ILotusTreeNode treeNode)
            {
                if (remove && _entities.Contains(treeNode))
                {
                    _entities.Remove(treeNode);
                }
                treeNode.IParentTreeNode = null;
            }
        }

        /// <summary>
        /// Обновление принадлежности объектов директории.
        /// </summary>
        public void UpdateOwnedObjects()
        {
            for (var i = 0; i < _entities.Count; i++)
            {
                var item = _entities[i];
                if (item is FileSystemEntity entity)
                {
                    entity.SetParentTreeNodeInternal(this);
                }
                else
                {
                    item.IParentTreeNode = this;
                }
                item.Order = i;
            }
        }

        /// <summary>
        /// Обработка события обновления объекта.
        /// </summary>
        /// <param name="ownedObject">Обновляемый объект.</param>
        /// <param name="data">Данные обновления.</param>
        /// <param name="dataName">Имя данных обновления.</param>
        /// <returns>Статус обработки события.</returns>
        public bool OnNotifyUpdating(ILotusOwnedObject ownedObject, object? data, string dataName) => true;

        /// <summary>
        /// Обработка события обновления объекта.
        /// </summary>
        /// <param name="ownedObject">Обновляемый объект.</param>
        /// <param name="data">Данные обновления.</param>
        /// <param name="dataName">Имя данных обновления.</param>
        public void OnNotifyUpdated(ILotusOwnedObject ownedObject, object? data, string dataName)
        {
        }
        #endregion
    }
    /**@}*/
}