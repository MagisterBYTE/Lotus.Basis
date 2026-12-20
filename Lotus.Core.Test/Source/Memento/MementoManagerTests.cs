using System;
using System.Collections.Generic;

namespace Lotus.Core.Memento
{
    /// <summary>
    /// Тесты менеджера отмены/повтора, лимита истории и транзакций.
    /// </summary>
    public class MementoManagerTests
    {
        /// <summary>
        /// Служебное состояние с учётом вызовов Undo/Redo.
        /// </summary>
        private sealed class TestMementoState : ILotusMementoState
        {
            public int Value { get; set; }
            public int UndoCount { get; private set; }
            public int RedoCount { get; private set; }

            public void Undo()
            {
                UndoCount++;
                Value--;
            }

            public void Redo()
            {
                RedoCount++;
                Value++;
            }
        }

        [Fact]
        public void Constructor_Default_EnablesManagerAndSetsHistoryLimit()
        {
            var manager = new MementoManager();

            Assert.True(manager.IsEnabled);
            Assert.Equal(100, manager.MaxHistoryCount);
            Assert.False(manager.CanUndo);
            Assert.False(manager.CanRedo);
            Assert.False(manager.IsInTransaction);
            Assert.Equal(0, manager.HistoryStates.Count);
        }

        [Fact]
        public void AddStateToHistory_Null_ThrowsArgumentNullException()
        {
            var manager = new MementoManager();

            Assert.Throws<ArgumentNullException>(() => manager.AddStateToHistory(null));
        }

        [Fact]
        public void UndoRedo_SingleState_RestoresValues()
        {
            var manager = new MementoManager();
            var state = new TestMementoState { Value = 5 };

            manager.AddStateToHistory(state);

            Assert.True(manager.CanUndo);
            Assert.False(manager.CanRedo);

            manager.Undo();
            Assert.Equal(4, state.Value);
            Assert.False(manager.CanUndo);
            Assert.True(manager.CanRedo);

            manager.Redo();
            Assert.Equal(5, state.Value);
            Assert.True(manager.CanUndo);
            Assert.False(manager.CanRedo);
        }

        [Fact]
        public void Undo_WhenCannotUndo_DoesNothing()
        {
            var manager = new MementoManager();
            var state = new TestMementoState { Value = 1 };

            manager.AddStateToHistory(state);
            manager.Undo();
            manager.Undo();

            Assert.Equal(1, state.UndoCount);
            Assert.Equal(0, state.Value);
        }

        [Fact]
        public void AddStateToHistory_AfterUndo_TrimsRedoBranch()
        {
            var manager = new MementoManager();
            var state1 = new TestMementoState { Value = 1 };
            var state2 = new TestMementoState { Value = 2 };
            var state3 = new TestMementoState { Value = 3 };

            manager.AddStateToHistory(state1);
            manager.AddStateToHistory(state2);
            manager.Undo();

            manager.AddStateToHistory(state3);

            Assert.Equal(2, manager.HistoryStates.Count);
            Assert.Same(state1, manager.HistoryStates[0]);
            Assert.Same(state3, manager.HistoryStates[1]);
            Assert.False(manager.CanRedo);

            manager.Redo();
            Assert.Equal(0, state2.RedoCount);
        }

        [Fact]
        public void IsEnabled_False_BlocksUndoRedoAndHistoryAdd()
        {
            var manager = new MementoManager();
            var state1 = new TestMementoState { Value = 1 };
            var state2 = new TestMementoState { Value = 2 };

            manager.AddStateToHistory(state1);
            manager.IsEnabled = false;

            Assert.False(manager.CanUndo);
            Assert.False(manager.CanRedo);

            manager.Undo();
            Assert.Equal(1, state1.Value);
            Assert.Equal(0, state1.UndoCount);

            manager.AddStateToHistory(state2);
            Assert.Equal(1, manager.HistoryStates.Count);

            manager.IsEnabled = true;
            Assert.True(manager.CanUndo);
        }

