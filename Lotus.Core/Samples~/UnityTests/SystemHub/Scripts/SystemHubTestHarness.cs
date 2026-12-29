using UnityEngine;

namespace Lotus.Core.UnityTests
{
    /// <summary>
    /// Smoke-test for <see cref="LotusSystemDispatcher"/>.
    /// </summary>
    public sealed class SystemHubTestHarness : LotusCoreTestHud
    {
        private void Start()
        {
            SetTitle("00_SystemHub");
            SetInstructions("FPS should appear (top-left). Toggle ConsoleVisible on SystemDispatcher in Inspector.");

            var dispatcher = FindFirstObjectByType<LotusSystemDispatcher>();
            if (dispatcher == null)
            {
                Fail("LotusSystemDispatcher missing");
                return;
            }

            dispatcher.UseIMGUI = true;
            dispatcher.IsFpsShow = true;
            dispatcher.ConsoleVisible = true;

            var settings = LotusSystemSettingsService.Instance;
            if (settings == null)
            {
                Debug.LogWarning("[Lotus.Core.UnityTests] SystemSettingsService not found in Resources/Data/");
            }

            Ok($"SystemDispatcher ok (IMGUI={dispatcher.UseIMGUI}, FPS={dispatcher.IsFpsShow})");
        }
    }
}
