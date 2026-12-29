using System.Text;
using UnityEngine;

namespace Lotus.Core.UnityTests
{
    /// <summary>
    /// Lists <see cref="LotusSerializationComponent"/> markers (full save pipeline not active).
    /// </summary>
    public sealed class SerializationTestHarness : LotusCoreTestHud
    {
        private void Start()
        {
            SetTitle("04_Serialization");
            SetInstructions("Inspect hierarchy Serialization Components. Upstream Unity save dispatcher is commented out.");

            var components = FindObjectsByType<LotusSerializationComponent>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (components == null || components.Length == 0)
            {
                Fail("No LotusSerializationComponent found");
                return;
            }

            var sb = new StringBuilder();
            foreach (var c in components)
            {
                c.Init();
                sb.AppendLine($"{c.gameObject.name}: id={c.IDKeySerial}, volume={c.SerializationVolume}, child={c.IsSerializableChild}");
            }

            Debug.Log(sb.ToString(), this);
            Ok($"Found {components.Length} serialization markers");
        }
    }
}