        [Fact]
        public void ClearHistory_RemovesStatesAndResetsPointers()
        {
            var manager = new MementoManager();
            manager.AddStateToHistory(new TestMementoState { Value = 1 });
            manager.AddStateToHistory(new TestMementoState { Value = 2 });
            manager.Undo();

            manager.ClearHistory();

            Assert.Equal(0, manager.HistoryStates.Count);
            Assert.False(manager.CanUndo);
            Assert.False(manager.CanRedo);
            Assert.False(manager.IsInTransaction);
        }

        [Fact]
        public void MaxHistoryCount_Overflow_RemovesOldestStates()
        {
            var manager = new MementoManager(2);
            var state1 = new TestMementoState { Value = 1 };
            var state2 = new TestMementoState { Value = 2 };
            var state3 = new TestMementoState { Value = 3 };

            manager.AddStateToHistory(state1);
            manager.AddStateToHistory(state2);
            manager.AddStateToHistory(state3);

            Assert.Equal(2, manager.HistoryStates.Count);
            Assert.Same(state2, manager.HistoryStates[0]);
            Assert.Same(state3, manager.HistoryStates[1]);

            manager.Undo();
            Assert.Equal(2, state3.Value);
            manager.Undo();
            Assert.Equal(1, state2.Value);
            Assert.False(manager.CanUndo);
        }

        [Fact]
        public void MaxHistoryCount_ZeroOrLess_DisablesLimit()
        {
            var manager = new MementoManager(0);
            for (var i = 0; i < 5; i++)
            {
                manager.AddStateToHistory(new TestMementoState { Value = i });
            }

            Assert.Equal(5, manager.HistoryStates.Count);

            manager.MaxHistoryCount = -1;
            manager.AddStateToHistory(new TestMementoState { Value = 6 });
            Assert.Equal(6, manager.HistoryStates.Count);
        }

        [Fact]
        public void MaxHistoryCount_Setter_EnforcesLimitOnExistingHistory()
        {
            var manager = new MementoManager(0);
            var state1 = new TestMementoState { Value = 1 };
            var state2 = new TestMementoState { Value = 2 };
            var state3 = new TestMementoState { Value = 3 };

            manager.AddStateToHistory(state1);
            manager.AddStateToHistory(state2);
            manager.AddStateToHistory(state3);

            manager.MaxHistoryCount = 2;

            Assert.Equal(2, manager.HistoryStates.Count);
            Assert.Same(state2, manager.HistoryStates[0]);
            Assert.Same(state3, manager.HistoryStates[1]);
        }

        [Fact]
        public void BeginTransaction_Commit_AddsCompositeState()
        {
            var manager = new MementoManager();
            var state1 = new TestMementoState { Value = 1 };
            var state2 = new TestMementoState { Value = 2 };

            using (var transaction = manager.BeginTransaction("group"))
            {
                Assert.True(manager.IsInTransaction);
                Assert.False(manager.CanUndo);

                manager.AddStateToHistory(state1);
                manager.AddStateToHistory(state2);
                Assert.Equal(0, manager.HistoryStates.Count);

                transaction.Commit();
            }

            Assert.False(manager.IsInTransaction);
            Assert.Equal(1, manager.HistoryStates.Count);
            var composite = Assert.IsType<CompositeMementoState>(manager.HistoryStates[0]);
            Assert.Equal("group", composite.Description);
            Assert.Equal(2, composite.States.Count);

            manager.Undo();
            Assert.Equal(0, state1.Value);
            Assert.Equal(1, state2.Value);
            Assert.Equal(1, state1.UndoCount);
            Assert.Equal(1, state2.UndoCount);

            manager.Redo();
            Assert.Equal(1, state1.Value);
            Assert.Equal(2, state2.Value);
        }

        [Fact]
        public void BeginTransaction_SingleState_AddsStateWithoutComposite()
        {
            var manager = new MementoManager();
            var state = new TestMementoState { Value = 1 };

            using (manager.BeginTransaction())
            {
                manager.AddStateToHistory(state);
            }

            Assert.Same(state, manager.HistoryStates[0]);
        }

