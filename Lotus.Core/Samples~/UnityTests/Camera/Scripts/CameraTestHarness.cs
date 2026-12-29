using UnityEngine;

namespace Lotus.Core.UnityTests
{
    /// <summary>
    /// Toggles between Lotus camera behaviours (legacy Input).
    /// </summary>
    public sealed class CameraTestHarness : LotusCoreTestHud
    {
        [SerializeField] private GameObject[] _cameraRoots;
        [SerializeField] private int _activeIndex;

        private void Start()
        {
            SetTitle("01_Camera");
            SetInstructions("Keys 1-6: switch camera. Free/Editor: WASD + mouse. Follow/Trackball/Orbit: need Target.");
            ApplyActive();
            Ok($"Active camera index {_activeIndex}");
        }

        private void Update()
        {
            for (var i = 0; i < 6; i++)
            {
                if (XInputDispatcher.GetKeyDown(KeyCode.Alpha1 + i) || XInputDispatcher.GetKeyDown(KeyCode.Keypad1 + i))
                {
                    _activeIndex = i;
                    ApplyActive();
                    Ok($"Switched to camera {_activeIndex}");
                }
            }
        }

        private void ApplyActive()
        {
            if (_cameraRoots == null || _cameraRoots.Length == 0)
            {
                Fail("Camera roots not assigned");
                return;
            }

            _activeIndex = Mathf.Clamp(_activeIndex, 0, _cameraRoots.Length - 1);
            for (var i = 0; i < _cameraRoots.Length; i++)
            {
                if (_cameraRoots[i] != null)
                {
                    _cameraRoots[i].SetActive(i == _activeIndex);
                }
            }
        }
    }
}
