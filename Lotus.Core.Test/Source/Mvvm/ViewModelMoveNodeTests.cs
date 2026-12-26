using System.Collections.Generic;

namespace Lotus.Core.Mvvm
{
    /// <summary>
    /// Тесты метода <see cref="CollectionViewModelHierarchy{TViewModelHierarchy, TModel}.MoveNode"/>.
    /// </summary>
    public class ViewModelMoveNodeTests
    {
        /// <summary>
        /// Тестовая модель узла иерархии.
        /// </summary>
        public sealed class TestNodeModel : List<TestNodeModel>, ILotusNameable, ILotusDuplicate<TestNodeModel>
        {
            public TestNodeModel(string name)
            {
                Name = name;
            }

            public string Name { get; set; }

            public TestNodeModel Duplicate(CParameters? parameters = null)
            {
                var clone = new TestNodeModel(Name);
                for (var i = 0; i < Count; i++)
                {
                    clone.Add(this[i].Duplicate(parameters));
                }

                return clone;
            }

            public override string ToString() => Name;
        }

        /// <summary>
        /// Тестовая модель без поддержки дублирования.
        /// </summary>
        public sealed class TestNodeModelWithoutDuplicate : List<TestNodeModelWithoutDuplicate>, ILotusNameable
        {
            public TestNodeModelWithoutDuplicate(string name)
            {
                Name = name;
            }

            public string Name { get; set; }

            public override string ToString() => Name;
        }

        /// <summary>
        /// Тестовый элемент ViewModel, разрешающий перенос узлов.
        /// </summary>
        public sealed class TestHierarchyViewModel : ViewModelHierarchy<TestNodeModel>
        {
            public TestHierarchyViewModel(TestNodeModel model, ILotusViewModelHierarchy? parentItem)
                : base(model, parentItem)
            {
            }

            public override ILotusViewModelHierarchy CreateViewModelHierarchy(object model, ILotusViewModelHierarchy? parent)
            {
                return new TestHierarchyViewModel((TestNodeModel)model, parent);
            }

            public override bool IsSupportViewModel(ILotusViewModelHierarchy viewModel) => true;

            public override bool CanAcceptChildViewModel(ILotusViewModelHierarchy viewModel) => true;
        }

        /// <summary>
        /// Тестовая коллекция иерархических ViewModel.
        /// </summary>
        public sealed class TestHierarchyCollection : CollectionViewModelHierarchy<TestHierarchyViewModel, TestNodeModel>
        {
            public TestHierarchyCollection(List<TestNodeModel> source)
                : base("Test", source)
            {
            }

            public override ILotusViewModelHierarchy CreateViewModelHierarchy(object model, ILotusViewModelHierarchy? parent)
            {
                return new TestHierarchyViewModel((TestNodeModel)model, parent);
            }
        }

        /// <summary>
        /// Коллекция с моделью без дублирования.
        /// </summary>
        public sealed class TestHierarchyCollectionWithoutDuplicate
            : CollectionViewModelHierarchy<ViewModelHierarchy<TestNodeModelWithoutDuplicate>, TestNodeModelWithoutDuplicate>
        {
            public TestHierarchyCollectionWithoutDuplicate(List<TestNodeModelWithoutDuplicate> source)
                : base("Test", source)
            {
            }

            public override ILotusViewModelHierarchy CreateViewModelHierarchy(object model, ILotusViewModelHierarchy? parent)
            {
                return new AcceptingViewModelWithoutDuplicate((TestNodeModelWithoutDuplicate)model, parent);
            }
        }

        private sealed class AcceptingViewModelWithoutDuplicate : ViewModelHierarchy<TestNodeModelWithoutDuplicate>
        {
            public AcceptingViewModelWithoutDuplicate(TestNodeModelWithoutDuplicate model, ILotusViewModelHierarchy? parentItem)
                : base(model, parentItem)
            {
            }

            public override bool IsSupportViewModel(ILotusViewModelHierarchy viewModel) => true;

            public override bool CanAcceptChildViewModel(ILotusViewModelHierarchy viewModel) => true;
        }

        [Fact]
        public void MoveNode_ReturnsFalse_WhenTargetOrPositionIsNull()
        {
            var fixture = CreateFixture();

            Assert.False(fixture.Collection.MoveNode(fixture.B, null, TTreeViewNodeDropPosition.Before));
            Assert.False(fixture.Collection.MoveNode(fixture.B, fixture.A, null));
        }

