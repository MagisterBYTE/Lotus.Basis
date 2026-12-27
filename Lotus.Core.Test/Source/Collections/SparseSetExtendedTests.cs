using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Lotus.Core.Collections
{
    public class SparseSetExtendedTests
    {
        #region SparseSet (int) Tests
        [Fact]
        public void SparseSet_DefaultConstructor_InitializesCorrectly()
        {
            var set = new SparseSet();

            Assert.Equal(0, set.Count);
            Assert.True(set.IsEmpty);
            Assert.False(set.IsDenseFull);
            Assert.Equal(SparseSet.INIT_DENSE_CAPACITY, set.DenseCapacity);
            Assert.Equal(SparseSet.INIT_SPARSE_CAPACITY, set.SparseCapacity);
        }

        [Fact]
        public void SparseSet_CustomConstructor_InitializesWithSpecifiedCapacities()
        {
            var set = new SparseSet(denseCapacity: 4, sparseCapacity: 128);

            Assert.Equal(0, set.Count);
            Assert.Equal(4, set.DenseCapacity);
            Assert.Equal(128, set.SparseCapacity);
        }

        [Fact]
        public void SparseSet_Add_PreventsDuplicatesAndPreservesCount()
        {
            var set = new SparseSet();

            Assert.True(set.Add(10));
            Assert.False(set.Add(10));
            Assert.True(set.Add(0));
            Assert.False(set.Add(0));

            Assert.Equal(2, set.Count);
            Assert.True(set.Contains(10));
            Assert.True(set.Contains(0));
            Assert.Equal(new[] { 10, 0 }, set.ToArray());
        }

        [Fact]
        public void SparseSet_Add_ThrowsOnNegativeValue()
        {
            var set = new SparseSet();

            Assert.Throws<ArgumentOutOfRangeException>(() => set.Add(-1));
        }

        [Fact]
        public void SparseSet_SeparateCapacities_GrowsSparseWithoutGrowingDense()
        {
            var set = new SparseSet(denseCapacity: 4, sparseCapacity: 8);

            set.Add(500);

            Assert.Equal(1, set.Count);
            Assert.Equal(4, set.DenseCapacity);
            Assert.True(set.SparseCapacity >= 501);
            Assert.True(set.Contains(500));
            Assert.False(set.Contains(499));
        }

        [Fact]
        public void SparseSet_Remove_SwapsWithLastAndMaintainsLinks()
        {
            var set = new SparseSet();
            set.AddValues(10, 20, 30, 40);

            // Удаляем элемент из середины (20 -> denseIndex 1), на его место должен встать последний (40)
            Assert.True(set.Remove(20));
            Assert.False(set.Remove(20));

            Assert.Equal(3, set.Count);
            Assert.False(set.Contains(20));
            Assert.True(set.Contains(10));
            Assert.True(set.Contains(30));
            Assert.True(set.Contains(40));

            Assert.Equal(10, set[0]);
            Assert.Equal(40, set[1]);
            Assert.Equal(30, set[2]);

            // Удаляем последний оставшийся (30) и первый (10)
            Assert.True(set.Remove(30));
            Assert.True(set.Remove(10));
            Assert.Equal(1, set.Count);
            Assert.Equal(40, set[0]);

            Assert.True(set.Remove(40));
            Assert.True(set.IsEmpty);
        }

        [Fact]
        public void SparseSet_Remove_ReturnsFalseForInvalidOrOutOfRangeValues()
        {
            var set = new SparseSet();
            set.Add(5);

            Assert.False(set.Remove(-1));
            Assert.False(set.Remove(0));
            Assert.False(set.Remove(9999));
            Assert.Equal(1, set.Count);
        }

        [Fact]
        public void SparseSet_AddValuesAndRemoveValues_SpanAndParamsWorkCorrectly()
        {
            var set = new SparseSet();

            set.AddValues(1, 2, 3, 2, 4);
            Assert.Equal(4, set.Count);

            ReadOnlySpan<int> moreValues = stackalloc int[] { 4, 5, 6 };
            set.AddValues(moreValues);
            Assert.Equal(6, set.Count);

            ReadOnlySpan<int> toRemove = stackalloc int[] { 2, 5, 99 };
            set.RemoveValues(toRemove);
            Assert.Equal(4, set.Count);
            Assert.False(set.Contains(2));
            Assert.False(set.Contains(5));
            Assert.True(set.Contains(6));
        }

        [Fact]
        public void SparseSet_Clear_ResetsCountAndAllowsReuse()
        {
            var set = new SparseSet();
            set.AddValues(3, 7, 15);

            set.Clear();

            Assert.Equal(0, set.Count);
            Assert.True(set.IsEmpty);
            Assert.False(set.Contains(3));
            Assert.False(set.Contains(7));
            Assert.False(set.Contains(15));

            // Повторное добавление после Clear
            Assert.True(set.Add(7));
            Assert.Equal(1, set.Count);
            Assert.True(set.Contains(7));
            Assert.False(set.Contains(3));
        }

        [Fact]
        public void SparseSet_AsSpan_ReturnsExactActiveSlice()
        {
            var set = new SparseSet();
            set.AddValues(100, 200, 300);
            set.Remove(200);

            var span = set.AsSpan();
            Assert.Equal(2, span.Length);
            Assert.Equal(100, span[0]);
            Assert.Equal(300, span[1]);
        }

        [Fact]
        public void SparseSet_Enumerator_IteratesAllActiveElements()
        {
            var set = new SparseSet();
            set.AddValues(5, 12, 99);

            var iterated = new List<int>();
            foreach (var item in set)
            {
                iterated.Add(item);
            }

            Assert.Equal(new[] { 5, 12, 99 }, iterated);
        }
        #endregion

        #region SparseSet<TItem> Tests
        [Fact]
        public void GenericSparseSet_AddOrUpdate_And_TryAdd_BehaveCorrectly()
        {
            var set = new SparseSet<string>(denseCapacity: 2, sparseCapacity: 10);

            Assert.True(set.TryAdd(100, "First"));
            Assert.False(set.TryAdd(100, "Duplicate"));

            Assert.Equal(1, set.Count);
            Assert.Equal(2, set.DenseCapacity);
            Assert.True(set.SparseCapacity >= 101);
            Assert.Equal("First", set.GetValue(100));

            // AddOrUpdate должен обновить существующее значение по sparseIndex = 100
            set.AddOrUpdate(100, "Updated");
            Assert.Equal(1, set.Count);
            Assert.Equal("Updated", set.GetValue(100));

            // AddOrUpdate для нового sparseIndex добавляет элемент
            set.AddOrUpdate(5, "Second");
            Assert.Equal(2, set.Count);
            Assert.Equal("Second", set.GetValue(5));
        }

        [Fact]
        public void GenericSparseSet_AddOrUpdate_And_TryAdd_ThrowOnNegativeIndex()
        {
            var set = new SparseSet<int>();

            Assert.Throws<ArgumentOutOfRangeException>(() => set.AddOrUpdate(-1, 42));
            Assert.Throws<ArgumentOutOfRangeException>(() => set.TryAdd(-5, 42));
        }

        [Fact]
        public void GenericSparseSet_Remove_MaintainsAlignmentAndClearsReference()
        {
            var obj1 = new object();
            var obj2 = new object();
            var obj3 = new object();

            var set = new SparseSet<object>();
            set.AddOrUpdate(10, obj1);
            set.AddOrUpdate(20, obj2);
            set.AddOrUpdate(30, obj3);

            // Удаляем средний элемент (ID 20), последний (ID 30, obj3) перемещается на denseIndex 1
            Assert.True(set.Remove(20));
            Assert.Equal(2, set.Count);

            Assert.False(set.Contains(20));
            Assert.False(set.Contains(obj2)); // Важно: удаленный объект не должен находиться через Contains(item)!

            Assert.True(set.Contains(10));
            Assert.Same(obj1, set.GetValue(10));
            Assert.Equal(0, set.GetDenseIndex(10));
            Assert.Equal(10, set.GetSparseIndex(0));

            Assert.True(set.Contains(30));
            Assert.Same(obj3, set.GetValue(30));
            Assert.Equal(1, set.GetDenseIndex(30));
            Assert.Equal(30, set.GetSparseIndex(1));

            // Проверяем, что в хвосте внутреннего массива ссылка обнулена (нет утечки памяти)
            Assert.Null(set._items[2]);
        }

        [Fact]
        public void GenericSparseSet_GetValueByRef_ModifiesStructInPlace()
        {
            var set = new SparseSet<TestStruct>();
            set.AddOrUpdate(42, new TestStruct { X = 1, Y = 2 });

            ref var itemRef = ref set.GetValue(42);
            itemRef.X = 100;
            itemRef.Y = 200;

            Assert.Equal(100, set.GetValue(42).X);
            Assert.Equal(200, set.GetValue(42).Y);
        }

        [Fact]
        public void GenericSparseSet_GetValue_ThrowsKeyNotFoundWhenMissing()
        {
            var set = new SparseSet<string>();
            set.AddOrUpdate(1, "One");

            Assert.Throws<KeyNotFoundException>(() => set.GetValue(0));
            Assert.Throws<KeyNotFoundException>(() => set.GetValue(999));
            Assert.Throws<KeyNotFoundException>(() => set.GetValue(-1));
        }

        [Fact]
        public void GenericSparseSet_TryGetValue_ReturnsExpectedResults()
        {
            var set = new SparseSet<string>();
            set.AddOrUpdate(7, "Seven");

            Assert.True(set.TryGetValue(7, out var found));
            Assert.Equal("Seven", found);

            Assert.False(set.TryGetValue(0, out var notFound1));
            Assert.Null(notFound1);

            Assert.False(set.TryGetValue(-1, out var notFound2));
            Assert.Null(notFound2);
        }

        [Fact]
        public void GenericSparseSet_Clear_ClearsReferencesAndResetsCount()
        {
            var set = new SparseSet<string>();
            set.AddOrUpdate(1, "A");
            set.AddOrUpdate(2, "B");

            set.Clear();

            Assert.Equal(0, set.Count);
            Assert.True(set.IsEmpty);
            Assert.False(set.Contains(1));
            Assert.False(set.Contains("A"));
            Assert.Null(set._items[0]);
            Assert.Null(set._items[1]);
        }

        [Fact]
        public void GenericSparseSet_AsSpan_And_GetSparseIndexesSpan_WorkCorrectly()
        {
            var set = new SparseSet<int>();
            set.AddOrUpdate(10, 100);
            set.AddOrUpdate(20, 200);
            set.AddOrUpdate(30, 300);

            var valuesSpan = set.AsSpan();
            var idsSpan = set.GetSparseIndexesSpan();

            Assert.Equal(3, valuesSpan.Length);
            Assert.Equal(3, idsSpan.Length);

            // Модификация через Span меняет данные внутри коллекции
            valuesSpan[1] = 999;
            Assert.Equal(999, set.GetValue(20));
            Assert.Equal(20, idsSpan[1]);
        }

        private struct TestStruct
        {
            public int X;
            public int Y;
        }
        #endregion
    }
}
