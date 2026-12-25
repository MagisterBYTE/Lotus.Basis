using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;

namespace Lotus.Core
{
    /** \addtogroup CoreFileSystem
	*@{*/
    /// <summary>
    /// Элемент файловой системы, представляющий собой файл.
    /// Синхронизирует переименование, перемещение, копирование и удаление с файловой системой и Unity AssetDatabase.
    /// </summary>
    [Serializable]
    public class FileSystemFile : FileSystemEntity
    {
        #region Static fields
        protected static readonly PropertyChangedEventArgs PropertyArgsInfo = new(nameof(Info));
        protected static readonly PropertyChangedEventArgs PropertyArgsExtension = new(nameof(Extension));
        protected static readonly PropertyChangedEventArgs PropertyArgsLength = new(nameof(Length));
        #endregion

        #region Fields
        protected internal FileInfo? _info;
        #endregion

        #region Properties
        /// <summary>
        /// Наименование файла. При изменении выполняет переименование файла на диске.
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
        /// Коллекция дочерних узлов (для файла всегда <c>null</c>).
        /// </summary>
        public override IEnumerable<ILotusTreeNode>? IChildNodes => null;

        /// <summary>
        /// Полный путь к файлу в файловой системе.
        /// </summary>
        public override string FullName => _info != null ? NormalizePath(_info.FullName) : _name;

        /// <summary>
        /// Признак того, что элемент является директорией (<c>false</c>).
        /// </summary>
        public override bool IsDirectory => false;

        /// <summary>
        /// Признак существования файла на диске.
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
        /// Расширение файла (с начальной точкой).
        /// </summary>
        public string Extension => _info?.Extension ?? Path.GetExtension(_name);

        /// <summary>
        /// Размер файла в байтах (либо -1, если файл не существует).
        /// </summary>
        public long Length => Exists && _info != null ? _info.Length : -1L;

