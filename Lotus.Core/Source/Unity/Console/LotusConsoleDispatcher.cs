#if UNITY_2017_1_OR_NEWER
using System;
using System.Collections.Generic;
using System.Text;

using UnityEngine;

#if UNITY_7000_0_OR_NEWER
using NoAutoStaticsCleanupAttribute = Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanupAttribute;
#else
using NoAutoStaticsCleanupAttribute = Lotus.Core.LotusNoAutoStaticsCleanupAttribute;
#endif

namespace Lotus.Core
{
    /** \addtogroup CoreUnityConsole
    *@{*/
    /// <summary>
    /// Центральный диспетчер консоли
    /// </summary>
    /// <remarks>
    /// <para>
    /// Реализация центрального диспетчера консоли, обеспечивающего визуализацию сообщений из <see cref="XLogger"/>,
    /// исполнение зарегистрированных команд и отправку сообщений через <see cref="XMessageDispatcher"/>.
    /// </para>
    /// <para>
    /// Управляется центральным диспетчером <see cref="LotusSystemDispatcher"/>.
    /// Перехват системных логов Unity делегируется <see cref="UnityLoggerView"/> во избежание дублирования записей.
    /// </para>
    /// </remarks>
    public static class XConsoleDispatcher
    {
        #region Constants
        /// <summary>
        /// Имя встроенной команды включения отображения трассировки стека
        /// </summary>
        public const string CMD_TRACE_ON = "ft1";

        /// <summary>
        /// Имя встроенной команды отключения отображения трассировки стека
        /// </summary>
        public const string CMD_TRACE_OFF = "ft0";

        /// <summary>
        /// Имя встроенной команды очистки логов
        /// </summary>
        public const string CMD_CLEAR = "clear";

        private const string INPUT_CONTROL_NAME = "LotusConsoleInputField";
        #endregion

        #region Fields
        /// <summary>
        /// Зарегистрированные консольные команды (регистронезависимый поиск по имени)
        /// </summary>
        [NoAutoStaticsCleanup]
        public static readonly Dictionary<string, Action<string>> Commands =
            new Dictionary<string, Action<string>>(StringComparer.OrdinalIgnoreCase);

        // Параметры отображения
        [NoAutoStaticsCleanup]
        internal static Rect _viewRect;
        [NoAutoStaticsCleanup]
        internal static Vector2 _scroll;
        [NoAutoStaticsCleanup]
        internal static bool _isCollapsed;
        [NoAutoStaticsCleanup]
        internal static bool _isOpened;
        [NoAutoStaticsCleanup]
        internal static bool _showTrace;
        [NoAutoStaticsCleanup]
        internal static bool _autoScroll = true;

#if UNITY_EDITOR || UNITY_STANDALONE
        [NoAutoStaticsCleanup]
        internal static float _heightCaption = 30f;
        [NoAutoStaticsCleanup]
        internal static float _widthButtonMode = 130f;
#else
        [NoAutoStaticsCleanup]
        internal static float _heightCaption = 40f;
        [NoAutoStaticsCleanup]
        internal static float _widthButtonMode = 160f;
#endif

        // Фильтрация типов сообщений
        [NoAutoStaticsCleanup]
        internal static bool _showInfo = true;
        [NoAutoStaticsCleanup]
        internal static bool _showWarning = true;
        [NoAutoStaticsCleanup]
        internal static bool _showError = true;

        // Режим ввода команды или сообщения
        [NoAutoStaticsCleanup]
        internal static TConsoleInputMode _modeCommand = TConsoleInputMode.None;
        [NoAutoStaticsCleanup]
        internal static string _inputString = string.Empty;
        [NoAutoStaticsCleanup]
        internal static bool _focusInputNextFrame;

        // Стили для отображения
        [NoAutoStaticsCleanup]
        internal static GUIStyle _columnHeaderStyle;
        [NoAutoStaticsCleanup]
        internal static GUIStyle _itemStyle;
        [NoAutoStaticsCleanup]
        internal static GUIStyle _panelStyle;
        [NoAutoStaticsCleanup]
        internal static GUIStyle _titleStyle;