        [Fact]
        public void BeginTransaction_EmptyCommit_DoesNotAddHistory()
        {
            var manager = new MementoManager();

            using (manager.BeginTransaction("empty"))
            {
            }

            Assert.Equal(0, manager.HistoryStates.Count);
            Assert.False(manager.CanUndo);
        }

        [Fact]
        public void BeginTransaction_Rollback_UndoesBufferedStates()
        {
            var manager = new MementoManager();
            var state1 = new TestMementoState { Value = 1 };
            var state2 = new TestMementoState { Value = 2 };

            var transaction = manager.BeginTransaction("rollback");
            manager.AddStateToHistory(state1);
            manager.AddStateToHistory(state2);

            transaction.Rollback();

            Assert.False(manager.IsInTransaction);
            Assert.Equal(0, manager.HistoryStates.Count);
            Assert.Equal(0, state1.Value);
            Assert.Equal(1, state2.Value);
            Assert.Equal(1, state1.UndoCount);
            Assert.Equal(1, state2.UndoCount);
        }

        [Fact]
        public void BeginTransaction_NestedCommit_AggregatesIntoOuterTransaction()
        {
            var manager = new MementoManager();
            var state1 = new TestMementoState { Value = 1 };
            var state2 = new TestMementoState { Value = 2 };
            var state3 = new TestMementoState { Value = 3 };

            using (var outer = manager.BeginTransaction("outer"))
            {
                manager.AddStateToHistory(state1);

                using (var inner = manager.BeginTransaction("inner"))
                {
                    manager.AddStateToHistory(state2);
                    manager.AddStateToHistory(state3);
                    inner.Commit();
                }

                Assert.True(manager.IsInTransaction);
                Assert.Equal(0, manager.HistoryStates.Count);
                outer.Commit();
            }

            Assert.Equal(1, manager.HistoryStates.Count);
            manager.Undo();
            Assert.Equal(0, state1.Value);
            Assert.Equal(1, state2.Value);
            Assert.Equal(2, state3.Value);
        }

        [Fact]
        public void BeginTransaction_OutOfOrderClose_ThrowsInvalidOperationException()
        {
            var manager = new MementoManager();
            var outer = manager.BeginTransaction("outer");
            var inner = manager.BeginTransaction("inner");

            Assert.Throws<InvalidOperationException>(() => outer.Commit());
            Assert.True(manager.IsInTransaction);

            inner.Rollback();
            Assert.True(manager.IsInTransaction);
        }

        [Fact]
        public void BeginTransaction_BlocksUndoUntilCompleted()
        {
            var manager = new MementoManager();
            var state = new TestMementoState { Value = 1 };
            manager.AddStateToHistory(state);

            using (manager.BeginTransaction())
            {
                Assert.False(manager.CanUndo);
                manager.Undo();
                Assert.Equal(1, state.Value);
            }

            Assert.True(manager.CanUndo);
        }

        [Fact]
        public void ClearHistory_DuringTransaction_ClosesTransactionScope()
        {
            var manager = new MementoManager();
            var transaction = manager.BeginTransaction();
            manager.AddStateToHistory(new TestMementoState { Value = 1 });

            manager.ClearHistory();

            Assert.False(manager.IsInTransaction);
            Assert.Equal(0, manager.HistoryStates.Count);
            Assert.Throws<InvalidOperationException>(() => transaction.Commit());
        }

        [Fact]
        public void PropertyChanged_AddAndUndo_RaisesCanUndoAndCanRedo()
        {
            var manager = new MementoManager();
            var changed = new List<string>();
            manager.PropertyChanged += (_, args) => changed.Add(args.PropertyName);

            manager.AddStateToHistory(new TestMementoState { Value = 1 });

            Assert.Contains(nameof(manager.CanUndo), changed);
            Assert.Contains(nameof(manager.CanRedo), changed);
        }
    }
}
