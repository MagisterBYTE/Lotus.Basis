#if UNITY_2017_1_OR_NEWER
using System;
using System.Collections.Generic;
using System.Text;

using Unity.Scripting.LifecycleManagement;
using UnityEngine;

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

        private const string MODE_LABEL_NONE = "Mode [None]";
        private const string MODE_LABEL_COMMAND = "Mode [Command]";
        private const string MODE_LABEL_MESSAGE = "Mode [Message]";

        private const string TITLE_DEFAULT = "Console [messages: <color=yellow>0</color>]";
        private const string TITLE_LAST_PREFIX = "  [last: <color=yellow>";
        private const string TITLE_LAST_SUFFIX = "</color>]";
        private const string TITLE_ELLIPSIS = "...";
        private const int TITLE_LAST_MAX_LENGTH = 300;

#if UNITY_EDITOR || UNITY_STANDALONE
        private const int FONT_SIZE = 14;
        private const float TOGGLE_SIZE = 16f;
        private const float FILTER_BAR_HEIGHT = 26f;
        private const float INPUT_WIDTH = 260f;
#else
        private const int FONT_SIZE = 18;
        private const float TOGGLE_SIZE = 22f;
        private const float FILTER_BAR_HEIGHT = 34f;
        private const float INPUT_WIDTH = 320f;
#endif
        private const float TOGGLE_LABEL_GAP = 7f;
        private const float FILTER_SPACING = 16f;
        private const float CONTENT_PADDING = 6f;
        private const float COLUMN_HEADER_HEIGHT = 26f;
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
        internal static bool _shortPath = true;
        [NoAutoStaticsCleanup]
        internal static bool _autoScroll = true;

#if UNITY_EDITOR || UNITY_STANDALONE
        [NoAutoStaticsCleanup]
        internal static float _heightCaption = 30f;
