#if UNITY_2017_1_OR_NEWER
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Lotus.Core
{
    /** \addtogroup CoreUnityInput
    *@{*/
    /// <summary>
    /// Диспетчер ввода для сенсорного ввода
    /// </summary>
    public static partial class XInputDispatcher
    {
        #region Fields
        private static bool _hasTouchThisFrame;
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
        /// <param name="index">Порядковый индекс касания</param>
        /// <param name="position">Позиция касания</param>
        /// <param name="deltaPosition">Дельта позиции касания</param>
        /// <param name="phase">Фаза касания</param>
        /// <returns>Статус успешности получения данных активного касания</returns>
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

        /// <summary>
        /// Проверка наличия активных касаний
        /// </summary>
        /// <returns>Статус наличия активных касаний</returns>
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

        /// <summary>
        /// Проверка активного касания
        /// </summary>
        /// <param name="touch">Контрол касания</param>
        /// <returns>Статус активного касания</returns>
        private static bool IsActiveTouch(TouchControl touch)
        {
            return touch.press.isPressed || touch.press.wasPressedThisFrame || touch.press.wasReleasedThisFrame;
        }

        /// <summary>
        /// Преобразование фазы касания
        /// </summary>
        /// <param name="touch">Контрол касания</param>
        /// <returns>Фаза касания</returns>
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

        #region Pointer Input Processing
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
        #endregion
    }
    /**@}*/
}
#endif
