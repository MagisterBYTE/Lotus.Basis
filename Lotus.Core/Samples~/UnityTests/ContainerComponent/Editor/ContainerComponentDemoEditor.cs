#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Lotus.Core.UnityTests.Editor
{
    [CustomEditor(typeof(ContainerComponentDemo))]
    internal sealed class ContainerComponentDemoEditor : UnityEditor.Editor
    {
        private ContainerComponentDemo _demo;
        private Action _pending;

        public override void OnInspectorGUI()
        {
            _demo = (ContainerComponentDemo)target;
            _pending = null;
            serializedObject.Update();

            EditorGUILayout.HelpBox(
                "ContainerComponent keeps a list of child objects and syncs list order with Hierarchy order. " +
                "The manual container is changed directly. The data-bound container follows an ObservableCollection.",
                MessageType.Info);

            DrawContainer("Manual: ContainerComponent<ContainerComponentDemoItem>", "_manual", "_manualIndex", _demo.Manual);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_detachedRoot"));
            Row(("Add", _demo.AddManualItem), ("Insert before", _demo.InsertManualItem), ("Duplicate", _demo.DuplicateManualItem));
            Row(("Move up", _demo.MoveManualItemUp), ("Move down", _demo.MoveManualItemDown), ("Delete", _demo.DeleteManualItem));
            Row(("Sort ↑", _demo.SortManualAscending), ("Sort ↓", _demo.SortManualDescending), ("Sort by title", _demo.SortManualByTitle));
            Row(("Detach (Remove)", _demo.DetachManualItem), ("Attach (AddExists)", _demo.AttachDetachedItem), ("Delete all", _demo.DeleteManualItems));
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("_searchName"));
                if (GUILayout.Button("Find", GUILayout.Width(60f)))
                {
                    _pending = _demo.FindManualItem;
                }
            }

            Row(("Take order from Hierarchy (UpdateIndexItems)", _demo.SyncManualFromHierarchy));

            EditorGUILayout.Space(10f);
            DrawContainer("Data-bound: ContainerRectTransform", "_bound", "_boundIndex", _demo.Bound);
            Row(("Add", _demo.AddBoundItem), ("Insert", _demo.InsertBoundItem), ("Replace", _demo.ReplaceBoundItem));
            Row(("Move up", _demo.MoveBoundItemUp), ("Move down", _demo.MoveBoundItemDown), ("Remove", _demo.RemoveBoundItem));
            Row(("Rebuild", _demo.RebuildBoundItems), ("Clear", _demo.ClearBoundItems));

            EditorGUILayout.Space(10f);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("_spacing"));
            EditorGUILayout.LabelField("Last action", _demo.LastAction, EditorStyles.wordWrappedLabel);

            serializedObject.ApplyModifiedProperties();

            if (_pending != null)
            {
                _pending();
                if (!Application.isPlaying)
                {
                    EditorUtility.SetDirty(_demo);
                    EditorSceneManager.MarkSceneDirty(_demo.gameObject.scene);
                }

                SceneView.RepaintAll();
                Repaint();
            }
        }

        private void DrawContainer<TItem>(string title, string containerPath, string indexPath, ContainerComponent<TItem> container)
            where TItem : Component
        {
            EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
            var property = serializedObject.FindProperty(containerPath);
            EditorGUILayout.PropertyField(property.FindPropertyRelative("_parent"));
            EditorGUILayout.PropertyField(property.FindPropertyRelative("_itemPrefab"));

            var index = serializedObject.FindProperty(indexPath);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                if (container.IsEmpty)
                {
                    EditorGUILayout.LabelField("Empty");
                }

                for (var i = 0; i < container.Count; i++)
                {
                    var item = container[i];
                    if (item == null)
                    {
                        EditorGUILayout.LabelField($"{i}: <missing>");
                        continue;
                    }

                    var view = item.GetComponent<ContainerComponentDemoItem>();
                    var info = view != null ? $"{view.Title} [{view.Value}]" : string.Empty;
                    var label = $"{i}: {item.name}  {info}  (sibling {item.transform.GetSiblingIndex()})";
                    if (GUILayout.Toggle(index.intValue == i, label, EditorStyles.miniButton) && index.intValue != i)
                    {
                        index.intValue = i;
                        EditorGUIUtility.PingObject(item.gameObject);
                    }
                }
            }
        }

        private void Row(params (string Label, Action Action)[] buttons)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                foreach (var button in buttons)
                {
                    if (GUILayout.Button(button.Label))
                    {
                        _pending = button.Action;
                    }
                }
            }
        }
    }
}
#endif
