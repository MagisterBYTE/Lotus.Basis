#if UNITY_2017_1_OR_NEWER
using System;
using UnityEngine;

namespace Lotus.Core
{
    /** \addtogroup CoreLogger
	*@{*/
    /// <summary>
    /// Реализация регистратора логов для интеграции <see cref="XLogger"/> с консолью Unity (<see cref="Debug"/>).
    /// </summary>
    /// <remarks>
    /// Поддерживает двустороннюю работу:
    /// 1. Вывод сообщений <see cref="XLogger"/> в консоль Unity с цветовым выделением модулей и трассировкой.
    /// 2. Опциональный перехват внутренних сообщений Unity (<see cref="Application.logMessageReceivedThreaded"/>)
    ///    в коллекцию <see cref="XLogger.Messages"/> без возникновения бесконечной рекурсии.
    /// </remarks>
    public class UnityLoggerView : ILotusLoggerView, IDisposable
    {
        #region Fields
        [ThreadStatic]
        private static bool _isDispatchingToUnity;

        private bool _isCapturingUnityLogs;
        private bool _isDisposed;
        #endregion

        #region Properties
        /// <summary>
        /// Включать ли краткую трассировку (<see cref="LogMessage.TraceShort"/>) при выводе в консоль Unity.
        /// </summary>
        public bool IncludeTrace { get; set; } = true;

        /// <summary>
        /// Использовать ли rich-text разметку цветов в консоли Unity.
        /// </summary>
        public bool UseRichText { get; set; } = true;

        /// <summary>
        /// Включён ли перехват системных логов и исключений Unity в <see cref="XLogger"/>.
        /// </summary>
        public bool IsCapturingUnityLogs => _isCapturingUnityLogs;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует логгер консоли Unity.
        /// </summary>
        /// <param name="captureUnityLogs">Подписаться ли на события <see cref="Application.logMessageReceivedThreaded"/>.</param>
        /// <param name="attachToXLogger">Установить ли этот экземпляр в <see cref="XLogger.Logger"/>.</param>
        public UnityLoggerView(bool captureUnityLogs = true, bool attachToXLogger = true)
        {
            if (attachToXLogger)
            {
                XLogger.Logger = this;
            }

            if (captureUnityLogs)
            {
                StartCaptureUnityLogs();
            }
        }
        #endregion

        #region System methods
        /// <summary>
        /// Освобождение ресурсов и отписка от событий Unity.
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            StopCaptureUnityLogs();

            if (ReferenceEquals(XLogger.Logger, this))
            {
                XLogger.Logger = null;
            }
        }
        #endregion

        #region Capture control methods
        /// <summary>
        /// Начать перехват системных сообщений и необработанных исключений Unity в <see cref="XLogger"/>.
        /// </summary>
        public void StartCaptureUnityLogs()
        {
            if (_isCapturingUnityLogs || _isDisposed)
            {
                return;
            }

            Application.logMessageReceivedThreaded += OnUnityLogMessageReceivedHandler;
            _isCapturingUnityLogs = true;
        }

        /// <summary>
        /// Остановить перехват системных сообщений Unity.
        /// </summary>
        public void StopCaptureUnityLogs()
        {
            if (!_isCapturingUnityLogs)
            {
                return;
            }

            Application.logMessageReceivedThreaded -= OnUnityLogMessageReceivedHandler;
            _isCapturingUnityLogs = false;
        }
        #endregion

        #region ILotusLoggerView methods
        /// <summary>
        /// Общее оповещение.
        /// </summary>
        /// <param name="message">Сообщение.</param>
        public void Log(LogMessage message)
        {
            if (message == null || _isDispatchingToUnity)
            {
                return;
            }

            var formatted = FormatForUnityConsole(message);
            WriteToUnityDebug(formatted, message.Type, message.Exception);
        }

        /// <summary>
        /// Общее оповещение.
        /// </summary>
        /// <param name="text">Текст сообщения.</param>
        /// <param name="type">Тип сообщения.</param>
        public void Log(string text, TLogType type)
        {
            if (string.IsNullOrEmpty(text) || _isDispatchingToUnity)
            {
                return;
            }

            var formatted = FormatPrefix(string.Empty, type) + text;
            WriteToUnityDebug(formatted, type, null);
        }

