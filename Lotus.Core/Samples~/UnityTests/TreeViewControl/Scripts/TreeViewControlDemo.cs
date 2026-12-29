using UnityEngine;

namespace Lotus.Core.UnityTests
{
    /// <summary>
    /// Marker for Editor <c>CTreeViewControl</c> test.
    /// Open menu Lotus → Core Tests → TreeView Control, or select this object in Inspector.
    /// </summary>
    public sealed class TreeViewControlDemo : MonoBehaviour
    {
        [TextArea(3, 8)]
        [SerializeField]
        private string _hint =
            "CTreeViewControl is an Editor IMGUI tree. Use menu Lotus → Core Tests → TreeView Control, " +
            "or look at the custom Inspector of this object (foldout / click / checkbox / search).";
    }
}
