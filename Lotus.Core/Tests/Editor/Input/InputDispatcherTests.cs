using System.Collections.Generic;

using NUnit.Framework;

using UnityEngine;
using UnityEngine.InputSystem;

namespace Lotus.Core.Inputs
{
    /// <summary>
    /// Набор unit-тестов для подсистемы ввода XInputDispatcher (Unity 7.0 + InputSystem)
    /// </summary>
    [TestFixture]
    public class LotusInputDispatcherTests : InputTestFixture
    {
        private sealed class FakeVirtualButton : ILotusVirtualButton
        {
            public string Name { get; set; }
            public bool IsButtonPressed { get; set; }
            public bool IsButtonDown { get; set; }
            public bool IsButtonUp { get; set; }
        }

        private sealed class FakeVirtualAxis : ILotusVirtualAxis
        {
            public string Name { get; set; }
            public float Value { get; set; }
            public float GetAxis() => Value;
        }

        private sealed class FakeVirtualJoystick : ILotusVirtualJoystick
        {
            public string Name { get; set; }
            public Vector2 Value { get; set; }
            public Vector2 GetAxis() => Value;
            public float GetAxisHorizontal() => Value.x;
            public float GetAxisVertical() => Value.y;
        }

        private sealed class PointerEventRecorder :
            ILotusPointerDown,
            ILotusPointerPress,
            ILotusPointerMove,
            ILotusPointerUp,
            ILotusPointerScroll
        {
            public readonly List<TPointerEventData> Events = new List<TPointerEventData>();
            public bool UnregisterOnDown;

            public void PointerDown(in TPointerEventData eventData)
            {
                Events.Add(eventData);
                if (UnregisterOnDown)
                {
                    XInputDispatcher.UnregisterPointerDown(this);
                }
            }

            public void PointerPress(in TPointerEventData eventData) => Events.Add(eventData);
            public void PointerMove(in TPointerEventData eventData) => Events.Add(eventData);
            public void PointerUp(in TPointerEventData eventData) => Events.Add(eventData);
            public void PointerScroll(in TPointerEventData eventData) => Events.Add(eventData);
        }

        private Keyboard _keyboard;
        private Mouse _mouse;
        private Touchscreen _touchscreen;
        private Gamepad _gamepad;

        public override void Setup()
        {
            base.Setup();
            XInputDispatcher.OnResetEditor();

            _keyboard = InputSystem.AddDevice<Keyboard>();
            _mouse = InputSystem.AddDevice<Mouse>();
            _touchscreen = InputSystem.AddDevice<Touchscreen>();
            _gamepad = InputSystem.AddDevice<Gamepad>();

            XInputDispatcher.OnInit();
        }

        public override void TearDown()
        {
            XInputDispatcher.OnResetEditor();
            base.TearDown();
        }

        #region Keyboard & Mouse Hardware Tests
        [Test]
        public void Keyboard_GetKeyDown_GetKey_GetKeyUp_AndCombo_WorkCorrectly()
        {
            Press(_keyboard.leftCtrlKey);
            Press(_keyboard.sKey);

            Assert.IsTrue(XInputDispatcher.GetKey(KeyCode.LeftControl));
            Assert.IsTrue(XInputDispatcher.GetKeyDown(KeyCode.S));
            Assert.IsTrue(XInputDispatcher.GetKeyCombo(KeyCode.LeftControl, KeyCode.S));
            Assert.IsTrue(XInputDispatcher.GetAnyKeyDown());

            Release(_keyboard.sKey);
            Assert.IsTrue(XInputDispatcher.GetKeyUp(KeyCode.S));
            Assert.IsFalse(XInputDispatcher.GetKey(KeyCode.S));

            Release(_keyboard.leftCtrlKey);
        }

        [Test]
        public void Mouse_ButtonsAndPosition_UpdateCorrectly()
        {
            Set(_mouse.position, new Vector2(150f, 200f));
            Press(_mouse.leftButton);

            XInputDispatcher.OnUpdate();
            XInputDispatcher.OnLateUpdate();

            Assert.IsTrue(XInputDispatcher.GetMouseButton(0));
            Assert.IsTrue(XInputDispatcher.GetMouseButtonDown(0));
            Assert.IsTrue(XInputDispatcher.IsMouseButton(TMouseButtonInput.Left));
            Assert.AreEqual(new Vector3(150f, 200f, 0f), XInputDispatcher.MousePosition);
            Assert.AreEqual(150f, XInputDispatcher.PositionPointer.x, 0.01f);
            Assert.AreEqual(Screen.height - 200f, XInputDispatcher.PositionPointer.y, 0.01f);

            Release(_mouse.leftButton);
            XInputDispatcher.OnUpdate();

            Assert.IsTrue(XInputDispatcher.GetMouseButtonUp(0));
        }
        #endregion

