#if UNITY_EDITOR
using System.IO;
using Lotus.Core;
using Lotus.Core.UnityTests;
using Lotus.Editor;
using UnityEditor;
using UnityEngine;

namespace Lotus.Core.UnityTests.Editor
{
    /// <summary>
    /// Playground for <see cref="CTreeViewControl"/> and <see cref="CTreeViewFileSystem"/>.
    /// </summary>
    public sealed class LotusCoreTreeViewTestWindow : EditorWindow
    {
        private int _tab;
        private Vector2 _scroll;
        private string _lastSelected = "—";

        private CTreeViewControl _objectTree;
        private CTreeViewFileSystem _fileTree;

        [MenuItem("Lotus/Core Tests/TreeView Control", false, 20)]
        public static void Open()
        {
            var window = GetWindow<LotusCoreTreeViewTestWindow>();
            window.titleContent = new GUIContent("CTreeViewControl");
            window.minSize = new Vector2(360f, 420f);
            window.Show();
        }

        private void OnEnable()
        {
            EnsureTrees();
        }

        private void OnGUI()
        {
            EnsureTrees();

            EditorGUILayout.HelpBox(
                "CTreeViewControl: foldout, click to select, optional checkboxes. " +
                "Search on the Objects tab only matches ILotusFileSystemEntity names (upstream filter). " +
                "Filesystem tab uses CTreeViewFileSystem over Assets/.",
                MessageType.Info);

            _tab = GUILayout.Toolbar(_tab, new[] { "Objects (CTreeViewControl)", "Filesystem" });
            EditorGUILayout.Space(4f);

            if (_tab == 0)
            {
                DrawObjectTree();
            }
            else
            {
                DrawFileTree();
            }

            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("Last selected", _lastSelected);
        }

        private void DrawObjectTree()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                _objectTree.IsCheckableView = EditorGUILayout.ToggleLeft("Checkboxes", _objectTree.IsCheckableView, GUILayout.Width(110f));
                if (GUILayout.Button("Expand", GUILayout.Width(80f)))
                {
                    _objectTree.Root.Expanded();
                }

                if (GUILayout.Button("Collapse", GUILayout.Width(80f)))
                {
                    _objectTree.Root.Collapsed();
                }

                if (GUILayout.Button("Delete selected", GUILayout.Width(120f)))
                {
                    TryDelete(_objectTree);
                }
            }

            _objectTree.SearchString = EditorGUILayout.TextField("Search", _objectTree.SearchString);

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            _objectTree.DrawTreeLayout();
            EditorGUILayout.EndScrollView();
        }

        private void DrawFileTree()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                _fileTree.IsCheckableView = EditorGUILayout.ToggleLeft("Checkboxes", _fileTree.IsCheckableView, GUILayout.Width(110f));
                if (GUILayout.Button("Reload Assets", GUILayout.Width(120f)))
                {
                    RebuildFileTree();
                }
            }

            _fileTree.SearchString = EditorGUILayout.TextField("Search", _fileTree.SearchString);

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            _fileTree.DrawTreeLayout();
            EditorGUILayout.EndScrollView();
        }

        private void EnsureTrees()
        {
            if (_objectTree == null)
            {
                _objectTree = LotusCoreTreeViewSamples.CreateObjectTree(OnObjectSelected);
            }

            if (_fileTree == null)
            {
                RebuildFileTree();
            }
        }

        private void RebuildFileTree()
        {
            var testsPath = Path.GetFullPath(LotusCoreTestSceneBuilder.Root);
            var rootPath = Directory.Exists(testsPath) ? testsPath : Path.GetFullPath(Application.dataPath);
            _fileTree = new CTreeViewFileSystem(FileSystemDirectory.BuildRecursive(rootPath))
            {
                IsCheckableView = false,
                OnSelectedNode = node =>
                {
                    _lastSelected = node?.Model?.ToString() ?? "null";
                    Debug.Log($"[CTreeViewFileSystem] Selected: {_lastSelected}", this);
                    Repaint();
                }
            };
            _fileTree.Root.Expanded();
        }

        private void OnObjectSelected(ViewModelObject node)
        {
            _lastSelected = node?.Model?.ToString() ?? "null";
            Debug.Log($"[CTreeViewControl] Selected: {_lastSelected}", this);
            Repaint();
        }

        private static void TryDelete(CTreeViewControl tree)
        {
            if (tree.SelectedNode == null)
            {
                Debug.LogWarning("[CTreeViewControl] Nothing selected to delete.");
                return;
            }

            try
            {
                tree.Delete();
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[CTreeViewControl] Delete failed: {ex.Message}");
            }
        }
    }

    internal static class LotusCoreTreeViewSamples
    {
        public static CTreeViewControl CreateObjectTree(System.Action<ViewModelObject> onSelected)
        {
            var tree = new CTreeViewControl
            {
                IsCheckableView = true,
                OnSelectedNode = onSelected
            };

            var weapons = Add(tree, "Weapons", null);
            Add(tree, "Sword", weapons);
            Add(tree, "Axe", weapons);
            Add(tree, "Bow", weapons);

            var armor = Add(tree, "Armor", null);
            Add(tree, "Helmet", armor);
            Add(tree, "Shield", armor);

            var potions = Add(tree, "Potions", null);
            Add(tree, "Health", potions);
            Add(tree, "Mana", potions);

            tree.Root.Expanded();
            return tree;
        }

        private static ViewModelObject Add(CTreeViewControl tree, string name, ViewModelObject parent)
        {
            var node = new ViewModelObject(name, parent) { IsExpanded = true };
            if (parent == null)
            {
                tree.Root.Add(node);
            }
            else
            {
                parent.Add(node);
            }

            return node;
        }
    }

    [CustomEditor(typeof(TreeViewControlDemo))]
    internal sealed class TreeViewControlDemoEditor : UnityEditor.Editor
    {
        private CTreeViewControl _tree;
        private string _selected = "—";

        private void OnEnable()
        {
            _tree = LotusCoreTreeViewSamples.CreateObjectTree(node =>
            {
                _selected = node?.Model?.ToString() ?? "null";
                Debug.Log($"[CTreeViewControl] Inspector selected: {_selected}", target);
            });
        }

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditorGUILayout.Space(8f);

            if (GUILayout.Button("Open TreeView Window"))
            {
                LotusCoreTreeViewTestWindow.Open();
            }

            EditorGUILayout.LabelField("Embedded CTreeViewControl", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Selected", _selected);

            if (_tree != null)
            {
                _tree.IsCheckableView = EditorGUILayout.ToggleLeft("Checkboxes", _tree.IsCheckableView);
                _tree.SearchString = EditorGUILayout.TextField("Search", _tree.SearchString);
                _tree.DrawTreeLayout();
            }
        }
    }
}
#endif
