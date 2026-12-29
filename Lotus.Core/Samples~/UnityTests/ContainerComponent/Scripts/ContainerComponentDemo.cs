using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace Lotus.Core.UnityTests
{
    /// <summary>
    /// Usage example for <see cref="ContainerComponent{TItem}"/> and <see cref="ContainerRectTransform"/>.
    /// </summary>
    public sealed class ContainerComponentDemo : MonoBehaviour
    {
        [Serializable]
        public sealed class DemoData
        {
            public string Title = "Item";
            public int Value;
            public Color Tint = Color.white;
        }

        [Serializable]
        public sealed class DemoItemContainer : ContainerComponent<ContainerComponentDemoItem>
        {
        }

        private static readonly string[] Names = { "Sword", "Shield", "Potion", "Bow", "Helmet", "Ring", "Axe", "Boots" };

        [Header("Manual container")]
        [SerializeField] private DemoItemContainer _manual = new DemoItemContainer();
        [SerializeField] private Transform _detachedRoot;
        [SerializeField] private int _manualIndex;
        [SerializeField] private string _searchName = "Item_0";

        [Header("Data-bound container")]
        [SerializeField] private ContainerRectTransform _bound = new ContainerRectTransform();
        [SerializeField] private List<DemoData> _sourceData = new List<DemoData>();
        [SerializeField] private int _boundIndex;

        [Header("Layout")]
        [SerializeField] private float _spacing = 0.9f;
        [SerializeField] private int _nextId;
        [SerializeField] private string _lastAction = "—";

        private ObservableCollection<DemoData> _source;

        public DemoItemContainer Manual => _manual;
        public ContainerRectTransform Bound => _bound;
        public Transform DetachedRoot
        {
            get => _detachedRoot;
            set => _detachedRoot = value;
        }
        public string LastAction => _lastAction;
        private bool IsBound => _source != null && ReferenceEquals(_bound.ItemsSource, _source);

        private void Start()
        {
            EnsureBound();
            RefreshLayout();
        }

        #region Manual container
        public void AddManualItem()
        {
            var item = _manual.AddNewItemFromPrefab();
            if (item == null)
            {
                return;
            }

            Fill(item, NextData());
            _manualIndex = _manual.LastIndex;
            Done($"AddNewItemFromPrefab → {item.name}");
        }

        public void InsertManualItem()
        {
            if (_manual.IsEmpty)
            {
                AddManualItem();
                return;
            }

            var item = Instantiate(_manual.ItemPrefab);
            item.gameObject.SetActive(true);
            Fill(item, NextData());
            var index = ClampIndex(_manualIndex, _manual.Count);
            _manual.InsertBeforeItem(_manual[index], item);
            _manualIndex = index;
            Done($"InsertBeforeItem at {index} → {item.name}");
        }

        public void DuplicateManualItem()
        {
            if (!HasManualItems())
            {
                return;
            }

            var index = ClampIndex(_manualIndex, _manual.Count);
            _manual.DuplicateItem(index);
            _manualIndex = _manual.LastIndex;
            Done($"DuplicateItem({index}) → {_manual.ItemLast.name}");
        }

        public void MoveManualItemUp()
        {
            if (!HasManualItems())
            {
                return;
            }

            var item = _manual[ClampIndex(_manualIndex, _manual.Count)];
            _manual.MoveUpItem(item);
            _manualIndex = _manual.IndexOfItem(item);
            Done($"MoveUpItem({item.name}) → {_manualIndex}");
        }

        public void MoveManualItemDown()
        {
            if (!HasManualItems())
            {
                return;
            }

            var item = _manual[ClampIndex(_manualIndex, _manual.Count)];
            _manual.MoveDownItem(item);
            _manualIndex = _manual.IndexOfItem(item);
            Done($"MoveDownItem({item.name}) → {_manualIndex}");
        }

        public void SortManualAscending()
        {
            _manual.SortItemsAscending();
            Done("SortItemsAscending by Value");
        }

        public void SortManualDescending()
        {
            _manual.SortItemsDescending();
            Done("SortItemsDescending by Value");
        }

        public void SortManualByTitle()
        {
            _manual.SortItems((a, b) => string.CompareOrdinal(a.Title, b.Title));
            Done("SortItems by Title");
        }

        public void DeleteManualItem()
        {
            if (!HasManualItems())
            {
                return;
            }

            var index = ClampIndex(_manualIndex, _manual.Count);
            var itemName = _manual[index].name;
            _manual.DeleteItem(index);
            Done($"DeleteItem({index}) → {itemName}");
        }

        public void DeleteManualItems()
        {
            _manual.DeleteItems();
            Done("DeleteItems");
        }

        public void DetachManualItem()
        {
            if (!HasManualItems())
            {
                return;
            }

            var item = _manual[ClampIndex(_manualIndex, _manual.Count)];
            if (_manual.RemoveItem(item))
            {
                item.transform.SetParent(_detachedRoot, false);
            }

            Done($"RemoveItem({item.name}) — object kept under Detached");
        }

        public void AttachDetachedItem()
        {
            if (_detachedRoot == null || _detachedRoot.childCount == 0)
            {
                Done("No detached items to attach");
                return;
            }

            var item = _detachedRoot.GetChild(0).GetComponent<ContainerComponentDemoItem>();
            _manual.AddExistsItem(item);
            _manualIndex = _manual.LastIndex;
            Done($"AddExistsItem → {item.name}");
        }

        public void FindManualItem()
        {
            var item = _manual.GetItemFromName(_searchName);
            if (item == null)
            {
                Done($"GetItemFromName('{_searchName}') → not found");
                return;
            }

            _manualIndex = _manual.IndexOfItem(item);
            Done($"GetItemFromName('{_searchName}') → index {_manualIndex}, {item.Title}");
        }

        public void SyncManualFromHierarchy()
        {
            _manual.UpdateIndexItems();
            Done("UpdateIndexItems — list order taken from Hierarchy");
        }
        #endregion

        #region Data-bound container
        private void EnsureBound()
        {
            if (IsBound)
            {
                return;
            }

            _source = new ObservableCollection<DemoData>(_sourceData);
            _bound.ItemConstructor = CreateBoundItem;
            _bound.ItemsSource = _source;
            _source.CollectionChanged += (_, _) =>
            {
                _sourceData.Clear();
                _sourceData.AddRange(_source);
            };
        }

        public void AddBoundItem()
        {
            EnsureBound();
            var data = NextData();
            _source.Add(data);
            _boundIndex = _source.Count - 1;
            Done($"ItemsSource.Add({data.Title})");
        }

        public void InsertBoundItem()
        {
            EnsureBound();
            var index = _source.Count == 0 ? 0 : ClampIndex(_boundIndex, _source.Count);
            var data = NextData();
            _source.Insert(index, data);
            _boundIndex = index;
            Done($"ItemsSource.Insert({index}, {data.Title})");
        }

        public void ReplaceBoundItem()
        {
            EnsureBound();
            if (!HasBoundItems())
            {
                return;
            }

            var index = ClampIndex(_boundIndex, _source.Count);
            var data = NextData();
            _source[index] = data;
            Done($"ItemsSource[{index}] = {data.Title}");
        }

        public void MoveBoundItemUp()
        {
            MoveBoundItem(-1);
        }

        public void MoveBoundItemDown()
        {
            MoveBoundItem(1);
        }

        public void RemoveBoundItem()
        {
            EnsureBound();
            if (!HasBoundItems())
            {
                return;
            }

            var index = ClampIndex(_boundIndex, _source.Count);
            var title = _source[index].Title;
            _source.RemoveAt(index);
            Done($"ItemsSource.RemoveAt({index}) → {title}");
        }

        public void ClearBoundItems()
        {
            EnsureBound();
            _source.Clear();
            Done("ItemsSource.Clear");
        }

        public void RebuildBoundItems()
        {
            EnsureBound();
            _bound.RebuildFromItemsSource();
            Done("RebuildFromItemsSource");
        }

        private void MoveBoundItem(int delta)
        {
            EnsureBound();
            if (!HasBoundItems())
            {
                return;
            }

            var oldIndex = ClampIndex(_boundIndex, _source.Count);
            var newIndex = ClampIndex(oldIndex + delta, _source.Count);
            if (oldIndex == newIndex)
            {
                return;
            }

            _source.Move(oldIndex, newIndex);
            _boundIndex = newIndex;
            Done($"ItemsSource.Move({oldIndex}, {newIndex})");
        }

        private RectTransform CreateBoundItem(object data)
        {
            var item = Instantiate(_bound.ItemPrefab);
            item.gameObject.SetActive(true);
            Fill(item.GetComponent<ContainerComponentDemoItem>(), (DemoData)data);
            return item;
        }
        #endregion

        private void RefreshLayout()
        {
            // Destroyed objects stay in the hierarchy until the end of the frame in Play Mode.
            _manual.UpdateIndexTransformSibling();
            _bound.UpdateIndexTransformSibling();

            for (var i = 0; i < _manual.Count; i++)
            {
                Place(_manual[i].transform, i);
            }

            for (var i = 0; i < _bound.Count; i++)
            {
                Place(_bound[i], i);
            }

            if (_detachedRoot != null)
            {
                for (var i = 0; i < _detachedRoot.childCount; i++)
                {
                    Place(_detachedRoot.GetChild(i), i);
                }
            }

            _manualIndex = ClampIndex(_manualIndex, _manual.Count);
            _boundIndex = ClampIndex(_boundIndex, _bound.Count);
        }

        private void Place(Transform item, int index)
        {
            var position = new Vector3(0f, -index * _spacing, 0f);
            if (item is RectTransform rect)
            {
                rect.anchoredPosition3D = position;
            }
            else
            {
                item.localPosition = position;
            }
            item.localRotation = Quaternion.identity;
            item.localScale = Vector3.one;
        }

        private DemoData NextData()
        {
            var id = _nextId++;
            return new DemoData
            {
                Title = $"{Names[id % Names.Length]} {id + 1}",
                Value = (id * 37 + 11) % 100,
                Tint = Color.HSVToRGB(id * 0.137f % 1f, 0.55f, 0.75f)
            };
        }

        private static void Fill(ContainerComponentDemoItem item, DemoData data)
        {
            item.Setup(data.Title, data.Value, data.Tint);
        }

        private bool HasManualItems()
        {
            if (!_manual.IsEmpty)
            {
                return true;
            }

            Done("Manual container is empty");
            return false;
        }

        private bool HasBoundItems()
        {
            if (_source.Count > 0)
            {
                return true;
            }

            Done("ItemsSource is empty");
            return false;
        }

        private static int ClampIndex(int index, int count)
        {
            return count == 0 ? 0 : Mathf.Clamp(index, 0, count - 1);
        }

        private void Done(string message)
        {
            RefreshLayout();
            _lastAction = message;
            Debug.Log($"[ContainerComponentDemo] {message}", this);
        }

        private void OnGUI()
        {
            var width = Mathf.Min(460f, Screen.width * 0.5f - 16f);
            GUILayout.BeginArea(new Rect(8f, Screen.height - 190f, width, 182f), GUI.skin.box);
            GUILayout.Label($"Manual container ({_manual.Count})");
            _manualIndex = IndexSlider(_manualIndex, _manual.Count);
            GUILayout.BeginHorizontal();
            Button("Add", AddManualItem);
            Button("Insert", InsertManualItem);
            Button("Duplicate", DuplicateManualItem);
            Button("Delete", DeleteManualItem);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            Button("Up", MoveManualItemUp);
            Button("Down", MoveManualItemDown);
            Button("Sort ↑", SortManualAscending);
            Button("Sort ↓", SortManualDescending);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            Button("Detach", DetachManualItem);
            Button("Attach", AttachDetachedItem);
            Button("Clear", DeleteManualItems);
            GUILayout.EndHorizontal();
            GUILayout.Label(_lastAction);
            GUILayout.EndArea();

            GUILayout.BeginArea(new Rect(Screen.width - width - 8f, Screen.height - 190f, width, 182f), GUI.skin.box);
            GUILayout.Label($"Data-bound container ({_bound.Count})");
            _boundIndex = IndexSlider(_boundIndex, _bound.Count);
            GUILayout.BeginHorizontal();
            Button("Add", AddBoundItem);
            Button("Insert", InsertBoundItem);
            Button("Replace", ReplaceBoundItem);
            Button("Remove", RemoveBoundItem);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            Button("Up", MoveBoundItemUp);
            Button("Down", MoveBoundItemDown);
            Button("Rebuild", RebuildBoundItems);
            Button("Clear", ClearBoundItems);
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private static int IndexSlider(int index, int count)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Index {index}", GUILayout.Width(70f));
            var value = GUILayout.HorizontalSlider(index, 0f, Mathf.Max(0, count - 1));
            GUILayout.EndHorizontal();
            return Mathf.RoundToInt(value);
        }

        private static void Button(string label, Action action)
        {
            if (GUILayout.Button(label))
            {
                action();
            }
        }
    }
}
