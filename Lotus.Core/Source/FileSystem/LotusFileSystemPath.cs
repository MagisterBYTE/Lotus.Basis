using System;
using System.IO;
using System.Text;

namespace Lotus.Core
{
    /** \addtogroup CoreFileSystem
    *@{*/
    /// <summary>
    /// Статический класс, реализующий константы и методы для работы с расширениями файлов.
    /// </summary>
    /// <remarks>
    /// Типовые расширения файлов приведены без точек и с точками в начале.
    /// </remarks>
    public static class XFileExtension
    {
        #region Typical file extensions
        /// <summary>
        /// Расширение текстового файла.
        /// </summary>
        public const string TXT = "txt";

        /// <summary>
        /// Расширение текстового файла с начальной точкой.
        /// </summary>
        public const string TXT_D = ".txt";

        /// <summary>
        /// Расширение XML файла.
        /// </summary>
        public const string XML = "xml";

        /// <summary>
        /// Расширение XML файла с начальной точкой.
        /// </summary>
        public const string XML_D = ".xml";

        /// <summary>
        /// Расширение JSON файла.
        /// </summary>
        public const string JSON = "json";

        /// <summary>
        /// Расширение JSON файла с начальной точкой.
        /// </summary>
        public const string JSON_D = ".json";

        /// <summary>
        /// Расширение файла Lua скрипта.
        /// </summary>
        public const string LUA = "lua";

        /// <summary>
        /// Расширение файла Lua скрипта с начальной точкой.
        /// </summary>
        public const string LUA_D = ".lua";

        /// <summary>
        /// Стандартное расширение файла с бинарными данными.
        /// </summary>
        public const string BIN = "bin";

        /// <summary>
        /// Стандартное расширение файла с бинарными данными с начальной точкой.
        /// </summary>
        public const string BIN_D = ".bin";

        /// <summary>
        /// Расширение файла с бинарными данными для TextAsset.
        /// </summary>
        public const string BYTES = "bytes";

        /// <summary>
        /// Расширение файла с бинарными данными для TextAsset с начальной точкой.
        /// </summary>
        public const string BYTES_D = ".bytes";

        /// <summary>
        /// Расширение мета-файла Unity.
        /// </summary>
        public const string META = "meta";

        /// <summary>
        /// Расширение мета-файла Unity с начальной точкой.
        /// </summary>
        public const string META_D = ".meta";

        /// <summary>
        /// Расширение JSON-файла проекта DeNova.
        /// </summary>
        public const string DENOVAJSON = "denovajson";

        /// <summary>
        /// Расширение JSON-файла проекта DeNova с начальной точкой.
        /// </summary>
        public const string DENOVAJSON_D = ".denovajson";

        /// <summary>
        /// Расширение бинарного файла проекта DeNova.
        /// </summary>
        public const string DENOVABIN = "denovabin";

        /// <summary>
        /// Расширение бинарного файла проекта DeNova с начальной точкой.
        /// </summary>
        public const string DENOVABIN_D = ".denovabin";

        /// <summary>
        /// Расширение JSON-файла карты DeNova.
        /// </summary>
        public const string DENOVAMAPJSON = "denovamapjson";

        /// <summary>
        /// Расширение JSON-файла карты DeNova с начальной точкой.
        /// </summary>
        public const string DENOVAMAPJSON_D = ".denovamapjson";

        /// <summary>
        /// Расширение бинарного файла карты DeNova.
        /// </summary>
        public const string DENOVAMAPBIN = "denovamapbin";

        /// <summary>
        /// Расширение бинарного файла карты DeNova с начальной точкой.
        /// </summary>
        public const string DENOVAMAPBIN_D = ".denovamapbin";
        #endregion

