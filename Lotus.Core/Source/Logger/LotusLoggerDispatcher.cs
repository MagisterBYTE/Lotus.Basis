using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace Lotus.Core
{
    /** \addtogroup CoreLogger
	*@{*/
    /// <summary>
    /// Центральный диспетчер для трассировки, диагностики, отладки и логирования процесса работы приложения.
    /// </summary>
    /// <remarks>
    /// Центральный диспетчер применяется для трассировки, диагностики, отладки и логирования процесса работы
    /// приложения и обеспечивает хранение и регистрацию как всех системных/межплатформенных сообщений, так и всех
    /// сообщений от бизнес-логики приложения.
    /// </remarks>
    public static class XLogger
    {
        #region Fields
        private static readonly object _syncLock = new object();
        internal static ILotusLoggerView? _logger;
        internal static ListArray<LogMessage>? _messages;
        private static int _maxMessageCount = 10000;
        private static bool _isEnabled = true;
        #endregion

        #region Properties
        /// <summary>
        /// Текущий логгер для визуального отображения.
        /// </summary>
        public static ILotusLoggerView? Logger
        {
            get
            {
                lock (_syncLock)
                {
                    return _logger;
                }
            }
            set
            {
                lock (_syncLock)
                {
                    _logger = value;
                }
            }
        }

        /// <summary>
        /// Объект синхронизации для потокобезопасного доступа к коллекции <see cref="Messages"/> из UI или других потоков.
        /// </summary>
        public static object SyncRoot => _syncLock;

        /// <summary>
        /// Все сообщения.
        /// </summary>
        public static ListArray<LogMessage> Messages
        {
            get
            {
                lock (_syncLock)
                {
                    if (_messages == null)
                    {
                        _messages = new ListArray<LogMessage>
                        {
                            IsNotify = true
                        };
                    }
                    return _messages;
                }
            }
        }

        /// <summary>
        /// Максимальное количество хранимых сообщений в памяти (0 или меньше — без ограничений).
        /// По умолчанию 10000.
        /// </summary>
        public static int MaxMessageCount
        {
            get
            {
                lock (_syncLock)
                {
                    return _maxMessageCount;
                }
            }
            set
            {
                lock (_syncLock)
                {
                    _maxMessageCount = value;
                    TrimMessagesUnsafe();
                }
            }
        }

        /// <summary>
        /// Включено ли логирование.
        /// </summary>
        public static bool IsEnabled
        {
            get
            {
                lock (_syncLock)
                {
                    return _isEnabled;
                }
            }
            set
            {
                lock (_syncLock)
                {
                    _isEnabled = value;
                }
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Оповещение.
        /// </summary>
        /// <param name="message">Сообщение.</param>
        public static void Log(LogMessage? message)
        {
            if (message == null)
            {
                return;
            }

            ILotusLoggerView? currentLogger;
            lock (_syncLock)
            {
                if (!_isEnabled)
                {
                    return;
                }

                AddMessageUnsafe(message);
                currentLogger = _logger;
            }

            currentLogger?.Log(message);
        }

        /// <summary>
        /// Очистка всех накопленных сообщений.
        /// </summary>
        public static void Clear()
        {
            lock (_syncLock)
            {
                _messages?.Clear();
            }
        }

        /// <summary>
        /// Сохранение сообщений в текстовый файл.
        /// </summary>
        /// <param name="fileName">Имя файла.</param>
        /// <param name="includeMetadata">Включать ли дату, тип, модуль и трассировку в файл.</param>
        public static void SaveToText(string? fileName, bool includeMetadata = true)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return;
            }

            LogMessage[] snapshot;
            lock (_syncLock)
            {
                if (_messages == null || _messages.Count == 0)
                {
                    return;
                }

                snapshot = new LogMessage[_messages.Count];
                for (var i = 0; i < _messages.Count; i++)
                {
                    snapshot[i] = _messages[i];
                }
            }

            var directory = Path.GetDirectoryName(fileName);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using (var fileStream = new FileStream(fileName, FileMode.Create, FileAccess.Write, FileShare.Read))
            using (var streamWriter = new StreamWriter(fileStream, Encoding.UTF8))
            {
                for (var i = 0; i < snapshot.Length; i++)
                {
                    var msg = snapshot[i];
                    if (msg != null)
                    {
                        streamWriter.WriteLine(includeMetadata ? msg.ToString() : msg.Text);
                    }
                }
            }
        }
        #endregion

        #region Info methods
        /// <summary>
        /// Оповещение о простой информации.
        /// </summary>
        /// <param name="info">Объект информации.</param>
        /// <param name="memberName">Имя метода (заполняется автоматически).</param>
        /// <param name="filePath">Полный путь к файлу (заполняется автоматически).</param>
        /// <param name="lineNumber">Номер строки в файле (заполняется автоматически).</param>
        public static void LogInfo(object? info,
            [CallerMemberName] string memberName = "",
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0)
        {
            if (info != null)
            {
                LogInternal(string.Empty, info.ToString() ?? string.Empty, TLogType.Info, memberName, filePath, lineNumber);
            }
        }

        /// <summary>
        /// Оповещение о простой информации.
        /// </summary>
        /// <param name="moduleName">Имя модуля/подсистемы.</param>
        /// <param name="info">Объект информации.</param>
        /// <param name="memberName">Имя метода (заполняется автоматически).</param>
        /// <param name="filePath">Полный путь к файлу (заполняется автоматически).</param>
        /// <param name="lineNumber">Номер строки в файле (заполняется автоматически).</param>
        public static void LogInfoModule(string moduleName, object? info,
            [CallerMemberName] string memberName = "",
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0)
        {
            if (info != null)
            {
                LogInternal(moduleName, info.ToString() ?? string.Empty, TLogType.Info, memberName, filePath, lineNumber);
            }
        }

        /// <summary>
        /// Оповещение о простой информации с форматированием данных.
        /// </summary>
        /// <param name="format">Строка с форматом данных.</param>
        /// <param name="args">Список аргументов.</param>
        public static void LogInfoFormat(string? format, params object[]? args)
        {
            if (format != null)
            {
                var text = (args != null && args.Length > 0) ? string.Format(format, args) : format;
                LogFormatInternal(string.Empty, text, TLogType.Info);
            }
        }

        /// <summary>
        /// Оповещение о простой информации с форматированием данных.
        /// </summary>
        /// <param name="moduleName">Имя модуля/подсистемы.</param>
        /// <param name="format">Строка с форматом данных.</param>
        /// <param name="args">Список аргументов.</param>
        public static void LogInfoFormatModule(string moduleName, string? format, params object[]? args)
        {
            if (format != null)
            {
                var text = (args != null && args.Length > 0) ? string.Format(format, args) : format;
                LogFormatInternal(moduleName, text, TLogType.Info);
            }
        }
        #endregion

        #region Warning methods
        /// <summary>
        /// Оповещение о предупреждении.
        /// </summary>
        /// <param name="warning">Объект предупреждения.</param>
        /// <param name="memberName">Имя метода (заполняется автоматически).</param>
        /// <param name="filePath">Полный путь к файлу (заполняется автоматически).</param>
        /// <param name="lineNumber">Номер строки в файле (заполняется автоматически).</param>
        public static void LogWarning(object? warning,
            [CallerMemberName] string memberName = "",
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0)
        {
            if (warning != null)
            {
                LogInternal(string.Empty, warning.ToString() ?? string.Empty, TLogType.Warning, memberName, filePath, lineNumber);
            }
        }

        /// <summary>
        /// Оповещение о предупреждении.
        /// </summary>
        /// <param name="moduleName">Имя модуля/подсистемы.</param>
        /// <param name="warning">Объект предупреждения.</param>
        /// <param name="memberName">Имя метода (заполняется автоматически).</param>
        /// <param name="filePath">Полный путь к файлу (заполняется автоматически).</param>
        /// <param name="lineNumber">Номер строки в файле (заполняется автоматически).</param>
        public static void LogWarningModule(string moduleName, object? warning,
            [CallerMemberName] string memberName = "",
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0)
        {
            if (warning != null)
            {
                LogInternal(moduleName, warning.ToString() ?? string.Empty, TLogType.Warning, memberName, filePath, lineNumber);
            }
        }

        /// <summary>
        /// Оповещение о предупреждении с форматированием данных.
        /// </summary>
        /// <param name="format">Строка с форматом данных.</param>
        /// <param name="args">Список аргументов.</param>
        public static void LogWarningFormat(string? format, params object[]? args)
        {
            if (format != null)
            {
                var text = (args != null && args.Length > 0) ? string.Format(format, args) : format;
                LogFormatInternal(string.Empty, text, TLogType.Warning);
            }
        }

        /// <summary>
        /// Оповещение о предупреждении с форматированием данных.
        /// </summary>
        /// <param name="moduleName">Имя модуля/подсистемы.</param>
        /// <param name="format">Строка с форматом данных.</param>
        /// <param name="args">Список аргументов.</param>
        public static void LogWarningFormatModule(string moduleName, string? format, params object[]? args)
        {
            if (format != null)
            {
                var text = (args != null && args.Length > 0) ? string.Format(format, args) : format;
                LogFormatInternal(moduleName, text, TLogType.Warning);
            }
        }
        #endregion

        #region Error methods
        /// <summary>
        /// Оповещение об ошибке.
        /// </summary>
        /// <param name="error">Объект ошибки.</param>
        /// <param name="memberName">Имя метода (заполняется автоматически).</param>
        /// <param name="filePath">Полный путь к файлу (заполняется автоматически).</param>
        /// <param name="lineNumber">Номер строки в файле (заполняется автоматически).</param>
        public static void LogError(object? error,
            [CallerMemberName] string memberName = "",
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0)
        {
            if (error != null)
            {
                LogInternal(string.Empty, error.ToString() ?? string.Empty, TLogType.Error, memberName, filePath, lineNumber);
            }
        }

        /// <summary>
        /// Оповещение об ошибке.
        /// </summary>
        /// <param name="moduleName">Имя модуля/подсистемы.</param>
        /// <param name="error">Объект ошибки.</param>
        /// <param name="memberName">Имя метода (заполняется автоматически).</param>
        /// <param name="filePath">Полный путь к файлу (заполняется автоматически).</param>
        /// <param name="lineNumber">Номер строки в файле (заполняется автоматически).</param>
        public static void LogErrorModule(string moduleName, object? error,
            [CallerMemberName] string memberName = "",
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0)
        {
            if (error != null)
            {
                LogInternal(moduleName, error.ToString() ?? string.Empty, TLogType.Error, memberName, filePath, lineNumber);
            }
        }

        /// <summary>
        /// Оповещение об ошибке с форматированием данных.
        /// </summary>
        /// <param name="format">Строка с форматом данных.</param>
        /// <param name="args">Список аргументов.</param>
        public static void LogErrorFormat(string? format, params object[]? args)
        {
            if (format != null)
            {
                var text = (args != null && args.Length > 0) ? string.Format(format, args) : format;
                LogFormatInternal(string.Empty, text, TLogType.Error);
            }
        }

        /// <summary>
        /// Оповещение об ошибке с форматированием данных.
        /// </summary>
        /// <param name="moduleName">Имя модуля/подсистемы.</param>
        /// <param name="format">Строка с форматом данных.</param>
        /// <param name="args">Список аргументов.</param>
        public static void LogErrorFormatModule(string moduleName, string? format, params object[]? args)
        {
            if (format != null)
            {
                var text = (args != null && args.Length > 0) ? string.Format(format, args) : format;
                LogFormatInternal(moduleName, text, TLogType.Error);
            }
        }
        #endregion

        #region Exception methods
        /// <summary>
        /// Оповещение об исключении.
        /// </summary>
        /// <param name="exc">Исключение.</param>
        /// <param name="memberName">Имя метода (заполняется автоматически).</param>
        /// <param name="filePath">Полный путь к файлу (заполняется автоматически).</param>
        /// <param name="lineNumber">Номер строки в файле (заполняется автоматически).</param>
        public static void LogException(Exception? exc,
            [CallerMemberName] string memberName = "",
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0)
        {
            if (exc != null)
            {
                LogExceptionInternal(string.Empty, exc, memberName, filePath, lineNumber);
            }
        }

        /// <summary>
        /// Оповещение об исключении.
        /// </summary>
        /// <param name="moduleName">Имя модуля/подсистемы.</param>
        /// <param name="exc">Исключение.</param>
        /// <param name="memberName">Имя метода (заполняется автоматически).</param>
        /// <param name="filePath">Полный путь к файлу (заполняется автоматически).</param>
        /// <param name="lineNumber">Номер строки в файле (заполняется автоматически).</param>
        public static void LogExceptionModule(string moduleName, Exception? exc,
            [CallerMemberName] string memberName = "",
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0)
        {
            if (exc != null)
            {
                LogExceptionInternal(moduleName, exc, memberName, filePath, lineNumber);
            }
        }
        #endregion

        #region Result methods
        /// <summary>
        /// Оповещение о результате операции.
        /// </summary>
        /// <param name="result">Результат.</param>
        /// <param name="memberName">Имя метода (заполняется автоматически).</param>
        /// <param name="filePath">Полный путь к файлу (заполняется автоматически).</param>
        /// <param name="lineNumber">Номер строки в файле (заполняется автоматически).</param>
        public static void LogResult(Result? result,
            [CallerMemberName] string memberName = "",
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0)
        {
            if (result != null)
            {
                var logType = result.Succeeded ? TLogType.Succeed : TLogType.Failed;
                LogInternal(string.Empty, result.Message ?? string.Empty, logType, memberName, filePath, lineNumber);
            }
        }

        /// <summary>
        /// Оповещение о результате операции.
        /// </summary>
        /// <param name="moduleName">Имя модуля/подсистемы.</param>
        /// <param name="result">Результат.</param>
        /// <param name="memberName">Имя метода (заполняется автоматически).</param>
        /// <param name="filePath">Полный путь к файлу (заполняется автоматически).</param>
        /// <param name="lineNumber">Номер строки в файле (заполняется автоматически).</param>
        public static void LogResultModule(string moduleName, Result? result,
            [CallerMemberName] string memberName = "",
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0)
        {
            if (result != null)
            {
                var logType = result.Succeeded ? TLogType.Succeed : TLogType.Failed;
                LogInternal(moduleName, result.Message ?? string.Empty, logType, memberName, filePath, lineNumber);
            }
        }
        #endregion

        #region Private methods
        private static void LogInternal(string moduleName, string text, TLogType type,
            string memberName, string filePath, int lineNumber)
        {
            ILotusLoggerView? currentLogger;
            LogMessage message;

            lock (_syncLock)
            {
                if (!_isEnabled)
                {
                    return;
                }

                message = new LogMessage(moduleName, text, type)
                {
                    MemberName = memberName ?? string.Empty,
                    FilePath = filePath ?? string.Empty,
                    LineNumber = lineNumber
                };

                AddMessageUnsafe(message);
                currentLogger = _logger;
            }

            currentLogger?.Log(message);
        }

        private static void LogFormatInternal(string moduleName, string text, TLogType type)
        {
            ILotusLoggerView? currentLogger;

            lock (_syncLock)
            {
                if (!_isEnabled)
                {
                    return;
                }

                var message = new LogMessage(moduleName, text, type);
                AddMessageUnsafe(message);
                currentLogger = _logger;
            }

            if (currentLogger != null)
            {
                if (string.IsNullOrEmpty(moduleName))
                {
                    currentLogger.Log(text, type);
                }
                else
                {
                    currentLogger.LogModule(moduleName, text, type);
                }
            }
        }

        private static void LogExceptionInternal(string moduleName, Exception exc,
            string memberName, string filePath, int lineNumber)
        {
            ILotusLoggerView? currentLogger;
            LogMessage message;

            lock (_syncLock)
            {
                if (!_isEnabled)
                {
                    return;
                }

                var text = FormatExceptionSummary(exc);
                message = new LogMessage(moduleName, text, TLogType.Exception)
                {
                    MemberName = memberName ?? string.Empty,
                    FilePath = filePath ?? string.Empty,
                    LineNumber = lineNumber,
                    Exception = exc,
                    StackTrace = exc.StackTrace ?? string.Empty
                };

                AddMessageUnsafe(message);
                currentLogger = _logger;
            }

            currentLogger?.Log(message);
        }

        private static string FormatExceptionSummary(Exception exc)
        {
            if (exc.InnerException == null)
            {
                return $"{exc.GetType().Name}: {exc.Message}";
            }

            var sb = new StringBuilder();
            Exception? current = exc;
            while (current != null)
            {
                if (sb.Length > 0)
                {
                    sb.Append(" ---> ");
                }
                sb.Append(current.GetType().Name).Append(": ").Append(current.Message);
                current = current.InnerException;
            }
            return sb.ToString();
        }

        private static void AddMessageUnsafe(LogMessage message)
        {
            if (_messages == null)
            {
                _messages = new ListArray<LogMessage>
                {
                    IsNotify = true
                };
            }

            _messages.Add(message);
            TrimMessagesUnsafe();
        }

        private static void TrimMessagesUnsafe()
        {
            if (_messages == null || _maxMessageCount <= 0)
            {
                return;
            }

            while (_messages.Count > _maxMessageCount)
            {
                _messages.RemoveAt(0);
            }
        }
        #endregion
    }
    /**@}*/
}
