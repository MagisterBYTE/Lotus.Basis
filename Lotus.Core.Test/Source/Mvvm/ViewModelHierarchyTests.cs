using System.Collections.Generic;
using System.Linq;

namespace Lotus.Core.Mvvm
{
    /// <summary>
    /// Тесты построения иерархии ViewModel и синхронизации с <see cref="ILotusTreeNode"/>.
    /// </summary>
    public class ViewModelHierarchyTests
    {
        [Fact]
        public void Build_FromListModel_ShouldCreateNestedViewModels()
        {
            var child = new ListNodeModel("Child");
            var root = new ListNodeModel("Root") { child };
            var collection = new ListHierarchyCollection([root]);

            var rootVm = Assert.IsType<ViewModelHierarchy<ListNodeModel>>(collection[0]);
            var childVm = Assert.IsType<ViewModelHierarchy<ListNodeModel>>(rootVm.IViewModels[0]);

            Assert.Equal("Root", rootVm.Name);
            Assert.Equal("Child", childVm.Name);
            Assert.True(rootVm.IsRoot);
            Assert.False(rootVm.IsLeaf);
            Assert.True(childVm.IsLeaf);
            Assert.Equal(0, rootVm.Level);
            Assert.Equal(1, childVm.Level);
            Assert.Same(rootVm, childVm.IParent);
        }

        [Fact]
        public void Build_FromTreeNodeModel_ShouldUseNameAndChildren()
        {
            var child = new LotusTreeNodeObservable("Child");
            var root = new LotusTreeNodeObservable("Root");
            root.AddTreeNode(child);
            var collection = new TreeHierarchyCollection(root);

            var rootVm = Assert.IsType<AcceptingTreeViewModel>(collection[0]);
            var childVm = Assert.IsType<AcceptingTreeViewModel>(rootVm.IViewModels[0]);

            Assert.Equal(1, collection.Count);
            Assert.Equal("Root", rootVm.Name);
            Assert.Equal("Child", childVm.Name);
            Assert.Same(root, rootVm.Model);
            Assert.Same(child, childVm.Model);
            Assert.Same(rootVm, childVm.IParent);
            Assert.Equal(1, childVm.Level);
        }

        [Fact]
        public void BuildFilter_FromTreeNodeModel_ShouldKeepAncestorsOfMatches()
        {
            var match = new LotusTreeNodeObservable("Match");
            var middle = new LotusTreeNodeObservable("Middle");
            var other = new LotusTreeNodeObservable("Other");
            var root = new LotusTreeNodeObservable("Root");
            middle.AddTreeNode(match);
            root.AddTreeNode(middle);
            root.AddTreeNode(other);

            var collection = new TreeHierarchyCollection();
            var filtered = TreeHierarchyCollection.BuildFilter(root, node => node.Name == "Match", collection);

            Assert.Equal("Root", filtered.Name);
            Assert.Equal(1, filtered.CountViewModels);
            var middleVm = Assert.IsType<AcceptingTreeViewModel>(filtered.IViewModels[0]);
            Assert.Equal("Middle", middleVm.Name);
            var matchVm = Assert.IsType<AcceptingTreeViewModel>(middleVm.IViewModels[0]);
            Assert.Equal("Match", matchVm.Name);
        }

        [Fact]
        public void ViewModelState_ShouldSyncWithTreeNodeState()
        {
            var root = new LotusTreeNodeObservable("Root")
            {
                IsExpanded = true,
                IsSelected = true,
                IsChecked = true
            };
            var collection = new TreeHierarchyCollection(root);
            var rootVm = Assert.IsType<AcceptingTreeViewModel>(collection[0]);

            Assert.True(rootVm.IsExpanded);
            Assert.True(rootVm.IsSelected);
            Assert.Equal(true, rootVm.IsChecked);

            rootVm.IsExpanded = false;
            rootVm.IsSelected = false;
            rootVm.IsChecked = false;

            Assert.False(root.IsExpanded);
            Assert.False(root.IsSelected);
            Assert.Equal(false, root.IsChecked);
        }

        [Fact]
        public void ChildCollectionChanges_ShouldSyncViewModels()
        {
            var root = new LotusTreeNodeObservable("Root");
            var first = new LotusTreeNodeObservable("First");
            root.AddTreeNode(first);
            var collection = new TreeHierarchyCollection(root);
            var rootVm = Assert.IsType<AcceptingTreeViewModel>(collection[0]);

            var second = new LotusTreeNodeObservable("Second");
            root.AddTreeNode(second);

            Assert.Equal(2, rootVm.CountViewModels);
            Assert.Equal("Second", ((AcceptingTreeViewModel)rootVm.IViewModels[1]!).Name);

            root.RemoveTreeNode(first);
            Assert.Equal(1, rootVm.CountViewModels);
            Assert.Equal("Second", ((AcceptingTreeViewModel)rootVm.IViewModels[0]!).Name);
        }

        [Fact]
        public void ExpandedCollapsedVisitAndCheckedCount_ShouldWalkHierarchy()
        {
            var child = new LotusTreeNodeObservable("Child");
            var root = new LotusTreeNodeObservable("Root");
            root.AddTreeNode(child);
            var collection = new TreeHierarchyCollection(root);
            var rootVm = Assert.IsType<AcceptingTreeViewModel>(collection[0]);
            var childVm = Assert.IsType<AcceptingTreeViewModel>(rootVm.IViewModels[0]);

            collection.Expanded();
            Assert.True(rootVm.IsExpanded);
            Assert.True(childVm.IsExpanded);

            collection.Collapsed();
            Assert.False(rootVm.IsExpanded);
            Assert.False(childVm.IsExpanded);

            childVm.IsChecked = true;
            Assert.Equal(1, collection.GetCountChecked());

            var visited = new List<string>();
            collection.Visit(vm =>
            {
                visited.Add(vm.Name);
                return true;
            });
            Assert.Equal(["Root", "Child"], visited);

            collection.IsMultiSelected = true;
            rootVm.IsSelected = true;
            childVm.IsSelected = true;
            collection.UnsetAllSelected(rootVm);
            Assert.True(rootVm.IsSelected);
            Assert.False(childVm.IsSelected);
        }

