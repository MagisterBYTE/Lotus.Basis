using UnityEngine;

namespace Lotus.Core.UnityTests
{
    /// <summary>
    /// Exercises GameObject / Component dispatchers and basic extensions.
    /// </summary>
    public sealed class GameObjectComponentsTestHarness : LotusCoreTestHud
    {
        private void Start()
        {
            SetTitle("06_GameObjectComponents");
            SetInstructions("Check Console for Find/GetAll results.");

            XGameObjectDispatcher.OnInit();
            XComponentDispatcher.OnInit();

            var byName = XGameObjectDispatcher.Find("Lotus_Test_Named");
            if (byName == null)
            {
                Fail("Find('Lotus_Test_Named') returned null");
                return;
            }

            var match = XGameObjectDispatcher.FindMatch("Lotus_Test");
            var transforms = XComponentDispatcher.GetAll<Transform>();
            var renderers = XComponentDispatcher.GetAll<Renderer>();

            Ok($"Find ok; match={(match != null)}; transforms={transforms?.Count ?? 0}; renderers={renderers?.Count ?? 0}");
        }
    }
}
