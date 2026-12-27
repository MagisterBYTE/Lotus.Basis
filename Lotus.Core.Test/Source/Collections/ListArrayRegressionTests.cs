using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Lotus.Core.Collections
{
    /// <summary>
    /// Регрессионные тесты ошибок ёмкости, поиска, обрезки и группировки в <see cref="ListArray{TItem}"/>.
    /// </summary>
    public class ListArrayRegressionTests
    {
        #region Inner types
        private sealed class NoDefaultConstructor
        {
            public NoDefaultConstructor(int id)
            {
                Id = id;
            }

            public int Id { get; }
        }

        private sealed class CloneableItem : ICloneable
        {
            public int Id { get; set; }

            public object Clone()
            {
                return new CloneableItem { Id = Id };
            }
        }

        private sealed class GroupItem
        {
            public int Number { get; set; }

            public string Name { get; set; }
        }

        private struct GroupStruct
        {
            public int Number { get; set; }

            public string Name { get; set; }
        }

        /// <summary>
        /// Тип, у которого результат сравнения не ограничен значениями -1, 0, 1.
        /// </summary>
        private readonly struct WideComparable : IComparable<WideComparable>
        {
            public WideComparable(int value)
            {
                Value = value;
            }

            public int Value { get; }

            public int CompareTo(WideComparable other)
            {
                return (Value - other.Value) * 10;
            }
        }

        private static ListArray<int> Create(params int[] items)
        {
            var list = new ListArray<int>();
            list.AddItems(items);
            return list;
        }

        private static ListArray<WideComparable> CreateWide(params int[] items)
        {
            var list = new ListArray<WideComparable>();
            foreach (var item in items)
            {
                list.Add(new WideComparable(item));
            }
            return list;
        }
        #endregion

        #region Capacity
        [Fact]
        public void Add_AfterTrimExcessOnEmptyList_AddsItem()
        {
            var list = new ListArray<int>();
            list.TrimExcess();

            list.Add(1);

            Assert.Equal(new[] { 1 }, list.ToArray());
        }

        [Fact]
        public void Insert_AfterResizeToZero_AddsItem()
        {
            var list = Create(1, 2);
            list.Resize(0);

            list.Insert(0, 5);

            Assert.Equal(new[] { 5 }, list.ToArray());
        }

        [Fact]
        public void AddItems_WithZeroCapacity_DoesNotHang()
        {
            var list = new ListArray<int>();
            list.SetData(Array.Empty<int>(), 0);

            list.AddItems(1, 2, 3);

            Assert.Equal(new[] { 1, 2, 3 }, list.ToArray());
        }

        [Fact]
        public void Reserve_DoesNotCreateItems()
        {
            var list = new ListArray<CloneableItem>();

            list.Reserve(100);

            Assert.Equal(0, list.Count);
            Assert.True(list.MaxCount >= 100);
            Assert.All(list.GetData(), Assert.Null);
        }

        [Fact]
        public void AddItems_StringsBeyondCapacity_AddsAll()
        {
            var items = Enumerable.Range(0, 20).Select(x => x.ToString()).ToArray();
            var list = new ListArray<string>();

            list.AddItems(items);

            Assert.Equal(items, list.ToArray());
        }

        [Fact]
        public void InsertItems_TypeWithoutDefaultConstructor_InsertsAll()
        {
            var list = new ListArray<NoDefaultConstructor>();
            list.Add(new NoDefaultConstructor(100));

            list.InsertItems(0, Enumerable.Range(0, 20).Select(x => new NoDefaultConstructor(x)).ToArray());

            Assert.Equal(21, list.Count);
            Assert.Equal(0, list[0].Id);
            Assert.Equal(100, list[20].Id);
        }

        [Fact]
        public void TrimExcess_WhenFull_KeepsArray()
        {
            var list = Create(1, 2, 3);
            list.TrimExcess();
            var data = list.GetData();

            list.TrimExcess();

            Assert.Same(data, list.GetData());
        }
        #endregion

        #region AssignItems and CopyTo
        [Fact]
        public void AssignItems_Array_ClearsTail()
        {
            var list = new ListArray<string>();
            list.AddItems("a", "b", "c");

            list.AssignItems("x");

            Assert.Equal(new[] { "x" }, list.ToArray());
            Assert.All(list.GetData().Skip(1), Assert.Null);
        }

        [Fact]
        public void AssignItems_List_ClearsTail()
        {
            var list = new ListArray<string>();
            list.AddItems("a", "b", "c");

            list.AssignItems(new List<string> { "x" });

            Assert.Equal(new[] { "x" }, list.ToArray());
            Assert.All(list.GetData().Skip(1), Assert.Null);
        }

        [Fact]
        public void NonGenericCopyTo_CopiesOnlyExistingItems()
        {
            var list = Create(1, 2, 3);
            var target = new int[4];

            ((ICollection)list).CopyTo(target, 1);

            Assert.Equal(new[] { 0, 1, 2, 3 }, target);
        }
        #endregion

        #region AddDuplicateLastItem
        [Fact]
        public void AddDuplicateLastItem_ValueType_CopiesValue()
        {
            var list = Create(1, 2);

            list.AddDuplicateLastItem();

            Assert.Equal(new[] { 1, 2, 2 }, list.ToArray());
        }

        [Fact]
        public void AddDuplicateLastItem_Cloneable_AddsClone()
        {
            var list = new ListArray<CloneableItem>();
            list.Add(new CloneableItem { Id = 7 });

            list.AddDuplicateLastItem();

            Assert.Equal(7, list[1].Id);
            Assert.NotSame(list[0], list[1]);
        }

        [Fact]
        public void AddDuplicateLastItem_NotCopyable_ThrowsAndKeepsList()
        {
            var list = new ListArray<NoDefaultConstructor>();
            list.Add(new NoDefaultConstructor(1));

            Assert.Throws<NotSupportedException>(() => list.AddDuplicateLastItem());
            Assert.Equal(1, list.Count);
        }
        #endregion

        #region Search
        [Fact]
        public void LastIndexOf_ReturnsLastMatch()
        {
            var list = Create(1, 2, 1, 3);

            Assert.Equal(2, list.LastIndexOf(1));
            Assert.Equal(3, list.LastIndexOf(3));
            Assert.Equal(-1, list.LastIndexOf(0));
            Assert.Equal(-1, new ListArray<int>().LastIndexOf(0));
        }

        [Fact]
        public void InsertAfterAndBefore_InsertNearOriginal()
        {
            var list = Create(1, 3);

            list.InsertAfter(1, 2);
            list.InsertBefore(1, 0);

            Assert.Equal(new[] { 0, 1, 2, 3 }, list.ToArray());
        }

        [Fact]
        public void InsertAfterAndBefore_OriginalOnlyInFreeTail_Throws()
        {
            // Значение 0 есть только в свободной части массива
            var list = Create(1, 2);

            Assert.Throws<ArgumentException>(() => list.InsertAfter(0, 9));
            Assert.Throws<ArgumentException>(() => list.InsertBefore(0, 9));
            Assert.Equal(new[] { 1, 2 }, list.ToArray());
        }

        [Fact]
        public void TrimStartAndEnd_ItemOnlyInFreeTail_ReturnsMinusOne()
        {
            var list = Create(1, 2);

            Assert.Equal(-1, list.TrimStart(0));
            Assert.Equal(-1, list.TrimEnd(0));
            Assert.Equal(new[] { 1, 2 }, list.ToArray());
        }
        #endregion

        #region Trim
        [Fact]
        public void TrimEnd_SingleItemNotIncluded_KeepsItem()
        {
            var list = Create(5);

            Assert.Equal(0, list.TrimEnd(5, false));
            Assert.Equal(0, list.TrimClosestEnd(5, false));
            Assert.Equal(new[] { 5 }, list.ToArray());
        }

        [Theory]
        [InlineData(1, 0)]
        [InlineData(3, 1)]
        [InlineData(12, 3)]
        [InlineData(20, 4)]
        public void TrimClosestStart_ItemBetweenElements_RemovesSmaller(int item, int expected)
        {
            var list = Create(2, 4, 10, 15);

            Assert.Equal(expected, list.TrimClosestStart(item));
            Assert.Equal(new[] { 2, 4, 10, 15 }.Skip(expected), list.ToArray());
        }

        [Theory]
        [InlineData(1, 4)]
        [InlineData(3, 3)]
        [InlineData(12, 1)]
        [InlineData(20, 0)]
        public void TrimClosestEnd_ItemBetweenElements_RemovesGreater(int item, int expected)
        {
            var list = Create(2, 4, 10, 15);

            Assert.Equal(expected, list.TrimClosestEnd(item));
            Assert.Equal(new[] { 2, 4, 10, 15 }.Take(4 - expected), list.ToArray());
        }

        [Fact]
        public void ClosestMethods_UseOnlySignOfComparison()
        {
            Assert.Equal(1, CreateWide(2, 4, 10, 15).GetClosestIndex(new WideComparable(9)));
            Assert.Equal(2, CreateWide(2, 4, 10, 15).TrimClosestStart(new WideComparable(9)));
            Assert.Equal(2, CreateWide(2, 4, 10, 15).TrimClosestEnd(new WideComparable(9)));
        }

        [Fact]
        public void ClosestMethods_EmptyList_DoNotThrow()
        {
            var list = new ListArray<int>();

            Assert.Equal(-1, list.GetClosestIndex(5));
            Assert.Equal(0, list.TrimClosestStart(5));
            Assert.Equal(0, list.TrimClosestEnd(5));
        }
        #endregion

        #region Grouping
        [Fact]
        public void GetGroupedByProperty_ValueType_GroupsByValue()
        {
            var list = new ListArray<GroupStruct>();
            list.Add(new GroupStruct { Number = 1 });
            list.Add(new GroupStruct { Number = 2, Name = "x" });
            list.Add(new GroupStruct { Number = 1 });

            var byNumber = list.GetGroupedByProperty(nameof(GroupStruct.Number));
            var byName = list.GetGroupedByProperty(nameof(GroupStruct.Name));

            Assert.Equal(new[] { 2, 1 }, byNumber.Select(x => x.Count));
            Assert.Equal(new[] { 2, 1 }, byName.Select(x => x.Count));
        }

        [Fact]
        public void GetGroupedByProperty_ReferenceType_GroupsByEquality()
        {
            var list = new ListArray<GroupItem>();
            list.Add(new GroupItem { Number = 1, Name = new string('a', 3) });
            list.Add(new GroupItem { Number = 2, Name = null });
            list.Add(new GroupItem { Number = 1, Name = new string('a', 3) });

            var byNumber = list.GetGroupedByProperty(nameof(GroupItem.Number));
            var byName = list.GetGroupedByProperty(nameof(GroupItem.Name));

            Assert.Equal(new[] { 2, 1 }, byNumber.Select(x => x.Count));
            Assert.Equal(new[] { 2, 1 }, byName.Select(x => x.Count));
        }

        [Fact]
        public void GetDistinctValueFromPropertyName_ReturnsUniqueValues()
        {
            var list = new ListArray<GroupItem>();
            list.Add(new GroupItem { Number = 1 });
            list.Add(new GroupItem { Number = 2 });
            list.Add(new GroupItem { Number = 1 });

            var values = list.GetDistinctValueFromPropertyName(nameof(GroupItem.Number));

            Assert.Equal(new object[] { 1, 2 }, values.ToArray());
            Assert.Equal(0, list.GetDistinctValueFromPropertyName("Unknown").Count);
        }

        [Fact]
        public void GetItemsDistinct_UsesEquality()
        {
            var strings = new ListArray<string>();
            strings.AddItems(new string('a', 3), null, new string('a', 3), null);
            var numbers = new ListArray<int?>();
            numbers.AddItems(1, null, 1, 2);

            Assert.Equal(new[] { "aaa", null }, strings.GetItemsDistinct().ToArray());
            Assert.Equal(new int?[] { 1, null, 2 }, numbers.GetItemsDistinct().ToArray());
        }
        #endregion
    }
}
