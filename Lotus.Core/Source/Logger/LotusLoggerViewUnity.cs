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
    public sealed class UnityLoggerView : ILotusLoggerView, IDisposable
    {
        #region Static fields
        [ThreadStatic]
        private static bool _isDispatchingToUnity;

        private static UnityLoggerView _instance;
        private static bool _autoInitializeEnabled = true;
        private static bool _defaultCaptureUnityLogs = true;
        #endregion

        #region Static properties
        /// <summary>
        /// Текущий активный экземпляр Unity-логгера.
        /// </summary>
        public static UnityLoggerView Instance
        {
            get { return _instance; }
        }

        /// <summary>
        /// Включить или отключить автоматическую инициализацию при старте.
        /// </summary>
        public static bool AutoInitializeEnabled
        {
            get { return _autoInitializeEnabled; }
            set { _autoInitializeEnabled = value; }
        }

        /// <summary>
        /// Перехватывать ли системные сообщения Unity по умолчанию при автоинициализации.
        /// </summary>
        public static bool DefaultCaptureUnityLogs
        {
            get { return _defaultCaptureUnityLogs; }
            set { _defaultCaptureUnityLogs = value; }
        }
        #endregion

        #region Fields
        private readonly bool _captureUnityLogs;
        private bool _isDisposed;
        #endregion

        #region Properties
        /// <summary>
        /// Использовать форматирование Rich Text в консоли Unity.
        /// </summary>
        public bool UseRichText { get; set; }

        /// <summary>
        /// Добавлять краткую трассировку вызова (<see cref="LogMessage.TraceShort"/>) к тексту сообщения.
        /// </summary>
        public bool IncludeTrace { get; set; }
        #endregion

        #region Static Initialization
#if UNITY_EDITOR
        /// <summary>
        /// Инициализация логгера при загрузке или перезагрузке домена в редакторе Unity.
        /// </summary>
        [UnityEditor.InitializeOnLoadMethod]
        private static void InitializeOnEditorLoad()
        {
            if (!_autoInitializeEnabled)
            {
                return;
            }

            // Гарантируем чистый перезапуск при Fast Enter Play Mode (отключенном Domain Reload)
            UnityEditor.AssemblyReloadEvents.beforeAssemblyReload -= Shutdown;
            UnityEditor.AssemblyReloadEvents.beforeAssemblyReload += Shutdown;

            Install(_defaultCaptureUnityLogs);
        }
#endif

        /// <summary>
        /// Автоматическая инициализация логгера перед загрузкой первой сцены.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void InitializeOnSubsystemRegistration()
        {
            // Сброс статического состояния для корректной работы при отключенном Domain Reload в Unity
            _isDispatchingToUnity = false;

            if (_instance != null)
            {
                _instance.Dispose();
                _instance = null;
            }

            if (_autoInitializeEnabled)
            {
                Install(_defaultCaptureUnityLogs);
            }
        }

        /// <summary>
        /// Создать (если не создан) и подключить <see cref="UnityLoggerView"/> к <see cref="XLogger.Logger"/>.
        /// </summary>
        /// <param name="captureUnityLogs">Подписаться на системные логи и исключения Unity.</param>
        /// <param name="useRichText">Использовать теги цвета в консоли Unity.</param>
        /// <param name="includeTrace">Добавлять строку трассировки вызова.</param>
        /// <returns>Активный экземпляр <see cref="UnityLoggerView"/>.</returns>
        public static UnityLoggerView Install(bool captureUnityLogs = true, bool useRichText = true, bool includeTrace = true)
        {
            if (_instance != null && !_instance._isDisposed)
            {
                _instance.UseRichText = useRichText;
                _instance.IncludeTrace = includeTrace;

                if (XLogger.Logger == null)
                {
                    XLogger.Logger = _instance;
                }

                return _instance;
            }

            _instance = new UnityLoggerView(captureUnityLogs)
            {
                UseRichText = useRichText,
                IncludeTrace = includeTrace
            };

            XLogger.Logger = _instance;
            return _instance;
        }

        /// <summary>
        /// Отключить и освободить текущий экземпляр логгера.
        /// </summary>
        public static void Shutdown()
        {
            if (_instance != null)
            {
                if (ReferenceEquals(XLogger.Logger, _instance))
                {
                    XLogger.Logger = null;
                }

                _instance.Dispose();
                _instance = null;
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="captureUnityLogs">
        /// Если <c>true</c>, перехватывает системные сообщения и исключения Unity в <see cref="XLogger.Messages"/>.
        /// </param>
        public UnityLoggerView(bool captureUnityLogs = true)
        {
            _captureUnityLogs = captureUnityLogs;
            UseRichText = true;
            IncludeTrace = true;

            if (_captureUnityLogs)
            {
                Application.logMessageReceivedThreaded += OnUnityLogMessageReceived;
            }
        }
        #endregion

        #region ILotusLoggerView methods
        /// <summary>
        /// Общее оповещение.
        /// </summary>
        /// <param name="text">Текст сообщения.</param>
        /// <param name="type">Тип сообщения.</param>
        public void Log(string text, TLogType type)
        {
            if (_isDisposed || string.IsNullOrEmpty(text))
            {
                return;
            }

            DispatchToUnityConsole(FormatMessage(null, text, type, null), type, null);
        }

        /// <summary>
        /// Общее оповещение.
        /// </summary>
        /// <param name="message">Сообщение.</param>
        public void Log(LogMessage message)
        {
            if (_isDisposed || message == null)
            {
                return;
            }

            var formatted = FormatMessage(message.Module, message.Text, message.Type, IncludeTrace ? message.TraceShort : null);
            DispatchToUnityConsole(formatted, message.Type, message.Exception);
        }

        /// <summary>
        /// Оповещение определённого модуля/подсистемы.
        /// </summary>
        /// <param name="moduleName">Имя модуля/подсистемы.</param>
        /// <param name="text">Текст сообщения.</param>
        /// <param name="type">Тип сообщения.</param>
        public void LogModule(string moduleName, string text, TLogType type)
        {
            if (_isDisposed || string.IsNullOrEmpty(text))
            {
                return;
            }

            DispatchToUnityConsole(FormatMessage(moduleName, text, type, null), type, null);
        }
        #endregion

        #region IDisposable methods
        /// <summary>
        /// Освобождает ресурсы и отписывается от событий Unity.
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;

            if (_captureUnityLogs)
            {
                Application.logMessageReceivedThreaded -= OnUnityLogMessageReceived;
            }

            if (ReferenceEquals(_instance, this))
            {
                _instance = null;
            }
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Передача сообщения в консоль Unity.
        /// </summary>
        /// <param name="formattedText">Форматированный текст сообщения.</param>
        /// <param name="type">Тип сообщения.</param>
        /// <param name="exception">Исключение.</param>
        private void DispatchToUnityConsole(string formattedText, TLogType type, Exception exception)
        {
            var previousFlag = _isDispatchingToUnity;
            _isDispatchingToUnity = true;

            try
            {
                switch (type)
                {
                    case TLogType.Info:
                    case TLogType.Succeed:
                        Debug.Log(formattedText);
                        break;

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
                            Debug.LogError(formattedText);
                            Debug.LogException(exception);
                        }
                        else
                        {
                            Debug.LogError(formattedText);
                        }
                        break;
                }
            }
            finally
            {
                _isDispatchingToUnity = previousFlag;
            }
        }

        /// <summary>
        /// Форматирование сообщения.
        /// </summary>
        /// <param name="moduleName">Имя модуля.</param>
        /// <param name="text">Текст сообщения.</param>
        /// <param name="type">Тип сообщения.</param>
        /// <param name="traceShort">Трассировка вызова.</param>
        /// <returns>Форматированный текст сообщения.</returns>
        private string FormatMessage(string moduleName, string text, TLogType type, string traceShort)
        {
            var sb = new System.Text.StringBuilder(128);

            if (!string.IsNullOrEmpty(moduleName))
            {
                if (UseRichText)
                {
                    sb.Append("<b>[").Append(moduleName).Append("]</b> ");
                }
                else
                {
                    sb.Append('[').Append(moduleName).Append("] ");
                }
            }

            if (type == TLogType.Succeed)
            {
                sb.Append(UseRichText ? "<color=#4CAF50>[OK]</color> " : "[OK] ");
            }
            else if (type == TLogType.Failed)
            {
                sb.Append(UseRichText ? "<color=#F44336>[FAIL]</color> " : "[FAIL] ");
            }

            sb.Append(text);

            if (!string.IsNullOrEmpty(traceShort))
            {
                sb.AppendLine();
                if (UseRichText)
                {
                    sb.Append("<color=#888888>").Append(traceShort).Append("</color>");
                }
                else
                {
                    sb.Append(traceShort);
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// Обработка сообщения Unity.
        /// </summary>
        /// <param name="condition">Условие сообщения.</param>
        /// <param name="stackTrace">Трассировка вызова.</param>
        /// <param name="unityLogType">Тип сообщения Unity.</param>
        private void OnUnityLogMessageReceived(string condition, string stackTrace, LogType unityLogType)
        {
            if (_isDisposed || _isDispatchingToUnity)
            {
                return;
            }

            var logType = ConvertUnityLogType(unityLogType);
            var message = new LogMessage("Unity", condition ?? string.Empty, logType);

            if (!string.IsNullOrEmpty(stackTrace))
            {
                message.StackTrace = stackTrace;
                message.ParseStackTrace(stackTrace);
            }

            lock (XLogger.SyncRoot)
            {
                XLogger.Messages.Add(message);
                while (XLogger.Messages.Count > XLogger.MaxMessageCount)
                {
                    XLogger.Messages.RemoveAt(0);
                }
            }
        }

        /// <summary>
        /// Преобразование типа сообщения Unity в тип сообщения Lotus.
        /// </summary>
        /// <param name="unityLogType">Тип сообщения Unity.</param>
        /// <returns>Тип сообщения Lotus.</returns>
        private static TLogType ConvertUnityLogType(LogType unityLogType)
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
                default:
                    return TLogType.Info;
            }
        }
        #endregion
    }
    /**@}*/
}
#endif
