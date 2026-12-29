#if UNITY_2017_1_OR_NEWER
using System;
using System.Text;

using UnityEngine;

namespace Lotus.Core
{
    /** \addtogroup CoreUnity
    *@{*/
    /// <summary>
    /// Основной системный диспетчер
    /// </summary>
    /// <remarks>
    /// Основной системный диспетчер обеспечивает централизованное управление (инициализацию и обновления) и
    /// механизм исполнения остальных подсистем.
    /// Он является связующим звеном между центральными диспетчерами различных подсистем и платформой Unity
    /// </remarks>
    [Serializable]
    [AddComponentMenu("Lotus/Core/System Dispatcher")]
    [LotusExecutionOrder(5)]
    public class LotusSystemDispatcher : LotusSystemSingleton<LotusSystemDispatcher>, ISerializationCallbackReceiver,
        ILotusMessageHandler
    {
        #region Constants
        /// <summary>
        /// Имя сообщения для показа/скрытия FPS
        /// </summary>
        public const string MESSAGE_FPS = "FPS";

        /// <summary>
        /// Имя сообщения для показа/скрытия дополнительной информации
        /// </summary>
        public const string MESSAGE_INFO = "Info";

        /// <summary>
        /// Код успешной обработки сообщения
        /// </summary>
        public const int MESSAGE_HANDLED_CODE = XMessageHandlerResultCode.PROCESSED;

        /// <summary>
        /// Код необработанного сообщения
        /// </summary>
        public const int MESSAGE_UNHANDLED_CODE = XMessageHandlerResultCode.NOT_PROCESSED;
        #endregion

        #region Fields
        // Основные параметры
        [SerializeField]
        internal string _groupMessage = "System";

        // Параметры разработки IMGUI
        [SerializeField]
        internal bool _useIMGUI;
        [SerializeField]
        internal GUISkin _currentSkin;

        // Управление консолью
        [SerializeField]
        internal bool _consoleVisible;
        [SerializeField]
        internal float _consoleHeight = 300f;

        // Данные по FPS
        [SerializeField]
        internal bool _isFpsShow = true;
        [SerializeField]
        internal Rect _fpsPosition = new Rect(5f, 5f, 120f, 28f);
        [SerializeField]
        internal float _fpsUpdateInterval = 0.5f;
        [NonSerialized]
        internal GUIStyle _fpsGUIStyle;
        [NonSerialized]
        internal float _fpsCurrent;
        [NonSerialized]
        internal float _fpsMin = float.MaxValue;
        [NonSerialized]
        internal float _fpsAccum;
        [NonSerialized]
        internal int _fpsFrames;
        [NonSerialized]
        internal float _fpsTimeLeft;
        [NonSerialized]
        internal string _fpsText = string.Empty;
        [NonSerialized]
        internal Action _onUpdateFps;

        // Дополнительная информация
        [SerializeField]
        internal bool _isInfoShow;
        [SerializeField]
        internal Rect _infoPosition = new Rect(5f, 5f, 400f, 80f);
        [NonSerialized]
        internal string _infoText = string.Empty;
        [NonSerialized]
        internal int _cachedScreenWidth = -1;
        [NonSerialized]
        internal int _cachedScreenHeight = -1;
        [NonSerialized]
        internal float _cachedScaledX = -1f;
        [NonSerialized]
        internal float _cachedScaledY = -1f;
        [NonSerialized]
        internal StringBuilder _infoBuilder;

        // Внутренний флаг инициализации подсистем
        [NonSerialized]
        internal bool _isSubsystemsInitialized;

        // Данные в режиме редактора
#if UNITY_EDITOR
        [SerializeField]
        internal int _selectedTab;
#endif
        #endregion

        #region Properties
        //
        // ПАРАМЕТРЫ РАЗРАБОТКИ IMGUI
        //
        /// <summary>
        /// Использовать графику технологии IMGUI
        /// </summary>
        public bool UseIMGUI
        {
            get { return _useIMGUI; }
            set
            {
                _useIMGUI = value;
                UpdateGUILayoutState();
            }
        }

        /// <summary>
        /// Текущий визуальный скин для рисования
        /// </summary>
        public GUISkin CurrentSkin
        {
            get { return _currentSkin; }
            set
            {
                _currentSkin = value;
                if (_currentSkin != null && XGUISkin.IsDefaultSkinNull)
                {
                    XGUISkin.DefaultSkin = _currentSkin;
                }
            }
        }

        //
        // КОНСОЛЬ
        //
        /// <summary>
        /// Отображение консоли
        /// </summary>
        public bool ConsoleVisible
        {
            get { return _consoleVisible; }
            set
            {
                _consoleVisible = value;
                UpdateGUILayoutState();
            }
        }

        /// <summary>
        /// Высота консоли
        /// </summary>
        public float ConsoleHeight
        {
            get { return _consoleHeight; }
            set { _consoleHeight = value; }
        }

        //
        // ДАННЫЕ ПО FPS
        //
        /// <summary>
        /// Текущее количество кадров в секунду
        /// </summary>
        public float FPS
        {
            get { return _fpsCurrent; }
        }

        /// <summary>
        /// Минимальное зафиксированное количество кадров в секунду
        /// </summary>
        public float FPSMin
        {
            get { return _fpsMin < float.MaxValue ? _fpsMin : 0f; }
        }

        /// <summary>
        /// Отображение количества кадров в секунду
        /// </summary>
        public bool IsFpsShow
        {
            get { return _isFpsShow; }
            set
            {
                _isFpsShow = value;
                if (_isFpsShow && _fpsGUIStyle == null)
                {
                    InitFPS();
                }

                UpdateGUILayoutState();
            }
        }

        /// <summary>
        /// Интервал обновления счетчика FPS в секундах
        /// </summary>
        public float FpsUpdateInterval
        {
            get { return _fpsUpdateInterval; }
            set { _fpsUpdateInterval = Mathf.Max(0.05f, value); }
        }

        /// <summary>
        /// Позиция для вывода количества кадров в секунду
        /// </summary>
        public Rect FpsPosition
        {
            get { return _fpsPosition; }
            set { _fpsPosition = value; }
        }

        /// <summary>
        /// Обработчик события обновления вывода количества кадров в секунду
        /// </summary>
        public Action OnUpdateFps
        {
            get { return _onUpdateFps; }
            set { _onUpdateFps = value; }
        }

        //
        // ДОПОЛНИТЕЛЬНАЯ ИНФОРМАЦИЯ
        //
        /// <summary>
        /// Отображение дополнительной информации (размер экрана и масштаб)
        /// </summary>
        public bool IsInfoShow
        {
            get { return _isInfoShow; }
            set
            {
                _isInfoShow = value;
                if (_isInfoShow)
                {
                    if (_fpsGUIStyle == null)
                    {
                        InitFPS();
                    }

                    UpdateInfoText(true);
                }

                UpdateGUILayoutState();
            }
        }

        /// <summary>
        /// Позиция блока дополнительной информации
        /// </summary>
        public Rect InfoPosition
        {
            get { return _infoPosition; }
            set { _infoPosition = value; }
        }
        #endregion

        #region ILotusMessageHandler properties
        /// <summary>
        /// Группа, которой принадлежит данный обработчик событий
        /// </summary>
        public string MessageHandlerGroup
        {
            get { return _groupMessage; }
        }
        #endregion

        #region Unity events
        /// <summary>
        /// Инициализация скрипта при присоединении его к объекту (в режиме редактора)
        /// </summary>
        public void Reset()
        {
            //
            // БАЗОВОЕ ЯДРО
            //

            // Лог (для дальнейшего логирования)
            XConsoleDispatcher.OnResetEditor();

            // Подсистема ввода
            XInputDispatcher.OnResetEditor();

            // Инициализация центрального диспетчера игровых объектов
            XGameObjectDispatcher.OnResetEditor();

            // Инициализация центрального диспетчера компонентов
            XComponentDispatcher.OnResetEditor();

            // Инициализация центрального диспетчера ресурсов
            XResourcesDispatcher.OnResetEditor();
        }

        /// <summary>
        /// Псевдоконструктор скрипта
        /// </summary>
        protected override void Awake()
        {
            base.Awake();

            // Если базовый Awake признал текущий объект дубликатом и запланировал удаление, прерываем инициализацию
            if (!ReferenceEquals(_instance, this))
            {
                return;
            }

            // Отключаем дорогостоящий проход Layout в OnGUI, если IMGUI-элементы не используются
            UpdateGUILayoutState();

            // FPS
            _fpsTimeLeft = _fpsUpdateInterval;
            if (_isFpsShow || _isInfoShow)
            {
                InitFPS();
            }

            // Подсистема IMGUI
            if (_useIMGUI)
            {
                InitIMGUI();
            }

            // Инициализация подсистем ядра
            if (!_isSubsystemsInitialized)
            {
                //
                // БАЗОВОЕ ЯДРО
                //
                // Лог (для дальнейшего логирования)
                XConsoleDispatcher.OnInit();

                // Подсистема ввода
                XInputDispatcher.OnInit();

                // Инициализация центрального диспетчера игровых объектов
                XGameObjectDispatcher.OnInit();

                // Инициализация центрального диспетчера компонентов
                XComponentDispatcher.OnInit();

                // Инициализация центрального диспетчера ресурсов
                XResourcesDispatcher.OnInit();

                _isSubsystemsInitialized = true;
            }
        }

        /// <summary>
        /// Включение компонента
        /// </summary>
        public void OnEnable()
        {
            UpdateGUILayoutState();

            if (ReferenceEquals(_instance, this))
            {
                // Глобальная подписка нужна, чтобы имена сообщений из консоли не зависели от регистра.
                XMessageDispatcher.RegisterMessageHandler(this);
            }
        }

        /// <summary>
        /// Старт скрипта
        /// </summary>
        public void Start()
        {
            if (!ReferenceEquals(_instance, this))
            {
                return;
            }

            //
            // БАЗОВЫЙ МОДУЛЬ UNITY
            //
            XInputDispatcher.OnStart();

            var settings = LotusSystemSettingsService.Instance;
            var screenWidth = settings != null ? settings.ScreenWidth : (float)Screen.width;
            _infoPosition = new Rect(5f, 5f, 400f, 80f);
            _infoPosition.x = Mathf.Max(5f, screenWidth - _infoPosition.width - _infoPosition.x);

            if (_isInfoShow)
            {
                UpdateInfoText(true);
            }
        }

        /// <summary>
        /// Обновление скрипта каждый кадр
        /// </summary>
        public void Update()
        {
            if (_isInfoShow)
            {
                UpdateInfoText(false);
            }

            // Обновляем FPS
            if (_isFpsShow || _onUpdateFps != null)
            {
                UpdateFPS();
            }

            // Обработка событий ввода
            XInputDispatcher.OnUpdate();

            // Обработка очереди сообщений.
            if (ReferenceEquals(_instance, this))
            {
                XMessageDispatcher.OnUpdate();
            }
        }

        /// <summary>
        /// Обновление скрипта каждый кадр после Update
        /// </summary>
        public void LateUpdate()
        {
            XInputDispatcher.OnLateUpdate();
        }

        /// <summary>
        /// Рисование UnityGUI
        /// </summary>
        public void OnGUI()
        {
            if (!_useIMGUI && !_consoleVisible && !_isFpsShow && !_isInfoShow)
            {
                return;
            }

            if (_useIMGUI)
            {
                UpdateIMGUI();
            }

            if (_consoleVisible)
            {
                XConsoleDispatcher.OnGUI(_consoleHeight);
            }

            if (_isFpsShow && _fpsGUIStyle != null)
            {
                var prevBg = GUI.backgroundColor;
                var prevContent = GUI.contentColor;

                GUI.backgroundColor = Color.black;
                GUI.contentColor = Color.yellow;
                GUI.Box(_fpsPosition, _fpsText, _fpsGUIStyle);

                GUI.backgroundColor = prevBg;
                GUI.contentColor = prevContent;
            }

            if (_isInfoShow && _fpsGUIStyle != null)
            {
                var prevBg = GUI.backgroundColor;
                var prevContent = GUI.contentColor;

                GUI.backgroundColor = Color.black;
                GUI.contentColor = Color.yellow;
                GUI.Box(_infoPosition, _infoText, _fpsGUIStyle);

                GUI.backgroundColor = prevBg;
                GUI.contentColor = prevContent;
            }
        }

        /// <summary>
        /// Отключение компонента
        /// </summary>
        public void OnDisable()
        {
            XMessageDispatcher.UnRegisterMessageHandler(this);
        }

        /// <summary>
        /// Игровой объект уничтожился
        /// </summary>
        protected override void OnDestroy()
        {
            base.OnDestroy();
        }

        /// <summary>
        /// Завершение работы приложения
        /// </summary>
        protected override void OnApplicationQuit()
        {
            base.OnApplicationQuit();
            XConsoleDispatcher.OnShutdown();
        }
        #endregion

        #region ISerializationCallbackReceiver methods
        /// <summary>
        /// Процесс перед сериализацией объекта
        /// </summary>
        public void OnBeforeSerialize()
        {
            if (_currentSkin != null && XGUISkin.IsDefaultSkinNull)
            {
                XGUISkin.DefaultSkin = _currentSkin;
            }
        }

        /// <summary>
        /// Процесс после сериализации объекта
        /// </summary>
        public void OnAfterDeserialize()
        {
            if (_currentSkin != null && XGUISkin.IsDefaultSkinNull)
            {
                XGUISkin.DefaultSkin = _currentSkin;
            }
        }
        #endregion

        #region ILotusMessageHandler methods
        /// <summary>
        /// Основной метод для обработки сообщения
        /// </summary>
        /// <param name="args">Аргументы сообщения</param>
        /// <returns>Код обработки сообщения</returns>
        public int OnMessageHandler(MessageArgs args)
        {
            if (args == null)
            {
                return MESSAGE_UNHANDLED_CODE;
            }

            // CMessageConsole хранит аргумент консоли в Data, поэтому оба вида сообщений обрабатываются одинаково.
            if (MESSAGE_FPS.EqualIgnoreCase(args.Name))
            {
                IsFpsShow = XBooleanConverter.ToBoolean(args.Data);
                return MESSAGE_HANDLED_CODE;
            }

            if (MESSAGE_INFO.EqualIgnoreCase(args.Name))
            {
                IsInfoShow = XBooleanConverter.ToBoolean(args.Data);
                return MESSAGE_HANDLED_CODE;
            }

            return MESSAGE_UNHANDLED_CODE;
        }
        #endregion

        #region FPS methods
        /// <summary>
        /// Инициализация стиля вывода FPS и системной информации
        /// </summary>
        private void InitFPS()
        {
            if (_fpsGUIStyle == null)
            {
                _fpsGUIStyle = new GUIStyle(GUIStyle.none);
                _fpsGUIStyle.fontSize = 18;
                _fpsGUIStyle.alignment = TextAnchor.MiddleCenter;
                _fpsGUIStyle.normal.background = XTexture2D.BlackAlpha75;
                _fpsGUIStyle.normal.textColor = Color.white;
            }
        }

        /// <summary>
        /// Сброс минимального зафиксированного FPS
        /// </summary>
        public void ResetFPSMin()
        {
            _fpsMin = float.MaxValue;
        }

        /// <summary>
        /// Обновление данных о текущем FPS
        /// </summary>
        private void UpdateFPS()
        {
            var unscaledDeltaTime = Time.unscaledDeltaTime;
            if (unscaledDeltaTime <= 0f)
            {
                return;
            }

            _fpsTimeLeft -= unscaledDeltaTime;
            _fpsAccum += 1.0f / unscaledDeltaTime;
            ++_fpsFrames;

            if (_fpsTimeLeft <= 0.0f)
            {
                _fpsCurrent = _fpsAccum / _fpsFrames;
                _fpsTimeLeft = _fpsUpdateInterval;
                _fpsAccum = 0.0f;
                _fpsFrames = 0;

                if (_fpsMin > _fpsCurrent)
                {
                    _fpsMin = _fpsCurrent;
                }

                if (_isFpsShow)
                {
                    _fpsText = string.Concat("FPS = ", _fpsCurrent.ToString("F2"));
                }

                _onUpdateFps?.Invoke();
            }
        }
        #endregion

        #region IMGUI methods
        /// <summary>
        /// Инициализация подсистемы IMGUI
        /// </summary>
        private void InitIMGUI()
        {
        }

        /// <summary>
        /// Обновление подсистемы IMGUI
        /// </summary>
        private void UpdateIMGUI()
        {
            if (_currentSkin != null)
            {
                GUI.skin = _currentSkin;
            }
        }

        /// <summary>
        /// Оптимизация OnGUI: отключает проход GUILayout, если IMGUI и консоль не активны
        /// </summary>
        private void UpdateGUILayoutState()
        {
            useGUILayout = _useIMGUI || _consoleVisible;
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Обновление текста дополнительной информации об экране без лишних аллокаций в Update
        /// </summary>
        /// <param name="force">Принудительное обновление текста</param>
        private void UpdateInfoText(bool force)
        {
            var settings = LotusSystemSettingsService.Instance;
            var width = Screen.width;
            var height = Screen.height;
            var scaledScreenX = settings != null ? settings.ScaledScreenX : 1.0f;
            var scaledScreenY = settings != null ? settings.ScaledScreenY : 1.0f;

            if (!force &&
                width == _cachedScreenWidth &&
                height == _cachedScreenHeight &&
                Mathf.Approximately(scaledScreenX, _cachedScaledX) &&
                Mathf.Approximately(scaledScreenY, _cachedScaledY))
            {
                return;
            }

            _cachedScreenWidth = width;
            _cachedScreenHeight = height;
            _cachedScaledX = scaledScreenX;
            _cachedScaledY = scaledScreenY;

            if (_infoBuilder == null)
            {
                _infoBuilder = new StringBuilder(96);
            }
            else
            {
                _infoBuilder.Clear();
            }

            _infoBuilder.Append("Screen Width = ");
            _infoBuilder.Append(width);
            _infoBuilder.Append("; Screen Height = ");
            _infoBuilder.Append(height);
            _infoBuilder.Append("\nScaledScreenX = ");
            _infoBuilder.Append(scaledScreenX.ToString("F2"));
            _infoBuilder.Append("; ScaledScreenY = ");
            _infoBuilder.Append(scaledScreenY.ToString("F2"));

            _infoText = _infoBuilder.ToString();
        }
        #endregion
    }
    /**@}*/
}
#endif
