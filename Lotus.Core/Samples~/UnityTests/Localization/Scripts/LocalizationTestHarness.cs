using UnityEngine;

namespace Lotus.Core.UnityTests
{
    /// <summary>
    /// Placeholder harness for the localization sample scene.
    /// </summary>
    public sealed class LocalizationTestHarness : LotusCoreTestHud
    {
        private void Start()
        {
            SetTitle("03_Localization");
            SetInstructions("Localization subsystem is not part of the current Lotus.Core package.");
            Ok("Localization sample placeholder");
        }
    }
}
