using System.Collections;
using System.Collections.Generic;

using NUnit.Framework;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Lotus.Core.Inputs
{
    /// <summary>
    /// Набор PlayMode unit-тестов для подсистемы ввода XInputDispatcher (Unity 7.0 + EventSystem + InputSystem)
    /// </summary>
    [TestFixture]
    public class InputDispatcherPlayModeTests : InputTestFixture
    {
        private sealed class PlayModePointerRecorder : ILotusPointerDown, ILotusPointerUp
        {
            public readonly List<TPointerEventData> Events = new List<TPointerEventData>();

            public void PointerDown(in TPointerEventData eventData) => Events.Add(eventData);
            public void PointerUp(in TPointerEventData eventData) => Events.Add(eventData);
        }

        private readonly List<GameObject> _createdObjects = new List<GameObject>();
        private Mouse _mouse;
        private Touchscreen _touchscreen;
        private Keyboard _keyboard;

        public override void Setup()
        {
            base.Setup();
            XInputDispatcher.OnResetEditor();

            _mouse = InputSystem.AddDevice<Mouse>();
            _touchscreen = InputSystem.AddDevice<Touchscreen>();
            _keyboard = InputSystem.AddDevice<Keyboard>();

            XInputDispatcher.OnInit();
        }

        public override void TearDown()
        {
            for (var i = _createdObjects.Count - 1; i >= 0; i--)
            {
                if (_createdObjects[i] != null)
                {
                    Object.Destroy(_createdObjects[i]);
                }
            }

            _createdObjects.Clear();
            XInputDispatcher.OnResetEditor();
            base.TearDown();
        }

        private GameObject CreateTrackedObject(string name)
        {
            var go = new GameObject(name);
            _createdObjects.Add(go);
            return go;
        }

        private void CreateEventSystemAndBlockingPanel(out RectTransform panelRect)
        {
            var eventSystemGo = CreateTrackedObject("TestEventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<InputSystemUIInputModule>();

            var canvasGo = CreateTrackedObject("TestCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<GraphicRaycaster>();

            var panelGo = CreateTrackedObject("BlockingPanel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            var image = panelGo.AddComponent<Image>();
            image.raycastTarget = true;

            panelRect = panelGo.GetComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.zero;
            panelRect.pivot = Vector2.zero;
            panelRect.anchoredPosition = new Vector2(10f, 10f);
            panelRect.sizeDelta = new Vector2(200f, 200f);
        }

        [UnityTest]
        public IEnumerator IsPointerOverUI_WithRealEventSystem_DetectsMouseOverAndOutsidePanel()
        {
            CreateEventSystemAndBlockingPanel(out _);

            var recorder = new PlayModePointerRecorder();
            XInputDispatcher.RegisterPointerDown(recorder);

            yield return null;

            // Точка внутри панели [10..210, 10..210]
            Set(_mouse.position, new Vector2(100f, 100f));
            yield return null;

            XInputDispatcher.OnUpdate();
            Assert.IsTrue(XInputDispatcher.IsPointerOverUI());

            Press(_mouse.leftButton);
            yield return null;

            XInputDispatcher.OnUpdate();
            Assert.AreEqual(1, recorder.Events.Count);
            Assert.IsTrue(recorder.Events[0].IsOverUI);

            Release(_mouse.leftButton);
            yield return null;

            XInputDispatcher.OnUpdate();
            recorder.Events.Clear();

            // Точка вне панели
            Set(_mouse.position, new Vector2(400f, 400f));
            yield return null;

            XInputDispatcher.OnUpdate();
            Assert.IsFalse(XInputDispatcher.IsPointerOverUI());

            Press(_mouse.leftButton);
            yield return null;

            XInputDispatcher.OnUpdate();
            Assert.AreEqual(1, recorder.Events.Count);
            Assert.IsFalse(recorder.Events[0].IsOverUI);

            Release(_mouse.leftButton);
            yield return null;

            XInputDispatcher.OnUpdate();
        }

        [UnityTest]
        public IEnumerator OnUpdate_And_OnLateUpdate_ComputeFrameDeltaAcrossFrames()
        {
            Set(_mouse.position, new Vector2(50f, 50f));
            yield return null;

            XInputDispatcher.OnUpdate();
            XInputDispatcher.OnLateUpdate();

            yield return null;

            Set(_mouse.position, new Vector2(130f, 90f));
            yield return null;

            XInputDispatcher.OnUpdate();
            XInputDispatcher.OnLateUpdate();

            Assert.AreEqual(80f, XInputDispatcher.DeltaPointerX, 0.01f);
            Assert.AreEqual(-40f, XInputDispatcher.DeltaPointerY, 0.01f);
            Assert.IsTrue(XInputDispatcher.IsDeltaMove);
        }

        [UnityTest]
        public IEnumerator Touch_MultiFrameGesture_TracksMoveAndRelease()
        {
            var recorder = new PlayModePointerRecorder();
            XInputDispatcher.RegisterPointerDown(recorder);
            XInputDispatcher.RegisterPointerUp(recorder);

            BeginTouch(1, new Vector2(120f, 150f));
            XInputDispatcher.OnUpdate();

            Assert.AreEqual(1, recorder.Events.Count);
            Assert.AreEqual(TPointerPhase.Down, recorder.Events[0].Phase);
            Assert.IsTrue(recorder.Events[0].IsTouch);

            yield return null;

            MoveTouch(1, new Vector2(180f, 200f));
            XInputDispatcher.OnUpdate();

            Assert.AreEqual(180f, XInputDispatcher.PositionPointer.x, 0.01f);
            Assert.AreEqual(Screen.height - 200f, XInputDispatcher.PositionPointer.y, 0.01f);

            yield return null;

            EndTouch(1, new Vector2(180f, 200f));
            XInputDispatcher.OnUpdate();

            Assert.AreEqual(2, recorder.Events.Count);
            Assert.AreEqual(TPointerPhase.Up, recorder.Events[1].Phase);
        }

        [UnityTest]
        public IEnumerator IsInputEnabled_ToggleDuringRuntime_ResetsDeltaAndBlocksInput()
        {
            Set(_mouse.position, new Vector2(10f, 10f));
            yield return null;

            XInputDispatcher.OnUpdate();
            XInputDispatcher.OnLateUpdate();

            yield return null;

            Set(_mouse.position, new Vector2(60f, 60f));
            yield return null;

            XInputDispatcher.OnUpdate();
            XInputDispatcher.OnLateUpdate();
            Assert.IsTrue(XInputDispatcher.IsDeltaMove);

            // Блокируем ввод (например, открыто окно паузы/консоли)
            XInputDispatcher.IsInputEnabled = false;
            Press(_keyboard.spaceKey);
            yield return null;

            XInputDispatcher.OnUpdate();

            Assert.AreEqual(Vector2.zero, XInputDispatcher.DeltaPointer);
            Assert.IsFalse(XInputDispatcher.GetKey(KeyCode.Space));

            // Возвращаем ввод
            XInputDispatcher.IsInputEnabled = true;
            XInputDispatcher.OnUpdate();
            Assert.IsTrue(XInputDispatcher.GetKey(KeyCode.Space));

            Release(_keyboard.spaceKey);
            yield return null;
        }
    }
}
