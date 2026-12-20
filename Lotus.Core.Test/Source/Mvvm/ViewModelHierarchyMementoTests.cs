using System.Collections.Generic;

namespace Lotus.Core.Mvvm
{
    /// <summary>
    /// Тесты снимка и восстановления иерархии <see cref="CollectionViewModelHierarchy{TViewModelHierarchy, TModel}"/>.
    /// </summary>
    public class ViewModelHierarchyMementoTests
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
        /// Тестовая модель с целочисленным идентификатором.
        /// </summary>
        public sealed class IdentifiedNodeModel : List<IdentifiedNodeModel>, ILotusNameable, ILotusIdentifierInt
        {
            public IdentifiedNodeModel(int id, string name)
            {
                Id = id;
                Name = name;
            }

            public int Id { get; set; }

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
        /// Коллекция идентифицируемых узлов.
        /// </summary>
        public sealed class IdentifiedHierarchyCollection
            : CollectionViewModelHierarchy<ViewModelHierarchy<IdentifiedNodeModel>, IdentifiedNodeModel>
        {
            public IdentifiedHierarchyCollection(List<IdentifiedNodeModel> source)
                : base("Identified", source)
            {
            }

            public override ILotusViewModelHierarchy CreateViewModelHierarchy(object model, ILotusViewModelHierarchy? parent)
            {
                return new AcceptingIdentifiedViewModel((IdentifiedNodeModel)model, parent);
            }
        }

        private sealed class AcceptingIdentifiedViewModel : ViewModelHierarchy<IdentifiedNodeModel>
        {
            public AcceptingIdentifiedViewModel(IdentifiedNodeModel model, ILotusViewModelHierarchy? parentItem)
                : base(model, parentItem)
            {
            }

            public override bool IsSupportViewModel(ILotusViewModelHierarchy viewModel) => true;

            public override bool CanAcceptChildViewModel(ILotusViewModelHierarchy viewModel) => true;
        }

        [Fact]
        public void GetMemento_CapturesOrderParentsAndModels()
        {
            var fixture = CreateFixture();

            var snapshot = fixture.Collection.GetMemento(CollectionViewModelHierarchy<TestHierarchyViewModel, TestNodeModel>.StateHierarchyStructure);

            Assert.Equal(5, snapshot.Nodes.Count);
            Assert.Same(fixture.A.Model, snapshot.Nodes[0].Model);
            Assert.Null(snapshot.Nodes[0].ParentId);
            Assert.Equal(0, snapshot.Nodes[0].OrderIndex);

            Assert.Same(fixture.A1.Model, snapshot.Nodes[1].Model);
            Assert.Same(fixture.A.Model, snapshot.Nodes[1].ParentId);
            Assert.Equal(0, snapshot.Nodes[1].OrderIndex);

            Assert.Same(fixture.A11.Model, snapshot.Nodes[2].Model);
            Assert.Same(fixture.A1.Model, snapshot.Nodes[2].ParentId);

            Assert.Same(fixture.B.Model, snapshot.Nodes[3].Model);
            Assert.Null(snapshot.Nodes[3].ParentId);
            Assert.Equal(1, snapshot.Nodes[3].OrderIndex);

            Assert.Same(fixture.C.Model, snapshot.Nodes[4].Model);
            Assert.Equal(2, snapshot.Nodes[4].OrderIndex);
        }

        [Fact]
        public void GetMemento_UsesIdentifierWhenModelSupportsIt()
        {
            var child = new IdentifiedNodeModel(2, "Child");
            var root = new IdentifiedNodeModel(1, "Root") { child };
            var collection = new IdentifiedHierarchyCollection([root]);

            var snapshot = collection.GetMemento(CollectionViewModelHierarchy<ViewModelHierarchy<IdentifiedNodeModel>, IdentifiedNodeModel>.StateHierarchyStructure);

            Assert.Equal(2, snapshot.Nodes.Count);
            Assert.Null(snapshot.Nodes[0].ParentId);
            Assert.Equal(1, snapshot.Nodes[1].ParentId);
        }

        [Fact]
        public void SetMemento_Null_DoesNotChangeTree()
        {
            var fixture = CreateFixture();

            fixture.Collection.SetMemento(null!, CollectionViewModelHierarchy<TestHierarchyViewModel, TestNodeModel>.StateHierarchyStructure);

            Assert.Equal(["A", "B", "C"], GetRootNames(fixture.Collection));
        }

        [Fact]
        public void SetMemento_RestoresStructureLevelsAndModelLists()
        {
            var fixture = CreateFixture();
            var snapshot = fixture.Collection.GetMemento(CollectionViewModelHierarchy<TestHierarchyViewModel, TestNodeModel>.StateHierarchyStructure);

            fixture.Collection.MoveNode(fixture.A, fixture.B, TTreeViewNodeDropPosition.Into);
            Assert.Equal(["B", "C"], GetRootNames(fixture.Collection));

            fixture.Collection.SetMemento(snapshot, CollectionViewModelHierarchy<TestHierarchyViewModel, TestNodeModel>.StateHierarchyStructure);

            Assert.Equal(["A", "B", "C"], GetRootNames(fixture.Collection));
            Assert.Equal(["A", "B", "C"], GetModelNames(fixture.Roots));
            Assert.Equal(["A1"], GetChildNames(fixture.A));
            Assert.Equal(["A1"], GetModelNames(fixture.A.Model));
            Assert.Null(fixture.A.IParent);
            Assert.Equal(0, fixture.A.Level);
            Assert.Same(fixture.A, fixture.A1.IParent);
            Assert.Equal(1, fixture.A1.Level);
            Assert.Equal(2, fixture.A11.Level);
            Assert.Same(fixture.A, fixture.Collection[0]);
        }

