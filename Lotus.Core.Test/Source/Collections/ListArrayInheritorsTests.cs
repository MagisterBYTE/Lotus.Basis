using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;

namespace Lotus.Core.Collections
{
    /// <summary>
    /// Тесты унаследованных методов и уведомлений у наследников <see cref="ListArray{TItem}"/>.
    /// </summary>
    public class ListArrayInheritorsTests
    {
        #region Inner types
        /// <summary>
        /// Очередь с элементами 0..5, расположенными с переходом через конец массива.
        /// </summary>
        private static QueueArray<int> CreateQueue()
        {
            var queue = new QueueArray<int>();
            for (var i = -5; i < 0; i++)
            {
                queue.Enqueue(i);
            }
            for (var i = 0; i < 6; i++)
            {
                queue.Dequeue();
                queue.Enqueue(i);
                if (i == 0)
                {
                    queue.Enqueue(100);
                }
            }

            queue.Clear();
            for (var i = 0; i < 5; i++)
            {
                queue.Enqueue(-1);
            }
            for (var i = 0; i < 5; i++)
            {
                queue.Dequeue();
            }
            for (var i = 0; i < 6; i++)
            {
                queue.Enqueue(i);
            }

            Assert.Equal(5, queue.Head);
            return queue;
        }

        /// <summary>
        /// Двусторонняя очередь с элементами 0..5, расположенными с переходом через конец массива.
        /// </summary>
        private static DequeArray<int> CreateDeque()
        {
            var deque = new DequeArray<int>();
            for (var i = 0; i < 6; i++)
            {
                deque.AddBack(i);
            }

            Assert.Equal(4, deque.StartOffset);
            return deque;
        }

        public static IEnumerable<object[]> InheritedOperations()
        {
            var operations = new (string Name, Action<ListArray<int>> Actual, Action<List<int>> Expected)[]
            {
                ("Add", x => x.Add(9), x => x.Add(9)),
                ("AddItems", x => x.AddItems(7, 8, 9), x => x.AddRange(new[] { 7, 8, 9 })),
                ("Insert", x => x.Insert(2, 9), x => x.Insert(2, 9)),
                ("InsertItems", x => x.InsertItems(2, 8, 9), x => x.InsertRange(2, new[] { 8, 9 })),
                ("Remove", x => x.Remove(3), x => x.Remove(3)),
                ("RemoveAt", x => x.RemoveAt(4), x => x.RemoveAt(4)),
                ("RemoveRange", x => x.RemoveRange(1, 3), x => x.RemoveRange(1, 3)),
                ("RemoveItems", x => x.RemoveItems(1, 4), x => x.RemoveAll(y => y is 1 or 4)),
                ("RemoveAll", x => x.RemoveAll(y => y > 2), x => x.RemoveAll(y => y > 2)),
                ("SortDescending", x => x.SortDescending(), x => x.Reverse()),
                ("Move", x => x.Move(0, 5), x => { x.RemoveAt(0); x.Add(0); }),
                ("Swap", x => x.Swap(0, 5), x => { x[0] = 5; x[5] = 0; }),
                ("ShiftUp", x => x.ShiftUp(), x => { x.RemoveAt(0); x.Add(0); }),
                ("AssignItems", x => x.AssignItems(7, 8), x => { x.Clear(); x.Add(7); x.Add(8); }),
                ("UnionItems", x => x.UnionItems(5, 6), x => x.Add(6)),
                ("TrimStart", x => x.TrimStart(1), x => x.RemoveRange(0, 2)),
                ("TrimEnd", x => x.TrimEnd(4), x => x.RemoveRange(4, 2)),
                ("ItemFirst", x => x.ItemFirst = 9, x => x[0] = 9),
                ("ItemLast", x => x.ItemLast = 9, x => x[5] = 9),
                ("Resize", x => x.Resize(3), x => x.RemoveRange(3, 3)),
                ("Clear", x => x.Clear(), x => x.Clear()),
                ("NonGenericSet", x => ((IList)x)[1] = 9, x => x[1] = 9),
                ("GenericSet", x => ((IList<int>)x)[1] = 9, x => x[1] = 9),
            };

            return operations.SelectMany(x => new[]
            {
                new object[] { x.Name, false, x.Actual, x.Expected },
                new object[] { x.Name, true, x.Actual, x.Expected }
            });
        }
        #endregion