        /// <summary>
        /// Информация о файле.
        /// </summary>
        public FileInfo? Info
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
                        _isLoaded = true;
                    }
                    OnPropertyChanged(PropertyArgsInfo);
                    OnPropertyChanged(PropertyArgsFullName);
                    OnPropertyChanged(PropertyArgsExtension);
                    OnPropertyChanged(PropertyArgsLength);
                    OnPropertyChanged(PropertyArgsExists);
                }
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="fileInfo">Данные о файле.</param>
        public FileSystemFile(FileInfo fileInfo)
            : base(fileInfo?.Name ?? string.Empty)
        {
            ArgumentNullException.ThrowIfNull(fileInfo);
            _info = fileInfo;
            _isLoaded = true;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса по полному пути к файлу.
        /// </summary>
        /// <param name="fullPath">Полный путь к файлу.</param>
        public FileSystemFile(string fullPath)
            : this(new FileInfo(fullPath))
        {
        }
        #endregion

        #region System methods
        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Имя файла.</returns>
        public override string ToString() => _name;
        #endregion

        #region ILotusFileSystemEntity methods
        /// <summary>
        /// Переименование файла в файловой системе.
        /// </summary>
        /// <param name="newName">Новое имя файла (с расширением или без него).</param>
        /// <returns><c>true</c>, если переименование выполнено успешно.</returns>
        public override bool Rename(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName) || _info == null)
            {
                return false;
            }

            try
            {
                var newFilePath = XFilePath.GetPathForRenameFile(_info.FullName, newName);
                if (string.Equals(
                    Path.GetFullPath(_info.FullName),
                    Path.GetFullPath(newFilePath),
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

#if UNITY_EDITOR
                if (TryGetUnityAssetPath(_info.FullName, out var assetPath))
                {
                    var nameWithoutExt = Path.GetFileNameWithoutExtension(newFilePath);
                    var error = UnityEditor.AssetDatabase.RenameAsset(assetPath, nameWithoutExt);
                    if (!string.IsNullOrEmpty(error))
                    {
                        XLogger.LogError($"Ошибка переименования ассета Unity '{assetPath}': {error}");
                        return false;
                    }

                    UnityEditor.AssetDatabase.Refresh();
                    UpdateFileInfoAfterDiskChange(new FileInfo(newFilePath));
                    return true;
                }
#endif

                File.Move(_info.FullName, newFilePath);

                var oldMeta = _info.FullName + ".meta";
                if (File.Exists(oldMeta))
                {
                    File.Move(oldMeta, newFilePath + ".meta");
                }

                UpdateFileInfoAfterDiskChange(new FileInfo(newFilePath));
                return true;
            }
            catch (Exception exc)
            {
                XLogger.LogException(exc);
                return false;
            }
        }

        /// <summary>
        /// Перемещение файла в указанную целевую директорию в файловой системе.
        /// </summary>
        /// <param name="targetDirectory">Целевая директория назначения.</param>
        /// <param name="overwrite">Перезаписать существующий файл при конфликте имён.</param>
        /// <returns><c>true</c>, если перемещение выполнено успешно.</returns>
        public override bool MoveTo(ILotusFileSystemDirectory targetDirectory, bool overwrite = false)
        {
            ArgumentNullException.ThrowIfNull(targetDirectory);

            if (_info == null || !_info.Exists)
            {
                return false;
            }

            try
            {
                var targetFilePath = Path.Combine(targetDirectory.FullName, _info.Name);
                if (string.Equals(
                    Path.GetFullPath(_info.FullName),
                    Path.GetFullPath(targetFilePath),
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                if (File.Exists(targetFilePath) && !overwrite)
                {
                    XLogger.LogWarning($"Файл '{targetFilePath}' уже существует в целевой директории.");
                    return false;
                }

#if UNITY_EDITOR
                if (TryGetUnityAssetPath(_info.FullName, out var srcAssetPath) &&
                    TryGetUnityAssetPath(targetFilePath, out var dstAssetPath))
                {
                    if (overwrite && File.Exists(targetFilePath))
                    {
                        UnityEditor.AssetDatabase.DeleteAsset(dstAssetPath);
                    }

                    var moveError = UnityEditor.AssetDatabase.MoveAsset(srcAssetPath, dstAssetPath);
                    if (!string.IsNullOrEmpty(moveError))
                    {
                        XLogger.LogError($"Ошибка перемещения ассета Unity '{srcAssetPath}' -> '{dstAssetPath}': {moveError}");
                        return false;
                    }

                    UnityEditor.AssetDatabase.Refresh();
                    SyncParentAfterMove(targetDirectory, new FileInfo(targetFilePath));
                    return true;
                }
#endif

                File.Move(_info.FullName, targetFilePath, overwrite);

                var oldMeta = _info.FullName + ".meta";
                if (File.Exists(oldMeta))
                {
                    File.Move(oldMeta, targetFilePath + ".meta", overwrite);
                }

                SyncParentAfterMove(targetDirectory, new FileInfo(targetFilePath));
                return true;
            }
            catch (Exception exc)
            {
                XLogger.LogException(exc);
                return false;
            }
        }

        /// <summary>
        /// Копирование файла в указанную целевую директорию в файловой системе.
        /// </summary>
        /// <param name="targetDirectory">Целевая директория назначения.</param>
        /// <param name="overwrite">Перезаписать существующий файл.</param>
        /// <returns>Созданный экземпляр <see cref="FileSystemFile"/> или <c>null</c> при ошибке.</returns>
        public override ILotusFileSystemEntity? CopyTo(ILotusFileSystemDirectory targetDirectory, bool overwrite = false)
        {
            ArgumentNullException.ThrowIfNull(targetDirectory);

            if (_info == null || !_info.Exists)
            {
                return null;
            }

            try
            {
                var targetFilePath = Path.Combine(targetDirectory.FullName, _info.Name);

#if UNITY_EDITOR
                if (TryGetUnityAssetPath(_info.FullName, out var srcAssetPath) &&
                    TryGetUnityAssetPath(targetFilePath, out var dstAssetPath))
                {
                    if (overwrite && File.Exists(targetFilePath))
                    {
                        UnityEditor.AssetDatabase.DeleteAsset(dstAssetPath);
                    }

                    if (!UnityEditor.AssetDatabase.CopyAsset(srcAssetPath, dstAssetPath))
                    {
                        XLogger.LogError($"Ошибка копирования ассета Unity '{srcAssetPath}' -> '{dstAssetPath}'.");
                        return null;
                    }

                    UnityEditor.AssetDatabase.Refresh();
                    var copiedUnityFile = new FileSystemFile(new FileInfo(targetFilePath));
                    targetDirectory.AddTreeNode(copiedUnityFile);
                    return copiedUnityFile;
                }
#endif

                File.Copy(_info.FullName, targetFilePath, overwrite);

                var copiedFile = new FileSystemFile(new FileInfo(targetFilePath));
                targetDirectory.AddTreeNode(copiedFile);
                return copiedFile;
            }
            catch (Exception exc)
            {
                XLogger.LogException(exc);
                return null;
            }
        }

        /// <summary>
        /// Удаление файла с диска (включая сопутствующий .meta файл) и из родительской директории дерева.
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
                        XLogger.LogError($"Ошибка удаления ассета Unity '{assetPath}'.");
                        return false;
                    }

                    UnityEditor.AssetDatabase.Refresh();
                    CleanupAfterDelete();
                    return true;
                }
#endif

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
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
        /// Синхронное обновление метаданных файла с диска.
        /// </summary>
        public override void Refresh()
        {
            if (_info != null)
            {
                _info.Refresh();
                OnPropertyChanged(PropertyArgsExists);
                OnPropertyChanged(PropertyArgsLength);
            }
        }
        #endregion

        #region Helper methods
        /// <summary>
        /// Обновление <see cref="_info"/> и уведомление об изменении свойств после операции на диске.
        /// </summary>
        /// <param name="newInfo">Новый объект <see cref="FileInfo"/>.</param>
        private void UpdateFileInfoAfterDiskChange(FileInfo newInfo)
        {
            _info = newInfo;
            _name = newInfo.Name;
            OnPropertyChanged(PropertyArgsInfo);
            OnPropertyChanged(PropertyArgsName);
            OnPropertyChanged(PropertyArgsFullName);
            OnPropertyChanged(PropertyArgsExtension);
            OnPropertyChanged(PropertyArgsLength);
            OnPropertyChanged(PropertyArgsExists);
            RaiseNameChanged();
        }

        /// <summary>
        /// Синхронизация дерева узлов после успешного перемещения файла на диске.
        /// </summary>
        /// <param name="targetDirectory">Целевая директория.</param>
        /// <param name="newInfo">Новый <see cref="FileInfo"/>.</param>
        private void SyncParentAfterMove(ILotusFileSystemDirectory targetDirectory, FileInfo newInfo)
        {
            _isSyncingParentFromMove = true;
            try
            {
                UpdateFileInfoAfterDiskChange(newInfo);

                var oldParent = _parentTreeNode;
                if (oldParent != null && !ReferenceEquals(oldParent, targetDirectory))
                {
                    oldParent.RemoveTreeNode(this);
                }

                SetParentTreeNodeInternal(targetDirectory);
                if (targetDirectory.IChildNodes is System.Collections.IList list && !list.Contains(this))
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
            OnPropertyChanged(PropertyArgsLength);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Модификация имени файла путём удаления его определённой части.
        /// </summary>
        /// <param name="searchOption">Опции поиска.</param>
        /// <param name="check">Проверяемая строка.</param>
        /// <returns><c>true</c>, если имя файла было изменено.</returns>
        public bool ModifyNameOfRemove(TStringSearchOption searchOption, string check)
        {
            if (_info == null || string.IsNullOrEmpty(check))
            {
                return false;
            }

            var fileName = Path.GetFileNameWithoutExtension(_info.Name);
            var ext = _info.Extension;

            switch (searchOption)
            {
                case TStringSearchOption.Start:
                    {
                        if (fileName.StartsWith(check, StringComparison.Ordinal))
                        {
                            return Rename(fileName.Substring(check.Length) + ext);
                        }
                    }
                    break;
                case TStringSearchOption.End:
                    {
                        if (fileName.EndsWith(check, StringComparison.Ordinal))
                        {
                            return Rename(fileName.Substring(0, fileName.Length - check.Length) + ext);
                        }
                    }
                    break;
                case TStringSearchOption.Contains:
                    {
                        var index = fileName.IndexOf(check, StringComparison.Ordinal);
                        if (index > -1)
                        {
                            return Rename(fileName.Remove(index, check.Length) + ext);
                        }
                    }
                    break;
                case TStringSearchOption.Equal:
                    {
                        if (string.Equals(fileName, check, StringComparison.Ordinal))
                        {
                            return Rename(ext);
                        }
                    }
                    break;
            }

            return false;
        }

        /// <summary>
        /// Модификация имени файла путём замены его определённой части.
        /// </summary>
        /// <param name="searchOption">Опции поиска.</param>
        /// <param name="source">Искомая строка.</param>
        /// <param name="target">Целевая строка.</param>
        /// <returns><c>true</c>, если имя файла было изменено.</returns>
        public bool ModifyNameOfReplace(TStringSearchOption searchOption, string source, string target)
        {
            if (_info == null || string.IsNullOrEmpty(source))
            {
                return false;
            }

            var fileName = Path.GetFileNameWithoutExtension(_info.Name);
            var ext = _info.Extension;

            switch (searchOption)
            {
                case TStringSearchOption.Start:
                    {
                        if (fileName.StartsWith(source, StringComparison.Ordinal))
                        {
                            return Rename(target + fileName.Substring(source.Length) + ext);
                        }
                    }
                    break;
                case TStringSearchOption.End:
                    {
                        if (fileName.EndsWith(source, StringComparison.Ordinal))
                        {
                            return Rename(fileName.Substring(0, fileName.Length - source.Length) + target + ext);
                        }
                    }
                    break;
                case TStringSearchOption.Contains:
                    {
                        if (fileName.Contains(source, StringComparison.Ordinal))
                        {
                            return Rename(fileName.Replace(source, target) + ext);
                        }
                    }
                    break;
                case TStringSearchOption.Equal:
                    {
                        if (string.Equals(fileName, source, StringComparison.Ordinal))
                        {
                            return Rename(target + ext);
                        }
                    }
                    break;
            }

            return false;
        }
        #endregion
    }
    /**@}*/
}