        [Fact]
        public void SetMemento_DoesNotWriteHistory()
        {
            var fixture = CreateFixture();
            var manager = new MementoManager();
            fixture.Collection.MementoManager = manager;
            var snapshot = fixture.Collection.GetMemento(CollectionViewModelHierarchy<TestHierarchyViewModel, TestNodeModel>.StateHierarchyStructure);

            fixture.Collection.MoveNodeWithHistory(fixture.C, fixture.A, TTreeViewNodeDropPosition.Before);
            Assert.True(manager.CanUndo);
            Assert.Equal(1, manager.HistoryStates.Count);

            fixture.Collection.SetMemento(snapshot, CollectionViewModelHierarchy<TestHierarchyViewModel, TestNodeModel>.StateHierarchyStructure);

            Assert.Equal(1, manager.HistoryStates.Count);
            Assert.True(manager.IsEnabled);
            Assert.Equal(["A", "B", "C"], GetRootNames(fixture.Collection));
        }

        [Fact]
        public void MoveNodeWithHistory_UndoRedo_RestoresTree()
        {
            var fixture = CreateFixture();
            var manager = new MementoManager();
            fixture.Collection.MementoManager = manager;

            fixture.Collection.MoveNodeWithHistory(fixture.C, fixture.A, TTreeViewNodeDropPosition.Before);
            Assert.Equal(["C", "A", "B"], GetRootNames(fixture.Collection));
            Assert.True(manager.CanUndo);

            manager.Undo();
            Assert.Equal(["A", "B", "C"], GetRootNames(fixture.Collection));
            Assert.Equal(["A", "B", "C"], GetModelNames(fixture.Roots));
            Assert.True(manager.CanRedo);

            manager.Redo();
            Assert.Equal(["C", "A", "B"], GetRootNames(fixture.Collection));
            Assert.Equal(["C", "A", "B"], GetModelNames(fixture.Roots));
        }

        [Fact]
        public void MoveNodeWithHistory_Undo_RestoresNestedMove()
        {
            var fixture = CreateFixture();
            var manager = new MementoManager();
            fixture.Collection.MementoManager = manager;

            fixture.Collection.MoveNodeWithHistory(fixture.A, fixture.B, TTreeViewNodeDropPosition.Into);
            Assert.Equal(["B", "C"], GetRootNames(fixture.Collection));
            Assert.Same(fixture.B, fixture.A.IParent);

            manager.Undo();

            Assert.Equal(["A", "B", "C"], GetRootNames(fixture.Collection));
            Assert.Null(fixture.A.IParent);
            Assert.Equal(0, fixture.A.Level);
            Assert.Equal(1, fixture.A1.Level);
            Assert.Equal(["A1"], GetModelNames(fixture.A.Model));
            Assert.Empty(fixture.B.Model);
        }

        [Fact]
        public void MoveNodeWithHistory_Undo_RemovesCopiedNode()
        {
            var fixture = CreateFixture();
            var manager = new MementoManager();
            fixture.Collection.MementoManager = manager;

            fixture.Collection.MoveNodeWithHistory(fixture.A, fixture.B, TTreeViewNodeDropPosition.Into, isCopy: true);
            Assert.Equal(1, fixture.B.CountViewModels);
            Assert.Equal(1, fixture.B.Model.Count);

            manager.Undo();

            Assert.Equal(["A", "B", "C"], GetRootNames(fixture.Collection));
            Assert.Equal(0, fixture.B.CountViewModels);
            Assert.Empty(fixture.B.Model);
            Assert.Same(fixture.A, fixture.Collection[0]);
        }

        [Fact]
        public void MoveNodesBatchWithHistory_Undo_RestoresAllMovesAsOneStep()
        {
            var fixture = CreateFixture();
            var manager = new MementoManager();
            fixture.Collection.MementoManager = manager;

            fixture.Collection.MoveNodesBatchWithHistory(
                [fixture.C, fixture.B],
                fixture.A,
                TTreeViewNodeDropPosition.Before);

            Assert.Equal(["C", "B", "A"], GetRootNames(fixture.Collection));
            Assert.Equal(1, manager.HistoryStates.Count);

            manager.Undo();

            Assert.Equal(["A", "B", "C"], GetRootNames(fixture.Collection));
            Assert.Equal(["A", "B", "C"], GetModelNames(fixture.Roots));
            Assert.False(manager.CanUndo);
        }

        [Fact]
        public void GetMemento_EmptyCollection_ReturnsEmptySnapshot()
        {
            var collection = new TestHierarchyCollection([]);

            var snapshot = collection.GetMemento(CollectionViewModelHierarchy<TestHierarchyViewModel, TestNodeModel>.StateHierarchyStructure);
            collection.SetMemento(snapshot, CollectionViewModelHierarchy<TestHierarchyViewModel, TestNodeModel>.StateHierarchyStructure);

            Assert.Empty(snapshot.Nodes);
            Assert.Equal(0, collection.Count);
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