        #region Ring buffers
        [Theory]
        [MemberData(nameof(InheritedOperations))]
        public void RingBuffers_InheritedOperation_MatchesList(string name, bool isDeque,
            Action<ListArray<int>> actual, Action<List<int>> expected)
        {
            Assert.NotEmpty(name);
            ListArray<int> ring = isDeque ? CreateDeque() : CreateQueue();
            var list = Enumerable.Range(0, 6).ToList();

            actual(ring);
            expected(list);
            Assert.Equal(list, ring.ToArray());

            // Собственные методы продолжают работать после унаследованных
            for (var i = 20; i < 30; i++)
            {
                list.Add(i);
                if (ring is QueueArray<int> queue)
                {
                    queue.Enqueue(i);
                }
                else
                {
                    ((DequeArray<int>)ring).AddBack(i);
                }
            }
            Assert.Equal(list, ring.ToArray());
        }

        [Fact]
        public void RingBuffers_InheritedReads_UseLogicalOrder()
        {
            foreach (var create in new Func<ListArray<int>>[] { CreateQueue, CreateDeque })
            {
                Assert.Equal(4, create().IndexOf(4));
                Assert.Equal(4, create().LastIndexOf(4));
                Assert.Equal(4, create().Find(x => x == 4));
                Assert.Equal(4, create().GetClosestIndex(4));
                Assert.Equal(0, create().ItemFirst);
                Assert.Equal(1, create().ItemSecond);
                Assert.Equal(4, create().ItemPenultimate);
                Assert.Equal(5, create().ItemLast);
                Assert.Equal(3, create().GetAt(3));
                Assert.Equal(3, ((IList<int>)create())[3]);
                Assert.Equal(3, ((IList)create())[3]);
                Assert.True(((IList)create()).Contains(5));
                Assert.True(create().CheckAll(x => x >= 0 && x < 6));
                Assert.Equal(new[] { 4, 5 }, create().GetItemsWhere(x => x > 3).ToArray());
                Assert.Equal(Enumerable.Range(0, 6), create().GetItemsDuplicate().ToArray());
                Assert.Equal(Enumerable.Range(0, 6), create().SerializeItems);
            }
        }
        #endregion

        #region Notifications
        /// <summary>
        /// Повторение изменений коллекции по ее событиям.
        /// </summary>
        private static List<int> Replicate(ListArray<int> list)
        {
            var replica = new List<int>(list.ToArray());
            list.IsNotify = true;
            list.CollectionChanged += (_, args) =>
            {
                switch (args.Action)
                {
                    case NotifyCollectionChangedAction.Add:
                        replica.Insert(args.NewStartingIndex, (int)args.NewItems![0]!);
                        break;
                    case NotifyCollectionChangedAction.Remove:
                        Assert.Equal(replica[args.OldStartingIndex], (int)args.OldItems![0]!);
                        replica.RemoveAt(args.OldStartingIndex);
                        break;
                    case NotifyCollectionChangedAction.Replace:
                        replica[args.NewStartingIndex] = (int)args.NewItems![0]!;
                        break;
                    case NotifyCollectionChangedAction.Move:
                        replica.RemoveAt(args.OldStartingIndex);
                        replica.Insert(args.NewStartingIndex, (int)args.NewItems![0]!);
                        break;
                    case NotifyCollectionChangedAction.Reset:
                        replica.Clear();
                        replica.AddRange(list.ToArray());
                        break;
                }
            };
            return replica;
        }

        [Fact]
        public void Queue_EventsAreReplayable()
        {
            var queue = CreateQueue();
            var replica = Replicate(queue);

            queue.Enqueue(6);
            queue.Dequeue();
            queue[1] = 50;
            Assert.Equal(new[] { 1, 50, 3, 4, 5, 6 }, replica);

            queue.Clear();
            Assert.Empty(replica);
        }

        [Fact]
        public void Deque_EventsAreReplayable()
        {
            var deque = CreateDeque();
            var replica = Replicate(deque);

            deque.AddFront(-1);
            deque.AddBack(6);
            deque.RemoveBack();
            deque.RemoveFront();
            deque.RemoveFront();
            deque[0] = 50;
            Assert.Equal(new[] { 50, 2, 3, 4, 5 }, replica);

            deque.Clear();
            Assert.Empty(replica);
        }

        [Fact]
        public void StackAndPriorityQueue_EventsAreReplayable()
        {
            var stack = new StackArray<int>();
            var stackReplica = Replicate(stack);
            stack.Push(1);
            stack.Push(2);
            stack.Pop();
            Assert.Equal(new[] { 1 }, stackReplica);

            var queue = new PriorityQueue<int>();
            var queueReplica = Replicate(queue);
            foreach (var item in new[] { 5, 3, 7, 1, 9, 2 })
            {
                queue.Push(item);
            }
            queue.Pop();
            queue[2] = 0;
            Assert.Equal(queue.ToArray(), queueReplica);
            Assert.Equal(0, queue.Peek());
        }

        [Fact]
        public void PriorityQueue_PopEmpty_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => new PriorityQueue<int>().Pop());
        }
        #endregion
    }
}