#else
        [NoAutoStaticsCleanup]
        internal static float _heightCaption = 40f;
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
        [NoAutoStaticsCleanup]
        internal static GUISkin _styleSkin;
        [NoAutoStaticsCleanup]
        internal static GUIStyle _buttonStyle;
        [NoAutoStaticsCleanup]
        internal static GUIStyle _inputStyle;
        [NoAutoStaticsCleanup]
        internal static GUIStyle _captionLabelStyle;
        [NoAutoStaticsCleanup]
        internal static GUIStyle _toggleBoxStyle;
        [NoAutoStaticsCleanup]
        internal static GUIStyle _filterLabelStyle;
        [NoAutoStaticsCleanup]
        internal static GUIStyle _columnBarStyle;

        // Ширины элементов шапки, рассчитанные по тексту.
        [NoAutoStaticsCleanup]
        internal static float _widthButtonToggle;
        [NoAutoStaticsCleanup]
        internal static float _widthButtonClear;
        [NoAutoStaticsCleanup]
        internal static float _widthButtonSend;
        [NoAutoStaticsCleanup]
        internal static float _widthButtonMode;
        [NoAutoStaticsCleanup]
        internal static float _widthInputLabel;

        // Кэширование заголовка и списка отрисовки для исключения лишних аллокаций
        [NoAutoStaticsCleanup]
        internal static string _titleConsole = TITLE_DEFAULT;
        [NoAutoStaticsCleanup]
        internal static string _titlePrefix = TITLE_DEFAULT;
        [NoAutoStaticsCleanup]
        internal static string _titleLastText = string.Empty;
        [NoAutoStaticsCleanup]
        internal static float _titleWidth = -1f;
        [NoAutoStaticsCleanup]
        internal static readonly GUIContent _measureContent = new GUIContent();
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
        /// Показывать в колонке FilePath только имя файла и папку, в которой он расположен
        /// </summary>
        public static bool ShortPath
        {
            get { return _shortPath; }
            set { _shortPath = value; }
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
            _shortPath = true;
            _autoScroll = true;

#if UNITY_EDITOR || UNITY_STANDALONE
            _heightCaption = 30f;
#else
            _heightCaption = 40f;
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
            _styleSkin = null;
            _buttonStyle = null;
            _inputStyle = null;
            _captionLabelStyle = null;
            _toggleBoxStyle = null;
            _filterLabelStyle = null;
            _columnBarStyle = null;

            _widthButtonToggle = 0f;
            _widthButtonClear = 0f;
            _widthButtonSend = 0f;
            _widthButtonMode = 0f;
            _widthInputLabel = 0f;

            _titleConsole = TITLE_DEFAULT;
            _titlePrefix = TITLE_DEFAULT;
            _titleLastText = string.Empty;
            _titleWidth = -1f;
            _measureContent.text = string.Empty;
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

                DrawButtonCollapsed(_viewRect);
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

            if (_modeCommand == TConsoleInputMode.Command)
            {
                var trimmed = _inputString.Trim();
                var spaceIndex = trimmed.IndexOf(' ');
                var name = spaceIndex < 0 ? trimmed : trimmed.Substring(0, spaceIndex);
                var arg = spaceIndex < 0 ? string.Empty : trimmed.Substring(spaceIndex + 1).Trim();

                ExecuteCommand(name, arg);
            }
            else if (_modeCommand == TConsoleInputMode.Message)
            {
                SendConsoleMessage(CMessageConsole.CreateFromInputString(_inputString));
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
        /// <param name="message">Одиночное сообщение консоли.</param>
        private static void SendConsoleMessage(CMessageConsole message)
        {
            message.Sender = typeof(XConsoleDispatcher);

            XMessageDispatcher.SendMessage(message);
            XLogger.Log(new LogMessage("Console", "Message sent: Name <" + message.Name + "> Arg <" + message.Argument + ">", TLogType.Info));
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
            var skin = GUI.skin;
            if (_buttonStyle != null && ReferenceEquals(_styleSkin, skin))
            {
                return;
            }

            _styleSkin = skin;

            _itemStyle = new GUIStyle(GUIStyle.none)
            {
                font = skin.font,
                fontSize = FONT_SIZE,
                alignment = TextAnchor.MiddleLeft,
                wordWrap = true,
                richText = true,
                clipping = TextClipping.Clip
            };
            _itemStyle.normal.textColor = Color.white;

            _panelStyle = new GUIStyle(GUIStyle.none);
            _panelStyle.normal.background = XTexture2D.BlackAlpha75;

            _columnBarStyle = new GUIStyle(GUIStyle.none);
            _columnBarStyle.normal.background = XTexture2D.BlackAlpha75;

            _columnHeaderStyle = new GUIStyle(GUIStyle.none)
            {
                font = skin.font,
                fontSize = FONT_SIZE,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft,
                clipping = TextClipping.Clip
            };
            _columnHeaderStyle.normal.textColor = Color.white;

            _buttonStyle = CreateCaptionStyle(skin.button, TextAnchor.MiddleCenter, 10);
            _inputStyle = CreateCaptionStyle(skin.textField, TextAnchor.MiddleLeft, 6);
            _inputStyle.richText = false;

            _captionLabelStyle = CreateCaptionStyle(skin.label, TextAnchor.MiddleCenter, 6);
            _captionLabelStyle.normal.textColor = Color.white;

            _titleStyle = CreateCaptionStyle(skin.box, TextAnchor.MiddleLeft, 6);
            _titleStyle.richText = true;
            _titleStyle.normal.textColor = Color.white;
            _titleStyle.hover.textColor = Color.white;
            _titleStyle.active.textColor = Color.white;

            _toggleBoxStyle = new GUIStyle(skin.toggle)
            {
                fixedWidth = 0f,
                fixedHeight = 0f,
                margin = new RectOffset(),
                padding = new RectOffset(),
                overflow = new RectOffset(),
                border = new RectOffset()
            };
            // У некоторых скинов нет отдельных текстур наведения, и без подстановки флажок пропадает.
            FillMissingStates(_toggleBoxStyle.normal, _toggleBoxStyle.hover, _toggleBoxStyle.active, _toggleBoxStyle.focused);
            FillMissingStates(_toggleBoxStyle.onNormal, _toggleBoxStyle.onHover, _toggleBoxStyle.onActive, _toggleBoxStyle.onFocused);

            _filterLabelStyle = new GUIStyle(GUIStyle.none)
            {
                font = skin.font,
                fontSize = FONT_SIZE,
                alignment = TextAnchor.MiddleLeft,
                clipping = TextClipping.Clip
            };
            _filterLabelStyle.normal.textColor = Color.white;

            _widthButtonToggle = Mathf.Max(MeasureWidth(_buttonStyle, "Hide"), MeasureWidth(_buttonStyle, "Show"));
            _widthButtonClear = MeasureWidth(_buttonStyle, "Clear");
            _widthButtonSend = MeasureWidth(_buttonStyle, "Send");
            _widthButtonMode = Mathf.Max(MeasureWidth(_buttonStyle, MODE_LABEL_NONE),
                Mathf.Max(MeasureWidth(_buttonStyle, MODE_LABEL_COMMAND), MeasureWidth(_buttonStyle, MODE_LABEL_MESSAGE)));
            _widthInputLabel = Mathf.Max(MeasureWidth(_captionLabelStyle, "Cmd:"), MeasureWidth(_captionLabelStyle, "Msg:"));

            _titleWidth = -1f;
        }

        /// <summary>
        /// Создание стиля элемента шапки консоли с единой высотой и размером шрифта.
        /// </summary>
        /// <param name="source">Исходный стиль скина.</param>
        /// <param name="alignment">Выравнивание текста.</param>
        /// <param name="horizontalPadding">Горизонтальный внутренний отступ.</param>
        /// <returns>Настроенная копия стиля.</returns>
        private static GUIStyle CreateCaptionStyle(GUIStyle source, TextAnchor alignment, int horizontalPadding)
        {
            return new GUIStyle(source)
            {
                fontSize = FONT_SIZE,
                alignment = alignment,
                wordWrap = false,
                clipping = TextClipping.Clip,
                fixedWidth = 0f,
                fixedHeight = 0f,
                contentOffset = Vector2.zero,
                margin = new RectOffset(),
                overflow = new RectOffset(),
                padding = new RectOffset(horizontalPadding, horizontalPadding, 0, 0)
            };
        }

        /// <summary>
        /// Подстановка основной текстуры в состояния стиля, у которых её нет.
        /// </summary>
        /// <param name="source">Основное состояние стиля.</param>
        /// <param name="hover">Состояние наведения.</param>
        /// <param name="active">Состояние нажатия.</param>
        /// <param name="focused">Состояние фокуса.</param>
        private static void FillMissingStates(GUIStyleState source, GUIStyleState hover, GUIStyleState active,
            GUIStyleState focused)
        {
            if (hover.background == null) hover.background = source.background;
            if (active.background == null) active.background = source.background;
            if (focused.background == null) focused.background = source.background;
        }

        /// <summary>
        /// Измерение ширины текста в указанном стиле.
        /// </summary>
        /// <param name="style">Стиль текста.</param>
        /// <param name="text">Текст.</param>
        /// <returns>Ширина текста вместе с внутренними отступами стиля.</returns>
        private static float MeasureWidth(GUIStyle style, string text)
        {
            _measureContent.text = text;
            return Mathf.Ceil(style.CalcSize(_measureContent).x);
        }

        /// <summary>
        /// Рисование заголовочной области консоли
        /// </summary>
        private static void DrawHeaderArea()
        {
            var header = GUILayoutUtility.GetRect(0f, _heightCaption, GUILayout.ExpandWidth(true));
            var y = header.y;
            var height = header.height;

            var left = header.x;
            if (GUI.Button(new Rect(left, y, _widthButtonToggle, height), _isOpened ? "Hide" : "Show", _buttonStyle))
            {
                IsOpened = !_isOpened;
            }
            left += _widthButtonToggle;

            DrawButtonClear(new Rect(left, y, _widthButtonClear, height));
            left += _widthButtonClear;

            var hasInput = _modeCommand != TConsoleInputMode.None;
            var widthCollapsed = Mathf.Max(height, MeasureWidth(_buttonStyle, XStringHelper.TriangleDown));
            var right = header.xMax - widthCollapsed;
            DrawButtonCollapsed(new Rect(right, y, widthCollapsed, height));

            right -= _widthButtonMode;
            DrawButtonMode(new Rect(right, y, _widthButtonMode, height));

            if (hasInput)
            {
                right -= _widthButtonSend;
                DrawButtonSend(new Rect(right, y, _widthButtonSend, height));

                // На узких экранах поле ввода уступает часть места заголовку.
                var available = Mathf.Max(0f, right - left - _widthInputLabel);
                var inputWidth = Mathf.Min(INPUT_WIDTH, Mathf.Max(available * 0.5f, Mathf.Min(available, 120f)));
                right -= inputWidth + _widthInputLabel;
                DrawInputCommand(new Rect(right, y, inputWidth + _widthInputLabel, height));
            }

            var titleRect = new Rect(left, y, Mathf.Max(0f, right - left), height);
            if (Event.current.type == EventType.Repaint)
            {
                UpdateTitleLayout(titleRect.width);
            }

            if (hasInput)
            {
                GUI.Box(titleRect, _titleConsole, _titleStyle);
            }
            else if (GUI.Button(titleRect, _titleConsole, _titleStyle))
            {
                IsOpened = !_isOpened;
            }
        }

        /// <summary>
        /// Рисование панели быстрых фильтров по типам сообщений
        /// </summary>
        private static void DrawFilterBar()
        {
            var bar = GUILayoutUtility.GetRect(0f, FILTER_BAR_HEIGHT, GUILayout.ExpandWidth(true));
            var x = bar.x + CONTENT_PADDING;

            _showInfo = DrawFilterToggle(ref x, bar, _showInfo, "Info / Ok");
            _showWarning = DrawFilterToggle(ref x, bar, _showWarning, "Warnings");
            _showError = DrawFilterToggle(ref x, bar, _showError, "Errors");
            _showTrace = DrawFilterToggle(ref x, bar, _showTrace, "Trace");
            _shortPath = DrawFilterToggle(ref x, bar, _shortPath, "ShortPath");
            _autoScroll = DrawFilterToggle(ref x, bar, _autoScroll, "AutoScroll");
        }

        /// <summary>
        /// Рисование флажка фильтра с подписью.
        /// </summary>
        /// <param name="x">Текущая позиция по горизонтали, сдвигается за нарисованный флажок.</param>
        /// <param name="bar">Область панели фильтров.</param>
        /// <param name="value">Текущее значение флажка.</param>
        /// <param name="label">Подпись флажка.</param>
        /// <returns>Новое значение флажка.</returns>
        private static bool DrawFilterToggle(ref float x, Rect bar, bool value, string label)
        {
            var labelWidth = MeasureWidth(_filterLabelStyle, label);
            var rect = new Rect(x, bar.y, TOGGLE_SIZE + TOGGLE_LABEL_GAP + labelWidth, bar.height);

            if (GUI.Button(rect, GUIContent.none, GUIStyle.none))
            {
                value = !value;
            }

            if (Event.current.type == EventType.Repaint)
            {
                var boxRect = new Rect(rect.x, rect.y + Mathf.Round((rect.height - TOGGLE_SIZE) * 0.5f),
                    TOGGLE_SIZE, TOGGLE_SIZE);
                _toggleBoxStyle.Draw(boxRect, GUIContent.none, rect.Contains(Event.current.mousePosition),
                    false, value, false);

                var labelRect = new Rect(boxRect.xMax + TOGGLE_LABEL_GAP, rect.y, labelWidth, rect.height);
                _filterLabelStyle.Draw(labelRect, _measureContent, false, false, false, false);
            }

            x = rect.xMax + FILTER_SPACING;
            return value;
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

            var contentWidth = GetContentWidth();
            var wNumber = Mathf.Floor(contentWidth * 0.05f);
            var wText = contentWidth - wNumber;

            var bar = DrawColumnHeaderBar();
            var x = bar.x + CONTENT_PADDING;
            DrawColumnHeader(ref x, bar, "N", wNumber);
            DrawColumnHeader(ref x, bar, "Text", wText);

            if (_autoScroll && Event.current.type == EventType.Repaint)
            {
                _scroll.y = float.MaxValue;
            }

            var prevColor = GUI.color;
            _scroll = GUILayout.BeginScrollView(_scroll, false, false, GUIStyle.none, GUI.skin.verticalScrollbar, GUIStyle.none);
            {
                for (var i = 0; i < _renderBuffer.Count; i++)
                {
                    var msg = _renderBuffer[i];
                    GUILayout.Space(2f);
                    GUILayout.BeginHorizontal();
                    {
                        GUILayout.Space(CONTENT_PADDING);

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

            var contentWidth = GetContentWidth();
            var wNumber = Mathf.Floor(contentWidth * 0.05f);
            var wText = Mathf.Floor(contentWidth * 0.35f);
            var wMember = Mathf.Floor(contentWidth * 0.33f);
            var wFile = contentWidth - wNumber - wText - wMember;

            var bar = DrawColumnHeaderBar();
            var x = bar.x + CONTENT_PADDING;
            DrawColumnHeader(ref x, bar, "N", wNumber);
            DrawColumnHeader(ref x, bar, "Text", wText);
            DrawColumnHeader(ref x, bar, "MemberName", wMember);
            DrawColumnHeader(ref x, bar, "FilePath", wFile);

            if (_autoScroll && Event.current.type == EventType.Repaint)
            {
                _scroll.y = float.MaxValue;
            }

            var prevColor = GUI.color;
            _scroll = GUILayout.BeginScrollView(_scroll, false, false, GUIStyle.none, GUI.skin.verticalScrollbar, GUIStyle.none);
            {
                for (var i = 0; i < _renderBuffer.Count; i++)
                {
                    var msg = _renderBuffer[i];
                    GUILayout.Space(2f);
                    GUILayout.BeginHorizontal();
                    {
                        GUILayout.Space(CONTENT_PADDING);

                        GUI.color = Color.white;
                        GUILayout.Label(i.ToString(), _itemStyle, GUILayout.Width(wNumber));

                        GUI.color = GetLogColor(msg.Type);
                        GUILayout.Label(msg.Text, _itemStyle, GUILayout.Width(wText));

                        GUI.color = Color.white;
                        GUILayout.Label(msg.MemberName, _itemStyle, GUILayout.Width(wMember));
                        GUILayout.Label(_shortPath ? XFilePath.FormatDisplayedFilePath(msg.FilePath) : (msg.FilePath ?? string.Empty), _itemStyle, GUILayout.Width(wFile));
                    }
                    GUILayout.EndHorizontal();
                }
            }
            GUILayout.EndScrollView();
            GUI.color = prevColor;
        }

        /// <summary>
        /// Получение ширины области колонок с запасом под полосу прокрутки.
        /// </summary>
        /// <returns>Ширина области колонок.</returns>
        private static float GetContentWidth()
        {
            var scrollbar = GUI.skin.verticalScrollbar;
            var scrollbarWidth = scrollbar.fixedWidth + scrollbar.margin.horizontal;
            return Mathf.Max(0f, _viewRect.width - CONTENT_PADDING * 2f - scrollbarWidth);
        }

        /// <summary>
        /// Рисование фона шапки колонок на всю ширину консоли.
        /// </summary>
        /// <returns>Область шапки колонок.</returns>
        private static Rect DrawColumnHeaderBar()
        {
            var bar = GUILayoutUtility.GetRect(0f, COLUMN_HEADER_HEIGHT, GUILayout.ExpandWidth(true));
            if (Event.current.type == EventType.Repaint)
            {
                _columnBarStyle.Draw(bar, GUIContent.none, false, false, false, false);
            }

            return bar;
        }

        /// <summary>
        /// Рисование подписи колонки.
        /// </summary>
        /// <param name="x">Текущая позиция по горизонтали, сдвигается на ширину колонки.</param>
        /// <param name="bar">Область шапки колонок.</param>
        /// <param name="title">Подпись колонки.</param>
        /// <param name="width">Ширина колонки.</param>
        private static void DrawColumnHeader(ref float x, Rect bar, string title, float width)
        {
            GUI.Label(new Rect(x, bar.y, width, bar.height), title, _columnHeaderStyle);
            x += width;
        }

        /// <summary>
        /// Рисование поля ввода команды или сообщения
        /// </summary>
        /// <param name="rect">Область подписи и поля ввода.</param>
        private static void DrawInputCommand(Rect rect)
        {
            var label = _modeCommand == TConsoleInputMode.Command ? "Cmd:" : "Msg:";
            GUI.Label(new Rect(rect.x, rect.y, _widthInputLabel, rect.height), label, _captionLabelStyle);

            var e = Event.current;
            var isSubmitKey = e.type == EventType.KeyDown &&
                              (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter || e.character == XCharHelper.NewLine);

            if (isSubmitKey && GUI.GetNameOfFocusedControl() == INPUT_CONTROL_NAME)
            {
                e.Use();
                ExecuteInput();
                _inputString = string.Empty;
            }

            var inputRect = new Rect(rect.x + _widthInputLabel, rect.y, rect.width - _widthInputLabel, rect.height);
            GUI.SetNextControlName(INPUT_CONTROL_NAME);
            _inputString = GUI.TextField(inputRect, _inputString, _inputStyle);

            if (_focusInputNextFrame)
            {
                GUI.FocusControl(INPUT_CONTROL_NAME);
                _focusInputNextFrame = false;
            }
        }

        /// <summary>
        /// Рисование кнопки сворачивания/разворачивания в угол экрана
        /// </summary>
        /// <param name="rect">Область кнопки.</param>
        private static void DrawButtonCollapsed(Rect rect)
        {
            if (GUI.Button(rect, _isCollapsed ? XStringHelper.TriangleLeft : XStringHelper.TriangleDown, _buttonStyle))
            {
                _isCollapsed = !_isCollapsed;
            }
        }

        /// <summary>
        /// Рисование кнопки переключения режима ввода
        /// </summary>
        /// <param name="rect">Область кнопки.</param>
        private static void DrawButtonMode(Rect rect)
        {
            string label;
            switch (_modeCommand)
            {
                case TConsoleInputMode.Command:
                    label = MODE_LABEL_COMMAND;
                    break;
                case TConsoleInputMode.Message:
                    label = MODE_LABEL_MESSAGE;
                    break;
                default:
                    label = MODE_LABEL_NONE;
                    break;
            }

            if (GUI.Button(rect, label, _buttonStyle))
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
        /// <param name="rect">Область кнопки.</param>
        private static void DrawButtonSend(Rect rect)
        {
            if (GUI.Button(rect, "Send", _buttonStyle))
            {
                ExecuteInput();
                _inputString = string.Empty;
            }
        }

        /// <summary>
        /// Рисование кнопки для очистки всех сообщений
        /// </summary>
        /// <param name="rect">Область кнопки.</param>
        private static void DrawButtonClear(Rect rect)
        {
            if (GUI.Button(rect, "Clear", _buttonStyle))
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
            _titlePrefix = _titleBuilder.ToString();

            _titleLastText = string.Empty;
            if (lastMsg != null && !string.IsNullOrEmpty(lastMsg.Text))
            {
                var length = Mathf.Min(lastMsg.Text.Length, TITLE_LAST_MAX_LENGTH);
                _titleBuilder.Clear();
                _titleBuilder.Append(lastMsg.Text, 0, length);
                _titleBuilder.Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');
                _titleLastText = _titleBuilder.ToString();
            }

            _titleConsole = BuildTitle(_titleLastText.Length);
            _titleWidth = -1f;
        }

        /// <summary>
        /// Подгонка заголовка консоли под доступную ширину.
        /// </summary>
        /// <param name="width">Доступная ширина заголовка.</param>
        private static void UpdateTitleLayout(float width)
        {
            if (Mathf.Approximately(width, _titleWidth))
            {
                return;
            }

            _titleWidth = width;

            var fullTitle = BuildTitle(_titleLastText.Length);
            if (_titleLastText.Length == 0 || MeasureWidth(_titleStyle, fullTitle) <= width)
            {
                _titleConsole = fullTitle;
                return;
            }

            var low = 0;
            var high = _titleLastText.Length - 1;
            while (low < high)
            {
                var middle = (low + high + 1) / 2;
                if (MeasureWidth(_titleStyle, BuildTitle(middle)) <= width)
                {
                    low = middle;
                }
                else
                {
                    high = middle - 1;
                }
            }

            _titleConsole = BuildTitle(low);
        }

        /// <summary>
        /// Сборка текста заголовка консоли.
        /// </summary>
        /// <param name="lastLength">Количество символов последнего сообщения.</param>
        /// <returns>Текст заголовка.</returns>
        private static string BuildTitle(int lastLength)
        {
            if (_titleLastText.Length == 0)
            {
                return _titlePrefix;
            }

            _titleBuilder.Clear();
            _titleBuilder.Append(_titlePrefix);
            _titleBuilder.Append(TITLE_LAST_PREFIX);
            _titleBuilder.Append(_titleLastText, 0, lastLength);

            var isTruncated = lastLength < _titleLastText.Length ||
                              (_lastObservedMessage != null && _lastObservedMessage.Text != null &&
                               _lastObservedMessage.Text.Length > TITLE_LAST_MAX_LENGTH);
            if (isTruncated)
            {
                _titleBuilder.Append(TITLE_ELLIPSIS);
            }

            _titleBuilder.Append(TITLE_LAST_SUFFIX);
            return _titleBuilder.ToString();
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
