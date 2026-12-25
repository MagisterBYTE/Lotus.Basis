using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace Lotus.Core
{
    /** \addtogroup CoreFileSystem
    *@{*/
    /// <summary>
    /// Наблюдатель изменений файловой системы на базе <see cref="FileSystemWatcher"/> с дебаунсингом событий,
    /// фильтрацией служебных файлов (.git, .vs, .idea, .meta) и безопасной синхронизацией дерева <see cref="FileSystemDirectory"/>
    /// в целевом контексте синхронизации (UI-потоке).
    /// </summary>
    public sealed class FileSystemTreeWatcher : IDisposable
    {
        #region Nested types
        /// <summary>
        /// Типы изменений файловой системы.
        /// </summary>
        private enum TWatcherChangeKind
        {
            /// <summary>
            /// Создание файла или директории.
            /// </summary>
            Created,

            /// <summary>
            /// Удаление файла или директории.
            /// </summary>
            Deleted,

            /// <summary>
            /// Переименование файла или директории.
            /// </summary>
            Renamed,

            /// <summary>
            /// Изменение файла или директории.
            /// </summary>
            Changed,

            /// <summary>
            /// Переполнение очереди событий.
            /// </summary>
            Overflow
        }

        /// <summary>
        /// Событие ожидания изменения файловой системы.
        /// </summary>
        private readonly struct PendingFileSystemEvent
        {
            #region Properties
            /// <summary>
            /// Тип изменения файловой системы.
            /// </summary>
            public readonly TWatcherChangeKind Kind;

            /// <summary>
            /// Полный путь к файлу или директории.
            /// </summary>
            public readonly string FullPath;

            /// <summary>
            /// Полный путь к старому файлу или директории.
            /// </summary>
            public readonly string? OldFullPath;
            #endregion

            #region Constructors
            public PendingFileSystemEvent(TWatcherChangeKind kind, string fullPath, string? oldFullPath = null)
            {
                Kind = kind;
                FullPath = fullPath;
                OldFullPath = oldFullPath;
            }
            #endregion
        }
        #endregion

        #region Fields
        private readonly FileSystemDirectory _rootDirectory;
        private readonly SynchronizationContext? _uiContext;
        private readonly ConcurrentQueue<PendingFileSystemEvent> _eventQueue = new();
        private readonly Timer _debounceTimer;
        private readonly int _debounceDelayMs;
        private FileSystemWatcher? _watcher;
        private bool _isEnabled;
        private bool _isDisposed;
        #endregion

        #region Properties
        /// <summary>
        /// Корневая директория, за которой ведётся наблюдение.
        /// </summary>
        public FileSystemDirectory RootDirectory => _rootDirectory;

        /// <summary>
        /// Статус активности наблюдения за файловой системой.
        /// </summary>
        public bool IsEnabled
        {
            get => _isEnabled;
            set
            {
                if (_isDisposed || _isEnabled == value)
                {
                    return;
                }

                _isEnabled = value;
                if (_watcher != null)
                {
                    _watcher.EnableRaisingEvents = value;
                }
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует наблюдатель для указанной корневой директории.
        /// </summary>
        /// <param name="rootDirectory">Корневая директория дерева.</param>
        /// <param name="debounceDelayMs">Задержка группировки (дебаунсинга) событий в миллисекундах.</param>
        /// <param name="autoStart">Запустить наблюдение сразу после создания.</param>
        public FileSystemTreeWatcher(
            FileSystemDirectory rootDirectory,
            int debounceDelayMs = 150,
            bool autoStart = true)
        {
            ArgumentNullException.ThrowIfNull(rootDirectory);

            _rootDirectory = rootDirectory;
            _uiContext = SynchronizationContext.Current;
            _debounceDelayMs = Math.Max(30, debounceDelayMs);
            _debounceTimer = new Timer(OnDebounceTimerElapsed, null, Timeout.Infinite, Timeout.Infinite);

            InitializeWatcher();

            if (autoStart)
            {
                IsEnabled = true;
            }
        }
        #endregion

        #region Initialization & Disposal
        /// <summary>
        /// Инициализация наблюдателя файловой системы.
        /// </summary>
        private void InitializeWatcher()
        {
            var rootPath = _rootDirectory.FullName;
            if (string.IsNullOrWhiteSpace(rootPath) || !Directory.Exists(rootPath))
            {
                return;
            }

            _watcher = new FileSystemWatcher(rootPath)
            {
                IncludeSubdirectories = true,
                InternalBufferSize = 65536,
                NotifyFilter = NotifyFilters.FileName |
                               NotifyFilters.DirectoryName |
                               NotifyFilters.LastWrite |
                               NotifyFilters.Size
            };

            _watcher.Created += OnWatcherCreated;
            _watcher.Deleted += OnWatcherDeleted;
            _watcher.Renamed += OnWatcherRenamed;
            _watcher.Changed += OnWatcherChanged;
            _watcher.Error += OnWatcherError;
        }

        /// <summary>
        /// Освобождение ресурсов наблюдателя и таймера дебаунсинга.
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            _isEnabled = false;

            _debounceTimer.Dispose();

            if (_watcher != null)
            {
                _watcher.EnableRaisingEvents = false;
                _watcher.Created -= OnWatcherCreated;
                _watcher.Deleted -= OnWatcherDeleted;
                _watcher.Renamed -= OnWatcherRenamed;
                _watcher.Changed -= OnWatcherChanged;
                _watcher.Error -= OnWatcherError;
                _watcher.Dispose();
                _watcher = null;
            }

            while (_eventQueue.TryDequeue(out _))
            {
            }
        }
        #endregion

        #region FileSystemWatcher event handlers
        /// <summary>
        /// Обработчик события создания файла или директории.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="args">Аргументы события.</param>
        private void OnWatcherCreated(object sender, FileSystemEventArgs args)
        {
            if (XFilePath.ShouldIgnorePath(args.FullPath)) return;
            EnqueueEvent(new PendingFileSystemEvent(TWatcherChangeKind.Created, args.FullPath));
        }

        /// <summary>
        /// Обработчик события удаления файла или директории.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="args">Аргументы события.</param>
        private void OnWatcherDeleted(object sender, FileSystemEventArgs args)
        {
            if (XFilePath.ShouldIgnorePath(args.FullPath)) return;
            EnqueueEvent(new PendingFileSystemEvent(TWatcherChangeKind.Deleted, args.FullPath));
        }

        /// <summary>
        /// Обработчик события переименования файла или директории.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="args">Аргументы события.</param>
        private void OnWatcherRenamed(object sender, RenamedEventArgs args)
        {
            var ignoreOld = XFilePath.ShouldIgnorePath(args.OldFullPath);
            var ignoreNew = XFilePath.ShouldIgnorePath(args.FullPath);

            if (ignoreOld && ignoreNew) return;

            if (ignoreOld && !ignoreNew)
            {
                EnqueueEvent(new PendingFileSystemEvent(TWatcherChangeKind.Created, args.FullPath));
                return;
            }

            if (!ignoreOld && ignoreNew)
            {
                EnqueueEvent(new PendingFileSystemEvent(TWatcherChangeKind.Deleted, args.OldFullPath));
                return;
            }

            EnqueueEvent(new PendingFileSystemEvent(TWatcherChangeKind.Renamed, args.FullPath, args.OldFullPath));
        }

        /// <summary>
        /// Обработчик события изменения файла или директории.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="args">Аргументы события.</param>
        private void OnWatcherChanged(object sender, FileSystemEventArgs args)
        {
            if (XFilePath.ShouldIgnorePath(args.FullPath)) return;
            EnqueueEvent(new PendingFileSystemEvent(TWatcherChangeKind.Changed, args.FullPath));
        }

        /// <summary>
        /// Обработчик события ошибки наблюдения за файловой системой.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="args">Аргументы события.</param>
        private void OnWatcherError(object sender, ErrorEventArgs args)
        {
            XLogger.LogException(args.GetException());
            EnqueueEvent(new PendingFileSystemEvent(TWatcherChangeKind.Overflow, _rootDirectory.FullName));
        }

        /// <summary>
        /// Добавление события в очередь.
        /// </summary>
        /// <param name="evt">Событие.</param>
        private void EnqueueEvent(PendingFileSystemEvent evt)
        {
            if (_isDisposed || !_isEnabled)
            {
                return;
            }

            _eventQueue.Enqueue(evt);
            try
            {
                _debounceTimer.Change(_debounceDelayMs, Timeout.Infinite);
            }
            catch (ObjectDisposedException)
            {
            }
        }
        #endregion

        #region Batch processing & Synchronization
        /// <summary>
        /// Обработчик таймера дебаунсинга.
        /// </summary>
        /// <param name="state">Состояние таймера.</param>
        private void OnDebounceTimerElapsed(object? state)
        {
            if (_isDisposed || _eventQueue.IsEmpty)
            {
                return;
            }

            var batch = new List<PendingFileSystemEvent>();
            while (_eventQueue.TryDequeue(out var item))
            {
                batch.Add(item);
            }

            if (batch.Count == 0)
            {
                return;
            }

            if (_uiContext != null && SynchronizationContext.Current != _uiContext)
            {
                _uiContext.Post(_ => ApplyBatchOnMainThread(batch), null);
            }
            else
            {
                ApplyBatchOnMainThread(batch);
            }
        }

        /// <summary>
        /// Применение пакета событий на главном потоке.
        /// </summary>
        /// <param name="batch">Пакет событий.</param>
        private void ApplyBatchOnMainThread(List<PendingFileSystemEvent> batch)
        {
            if (_isDisposed)
            {
                return;
            }

            var hasOverflow = false;
            var dirsToRefresh = new HashSet<FileSystemDirectory>();

            for (var i = 0; i < batch.Count; i++)
            {
                var evt = batch[i];
                if (evt.Kind == TWatcherChangeKind.Overflow)
                {
                    hasOverflow = true;
                    break;
                }

                switch (evt.Kind)
                {
                    case TWatcherChangeKind.Created:
                        HandleCreated(evt.FullPath, dirsToRefresh);
                        break;

                    case TWatcherChangeKind.Deleted:
                        HandleDeleted(evt.FullPath, dirsToRefresh);
                        break;

                    case TWatcherChangeKind.Renamed:
                        HandleRenamed(evt.OldFullPath!, evt.FullPath, dirsToRefresh);
                        break;

                    case TWatcherChangeKind.Changed:
                        HandleChanged(evt.FullPath);
                        break;
                }
            }

            if (hasOverflow)
            {
                _ = _rootDirectory.RefreshAsync();
                return;
            }

            foreach (var dir in dirsToRefresh)
            {
                if (dir.IsLoaded && !dir.IsLoading)
                {
                    _ = dir.RefreshAsync();
                }
            }
        }

        /// <summary>
        /// Обработка события создания файла или директории.
        /// </summary>
        /// <param name="fullPath">Полный путь к файлу или директории.</param>
        /// <param name="dirsToRefresh">Список директорий для обновления.</param>
        private void HandleCreated(string fullPath, HashSet<FileSystemDirectory> dirsToRefresh)
        {
            // Если сам узел уже есть в дереве (например, создан из нашего UI), ничего не делаем
            if (FindNodeByPath(fullPath) != null)
            {
                return;
            }

            var parentPath = Path.GetDirectoryName(fullPath);
            if (string.IsNullOrEmpty(parentPath))
            {
                return;
            }

            if (FindNodeByPath(parentPath) is FileSystemDirectory parentDir && parentDir.IsLoaded)
            {
                dirsToRefresh.Add(parentDir);
            }
        }

        /// <summary>
        /// Обработка события удаления файла или директории.
        /// </summary>
        /// <param name="fullPath">Полный путь к файлу или директории.</param>
        /// <param name="dirsToRefresh">Список директорий для обновления.</param>
        private void HandleDeleted(string fullPath, HashSet<FileSystemDirectory> dirsToRefresh)
        {
            var existing = FindNodeByPath(fullPath);
            if (existing == null)
            {
                return;
            }

            if (existing.ParentDirectory is FileSystemDirectory parentDir && parentDir.IsLoaded)
            {
                dirsToRefresh.Add(parentDir);
            }
        }

        /// <summary>
        /// Обработка события переименования файла или директории.
        /// </summary>
        /// <param name="oldFullPath">Полный путь к старому файлу или директории.</param>
        /// <param name="newFullPath">Полный путь к новому файлу или директории.</param>
        /// <param name="dirsToRefresh">Список директорий для обновления.</param>
        private void HandleRenamed(string oldFullPath, string newFullPath, HashSet<FileSystemDirectory> dirsToRefresh)
        {
            var existingOld = FindNodeByPath(oldFullPath);
            var existingNew = FindNodeByPath(newFullPath);

            // Если узел с новым путём уже существует в дереве — переименование выполнено из UI
            if (existingOld == null && existingNew != null)
            {
                return;
            }

            var oldParentPath = Path.GetDirectoryName(oldFullPath);
            var newParentPath = Path.GetDirectoryName(newFullPath);

            if (!string.IsNullOrEmpty(oldParentPath) &&
                FindNodeByPath(oldParentPath) is FileSystemDirectory oldParentDir &&
                oldParentDir.IsLoaded)
            {
                dirsToRefresh.Add(oldParentDir);
            }

            if (!string.IsNullOrEmpty(newParentPath) &&
                FindNodeByPath(newParentPath) is FileSystemDirectory newParentDir &&
                newParentDir.IsLoaded)
            {
                dirsToRefresh.Add(newParentDir);
            }
        }

        /// <summary>
        /// Обработка события изменения файла или директории.
        /// </summary>
        /// <param name="fullPath">Полный путь к файлу или директории.</param>
        private void HandleChanged(string fullPath)
        {
            if (FindNodeByPath(fullPath) is FileSystemFile fileNode)
            {
                fileNode.Refresh();
            }
        }
        #endregion

        #region Lookup & Filtering helpers
        /// <summary>
        /// Поиск уже загруженного узла в дереве по полному пути в файловой системе.
        /// </summary>
        /// <param name="fullPath">Полный путь к файлу или директории.</param>
        /// <returns>Найденный узел или <c>null</c>.</returns>
        public FileSystemEntity? FindNodeByPath(string fullPath)
        {
            if (string.IsNullOrWhiteSpace(fullPath))
            {
                return null;
            }

            var normalizedTarget = XFilePath.NormalizeFullPath(fullPath);
            var normalizedRoot = XFilePath.NormalizeFullPath(_rootDirectory.FullName);

            if (string.Equals(normalizedRoot, normalizedTarget, StringComparison.OrdinalIgnoreCase))
            {
                return _rootDirectory;
            }

            if (!normalizedTarget.StartsWith(normalizedRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            var relative = normalizedTarget.Substring(normalizedRoot.Length + 1);
            var segments = relative.Split(new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar }, StringSplitOptions.RemoveEmptyEntries);

            var currentDir = _rootDirectory;
            for (var i = 0; i < segments.Length; i++)
            {
                if (!currentDir.IsLoaded)
                {
                    return null;
                }

                var segment = segments[i];
                var isLast = i == segments.Length - 1;

                FileSystemEntity? found = null;
                var entities = currentDir.Entities;
                for (var j = 0; j < entities.Count; j++)
                {
                    if (entities[j] is FileSystemEntity candidate &&
                        string.Equals(candidate.Name, segment, StringComparison.OrdinalIgnoreCase))
                    {
                        found = candidate;
                        break;
                    }
                }

                if (found == null)
                {
                    return null;
                }

                if (isLast)
                {
                    return found;
                }

                if (found is FileSystemDirectory nextDir)
                {
                    currentDir = nextDir;
                }
                else
                {
                    return null;
                }
            }

            return null;
        }
        #endregion
    }
    /**@}*/
}
