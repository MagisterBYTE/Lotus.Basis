using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;

namespace Lotus.Core.Collections
{
    /// <summary>
    /// Тесты уведомлений и контрактов интерфейсов <see cref="ListArray{TItem}"/>.
    /// </summary>
    public class ListArrayNotificationTests
    {
        #region Inner types
        /// <summary>
        /// Запись событий списка с повторением изменений на копии.
        /// </summary>
        private sealed class Recorder
        {
            private readonly ListArray<int> _list;

            public Recorder(ListArray<int> list)
            {
                _list = list;
                Replica = new List<int>(list.ToArray());
                list.IsNotify = true;
                list.PropertyChanged += (_, args) => Properties.Add(args.PropertyName);
                list.CollectionChanged += OnCollectionChanged;
            }

            public List<int> Replica { get; }

            public List<string> Properties { get; } = new();

            public List<NotifyCollectionChangedAction> Actions { get; } = new();

            public List<int> Counts { get; } = new();

            private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs args)
            {
                Actions.Add(args.Action);
                Counts.Add(_list.Count);
                switch (args.Action)
                {
                    case NotifyCollectionChangedAction.Add:
                        Replica.Insert(args.NewStartingIndex, (int)args.NewItems![0]!);
                        break;
                    case NotifyCollectionChangedAction.Remove:
                        Assert.Equal(Replica[args.OldStartingIndex], (int)args.OldItems![0]!);
                        Replica.RemoveAt(args.OldStartingIndex);
                        break;
                    case NotifyCollectionChangedAction.Replace:
                        Assert.Equal(Replica[args.NewStartingIndex], (int)args.OldItems![0]!);
                        Replica[args.NewStartingIndex] = (int)args.NewItems![0]!;
                        break;
                    case NotifyCollectionChangedAction.Reset:
                        Replica.Clear();
                        Replica.AddRange(_list.ToArray());
                        break;
                }
            }

            public void AssertReplica()
            {
                Assert.Equal(_list.ToArray(), Replica);
            }
        }

        private static ListArray<int> Create(params int[] items)
        {
            var list = new ListArray<int>();
            list.AddItems(items);
            return list;
        }
        #endregion

        #region Notifications
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void RemoveItems_EventsAreReplayableAndSentAfterChange(bool useList)
        {
            var list = Create(1, 2, 3, 2, 4, 5);
            var recorder = new Recorder(list);

            var count = useList ? list.RemoveItems(new List<int> { 2, 5 }) : list.RemoveItems(2, 5);

            Assert.Equal(3, count);
            Assert.Equal(new[] { 1, 3, 4 }, list.ToArray());
            Assert.Equal(new[] { 3, 3, 3 }, recorder.Counts);
            Assert.All(recorder.Actions, x => Assert.Equal(NotifyCollectionChangedAction.Remove, x));
            recorder.AssertReplica();
        }

        [Fact]
        public void Setters_SendReplace()
        {
            var list = Create(1, 2, 3, 4);
            var recorder = new Recorder(list);

            list.ItemFirst = 10;
            list.ItemSecond = 20;
            list.ItemPenultimate = 30;
            list.ItemLast = 40;
            list.SetAt(1, 21);
            ((IList)list)[2] = 31;

            Assert.Equal(new[] { 10, 21, 31, 40 }, list.ToArray());
            Assert.Equal(6, recorder.Actions.Count);
            Assert.All(recorder.Actions, x => Assert.Equal(NotifyCollectionChangedAction.Replace, x));
            recorder.AssertReplica();
        }

        [Fact]
        public void IsEmptyAndIsFill_NotifyOnlyOnChange()
        {
            var list = new ListArray<int>();
            var recorder = new Recorder(list);

            for (var i = 0; i < 9; i++)
            {
                list.Add(i);
            }

            // Заполнен на 8 элементе, расширен на 9
            Assert.Equal(1, recorder.Properties.Count(x => x == nameof(list.IsEmpty)));
            Assert.Equal(2, recorder.Properties.Count(x => x == nameof(list.IsFill)));

            recorder.Properties.Clear();
            list.Clear();

            Assert.Equal(1, recorder.Properties.Count(x => x == nameof(list.IsEmpty)));
        }

