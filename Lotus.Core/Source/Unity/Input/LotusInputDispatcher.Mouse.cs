#if UNITY_2017_1_OR_NEWER
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Lotus.Core
{
    /** \addtogroup CoreUnityInput
    *@{*/
    /// <summary>
    /// Диспетчер ввода для мыши
    /// </summary>
    public static partial class XInputDispatcher
    {
        #region Constants
        /// <summary>
        /// Масштаб дельты мыши по умолчанию, близкий к sensitivity оси Mouse X/Y
        /// </summary>
        public const float DefaultMouseAxisScale = 0.1f;
        #endregion

        #region Fields
        private static float _mouseSensitivity = DefaultMouseAxisScale;
        #endregion

        #region Properties
        /// <summary>
        /// Чувствительность осей мыши
        /// </summary>
        public static float MouseSensitivity
        {
            get => _mouseSensitivity;
            set => _mouseSensitivity = Mathf.Max(0f, value);
        }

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
        #endregion

        #region Cursor & Mouse
        /// <summary>
        /// Проверка удержания кнопки мыши
        /// </summary>
        /// <param name="button">Номер кнопки мыши</param>
        /// <returns>Статус удержания кнопки мыши</returns>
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
        /// <param name="button">Номер кнопки мыши</param>
        /// <returns>Статус нажатия кнопки мыши в текущем кадре</returns>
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
        /// <param name="button">Номер кнопки мыши</param>
        /// <returns>Статус отпускания кнопки мыши в текущем кадре</returns>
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
        /// <param name="mouseButton">Перечисление кнопки мыши</param>
        /// <returns>Статус удержания кнопки мыши</returns>
        public static bool IsMouseButton(TMouseButtonInput mouseButton)
        {
            return mouseButton != TMouseButtonInput.None && GetMouseButton((int)mouseButton);
        }

        /// <summary>
        /// Проверка нажатия кнопки мыши по перечислению
        /// </summary>
        /// <param name="mouseButton">Перечисление кнопки мыши</param>
        /// <returns>Статус нажатия кнопки мыши</returns>
        public static bool IsMouseButtonDown(TMouseButtonInput mouseButton)
        {
            return mouseButton != TMouseButtonInput.None && GetMouseButtonDown((int)mouseButton);
        }

        /// <summary>
        /// Проверка отпускания кнопки мыши по перечислению
        /// </summary>
        /// <param name="mouseButton">Перечисление кнопки мыши</param>
        /// <returns>Статус отпускания кнопки мыши</returns>
        public static bool IsMouseButtonUp(TMouseButtonInput mouseButton)
        {
            return mouseButton != TMouseButtonInput.None && GetMouseButtonUp((int)mouseButton);
        }

        /// <summary>
        /// Чтение дельты мыши
        /// </summary>
        /// <returns>Дельта мыши</returns>
        private static Vector2 ReadMouseDelta()
        {
            var mouse = Mouse.current;
            return mouse != null ? mouse.delta.ReadValue() : Vector2.zero;
        }

        /// <summary>
        /// Чтение вектора прокрутки мыши
        /// </summary>
        /// <returns>Вектор прокрутки мыши</returns>
        private static Vector2 ReadMouseScrollVector()
        {
            var mouse = Mouse.current;
            return mouse != null ? mouse.scroll.ReadValue() / 120f : Vector2.zero;
        }

        /// <summary>
        /// Чтение контрола кнопки мыши
        /// </summary>
        /// <param name="button">Номер кнопки мыши</param>
        /// <returns>Контрол кнопки мыши</returns>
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

        /// <summary>
        /// Попытка получения контрола кнопки мыши по коду клавиши
        /// </summary>
        /// <param name="keyCode">Код клавиши</param>
        /// <param name="button">Контрол кнопки мыши</param>
        /// <returns>Статус успешности получения контрола</returns>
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

        #region Pointer Input Processing
        /// <summary>
        /// Обновление данных стандартного ввода (мышь)
        /// </summary>
        /// <returns>Статус успешности обновления данных стандартного ввода</returns>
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
        #endregion
    }
    /**@}*/
}
#endif
