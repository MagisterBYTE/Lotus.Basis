using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;

using Lotus.Core.Serialization;

namespace Lotus.Core
{
    /** \addtogroup CoreStorage
    *@{*/
    /// <summary>
    /// Файловая реализация <see cref="ILotusDataStorage"/>: рабочий набор в памяти,
    /// сброс на диск при <see cref="SaveChanges"/> / <see cref="SaveChangesAsync"/>.
    /// </summary>
    public class DataStorageFile : DataStorageInMemory
    {
        #region Const
        /// <summary>
        /// Расширение для формата Json.
        /// </summary>
        public const string JsonExtension = ".json";

        /// <summary>
        /// Расширение для бинарного формата.
        /// </summary>
        public const string BytesExtension = ".bytes";
        #endregion

        #region Static methods
        /// <summary>
        /// Создать опции сериализации по умолчанию.
        /// </summary>
        protected static JsonSerializerOptions CreateDefaultSerializerOptions()
        {
            return new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true,
                IncludeFields = true,
                Converters = { ColorConverter.Instance },
            };
        }
        #endregion

        #region Fields
        protected internal JsonSerializerOptions _serializerOptions;
        protected internal JsonTypeInfo? _jsonTypeInfo;
        protected internal Type _structureType;
        #endregion

        #region Properties
        /// <summary>
        /// Опции JSON-сериализации.
        /// </summary>
        public JsonSerializerOptions SerializerOptions => _serializerOptions;