        // Кэширование заголовка и списка отрисовки для исключения лишних аллокаций
        [NoAutoStaticsCleanup]
        internal static string _titleConsole = "Console [messages: <color=yellow>0</color>]";
        [NoAutoStaticsCleanup]
        internal static int _lastObservedCount = -1;
        [NoAutoStaticsCleanup]
        internal static LogMessage _lastObservedMessage;
        [NoAutoStaticsCleanup]
        internal static readonly List<LogMessage> _renderBuffer = new List<LogMessage>(256);
        [NoAutoStaticsCleanup]
        internal static readonly StringBuilder _titleBuilder = new StringBuilder(128);
        #endregion

        #region Properties
        /// <summary>
        /// Свернуть окно консоли в компактную кнопку
        /// </summary>
        public static bool IsCollapsed
        {
            get { return _isCollapsed; }
            set { _isCollapsed = value; }
        }

        /// <summary>
        /// Открыть/закрыть окно консоли
        /// </summary>
        public static bool IsOpened
        {
            get { return _isOpened; }
            set
            {
                _isOpened = value;
                if (_isOpened)
                {
                    _autoScroll = true;
                }
            }
        }

        /// <summary>
        /// Показывать ли колонки трассировки вызовов (MemberName, FilePath)
        /// </summary>
        public static bool ShowTrace
        {
            get { return _showTrace; }
            set { _showTrace = value; }
        }

        /// <summary>
        /// Автоматически прокручивать список вниз при появлении новых сообщений
        /// </summary>
        public static bool AutoScroll
        {
            get { return _autoScroll; }
            set { _autoScroll = value; }
        }

        /// <summary>
        /// Текущий режим строки ввода консоли
        /// </summary>
        public static TConsoleInputMode InputMode
        {
            get { return _modeCommand; }
            set
            {
                _modeCommand = value;
                if (_modeCommand != TConsoleInputMode.None)
                {
                    _focusInputNextFrame = true;
                }
            }
        }
        #endregion

        #region Dispatcher methods
        /// <summary>
        /// Сброс статического состояния при отключенном Domain Reload (Fast Enter Play Mode)
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Commands.Clear();

            _viewRect = default;
            _scroll = Vector2.zero;
            _isCollapsed = false;
            _isOpened = false;
            _showTrace = false;
            _autoScroll = true;

#if UNITY_EDITOR || UNITY_STANDALONE
            _heightCaption = 30f;
            _widthButtonMode = 130f;
#else
            _heightCaption = 40f;
            _widthButtonMode = 160f;
#endif

            _showInfo = true;
            _showWarning = true;
            _showError = true;

            _modeCommand = TConsoleInputMode.None;
            _inputString = string.Empty;
            _focusInputNextFrame = false;

            _columnHeaderStyle = null;
            _itemStyle = null;
            _panelStyle = null;
            _titleStyle = null;

            _titleConsole = "Console [messages: <color=yellow>0</color>]";
            _lastObservedCount = -1;
            _lastObservedMessage = null;
            _renderBuffer.Clear();
            _titleBuilder.Clear();
        }

        /// <summary>
        /// Перезапуск данных центрального диспетчера в режиме редактора
        /// </summary>
        public static void OnResetEditor()
        {
            ResetStaticState();
            OnInit();
        }

        /// <summary>
        /// Первичная инициализация данных центрального диспетчера
        /// </summary>
        public static void OnInit()
        {
            // Гарантируем, что UnityLoggerView подключен для перехвата логов Unity без дублирования подписки
            if (UnityLoggerView.Instance == null && XLogger.Logger == null)
            {
                UnityLoggerView.Install(UnityLoggerView.DefaultCaptureUnityLogs);
            }

            _inputString = string.Empty;
            _lastObservedCount = -1;
            _lastObservedMessage = null;
            _showTrace = Application.GetStackTraceLogType(LogType.Log) != StackTraceLogType.None;

            UpdateTitleIfNeeded(true);
        }

