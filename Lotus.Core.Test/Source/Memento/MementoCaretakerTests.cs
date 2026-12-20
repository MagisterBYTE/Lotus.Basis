using System;
using System.Collections.Generic;

namespace Lotus.Core.Memento
{
    /// <summary>
    /// Тесты смотрителей состояния и составного снимка.
    /// </summary>
    public class MementoCaretakerTests
    {
        private sealed class TestOriginator : ILotusMementoOriginator
        {
            public int Value { get; set; }

            public object GetMemento(string stateName)
            {
                return Value;
            }

            public void SetMemento(object memento, string stateName)
            {
                Value = memento is int typed ? typed : 0;
            }
        }

        private sealed class TypedOriginator : ILotusMementoOriginator<int>
        {
            public int Value { get; set; }

            public int GetMemento(string stateName)
            {
                return Value;
            }

            public void SetMemento(int memento, string stateName)
            {
                Value = memento;
            }
        }

        private sealed class StringOriginator : ILotusMementoOriginator<string>
        {
            public string Value { get; set; }

            public string GetMemento(string stateName)
            {
                return Value;
            }

            public void SetMemento(string memento, string stateName)
            {
                Value = memento;
            }
        }

        private sealed class RecordingState : ILotusMementoState
        {
            private readonly List<string> _log;
            private readonly string _name;

            public RecordingState(List<string> log, string name)
            {
                _log = log;
                _name = name;
            }

            public void Undo()
            {
                _log.Add("undo:" + _name);
            }

            public void Redo()
            {
                _log.Add("redo:" + _name);
            }
        }

        [Fact]
        public void CompositeMementoState_NullStates_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new CompositeMementoState(null));
        }

        [Fact]
        public void CompositeMementoState_UndoRedo_UsesReverseAndForwardOrder()
        {
            var log = new List<string>();
            var composite = new CompositeMementoState(
            [
                new RecordingState(log, "a"),
                new RecordingState(log, "b")
            ], "pair");

            Assert.Equal("pair", composite.Description);
            Assert.Equal(2, composite.States.Count);

            composite.Undo();
            Assert.Equal(["undo:b", "undo:a"], log);

            log.Clear();
            composite.Redo();
            Assert.Equal(["redo:a", "redo:b"], log);
        }

        [Fact]
        public void MementoCaretaker_ConstructorNullOriginator_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new MementoCaretaker(null, "state"));
        }

        [Fact]
        public void MementoCaretaker_SaveAndRestore_RoundtripsValue()
        {
            var originator = new TestOriginator { Value = 10 };
            var caretaker = new MementoCaretaker(originator, "value");

            originator.Value = 25;
            caretaker.RestoreState("value");
            Assert.Equal(10, originator.Value);

            originator.Value = 40;
            caretaker.SaveState("value");
            originator.Value = 1;
            caretaker.RestoreState("value");
            Assert.Equal(40, originator.Value);
        }

        [Fact]
        public void MementoCaretaker_WithoutOriginator_SaveAndRestoreAreNoOps()
        {
            var caretaker = new MementoCaretaker();

            caretaker.SaveState("value");
            caretaker.RestoreState("value");

            Assert.Null(caretaker.MementoOriginator);
        }

        [Fact]
        public void MementoCaretakerGeneric_SaveAndRestore_RoundtripsTypedValue()
        {
            var originator = new TypedOriginator { Value = 7 };
            var caretaker = new MementoCaretaker<int>(originator, "value");

            originator.Value = 11;
            caretaker.RestoreState("value");
            Assert.Equal(7, originator.Value);

            originator.Value = 3;
            caretaker.SaveState("value");
            originator.Value = 0;
            caretaker.RestoreState("value");
            Assert.Equal(3, originator.Value);
        }

        [Fact]
        public void MementoCaretakerGeneric_RestoreWithoutSavedState_DoesNotChangeOriginator()
        {
            var originator = new StringOriginator { Value = "keep" };
            var caretaker = new MementoCaretaker<string>
            {
                Originator = originator
            };

            caretaker.RestoreState("value");

            Assert.Equal("keep", originator.Value);
        }

        [Fact]
        public void TypedOriginator_NonGenericSetMemento_IgnoresWrongType()
        {
            var originator = new TypedOriginator { Value = 4 };
            ILotusMementoOriginator untyped = originator;

            Assert.Equal(4, untyped.GetMemento("value"));

            untyped.SetMemento("wrong", "value");
            Assert.Equal(4, originator.Value);

            untyped.SetMemento(9, "value");
            Assert.Equal(9, originator.Value);
        }

        [Fact]
        public void TypedOriginator_NonGenericSetMemento_AcceptsNullForReferenceType()
        {
            var originator = new StringOriginator { Value = "text" };
            ILotusMementoOriginator untyped = originator;

            untyped.SetMemento(null, "value");

            Assert.Null(originator.Value);
        }

        [Fact]
        public void MementoCaretakerChanged_UndoRedo_RestoresBeforeAndAfter()
        {
            var originator = new TestOriginator { Value = 10 };
            var caretaker = new MementoCaretakerChanged(originator, "value");

            originator.Value = 20;
            caretaker.CommitAfterState();

            caretaker.Undo();
            Assert.Equal(10, originator.Value);

            caretaker.Redo();
            Assert.Equal(20, originator.Value);
        }

        [Fact]
        public void MementoCaretakerChanged_UndoWithoutCommit_CapturesCurrentAsAfterState()
        {
            var originator = new TestOriginator { Value = 10 };
            var caretaker = new MementoCaretakerChanged(originator, "value");

            originator.Value = 30;
            caretaker.Undo();
            Assert.Equal(10, originator.Value);

            caretaker.Redo();
            Assert.Equal(30, originator.Value);
        }

        [Fact]
        public void MementoCaretakerChanged_RedoWithoutAfterState_DoesNothing()
        {
            var originator = new TestOriginator { Value = 10 };
            var caretaker = new MementoCaretakerChanged(originator, "value");

            originator.Value = 15;
            caretaker.Redo();

            Assert.Equal(15, originator.Value);
        }

        [Fact]
        public void MementoCaretakerChanged_SaveAndRestore_UseBeforeState()
        {
            var originator = new TestOriginator { Value = 5 };
            var caretaker = new MementoCaretakerChanged(originator, "value");

            originator.Value = 8;
            caretaker.SaveState("value");
            originator.Value = 12;
            caretaker.RestoreState("value");

            Assert.Equal(8, originator.Value);
        }

        [Fact]
        public void MementoCaretakerChangedGeneric_UndoRedo_RestoresTypedValues()
        {
            var originator = new TypedOriginator { Value = 2 };
            var caretaker = new MementoCaretakerChanged<int>(originator, "value");

            originator.Value = 6;
            caretaker.CommitAfterState();

            caretaker.Undo();
            Assert.Equal(2, originator.Value);

            caretaker.Redo();
            Assert.Equal(6, originator.Value);
        }

        [Fact]
        public void MementoCaretakerChanged_WorksWithManagerHistory()
        {
            var originator = new TestOriginator { Value = 1 };
            var manager = new MementoManager();
            var caretaker = new MementoCaretakerChanged(originator, "value");

            originator.Value = 2;
            caretaker.CommitAfterState();
            manager.AddStateToHistory(caretaker);

            manager.Undo();
            Assert.Equal(1, originator.Value);

            manager.Redo();
            Assert.Equal(2, originator.Value);
        }
    }
}
