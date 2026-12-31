#if UNITY_2017_1_OR_NEWER
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lotus.Core
{
    /** \addtogroup CoreUnityInput
    *@{*/
    /// <summary>
    /// Адаптер стандартного действия <see cref="InputAction"/> под интерфейс <see cref="ILotusVirtualButton"/>
    /// </summary>
    public sealed class InputActionButtonAdapter : ILotusVirtualButton
    {
        #region Fields
        private readonly string _name;
        private readonly InputAction _action;
        #endregion

        #region Properties
        public string Name => _name;
        public bool IsButtonPressed => _action != null && _action.IsPressed();
        public bool IsButtonDown => _action != null && _action.WasPressedThisFrame();
        public bool IsButtonUp => _action != null && _action.WasReleasedThisFrame();
        #endregion

        #region Constructors
        public InputActionButtonAdapter(string name, InputAction action)
        {
            _name = name ?? action?.name ?? string.Empty;
            _action = action;
        }
        #endregion

        #region Methods
        public bool GetButton()
        {
            return _action != null && _action.IsPressed();
        }
        #endregion
    }

    /// <summary>
    /// Адаптер стандартного действия <see cref="InputAction"/> под интерфейс <see cref="ILotusVirtualAxis"/>
    /// </summary>
    public sealed class InputActionAxisAdapter : ILotusVirtualAxis
    {
        #region Fields
        private readonly string _name;
        private readonly InputAction _action;
        #endregion

        #region Properties
        public string Name => _name;
        #endregion

        #region Constructors
        public InputActionAxisAdapter(string name, InputAction action)
        {
            _name = name ?? action?.name ?? string.Empty;
            _action = action;
        }
        #endregion

        #region Methods
        public float GetAxis()
        {
            return _action != null ? _action.ReadValue<float>() : 0f;
        }
        #endregion
    }

    /// <summary>
    /// Адаптер стандартного действия <see cref="InputAction"/> под интерфейс <see cref="ILotusVirtualJoystick"/>
    /// </summary>
    public sealed class InputActionJoystickAdapter : ILotusVirtualJoystick
    {
        #region Fields
        private readonly string _name;
        private readonly InputAction _action;
        #endregion

        #region Properties
        public string Name => _name;
        #endregion

        #region Constructors
        public InputActionJoystickAdapter(string name, InputAction action)
        {
            _name = name ?? action?.name ?? string.Empty;
            _action = action;
        }
        #endregion

        #region Methods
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
        #endregion
    }

    /// <summary>
    /// Диспетчер ввода для стандартных действий <see cref="InputAction"/>
    /// </summary>
    public static partial class XInputDispatcher
    {
        #region InputAction Binding
        /// <summary>
        /// Привязка стандартного <see cref="InputAction"/> в качестве виртуальной кнопки
        /// </summary>
        /// <param name="name">Имя виртуальной кнопки</param>
        /// <param name="action">Стандартное действие</param>
        public static void BindButtonAction(string name, InputAction action)
        {
            if (!string.IsNullOrEmpty(name) && action != null)
            {
                Buttons[name] = new InputActionButtonAdapter(name, action);
            }
        }

        /// <summary>
        /// Привязка стандартного <see cref="InputAction"/> в качестве виртуальной оси
        /// </summary>
        /// <param name="name">Имя виртуальной оси</param>
        /// <param name="action">Стандартное действие</param>
        public static void BindAxisAction(string name, InputAction action)
        {
            if (!string.IsNullOrEmpty(name) && action != null)
            {
                Axes[name] = new InputActionAxisAdapter(name, action);
            }
        }

        /// <summary>
        /// Привязка стандартного <see cref="InputAction"/> в качестве виртуального джойстика
        /// </summary>
        /// <param name="name">Имя виртуального джойстика</param>
        /// <param name="action">Стандартное действие</param>
        public static void BindJoystickAction(string name, InputAction action)
        {
            if (!string.IsNullOrEmpty(name) && action != null)
            {
                Joysticks[name] = new InputActionJoystickAdapter(name, action);
            }
        }
        #endregion
    }
    /**@}*/
}
#endif
