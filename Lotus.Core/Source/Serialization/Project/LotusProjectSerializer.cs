using System;
using System.IO;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// Контракт проекта или документа (смета, игровой мир, сцена, конфигурация),
    /// поддерживающего идентификацию, версионирование и самосохранение.
    /// </summary>
    public interface ILotusProject : ILotusSerializableObject
    {
        /// <summary>
        /// Отображаемое имя проекта.
        /// </summary>
        string Name { get; set; }

        /// <summary>
        /// Текущая версия формата схемы данных проекта.
        /// </summary>
        int FormatVersion { get; }
    }

    /// <summary>
    /// Контейнер-обертка файла проекта, содержащий метаданные и полезную нагрузку.
    /// </summary>
    /// <typeparam name="TData">Тип данных проекта (доменная модель или корневой DTO).</typeparam>
    public sealed class ProjectEnvelope<TData>
    {
        /// <summary>
        /// Версия схемы данных проекта, с которой был записан файл.
        /// </summary>
        public int FormatVersion { get; set; } = 1;

        /// <summary>
        /// Метка времени сохранения в формате UTC.
        /// </summary>
        public DateTime SavedAtUtc { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Необязательное имя или описание проекта в заголовке файла.
        /// </summary>
        public string? ProjectName { get; set; }

        /// <summary>
        /// Основные данные проекта (модель или DTO).
        /// </summary>
        public TData? Data { get; set; }
    }

    /// <summary>
    /// Специализированный сервис сохранения, загрузки и обновления проектов (смет, документов, игровых миров).
    /// </summary>
    /// <remarks>
    /// Обеспечивает обертку в <see cref="ProjectEnvelope{TData}"/>, проверку версии формата,
    /// изолированный <see cref="SerializationContext"/> для разрешения ссылок по ID,
    /// а также атомарную запись файлов на диск для защиты от повреждения при сбоях.
    /// </remarks>
    /// <typeparam name="TData">Тип корневых данных проекта (модель проекта или его DTO).</typeparam>
    public class ProjectSerializer<TData> where TData : class
    {
        #region Fields
        private readonly ILotusSerializer _serializer;
        private readonly int _currentFormatVersion;
        private readonly Func<int, ProjectEnvelope<TData>, TData?>? _migrationHandler;
        #endregion

        #region Properties
        /// <summary>
        /// Используемый базовый сериализатор.
        /// </summary>
        public ILotusSerializer Serializer => _serializer;

        /// <summary>
        /// Актуальная версия формата проекта, поддерживаемая приложением.
        /// </summary>
        public int CurrentFormatVersion => _currentFormatVersion;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует сервис сериализации проектов.
        /// </summary>
        /// <param name="serializer">Базовый сериализатор (по умолчанию <see cref="SerializationDispatcher.Json"/>).</param>
        /// <param name="currentFormatVersion">Актуальная версия схемы данных проекта.</param>
        /// <param name="migrationHandler">Необязательный обработчик миграции при загрузке файлов более старых версий.</param>
        public ProjectSerializer(
            ILotusSerializer? serializer = null,
            int currentFormatVersion = 1,
            Func<int, ProjectEnvelope<TData>, TData?>? migrationHandler = null)
        {
            if (currentFormatVersion < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(currentFormatVersion), "Версия формата проекта должна быть больше нуля.");
            }

            _serializer = serializer ?? SerializationDispatcher.Json;
            _currentFormatVersion = currentFormatVersion;
            _migrationHandler = migrationHandler;
        }
        #endregion

        #region Save methods
        /// <summary>
        /// Сохраняет проект в указанный файл с атомарной заменой через временный файл.
        /// </summary>
        /// <param name="filePath">Целевой путь к файлу проекта.</param>
        /// <param name="data">Данные проекта (модель или DTO).</param>
        /// <param name="context">Необязательный контекст сериализации (если не передан, создается автоматически).</param>
        /// <param name="createBackup">Создавать резервную копию предыдущего файла (.bak) перед заменой.</param>
        public void SaveToFile(
            string filePath,
            TData data,
            SerializationContext? context = null,
            bool createBackup = false)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Путь к файлу проекта не может быть пустым.", nameof(filePath));
            }

            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var tempFilePath = $"{filePath}.{Guid.NewGuid():N}.tmp";
            var ownsContext = context == null;
            var activeContext = context ?? new SerializationContext();

            try
            {
                var envelope = CreateEnvelope(data);

                using (var stream = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    _serializer.Serialize(stream, envelope, activeContext);
                    stream.Flush(flushToDisk: true);
                }

                CommitTempFile(tempFilePath, filePath, createBackup);
            }
            catch
            {
                TryDeleteFile(tempFilePath);
                throw;
            }
            finally
            {
                if (ownsContext)
                {
                    activeContext.Dispose();
                }
            }
        }

        /// <summary>
        /// Асинхронно сохраняет проект в указанный файл с атомарной заменой.
        /// </summary>
        /// <param name="filePath">Целевой путь к файлу проекта.</param>
        /// <param name="data">Данные проекта (модель или DTO).</param>
        /// <param name="context">Необязательный контекст сериализации (если не передан, создается автоматически).</param>
        /// <param name="createBackup">Создавать резервную копию предыдущего файла (.bak) перед заменой.</param>
        /// <param name="cancellationToken">Токен отмены операции.</param>
        /// <returns>Задача асинхронного сохранения проекта.</returns>
        public async Task SaveToFileAsync(
            string filePath,
            TData data,
            SerializationContext? context = null,
            bool createBackup = false,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Путь к файлу проекта не может быть пустым.", nameof(filePath));
            }

            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var tempFilePath = $"{filePath}.{Guid.NewGuid():N}.tmp";
            var ownsContext = context == null;
            var activeContext = context ?? new SerializationContext();

            try
            {
                var envelope = CreateEnvelope(data);

                using (var stream = new FileStream(
                    tempFilePath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None,
                    bufferSize: 4096,
                    useAsync: true))
                {
                    await _serializer.SerializeAsync(stream, envelope, activeContext, cancellationToken).ConfigureAwait(false);
                    await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
                }

                CommitTempFile(tempFilePath, filePath, createBackup);
            }
            catch
            {
                TryDeleteFile(tempFilePath);
                throw;
            }
            finally
            {
                if (ownsContext)
                {
                    activeContext.Dispose();
                }
            }
        }

        /// <summary>
        /// Сериализует проект в поток внутри обертки <see cref="ProjectEnvelope{TData}"/>.
        /// </summary>
        /// <param name="stream">Целевой поток для записи.</param>
        /// <param name="data">Данные проекта (модель или DTO).</param>
        /// <param name="context">Необязательный контекст сериализации (если не передан, создается автоматически).</param>
        public void SaveToStream(Stream stream, TData data, SerializationContext? context = null)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            var ownsContext = context == null;
            var activeContext = context ?? new SerializationContext();

            try
            {
                var envelope = CreateEnvelope(data);
                _serializer.Serialize(stream, envelope, activeContext);
            }
            finally
            {
                if (ownsContext)
                {
                    activeContext.Dispose();
                }
            }
        }
        #endregion

        #region Load methods
        /// <summary>
        /// Загружает проект из файла с проверкой версии формата и связыванием графа ссылок.
        /// </summary>
        /// <param name="filePath">Путь к файлу проекта.</param>
        /// <param name="context">Необязательный контекст десериализации (например, с предзарегистрированными объектами).</param>
        /// <returns>Загруженный объект проекта.</returns>
        public TData LoadFromFile(string filePath, SerializationContext? context = null)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Путь к файлу проекта не может быть пустым.", nameof(filePath));
            }

            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return LoadFromStream(stream, context);
        }

        /// <summary>
        /// Асинхронно загружает проект из файла.
        /// </summary>
        /// <param name="filePath">Путь к файлу проекта.</param>
        /// <param name="context">Необязательный контекст десериализации (например, с предзарегистрированными объектами).</param>
        /// <param name="cancellationToken">Токен отмены операции.</param>
        /// <returns>Задача асинхронного загрузки проекта.</returns>
        public async Task<TData> LoadFromFileAsync(
            string filePath,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Путь к файлу проекта не может быть пустым.", nameof(filePath));
            }

            using var stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 4096,
                useAsync: true);

            return await LoadFromStreamAsync(stream, context, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Загружает проект из потока с проверкой версии схемы и вызовом миграции при необходимости.
        /// </summary>
        /// <param name="stream">Исходный поток с данными проекта.</param>
        /// <param name="context">Необязательный контекст десериализации (например, с предзарегистрированными объектами).</param>
        /// <returns>Загруженный объект проекта.</returns>
        public TData LoadFromStream(Stream stream, SerializationContext? context = null)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            var ownsContext = context == null;
            var activeContext = context ?? new SerializationContext();

            try
            {
                var envelope = _serializer.Deserialize<ProjectEnvelope<TData>>(stream, activeContext);
                return ExtractAndValidateData(envelope);
            }
            finally
            {
                if (ownsContext)
                {
                    activeContext.Dispose();
                }
            }
        }

        /// <summary>
        /// Асинхронно загружает проект из потока.
        /// </summary>
        /// <param name="stream">Исходный поток с данными проекта.</param>
        /// <param name="context">Необязательный контекст десериализации (например, с предзарегистрированными объектами).</param>
        /// <param name="cancellationToken">Токен отмены операции.</param>
        /// <returns>Задача асинхронного загрузки проекта.</returns>
        public async Task<TData> LoadFromStreamAsync(
            Stream stream,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            var ownsContext = context == null;
            var activeContext = context ?? new SerializationContext();

            try
            {
                var envelope = await _serializer.DeserializeAsync<ProjectEnvelope<TData>>(
                    stream,
                    activeContext,
                    cancellationToken).ConfigureAwait(false);

                return ExtractAndValidateData(envelope);
            }
            finally
            {
                if (ownsContext)
                {
                    activeContext.Dispose();
                }
            }
        }
        #endregion

        #region Populate methods
        /// <summary>
        /// Обновляет состояние уже открытого в приложении проекта данными из файла без пересоздания корневого объекта.
        /// </summary>
        /// <param name="targetProject">Существующий экземпляр проекта.</param>
        /// <param name="filePath">Путь к файлу проекта.</param>
        /// <param name="context">Контекст обновления с зарегистрированными живыми объектами проекта.</param>
        public void PopulateFromFile(TData targetProject, string filePath, SerializationContext? context = null)
        {
            ArgumentNullException.ThrowIfNull(targetProject);

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Путь к файлу проекта не может быть пустым.", nameof(filePath));
            }

            var ownsContext = context == null;
            var activeContext = context ?? new SerializationContext();

            try
            {
                TData loadedData;
                using (var loadContext = new SerializationContext())
                using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    var envelope = _serializer.Deserialize<ProjectEnvelope<TData>>(stream, loadContext);
                    loadedData = ExtractAndValidateData(envelope);
                }

                if (targetProject is ILotusSerializableObject serializableTarget)
                {
                    activeContext.Register(serializableTarget);
                }

                using var dataStream = new MemoryStream();
                _serializer.Serialize(dataStream, loadedData);
                dataStream.Position = 0;
                _serializer.Populate(targetProject, dataStream, activeContext);
            }
            finally
            {
                if (ownsContext)
                {
                    activeContext.Dispose();
                }
            }
        }
        #endregion

        #region Private helpers
        /// <summary>
        /// Создает обертку проекта для записи в файл.
        /// </summary>
        /// <param name="data">Данные проекта (модель или DTO).</param>
        /// <returns>Обертка проекта.</returns>
        private ProjectEnvelope<TData> CreateEnvelope(TData data)
        {
            var project = data as ILotusProject;
            return new ProjectEnvelope<TData>
            {
                FormatVersion = project?.FormatVersion ?? _currentFormatVersion,
                SavedAtUtc = DateTime.UtcNow,
                ProjectName = project?.Name,
                Data = data
            };
        }

        /// <summary>
        /// Извлекает и проверяет данные проекта из обертки.
        /// </summary>
        /// <param name="envelope">Обертка проекта.</param>
        /// <returns>Данные проекта.</returns>
        private TData ExtractAndValidateData(ProjectEnvelope<TData>? envelope)
        {
            if (envelope == null)
            {
                throw new InvalidDataException("Файл проекта пуст или имеет некорректную структуру заголовка.");
            }

            if (envelope.FormatVersion > _currentFormatVersion)
            {
                throw new InvalidDataException(
                    $"Версия файла проекта ({envelope.FormatVersion}) новее поддерживаемой приложением ({_currentFormatVersion}).");
            }

            if (envelope.FormatVersion < _currentFormatVersion && _migrationHandler != null)
            {
                var migrated = _migrationHandler(envelope.FormatVersion, envelope);
                if (migrated == null)
                {
                    throw new InvalidDataException(
                        $"Обработчик миграции вернул null при обновлении проекта с версии {envelope.FormatVersion} до {_currentFormatVersion}.");
                }

                return migrated;
            }

            if (envelope.Data == null)
            {
                throw new InvalidDataException("В файле проекта отсутствуют основные данные (Data == null).");
            }

            return envelope.Data;
        }

        /// <summary>
        /// Фиксирует временный файл в целевой файл.
        /// </summary>
        /// <param name="tempFilePath">Путь к временному файлу.</param>
        /// <param name="targetFilePath">Путь к целевому файлу.</param>
        /// <param name="createBackup">Создавать резервную копию предыдущего файла (.bak) перед заменой.</param>
        private static void CommitTempFile(string tempFilePath, string targetFilePath, bool createBackup)
        {
            if (createBackup && File.Exists(targetFilePath))
            {
                var backupFilePath = targetFilePath + ".bak";
                File.Move(targetFilePath, backupFilePath, overwrite: true);
            }

            File.Move(tempFilePath, targetFilePath, overwrite: true);
        }

        /// <summary>
        /// Пытается удалить файл.
        /// </summary>
        /// <param name="filePath">Путь к файлу.</param>
        private static void TryDeleteFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch
            {
                // Игнорируем ошибки очистки временного файла при обработке основного исключения
            }
        }
        #endregion
    }
    /**@}*/
}