        /// <summary>
        /// Рисование окна консоли и сообщений лога
        /// </summary>
        /// <param name="heightPanel">Высота развернутой панели консоли</param>
        public static void OnGUI(float heightPanel)
        {
            EnsureStylesInitialized();
            UpdateTitleIfNeeded(false);

            var screenWidth = Screen.width;
            var screenHeight = Screen.height;

            if (_isCollapsed)
            {
                const float widthButton = 50f;
                _viewRect.x = screenWidth - widthButton;
                _viewRect.y = screenHeight - _heightCaption;
                _viewRect.width = widthButton;
                _viewRect.height = _heightCaption;

                GUILayout.BeginArea(_viewRect);
                {
                    DrawButtonCollapsed(widthButton, _heightCaption);
                }
                GUILayout.EndArea();
                return;
            }

            var clampedHeight = Mathf.Clamp(heightPanel, _heightCaption * 2f, screenHeight);
            _viewRect.x = 0f;
            _viewRect.y = _isOpened ? screenHeight - clampedHeight : screenHeight - _heightCaption;
            _viewRect.width = screenWidth;
            _viewRect.height = _isOpened ? clampedHeight : _heightCaption;

            if (_isOpened)
            {
                GUI.depth = 1;
                GUI.Box(_viewRect, GUIContent.none, _panelStyle);

                GUILayout.BeginArea(_viewRect);
                {
                    DrawHeaderArea();
                    DrawFilterBar();

                    if (_showTrace)
                    {
                        DrawMessageAreaTrace();
                    }
                    else
                    {
                        DrawMessageAreaNone();
                    }
                }
                GUILayout.EndArea();
            }
            else
            {
                GUI.Box(_viewRect, GUIContent.none, _panelStyle);

                GUILayout.BeginArea(_viewRect);
                {
                    DrawHeaderArea();
                }
                GUILayout.EndArea();
            }
        }

        /// <summary>
        /// Завершение работы центрального диспетчера
        /// </summary>
        public static void OnShutdown()
        {
            _renderBuffer.Clear();
            _lastObservedMessage = null;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Разбор строки ввода на имя и полный остаток аргументов и запуск команды или отправка сообщения
        /// </summary>
        private static void ExecuteInput()
        {
            if (string.IsNullOrWhiteSpace(_inputString))
            {
                return;
            }

            var trimmed = _inputString.Trim();
            var spaceIndex = trimmed.IndexOf(' ');
            var name = spaceIndex < 0 ? trimmed : trimmed.Substring(0, spaceIndex);
            var arg = spaceIndex < 0 ? string.Empty : trimmed.Substring(spaceIndex + 1).Trim();

            if (_modeCommand == TConsoleInputMode.Command)
            {
                ExecuteCommand(name, arg);
            }
            else if (_modeCommand == TConsoleInputMode.Message)
            {
                SendConsoleMessage(name, arg);
            }

            _autoScroll = true;
            UpdateTitleIfNeeded(true);
        }

        /// <summary>
        /// Исполнение консольной команды
        /// </summary>
        /// <param name="name">Имя команды</param>
        /// <param name="arg">Строка аргументов</param>
        private static void ExecuteCommand(string name, string arg)
        {
            if (Commands.TryGetValue(name, out var handler) && handler != null)
            {
                try
                {
                    handler.Invoke(arg);
                    XLogger.Log(new LogMessage("Console", "Command <" + name + "> executed", TLogType.Succeed));
                }
                catch (Exception ex)
                {
                    XLogger.LogExceptionModule("Console", ex);
                }

                return;
            }

            // Встроенные системные команды
            if (string.Equals(name, CMD_TRACE_OFF, StringComparison.OrdinalIgnoreCase))
            {
                _showTrace = false;
                XLogger.Log(new LogMessage("Console", "System command <ft0>: trace disabled", TLogType.Succeed));
            }
            else if (string.Equals(name, CMD_TRACE_ON, StringComparison.OrdinalIgnoreCase))
            {
                _showTrace = true;
                XLogger.Log(new LogMessage("Console", "System command <ft1>: trace enabled", TLogType.Succeed));
            }
            else if (string.Equals(name, CMD_CLEAR, StringComparison.OrdinalIgnoreCase))
            {
                ClearMessages();
            }
            else
            {
                XLogger.Log(new LogMessage("Console", "Command <" + name + "> not found", TLogType.Failed));
            }
        }

        /// <summary>
        /// Отправка сообщения через XMessageDispatcher
        /// </summary>
        /// <param name="name">Имя сообщения</param>
        /// <param name="arg">Аргумент сообщения</param>
        private static void SendConsoleMessage(string name, string arg)
        {
            var message = new CMessageConsole(name, arg)
            {
                Sender = typeof(XConsoleDispatcher)
            };

            XMessageDispatcher.SendMessage(message);
            XLogger.Log(new LogMessage("Console", "Message sent: Name <" + name + "> Arg <" + arg + ">", TLogType.Info));
        }

        /// <summary>
        /// Очистка всех сообщений лога
        /// </summary>
        public static void ClearMessages()
        {
            XLogger.Clear();
            _renderBuffer.Clear();
            _scroll = Vector2.zero;
            UpdateTitleIfNeeded(true);
        }
        #endregion

        #region Draw methods
        /// <summary>
        /// Ленивая инициализация стилей IMGUI
        /// </summary>
        private static void EnsureStylesInitialized()
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            const int baseFontSize = 14;
#else
            const int baseFontSize = 18;
#endif
            if (_itemStyle == null)
            {
                _itemStyle = new GUIStyle(GUIStyle.none)
                {
                    fontSize = baseFontSize,
                    alignment = TextAnchor.MiddleLeft,
                    wordWrap = true
                };
                _itemStyle.normal.textColor = Color.white;
            }

            if (_panelStyle == null)
            {
                _panelStyle = new GUIStyle(GUIStyle.none)
                {
                    fontSize = 12,
                    alignment = TextAnchor.UpperLeft
                };
                _panelStyle.normal.background = XTexture2D.BlackAlpha75;
                _panelStyle.normal.textColor = Color.white;
            }

            if (_columnHeaderStyle == null)
            {
                _columnHeaderStyle = new GUIStyle(GUIStyle.none)
                {
                    fontSize = baseFontSize,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleLeft
                };
                _columnHeaderStyle.normal.background = XTexture2D.BlackAlpha75;
                _columnHeaderStyle.normal.textColor = Color.white;
            }

            if (_titleStyle == null)
            {
                _titleStyle = new GUIStyle(GUI.skin.box)
                {
                    alignment = TextAnchor.MiddleLeft,
                    richText = true,
                    fontSize = baseFontSize - 1
                };
                _titleStyle.normal.textColor = Color.white;
            }
        }