        #region Main methods
        /// <summary>
        /// Проверка расширения имени файла на принадлежность к текстовым данным.
        /// </summary>
        /// <param name="fileName">Имя файла.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsTextFileName(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return false;
            return string.Equals(Path.GetExtension(fileName), TXT_D, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Проверка расширения имени файла на принадлежность к бинарным данным.
        /// </summary>
        /// <param name="fileName">Имя файла.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsBinaryFileName(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return false;
            var ext = Path.GetExtension(fileName);
            return string.Equals(ext, BIN_D, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(ext, BYTES_D, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Проверка расширения имени файла на принадлежность к формату XML.
        /// </summary>
        /// <param name="fileName">Имя файла.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsXmlFileName(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return false;
            return string.Equals(Path.GetExtension(fileName), XML_D, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Проверка расширения имени файла на принадлежность к формату JSON.
        /// </summary>
        /// <param name="fileName">Имя файла.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsJSONFileName(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return false;
            return string.Equals(Path.GetExtension(fileName), JSON_D, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Проверка расширения имени файла на принадлежность к мета-файлам Unity.
        /// </summary>
        /// <param name="fileName">Имя файла.</param>
        /// <returns>Статус проверки.</returns>
        public static bool IsMetaFileName(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return false;
            return string.Equals(Path.GetExtension(fileName), META_D, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Получение соответствующего фильтра диалога по указанному расширению файла.
        /// </summary>
        /// <param name="extension">Расширение файла без точки.</param>
        /// <returns>Фильтр диалога или пустая строка, если расширение неизвестно.</returns>
        public static string GetFilterFromExt(string extension)
        {
            if (string.IsNullOrWhiteSpace(extension))
            {
                return string.Empty;
            }

            var normalizedExtension = extension[0] == '.'
                ? extension[1..]
                : extension;

            switch (normalizedExtension.ToLowerInvariant())
            {
                case TXT:
                    return XFileDialog.TXT_FILTER;
                case XML:
                    return XFileDialog.XML_FILTER;
                case JSON:
                    return XFileDialog.JSON_FILTER;
                case LUA:
                    return XFileDialog.LUA_FILTER;
                case BIN:
                    return XFileDialog.BIN_FILTER;
                case BYTES:
                    return XFileDialog.BYTES_FILTER;
                case DENOVAJSON:
                    return "DeNova Project (*.denovajson)|*.denovajson";
                case DENOVABIN:
                    return "DeNova Project (*.denovabin)|*.denovabin";
                case DENOVAMAPJSON:
                    return "DeNova Map (*.denovamapjson)|*.denovamapjson";
                case DENOVAMAPBIN:
                    return "DeNova Map (*.denovamapbin)|*.denovamapbin";
                default:
                    return string.Empty;
            }
        }
        #endregion
    }

    /// <summary>
    /// Статический класс, реализующий методы для работы с путями, именами файлов и директорий в файловой системе.
    /// </summary>
    public static class XFilePath
    {
        #region Main methods
        /// <summary>
        /// Нормализация разделителей пути для текущей платформы (Unity или .NET).
        /// </summary>
        /// <param name="path">Исходный путь.</param>
        /// <returns>Нормализованный путь.</returns>
        public static string NormalizeSeparators(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return string.Empty;
            }

#if UNITY_2017_1_OR_NEWER
            return path.Replace(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
#else
            return path.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
#endif
        }

        /// <summary>
        /// Получение имени файла, доступного для загрузки или сохранения.
        /// </summary>
        /// <remarks>
        /// Метод анализирует имя файла и при необходимости добавляет путь и расширение.
        /// </remarks>
        /// <param name="path">Базовый путь директории.</param>
        /// <param name="fileName">Имя файла или относительный/полный путь.</param>
        /// <param name="ext">Опциональное расширение файла (с точкой или без).</param>
        /// <returns>Результирующий путь к файлу.</returns>
        public static string GetFileName(string path, string fileName, string? ext = null)
        {
            ArgumentNullException.ThrowIfNull(fileName);

            var normalizedInput = NormalizeSeparators(fileName);
            string result;

            if (normalizedInput.IndexOf(Path.DirectorySeparatorChar) > -1 ||
                normalizedInput.IndexOf(Path.AltDirectorySeparatorChar) > -1)
            {
#if UNITY_2017_1_OR_NEWER
                if (normalizedInput.Contains(XCoreSettings.ASSETS_PATH))
                {
                    result = normalizedInput;
                }
                else
                {
                    result = string.IsNullOrEmpty(path) ? normalizedInput : Path.Combine(path, normalizedInput);
                }
#else
                result = Path.IsPathRooted(normalizedInput) || string.IsNullOrEmpty(path)
                    ? normalizedInput
                    : Path.Combine(path, normalizedInput);
#endif
            }
            else
            {
                result = string.IsNullOrEmpty(path) ? normalizedInput : Path.Combine(path, normalizedInput);
            }

            if (!string.IsNullOrWhiteSpace(ext) && !Path.HasExtension(result))
            {
                result = ext[0] != XCharHelper.Dot
                    ? result + XCharHelper.Dot + ext
                    : result + ext;
            }

            return NormalizeSeparators(result);
        }

        /// <summary>
        /// Получение полного пути файла с новым именем (сохраняет исходное расширение, если новое имя его не содержит).
        /// </summary>
        /// <param name="path">Исходный путь к файлу.</param>
        /// <param name="newFileName">Новое имя файла.</param>
        /// <returns>Путь с новым именем файла.</returns>
        public static string GetPathForRenameFile(string path, string newFileName)
        {
            ArgumentNullException.ThrowIfNull(path);
            ArgumentNullException.ThrowIfNull(newFileName);

            var dir = Path.GetDirectoryName(path) ?? string.Empty;
            var ext = Path.GetExtension(path);

            var result = Path.HasExtension(newFileName)
                ? Path.Combine(dir, newFileName)
                : Path.Combine(dir, newFileName + ext);

            return NormalizeSeparators(result);
        }

        /// <summary>
        /// Проверка на корректность имени файла или директории для сохранения в файловой системе.
        /// </summary>
        /// <remarks>
        /// Имя корректно, если оно не пустое, длиной меньше 240 символов, не содержит запрещённых символов ОС
        /// и не состоит только из точек или пробелов.
        /// </remarks>
        /// <param name="fileName">Имя файла или директории.</param>
        /// <returns>Статус корректности имени.</returns>
        public static bool CheckCorrectFileName(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return false;
            }

            if (fileName.Length > 240)
            {
                return false;
            }

            if (fileName == "." || fileName == "..")
            {
                return false;
            }

            var invalidChars = Path.GetInvalidFileNameChars();
            if (fileName.IndexOfAny(invalidChars) >= 0)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Генерация уникального пути файла в целевой директории путём добавления суффикса <c> (1)</c>, <c> (2)</c> при конфликте имён.
        /// </summary>
        /// <param name="targetDirectory">Целевая директория.</param>
        /// <param name="fileName">Желаемое имя файла.</param>
        /// <returns>Уникальный полный путь к файлу.</returns>
        public static string GetUniqueFilePath(string targetDirectory, string fileName)
        {
            ArgumentNullException.ThrowIfNull(targetDirectory);
            ArgumentNullException.ThrowIfNull(fileName);

            var candidate = Path.Combine(targetDirectory, fileName);
            if (!File.Exists(candidate))
            {
                return NormalizeSeparators(candidate);
            }

            var nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
            var ext = Path.GetExtension(fileName);
            var counter = 1;

            while (true)
            {
                var nextName = $"{nameWithoutExt} ({counter}){ext}";
                candidate = Path.Combine(targetDirectory, nextName);
                if (!File.Exists(candidate))
                {
                    return NormalizeSeparators(candidate);
                }
                counter++;
            }
        }

        /// <summary>
        /// Нормализация полного пути.
        /// </summary>
        /// <param name="path">Путь.</param>
        /// <returns>Нормализованный путь.</returns>
        public static string NormalizeFullPath(string path)
        {
            return Path.GetFullPath(path)
                .Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar)
                .TrimEnd(Path.DirectorySeparatorChar);
        }

        /// <summary>
        /// Форматирование пути файла для отображения: один путь или список путей из трассировки.
        /// </summary>
        /// <param name="filePath">Исходный путь или список путей, разделённых переводом строки.</param>
        /// <returns>Путь вида Folder/File.cs либо исходное имя, если папки нет.</returns>
        public static string FormatDisplayedFilePath(string? filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return string.Empty;
            }

            if (filePath.IndexOf('\n') < 0 && filePath.IndexOf('\r') < 0)
            {
                return ToShortFilePath(filePath);
            }

            var normalized = filePath.Replace("\r\n", "\n").Replace('\r', '\n');
            var lines = normalized.Split('\n');
            var builder = new StringBuilder(normalized.Length);
            for (var i = 0; i < lines.Length; i++)
            {
                if (i > 0)
                {
                    builder.Append('\n');
                }

                builder.Append(ToShortFilePath(lines[i]));
            }

            return builder.ToString();
        }

        /// <summary>
        /// Сокращение полного пути до имени файла и родительской папки.
        /// </summary>
        /// <param name="filePath">Полный или частичный путь к файлу.</param>
        /// <returns>Строка вида Folder/File.cs либо исходное имя, если папки нет.</returns>
        public static string ToShortFilePath(string? filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return string.Empty;
            }

            var trimmed = filePath.Trim().Replace('\\', '/');
            if (trimmed.Length == 0)
            {
                return string.Empty;
            }

            var slashIndex = trimmed.LastIndexOf('/');
            if (slashIndex < 0)
            {
                return trimmed;
            }

            var fileName = trimmed.Substring(slashIndex + 1);
            if (string.IsNullOrEmpty(fileName))
            {
                return trimmed;
            }

            var directory = trimmed.Substring(0, slashIndex);
            var folderSlashIndex = directory.LastIndexOf('/');
            var folderName = folderSlashIndex < 0 ? directory : directory.Substring(folderSlashIndex + 1);
            if (string.IsNullOrEmpty(folderName))
            {
                return fileName;
            }

            return folderName + "/" + fileName;
        }

        /// <summary>
        /// Проверка, нужно ли игнорировать путь.
        /// </summary>
        /// <param name="fullPath">Полный путь к файлу или директории.</param>
        /// <returns>Статус проверки.</returns>
        public static bool ShouldIgnorePath(string? fullPath)
        {
            if (string.IsNullOrWhiteSpace(fullPath))
            {
                return true;
            }

            if (fullPath.EndsWith(".meta", StringComparison.OrdinalIgnoreCase) ||
                fullPath.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            var parts = fullPath.Split(new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar }, StringSplitOptions.RemoveEmptyEntries);
            for (var i = 0; i < parts.Length; i++)
            {
                var part = parts[i];
                if (string.Equals(part, ".git", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(part, ".vs", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(part, ".idea", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
        #endregion
    }
    /**@}*/
}