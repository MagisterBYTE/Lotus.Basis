using UnityEngine;

namespace Lotus.Core.UnityTests
{
    /// <summary>
    /// Round-trips Unity math / color extensions.
    /// </summary>
    public sealed class ExtensionsMathTestHarness : LotusCoreTestHud
    {
        private void Start()
        {
            SetTitle("08_ExtensionsMath");
            SetInstructions("See Console for serialize/approx results.");

            var v2 = new Vector2(1.25f, -3.5f);
            var v2Text = v2.SerializeToString();
            var v2Back = XUnityVector2.DeserializeFromString(v2Text);
            if (!v2.Approximately(v2Back))
            {
                Fail($"Vector2 roundtrip failed: {v2Text}");
                return;
            }

            var v3 = new Vector3(2f, 4f, 6f);
            var v3Text = v3.SerializeToString();
            var q = Quaternion.Euler(10f, 20f, 30f);
            var qText = q.SerializeToString();

            var color = XUnityColor.AliceBlue;
            var colorText = color.SerializeToString();

            Ok($"v2={v2Text}; v3={v3Text}; q={qText}; AliceBlue={colorText}");
        }
    }
}