        /// <summary>
        /// Рисование заголовочной области консоли
        /// </summary>
        private static void DrawHeaderArea()
        {
            const float widthButton = 90f;

            GUILayout.BeginHorizontal();
            {
                // Кнопка разворачивания / сворачивания панели логов
                if (GUILayout.Button(_isOpened ? "Hide" : "Show", GUILayout.Width(65f), GUILayout.Height(_heightCaption)))
                {
                    IsOpened = !_isOpened;
                }

                // Кнопка очистки всех сообщений
                DrawButtonClear(70f, _heightCaption);

                if (_modeCommand != TConsoleInputMode.None)
                {
                    var titleMaxWidth = Screen.width > 1600 ? Screen.width * 0.42f : Screen.width * 0.25f;
                    GUILayout.Box(_titleConsole, _titleStyle, GUILayout.Height(_heightCaption), GUILayout.MaxWidth(titleMaxWidth));

#if UNITY_EDITOR || UNITY_STANDALONE
                    DrawInputCommand(widthButton * 2.5f, _heightCaption);
#else
                    DrawInputCommand(widthButton * 3.2f, _heightCaption);
#endif
                    DrawButtonSend(75f, _heightCaption);
                }
                else
                {
                    if (GUILayout.Button(_titleConsole, _titleStyle, GUILayout.Height(_heightCaption), GUILayout.ExpandWidth(true)))
                    {
                        IsOpened = !_isOpened;
                    }
                }

                // Кнопка переключения режима ввода
                DrawButtonMode(_widthButtonMode, _heightCaption);

                // Кнопка сворачивания в угол экрана
                DrawButtonCollapsed(45f, _heightCaption);
            }
            GUILayout.EndHorizontal();
        }