        /// <summary>
        /// Метаданные типа JSON для AOT/WASM-совместимой сериализации (опционально).
        /// </summary>
        public JsonTypeInfo? JsonTypeInfo
        {
            get => _jsonTypeInfo;
            set => _jsonTypeInfo = value;
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="structure">Структура хранилища.</param>
        /// <param name="filePath">Путь к файлу.</param>
        public DataStorageFile(StorageStructureInMemory structure, string? filePath = null)
            : base(structure)
        {
            structure.RegisterFromProperties();
            _structureType = structure.GetType();
            _serializerOptions = CreateDefaultSerializerOptions();
            if (!string.IsNullOrWhiteSpace(filePath))
            {
                ConnectingData = filePath;
            }
        }

        /// <summary>
        /// Конструктор инициализирует объект класса с поддержкой AOT/WASM <see cref="System.Text.Json.Serialization.Metadata.JsonTypeInfo"/>.
        /// </summary>
        /// <param name="structure">Структура хранилища.</param>
        /// <param name="jsonTypeInfo">Метаданные JSON-сериализации из <c>JsonSerializerContext</c>.</param>
        /// <param name="filePath">Путь к файлу.</param>
        public DataStorageFile(StorageStructureInMemory structure, JsonTypeInfo jsonTypeInfo, string? filePath = null)
            : this(structure, filePath)
        {
            _jsonTypeInfo = jsonTypeInfo ?? throw new ArgumentNullException(nameof(jsonTypeInfo));
            _serializerOptions = jsonTypeInfo.Options;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="filePath">Путь к файлу.</param>
        public DataStorageFile(string? filePath = null)
            : this(new StorageStructureInMemory(), filePath)
        {
        }
        #endregion

        #region Load methods
        /// <summary>
        /// Загрузить структуру из файла, указанного в <see cref="DataStorageBase.ConnectingData"/>.
        /// </summary>
        public virtual void Load()
        {
            if (string.IsNullOrWhiteSpace(ConnectingData) || !File.Exists(ConnectingData))
            {
                return;
            }

            if (ConnectingData.EndsWith(JsonExtension, StringComparison.OrdinalIgnoreCase))
            {
                LoadFromJson(ConnectingData);
                FixupRelationships();
                return;
            }

            if (ConnectingData.EndsWith(BytesExtension, StringComparison.OrdinalIgnoreCase))
            {
                LoadFromBinary(ConnectingData);
                FixupRelationships();
                return;
            }

            throw new NotSupportedException(
                $"Неподдерживаемое расширение файла '{Path.GetExtension(ConnectingData)}'. Ожидается '{JsonExtension}' или '{BytesExtension}'.");
        }

        /// <summary>
        /// Асинхронно загрузить структуру из файла.
        /// </summary>
        /// <param name="token">Токен отмены.</param>
        public virtual async Task LoadAsync(CancellationToken token = default)
        {
            if (string.IsNullOrWhiteSpace(ConnectingData) || !File.Exists(ConnectingData))
            {
                return;
            }

            if (ConnectingData.EndsWith(JsonExtension, StringComparison.OrdinalIgnoreCase))
            {
                await LoadFromJsonAsync(ConnectingData, token).ConfigureAwait(false);
                FixupRelationships();
                return;
            }

            if (ConnectingData.EndsWith(BytesExtension, StringComparison.OrdinalIgnoreCase))
            {
                token.ThrowIfCancellationRequested();
                LoadFromBinary(ConnectingData);
                FixupRelationships();
                return;
            }

            throw new NotSupportedException(
                $"Неподдерживаемое расширение файла '{Path.GetExtension(ConnectingData)}'. Ожидается '{JsonExtension}' или '{BytesExtension}'.");
        }

        /// <summary>
        /// Загрузить структуру из JSON-файла.
        /// </summary>
        protected virtual void LoadFromJson(string filePath)
        {
            var raw = File.ReadAllText(filePath);
            var loaded = DeserializeStructure(raw);
            ApplyLoadedStructure(loaded);
        }

        /// <summary>
        /// Асинхронно загрузить структуру из JSON-файла.
        /// </summary>
        protected virtual async Task LoadFromJsonAsync(string filePath, CancellationToken token)
        {
            await using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: true);
            var loaded = await DeserializeStructureAsync(stream, token).ConfigureAwait(false);
            ApplyLoadedStructure(loaded);
        }

        /// <summary>
        /// Загрузить структуру из бинарного файла.
        /// </summary>
        protected virtual void LoadFromBinary(string filePath)
        {
            if (_structure is not ILotusSerializeToBinary serializeToBinary)
            {
                throw new InvalidOperationException(
                    $"Тип структуры '{_structureType.Name}' должен реализовывать {nameof(ILotusSerializeToBinary)} для бинарной загрузки.");
            }

            using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var binaryReader = new BinaryReader(fileStream);
            serializeToBinary.ReadFromBinary(binaryReader);
            ResetChanges();
        }

        /// <summary>
        /// Применить загруженную структуру к текущему экземпляру, сохраняя ссылки на списки.
        /// </summary>
        protected virtual void ApplyLoadedStructure(object? loaded)
        {
            if (loaded is null)
            {
                return;
            }

            if (loaded is not StorageStructureInMemory loadedStructure)
            {
                throw new InvalidOperationException(
                    $"Десериализованный тип '{loaded.GetType().Name}' не является {nameof(StorageStructureInMemory)}.");
            }

            if (ReferenceEquals(loadedStructure, _structure))
            {
                ResetChanges();
                return;
            }

            loadedStructure.RegisterFromProperties();
            _structure.CopyListsFrom(loadedStructure);
            SyncNullListProperties(loadedStructure, _structure);

            ResetChanges();
        }

        /// <summary>
        /// Инициализировать <c>null</c>-свойства <see cref="List{T}"/> на целевой структуре, если они отсутствовали до загрузки.
        /// </summary>
        protected static void SyncNullListProperties(StorageStructureInMemory source, StorageStructureInMemory target)
        {
            if (source.GetType() != target.GetType())
            {
                return;
            }

            var properties = source.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
            foreach (var property in properties)
            {
                if (!property.CanRead || !property.CanWrite)
                {
                    continue;
                }

                var propertyType = property.PropertyType;
                if (!propertyType.IsGenericType || propertyType.GetGenericTypeDefinition() != typeof(List<>))
                {
                    continue;
                }

                if (property.GetValue(target) is null && property.GetValue(source) is IList sourceList)
                {
                    var entityType = propertyType.GetGenericArguments()[0];
                    property.SetValue(target, target.GetOrCreateList(entityType));
                    if (sourceList.Count > 0 && target.GetList(entityType) is IList targetList && targetList.Count == 0)
                    {
                        foreach (var item in sourceList)
                        {
                            targetList.Add(item);
                        }
                    }
                }
            }
        }
        #endregion

        #region Save methods
        /// <inheritdoc/>
        public override int SaveChanges()
        {
            if (string.IsNullOrWhiteSpace(ConnectingData))
            {
                return ResetChanges();
            }

            if (ConnectingData.EndsWith(JsonExtension, StringComparison.OrdinalIgnoreCase))
            {
                SaveToJson(ConnectingData);
                return ResetChanges();
            }

            if (ConnectingData.EndsWith(BytesExtension, StringComparison.OrdinalIgnoreCase))
            {
                SaveToBinary(ConnectingData);
                return ResetChanges();
            }

            throw new NotSupportedException(
                $"Неподдерживаемое расширение файла '{Path.GetExtension(ConnectingData)}'. Ожидается '{JsonExtension}' или '{BytesExtension}'.");
        }

        /// <inheritdoc/>
        public override async ValueTask<int> SaveChangesAsync(CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(ConnectingData))
            {
                return ResetChanges();
            }

            if (ConnectingData.EndsWith(JsonExtension, StringComparison.OrdinalIgnoreCase))
            {
                await SaveToJsonAsync(ConnectingData, token).ConfigureAwait(false);
                return ResetChanges();
            }

            if (ConnectingData.EndsWith(BytesExtension, StringComparison.OrdinalIgnoreCase))
            {
                SaveToBinary(ConnectingData);
                return ResetChanges();
            }

            throw new NotSupportedException(
                $"Неподдерживаемое расширение файла '{Path.GetExtension(ConnectingData)}'. Ожидается '{JsonExtension}' или '{BytesExtension}'.");
        }

