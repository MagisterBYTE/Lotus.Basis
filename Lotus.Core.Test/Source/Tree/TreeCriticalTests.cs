using System;
using System.Collections.Generic;
using System.Linq;

namespace Lotus.Core.Tree
{
    /// <summary>
    /// Тесты критических сценариев подсистемы Tree: каскад флажков, сортировка и защита от циклов.
    /// </summary>
    public class TreeCriticalTests
    {
        [Fact]
        public void TreeNodeObservable_UpdateParentsCheckedStatus_ShouldMarkParentWhenAllChildrenChecked()
        {
            var grandParent = new LotusTreeNodeObservable { TextNode = "GrandParent" };
            var parent = new LotusTreeNodeObservable { TextNode = "Parent" };
            var child1 = new LotusTreeNodeObservable { TextNode = "Child1" };
            var child2 = new LotusTreeNodeObservable { TextNode = "Child2" };

            parent.AddTreeNode(child1);
            parent.AddTreeNode(child2);
            grandParent.AddTreeNode(parent);

            child1.IsChecked = true;
            child2.IsChecked = true;

            Assert.Equal(true, parent.IsChecked);
            Assert.Equal(true, grandParent.IsChecked);
        }

        [Fact]
        public void TreeNodeObservable_UpdateParentsCheckedStatus_WithPartiallyChecked_ShouldSetNull()
        {
            var parent = new LotusTreeNodeObservable { TextNode = "Parent" };
            var child1 = new LotusTreeNodeObservable { TextNode = "Child1" };
            var child2 = new LotusTreeNodeObservable { TextNode = "Child2" };

            parent.AddTreeNode(child1);
            parent.AddTreeNode(child2);

            child1.IsChecked = true;
            child2.IsChecked = false;

            Assert.Null(parent.IsChecked);
        }

        [Fact]
        public void TreeNodeObservable_UpdateParentsCheckedStatus_WithUnchecked_ShouldSetFalse()
        {
            var parent = new LotusTreeNodeObservable { TextNode = "Parent" };
            var child1 = new LotusTreeNodeObservable { TextNode = "Child1" };
            var child2 = new LotusTreeNodeObservable { TextNode = "Child2" };

            parent.AddTreeNode(child1);
            parent.AddTreeNode(child2);

            child1.IsChecked = true;
            child1.IsChecked = false;
            child2.IsChecked = false;

            Assert.Equal(false, parent.IsChecked);
        }

        [Fact]
        public void TreeNodeBuilder_ByFilter_ShouldCopyMatchedBranch()
        {
            var rootNode = new LotusTreeNodeObservable { TextNode = "Root" };
            var child1 = new LotusTreeNodeObservable { TextNode = "Child1" };
            var child2 = new LotusTreeNodeObservable { TextNode = "Child2" };
            rootNode.AddTreeNode(child1);
            rootNode.AddTreeNode(child2);

            var result = LotusTreeNodeBuilder.ByFilter(
                rootNode,
                node => node is LotusTreeNodeObservable observable && observable.TextNode != "Child2",
                node => new LotusTreeNodeObservable { TextNode = node.ToString() + "_Copy" });

            Assert.NotNull(result);
            Assert.Contains("Root", result!.ToString());
            Assert.Single(result.IChildNodes!);
            Assert.Contains("Child1", result.IChildNodes!.First().ToString());
        }

        [Fact]
        public void TreeNodeExtension_ClearAndAddTreeNodes_ShouldReplaceChildrenAndResetParents()
        {
            var parent = new LotusTreeNodeObservable();
            var child1 = new LotusTreeNodeObservable();
            var child2 = new LotusTreeNodeObservable();
            parent.AddTreeNode(child1);
            parent.AddTreeNode(child2);

            var replacement = new LotusTreeNodeObservable();
            parent.ClearAndAddTreeNodes([replacement]);

            Assert.Equal(1, parent.ChildNodes.Count);
            Assert.Same(replacement, parent.ChildNodes[0]);
            Assert.Null(child1.IParentTreeNode);
            Assert.Null(child2.IParentTreeNode);
            Assert.Same(parent, replacement.IParentTreeNode);
        }

        [Fact]
        public void TreeNodeExtension_SortChilds_ShouldUseCompareByOrder()
        {
            var parent = new LotusTreeNodeObservable();
            var child1 = new LotusTreeNodeObservable { Order = 3 };
            var child2 = new LotusTreeNodeObservable { Order = 1 };
            var child3 = new LotusTreeNodeObservable { Order = 2 };
            parent.AddTreeNode(child1);
            parent.AddTreeNode(child2);
            parent.AddTreeNode(child3);

            parent.SortChilds();

            Assert.Equal(1, parent.ChildNodes[0].Order);
            Assert.Equal(2, parent.ChildNodes[1].Order);
            Assert.Equal(3, parent.ChildNodes[2].Order);
        }

        [Fact]
        public void TreeNodeExtension_AddTreeNode_ShouldRejectAncestorCycle()
        {
            var root = new LotusTreeNodeObservable("Root");
            var child = new LotusTreeNodeObservable("Child");
            root.AddTreeNode(child);

            var exception = Assert.Throws<InvalidOperationException>(() => child.AddTreeNode(root));
            Assert.Contains("цикл", exception.Message, StringComparison.OrdinalIgnoreCase);
            Assert.Empty(child.ChildNodes);
        }
    }
}
