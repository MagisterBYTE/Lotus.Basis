using System;
using System.Collections.Generic;

namespace Lotus.Core.Mvvm
{
    /// <summary>
    /// Тесты методов расширения <see cref="XViewModelHierarchyExtension"/>.
    /// </summary>
    public class ViewModelHierarchyExtensionTests
    {
        [Fact]
        public void ExpandCollapseCheckAndUncheckAll_ShouldUpdateSubtree()
        {
            var fixture = CreateFixture();

            fixture.Root.ExpandAll();
            Assert.True(fixture.Root.IsExpanded);
            Assert.True(fixture.Child1.IsExpanded);
            Assert.True(fixture.GrandChild.IsExpanded);

            fixture.Root.CollapseAll();
            Assert.False(fixture.Root.IsExpanded);
            Assert.False(fixture.Child1.IsExpanded);
            Assert.False(fixture.GrandChild.IsExpanded);

            fixture.Root.CheckAll();
            Assert.Equal(true, fixture.Root.IsChecked);
            Assert.Equal(true, fixture.Child1.IsChecked);
            Assert.Equal(true, fixture.GrandChild.IsChecked);

            fixture.Root.UncheckAll();
            Assert.Equal(false, fixture.Root.IsChecked);
            Assert.Equal(false, fixture.Child2.IsChecked);
            Assert.Equal(false, fixture.GrandChild.IsChecked);
        }

        [Fact]
        public void UpdateParentsCheck_ShouldPropagateIndeterminateState()
        {
            var fixture = CreateFixture();
            fixture.GrandChild.IsChecked = true;
            fixture.Child1.IsChecked = null;
            fixture.Child2.IsChecked = false;
            fixture.Root.IsChecked = false;

            fixture.GrandChild.UpdateParentsCheck();

            Assert.Equal(true, fixture.Child1.IsChecked);
            Assert.Null(fixture.Root.IsChecked);
        }

        [Fact]
        public void TraversalHelpers_ShouldWalkHierarchy()
        {
            var fixture = CreateFixture();

            Assert.Equal([fixture.Child1, fixture.GrandChild, fixture.Child2], fixture.Root.ToFlatListDescendants<ViewModelHierarchy<LotusTreeNodeObservable>>());
            Assert.Equal([fixture.Root, fixture.Child1, fixture.GrandChild, fixture.Child2], fixture.Root.ToFlatListSelfAndDescendants<ViewModelHierarchy<LotusTreeNodeObservable>>());
            Assert.Same(fixture.GrandChild, fixture.Root.FindDescendants(vm => vm.Name == "Grand"));
            Assert.Same(fixture.Root, fixture.GrandChild.FindAncestors(vm => vm.Name == "Root"));
            Assert.True(fixture.Root.IsAncestorOf(fixture.GrandChild));
            Assert.False(fixture.GrandChild.IsAncestorOf(fixture.Root));

            var descendants = new List<string>();
            fixture.Root.VisitDescendants(vm => descendants.Add(vm.Name));
            Assert.Equal(["Child1", "Grand", "Child2"], descendants);

            var ancestors = new List<string>();
            fixture.GrandChild.VisitAncestors(vm => ancestors.Add(vm.Name));
            Assert.Equal(["Grand", "Child1", "Root"], ancestors);
        }

        [Fact]
        public void CollectionOperations_ShouldMaintainParentLevelAndOwner()
        {
            var fixture = CreateFixture();
            var extra = new ViewModelHierarchy<LotusTreeNodeObservable>(new LotusTreeNodeObservable("Extra"), null);

            Assert.Equal(0, fixture.Child1.GetIndexViewModel());
            fixture.Child2.MoveViewModel(0);
            Assert.Equal(["Child2", "Child1"], GetChildNames(fixture.Root));
            Assert.Equal(0, fixture.Child2.GetIndexViewModel());

            fixture.Root.AddViewModel(extra);
            Assert.Same(fixture.Root, extra.IParent);
            Assert.Equal(1, extra.Level);
            Assert.Same(fixture.Collection, extra.IOwner);

            fixture.Root.RemoveViewModel(extra);
            Assert.Null(extra.IParent);

            var inserted = new ViewModelHierarchy<LotusTreeNodeObservable>(new LotusTreeNodeObservable("Inserted"), null);
            fixture.Root.InsertViewModel(inserted, 0);
            Assert.Equal("Inserted", fixture.Root[0]!.Name);

            fixture.Root.ClearAndAddViewModels([fixture.Child2]);
            Assert.Equal(["Child2"], GetChildNames(fixture.Root));
            Assert.Same(fixture.Root, fixture.Child2.IParent);
        }

