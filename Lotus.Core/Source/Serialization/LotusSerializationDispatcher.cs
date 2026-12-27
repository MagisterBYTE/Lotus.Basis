using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// Потокобезопасный диспетчер подсистемы сериализации данных.
    /// </summary>
    /// <remarks>
    /// Управляет регистрацией сериализаторов по форматам (<see cref="SerializationFormat"/>) и расширениям файлов,
    /// маршрутизируя операции сохранения, загрузки и обновления объектов без хранения мутабельного состояния между вызовами.
    /// </remarks>
    public static class SerializationDispatcher
    {
        #region Fields
        private static readonly ConcurrentDictionary<SerializationFormat, ILotusSerializer> _serializers = new();
        private static readonly ConcurrentDictionary<string, SerializationFormat> _extensionFormats = new(StringComparer.OrdinalIgnoreCase);
        #endregion

        #region Properties
        /// <summary>
        /// Сериализатор формата JSON по умолчанию.
        /// </summary>
        public static JsonSerializerService Json
        {
            get => (JsonSerializerService)GetSerializer(SerializationFormat.Json);
            set => Register(value ?? throw new ArgumentNullException(nameof(value)));
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Статический конструктор регистрирует стандартные сериализаторы и расширения файлов.
        /// </summary>
        static SerializationDispatcher()
        {
            Register(new JsonSerializerService());
            RegisterExtension(XFileExtension.JSON_D, SerializationFormat.Json);
            RegisterExtension(XFileExtension.BIN_D, SerializationFormat.Binary);
            RegisterExtension(XFileExtension.BYTES_D, SerializationFormat.Binary);
        }
        #endregion

        #region Registration methods
        /// <summary>
        /// Регистрирует сериализатор для его целевого формата.
        /// </summary>
        /// <param name="serializer">Экземпляр сериализатора.</param>
        public static void Register(ILotusSerializer serializer)
        {
            if (serializer == null)
            {
                throw new ArgumentNullException(nameof(serializer));
            }

            _serializers[serializer.Format] = serializer;
        }

        /// <summary>
        /// Регистрирует сопоставление расширения файла с форматом сериализации.
        /// </summary>
        /// <param name="extension">Расширение файла (с точкой или без, например ".json").</param>
        /// <param name="format">Формат сериализации.</param>
        public static void RegisterExtension(string extension, SerializationFormat format)
        {
            if (string.IsNullOrWhiteSpace(extension))
            {
                throw new ArgumentException("Расширение файла не может быть пустым.", nameof(extension));
            }

            var normalized = NormalizeExtension(extension);
            _extensionFormats[normalized] = format;
        }

        /// <summary>
        /// Возвращает зарегистрированный сериализатор для указанного формата.
        /// </summary>
        /// <param name="format">Формат сериализации.</param>
        /// <returns>Экземпляр сериализатора.</returns>
        /// <exception cref="NotSupportedException">Выбрасывается, если сериализатор для указанного формата не зарегистрирован.</exception>
        public static ILotusSerializer GetSerializer(SerializationFormat format)
        {
            if (_serializers.TryGetValue(format, out var serializer))
            {
                return serializer;
            }

            throw new NotSupportedException($"Сериализатор для формата '{format}' не зарегистрирован в {nameof(SerializationDispatcher)}.");
        }

        /// <summary>
        /// Пытается получить сериализатор для указанного формата.
        /// </summary>
        /// <param name="format">Формат сериализации.</param>
        /// <param name="serializer">Найденный сериализатор или null.</param>
        /// <returns>True, если сериализатор найден.</returns>
        public static bool TryGetSerializer(SerializationFormat format, out ILotusSerializer? serializer)
        {
            return _serializers.TryGetValue(format, out serializer);
        }

        /// <summary>
        /// Определяет сериализатор по расширению имени файла.
        /// </summary>
        /// <param name="filePath">Путь или имя файла.</param>
        /// <returns>Подходящий экземпляр сериализатора.</returns>
        /// <exception cref="ArgumentException">Выбрасывается при пустом пути к файлу.</exception>
        /// <exception cref="NotSupportedException">Выбрасывается, если расширение не поддерживается или сериализатор не зарегистрирован.</exception>
        public static ILotusSerializer ResolveByFilePath(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(filePath));
            }

            var extension = Path.GetExtension(filePath);
            if (string.IsNullOrEmpty(extension))
            {
                throw new NotSupportedException($"Не удалось определить формат сериализации: у файла '{filePath}' отсутствует расширение.");
            }

            if (!_extensionFormats.TryGetValue(extension, out var format))
            {
                throw new NotSupportedException($"Расширение файла '{extension}' не поддерживается диспетчером сериализации.");
            }

            return GetSerializer(format);
        }

        /// <summary>
        /// Нормализует расширение файла.
        /// </summary>
        /// <param name="extension">Расширение файла.</param>
        /// <returns>Нормализованное расширение файла.</returns>
        private static string NormalizeExtension(string extension)
        {
            var trimmed = extension.Trim();
            return trimmed.StartsWith('.') ? trimmed : "." + trimmed;
        }
        #endregion

        #region Save methods
        /// <summary>
        /// Сохраняет объект в файл, автоматически выбирая сериализатор по расширению файла.
        /// </summary>
        /// <param name="filePath">Путь к файлу.</param>
        /// <param name="instance">Сериализуемый объект.</param>
        /// <param name="context">Необязательный контекст операции сериализации.</param>
        public static void SaveToFile(string filePath, object? instance, SerializationContext? context = null)
        {
            var serializer = ResolveByFilePath(filePath);
            serializer.SaveToFile(filePath, instance, context);
        }

        /// <summary>
        /// Асинхронно сохраняет объект в файл, автоматически выбирая сериализатор по расширению файла.
        /// </summary>
        /// <param name="filePath">Путь к файлу.</param>
        /// <param name="instance">Сериализуемый объект.</param>
        /// <param name="context">Необязательный контекст операции сериализации.</param>
        /// <param name="cancellationToken">Токен отмены операции.</param>
        public static Task SaveToFileAsync(
            string filePath,
            object? instance,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default)
        {
            var serializer = ResolveByFilePath(filePath);
            return serializer.SaveToFileAsync(filePath, instance, context, cancellationToken);
        }

        /// <summary>
        /// Сохраняет объект в файл в явно указанном формате.
        /// </summary>
        /// <param name="filePath">Путь к файлу.</param>
        /// <param name="instance">Сериализуемый объект.</param>
        /// <param name="format">Формат сериализации.</param>
        /// <param name="context">Необязательный контекст операции сериализации.</param>
        public static void SaveToFile(
            string filePath,
            object? instance,
            SerializationFormat format,
            SerializationContext? context = null)
        {
            var serializer = GetSerializer(format);
            serializer.SaveToFile(filePath, instance, context);
        }
        #endregion

        #region Load methods
        /// <summary>
        /// Загружает объект из файла, автоматически выбирая сериализатор по расширению файла.
        /// </summary>
        /// <typeparam name="TResult">Целевой тип объекта.</typeparam>
        /// <param name="filePath">Путь к файлу.</param>
        /// <param name="context">Необязательный контекст операции десериализации.</param>
        /// <returns>Загруженный объект.</returns>
        public static TResult? LoadFromFile<TResult>(string filePath, SerializationContext? context = null)
        {
            var serializer = ResolveByFilePath(filePath);
            return serializer.LoadFromFile<TResult>(filePath, context);
        }

        /// <summary>
        /// Асинхронно загружает объект из файла, автоматически выбирая сериализатор по расширению файла.
        /// </summary>
        /// <typeparam name="TResult">Целевой тип объекта.</typeparam>
        /// <param name="filePath">Путь к файлу.</param>
        /// <param name="context">Необязательный контекст операции десериализации.</param>
        /// <param name="cancellationToken">Токен отмены операции.</param>
        /// <returns>Задача, возвращающая загруженный объект.</returns>
        public static Task<TResult?> LoadFromFileAsync<TResult>(
            string filePath,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default)
        {
            var serializer = ResolveByFilePath(filePath);
            return serializer.LoadFromFileAsync<TResult>(filePath, context, cancellationToken);
        }

        /// <summary>
        /// Загружает объект из файла в явно указанном формате.
        /// </summary>
        /// <typeparam name="TResult">Целевой тип объекта.</typeparam>
        /// <param name="filePath">Путь к файлу.</param>
        /// <param name="format">Формат сериализации.</param>
        /// <param name="context">Необязательный контекст операции десериализации.</param>
        /// <returns>Загруженный объект.</returns>
        public static TResult? LoadFromFile<TResult>(
            string filePath,
            SerializationFormat format,
            SerializationContext? context = null)
        {
            var serializer = GetSerializer(format);
            return serializer.LoadFromFile<TResult>(filePath, context);
        }
        #endregion

        #region Populate methods
        /// <summary>
        /// Обновляет состояние существующего объекта данными из файла, выбирая сериализатор по расширению.
        /// </summary>
        /// <param name="instance">Существующий экземпляр объекта.</param>
        /// <param name="filePath">Путь к файлу.</param>
        /// <param name="context">Необязательный контекст операции обновления.</param>
        public static void PopulateFromFile(object instance, string filePath, SerializationContext? context = null)
        {
            var serializer = ResolveByFilePath(filePath);
            serializer.PopulateFromFile(instance, filePath, context);
        }

        /// <summary>
        /// Обновляет состояние существующего объекта данными из файла в явно указанном формате.
        /// </summary>
        /// <param name="instance">Существующий экземпляр объекта.</param>
        /// <param name="filePath">Путь к файлу.</param>
        /// <param name="format">Формат сериализации.</param>
        /// <param name="context">Необязательный контекст операции обновления.</param>
        public static void PopulateFromFile(
            object instance,
            string filePath,
            SerializationFormat format,
            SerializationContext? context = null)
        {
            var serializer = GetSerializer(format);
            serializer.PopulateFromFile(instance, filePath, context);
        }
        #endregion
    }
    /**@}*/
}