        [Fact]
        public void MoveNode_OnTreeNodeModel_ShouldSyncParentIdAndOrder()
        {
            var childA = new LotusTreeNodeObservable("A");
            var childB = new LotusTreeNodeObservable("B");
            var root = new LotusTreeNodeObservable("Root");
            root.AddTreeNode(childA);
            root.AddTreeNode(childB);
            var collection = new TreeHierarchyCollection([root]);
            var rootVm = (AcceptingTreeViewModel)collection[0]!;
            var nodeA = (AcceptingTreeViewModel)rootVm.IViewModels[0]!;
            var nodeB = (AcceptingTreeViewModel)rootVm.IViewModels[1]!;

            var moved = collection.MoveNode(nodeB, nodeA, TTreeViewNodeDropPosition.Into);

            Assert.True(moved);
            Assert.Equal(1, rootVm.CountViewModels);
            Assert.Same(nodeA, nodeB.IParent);
            Assert.Same(childA, childB.IParentTreeNode);
            Assert.Equal(childA.Id, childB.ParentId);
            Assert.Equal(0, childA.Order);
            Assert.Equal(0, childB.Order);
            Assert.Same(childB, Assert.Single(childA.ChildNodes));
            Assert.DoesNotContain(childB, root.ChildNodes);
        }

        [Fact]
        public void GetAndSetMemento_OnTreeNodeModel_ShouldUseGuidIdentifiers()
        {
            var child = new LotusTreeNodeObservable("Child");
            var sibling = new LotusTreeNodeObservable("Sibling");
            var root = new LotusTreeNodeObservable("Root");
            root.AddTreeNode(child);
            root.AddTreeNode(sibling);
            var collection = new TreeHierarchyCollection([root]);
            var rootVm = (AcceptingTreeViewModel)collection[0]!;
            var childVm = (AcceptingTreeViewModel)rootVm.IViewModels[0]!;
            var siblingVm = (AcceptingTreeViewModel)rootVm.IViewModels[1]!;

            var snapshot = collection.GetMemento(TreeHierarchyCollection.StateHierarchyStructure);

            Assert.Equal(3, snapshot.Nodes.Count);
            Assert.Null(snapshot.Nodes[0].ParentId);
            Assert.Equal(root.Id, snapshot.Nodes[1].ParentId);

            Assert.True(collection.MoveNode(childVm, siblingVm, TTreeViewNodeDropPosition.Into));
            collection.SetMemento(snapshot, TreeHierarchyCollection.StateHierarchyStructure);

            Assert.Equal(2, rootVm.CountViewModels);
            Assert.Equal(["Child", "Sibling"], root.ChildNodes.Select(n => n.Name).ToArray());
            Assert.Same(root, child.IParentTreeNode);
            Assert.Equal(root.Id, child.ParentId);
            Assert.Same(rootVm, childVm.IParent);
            Assert.Equal(0, sibling.ChildNodes.Count);
        }

        [Fact]
        public void BuildFromModel_ShouldRebuildChildrenFromTreeNode()
        {
            var root = new LotusTreeNodeObservable("Root");
            root.AddTreeNode(new LotusTreeNodeObservable("Old"));
            var collection = new TreeHierarchyCollection(root);
            var rootVm = Assert.IsType<AcceptingTreeViewModel>(collection[0]);

            root.ChildNodes.Clear();
            root.AddTreeNode(new LotusTreeNodeObservable("New"));
            rootVm.BuildFromModel();

            Assert.Equal(1, rootVm.CountViewModels);
            Assert.Equal("New", ((AcceptingTreeViewModel)rootVm.IViewModels[0]!).Name);
        }

        public sealed class ListNodeModel : List<ListNodeModel>, ILotusNameable
        {
            public ListNodeModel(string name)
            {
                Name = name;
            }

            public string Name { get; set; }

            public override string ToString() => Name;
        }

        public sealed class ListHierarchyCollection : CollectionViewModelHierarchy<ViewModelHierarchy<ListNodeModel>, ListNodeModel>
        {
            public ListHierarchyCollection(List<ListNodeModel> source)
                : base("List", source)
            {
            }
        }

        public sealed class AcceptingTreeViewModel : ViewModelHierarchy<LotusTreeNodeObservable>
        {
            public AcceptingTreeViewModel(LotusTreeNodeObservable model, ILotusViewModelHierarchy? parentItem)
                : base(model, parentItem)
            {
            }

            public override bool IsSupportViewModel(ILotusViewModelHierarchy viewModel) => true;

            public override bool CanAcceptChildViewModel(ILotusViewModelHierarchy viewModel) => true;
        }

        public sealed class TreeHierarchyCollection : CollectionViewModelHierarchy<AcceptingTreeViewModel, LotusTreeNodeObservable>
        {
            public TreeHierarchyCollection()
                : base("Tree")
            {
            }

            public TreeHierarchyCollection(LotusTreeNodeObservable source)
                : base("Tree", source)
            {
            }

            public TreeHierarchyCollection(List<LotusTreeNodeObservable> source)
                : base("Tree", source)
            {
            }

            public override ILotusViewModelHierarchy CreateViewModelHierarchy(object model, ILotusViewModelHierarchy? parent)
            {
                return new AcceptingTreeViewModel((LotusTreeNodeObservable)model, parent);
            }
        }
    }
}