        /// <summary>
        /// Рисование панели быстрых фильтров по типам сообщений
        /// </summary>
        private static void DrawFilterBar()
        {
            GUILayout.BeginHorizontal();
            {
                GUILayout.Space(4f);
                _showInfo = GUILayout.Toggle(_showInfo, "Info / Ok", GUILayout.Width(95f));
                _showWarning = GUILayout.Toggle(_showWarning, "Warnings", GUILayout.Width(95f));
                _showError = GUILayout.Toggle(_showError, "Errors", GUILayout.Width(85f));
                _showTrace = GUILayout.Toggle(_showTrace, "Trace", GUILayout.Width(75f));
                _autoScroll = GUILayout.Toggle(_autoScroll, "AutoScroll", GUILayout.Width(100f));
                GUILayout.FlexibleSpace();
            }
            GUILayout.EndHorizontal();
        }

        /// <summary>
        /// Потокобезопасное заполнение буфера сообщений с учетом активных фильтров
        /// </summary>
        private static void FillFilteredRenderBuffer()
        {
            _renderBuffer.Clear();

            lock (XLogger.SyncRoot)
            {
                var messages = XLogger.Messages;
                var count = messages.Count;
                for (var i = 0; i < count; i++)
                {
                    var msg = messages[i];
                    if (msg != null && IsMessageVisible(msg.Type))
                    {
                        _renderBuffer.Add(msg);
                    }
                }
            }
        }

        /// <summary>
        /// Проверка видимости типа сообщения по текущим фильтрам
        /// </summary>
        /// <param name="type">Тип сообщения</param>
        /// <returns>Статус видимости сообщения</returns>
        private static bool IsMessageVisible(TLogType type)
        {
            switch (type)
            {
                case TLogType.Info:
                case TLogType.Succeed:
                    return _showInfo;
                case TLogType.Warning:
                    return _showWarning;
                case TLogType.Error:
                case TLogType.Exception:
                case TLogType.Failed:
                    return _showError;
                default:
                    return true;
            }
        }

        /// <summary>
        /// Получение цвета отображения для типа сообщения
        /// </summary>
        /// <param name="type">Тип сообщения</param>
        /// <returns>Цвет отображения для типа сообщения</returns>
        private static Color GetLogColor(TLogType type)
        {
            switch (type)
            {
                case TLogType.Info:
                    return XUnityColor.LawnGreen;
                case TLogType.Succeed:
                    return Color.cyan;
                case TLogType.Warning:
                    return Color.yellow;
                case TLogType.Error:
                case TLogType.Failed:
                    return Color.red;
                case TLogType.Exception:
                    return new Color(1f, 0.45f, 0.45f, 1f);
                default:
                    return Color.white;
            }
        }

        /// <summary>
        /// Рисование области сообщений в компактном режиме (без трассировки)
        /// </summary>
        private static void DrawMessageAreaNone()
        {
            FillFilteredRenderBuffer();

            var wNumber = Mathf.Ceil(Screen.width * 0.05f);
            var wText = Mathf.Ceil(Screen.width * 0.93f);

            // Заголовок колонок
            GUILayout.Space(2f);
            GUILayout.BeginHorizontal();
            {
                GUILayout.Space(4f);
                GUILayout.Label("N", _columnHeaderStyle, GUILayout.Height(26f), GUILayout.Width(wNumber));
                GUILayout.Label("Text", _columnHeaderStyle, GUILayout.Height(26f), GUILayout.Width(wText));
            }
            GUILayout.EndHorizontal();

            if (_autoScroll && Event.current.type == EventType.Repaint)
            {
                _scroll.y = float.MaxValue;
            }

            var prevColor = GUI.color;
            _scroll = GUILayout.BeginScrollView(_scroll);
            {
                for (var i = 0; i < _renderBuffer.Count; i++)
                {
                    var msg = _renderBuffer[i];
                    GUILayout.Space(2f);
                    GUILayout.BeginHorizontal();
                    {
                        GUILayout.Space(4f);

                        GUI.color = Color.white;
                        GUILayout.Label(i.ToString(), _itemStyle, GUILayout.Width(wNumber));

                        GUI.color = GetLogColor(msg.Type);
                        GUILayout.Label(msg.Text, _itemStyle, GUILayout.Width(wText));
                    }
                    GUILayout.EndHorizontal();
                }
            }
            GUILayout.EndScrollView();
            GUI.color = prevColor;
        }

