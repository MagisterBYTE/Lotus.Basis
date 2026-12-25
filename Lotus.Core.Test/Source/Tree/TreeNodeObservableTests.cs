using System;
using System.Collections.Generic;

namespace Lotus.Core.Tree
{
    /// <summary>
    /// Тесты наблюдаемого узла дерева <see cref="LotusTreeNodeObservable"/>.
    /// </summary>
    public class TreeNodeObservableTests
    {
        [Fact]
        public void Constructor_ShouldInitializeProperties()
        {
            var node = new LotusTreeNodeObservable();

            Assert.NotEqual(Guid.Empty, node.Id);
            Assert.Equal(Guid.Empty, node.ParentId);
            Assert.Empty(node.Name);
            Assert.Empty(node.TextNode);
            Assert.False(node.IsSelected);
            Assert.False(node.IsExpanded);
            Assert.Equal(false, node.IsChecked);
            Assert.Equal(-1, node.Order);
            Assert.Null(node.IParentTreeNode);
            Assert.NotNull(node.IChildNodes);
            Assert.Empty(node.IChildNodes);
            Assert.NotNull(node.Attributes);
            Assert.Empty(node.Attributes);
        }

        [Fact]
        public void Constructor_WithName_ShouldSetNameAndTextNode()
        {
            var node = new LotusTreeNodeObservable("Root");

            Assert.Equal("Root", node.Name);
            Assert.Equal("Root", node.TextNode);
            Assert.Equal("Root", node.ToString());
        }

        [Fact]
        public void Name_And_TextNode_ShouldStayInSync()
        {
            var node = new LotusTreeNodeObservable();
            var changedProperties = new List<string>();
            node.PropertyChanged += (_, e) => changedProperties.Add(e.PropertyName!);

            node.Name = "Alpha";
            Assert.Equal("Alpha", node.TextNode);

            node.TextNode = "Beta";
            Assert.Equal("Beta", node.Name);

            node.Name = null!;
            Assert.Equal(string.Empty, node.Name);
            Assert.Contains(nameof(LotusTreeNodeObservable.Name), changedProperties);
            Assert.Contains(nameof(LotusTreeNodeObservable.TextNode), changedProperties);
        }

        [Fact]
        public void PropertyChanges_ShouldRaisePropertyChanged()
        {
            var node = new LotusTreeNodeObservable();
            var changedProperties = new List<string>();
            node.PropertyChanged += (_, e) => changedProperties.Add(e.PropertyName!);

            node.Id = Guid.NewGuid();
            node.TextNode = "Test";
            node.IsSelected = true;
            node.IsExpanded = true;
            node.IsChecked = true;
            node.Order = 1;

            Assert.Contains(nameof(LotusTreeNodeObservable.Id), changedProperties);
            Assert.Contains(nameof(LotusTreeNodeObservable.TextNode), changedProperties);
            Assert.Contains(nameof(LotusTreeNodeObservable.IsSelected), changedProperties);
            Assert.Contains(nameof(LotusTreeNodeObservable.IsExpanded), changedProperties);
            Assert.Contains(nameof(LotusTreeNodeObservable.IsChecked), changedProperties);
            Assert.Contains(nameof(LotusTreeNodeObservable.Order), changedProperties);
        }

        [Fact]
        public void ParentAssignment_ShouldUpdateParentId()
        {
            var parent = new LotusTreeNodeObservable();
            var child = new LotusTreeNodeObservable();
            var changedProperties = new List<string>();
            child.PropertyChanged += (_, e) => changedProperties.Add(e.PropertyName!);

            child.IParentTreeNode = parent;

            Assert.Same(parent, child.IParentTreeNode);
            Assert.Equal(parent.Id, child.ParentId);
            Assert.Contains(nameof(LotusTreeNodeObservable.IParentTreeNode), changedProperties);
            Assert.Contains(nameof(LotusTreeNodeObservable.ParentId), changedProperties);

            child.IParentTreeNode = null;
            Assert.Equal(Guid.Empty, child.ParentId);
        }

