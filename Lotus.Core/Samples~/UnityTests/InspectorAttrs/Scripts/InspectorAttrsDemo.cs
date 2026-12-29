using Lotus.Core.Inspector;
using UnityEngine;

namespace Lotus.Core.UnityTests
{
    /// <summary>
    /// Demo MonoBehaviour for Lotus Inspector attribute drawers (Editor).
    /// </summary>
    public sealed class InspectorAttrsDemo : MonoBehaviour
    {
        [LotusHeaderSection("Section Headers")]
        [SerializeField] private string _sectionNote = "Select this object to review drawers.";

        [LotusHeaderGroup("Group A")]
        [SerializeField] private float _groupValue = 1f;

        [LotusHeaderGroupBox("Group Box")]
        [SerializeField] private int _boxedInt = 3;

        [LotusBoxing(4, 2, 4, 2)]
        [SerializeField] private Color _boxedColor = Color.green;

        [SerializeField] private bool _showExtra = true;

        [LotusVisibleEquality(nameof(_showExtra), TInspectorMemberType.Field, true)]
        [SerializeField] private string _visibleWhenTrue = "Visible when Show Extra = true";

        [LotusEnabledEquality(nameof(_showExtra), TInspectorMemberType.Field, true)]
        [SerializeField] private float _enabledWhenTrue = 42f;

        [LotusButton(nameof(OnDemoButton), "Run")]
        [SerializeField] private string _buttonPayload = "ping";

        [LotusIndentLevel(1)]
        [SerializeField] private string _indented = "Indented field";

        public void OnDemoButton()
        {
            Debug.Log($"[InspectorAttrsDemo] Button clicked with payload='{_buttonPayload}'", this);
        }

        public void OnDemoButton(string value)
        {
            Debug.Log($"[InspectorAttrsDemo] Button clicked with arg='{value}'", this);
        }
    }
}