        /// <summary>
        /// Оповещение определённого модуля/подсистемы.
        /// </summary>
        /// <param name="moduleName">Имя модуля/подсистемы.</param>
        /// <param name="text">Текст сообщения.</param>
        /// <param name="type">Тип сообщения.</param>
        public void LogModule(string moduleName, string text, TLogType type)
        {
            if (string.IsNullOrEmpty(text) || _isDispatchingToUnity)
            {
                return;
            }

            var formatted = FormatPrefix(moduleName, type) + text;
            WriteToUnityDebug(formatted, type, null);
        }
        #endregion

        #region Private methods
        private void OnUnityLogMessageReceivedHandler(string condition, string stackTrace, LogType unityLogType)
        {
            // Игнорируем сообщения, которые мы сами только что отправили в Debug.Log*.
            if (_isDispatchingToUnity)
            {
                return;
            }

            var mappedType = MapUnityLogType(unityLogType);
            var message = new LogMessage("Unity", condition ?? string.Empty, mappedType);

            if (!string.IsNullOrEmpty(stackTrace))
            {
                message.ParseStackTrace(stackTrace);
            }

            lock (XLogger.SyncRoot)
            {
                if (!XLogger.IsEnabled)
                {
                    return;
                }

                XLogger.Messages.Add(message);
                var maxCount = XLogger.MaxMessageCount;
                if (maxCount > 0)
                {
                    while (XLogger.Messages.Count > maxCount)
                    {
                        XLogger.Messages.RemoveAt(0);
                    }
                }
            }
        }

        private void WriteToUnityDebug(string formattedText, TLogType type, Exception? exception)
        {
            _isDispatchingToUnity = true;
            try
            {
                switch (type)
                {
                    case TLogType.Warning:
                        Debug.LogWarning(formattedText);
                        break;

                    case TLogType.Error:
                    case TLogType.Failed:
                        Debug.LogError(formattedText);
                        break;

                    case TLogType.Exception:
                        if (exception != null)
                        {
                            Debug.LogException(exception);
                        }
                        else
                        {
                            Debug.LogError(formattedText);
                        }
                        break;

                    case TLogType.Info:
                    case TLogType.Succeed:
                    default:
                        Debug.Log(formattedText);
                        break;
                }
            }
            finally
            {
                _isDispatchingToUnity = false;
            }
        }

        private string FormatForUnityConsole(LogMessage message)
        {
            var prefix = FormatPrefix(message.Module, message.Type);
            var trace = IncludeTrace ? message.TraceShort : string.Empty;

            if (!string.IsNullOrEmpty(trace))
            {
                return UseRichText
                    ? $"{prefix}{message.Text} <color=#888888>({trace})</color>"
                    : $"{prefix}{message.Text} ({trace})";
            }

            return prefix + message.Text;
        }

        private string FormatPrefix(string moduleName, TLogType type)
        {
            var hasModule = !string.IsNullOrEmpty(moduleName);

            if (!UseRichText)
            {
                if (type == TLogType.Succeed)
                {
                    return hasModule ? $"[{moduleName}] [OK] " : "[OK] ";
                }
                if (type == TLogType.Failed)
                {
                    return hasModule ? $"[{moduleName}] [FAIL] " : "[FAIL] ";
                }
                return hasModule ? $"[{moduleName}] " : string.Empty;
            }

            var modulePart = hasModule ? $"<b><color=#4FC3F7>[{moduleName}]</color></b> " : string.Empty;

            switch (type)
            {
                case TLogType.Succeed:
                    return $"{modulePart}<b><color=#66BB6A>[OK]</color></b> ";
                case TLogType.Failed:
                    return $"{modulePart}<b><color=#EF5350>[FAIL]</color></b> ";
                default:
                    return modulePart;
            }
        }

        private static TLogType MapUnityLogType(LogType unityLogType)
        {
            switch (unityLogType)
            {
                case LogType.Warning:
                    return TLogType.Warning;
                case LogType.Error:
                case LogType.Assert:
                    return TLogType.Error;
                case LogType.Exception:
                    return TLogType.Exception;
                case LogType.Log:
                default:
                    return TLogType.Info;
            }
        }
        #endregion
    }
    /**@}*/
}
#endif