        /// <summary>
        /// Сохранить структуру в JSON-файл атомарно.
        /// </summary>
        protected virtual void SaveToJson(string filePath)
        {
            EnsureDirectoryExists(filePath);
            var tempPath = filePath + ".tmp";
            var raw = SerializeStructure();
            File.WriteAllText(tempPath, raw);
            ReplaceFile(tempPath, filePath);
        }

        /// <summary>
        /// Асинхронно сохранить структуру в JSON-файл атомарно.
        /// </summary>
        protected virtual async Task SaveToJsonAsync(string filePath, CancellationToken token)
        {
            EnsureDirectoryExists(filePath);
            var tempPath = filePath + ".tmp";
            await using (var stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, useAsync: true))
            {
                await SerializeStructureAsync(stream, token).ConfigureAwait(false);
            }

            ReplaceFile(tempPath, filePath);
        }

        /// <summary>
        /// Сохранить структуру в бинарный файл атомарно.
        /// </summary>
        protected virtual void SaveToBinary(string filePath)
        {
            if (_structure is not ILotusSerializeToBinary serializeToBinary)
            {
                throw new InvalidOperationException(
                    $"Тип структуры '{_structureType.Name}' должен реализовывать {nameof(ILotusSerializeToBinary)} для бинарного сохранения.");
            }

            EnsureDirectoryExists(filePath);
            var tempPath = filePath + ".tmp";
            using (var fileStream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var binaryWriter = new BinaryWriter(fileStream))
            {
                serializeToBinary.WriteToBinary(binaryWriter);
            }

            ReplaceFile(tempPath, filePath);
        }

        /// <summary>
        /// Создать каталог для файла при необходимости.
        /// </summary>
        protected static void EnsureDirectoryExists(string filePath)
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        /// <summary>
        /// Атомарно заменить целевой файл временным.
        /// </summary>
        protected static void ReplaceFile(string tempPath, string targetPath)
        {
            File.Move(tempPath, targetPath, overwrite: true);
        }
        #endregion

        #region Serialization helpers
        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Используется JsonTypeInfo при AOT/WASM или рефлексия в стандартных окружениях.")]
        [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "Используется JsonTypeInfo при AOT/WASM или рефлексия в стандартных окружениях.")]
        /// <summary>
        /// Сериализовать структуру в JSON.
        /// </summary>
        /// <returns>JSON-строка.</returns>
        private string SerializeStructure()
        {
            if (_jsonTypeInfo is not null)
            {
                return JsonSerializer.Serialize(_structure, _jsonTypeInfo);
            }

            return JsonSerializer.Serialize(_structure, _structureType, _serializerOptions);
        }

        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Используется JsonTypeInfo при AOT/WASM или рефлексия в стандартных окружениях.")]
        [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "Используется JsonTypeInfo при AOT/WASM или рефлексия в стандартных окружениях.")]
        /// <summary>
        /// Асинхронно сериализовать структуру в JSON.
        /// </summary>
        /// <param name="stream">Поток для записи.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Задача.</returns>
        private Task SerializeStructureAsync(Stream stream, CancellationToken token)
        {
            if (_jsonTypeInfo is not null)
            {
                return JsonSerializer.SerializeAsync(stream, _structure, _jsonTypeInfo, token);
            }

            return JsonSerializer.SerializeAsync(stream, _structure, _structureType, _serializerOptions, token);
        }

        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Используется JsonTypeInfo при AOT/WASM или рефлексия в стандартных окружениях.")]
        [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "Используется JsonTypeInfo при AOT/WASM или рефлексия в стандартных окружениях.")]
        /// <summary>
        /// Десериализовать структуру из JSON.
        /// </summary>
        /// <param name="raw">JSON-строка.</param>
        /// <returns>Объект.</returns>
        private object? DeserializeStructure(string raw)
        {
            if (_jsonTypeInfo is not null)
            {
                return JsonSerializer.Deserialize(raw, _jsonTypeInfo);
            }

            return JsonSerializer.Deserialize(raw, _structureType, _serializerOptions);
        }

        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Используется JsonTypeInfo при AOT/WASM или рефлексия в стандартных окружениях.")]
        [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "Используется JsonTypeInfo при AOT/WASM или рефлексия в стандартных окружениях.")]
        /// <summary>
        /// Асинхронно десериализовать структуру из JSON.
        /// </summary>
        /// <param name="stream">Поток для чтения.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Задача.</returns>
        private ValueTask<object?> DeserializeStructureAsync(Stream stream, CancellationToken token)
        {
            if (_jsonTypeInfo is not null)
            {
                return JsonSerializer.DeserializeAsync(stream, _jsonTypeInfo, token);
            }

            return JsonSerializer.DeserializeAsync(stream, _structureType, _serializerOptions, token);
        }
        #endregion
    }
    /**@}*/
}