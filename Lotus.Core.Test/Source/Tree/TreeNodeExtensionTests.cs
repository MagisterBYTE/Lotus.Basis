using System;
using System.Collections.Generic;
using System.Linq;

namespace Lotus.Core.Tree
{
    /// <summary>
    /// Тесты методов расширения <see cref="XTreeNodeExtension"/>.
    /// </summary>
    public class TreeNodeExtensionTests
    {
        [Fact]
        public void ExpandAll_ShouldSetIsExpandedTrueForAllNodes()
        {
            var (root, child1, child2, grandChild) = CreateTree();

            root.ExpandAll();

            Assert.True(root.IsExpanded);
            Assert.True(child1.IsExpanded);
            Assert.True(child2.IsExpanded);
            Assert.True(grandChild.IsExpanded);
        }

        [Fact]
        public void CollapseAll_ShouldSetIsExpandedFalseForAllNodes()
        {
            var (root, child1, child2, grandChild) = CreateTree();
            root.IsExpanded = true;
            child1.IsExpanded = true;
            child2.IsExpanded = true;
            grandChild.IsExpanded = true;

            root.CollapseAll();

            Assert.False(root.IsExpanded);
            Assert.False(child1.IsExpanded);
            Assert.False(child2.IsExpanded);
            Assert.False(grandChild.IsExpanded);
        }

        [Fact]
        public void CheckAll_ShouldSetIsCheckedTrueForAllNodes()
        {
            var (root, child1, child2, grandChild) = CreateTree();

            root.CheckAll();

            Assert.Equal(true, root.IsChecked);
            Assert.Equal(true, child1.IsChecked);
            Assert.Equal(true, child2.IsChecked);
            Assert.Equal(true, grandChild.IsChecked);
        }

        [Fact]
        public void UncheckAll_ShouldSetIsCheckedFalseForAllNodes()
        {
            var (root, child1, child2, grandChild) = CreateTree();
            root.CheckAll();

            root.UncheckAll();

            Assert.Equal(false, root.IsChecked);
            Assert.Equal(false, child1.IsChecked);
            Assert.Equal(false, child2.IsChecked);
            Assert.Equal(false, grandChild.IsChecked);
        }

        [Fact]
        public void UpdateParentsCheck_ShouldPropagateIndeterminateState()
        {
            var (root, child1, child2, grandChild) = CreateTree();
            grandChild.SetCheckedStatus(true);
            child1.SetCheckedStatus(null);
            child2.SetCheckedStatus(false);
            root.SetCheckedStatus(false);

            grandChild.UpdateParentsCheck();

            Assert.Equal(true, child1.IsChecked);
            Assert.Null(root.IsChecked);
        }

        [Fact]
        public void ToFlatListDescendants_ShouldReturnAllDescendantsInPreOrder()
        {
            var (root, child1, child2, grandChild) = CreateTree();

            var flatList = root.ToFlatListDescendants<LotusTreeNodeObservable>();

            Assert.Equal([child1, grandChild, child2], flatList);
        }

        [Fact]
        public void ToFlatListSelfAndDescendants_ShouldIncludeRoot()
        {
            var (root, child1, child2, grandChild) = CreateTree();

            var flatList = root.ToFlatListSelfAndDescendants<LotusTreeNodeObservable>();

            Assert.Equal([root, child1, grandChild, child2], flatList);
        }

        [Fact]
        public void FindDescendants_ShouldFindMatchingNode()
        {
            var (root, _, _, grandChild) = CreateTree();
            var targetId = grandChild.Id;

            var foundNode = root.FindDescendants(n => n is ILotusTreeNode<Guid> identified && identified.Id == targetId);

            Assert.Equal(grandChild, foundNode);
            Assert.Equal(root, root.FindDescendants(_ => true));
            Assert.Null(root.FindDescendants(_ => false));
        }

        [Fact]
        public void FindAncestors_ShouldFindMatchingNode()
        {
            var (root, _, _, grandChild) = CreateTree();
            var targetId = root.Id;

            var foundNode = grandChild.FindAncestors(n => n is ILotusTreeNode<Guid> identified && identified.Id == targetId);

            Assert.Equal(root, foundNode);
            Assert.Equal(grandChild, grandChild.FindAncestors(n => ReferenceEquals(n, grandChild)));
        }

        [Fact]
        public void VisitDescendantsAndAncestors_ShouldWalkHierarchy()
        {
            var (root, child1, child2, grandChild) = CreateTree();
            var descendants = new List<ILotusTreeNode>();
            var ancestors = new List<ILotusTreeNode>();

            root.VisitDescendants(descendants.Add);
            grandChild.VisitAncestors(ancestors.Add);

            Assert.Equal([child1, grandChild, child2], descendants);
            Assert.Equal([grandChild, child1, root], ancestors);
        }

        [Fact]
        public void UpdateOrderDescendants_ShouldSetOrderForAllNodes()
        {
            var (root, child1, child2, grandChild) = CreateTree();

            root.UpdateOrderDescendants();

            Assert.Equal(0, child1.Order);
            Assert.Equal(1, child2.Order);
            Assert.Equal(0, grandChild.Order);
        }

