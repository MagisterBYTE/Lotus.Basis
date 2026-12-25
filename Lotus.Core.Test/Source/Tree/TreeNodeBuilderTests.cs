using System;
using System.Collections.Generic;
using System.Linq;

namespace Lotus.Core.Tree
{
    /// <summary>
    /// Тесты построения иерархии <see cref="LotusTreeNodeBuilder"/>.
    /// </summary>
    public class TreeNodeBuilderTests
    {
        [Fact]
        public void ByFilter_ShouldBuildTreeBasedOnFilter()
        {
            var root = new LotusTreeNodeObservable { Id = Guid.NewGuid() };
            var child1 = new LotusTreeNodeObservable { Id = Guid.NewGuid() };
            var child2 = new LotusTreeNodeObservable { Id = Guid.NewGuid() };
            root.ChildNodes.Add(child1);
            root.ChildNodes.Add(child2);

            Predicate<ILotusTreeNode> filter = n => GetId(n) == root.Id || GetId(n) == child1.Id;
            Converter<ILotusTreeNode, ILotusTreeNode?> transform = n => new LotusTreeNodeObservable { Id = GetId(n) };

            var result = LotusTreeNodeBuilder.ByFilter(root, filter, transform);

            Assert.NotNull(result);
            Assert.Equal(root.Id, GetId(result!));
            Assert.Equal(1, result!.IChildNodes?.Count());
            Assert.Equal(child1.Id, GetId(result.IChildNodes!.First()));
        }

        [Fact]
        public void ByFilter_ShouldKeepAncestorsOfMatchedDescendants()
        {
            var root = new LotusTreeNodeObservable("Root");
            var child = new LotusTreeNodeObservable("Child");
            var grandChild = new LotusTreeNodeObservable("Match");
            root.ChildNodes.Add(child);
            child.ChildNodes.Add(grandChild);

            var result = LotusTreeNodeBuilder.ByFilter(
                root,
                n => n is LotusTreeNodeObservable node && node.Name == "Match",
                n => new LotusTreeNodeObservable(((LotusTreeNodeObservable)n).Name));

            var filteredRoot = Assert.IsType<LotusTreeNodeObservable>(result);
            Assert.Equal("Root", filteredRoot.Name);
            var filteredChild = Assert.IsType<LotusTreeNodeObservable>(Assert.Single(filteredRoot.ChildNodes));
            Assert.Equal("Child", filteredChild.Name);
            var filteredGrandChild = Assert.IsType<LotusTreeNodeObservable>(Assert.Single(filteredChild.ChildNodes));
            Assert.Equal("Match", filteredGrandChild.Name);
            Assert.Same(result, filteredChild.IParentTreeNode);
            Assert.Same(filteredChild, filteredGrandChild.IParentTreeNode);
        }

        [Fact]
        public void ByFilter_ShouldReturnNullWhenNothingMatches()
        {
            var root = new LotusTreeNodeObservable("Root");
            root.ChildNodes.Add(new LotusTreeNodeObservable("Child"));

            var result = LotusTreeNodeBuilder.ByFilter(
                root,
                _ => false,
                n => new LotusTreeNodeObservable(((LotusTreeNodeObservable)n).Name));

            Assert.Null(result);
        }

        [Fact]
        public void ByFilter_ShouldThrowOnNullArguments()
        {
            var root = new LotusTreeNodeObservable();

            Assert.Throws<ArgumentNullException>(() => LotusTreeNodeBuilder.ByFilter(null!, _ => true, n => n));
            Assert.Throws<ArgumentNullException>(() => LotusTreeNodeBuilder.ByFilter(root, null!, n => n));
            Assert.Throws<ArgumentNullException>(() => LotusTreeNodeBuilder.ByFilter(root, _ => true, null!));
        }

        [Fact]
        public void ByFlatList_ShouldBuildHierarchyFromFlatList()
        {
            var root = new LotusTreeNodeObservable { Id = Guid.NewGuid() };
            var child1 = new LotusTreeNodeObservable { Id = Guid.NewGuid(), IParentTreeNode = root };
            var child2 = new LotusTreeNodeObservable { Id = Guid.NewGuid(), IParentTreeNode = root };
            var grandChild = new LotusTreeNodeObservable { Id = Guid.NewGuid(), IParentTreeNode = child1 };

            var flatList = new List<LotusTreeNodeObservable> { root, child1, child2, grandChild };

            LotusTreeNodeBuilder.ByFlatList(root, flatList);

            Assert.Equal(2, root.IChildNodes?.Count());
            Assert.Equal(1, child1.IChildNodes?.Count());
            Assert.Equal(grandChild, child1.IChildNodes?.First());
            Assert.Same(root, child1.IParentTreeNode);
            Assert.Same(child1, grandChild.IParentTreeNode);
        }

        [Fact]
        public void ByFlatList_ShouldUseParentIdAndTransform()
        {
            var root = new LotusTreeNodeObservable { Id = Guid.NewGuid(), Name = "Root" };
            var child = new LotusTreeNodeObservable
            {
                Id = Guid.NewGuid(),
                Name = "Child",
                ParentId = root.Id
            };

            LotusTreeNodeBuilder.ByFlatList(
                root,
                [child],
                n => new LotusTreeNodeObservable { Id = n.Id, Name = n is LotusTreeNodeObservable node ? node.Name + "_Copy" : string.Empty });

            var builtChild = Assert.IsType<LotusTreeNodeObservable>(Assert.Single(root.ChildNodes));
            Assert.Equal("Child_Copy", builtChild.Name);
            Assert.Same(root, builtChild.IParentTreeNode);
        }

        [Fact]
        public void ByFlatList_Generic_ShouldBuildHierarchyForCustomKey()
        {
            var root = new IntTreeNode(1);
            var child = new IntTreeNode(2) { ParentKey = 1 };
            var grandChild = new IntTreeNode(3) { ParentKey = 2 };

            LotusTreeNodeBuilder.ByFlatList(
                root,
                [root, child, grandChild],
                n => n.Id,
                n => n.ParentKey.HasValue ? (true, n.ParentKey.Value) : (false, 0));

            Assert.Same(child, Assert.Single(root.Children));
            Assert.Same(grandChild, Assert.Single(child.Children));
            Assert.Same(root, child.IParentTreeNode);
            Assert.Same(child, grandChild.IParentTreeNode);
        }

        private static Guid GetId(ILotusTreeNode node)
        {
            return node is ILotusTreeNode<Guid> identified ? identified.Id : Guid.Empty;
        }

        private sealed class IntTreeNode : ILotusTreeNode
        {
            public IntTreeNode(int id)
            {
                Id = id;
            }

            public int Id { get; }

            public int? ParentKey { get; set; }

            public int Order { get; set; }

            public ILotusTreeNode? IParentTreeNode { get; set; }

            public List<ILotusTreeNode> Children { get; } = [];

            public IEnumerable<ILotusTreeNode>? IChildNodes => Children;
        }
    }
}
