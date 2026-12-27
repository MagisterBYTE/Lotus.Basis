using System;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// Методы расширения для удобной работы с <see cref="ILotusSerializer"/> через строки, массивы байтов и файлы.
    /// </summary>
    public static class SerializerExtensions
    {
        #region String methods
        /// <summary>
        /// Сериализует объект в строку JSON.
        /// </summary>
        /// <param name="serializer">Сериализатор.</param>
        /// <param name="instance">Сериализуемый объект.</param>
        /// <param name="context">Необязательный контекст операции сериализации.</param>
        /// <returns>Строка JSON.</returns>
        public static string SerializeToString(
            this ILotusSerializer serializer,
            object? instance,
            SerializationContext? context = null)
        {
            ArgumentNullException.ThrowIfNull(serializer);

            using var stream = new MemoryStream();
            serializer.Serialize(stream, instance, context);
            return Encoding.UTF8.GetString(stream.GetBuffer(), 0, (int)stream.Length);
        }

        /// <summary>
        /// Десериализует объект из строки.
        /// </summary>
        /// <typeparam name="TResult">Целевой тип объекта.</typeparam>
        /// <param name="serializer">Сериализатор.</param>
        /// <param name="data">Строка JSON.</param>
        /// <param name="context">Необязательный контекст операции десериализации.</param>
        /// <returns>Десериализованный объект.</returns>
        public static TResult? DeserializeFromString<TResult>(
            this ILotusSerializer serializer,
            string data,
            SerializationContext? context = null)
        {
            ArgumentNullException.ThrowIfNull(serializer);

            if (string.IsNullOrWhiteSpace(data))
            {
                return default;
            }

            var byteCount = Encoding.UTF8.GetByteCount(data);
            var bytes = new byte[byteCount];
            Encoding.UTF8.GetBytes(data, 0, data.Length, bytes, 0);

            using var stream = new MemoryStream(bytes, writable: false);
            return serializer.Deserialize<TResult>(stream, context);
        }

        /// <summary>
        /// Обновляет состояние существующего объекта из строки.
        /// </summary>
        /// <param name="serializer">Сериализатор.</param>
        /// <param name="instance">Существующий экземпляр объекта.</param>
        /// <param name="data">Строка JSON.</param>
        /// <param name="context">Необязательный контекст операции обновления.</param>
        public static void PopulateFromString(
            this ILotusSerializer serializer,
            object instance,
            string data,
            SerializationContext? context = null)
        {
            ArgumentNullException.ThrowIfNull(serializer);

            ArgumentNullException.ThrowIfNull(instance);

            if (string.IsNullOrWhiteSpace(data))
            {
                return;
            }

            var bytes = Encoding.UTF8.GetBytes(data);
            using var stream = new MemoryStream(bytes, writable: false);
            serializer.Populate(instance, stream, context);
        }
        #endregion

        #region Byte array methods
        /// <summary>
        /// Сериализует объект в массив байтов UTF-8.
        /// </summary>
        /// <param name="serializer">Сериализатор.</param>
        /// <param name="instance">Сериализуемый объект.</param>
        /// <param name="context">Необязательный контекст операции сериализации.</param>
        /// <returns>Массив байтов.</returns>
        public static byte[] SerializeToBytes(
            this ILotusSerializer serializer,
            object? instance,
            SerializationContext? context = null)
        {
            ArgumentNullException.ThrowIfNull(serializer);

            using var stream = new MemoryStream();
            serializer.Serialize(stream, instance, context);
            return stream.ToArray();
        }

        /// <summary>
        /// Десериализует объект из массива байтов.
        /// </summary>
        /// <typeparam name="TResult">Целевой тип объекта.</typeparam>
        /// <param name="serializer">Сериализатор.</param>
        /// <param name="data">Массив байтов.</param>
        /// <param name="context">Необязательный контекст операции десериализации.</param>
        /// <returns>Десериализованный объект.</returns>
        public static TResult? DeserializeFromBytes<TResult>(
            this ILotusSerializer serializer,
            byte[] data,
            SerializationContext? context = null)
        {
            ArgumentNullException.ThrowIfNull(serializer);

            if (data == null || data.Length == 0)
            {
                return default;
            }

            using var stream = new MemoryStream(data, writable: false);
            return serializer.Deserialize<TResult>(stream, context);
        }
        #endregion

        #region File methods
        /// <summary>
        /// Сохраняет объект в указанный файл.
        /// </summary>
        /// <param name="serializer">Сериализатор.</param>
        /// <param name="filePath">Путь к файлу.</param>
        /// <param name="instance">Сериализуемый объект.</param>
        /// <param name="context">Необязательный контекст операции сериализации.</param>
        public static void SaveToFile(
            this ILotusSerializer serializer,
            string filePath,
            object? instance,
            SerializationContext? context = null)
        {
            ArgumentNullException.ThrowIfNull(serializer);

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(filePath));
            }

            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
            serializer.Serialize(stream, instance, context);
        }

        /// <summary>
        /// Асинхронно сохраняет объект в указанный файл.
        /// </summary>
        /// <param name="serializer">Сериализатор.</param>
        /// <param name="filePath">Путь к файлу.</param>
        /// <param name="instance">Сериализуемый объект.</param>
        /// <param name="context">Необязательный контекст операции сериализации.</param>
        /// <param name="cancellationToken">Токен отмены операции.</param>
        /// <returns>Задача асинхронного сохранения объекта.</returns>
        public static async Task SaveToFileAsync(
            this ILotusSerializer serializer,
            string filePath,
            object? instance,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(serializer);

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(filePath));
            }

            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using var stream = new FileStream(
                filePath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 4096,
                useAsync: true);

            await serializer.SerializeAsync(stream, instance, context, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Загружает объект из указанного файла.
        /// </summary>
        /// <typeparam name="TResult">Целевой тип объекта.</typeparam>
        /// <param name="serializer">Сериализатор.</param>
        /// <param name="filePath">Путь к файлу.</param>
        /// <param name="context">Необязательный контекст операции десериализации.</param>
        /// <returns>Загруженный объект.</returns>
        public static TResult? LoadFromFile<TResult>(
            this ILotusSerializer serializer,
            string filePath,
            SerializationContext? context = null)
        {
            ArgumentNullException.ThrowIfNull(serializer);

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(filePath));
            }

            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return serializer.Deserialize<TResult>(stream, context);
        }

        /// <summary>
        /// Асинхронно загружает объект из указанного файла.
        /// </summary>
        /// <typeparam name="TResult">Целевой тип объекта.</typeparam>
        /// <param name="serializer">Сериализатор.</param>
        /// <param name="filePath">Путь к файлу.</param>
        /// <param name="context">Необязательный контекст операции десериализации.</param>
        /// <param name="cancellationToken">Токен отмены операции.</param>
        /// <returns>Задача асинхронного загрузки объекта.</returns>
        public static async Task<TResult?> LoadFromFileAsync<TResult>(
            this ILotusSerializer serializer,
            string filePath,
            SerializationContext? context = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(serializer);

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(filePath));
            }

            using var stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 4096,
                useAsync: true);

            return await serializer.DeserializeAsync<TResult>(stream, context, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Обновляет состояние существующего объекта из указанного файла.
        /// </summary>
        /// <param name="serializer">Сериализатор.</param>
        /// <param name="instance">Существующий экземпляр объекта.</param>
        /// <param name="filePath">Путь к файлу.</param>
        /// <param name="context">Необязательный контекст операции обновления.</param>
        public static void PopulateFromFile(
            this ILotusSerializer serializer,
            object instance,
            string filePath,
            SerializationContext? context = null)
        {
            ArgumentNullException.ThrowIfNull(serializer);
            ArgumentNullException.ThrowIfNull(instance);

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(filePath));
            }

            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            serializer.Populate(instance, stream, context);
        }
        #endregion
    }
    /**@}*/
}