        #region Pointer Events & Safe Unregister Tests
        [Test]
        public void PointerEvents_MouseDownMoveScrollUp_DispatchFullEventData()
        {
            var recorder = new PointerEventRecorder();
            XInputDispatcher.RegisterPointerDown(recorder);
            XInputDispatcher.RegisterPointerMove(recorder);
            XInputDispatcher.RegisterPointerScroll(recorder);
            XInputDispatcher.RegisterPointerUp(recorder);

            // Начальная позиция
            Set(_mouse.position, new Vector2(100f, 100f));
            XInputDispatcher.OnUpdate();
            XInputDispatcher.OnLateUpdate();
            recorder.Events.Clear();

            // Нажатие и перемещение
            Set(_mouse.position, new Vector2(140f, 120f));
            Press(_mouse.leftButton);
            XInputDispatcher.OnUpdate();

            Assert.IsTrue(recorder.Events.Exists(e => e.Phase == TPointerPhase.Down && e.PointerId == 0 && !e.IsTouch));
            Assert.IsTrue(recorder.Events.Exists(e => e.Phase == TPointerPhase.Move && e.Delta.sqrMagnitude > 0f));

            // Прокрутка — delta-контрол, её нужно читать в том же Update, куда пришло событие
            recorder.Events.Clear();
            Set(_mouse.scroll, new Vector2(0f, 240f));
            XInputDispatcher.OnUpdate();
            Assert.IsTrue(recorder.Events.Exists(e => e.Phase == TPointerPhase.Scroll && Mathf.Approximately(e.ScrollDelta.y, 2f)));

            recorder.Events.Clear();
            Release(_mouse.leftButton);
            XInputDispatcher.OnUpdate();

            Assert.IsTrue(recorder.Events.Exists(e => e.Phase == TPointerPhase.Up && e.PointerId == 0));
        }

        [Test]
        public void PointerEvents_UnregisterInsideCallback_DoesNotSkipNextListener()
        {
            var first = new PointerEventRecorder { UnregisterOnDown = true };
            var second = new PointerEventRecorder();

            XInputDispatcher.RegisterPointerDown(first);
            XInputDispatcher.RegisterPointerDown(second);
            // Повторная регистрация не должна создавать дубликат
            XInputDispatcher.RegisterPointerDown(second);

            Press(_mouse.leftButton);
            XInputDispatcher.OnUpdate();

            Assert.AreEqual(1, first.Events.Count);
            Assert.AreEqual(1, second.Events.Count);
            Assert.IsFalse(XInputDispatcher.PointersDown.Contains(first));
        }
        #endregion

        #region Touch Input Tests
        [Test]
        public void Touch_SingleAndMultiTouch_DispatchInSinglePass()
        {
            var recorder = new PointerEventRecorder();
            XInputDispatcher.RegisterPointerDown(recorder);
            XInputDispatcher.RegisterPointerUp(recorder);

            // Оба касания должны попасть в один InputSystem.Update, иначе второй BeginTouch
            // сбросит wasPressedThisFrame у первого касания
            BeginTouch(1, new Vector2(50f, 60f), queueEventOnly: true);
            BeginTouch(2, new Vector2(200f, 250f), queueEventOnly: true);
            InputSystem.Update();

            var deviceBeforeTouch = XInputDispatcher.ActiveDevice;
            var primaryPressedThisFrame = _touchscreen.primaryTouch.press.wasPressedThisFrame;
            XInputDispatcher.OnUpdate();

            Assert.AreEqual(2, XInputDispatcher.TouchCount);
            // ActiveDevice переключается на Touch только при primaryTouch.press.wasPressedThisFrame
            Assert.AreEqual(
                primaryPressedThisFrame ? TInputDeviceType.Touch : deviceBeforeTouch,
                XInputDispatcher.ActiveDevice);
            Assert.AreEqual(2, recorder.Events.Count);
            Assert.IsTrue(recorder.Events[0].IsTouch);
            Assert.AreEqual(0, recorder.Events[0].PointerId);
            Assert.AreEqual(1, recorder.Events[1].PointerId);

            EndTouch(1, new Vector2(50f, 60f), queueEventOnly: true);
            EndTouch(2, new Vector2(200f, 250f), queueEventOnly: true);
            InputSystem.Update();
            XInputDispatcher.OnUpdate();
        }
        #endregion

