#if UNITY_2017_1_OR_NEWER
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lotus.Core
{
    /** \addtogroup CoreUnityInput
    *@{*/
    /// <summary>
    /// Диспетчер ввода для клавиатуры
    /// </summary>
    public static partial class XInputDispatcher
    {
        #region Keyboard
        /// <summary>
        /// Проверка нажатия любой клавиши клавиатуры в текущем кадре
        /// </summary>
        /// <returns>Статус нажатия любой клавиши клавиатуры в текущем кадре</returns>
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
        /// <param name="modifier">Модификатор</param>
        /// <param name="key">Основная клавиша</param>
        /// <returns>Статус нажатия комбинации клавиш</returns>
        public static bool GetKeyCombo(KeyCode modifier, KeyCode key)
        {
            return GetKey(modifier) && GetKeyDown(key);
        }

        /// <summary>
        /// Проверка удержания клавиши
        /// </summary>
        /// <param name="keyCode">Код клавиши</param>
        /// <returns>Статус удержания клавиши</returns>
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
        /// <param name="keyCode">Код клавиши</param>
        /// <returns>Статус нажатия клавиши в текущем кадре</returns>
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
        /// <param name="keyCode">Код клавиши</param>
        /// <returns>Статус отпускания клавиши в текущем кадре</returns>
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

        /// <summary>
        /// Попытка сопоставления кода клавиши с соответствующим ключом Unity Input System
        /// </summary>
        /// <param name="keyCode">Код клавиши</param>
        /// <param name="key">Соответствующий ключ Unity Input System</param>
        /// <returns>Статус успешности сопоставления</returns>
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
    }
    /**@}*/
}
#endif