        [Fact]
        public void MoveNode_ReturnsFalse_WhenSourceEqualsTarget()
        {
            var fixture = CreateFixture();

            Assert.False(fixture.Collection.MoveNode(fixture.A, fixture.A, TTreeViewNodeDropPosition.Into));
            Assert.Equal(3, fixture.Collection.Count);
        }

        [Fact]
        public void MoveNode_ReturnsFalse_WhenTargetIsDescendantOfSource()
        {
            var fixture = CreateFixture();

            Assert.False(fixture.Collection.MoveNode(fixture.A, fixture.A1, TTreeViewNodeDropPosition.Into));
            Assert.Same(fixture.A, fixture.Collection[0]);
            Assert.Same(fixture.A1, fixture.A.IViewModels[0]);
        }

        [Fact]
        public void MoveNode_ReturnsFalse_WhenTargetDoesNotAcceptDrop()
        {
            var roots = CreateDefaultRoots();
            var collection = new CollectionViewModelHierarchy<ViewModelHierarchy<TestNodeModel>, TestNodeModel>("Default", roots);
            var nodeA = (ViewModelHierarchy<TestNodeModel>)collection[0]!;
            var nodeB = (ViewModelHierarchy<TestNodeModel>)collection[1]!;

            Assert.False(collection.MoveNode(nodeB, nodeA, TTreeViewNodeDropPosition.Into));
            Assert.False(collection.MoveNode(nodeB, nodeA, TTreeViewNodeDropPosition.Before));
            Assert.Equal(3, collection.Count);
        }

        [Fact]
        public void MoveNode_MovesSiblingBeforeTarget()
        {
            var fixture = CreateFixture();

            var result = fixture.Collection.MoveNode(fixture.C, fixture.A, TTreeViewNodeDropPosition.Before);

            Assert.True(result);
            Assert.Equal(["C", "A", "B"], GetRootNames(fixture.Collection));
            Assert.Equal(["C", "A", "B"], GetModelNames(fixture.Roots));
            Assert.Null(fixture.C.IParent);
            Assert.Equal(0, fixture.C.Level);
        }

        [Fact]
        public void MoveNode_MovesSiblingAfterTarget()
        {
            var fixture = CreateFixture();

            var result = fixture.Collection.MoveNode(fixture.A, fixture.C, TTreeViewNodeDropPosition.After);

            Assert.True(result);
            Assert.Equal(["B", "C", "A"], GetRootNames(fixture.Collection));
            Assert.Equal(["B", "C", "A"], GetModelNames(fixture.Roots));
            Assert.Same(fixture.A1.IParent, fixture.A);
            Assert.Equal(1, fixture.A1.Level);
            Assert.Equal(2, fixture.A11.Level);
        }

        [Fact]
        public void MoveNode_MovesNodeIntoTargetAndUpdatesSubtree()
        {
            var fixture = CreateFixture();

            var result = fixture.Collection.MoveNode(fixture.A, fixture.B, TTreeViewNodeDropPosition.Into);

            Assert.True(result);
            Assert.Equal(["B", "C"], GetRootNames(fixture.Collection));
            Assert.Equal(["B", "C"], GetModelNames(fixture.Roots));
            Assert.Same(fixture.B, fixture.A.IParent);
            Assert.Equal(1, fixture.A.Level);
            Assert.Equal(2, fixture.A1.Level);
            Assert.Equal(3, fixture.A11.Level);
            Assert.True(fixture.B.IsExpanded);
            Assert.Contains(fixture.A.Model, fixture.B.Model);
            Assert.DoesNotContain(fixture.A.Model, fixture.Roots);
        }

        [Fact]
        public void MoveNode_MovesChildToRoot()
        {
            var fixture = CreateFixture();

            var result = fixture.Collection.MoveNode(fixture.A1, fixture.B, TTreeViewNodeDropPosition.After);

            Assert.True(result);
            Assert.Equal(["A", "B", "A1", "C"], GetRootNames(fixture.Collection));
            Assert.Equal(["A", "B", "A1", "C"], GetModelNames(fixture.Roots));
            Assert.Null(fixture.A1.IParent);
            Assert.Equal(0, fixture.A1.Level);
            Assert.Equal(1, fixture.A11.Level);
            Assert.Empty(fixture.A.Model);
            Assert.Equal(0, fixture.A.CountViewModels);
        }