        #region Gamepad, DeadZone & Hybrid Axes Tests
        [Test]
        public void Gamepad_DeadZoneAndHybridMainAxes_WorkWithoutNullReference()
        {
            XInputDispatcher.DeadZone = 0.2f;

            // Значение ниже DeadZone должно обнуляться
            Set(_gamepad.leftStick, new Vector2(0.1f, -0.15f));
            Assert.AreEqual(Vector2.zero, XInputDispatcher.GetAxisFirstMain());

            // Значение выше DeadZone нормализуется в [0..1] от фактического значения стика
            Set(_gamepad.leftStick, new Vector2(0.6f, 0f));
            var stickX = _gamepad.leftStick.x.ReadValue();
            var expectedX = (stickX - 0.2f) / (1f - 0.2f);
            Assert.AreEqual(expectedX, XInputDispatcher.GetAxisFirstMainHorizontal(), 0.001f);

            // Если назначен виртуальный джойстик — он имеет приоритет
            var virtualStick = new FakeVirtualJoystick
            {
                Name = "MoveStick",
                Value = new Vector2(-0.8f, 0.5f)
            };
            XInputDispatcher.RegisterJoystick(virtualStick);
            XInputDispatcher.AxisFirstMainJoystick = virtualStick;

            Assert.AreEqual(new Vector2(-0.8f, 0.5f), XInputDispatcher.GetJoystick("MoveStick"));
            Assert.AreEqual(new Vector2(-0.8f, 0.5f), XInputDispatcher.GetAxisFirstMain());
        }
        #endregion

        #region Virtual Controls, InputAction & Lock Tests
        [Test]
        public void VirtualControls_And_InputActionAdapters_OverrideHardware()
        {
            var vBtn = new FakeVirtualButton { Name = XAxis.JUMP, IsButtonDown = true, IsButtonPressed = true };
            var vAxis = new FakeVirtualAxis { Name = XAxis.HORIZONTAL, Value = -0.75f };

            XInputDispatcher.RegisterButton(vBtn);
            XInputDispatcher.RegisterAxis(vAxis);

            Assert.IsTrue(XInputDispatcher.HasButton(XAxis.JUMP));
            Assert.IsTrue(XInputDispatcher.GetButtonDown(XAxis.JUMP));
            Assert.AreEqual(-0.75f, XInputDispatcher.GetAxis(XAxis.HORIZONTAL), 0.001f);

            XInputDispatcher.UnregisterButton(XAxis.JUMP);
            XInputDispatcher.UnregisterAxis(XAxis.HORIZONTAL);
            Assert.IsFalse(XInputDispatcher.HasButton(XAxis.JUMP));
            Assert.IsFalse(XInputDispatcher.HasAxis(XAxis.HORIZONTAL));

            // Проверка привязки InputAction
            var action = new InputAction("CustomFire", InputActionType.Button, "<Keyboard>/f");
            action.Enable();
            try
            {
                XInputDispatcher.BindButtonAction("CustomFire", action);
                Press(_keyboard.fKey);
                Assert.IsTrue(XInputDispatcher.GetButtonDown("CustomFire"));
                Assert.IsTrue(XInputDispatcher.GetButton("CustomFire"));
            }
            finally
            {
                action.Disable();
                action.Dispose();
            }
        }

        [Test]
        public void IsInputEnabled_False_SuppressesAllQueriesAndEvents()
        {
            var recorder = new PointerEventRecorder();
            XInputDispatcher.RegisterPointerDown(recorder);

            XInputDispatcher.IsInputEnabled = false;

            Press(_keyboard.spaceKey);
            Press(_mouse.leftButton);
            XInputDispatcher.OnUpdate();

            Assert.IsFalse(XInputDispatcher.GetKey(KeyCode.Space));
            Assert.IsFalse(XInputDispatcher.GetMouseButton(0));
            Assert.AreEqual(Vector2.zero, XInputDispatcher.GetAxisFirstMain());
            Assert.AreEqual(0, recorder.Events.Count);
        }

        [Test]
        public void ActiveDevice_SwitchesAndFiresEvent()
        {
            var observedDevices = new List<TInputDeviceType>();
            XInputDispatcher.OnActiveDeviceChanged += d => observedDevices.Add(d);

            // OnInit уже выставил Gamepad, повторный ввод со стика событие не шлёт
            Press(_keyboard.aKey);
            XInputDispatcher.OnUpdate();
            Assert.AreEqual(TInputDeviceType.KeyboardMouse, XInputDispatcher.ActiveDevice);

            Release(_keyboard.aKey);
            Set(_gamepad.leftStick, new Vector2(0.9f, 0f));
            XInputDispatcher.OnUpdate();
            Assert.AreEqual(TInputDeviceType.Gamepad, XInputDispatcher.ActiveDevice);

            Assert.Contains(TInputDeviceType.KeyboardMouse, observedDevices);
            Assert.Contains(TInputDeviceType.Gamepad, observedDevices);
        }
        #endregion
    }
}
