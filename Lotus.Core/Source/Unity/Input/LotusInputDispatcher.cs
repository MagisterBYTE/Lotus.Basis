#if UNITY_2017_1_OR_NEWER
using System;
using System.Collections.Generic;

using Unity.Scripting.LifecycleManagement;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Lotus.Core
{
    /** \addtogroup CoreUnityInput
    *@{*/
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
    [NoAutoStaticsCleanup]
    public static partial class XInputDispatcher
    {
        #region Constants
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
        private static float _deadZone = DefaultDeadZone;
        private static TInputDeviceType _activeDevice = TInputDeviceType.None;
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

        /// <summary>
        /// Определение начального устройства ввода
        /// </summary>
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

        /// <summary>
        /// Обновление активного устройства ввода
        /// </summary>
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

        /// <summary>
        /// Установка активного устройства ввода
        /// </summary>
        private static void SetActiveDevice(TInputDeviceType device)
        {
            if (_activeDevice == device)
            {
                return;
            }

            _activeDevice = device;
            OnActiveDeviceChanged?.Invoke(device);
        }

        /// <summary>
        /// Преобразование координат указателя из нижнего левого угла экрана в верхний левый угол
        /// </summary>
        private static Vector2 ToTopLeftScreen(Vector2 bottomLeftScreenPos)
        {
            return new Vector2(bottomLeftScreenPos.x, Screen.height - bottomLeftScreenPos.y);
        }
        #endregion

        #region Pointer Input Processing
        /// <summary>
        /// Диспетчеризация события нажатия указателя
        /// </summary>
        /// <param name="data">Данные события</param>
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

        /// <summary>
        /// Диспетчеризация события удерживания указателя
        /// </summary>
        /// <param name="data">Данные события</param>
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

        /// <summary>
        /// Диспетчеризация события перемещения указателя
        /// </summary>
        /// <param name="data">Данные события</param>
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

        /// <summary>
        /// Диспетчеризация события отпускания указателя
        /// </summary>
        /// <param name="data">Данные события</param>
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

        /// <summary>
        /// Диспетчеризация события прокрутки колёсика мыши
        /// </summary>
        /// <param name="data">Данные события</param>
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
        /// <param name="dx">Изменение координаты X</param>
        /// <param name="dy">Изменение координаты Y</param>
        /// <returns>Направление перемещения</returns>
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
        /// <param name="dx">Изменение координаты X</param>
        /// <param name="dy">Изменение координаты Y</param>
        /// <returns>Направление перемещения</returns>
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
        /// <param name="pointerDown">Подписка на событие нажатия указателя</param>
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
        /// <param name="pointerPress">Подписка на событие удерживания указателя</param>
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
        /// <param name="pointerMove">Подписка на событие перемещения указателя</param>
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
        /// <param name="pointerUp">Подписка на событие отпускания указателя</param>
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
        /// <param name="pointerScroll">Подписка на событие прокрутки колёсика мыши</param>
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
        /// <param name="pointerDown">Подписка на событие нажатия указателя</param>
        public static void UnregisterPointerDown(ILotusPointerDown pointerDown)
        {
            _pointersDown?.Remove(pointerDown);
        }

        /// <summary>
        /// Отмена регистрации подписки на событие удерживания указателя
        /// </summary>
        /// <param name="pointerPress">Подписка на событие удерживания указателя</param>
        public static void UnregisterPointerPress(ILotusPointerPress pointerPress)
        {
            _pointersPress?.Remove(pointerPress);
        }

        /// <summary>
        /// Отмена регистрации подписки на событие перемещения указателя
        /// </summary>
        /// <param name="pointerMove">Подписка на событие перемещения указателя</param>
        public static void UnregisterPointerMove(ILotusPointerMove pointerMove)
        {
            _pointersMove?.Remove(pointerMove);
        }

        /// <summary>
        /// Отмена регистрации подписки на событие отпускания указателя
        /// </summary>
        /// <param name="pointerUp">Подписка на событие отпускания указателя</param>
        public static void UnregisterPointerUp(ILotusPointerUp pointerUp)
        {
            _pointersUp?.Remove(pointerUp);
        }

        /// <summary>
        /// Отмена регистрации подписки на событие прокрутки колёсика мыши
        /// </summary>
        /// <param name="pointerScroll">Подписка на событие прокрутки колёсика мыши</param>
        public static void UnregisterPointerScroll(ILotusPointerScroll pointerScroll)
        {
            _pointersScroll?.Remove(pointerScroll);
        }
        #endregion

        #region Virtual Controls
        /// <summary>
        /// Регистрация виртуальной кнопки
        /// </summary>
        /// <param name="button">Виртуальная кнопка</param>
        public static void RegisterButton(ILotusVirtualButton button)
        {
            if (button != null && !string.IsNullOrEmpty(button.Name))
            {
                Buttons[button.Name] = button;
            }
        }

        /// <summary>
        /// Отмена регистрации виртуальной кнопки
        /// </summary>
        /// <param name="name">Имя виртуальной кнопки</param>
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
        /// <param name="name">Имя виртуальной кнопки</param>
        public static bool HasButton(string name)
        {
            return !string.IsNullOrEmpty(name) && _buttons != null && _buttons.ContainsKey(name);
        }

        /// <summary>
        /// Регистрация виртуальной оси
        /// </summary>
        /// <param name="axis">Виртуальная ось</param>
        public static void RegisterAxis(ILotusVirtualAxis axis)
        {
            if (axis != null && !string.IsNullOrEmpty(axis.Name))
            {
                Axes[axis.Name] = axis;
            }
        }

        /// <summary>
        /// Отмена регистрации виртуальной оси
        /// </summary>
        /// <param name="name">Имя виртуальной оси</param>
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
        /// <param name="name">Имя виртуальной оси</param>
        public static bool HasAxis(string name)
        {
            return !string.IsNullOrEmpty(name) && _axes != null && _axes.ContainsKey(name);
        }

        /// <summary>
        /// Регистрация виртуального джойстика
        /// </summary>
        /// <param name="joystick">Виртуальный джойстик</param>
        public static void RegisterJoystick(ILotusVirtualJoystick joystick)
        {
            if (joystick != null && !string.IsNullOrEmpty(joystick.Name))
            {
                Joysticks[joystick.Name] = joystick;
            }
        }

        /// <summary>
        /// Отмена регистрации виртуального джойстика
        /// </summary>
        /// <param name="name">Имя виртуального джойстика</param>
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
        /// <param name="name">Имя виртуального джойстика</param>
        public static bool HasJoystick(string name)
        {
            return !string.IsNullOrEmpty(name) && _joysticks != null && _joysticks.ContainsKey(name);
        }
        #endregion

        #region Virtual & Hardware Queries
        /// <summary>
        /// Получение статуса удержания нажатой кнопки
        /// </summary>
        /// <param name="name">Имя виртуальной кнопки</param>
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
        /// <param name="name">Имя виртуальной кнопки</param>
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
        /// <param name="name">Имя виртуальной кнопки</param>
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
        /// <param name="name">Имя виртуальной оси</param>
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
        /// <param name="name">Имя виртуального джойстика</param>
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
        /// <returns>Смещение по первой основной оси</returns>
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
        /// <returns>Смещение по горизонтали первой основной оси</returns>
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
        /// <returns>Смещение по вертикали первой основной оси</returns>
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
        /// <returns>Смещение по второй основной оси</returns>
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
        /// <returns>Смещение по горизонтали второй основной оси</returns>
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
        /// <returns>Смещение по вертикали второй основной оси</returns>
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

        /// <summary>
        /// Чтение статуса нажатия физической кнопки
        /// </summary>
        /// <param name="name">Имя физической кнопки</param>
        /// <returns>Статус нажатия физической кнопки</returns>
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

        /// <summary>
        /// Чтение статуса нажатия физической кнопки
        /// </summary>
        /// <param name="name">Имя физической кнопки</param>
        /// <returns>Статус нажатия физической кнопки</returns>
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

        /// <summary>
        /// Чтение статуса отпускания физической кнопки
        /// </summary>
        /// <param name="name">Имя физической кнопки</param>
        /// <returns>Статус отпускания физической кнопки</returns>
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

        /// <summary>
        /// Чтение статуса физической оси
        /// </summary>
        /// <param name="name">Имя физической оси</param>
        /// <returns>Статус физической оси</returns>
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

        /// <summary>
        /// Чтение статуса горизонтальной оси второго устройства ввода
        /// </summary>
        /// <returns>Статус горизонтальной оси второго устройства ввода</returns>
        private static float ReadSecondHorizontalAxis()
        {
            var mouseX = ReadMouseDelta().x * _mouseSensitivity;
            if (Mathf.Abs(mouseX) > 0.0001f)
            {
                return mouseX;
            }

            return GamepadRightStickX();
        }

        /// <summary>
        /// Чтение статуса вертикальной оси второго устройства ввода
        /// </summary>
        /// <returns>Статус вертикальной оси второго устройства ввода</returns>
        private static float ReadSecondVerticalAxis()
        {
            var mouseY = ReadMouseDelta().y * _mouseSensitivity;
            if (Mathf.Abs(mouseY) > 0.0001f)
            {
                return mouseY;
            }

            return GamepadRightStickY();
        }

        /// <summary>
        /// Чтение статуса композитной оси
        /// </summary>
        /// <param name="negative">Статус отрицательной части оси</param>
        /// <param name="positive">Статус положительной части оси</param>
        /// <param name="analog">Статус аналоговой части оси</param>
        /// <returns>Статус композитной оси</returns>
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

        /// <summary>
        /// Применение дедзоны к значению оси
        /// </summary>
        /// <param name="value">Значение оси</param>
        /// <returns>Значение оси с дедзоной</returns>
        private static float ApplyDeadZone(float value)
        {
            var abs = Mathf.Abs(value);
            if (abs < _deadZone)
            {
                return 0f;
            }

            return Mathf.Sign(value) * ((abs - _deadZone) / (1f - _deadZone));
        }

        /// <summary>
        /// Чтение статуса горизонтальной оси левого стика джойстика
        /// </summary>
        /// <returns>Статус горизонтальной оси левого стика джойстика</returns>
        private static float GamepadLeftStickX()
        {
            var pad = Gamepad.current;
            return pad != null ? ApplyDeadZone(pad.leftStick.x.ReadValue()) : 0f;
        }

        /// <summary>
        /// Чтение статуса вертикальной оси левого стика джойстика
        /// </summary>
        /// <returns>Статус вертикальной оси левого стика джойстика</returns>
        private static float GamepadLeftStickY()
        {
            var pad = Gamepad.current;
            return pad != null ? ApplyDeadZone(pad.leftStick.y.ReadValue()) : 0f;
        }

        /// <summary>
        /// Чтение статуса горизонтального стика джойстика
        /// </summary>
        /// <returns>Статус горизонтального стика джойстика</returns>
        private static float GamepadRightStickX()
        {
            var pad = Gamepad.current;
            return pad != null ? ApplyDeadZone(pad.rightStick.x.ReadValue()) : 0f;
        }

        /// <summary>
        /// Чтение статуса вертикального стика джойстика
        /// </summary>
        /// <returns>Статус вертикального стика джойстика</returns>
        private static float GamepadRightStickY()
        {
            var pad = Gamepad.current;
            return pad != null ? ApplyDeadZone(pad.rightStick.y.ReadValue()) : 0f;
        }
        #endregion
    }
    /**@}*/
}
#endif