        [Fact]
        public void MoveNode_ReordersNodesInsideSameParent()
        {
            var fixture = CreateFixture();
            fixture.Collection.MoveNode(fixture.C, fixture.A, TTreeViewNodeDropPosition.Into);
            var childC = fixture.C;

            var result = fixture.Collection.MoveNode(fixture.A1, childC, TTreeViewNodeDropPosition.Before);

            Assert.True(result);
            Assert.Equal(["A1", "C"], GetChildNames(fixture.A));
            Assert.Equal(["A1", "C"], GetModelNames(fixture.A.Model));
            Assert.Same(fixture.A, fixture.A1.IParent);
            Assert.Same(fixture.A, childC.IParent);
        }

        [Fact]
        public void MoveNode_CopiesNodeWithoutRemovingSource()
        {
            var fixture = CreateFixture();

            var result = fixture.Collection.MoveNode(fixture.A, fixture.B, TTreeViewNodeDropPosition.Into, isCopy: true);

            Assert.True(result);
            Assert.Equal(["A", "B", "C"], GetRootNames(fixture.Collection));
            Assert.Equal(["A", "B", "C"], GetModelNames(fixture.Roots));
            Assert.Equal(1, fixture.B.CountViewModels);
            var copied = (TestHierarchyViewModel)fixture.B.IViewModels[0]!;
            Assert.NotSame(fixture.A, copied);
            Assert.NotSame(fixture.A.Model, copied.Model);
            Assert.Equal("A", copied.Name);
            Assert.Equal(1, copied.Level);
            Assert.Equal(1, copied.CountViewModels);
            Assert.Equal("A1", copied[0]!.Name);
            Assert.Same(fixture.A, fixture.Collection[0]);
        }

        [Fact]
        public void MoveNode_ReturnsFalse_WhenCopyIsRequestedForNonDuplicatableModel()
        {
            var roots = new List<TestNodeModelWithoutDuplicate>
            {
                new("A"),
                new("B")
            };
            var collection = new TestHierarchyCollectionWithoutDuplicate(roots);
            var nodeA = collection[0]!;
            var nodeB = collection[1]!;

            var result = collection.MoveNode(nodeA, nodeB, TTreeViewNodeDropPosition.Into, isCopy: true);

            Assert.False(result);
            Assert.Equal(2, collection.Count);
            Assert.Equal(0, nodeB.CountViewModels);
        }

        [Fact]
        public void OnNodeDropped_MovesNodeUsingEventArgs()
        {
            var fixture = CreateFixture();
            var args = new TreeViewNodeDragEventArgs(
                source: fixture.C,
                target: fixture.A,
                position: TTreeViewNodeDropPosition.Before);

            fixture.Collection.OnNodeDropped(null, args);

            Assert.Equal(["C", "A", "B"], GetRootNames(fixture.Collection));
        }

        private static Fixture CreateFixture()
        {
            var roots = CreateDefaultRoots();
            var collection = new TestHierarchyCollection(roots);
            var nodeA = collection[0]!;
            var nodeB = collection[1]!;
            var nodeC = collection[2]!;
            var nodeA1 = (TestHierarchyViewModel)nodeA.IViewModels[0]!;
            var nodeA11 = (TestHierarchyViewModel)nodeA1.IViewModels[0]!;

            return new Fixture(roots, collection, nodeA, nodeB, nodeC, nodeA1, nodeA11);
        }

        private static List<TestNodeModel> CreateDefaultRoots()
        {
            var nodeA11 = new TestNodeModel("A11");
            var nodeA1 = new TestNodeModel("A1") { nodeA11 };
            var nodeA = new TestNodeModel("A") { nodeA1 };
            var nodeB = new TestNodeModel("B");
            var nodeC = new TestNodeModel("C");
            return [nodeA, nodeB, nodeC];
        }

        private static List<string> GetRootNames(TestHierarchyCollection collection)
        {
            var names = new List<string>(collection.Count);
            for (var i = 0; i < collection.Count; i++)
            {
                names.Add(collection[i]!.Name);
            }

            return names;
        }

        private static List<string> GetChildNames(TestHierarchyViewModel node)
        {
            var names = new List<string>(node.Count);
            for (var i = 0; i < node.Count; i++)
            {
                names.Add(node[i]!.Name);
            }

            return names;
        }

        private static List<string> GetModelNames(IList<TestNodeModel> models)
        {
            var names = new List<string>(models.Count);
            for (var i = 0; i < models.Count; i++)
            {
                names.Add(models[i].Name);
            }

            return names;
        }

        private sealed record Fixture(
            List<TestNodeModel> Roots,
            TestHierarchyCollection Collection,
            TestHierarchyViewModel A,
            TestHierarchyViewModel B,
            TestHierarchyViewModel C,
            TestHierarchyViewModel A1,
            TestHierarchyViewModel A11);
    }
}