        [Fact]
        public void RemoveRange_SendsSingleReset()
        {
            var list = Create(1, 2, 3, 4);
            var recorder = new Recorder(list);

            list.RemoveRange(1, 2);

            Assert.Equal(new[] { NotifyCollectionChangedAction.Reset }, recorder.Actions);
            Assert.Equal(1, recorder.Properties.Count(x => x == nameof(list.Count)));
        }

        [Fact]
        public void ShiftAndShuffle_SendSingleReset()
        {
            var list = Create(1, 2, 3, 4);
            var recorder = new Recorder(list);

            list.ShiftDown();
            Assert.Equal(new[] { 4, 1, 2, 3 }, list.ToArray());
            list.ShiftUp();
            Assert.Equal(new[] { 1, 2, 3, 4 }, list.ToArray());
            list.Shuffle();
            Assert.Equal(new[] { 1, 2, 3, 4 }, list.OrderBy(x => x));

            Assert.Equal(Enumerable.Repeat(NotifyCollectionChangedAction.Reset, 3), recorder.Actions);
        }

        [Fact]
        public void ShiftUp_EmptyList_DoesNotThrow()
        {
            var list = new ListArray<int>();

            list.ShiftUp();
            list.ShiftDown();

            Assert.True(list.IsEmpty);
        }

        [Fact]
        public void AddAndInsertItems_EventsAreReplayable()
        {
            var list = Create(1, 2);
            var recorder = new Recorder(list);

            list.AddItems(3, 4);
            list.AddItems(new List<int> { 5, 6 });
            list.InsertItems(1, 7, 8);
            list.InsertItems(0, new List<int> { 9, 10 });
            list.AssignItems(1, 2, 3);
            list.RemoveAll(x => x == 2);
            list.Resize(1);

            Assert.Equal(new[] { 1 }, list.ToArray());
            recorder.AssertReplica();
        }

        [Fact]
        public void AddAndInsertItems_Self_DuplicatesItems()
        {
            var list = Create(1, 2);
            var recorder = new Recorder(list);

            list.AddItems(list);
            Assert.Equal(new[] { 1, 2, 1, 2 }, list.ToArray());
            recorder.AssertReplica();

            list.InsertItems(1, list);
            Assert.Equal(new[] { 1, 1, 2, 1, 2, 2, 1, 2 }, list.ToArray());
            recorder.AssertReplica();
        }
        #endregion

        #region Contracts
        [Fact]
        public void NonGenericAdd_ReturnsIndex()
        {
            IList list = new ListArray<int>();

            Assert.Equal(0, list.Add(5));
            Assert.Equal(1, list.Add(6));
        }

        [Fact]
        public void NonGenericMethods_WrongType_Throw()
        {
            IList list = Create(1);

            Assert.Throws<ArgumentException>(() => list.Add("x"));
            Assert.Throws<ArgumentException>(() => list.Insert(0, "x"));
            Assert.Throws<ArgumentException>(() => list[0] = "x");
            Assert.Throws<ArgumentNullException>(() => list.Add(null));
            list.Remove("x");
            Assert.Equal(1, list.Count);
        }

        [Fact]
        public void NonGenericMethods_AcceptNullForReferenceType()
        {
            IList list = new ListArray<string>();
            list.Add("a");

            list.Insert(0, null);
            Assert.Equal(2, list.Count);
            Assert.Null(list[0]);

            list.Remove(null);
            Assert.Equal(1, list.Count);
            Assert.Equal("a", list[0]);
        }

        [Fact]
        public void EdgeItems_EmptyList_Throw()
        {
            var list = new ListArray<int>();

            Assert.Throws<IndexOutOfRangeException>(() => list.ItemFirst);
            Assert.Throws<IndexOutOfRangeException>(() => list.ItemLast);
            Assert.Throws<IndexOutOfRangeException>(() => list.ItemFirst = 1);
            Assert.Throws<IndexOutOfRangeException>(() => list.ItemLast = 1);
        }

        [Fact]
        public void RemoveOperations_NothingToRemove_DoNothing()
        {
            var list = new ListArray<int>();
            list.RemoveFirst();
            list.RemoveLast();
            list.Add(1);
            list.RemoveItemsEnd(1);
            list.RemoveRange(0, 0);

            Assert.Equal(new[] { 1 }, list.ToArray());
        }