        [Fact]
        public void ChildCollection_ShouldMaintainParentLinksOnAddRemoveClearAndReplace()
        {
            var parent = new LotusTreeNodeObservable();
            var child1 = new LotusTreeNodeObservable("C1");
            var child2 = new LotusTreeNodeObservable("C2");
            var replacement = new LotusTreeNodeObservable("C3");

            parent.ChildNodes.Add(child1);
            parent.ChildNodes.Add(child2);

            Assert.Same(parent, child1.IParentTreeNode);
            Assert.Same(parent, child2.IParentTreeNode);
            Assert.Equal(parent.Id, child1.ParentId);

            parent.ChildNodes[0] = replacement;
            Assert.Null(child1.IParentTreeNode);
            Assert.Same(parent, replacement.IParentTreeNode);

            parent.ChildNodes.Remove(child2);
            Assert.Null(child2.IParentTreeNode);

            parent.ChildNodes.Clear();
            Assert.Null(replacement.IParentTreeNode);
            Assert.Empty(parent.ChildNodes);
        }

        [Fact]
        public void ChildCollection_ShouldRejectNullAndCyclicInsert()
        {
            var root = new LotusTreeNodeObservable("Root");
            var child = new LotusTreeNodeObservable("Child");
            root.ChildNodes.Add(child);

            Assert.Throws<ArgumentNullException>(() => root.ChildNodes.Add(null!));
            Assert.Throws<InvalidOperationException>(() => child.ChildNodes.Add(root));
            Assert.Throws<InvalidOperationException>(() => root.ChildNodes.Add(root));
        }

        [Fact]
        public void CheckOne_ShouldReturnTrueWhenPredicateMatches()
        {
            var node = new LotusTreeNodeObservable { Id = Guid.NewGuid() };
            var child = new LotusTreeNodeObservable { Id = Guid.NewGuid() };
            node.ChildNodes.Add(child);

            Assert.True(node.CheckOne(n => n is ILotusTreeNode<Guid> identified && identified.Id == node.Id));
            Assert.True(node.CheckOne(n => n is ILotusTreeNode<Guid> identified && identified.Id == child.Id));
            Assert.False(node.CheckOne(n => n is ILotusTreeNode<Guid> identified && identified.Id == Guid.NewGuid()));
            Assert.Throws<ArgumentNullException>(() => node.CheckOne(null!));
        }

        [Fact]
        public void UpdateParentsCheckedStatus_ShouldUpdateParentCheckedState()
        {
            var parent = new LotusTreeNodeObservable();
            var child1 = new LotusTreeNodeObservable();
            var child2 = new LotusTreeNodeObservable();
            parent.ChildNodes.Add(child1);
            parent.ChildNodes.Add(child2);

            child1.IsChecked = true;
            child2.IsChecked = true;

            Assert.Equal(true, parent.IsChecked);
        }

        [Fact]
        public void UpdateParentsCheckedStatus_ShouldSetIndeterminateAndUnchecked()
        {
            var parent = new LotusTreeNodeObservable();
            var child1 = new LotusTreeNodeObservable();
            var child2 = new LotusTreeNodeObservable();
            parent.ChildNodes.Add(child1);
            parent.ChildNodes.Add(child2);

            child1.IsChecked = true;
            child2.IsChecked = false;
            Assert.Null(parent.IsChecked);

            child1.IsChecked = false;
            Assert.Equal(false, parent.IsChecked);
        }

        [Fact]
        public void UpdateChildsCheckedStatus_ShouldUpdateChildrenCheckedState()
        {
            var parent = new LotusTreeNodeObservable();
            var child1 = new LotusTreeNodeObservable();
            var child2 = new LotusTreeNodeObservable();
            var grandChild = new LotusTreeNodeObservable();
            parent.ChildNodes.Add(child1);
            parent.ChildNodes.Add(child2);
            child1.ChildNodes.Add(grandChild);

            parent.IsChecked = true;

            Assert.Equal(true, child1.IsChecked);
            Assert.Equal(true, child2.IsChecked);
            Assert.Equal(true, grandChild.IsChecked);

            parent.IsChecked = false;
            Assert.Equal(false, grandChild.IsChecked);
        }

        [Fact]
        public void SetCheckedStatus_ShouldNotCascade()
        {
            var parent = new LotusTreeNodeObservable();
            var child = new LotusTreeNodeObservable();
            parent.ChildNodes.Add(child);

            parent.SetCheckedStatus(true);

            Assert.Equal(true, parent.IsChecked);
            Assert.Equal(false, child.IsChecked);
        }

        [Fact]
        public void Attributes_ShouldStoreAndRetrieveValues()
        {
            var node = new LotusTreeNodeObservable();
            const string key = "test";
            const int value = 42;

            node.SetCustomAttributeInt(key, value);
            var result = node.GetCustomAttributeInt(key);

            Assert.Equal(value, result);
            Assert.Equal(-1, node.GetCustomAttributeInt("missing"));
        }
    }
}
