using UnityEngine;

namespace Lotus.Core.UnityTests
{
    /// <summary>
    /// Exercises resource find + color helpers.
    /// </summary>
    public sealed class ResourcesHelpersTestHarness : LotusCoreTestHud
    {
        private void Start()
        {
            SetTitle("07_ResourcesHelpers");
            SetInstructions("Expect sample texture/material under Resources/Samples.");

            XResourcesDispatcher.OnInit();

            var tex = XResourcesDispatcher.Find<Texture2D>("LotusSampleTexture");
            var mat = XResourcesDispatcher.Find<Material>("LotusSampleMaterial");

            var color = XUnityColor.FromBGRA(0xFF3366FF);
            var colorText = color.SerializeToString();

            if (tex == null)
            {
                Debug.LogWarning("[Lotus.Core.UnityTests] LotusSampleTexture not found (run Build All Scenes).");
            }

            if (mat == null)
            {
                Debug.LogWarning("[Lotus.Core.UnityTests] LotusSampleMaterial not found (run Build All Scenes).");
            }

            Ok($"Resources: tex={(tex != null)} mat={(mat != null)}; color={colorText}");
        }
    }
}
