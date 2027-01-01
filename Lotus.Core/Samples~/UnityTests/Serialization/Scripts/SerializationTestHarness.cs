using System.Text;

using Lotus.Core.Serialization;

using UnityEngine;

namespace Lotus.Core.UnityTests
{
    /// <summary>
    /// Lists <see cref="LotusSerializableEntity"/> markers on the serialization sample scene.
    /// </summary>
    public sealed class SerializationTestHarness : LotusCoreTestHud
    {
        private void Start()
        {
            SetTitle("04_Serialization");
            SetInstructions("Inspect Serializable Entity flags. Use Lotus/Core/Serialization to save or restore a scene snapshot.");

            var entities = FindObjectsByType<LotusSerializableEntity>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (entities == null || entities.Length == 0)
            {
                Fail("No LotusSerializableEntity found");
                return;
            }

            var sb = new StringBuilder();
            foreach (var entity in entities)
            {
                entity.EnsureSerializationId();
                sb.AppendLine($"{entity.gameObject.name}: id={entity.SerializationId}, volume={entity.SerializationVolume}");
            }

            Debug.Log(sb.ToString(), this);
            Ok($"Found {entities.Length} serializable entities");
        }
    }
}