        [Fact]
        public void AddInsertRemoveAndMove_ShouldKeepParentLinksAndOrder()
        {
            var parent = new LotusTreeNodeObservable("Parent");
            var child1 = new LotusTreeNodeObservable("C1");
            var child2 = new LotusTreeNodeObservable("C2");
            var child3 = new LotusTreeNodeObservable("C3");

            parent.AddTreeNode(child1);
            parent.AddTreeNode(child3);
            parent.InsertTreeNode(child2, 1);

            Assert.Equal([child1, child2, child3], parent.ChildNodes);
            Assert.Equal(1, child2.GetIndexTreeNode());
            Assert.Same(parent, child2.IParentTreeNode);

            child1.MoveTreeNode(2);
            Assert.Equal([child2, child1, child3], parent.ChildNodes);
            Assert.Equal(1, child1.GetIndexTreeNode());

            child3.MoveTreeNode(0);
            Assert.Equal([child3, child2, child1], parent.ChildNodes);

            parent.RemoveTreeNode(child3);
            Assert.Null(child3.IParentTreeNode);
            Assert.Equal([child2, child1], parent.ChildNodes);

            parent.RemoveTreeNodes([child2, child1]);
            Assert.Empty(parent.ChildNodes);
            Assert.Null(child1.IParentTreeNode);
        }

        [Fact]
        public void AddTreeNodesAndClearAndAdd_ShouldReplaceChildren()
        {
            var parent = new LotusTreeNodeObservable("Parent");
            var oldChild = new LotusTreeNodeObservable("Old");
            var newChild1 = new LotusTreeNodeObservable("N1");
            var newChild2 = new LotusTreeNodeObservable("N2");
            parent.AddTreeNode(oldChild);

            parent.AddTreeNodes([newChild1]);
            Assert.Equal(2, parent.ChildNodes.Count);

            parent.ClearAndAddTreeNodes([newChild2]);

            Assert.Equal([newChild2], parent.ChildNodes);
            Assert.Null(oldChild.IParentTreeNode);
            Assert.Null(newChild1.IParentTreeNode);
            Assert.Same(parent, newChild2.IParentTreeNode);
        }

        [Fact]
        public void IsAncestorOfAndAddTreeNode_ShouldDetectCycles()
        {
            var (root, child1, _, grandChild) = CreateTree();

            Assert.True(root.IsAncestorOf(grandChild));
            Assert.True(root.IsAncestorOf(root));
            Assert.False(grandChild.IsAncestorOf(root));
            Assert.Throws<InvalidOperationException>(() => grandChild.AddTreeNode(root));
            Assert.Throws<InvalidOperationException>(() => child1.InsertTreeNode(root, 0));
        }

        [Fact]
        public void UpdateParentsDescendants_ShouldRestoreBrokenParentLinks()
        {
            var (root, child1, child2, grandChild) = CreateTree();
            child1.IParentTreeNode = null;
            child2.IParentTreeNode = null;
            grandChild.IParentTreeNode = null;

            root.UpdateParentsDescendants();

            Assert.Same(root, child1.IParentTreeNode);
            Assert.Same(root, child2.IParentTreeNode);
            Assert.Same(child1, grandChild.IParentTreeNode);
        }

        [Fact]
        public void SortChildsAndSortDescendants_ShouldOrderByOrderProperty()
        {
            var parent = new LotusTreeNodeObservable();
            var child1 = new LotusTreeNodeObservable("C1") { Order = 3 };
            var child2 = new LotusTreeNodeObservable("C2") { Order = 1 };
            var child3 = new LotusTreeNodeObservable("C3") { Order = 2 };
            var nestedHigh = new LotusTreeNodeObservable("N2") { Order = 5 };
            var nestedLow = new LotusTreeNodeObservable("N1") { Order = 0 };
            parent.AddTreeNode(child1);
            parent.AddTreeNode(child2);
            parent.AddTreeNode(child3);
            child1.AddTreeNode(nestedHigh);
            child1.AddTreeNode(nestedLow);

            parent.SortDescendants();

            Assert.Equal([child2, child3, child1], parent.ChildNodes);
            Assert.Equal([nestedLow, nestedHigh], child1.ChildNodes);
        }

        [Fact]
        public void CompareByOrder_ShouldCompareNodesAndNulls()
        {
            var node1 = new LotusTreeNodeObservable { Order = 1 };
            var node2 = new LotusTreeNodeObservable { Order = 2 };
            var comparer = XTreeNodeExtension.CompareByOrder;

            Assert.IsType<XTreeNodeExtension.TreeNodeOrderComparer>(comparer);
            Assert.True(comparer.Compare(node1, node2) < 0);
            Assert.True(comparer.Compare(node2, node1) > 0);
            Assert.Equal(0, comparer.Compare(node1, node1));
            Assert.True(comparer.Compare(null, node1) < 0);
            Assert.Equal(0, comparer.Compare((object?)null, null));
        }

        [Fact]
        public void ExtensionMethods_ShouldThrowOnNullArguments()
        {
            ILotusTreeNodeState? node = null;

            Assert.Throws<ArgumentNullException>(() => node!.ExpandAll());
            Assert.Throws<ArgumentNullException>(() => ((ILotusTreeNode)null!).AddTreeNode(new LotusTreeNodeObservable()));
            Assert.Throws<ArgumentNullException>(() => new LotusTreeNodeObservable().FindDescendants(null!));
        }

        private static (LotusTreeNodeObservable Root, LotusTreeNodeObservable Child1, LotusTreeNodeObservable Child2, LotusTreeNodeObservable GrandChild) CreateTree()
        {
            var root = new LotusTreeNodeObservable("Root") { Id = Guid.NewGuid() };
            var child1 = new LotusTreeNodeObservable("Child1") { Id = Guid.NewGuid() };
            var child2 = new LotusTreeNodeObservable("Child2") { Id = Guid.NewGuid() };
            var grandChild = new LotusTreeNodeObservable("Grand") { Id = Guid.NewGuid() };
            root.ChildNodes.Add(child1);
            root.ChildNodes.Add(child2);
            child1.ChildNodes.Add(grandChild);
            return (root, child1, child2, grandChild);
        }
    }
}
