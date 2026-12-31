using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Lotus.Core
{
    /** \addtogroup CoreUnityInput
    *@{*/
    /// <summary>
    /// Адаптер стандартного действия <see cref="InputAction"/> под интерфейс <see cref="ILotusVirtualButton"/>
    /// </summary>
    public sealed class LotusInputActionButtonAdapter : ILotusVirtualButton
    {
        private readonly string _name;
        private readonly InputAction _action;

        public string Name => _name;
        public bool IsButtonPressed => _action != null && _action.IsPressed();
        public bool IsButtonDown => _action != null && _action.WasPressedThisFrame();
        public bool IsButtonUp => _action != null && _action.WasReleasedThisFrame();

        public LotusInputActionButtonAdapter(string name, InputAction action)
        {
            _name = name ?? action?.name ?? string.Empty;
            _action = action;
        }
    }

    /// <summary>
    /// Адаптер стандартного действия <see cref="InputAction"/> под интерфейс <see cref="ILotusVirtualAxis"/>
    /// </summary>
    public sealed class LotusInputActionAxisAdapter : ILotusVirtualAxis
    {
        private readonly string _name;
        private readonly InputAction _action;

        public string Name => _name;

        public LotusInputActionAxisAdapter(string name, InputAction action)
        {
            _name = name ?? action?.name ?? string.Empty;
            _action = action;
        }

        public float GetAxis()
        {
            return _action != null ? _action.ReadValue<float>() : 0f;
        }
    }

    /// <summary>
    /// Адаптер стандартного действия <see cref="InputAction"/> под интерфейс <see cref="ILotusVirtualJoystick"/>
    /// </summary>
    public sealed class LotusInputActionJoystickAdapter : ILotusVirtualJoystick
    {
        private readonly string _name;
        private readonly InputAction _action;

        public string Name => _name;

        public LotusInputActionJoystickAdapter(string name, InputAction action)
        {
            _name = name ?? action?.name ?? string.Empty;
            _action = action;
        }

        public Vector2 GetAxis()
        {
            return _action != null ? _action.ReadValue<Vector2>() : Vector2.zero;
        }

        public float GetAxisHorizontal()
        {
            return GetAxis().x;
        }

        public float GetAxisVertical()
        {
            return GetAxis().y;
        }
    }

    /// <summary>
    /// Центральный диспетчер пользовательского ввода
    /// </summary>
    /// <remarks>
    /// <para>
    /// Реализация центрального диспетчера пользовательского ввода, который обобщает и абстрагирует ввод от источника данных,
    /// устройств и различных платформ и дополнительно представляет его в виде конкретных событий.
    /// </para>
    /// <para>
    /// Управляется центральным диспетчером <see cref="LotusSystemDispatcher"/>.
    /// Если центральный диспетчер не используется, то методы нужно вызывать вручную в соответствующих местах.
    /// </para>
    /// </remarks>
    public static class XInputDispatcher
    {
        #region Constants
        /// <summary>
        /// Масштаб дельты мыши по умолчанию, близкий к sensitivity оси Mouse X/Y
        /// </summary>
        public const float DefaultMouseAxisScale = 0.1f;

        /// <summary>
        /// Мёртвая зона стиков геймпада по умолчанию
        /// </summary>
        public const float DefaultDeadZone = 0.15f;
        #endregion

        #region Fields
        /// <summary>
        /// Положение основного указателя в экранных координатах (начало координат — верхний левый угол экрана)
        /// </summary>
        public static Vector2 PositionPointer;

        /// <summary>
        /// Положение второго указателя в экранных координатах (начало координат — верхний левый угол экрана)
        /// </summary>
        public static Vector2 PositionPointer2;

        /// <summary>
        /// Положение указателя в экранных координатах в момент нажатия левой кнопки мыши или первого касания
        /// </summary>
        public static Vector2 PositionPointerLeftDown;

        /// <summary>
        /// Положение указателя в экранных координатах в момент отпускания левой кнопки мыши или первого касания
        /// </summary>
        public static Vector2 PositionPointerLeftUp;

        /// <summary>
        /// Положение указателя в экранных координатах в момент нажатия правой кнопки мыши
        /// </summary>
        public static Vector2 PositionPointerRightDown;

        /// <summary>
        /// Положение указателя в экранных координатах в момент отпускания правой кнопки мыши
        /// </summary>
        public static Vector2 PositionPointerRightUp;

        /// <summary>
        /// Смещение основного указателя за текущий кадр
        /// </summary>
        public static Vector2 DeltaPointer;

        /// <summary>
        /// Смещение второго указателя за текущий кадр
        /// </summary>
        public static Vector2 DeltaPointer2;

        /// <summary>
        /// Виртуальный джойстик первой основной оси (если задан — имеет приоритет над клавиатурой/геймпадом)
        /// </summary>
        public static ILotusVirtualJoystick AxisFirstMainJoystick;

        /// <summary>
        /// Виртуальный джойстик второй основной оси (если задан — имеет приоритет над мышью/правым стиком)
        /// </summary>
        public static ILotusVirtualJoystick AxisSecondMainJoystick;

        // Имена стандартных осей
        private static readonly string AxisFirstMainHorizontal = XAxis.HORIZONTAL;
        private static readonly string AxisFirstMainVertical = XAxis.VERTICAL;
        private static readonly string AxisSecondMainHorizontal = XAxis.MOUSE_X;
        private static readonly string AxisSecondMainVertical = XAxis.MOUSE_Y;

        // Обработчики событий и буферы безопасного обхода
        private static List<ILotusPointerDown> _pointersDown;
        private static List<ILotusPointerPress> _pointersPress;
        private static List<ILotusPointerMove> _pointersMove;
        private static List<ILotusPointerUp> _pointersUp;
        private static List<ILotusPointerScroll> _pointersScroll;

        private static readonly List<ILotusPointerDown> _bufferDown = new List<ILotusPointerDown>(16);
        private static readonly List<ILotusPointerPress> _bufferPress = new List<ILotusPointerPress>(16);
        private static readonly List<ILotusPointerMove> _bufferMove = new List<ILotusPointerMove>(16);
        private static readonly List<ILotusPointerUp> _bufferUp = new List<ILotusPointerUp>(16);
        private static readonly List<ILotusPointerScroll> _bufferScroll = new List<ILotusPointerScroll>(16);

        // Виртуальные контролы
        private static Dictionary<string, ILotusVirtualButton> _buttons;
        private static Dictionary<string, ILotusVirtualAxis> _axes;
        private static Dictionary<string, ILotusVirtualJoystick> _joysticks;

        // Настройки и состояние
        private static bool _isInputEnabled = true;
        private static float _mouseSensitivity = DefaultMouseAxisScale;
        private static float _deadZone = DefaultDeadZone;
        private static TInputDeviceType _activeDevice = TInputDeviceType.None;
        private static bool _hasTouchThisFrame;
        #endregion

        #region Events
        /// <summary>
        /// Событие смены последнего активного устройства ввода
        /// </summary>
        public static event Action<TInputDeviceType> OnActiveDeviceChanged;
        #endregion

        #region Properties
        /// <summary>
        /// Глобальное разрешение обработки пользовательского ввода
        /// </summary>
        public static bool IsInputEnabled
        {
            get => _isInputEnabled;
            set
            {
                if (_isInputEnabled == value)
                {
                    return;
                }

                _isInputEnabled = value;
                if (!_isInputEnabled)
                {
                    DeltaPointer = Vector2.zero;
                    DeltaPointer2 = Vector2.zero;
                }
            }
        }

        /// <summary>
        /// Чувствительность осей мыши
        /// </summary>
        public static float MouseSensitivity
        {
            get => _mouseSensitivity;
            set => _mouseSensitivity = Mathf.Max(0f, value);
        }

        /// <summary>
        /// Мёртвая зона аналоговых стиков геймпада в диапазоне [0; 0.95]
        /// </summary>
        public static float DeadZone
        {
            get => _deadZone;
            set => _deadZone = Mathf.Clamp(value, 0f, 0.95f);
        }

        /// <summary>
        /// Последнее активное устройство ввода
        /// </summary>
        public static TInputDeviceType ActiveDevice => _activeDevice;

        /// <summary>
        /// Статус смещения основного указателя
        /// </summary>
        public static bool IsDeltaMove => DeltaPointer.sqrMagnitude > 0.1f;

        /// <summary>
        /// Смещение основного указателя по X
        /// </summary>
        public static float DeltaPointerX => DeltaPointer.x;

        /// <summary>
        /// Смещение основного указателя по Y
        /// </summary>
        public static float DeltaPointerY => DeltaPointer.y;

        /// <summary>
        /// Список обработчиков события <see cref="ILotusPointerDown.PointerDown(in TPointerEventData)"/>
        /// </summary>
        public static List<ILotusPointerDown> PointersDown => _pointersDown ??= new List<ILotusPointerDown>(16);

        /// <summary>
        /// Список обработчиков события <see cref="ILotusPointerPress.PointerPress(in TPointerEventData)"/>
        /// </summary>
        public static List<ILotusPointerPress> PointersPress => _pointersPress ??= new List<ILotusPointerPress>(16);

        /// <summary>
        /// Список обработчиков события <see cref="ILotusPointerMove.PointerMove(in TPointerEventData)"/>
        /// </summary>
        public static List<ILotusPointerMove> PointersMove => _pointersMove ??= new List<ILotusPointerMove>(16);

        /// <summary>
        /// Список обработчиков события <see cref="ILotusPointerUp.PointerUp(in TPointerEventData)"/>
        /// </summary>
        public static List<ILotusPointerUp> PointersUp => _pointersUp ??= new List<ILotusPointerUp>(16);

        /// <summary>
        /// Список обработчиков события <see cref="ILotusPointerScroll.PointerScroll(in TPointerEventData)"/>
        /// </summary>
        public static List<ILotusPointerScroll> PointersScroll => _pointersScroll ??= new List<ILotusPointerScroll>(16);

        /// <summary>
        /// Словарь виртуальных кнопок
        /// </summary>
        public static Dictionary<string, ILotusVirtualButton> Buttons => _buttons ??= new Dictionary<string, ILotusVirtualButton>(32);

        /// <summary>
        /// Словарь виртуальных осей
        /// </summary>
        public static Dictionary<string, ILotusVirtualAxis> Axes => _axes ??= new Dictionary<string, ILotusVirtualAxis>(32);

        /// <summary>
        /// Словарь виртуальных джойстиков
        /// </summary>
        public static Dictionary<string, ILotusVirtualJoystick> Joysticks => _joysticks ??= new Dictionary<string, ILotusVirtualJoystick>(8);
        #endregion

        #region Lifecycle
        /// <summary>
        /// Сброс статического состояния при перезагрузке домена / Fast Enter Play Mode в Unity 7.0
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            _pointersDown?.Clear();
            _pointersPress?.Clear();
            _pointersMove?.Clear();
            _pointersUp?.Clear();
            _pointersScroll?.Clear();

            _bufferDown.Clear();
            _bufferPress.Clear();
            _bufferMove.Clear();
            _bufferUp.Clear();
            _bufferScroll.Clear();

            _buttons?.Clear();
            _axes?.Clear();
            _joysticks?.Clear();

            AxisFirstMainJoystick = null;
            AxisSecondMainJoystick = null;

            PositionPointer = Vector2.zero;
            PositionPointer2 = Vector2.zero;
            PositionPointerLeftDown = Vector2.zero;
            PositionPointerLeftUp = Vector2.zero;
            PositionPointerRightDown = Vector2.zero;
            PositionPointerRightUp = Vector2.zero;
            DeltaPointer = Vector2.zero;
            DeltaPointer2 = Vector2.zero;

            _isInputEnabled = true;
            _mouseSensitivity = DefaultMouseAxisScale;
            _deadZone = DefaultDeadZone;
            _activeDevice = TInputDeviceType.None;
            _hasTouchThisFrame = false;
            OnActiveDeviceChanged = null;
        }

        /// <summary>
        /// Перезапуск данных центрального диспетчера в режиме редактора
        /// </summary>
        public static void OnResetEditor()
        {
            ResetStaticState();
        }

        /// <summary>
        /// Первичная инициализация данных центрального диспетчера пользовательского ввода
        /// </summary>
        public static void OnInit()
        {
            _isInputEnabled = true;
            DetectInitialDevice();
        }

        /// <summary>
        /// Запуск центрального диспетчера пользовательского ввода
        /// </summary>
        public static void OnStart()
        {
        }

        /// <summary>
        /// Обновление центрального диспетчера каждый кадр
        /// </summary>
        public static void OnUpdate()
        {
            if (!_isInputEnabled)
            {
                return;
            }

            UpdateActiveDevice();

            _hasTouchThisFrame = HasActiveTouches();
            if (_hasTouchThisFrame)
            {
                UpdateTouchInput();
            }
            else
            {
                UpdateDesktopInput();
            }
        }

        /// <summary>
        /// Обновление центрального диспетчера каждый кадр после Update
        /// </summary>
        public static void OnLateUpdate()
        {
            if (!_isInputEnabled)
            {
                return;
            }

            if (!_hasTouchThisFrame && Mouse.current != null)
            {
                var screenPos = Mouse.current.position.ReadValue();
                var topLeftPos = ToTopLeftScreen(screenPos);
                DeltaPointer = topLeftPos - PositionPointer;
                PositionPointer = topLeftPos;
            }
        }
        #endregion

        #region UI & Device Helpers
        /// <summary>
        /// Проверка, находится ли указатель над элементом интерфейса <see cref="EventSystem"/>
        /// </summary>
        /// <param name="pointerId">Идентификатор указателя (-1 для текущего указателя мыши)</param>
        /// <returns>True, если указатель перекрыт UI</returns>
        public static bool IsPointerOverUI(int pointerId = -1)
        {
            var eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return false;
            }

            return pointerId < 0
                ? eventSystem.IsPointerOverGameObject()
                : eventSystem.IsPointerOverGameObject(pointerId);
        }

        private static void DetectInitialDevice()
        {
            if (Touchscreen.current != null && Input.touchSupported)
            {
                SetActiveDevice(TInputDeviceType.Touch);
            }
            else if (Gamepad.current != null)
            {
                SetActiveDevice(TInputDeviceType.Gamepad);
            }
            else
            {
                SetActiveDevice(TInputDeviceType.KeyboardMouse);
            }
        }

        private static void UpdateActiveDevice()
        {
            var touch = Touchscreen.current;
            if (touch != null && touch.primaryTouch.press.wasPressedThisFrame)
            {
                SetActiveDevice(TInputDeviceType.Touch);
                return;
            }

            var pad = Gamepad.current;
            if (pad != null && (pad.leftStick.ReadValue().sqrMagnitude > _deadZone * _deadZone ||
                                pad.rightStick.ReadValue().sqrMagnitude > _deadZone * _deadZone ||
                                pad.buttonSouth.wasPressedThisFrame ||
                                pad.buttonEast.wasPressedThisFrame ||
                                pad.buttonWest.wasPressedThisFrame ||
                                pad.buttonNorth.wasPressedThisFrame ||
                                pad.startButton.wasPressedThisFrame))
            {
                SetActiveDevice(TInputDeviceType.Gamepad);
                return;
            }

            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.anyKey.wasPressedThisFrame)
            {
                SetActiveDevice(TInputDeviceType.KeyboardMouse);
                return;
            }

            var mouse = Mouse.current;
            if (mouse != null && (mouse.leftButton.wasPressedThisFrame ||
                                  mouse.rightButton.wasPressedThisFrame ||
                                  mouse.middleButton.wasPressedThisFrame ||
                                  mouse.delta.ReadValue().sqrMagnitude > 1f ||
                                  mouse.scroll.ReadValue().sqrMagnitude > 0.01f))
            {
                SetActiveDevice(TInputDeviceType.KeyboardMouse);
            }
        }

        private static void SetActiveDevice(TInputDeviceType device)
        {
            if (_activeDevice == device)
            {
                return;
            }

            _activeDevice = device;
            OnActiveDeviceChanged?.Invoke(device);
        }

        private static Vector2 ToTopLeftScreen(Vector2 bottomLeftScreenPos)
        {
            return new Vector2(bottomLeftScreenPos.x, Screen.height - bottomLeftScreenPos.y);
        }
        #endregion

        #region Cursor & Mouse
        /// <summary>
        /// Положение курсора в экранных координатах (начало — левый нижний угол)
        /// </summary>
        public static Vector3 MousePosition
        {
            get
            {
                if (!_isInputEnabled)
                {
                    return Vector3.zero;
                }

                var mouse = Mouse.current;
                if (mouse != null)
                {
                    var pos = mouse.position.ReadValue();
                    return new Vector3(pos.x, pos.y, 0f);
                }

                var touch = Touchscreen.current;
                if (touch != null && touch.primaryTouch.press.isPressed)
                {
                    var pos = touch.primaryTouch.position.ReadValue();
                    return new Vector3(pos.x, pos.y, 0f);
                }

                return Vector3.zero;
            }
        }

        /// <summary>
        /// Проверка удержания кнопки мыши
        /// </summary>
        public static bool GetMouseButton(int button)
        {
            if (!_isInputEnabled)
            {
                return false;
            }

            var control = GetMouseButtonControl(button);
            return control != null && control.isPressed;
        }

        /// <summary>
        /// Проверка нажатия кнопки мыши в текущем кадре
        /// </summary>
        public static bool GetMouseButtonDown(int button)
        {
            if (!_isInputEnabled)
            {
                return false;
            }

            var control = GetMouseButtonControl(button);
            return control != null && control.wasPressedThisFrame;
        }

        /// <summary>
        /// Проверка отпускания кнопки мыши в текущем кадре
        /// </summary>
        public static bool GetMouseButtonUp(int button)
        {
            if (!_isInputEnabled)
            {
                return false;
            }

            var control = GetMouseButtonControl(button);
            return control != null && control.wasReleasedThisFrame;
        }

        /// <summary>
        /// Проверка удержания кнопки мыши по перечислению
        /// </summary>
        public static bool IsMouseButton(TMouseButtonInput mouseButton)
        {
            return mouseButton != TMouseButtonInput.None && GetMouseButton((int)mouseButton);
        }

        /// <summary>
        /// Проверка нажатия кнопки мыши по перечислению
        /// </summary>
        public static bool IsMouseButtonDown(TMouseButtonInput mouseButton)
        {
            return mouseButton != TMouseButtonInput.None && GetMouseButtonDown((int)mouseButton);
        }

        /// <summary>
        /// Проверка отпускания кнопки мыши по перечислению
        /// </summary>
        public static bool IsMouseButtonUp(TMouseButtonInput mouseButton)
        {
            return mouseButton != TMouseButtonInput.None && GetMouseButtonUp((int)mouseButton);
        }

        private static Vector2 ReadMouseDelta()
        {
            var mouse = Mouse.current;
            return mouse != null ? mouse.delta.ReadValue() : Vector2.zero;
        }

        private static Vector2 ReadMouseScrollVector()
        {
            var mouse = Mouse.current;
            return mouse != null ? mouse.scroll.ReadValue() / 120f : Vector2.zero;
        }

        private static ButtonControl GetMouseButtonControl(int button)
        {
            var mouse = Mouse.current;
            if (mouse == null)
            {
                return null;
            }

            return button switch
            {
                0 => mouse.leftButton,
                1 => mouse.rightButton,
                2 => mouse.middleButton,
                3 => mouse.forwardButton,
                4 => mouse.backButton,
                _ => null
            };
        }

        private static bool TryGetMouseButtonControl(KeyCode keyCode, out ButtonControl button)
        {
            button = keyCode switch
            {
                KeyCode.Mouse0 => GetMouseButtonControl(0),
                KeyCode.Mouse1 => GetMouseButtonControl(1),
                KeyCode.Mouse2 => GetMouseButtonControl(2),
                KeyCode.Mouse3 => GetMouseButtonControl(3),
                KeyCode.Mouse4 => GetMouseButtonControl(4),
                _ => null
            };

            return button != null;
        }
        #endregion

        #region Touch
        /// <summary>
        /// Количество активных касаний в текущем кадре
        /// </summary>
        public static int TouchCount
        {
            get
            {
                if (!_isInputEnabled)
                {
                    return 0;
                }

                var screen = Touchscreen.current;
                if (screen == null)
                {
                    return 0;
                }

                var count = 0;
                var touches = screen.touches;
                for (var i = 0; i < touches.Count; i++)
                {
                    if (IsActiveTouch(touches[i]))
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>
        /// Получение данных активного касания по порядковому индексу
        /// </summary>
        public static bool TryGetTouch(int index, out Vector2 position, out Vector2 deltaPosition, out UnityEngine.InputSystem.TouchPhase phase)
        {
            position = Vector2.zero;
            deltaPosition = Vector2.zero;
            phase = UnityEngine.InputSystem.TouchPhase.Canceled;

            if (!_isInputEnabled || index < 0)
            {
                return false;
            }

            var screen = Touchscreen.current;
            if (screen == null)
            {
                return false;
            }

            var current = 0;
            var touches = screen.touches;
            for (var i = 0; i < touches.Count; i++)
            {
                var t = touches[i];
                if (!IsActiveTouch(t))
                {
                    continue;
                }

                if (current == index)
                {
                    position = t.position.ReadValue();
                    deltaPosition = t.delta.ReadValue();
                    phase = ToTouchPhase(t);
                    return true;
                }

                current++;
            }

            return false;
        }

        private static bool HasActiveTouches()
        {
            var screen = Touchscreen.current;
            if (screen == null)
            {
                return false;
            }

            var touches = screen.touches;
            for (var i = 0; i < touches.Count; i++)
            {
                if (IsActiveTouch(touches[i]))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsActiveTouch(TouchControl touch)
        {
            return touch.press.isPressed || touch.press.wasPressedThisFrame || touch.press.wasReleasedThisFrame;
        }

        private static UnityEngine.InputSystem.TouchPhase ToTouchPhase(TouchControl touch)
        {
            if (touch.press.wasPressedThisFrame)
            {
                return UnityEngine.InputSystem.TouchPhase.Began;
            }

            if (touch.press.wasReleasedThisFrame)
            {
                return UnityEngine.InputSystem.TouchPhase.Ended;
            }

            if (touch.press.isPressed)
            {
                return touch.delta.ReadValue().sqrMagnitude > 0.01f
                    ? UnityEngine.InputSystem.TouchPhase.Moved
                    : UnityEngine.InputSystem.TouchPhase.Stationary;
            }

            return UnityEngine.InputSystem.TouchPhase.Canceled;
        }
        #endregion

        #region Keyboard
        /// <summary>
        /// Проверка нажатия любой клавиши клавиатуры в текущем кадре
        /// </summary>
        public static bool GetAnyKeyDown()
        {
            if (!_isInputEnabled)
            {
                return false;
            }

            var keyboard = Keyboard.current;
            return keyboard != null && keyboard.anyKey.wasPressedThisFrame;
        }

        /// <summary>
        /// Проверка нажатия комбинации клавиш (модификатор удержан + основная клавиша нажата в кадре)
        /// </summary>
        public static bool GetKeyCombo(KeyCode modifier, KeyCode key)
        {
            return GetKey(modifier) && GetKeyDown(key);
        }

        /// <summary>
        /// Проверка удержания клавиши
        /// </summary>
        public static bool GetKey(KeyCode keyCode)
        {
            if (!_isInputEnabled || keyCode == KeyCode.None)
            {
                return false;
            }

            if (TryGetMouseButtonControl(keyCode, out var button))
            {
                return button.isPressed;
            }

            var keyboard = Keyboard.current;
            if (keyboard == null || !TryMapKey(keyCode, out var key) || key == Key.None)
            {
                return false;
            }

            var keyControl = keyboard[key];
            return keyControl != null && keyControl.isPressed;
        }

        /// <summary>
        /// Проверка нажатия клавиши в текущем кадре
        /// </summary>
        public static bool GetKeyDown(KeyCode keyCode)
        {
            if (!_isInputEnabled || keyCode == KeyCode.None)
            {
                return false;
            }

            if (TryGetMouseButtonControl(keyCode, out var button))
            {
                return button.wasPressedThisFrame;
            }

            var keyboard = Keyboard.current;
            if (keyboard == null || !TryMapKey(keyCode, out var key) || key == Key.None)
            {
                return false;
            }

            var keyControl = keyboard[key];
            return keyControl != null && keyControl.wasPressedThisFrame;
        }

        /// <summary>
        /// Проверка отпускания клавиши в текущем кадре
        /// </summary>
        public static bool GetKeyUp(KeyCode keyCode)
        {
            if (!_isInputEnabled || keyCode == KeyCode.None)
            {
                return false;
            }

            if (TryGetMouseButtonControl(keyCode, out var button))
            {
                return button.wasReleasedThisFrame;
            }

            var keyboard = Keyboard.current;
            if (keyboard == null || !TryMapKey(keyCode, out var key) || key == Key.None)
            {
                return false;
            }

            var keyControl = keyboard[key];
            return keyControl != null && keyControl.wasReleasedThisFrame;
        }

        private static bool TryMapKey(KeyCode keyCode, out Key key)
        {
            key = Key.None;

            if (keyCode >= KeyCode.A && keyCode <= KeyCode.Z)
            {
                key = (Key)((int)Key.A + (keyCode - KeyCode.A));
                return true;
            }

            if (keyCode >= KeyCode.Alpha1 && keyCode <= KeyCode.Alpha9)
            {
                key = (Key)((int)Key.Digit1 + (keyCode - KeyCode.Alpha1));
                return true;
            }

            if (keyCode >= KeyCode.Keypad0 && keyCode <= KeyCode.Keypad9)
            {
                key = (Key)((int)Key.Numpad0 + (keyCode - KeyCode.Keypad0));
                return true;
            }

            if (keyCode >= KeyCode.F1 && keyCode <= KeyCode.F12)
            {
                key = (Key)((int)Key.F1 + (keyCode - KeyCode.F1));
                return true;
            }

            switch (keyCode)
            {
                case KeyCode.Alpha0: key = Key.Digit0; return true;
                case KeyCode.Space: key = Key.Space; return true;
                case KeyCode.Return: key = Key.Enter; return true;
                case KeyCode.KeypadEnter: key = Key.NumpadEnter; return true;
                case KeyCode.Escape: key = Key.Escape; return true;
                case KeyCode.Tab: key = Key.Tab; return true;
                case KeyCode.Backspace: key = Key.Backspace; return true;
                case KeyCode.Delete: key = Key.Delete; return true;
                case KeyCode.Insert: key = Key.Insert; return true;
                case KeyCode.Home: key = Key.Home; return true;
                case KeyCode.End: key = Key.End; return true;
                case KeyCode.PageUp: key = Key.PageUp; return true;
                case KeyCode.PageDown: key = Key.PageDown; return true;
                case KeyCode.LeftArrow: key = Key.LeftArrow; return true;
                case KeyCode.RightArrow: key = Key.RightArrow; return true;
                case KeyCode.UpArrow: key = Key.UpArrow; return true;
                case KeyCode.DownArrow: key = Key.DownArrow; return true;
                case KeyCode.LeftShift: key = Key.LeftShift; return true;
                case KeyCode.RightShift: key = Key.RightShift; return true;
                case KeyCode.LeftControl: key = Key.LeftCtrl; return true;
                case KeyCode.RightControl: key = Key.RightCtrl; return true;
                case KeyCode.LeftAlt: key = Key.LeftAlt; return true;
                case KeyCode.RightAlt: key = Key.RightAlt; return true;
                case KeyCode.LeftCommand: key = Key.LeftCommand; return true;
                case KeyCode.RightCommand: key = Key.RightCommand; return true;
                case KeyCode.LeftWindows: key = Key.LeftWindows; return true;
                case KeyCode.RightWindows: key = Key.RightWindows; return true;
                case KeyCode.CapsLock: key = Key.CapsLock; return true;
                case KeyCode.Numlock: key = Key.NumLock; return true;
                case KeyCode.ScrollLock: key = Key.ScrollLock; return true;
                case KeyCode.Print: key = Key.PrintScreen; return true;
                case KeyCode.Pause: key = Key.Pause; return true;
                case KeyCode.Menu: key = Key.ContextMenu; return true;
                case KeyCode.KeypadPeriod: key = Key.NumpadPeriod; return true;
                case KeyCode.KeypadDivide: key = Key.NumpadDivide; return true;
                case KeyCode.KeypadMultiply: key = Key.NumpadMultiply; return true;
                case KeyCode.KeypadMinus: key = Key.NumpadMinus; return true;
                case KeyCode.KeypadPlus: key = Key.NumpadPlus; return true;
                case KeyCode.KeypadEquals: key = Key.NumpadEquals; return true;
                case KeyCode.Minus: key = Key.Minus; return true;
                case KeyCode.Equals: key = Key.Equals; return true;
                case KeyCode.LeftBracket: key = Key.LeftBracket; return true;
                case KeyCode.RightBracket: key = Key.RightBracket; return true;
                case KeyCode.Semicolon: key = Key.Semicolon; return true;
                case KeyCode.Quote: key = Key.Quote; return true;
                case KeyCode.BackQuote: key = Key.Backquote; return true;
                case KeyCode.Comma: key = Key.Comma; return true;
                case KeyCode.Period: key = Key.Period; return true;
                case KeyCode.Slash: key = Key.Slash; return true;
                case KeyCode.Backslash: key = Key.Backslash; return true;
                default:
                    return false;
            }
        }
        #endregion

        #region Pointer Input Processing
        /// <summary>
        /// Обновление данных стандартного ввода (мышь)
        /// </summary>
        public static void UpdateDesktopInput()
        {
            var mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }

            var screenPos = mouse.position.ReadValue();
            var topLeftPos = ToTopLeftScreen(screenPos);
            var delta = topLeftPos - PositionPointer;
            var overUI = IsPointerOverUI();

            // Нажатие кнопок мыши
            if (mouse.leftButton.wasPressedThisFrame)
            {
                PositionPointerLeftDown = topLeftPos;
                DispatchPointerDown(new TPointerEventData(0, topLeftPos, screenPos, delta, TPointerPhase.Down, false, overUI));
            }

            if (mouse.rightButton.wasPressedThisFrame)
            {
                PositionPointerRightDown = topLeftPos;
                DispatchPointerDown(new TPointerEventData(1, topLeftPos, screenPos, delta, TPointerPhase.Down, false, overUI));
            }

            if (mouse.middleButton.wasPressedThisFrame)
            {
                DispatchPointerDown(new TPointerEventData(2, topLeftPos, screenPos, delta, TPointerPhase.Down, false, overUI));
            }

            // Удерживание кнопок мыши
            if (mouse.leftButton.isPressed)
            {
                DispatchPointerPress(new TPointerEventData(0, topLeftPos, screenPos, delta, TPointerPhase.Press, false, overUI));
            }

            if (mouse.rightButton.isPressed)
            {
                DispatchPointerPress(new TPointerEventData(1, topLeftPos, screenPos, delta, TPointerPhase.Press, false, overUI));
            }

            if (mouse.middleButton.isPressed)
            {
                DispatchPointerPress(new TPointerEventData(2, topLeftPos, screenPos, delta, TPointerPhase.Press, false, overUI));
            }

            // Отпускание кнопок мыши
            if (mouse.leftButton.wasReleasedThisFrame)
            {
                PositionPointerLeftUp = topLeftPos;
                DispatchPointerUp(new TPointerEventData(0, topLeftPos, screenPos, delta, TPointerPhase.Up, false, overUI));
            }

            if (mouse.rightButton.wasReleasedThisFrame)
            {
                PositionPointerRightUp = topLeftPos;
                DispatchPointerUp(new TPointerEventData(1, topLeftPos, screenPos, delta, TPointerPhase.Up, false, overUI));
            }

            if (mouse.middleButton.wasReleasedThisFrame)
            {
                DispatchPointerUp(new TPointerEventData(2, topLeftPos, screenPos, delta, TPointerPhase.Up, false, overUI));
            }

            // Перемещение указателя
            if (delta.sqrMagnitude > 0.01f)
            {
                var pointerId = -1;
                if (mouse.leftButton.isPressed)
                {
                    pointerId = 0;
                }
                else if (mouse.rightButton.isPressed)
                {
                    pointerId = 1;
                }
                else if (mouse.middleButton.isPressed)
                {
                    pointerId = 2;
                }

                DispatchPointerMove(new TPointerEventData(pointerId, topLeftPos, screenPos, delta, TPointerPhase.Move, false, overUI));
            }

            // Прокрутка колёсика мыши
            var scroll = ReadMouseScrollVector();
            if (scroll.sqrMagnitude > 0.0001f)
            {
                DispatchPointerScroll(new TPointerEventData(-1, topLeftPos, screenPos, delta, TPointerPhase.Scroll, false, overUI, scroll));
            }
        }

        /// <summary>
        /// Обновление данных сенсорного ввода (O(N) за один проход)
        /// </summary>
        public static void UpdateTouchInput()
        {
            var screen = Touchscreen.current;
            if (screen == null)
            {
                return;
            }

            var touches = screen.touches;
            var activeIndex = 0;

            for (var i = 0; i < touches.Count; i++)
            {
                var touch = touches[i];
                var down = touch.press.wasPressedThisFrame;
                var pressed = touch.press.isPressed;
                var up = touch.press.wasReleasedThisFrame;

                if (!down && !pressed && !up)
                {
                    continue;
                }

                var screenPos = touch.position.ReadValue();
                var topLeftPos = ToTopLeftScreen(screenPos);
                var rawDelta = touch.delta.ReadValue();
                var topLeftDelta = new Vector2(rawDelta.x, -rawDelta.y);
                var touchId = touch.touchId.ReadValue();
                var overUI = IsPointerOverUI(touchId);

                if (activeIndex == 0)
                {
                    PositionPointer = topLeftPos;
                    DeltaPointer = topLeftDelta;
                }
                else if (activeIndex == 1)
                {
                    PositionPointer2 = topLeftPos;
                    DeltaPointer2 = topLeftDelta;
                }

                if (down)
                {
                    if (activeIndex == 0)
                    {
                        PositionPointerLeftDown = topLeftPos;
                    }

                    DispatchPointerDown(new TPointerEventData(activeIndex, topLeftPos, screenPos, topLeftDelta, TPointerPhase.Down, true, overUI));
                }

                if (pressed)
                {
                    DispatchPointerPress(new TPointerEventData(activeIndex, topLeftPos, screenPos, topLeftDelta, TPointerPhase.Press, true, overUI));

                    if (rawDelta.sqrMagnitude > 0.01f)
                    {
                        DispatchPointerMove(new TPointerEventData(activeIndex, topLeftPos, screenPos, topLeftDelta, TPointerPhase.Move, true, overUI));
                    }
                }

                if (up)
                {
                    if (activeIndex == 0)
                    {
                        PositionPointerLeftUp = topLeftPos;
                    }

                    DispatchPointerUp(new TPointerEventData(activeIndex, topLeftPos, screenPos, topLeftDelta, TPointerPhase.Up, true, overUI));
                }

                activeIndex++;
            }
        }

        private static void DispatchPointerDown(in TPointerEventData data)
        {
            if (_pointersDown == null || _pointersDown.Count == 0)
            {
                return;
            }

            _bufferDown.Clear();
            _bufferDown.AddRange(_pointersDown);
            for (var i = 0; i < _bufferDown.Count; i++)
            {
                _bufferDown[i]?.PointerDown(in data);
            }

            _bufferDown.Clear();
        }

        private static void DispatchPointerPress(in TPointerEventData data)
        {
            if (_pointersPress == null || _pointersPress.Count == 0)
            {
                return;
            }

            _bufferPress.Clear();
            _bufferPress.AddRange(_pointersPress);
            for (var i = 0; i < _bufferPress.Count; i++)
            {
                _bufferPress[i]?.PointerPress(in data);
            }

            _bufferPress.Clear();
        }

        private static void DispatchPointerMove(in TPointerEventData data)
        {
            if (_pointersMove == null || _pointersMove.Count == 0)
            {
                return;
            }

            _bufferMove.Clear();
            _bufferMove.AddRange(_pointersMove);
            for (var i = 0; i < _bufferMove.Count; i++)
            {
                _bufferMove[i]?.PointerMove(in data);
            }

            _bufferMove.Clear();
        }

        private static void DispatchPointerUp(in TPointerEventData data)
        {
            if (_pointersUp == null || _pointersUp.Count == 0)
            {
                return;
            }

            _bufferUp.Clear();
            _bufferUp.AddRange(_pointersUp);
            for (var i = 0; i < _bufferUp.Count; i++)
            {
                _bufferUp[i]?.PointerUp(in data);
            }

            _bufferUp.Clear();
        }

        private static void DispatchPointerScroll(in TPointerEventData data)
        {
            if (_pointersScroll == null || _pointersScroll.Count == 0)
            {
                return;
            }

            _bufferScroll.Clear();
            _bufferScroll.AddRange(_pointersScroll);
            for (var i = 0; i < _bufferScroll.Count; i++)
            {
                _bufferScroll[i]?.PointerScroll(in data);
            }

            _bufferScroll.Clear();
        }

        /// <summary>
        /// Получение направления перемещения указателя посредством <see cref="EventSystem"/>
        /// </summary>
        public static TDirection2D GetDirectionFromInputEvent(float dx, float dy)
        {
            if (Mathf.Abs(dx) > Mathf.Abs(dy))
            {
                return dx > 0 ? TDirection2D.Right : TDirection2D.Left;
            }

            return dy > 0 ? TDirection2D.Up : TDirection2D.Down;
        }

        /// <summary>
        /// Получение направления перемещения указателя посредством <see cref="Event"/>
        /// </summary>
        public static TDirection2D GetDirectionFromInputClassic(float dx, float dy)
        {
            if (Mathf.Abs(dx) > Mathf.Abs(dy))
            {
                return dx > 0 ? TDirection2D.Right : TDirection2D.Left;
            }

            return dy > 0 ? TDirection2D.Down : TDirection2D.Up;
        }
        #endregion

        #region Listener Registration
        /// <summary>
        /// Регистрация подписки на событие нажатия указателя
        /// </summary>
        public static void RegisterPointerDown(ILotusPointerDown pointerDown)
        {
            if (pointerDown != null && !PointersDown.Contains(pointerDown))
            {
                PointersDown.Add(pointerDown);
            }
        }

        /// <summary>
        /// Регистрация подписки на событие удерживания указателя
        /// </summary>
        public static void RegisterPointerPress(ILotusPointerPress pointerPress)
        {
            if (pointerPress != null && !PointersPress.Contains(pointerPress))
            {
                PointersPress.Add(pointerPress);
            }
        }

        /// <summary>
        /// Регистрация подписки на событие перемещения указателя
        /// </summary>
        public static void RegisterPointerMove(ILotusPointerMove pointerMove)
        {
            if (pointerMove != null && !PointersMove.Contains(pointerMove))
            {
                PointersMove.Add(pointerMove);
            }
        }

        /// <summary>
        /// Регистрация подписки на событие отпускания указателя
        /// </summary>
        public static void RegisterPointerUp(ILotusPointerUp pointerUp)
        {
            if (pointerUp != null && !PointersUp.Contains(pointerUp))
            {
                PointersUp.Add(pointerUp);
            }
        }

        /// <summary>
        /// Регистрация подписки на событие прокрутки колёсика мыши
        /// </summary>
        public static void RegisterPointerScroll(ILotusPointerScroll pointerScroll)
        {
            if (pointerScroll != null && !PointersScroll.Contains(pointerScroll))
            {
                PointersScroll.Add(pointerScroll);
            }
        }

        /// <summary>
        /// Отмена регистрации подписки на событие нажатия указателя
        /// </summary>
        public static void UnregisterPointerDown(ILotusPointerDown pointerDown)
        {
            _pointersDown?.Remove(pointerDown);
        }

        /// <summary>
        /// Отмена регистрации подписки на событие удерживания указателя
        /// </summary>
        public static void UnregisterPointerPress(ILotusPointerPress pointerPress)
        {
            _pointersPress?.Remove(pointerPress);
        }

        /// <summary>
        /// Отмена регистрации подписки на событие перемещения указателя
        /// </summary>
        public static void UnregisterPointerMove(ILotusPointerMove pointerMove)
        {
            _pointersMove?.Remove(pointerMove);
        }

        /// <summary>
        /// Отмена регистрации подписки на событие отпускания указателя
        /// </summary>
        public static void UnregisterPointerUp(ILotusPointerUp pointerUp)
        {
            _pointersUp?.Remove(pointerUp);
        }

        /// <summary>
        /// Отмена регистрации подписки на событие прокрутки колёсика мыши
        /// </summary>
        public static void UnregisterPointerScroll(ILotusPointerScroll pointerScroll)
        {
            _pointersScroll?.Remove(pointerScroll);
        }
        #endregion

        #region Virtual Controls & InputAction Binding
        /// <summary>
        /// Регистрация виртуальной кнопки
        /// </summary>
        public static void RegisterButton(ILotusVirtualButton button)
        {
            if (button != null && !string.IsNullOrEmpty(button.Name))
            {
                Buttons[button.Name] = button;
            }
        }

        /// <summary>
        /// Привязка стандартного <see cref="InputAction"/> в качестве виртуальной кнопки
        /// </summary>
        public static void BindButtonAction(string name, InputAction action)
        {
            if (!string.IsNullOrEmpty(name) && action != null)
            {
                Buttons[name] = new LotusInputActionButtonAdapter(name, action);
            }
        }

        /// <summary>
        /// Отмена регистрации виртуальной кнопки
        /// </summary>
        public static void UnregisterButton(string name)
        {
            if (!string.IsNullOrEmpty(name))
            {
                _buttons?.Remove(name);
            }
        }

        /// <summary>
        /// Проверка наличия зарегистрированной виртуальной кнопки
        /// </summary>
        public static bool HasButton(string name)
        {
            return !string.IsNullOrEmpty(name) && _buttons != null && _buttons.ContainsKey(name);
        }

        /// <summary>
        /// Регистрация виртуальной оси
        /// </summary>
        public static void RegisterAxis(ILotusVirtualAxis axis)
        {
            if (axis != null && !string.IsNullOrEmpty(axis.Name))
            {
                Axes[axis.Name] = axis;
            }
        }

        /// <summary>
        /// Привязка стандартного <see cref="InputAction"/> в качестве виртуальной оси
        /// </summary>
        public static void BindAxisAction(string name, InputAction action)
        {
            if (!string.IsNullOrEmpty(name) && action != null)
            {
                Axes[name] = new LotusInputActionAxisAdapter(name, action);
            }
        }

        /// <summary>
        /// Отмена регистрации виртуальной оси
        /// </summary>
        public static void UnregisterAxis(string name)
        {
            if (!string.IsNullOrEmpty(name))
            {
                _axes?.Remove(name);
            }
        }

        /// <summary>
        /// Проверка наличия зарегистрированной виртуальной оси
        /// </summary>
        public static bool HasAxis(string name)
        {
            return !string.IsNullOrEmpty(name) && _axes != null && _axes.ContainsKey(name);
        }

        /// <summary>
        /// Регистрация виртуального джойстика
        /// </summary>
        public static void RegisterJoystick(ILotusVirtualJoystick joystick)
        {
            if (joystick != null && !string.IsNullOrEmpty(joystick.Name))
            {
                Joysticks[joystick.Name] = joystick;
            }
        }

        /// <summary>
        /// Привязка стандартного <see cref="InputAction"/> в качестве виртуального джойстика
        /// </summary>
        public static void BindJoystickAction(string name, InputAction action)
        {
            if (!string.IsNullOrEmpty(name) && action != null)
            {
                Joysticks[name] = new LotusInputActionJoystickAdapter(name, action);
            }
        }

        /// <summary>
        /// Отмена регистрации виртуального джойстика
        /// </summary>
        public static void UnregisterJoystick(string name)
        {
            if (!string.IsNullOrEmpty(name))
            {
                _joysticks?.Remove(name);
            }
        }

        /// <summary>
        /// Проверка наличия зарегистрированного виртуального джойстика
        /// </summary>
        public static bool HasJoystick(string name)
        {
            return !string.IsNullOrEmpty(name) && _joysticks != null && _joysticks.ContainsKey(name);
        }
        #endregion

        #region Virtual & Hardware Queries
        /// <summary>
        /// Получение статуса удержания нажатой кнопки
        /// </summary>
        public static bool GetButton(string name)
        {
            if (!_isInputEnabled || string.IsNullOrEmpty(name))
            {
                return false;
            }

            if (_buttons != null && _buttons.TryGetValue(name, out var button))
            {
                return button.IsButtonPressed;
            }

            return ReadHardwareButton(name);
        }

        /// <summary>
        /// Получение статуса нажатия кнопки в текущем кадре
        /// </summary>
        public static bool GetButtonDown(string name)
        {
            if (!_isInputEnabled || string.IsNullOrEmpty(name))
            {
                return false;
            }

            if (_buttons != null && _buttons.TryGetValue(name, out var button))
            {
                return button.IsButtonDown;
            }

            return ReadHardwareButtonDown(name);
        }

        /// <summary>
        /// Получение статуса отпускания кнопки в текущем кадре
        /// </summary>
        public static bool GetButtonUp(string name)
        {
            if (!_isInputEnabled || string.IsNullOrEmpty(name))
            {
                return false;
            }

            if (_buttons != null && _buttons.TryGetValue(name, out var button))
            {
                return button.IsButtonUp;
            }

            return ReadHardwareButtonUp(name);
        }

        /// <summary>
        /// Получение смещения/перемещения по одномерной оси
        /// </summary>
        public static float GetAxis(string name)
        {
            if (!_isInputEnabled || string.IsNullOrEmpty(name))
            {
                return 0f;
            }

            if (_axes != null && _axes.TryGetValue(name, out var axis))
            {
                return axis.GetAxis();
            }

            return ReadHardwareAxis(name);
        }

        /// <summary>
        /// Получение смещения/перемещения по двумерной оси зарегистрированного виртуального джойстика
        /// </summary>
        public static Vector2 GetJoystick(string name)
        {
            if (!_isInputEnabled || string.IsNullOrEmpty(name))
            {
                return Vector2.zero;
            }

            if (_joysticks != null && _joysticks.TryGetValue(name, out var joystick))
            {
                return joystick.GetAxis();
            }

            return Vector2.zero;
        }

        /// <summary>
        /// Получение смещения по первой основной оси (приоритет: виртуальный джойстик -> клавиатура/геймпад)
        /// </summary>
        public static Vector2 GetAxisFirstMain()
        {
            if (!_isInputEnabled)
            {
                return Vector2.zero;
            }

            if (AxisFirstMainJoystick != null)
            {
                var joyAxis = AxisFirstMainJoystick.GetAxis();
                if (joyAxis.sqrMagnitude > 0.0001f)
                {
                    return joyAxis;
                }
            }

            return new Vector2(GetAxis(AxisFirstMainHorizontal), GetAxis(AxisFirstMainVertical));
        }

        /// <summary>
        /// Получение смещения по горизонтали первой основной оси
        /// </summary>
        public static float GetAxisFirstMainHorizontal()
        {
            if (!_isInputEnabled)
            {
                return 0f;
            }

            if (AxisFirstMainJoystick != null)
            {
                var val = AxisFirstMainJoystick.GetAxisHorizontal();
                if (Mathf.Abs(val) > 0.0001f)
                {
                    return val;
                }
            }

            return GetAxis(AxisFirstMainHorizontal);
        }

        /// <summary>
        /// Получение смещения по вертикали первой основной оси
        /// </summary>
        public static float GetAxisFirstMainVertical()
        {
            if (!_isInputEnabled)
            {
                return 0f;
            }

            if (AxisFirstMainJoystick != null)
            {
                var val = AxisFirstMainJoystick.GetAxisVertical();
                if (Mathf.Abs(val) > 0.0001f)
                {
                    return val;
                }
            }

            return GetAxis(AxisFirstMainVertical);
        }

        /// <summary>
        /// Получение смещения по второй основной оси (приоритет: виртуальный джойстик -> мышь/правый стик)
        /// </summary>
        public static Vector2 GetAxisSecondMain()
        {
            if (!_isInputEnabled)
            {
                return Vector2.zero;
            }

            if (AxisSecondMainJoystick != null)
            {
                var joyAxis = AxisSecondMainJoystick.GetAxis();
                if (joyAxis.sqrMagnitude > 0.0001f)
                {
                    return joyAxis;
                }
            }

            return new Vector2(GetAxis(AxisSecondMainHorizontal), GetAxis(AxisSecondMainVertical));
        }

        /// <summary>
        /// Получение смещения по горизонтали второй основной оси
        /// </summary>
        public static float GetAxisSecondMainHorizontal()
        {
            if (!_isInputEnabled)
            {
                return 0f;
            }

            if (AxisSecondMainJoystick != null)
            {
                var val = AxisSecondMainJoystick.GetAxisHorizontal();
                if (Mathf.Abs(val) > 0.0001f)
                {
                    return val;
                }
            }

            return GetAxis(AxisSecondMainHorizontal);
        }

        /// <summary>
        /// Получение смещения по вертикали второй основной оси
        /// </summary>
        public static float GetAxisSecondMainVertical()
        {
            if (!_isInputEnabled)
            {
                return 0f;
            }

            if (AxisSecondMainJoystick != null)
            {
                var val = AxisSecondMainJoystick.GetAxisVertical();
                if (Mathf.Abs(val) > 0.0001f)
                {
                    return val;
                }
            }

            return GetAxis(AxisSecondMainVertical);
        }

        private static bool ReadHardwareButton(string name)
        {
            var pad = Gamepad.current;
            return name switch
            {
                XAxis.FIRE1 => GetMouseButton(0) || GetKey(KeyCode.LeftControl) || (pad != null && pad.rightTrigger.isPressed),
                XAxis.FIRE2 => GetMouseButton(1) || GetKey(KeyCode.LeftAlt) || (pad != null && pad.leftTrigger.isPressed),
                XAxis.FIRE3 => GetMouseButton(2) || GetKey(KeyCode.LeftCommand) || (pad != null && pad.buttonWest.isPressed),
                XAxis.JUMP => GetKey(KeyCode.Space) || (pad != null && pad.buttonSouth.isPressed),
                XAxis.SUBMIT => GetKey(KeyCode.Return) || GetKey(KeyCode.KeypadEnter) || (pad != null && pad.buttonSouth.isPressed),
                XAxis.CANCEL => GetKey(KeyCode.Escape) || (pad != null && pad.buttonEast.isPressed),
                _ => false
            };
        }

        private static bool ReadHardwareButtonDown(string name)
        {
            var pad = Gamepad.current;
            return name switch
            {
                XAxis.FIRE1 => GetMouseButtonDown(0) || GetKeyDown(KeyCode.LeftControl) || (pad != null && pad.rightTrigger.wasPressedThisFrame),
                XAxis.FIRE2 => GetMouseButtonDown(1) || GetKeyDown(KeyCode.LeftAlt) || (pad != null && pad.leftTrigger.wasPressedThisFrame),
                XAxis.FIRE3 => GetMouseButtonDown(2) || GetKeyDown(KeyCode.LeftCommand) || (pad != null && pad.buttonWest.wasPressedThisFrame),
                XAxis.JUMP => GetKeyDown(KeyCode.Space) || (pad != null && pad.buttonSouth.wasPressedThisFrame),
                XAxis.SUBMIT => GetKeyDown(KeyCode.Return) || GetKeyDown(KeyCode.KeypadEnter) || (pad != null && pad.buttonSouth.wasPressedThisFrame),
                XAxis.CANCEL => GetKeyDown(KeyCode.Escape) || (pad != null && pad.buttonEast.wasPressedThisFrame),
                _ => false
            };
        }

        private static bool ReadHardwareButtonUp(string name)
        {
            var pad = Gamepad.current;
            return name switch
            {
                XAxis.FIRE1 => GetMouseButtonUp(0) || GetKeyUp(KeyCode.LeftControl) || (pad != null && pad.rightTrigger.wasReleasedThisFrame),
                XAxis.FIRE2 => GetMouseButtonUp(1) || GetKeyUp(KeyCode.LeftAlt) || (pad != null && pad.leftTrigger.wasReleasedThisFrame),
                XAxis.FIRE3 => GetMouseButtonUp(2) || GetKeyUp(KeyCode.LeftCommand) || (pad != null && pad.buttonWest.wasReleasedThisFrame),
                XAxis.JUMP => GetKeyUp(KeyCode.Space) || (pad != null && pad.buttonSouth.wasReleasedThisFrame),
                XAxis.SUBMIT => GetKeyUp(KeyCode.Return) || GetKeyUp(KeyCode.KeypadEnter) || (pad != null && pad.buttonSouth.wasReleasedThisFrame),
                XAxis.CANCEL => GetKeyUp(KeyCode.Escape) || (pad != null && pad.buttonEast.wasReleasedThisFrame),
                _ => false
            };
        }

        private static float ReadHardwareAxis(string name)
        {
            return name switch
            {
                XAxis.HORIZONTAL => ReadComposite(
                    GetKey(KeyCode.A) || GetKey(KeyCode.LeftArrow),
                    GetKey(KeyCode.D) || GetKey(KeyCode.RightArrow),
                    GamepadLeftStickX()),
                XAxis.VERTICAL => ReadComposite(
                    GetKey(KeyCode.S) || GetKey(KeyCode.DownArrow),
                    GetKey(KeyCode.W) || GetKey(KeyCode.UpArrow),
                    GamepadLeftStickY()),
                XAxis.MOUSE_X => ReadSecondHorizontalAxis(),
                XAxis.MOUSE_Y => ReadSecondVerticalAxis(),
                XAxis.MOUSE_SCROLL_WHEEL => ReadMouseScrollVector().y,
                XAxis.FIRE1 or XAxis.FIRE2 or XAxis.FIRE3 or XAxis.JUMP => ReadHardwareButton(name) ? 1f : 0f,
                _ => 0f
            };
        }

        private static float ReadSecondHorizontalAxis()
        {
            var mouseX = ReadMouseDelta().x * _mouseSensitivity;
            if (Mathf.Abs(mouseX) > 0.0001f)
            {
                return mouseX;
            }

            return GamepadRightStickX();
        }

        private static float ReadSecondVerticalAxis()
        {
            var mouseY = ReadMouseDelta().y * _mouseSensitivity;
            if (Mathf.Abs(mouseY) > 0.0001f)
            {
                return mouseY;
            }

            return GamepadRightStickY();
        }

        private static float ReadComposite(bool negative, bool positive, float analog)
        {
            var digital = 0f;
            if (positive)
            {
                digital += 1f;
            }

            if (negative)
            {
                digital -= 1f;
            }

            return Mathf.Abs(analog) > Mathf.Abs(digital) ? analog : digital;
        }

        private static float ApplyDeadZone(float value)
        {
            var abs = Mathf.Abs(value);
            if (abs < _deadZone)
            {
                return 0f;
            }

            return Mathf.Sign(value) * ((abs - _deadZone) / (1f - _deadZone));
        }

        private static float GamepadLeftStickX()
        {
            var pad = Gamepad.current;
            return pad != null ? ApplyDeadZone(pad.leftStick.x.ReadValue()) : 0f;
        }

        private static float GamepadLeftStickY()
        {
            var pad = Gamepad.current;
            return pad != null ? ApplyDeadZone(pad.leftStick.y.ReadValue()) : 0f;
        }

        private static float GamepadRightStickX()
        {
            var pad = Gamepad.current;
            return pad != null ? ApplyDeadZone(pad.rightStick.x.ReadValue()) : 0f;
        }

        private static float GamepadRightStickY()
        {
            var pad = Gamepad.current;
            return pad != null ? ApplyDeadZone(pad.rightStick.y.ReadValue()) : 0f;
        }
        #endregion
    }
    /**@}*/
}
