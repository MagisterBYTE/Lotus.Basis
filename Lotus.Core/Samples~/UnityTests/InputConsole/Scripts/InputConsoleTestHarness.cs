using UnityEngine;

namespace Lotus.Core.UnityTests
{
    /// <summary>
    /// Registers pointer handlers and a sample console command.
    /// </summary>
    public sealed class InputConsoleTestHarness : LotusCoreTestHud, ILotusPointerDown, ILotusPointerMove, ILotusPointerUp
    {
        private int _moveCount;
        private string _lastEvent = "-";

        private void OnEnable()
        {
            XInputDispatcher.OnInit();
            XInputDispatcher.RegisterPointerDown(this);
            XInputDispatcher.RegisterPointerMove(this);
            XInputDispatcher.RegisterPointerUp(this);

            XConsoleDispatcher.OnInit();
            XConsoleDispatcher.AddCommand("lotus_ping", arg =>
            {
                Debug.Log($"[lotus_ping] arg='{arg}'");
                Ok($"Console command lotus_ping executed ({arg})");
            });
        }

        private void OnDisable()
        {
            XInputDispatcher.UnregisterPointerDown(this);
            XInputDispatcher.UnregisterPointerMove(this);
            XInputDispatcher.UnregisterPointerUp(this);
        }

        private void Start()
        {
            SetTitle("05_InputConsole");
            SetInstructions("Move/click mouse. Open console on SystemDispatcher and type: lotus_ping hello");

            var system = FindAnyObjectByType<LotusSystemDispatcher>();
            if (system != null)
            {
                system.UseIMGUI = true;
                system.ConsoleVisible = true;
            }

            Ok("Input + console harness ready");
        }

        private void Update()
        {
            XInputDispatcher.OnUpdate();
            Status = $"ptr={XInputDispatcher.PositionPointer} delta={XInputDispatcher.DeltaPointer} moves={_moveCount} last={_lastEvent}";
        }

        public void PointerDown(in TPointerEventData eventData)
        {
            _lastEvent = $"Down#{eventData.PointerId}";
        }

        public void PointerMove(in TPointerEventData eventData)
        {
            _moveCount++;
            _lastEvent = $"Move#{eventData.PointerId}";
        }

        public void PointerUp(in TPointerEventData eventData)
        {
            _lastEvent = $"Up#{eventData.PointerId}";
        }
    }
}