        [Fact]
        public void AddViewModel_ShouldRejectCycles()
        {
            var fixture = CreateFixture();

            Assert.Throws<InvalidOperationException>(() => fixture.GrandChild.AddViewModel(fixture.Root));
            Assert.Throws<ArgumentNullException>(() => ((ILotusViewModelHierarchy)null!).ExpandAll());
        }

        [Fact]
        public void UpdateParentsAndOrder_ShouldRestoreLinksAndModelOrder()
        {
            var fixture = CreateFixture();
            fixture.Child1.IParent = null;
            fixture.Child1.Level = 0;
            fixture.GrandChild.Model.Order = -1;

            fixture.Root.UpdateParentsDescendants();
            fixture.Root.UpdateOrderDescendants();

            Assert.Same(fixture.Root, fixture.Child1.IParent);
            Assert.Equal(1, fixture.Child1.Level);
            Assert.Equal(0, fixture.Child1.Model.Order);
            Assert.Equal(1, fixture.Child2.Model.Order);
            Assert.Equal(0, fixture.GrandChild.Model.Order);
        }

        [Fact]
        public void SortChildsAndDescendants_ShouldOrderByModelOrder()
        {
            var fixture = CreateFixture();
            fixture.Child1.Model.Order = 5;
            fixture.Child2.Model.Order = 1;

            fixture.Root.SortDescendants();

            Assert.Equal(["Child2", "Child1"], GetChildNames(fixture.Root));
            Assert.True(XViewModelHierarchyExtension.CompareByOrder.Compare(fixture.Child2, fixture.Child1) < 0);
        }

        private static Fixture CreateFixture()
        {
            var grandModel = new LotusTreeNodeObservable("Grand");
            var child1Model = new LotusTreeNodeObservable("Child1");
            var child2Model = new LotusTreeNodeObservable("Child2");
            var rootModel = new LotusTreeNodeObservable("Root");
            child1Model.AddTreeNode(grandModel);
            rootModel.AddTreeNode(child1Model);
            rootModel.AddTreeNode(child2Model);

            var collection = new ViewModelHierarchyTests.TreeHierarchyCollection(rootModel);
            var root = (ViewModelHierarchy<LotusTreeNodeObservable>)collection[0]!;
            var child1 = (ViewModelHierarchy<LotusTreeNodeObservable>)root.IViewModels[0]!;
            var child2 = (ViewModelHierarchy<LotusTreeNodeObservable>)root.IViewModels[1]!;
            var grandChild = (ViewModelHierarchy<LotusTreeNodeObservable>)child1.IViewModels[0]!;
            return new Fixture(collection, root, child1, child2, grandChild);
        }

        private static List<string> GetChildNames(ViewModelHierarchy<LotusTreeNodeObservable> node)
        {
            var names = new List<string>(node.Count);
            for (var i = 0; i < node.Count; i++)
            {
                names.Add(node[i]!.Name);
            }

            return names;
        }

        private sealed record Fixture(
            ViewModelHierarchyTests.TreeHierarchyCollection Collection,
            ViewModelHierarchy<LotusTreeNodeObservable> Root,
            ViewModelHierarchy<LotusTreeNodeObservable> Child1,
            ViewModelHierarchy<LotusTreeNodeObservable> Child2,
            ViewModelHierarchy<LotusTreeNodeObservable> GrandChild);
    }
}