        /// <summary>
        /// Рисование области сообщений в режиме полной отладки (с трассировкой стека)
        /// </summary>
        private static void DrawMessageAreaTrace()
        {
            FillFilteredRenderBuffer();

            var wNumber = Mathf.Ceil(Screen.width * 0.05f);
            var wText = Mathf.Ceil(Screen.width * 0.34f);
            var wMember = Mathf.Ceil(Screen.width * 0.33f);
            var wFile = Mathf.Ceil(Screen.width * 0.26f);

            // Заголовок колонок
            GUILayout.Space(2f);
            GUILayout.BeginHorizontal();
            {
                GUILayout.Space(4f);
                GUILayout.Label("N", _columnHeaderStyle, GUILayout.Height(26f), GUILayout.Width(wNumber));
                GUILayout.Label("Text", _columnHeaderStyle, GUILayout.Height(26f), GUILayout.Width(wText));
                GUILayout.Label("MemberName", _columnHeaderStyle, GUILayout.Height(26f), GUILayout.Width(wMember));
                GUILayout.Label("FilePath", _columnHeaderStyle, GUILayout.Height(26f), GUILayout.Width(wFile));
            }
            GUILayout.EndHorizontal();

            if (_autoScroll && Event.current.type == EventType.Repaint)
            {
                _scroll.y = float.MaxValue;
            }

            var prevColor = GUI.color;
            _scroll = GUILayout.BeginScrollView(_scroll);
            {
                for (var i = 0; i < _renderBuffer.Count; i++)
                {
                    var msg = _renderBuffer[i];
                    GUILayout.Space(2f);
                    GUILayout.BeginHorizontal();
                    {
                        GUILayout.Space(4f);

                        GUI.color = Color.white;
                        GUILayout.Label(i.ToString(), _itemStyle, GUILayout.Width(wNumber));

                        GUI.color = GetLogColor(msg.Type);
                        GUILayout.Label(msg.Text, _itemStyle, GUILayout.Width(wText));

                        GUI.color = Color.white;
                        GUILayout.Label(msg.MemberName, _itemStyle, GUILayout.Width(wMember));
                        GUILayout.Label(msg.FilePath, _itemStyle, GUILayout.Width(wFile));
                    }
                    GUILayout.EndHorizontal();
                }
            }
            GUILayout.EndScrollView();
            GUI.color = prevColor;
        }

        /// <summary>
        /// Рисование поля ввода команды или сообщения
        /// </summary>
        /// <param name="width">Ширина поля ввода</param>
        /// <param name="height">Высота поля ввода</param>
        private static void DrawInputCommand(float width, float height)
        {
            if (_modeCommand == TConsoleInputMode.Command)
            {
                GUILayout.Label("Cmd:", GUILayout.Height(height), GUILayout.ExpandWidth(false));
            }
            else if (_modeCommand == TConsoleInputMode.Message)
            {
                GUILayout.Label("Msg:", GUILayout.Height(height), GUILayout.ExpandWidth(false));
            }

            var e = Event.current;
            var isSubmitKey = e.type == EventType.KeyDown &&
                              (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter || e.character == XCharHelper.NewLine);

            if (isSubmitKey && GUI.GetNameOfFocusedControl() == INPUT_CONTROL_NAME)
            {
                e.Use();
                ExecuteInput();
                _inputString = string.Empty;
                return;
            }

            GUI.SetNextControlName(INPUT_CONTROL_NAME);
            _inputString = GUILayout.TextField(_inputString, GUILayout.Width(width), GUILayout.Height(height));

            if (_focusInputNextFrame)
            {
                GUI.FocusControl(INPUT_CONTROL_NAME);
                _focusInputNextFrame = false;
            }
        }

        /// <summary>
        /// Рисование кнопки сворачивания/разворачивания в угол экрана
        /// </summary>
        private static void DrawButtonCollapsed(float width, float height)
        {
            if (GUILayout.Button(_isCollapsed ? XStringHelper.TriangleLeft : XStringHelper.TriangleDown,
                GUILayout.Width(width), GUILayout.Height(height)))
            {
                _isCollapsed = !_isCollapsed;
            }
        }