        [Fact]
        public void Constructor_NegativeCapacity_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ListArray<int>(-1));
        }

        [Fact]
        public void Enumerator_BeforeMoveNext_CurrentIsDefault()
        {
            var enumerator = Create(5).GetEnumerator();
            Assert.Equal(0, enumerator.Current);

            Assert.True(enumerator.MoveNext());
            Assert.Equal(5, enumerator.Current);

            enumerator.Reset();
            Assert.Equal(0, enumerator.Current);
        }
        #endregion

        #region Span
        [Fact]
        public void Spans_CoverOnlyExistingItemsAndShareMemory()
        {
            var list = Create(3, 1, 2);

            Assert.Equal(3, list.AsSpan().Length);
            Assert.Equal(new[] { 3, 1, 2 }, list.AsReadOnlySpan().ToArray());

            list.AsSpan().Sort();
            list.AsMemory().Span[0] = 10;

            Assert.Equal(new[] { 10, 2, 3 }, list.ToArray());
            Assert.True(new ListArray<int>().AsSpan().IsEmpty);
        }

        [Fact]
        public void Spans_WrappedQueue_KeepOrder()
        {
            var queue = new QueueArray<int>();
            for (var i = 0; i < 8; i++)
            {
                queue.Enqueue(i);
            }
            queue.Dequeue();
            queue.Dequeue();
            queue.Enqueue(8);

            Assert.Equal(new[] { 2, 3, 4, 5, 6, 7, 8 }, queue.AsSpan().ToArray());
            queue.Enqueue(9);
            Assert.Equal(9, queue[7]);
        }
        #endregion

        #region Queues
        [Fact]
        public void QueueArray_RandomOperations_MatchQueue()
        {
            var random = new Random(1);
            var queue = new QueueArray<int>();
            var expected = new Queue<int>();

            for (var i = 0; i < 5000; i++)
            {
                var operation = random.Next(100);
                if (operation < 55)
                {
                    queue.Enqueue(i);
                    expected.Enqueue(i);
                }
                else if (operation < 97)
                {
                    if (expected.Count > 0)
                    {
                        Assert.Equal(expected.Dequeue(), queue.Dequeue());
                    }
                }
                else if (operation == 97)
                {
                    queue.TrimExcess();
                }
                else if (operation == 98)
                {
                    Assert.Equal(expected.ToArray(), queue.ToArray());
                }
                else if (random.Next(5) == 0)
                {
                    queue.Clear();
                    expected.Clear();
                    Assert.All(queue.GetData(), x => Assert.Equal(0, x));
                }

                Assert.Equal(expected.Count, queue.Count);
                Assert.Equal(expected, Enumerable.Range(0, queue.Count).Select(x => queue[x]));
            }
        }

        [Fact]
        public void DequeArray_RandomOperations_MatchList()
        {
            var random = new Random(1);
            var deque = new DequeArray<int>();
            var expected = new List<int>();

            for (var i = 1; i < 5000; i++)
            {
                var operation = random.Next(100);
                if (operation < 27)
                {
                    deque.AddFront(i);
                    expected.Insert(0, i);
                }
                else if (operation < 55)
                {
                    deque.AddBack(i);
                    expected.Add(i);
                }
                else if (operation < 76)
                {
                    if (expected.Count > 0)
                    {
                        Assert.Equal(expected[0], deque.PeekFront());
                        Assert.Equal(expected[0], deque.RemoveFront());
                        expected.RemoveAt(0);
                    }
                }
                else if (operation < 97)
                {
                    if (expected.Count > 0)
                    {
                        Assert.Equal(expected[^1], deque.PeekBack());
                        Assert.Equal(expected[^1], deque.RemoveBack());
                        expected.RemoveAt(expected.Count - 1);
                    }
                }
                else if (operation == 97)
                {
                    deque.TrimExcess();
                }
                else if (operation == 98)
                {
                    Assert.Equal(expected.ToArray(), deque.ToArray());
                }
                else if (random.Next(5) == 0)
                {
                    deque.Clear();
                    expected.Clear();
                    Assert.All(deque.GetData(), x => Assert.Equal(0, x));
                }

                Assert.Equal(expected.Count, deque.Count);
                Assert.Equal(expected, Enumerable.Range(0, deque.Count).Select(x => deque[x]));
            }
        }

        [Fact]
        public void Queues_ContainNull()
        {
            var queue = new QueueArray<string>();
            queue.Enqueue(null);
            var deque = new DequeArray<string>();
            deque.AddBack(null);

            Assert.True(queue.Contains(null));
            Assert.True(deque.Contains(null));
            Assert.False(queue.Contains("a"));
        }
        #endregion
    }
}