        /// <summary>
        /// Рисование кнопки переключения режима ввода
        /// </summary>
        /// <param name="width">Ширина кнопки</param>
        /// <param name="height">Высота кнопки</param>
        private static void DrawButtonMode(float width, float height)
        {
            string label;
            switch (_modeCommand)
            {
                case TConsoleInputMode.Command:
                    label = "Mode [Command]";
                    break;
                case TConsoleInputMode.Message:
                    label = "Mode [Message]";
                    break;
                default:
                    label = "Mode [None]";
                    break;
            }

            var buttonWidth = Screen.width > 1200 ? Mathf.Max(150f, width) : width;
            if (GUILayout.Button(label, GUILayout.Width(buttonWidth), GUILayout.Height(height)))
            {
                var next = (int)_modeCommand + 1;
                if (next > (int)TConsoleInputMode.Message)
                {
                    next = (int)TConsoleInputMode.None;
                }

                InputMode = (TConsoleInputMode)next;
            }
        }

        /// <summary>
        /// Рисование кнопки для отправки команды или сообщения
        /// </summary>
        /// <param name="width">Ширина кнопки</param>
        /// <param name="height">Высота кнопки</param>
        private static void DrawButtonSend(float width, float height)
        {
            if (GUILayout.Button("Send", GUILayout.Width(width), GUILayout.Height(height)))
            {
                ExecuteInput();
                _inputString = string.Empty;
            }
        }

        /// <summary>
        /// Рисование кнопки для очистки всех сообщений
        /// </summary>
        /// <param name="width">Ширина кнопки</param>
        /// <param name="height">Высота кнопки</param>
        private static void DrawButtonClear(float width, float height)
        {
            if (GUILayout.Button("Clear", GUILayout.Width(width), GUILayout.Height(height)))
            {
                ClearMessages();
            }
        }

        /// <summary>
        /// Обновление заголовка консоли только при изменении количества или последнего сообщения
        /// </summary>
        /// <param name="force">Принудительное обновление заголовка</param>
        private static void UpdateTitleIfNeeded(bool force)
        {
            int count;
            LogMessage lastMsg = null;

            lock (XLogger.SyncRoot)
            {
                var messages = XLogger.Messages;
                count = messages.Count;
                if (count > 0)
                {
                    lastMsg = messages[count - 1];
                }
            }

            if (!force && count == _lastObservedCount && ReferenceEquals(lastMsg, _lastObservedMessage))
            {
                return;
            }

            _lastObservedCount = count;
            _lastObservedMessage = lastMsg;

            _titleBuilder.Clear();
            _titleBuilder.Append("Console [messages: <color=yellow>");
            _titleBuilder.Append(count);
            _titleBuilder.Append("</color>]");

            if (lastMsg != null && !string.IsNullOrEmpty(lastMsg.Text))
            {
                _titleBuilder.Append("  [last: <color=yellow>");
                if (lastMsg.Text.Length > 100)
                {
                    _titleBuilder.Append(lastMsg.Text, 0, 100).Append("...");
                }
                else
                {
                    _titleBuilder.Append(lastMsg.Text);
                }
                _titleBuilder.Append("</color>]");
            }

            _titleConsole = _titleBuilder.ToString();
        }
        #endregion

        #region Command methods
        /// <summary>
        /// Проверка существования команды с указанным именем
        /// </summary>
        /// <param name="name">Имя команды</param>
        /// <returns>Статус существования команды</returns>
        public static bool ExistsCommand(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            return Commands.ContainsKey(name);
        }

        /// <summary>
        /// Добавление или обновление команды с указанным именем
        /// </summary>
        /// <param name="name">Имя команды</param>
        /// <param name="onCommand">Обработчик команды</param>
        /// <returns>Статус успешности добавления</returns>
        public static bool AddCommand(string name, Action<string> onCommand)
        {
            if (string.IsNullOrEmpty(name) || onCommand == null)
            {
                return false;
            }

            if (!Commands.ContainsKey(name))
            {
                Commands.Add(name, onCommand);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Удаление команды с указанным именем
        /// </summary>
        /// <param name="name">Имя команды</param>
        /// <returns>Статус успешности удаления</returns>
        public static bool RemoveCommand(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            return Commands.Remove(name);
        }
        #endregion
    }
    /**@}*/
}
#endif
