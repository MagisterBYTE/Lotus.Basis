using System;
using System.Collections;
using System.Collections.Generic;

namespace Lotus.Core.Collections
{
    public class HashSetArrayTests
    {
        private HashSetArray<int> _hashSet;

        public HashSetArrayTests()
        {
            _hashSet = new HashSetArray<int>();
        }

        [Fact]
        public void Constructor_InitializesEmptySet()
        {
            Assert.Equal(0, _hashSet.Count);
        }

        [Fact]
        public void Add_AddsNewItem()
        {
            _hashSet.Add(1);
            Assert.Equal(1, _hashSet.Count);
            Assert.True(_hashSet.Contains(1));
        }

        [Fact]
        public void Add_DoesNotAddDuplicateItem()
        {
            _hashSet.Add(1);
            _hashSet.Add(1);
            Assert.Equal(1, _hashSet.Count);
        }

        [Fact]
        public void Remove_RemovesExistingItem()
        {
            _hashSet.Add(1);
            _hashSet.Add(2);
            Assert.True(_hashSet.Remove(1));
            Assert.Equal(1, _hashSet.Count);
            Assert.False(_hashSet.Contains(1));
        }

        [Fact]
        public void Remove_ReturnsFalseForNonExistingItem()
        {
            _hashSet.Add(1);
            Assert.False(_hashSet.Remove(2));
        }

        [Fact]
        public void Contains_ReturnsTrueForExistingItem()
        {
            _hashSet.Add(1);
            Assert.True(_hashSet.Contains(1));
        }

        [Fact]
        public void Contains_ReturnsFalseForNonExistingItem()
        {
            Assert.False(_hashSet.Contains(1));
        }

        [Fact]
        public void Clear_RemovesAllItems()
        {
            _hashSet.Add(1);
            _hashSet.Add(2);
            _hashSet.Clear();
            Assert.Equal(0, _hashSet.Count);
        }

        [Fact]
        public void UnionWith_AddsAllItemsFromOtherCollection()
        {
            var otherCollection = new List<int> { 2, 3 };
            _hashSet.Add(1);
            _hashSet.UnionWith(otherCollection);
            Assert.Equal(3, _hashSet.Count);
            Assert.True(_hashSet.Contains(1));
            Assert.True(_hashSet.Contains(2));
            Assert.True(_hashSet.Contains(3));
        }

        [Fact]
        public void IntersectWith_KeepsOnlyCommonItems()
        {
            var otherCollection = new HashSetArray<int> { 2, 3 };
            _hashSet.Add(1);
            _hashSet.Add(2);
            _hashSet.IntersectWith(otherCollection);
            Assert.Equal(1, _hashSet.Count);
            Assert.True(_hashSet.Contains(2));
        }

        /// <summary>
        /// Тест метода IntersectWith - проверка исправления дублирования кода.
        /// </summary>
        [Fact]
        public void IntersectWith_WithHashSetArray_WorksCorrectly()
        {
            var otherCollection = new HashSetArray<int> { 2, 3, 4 };
            _hashSet.Add(1);
            _hashSet.Add(2);
            _hashSet.Add(3);
            _hashSet.IntersectWith(otherCollection);
            Assert.Equal(2, _hashSet.Count);
            Assert.True(_hashSet.Contains(2));
            Assert.True(_hashSet.Contains(3));
            Assert.False(_hashSet.Contains(1));
        }

        /// <summary>
        /// Тест метода IntersectWith - с пустой коллекцией.
        /// </summary>
        [Fact]
        public void IntersectWith_WithEmptyCollection_ClearsSet()
        {
            var otherCollection = new HashSetArray<int>();
            _hashSet.Add(1);
            _hashSet.Add(2);
            _hashSet.IntersectWith(otherCollection);
            Assert.Equal(0, _hashSet.Count);
        }

        /// <summary>
        /// Тест метода IntersectWith - с List.
        /// </summary>
        [Fact]
        public void IntersectWith_WithList_WorksCorrectly()
        {
            var otherCollection = new List<int> { 2, 3 };
            _hashSet.Add(1);
            _hashSet.Add(2);
            _hashSet.Add(3);
            _hashSet.IntersectWith(otherCollection);
            Assert.Equal(2, _hashSet.Count);
            Assert.True(_hashSet.Contains(2));
            Assert.True(_hashSet.Contains(3));
        }

        [Fact]
        public void ExceptWith_RemovesItemsFromOtherCollection()
        {
            var otherCollection = new List<int> { 2, 3 };
            _hashSet.Add(1);
            _hashSet.Add(2);
            _hashSet.ExceptWith(otherCollection);
            Assert.Equal(1, _hashSet.Count);
            Assert.True(_hashSet.Contains(1));
        }

        [Fact]
        public void SymmetricExceptWith_KeepsOnlyUniqueItems()
        {
            var otherCollection = new HashSetArray<int> { 2, 3 };
            _hashSet.Add(1);
            _hashSet.Add(2);
            _hashSet.SymmetricExceptWith(otherCollection);
            Assert.Equal(2, _hashSet.Count);
            Assert.True(_hashSet.Contains(1));
            Assert.True(_hashSet.Contains(3));
        }

        [Fact]
        public void IsSubsetOf_ReturnsTrueForSubset()
        {
            var otherCollection = new HashSetArray<int> { 1, 2, 3 };
            _hashSet.Add(1);
            _hashSet.Add(2);
            Assert.True(_hashSet.IsSubsetOf(otherCollection));
        }

        [Fact]
        public void IsSubsetOf_ReturnsFalseForNonSubset()
        {
            var otherCollection = new List<int> { 2, 3 };
            _hashSet.Add(1);
            _hashSet.Add(2);
            Assert.False(_hashSet.IsSubsetOf(otherCollection));
        }

        [Fact]
        public void IsSupersetOf_ReturnsTrueForSuperset()
        {
            var otherCollection = new List<int> { 1, 2 };
            _hashSet.Add(1);
            _hashSet.Add(2);
            _hashSet.Add(3);
            Assert.True(_hashSet.IsSupersetOf(otherCollection));
        }

        [Fact]
        public void IsSupersetOf_ReturnsFalseForNonSuperset()
        {
            var otherCollection = new List<int> { 1, 2, 3 };
            _hashSet.Add(1);
            _hashSet.Add(2);
            Assert.False(_hashSet.IsSupersetOf(otherCollection));
        }

        [Fact]
        public void SetEquals_ReturnsTrueForEqualSets()
        {
            var otherCollection = new HashSetArray<int> { 1, 2 };
            _hashSet.Add(1);
            _hashSet.Add(2);
            Assert.True(_hashSet.SetEquals(otherCollection));
        }

        [Fact]
        public void SetEquals_ReturnsFalseForNonEqualSets()
        {
            var otherCollection = new HashSetArray<int> { 1, 3 };
            _hashSet.Add(1);
            _hashSet.Add(2);
            Assert.False(_hashSet.SetEquals(otherCollection));
        }

        [Fact]
        public void CopyTo_CopiesItemsToArray()
        {
            _hashSet.Add(1);
            _hashSet.Add(2);
            var array = new int[2];
            _hashSet.CopyTo(array, 0);
            Assert.Equal(1, array[0]);
            Assert.Equal(2, array[1]);
        }

        [Fact]
        public void RemoveWhere_RemovesItemsMatchingPredicate()
        {
            _hashSet.Add(1);
            _hashSet.Add(2);
            _hashSet.Add(3);
            _hashSet.RemoveWhere(x => x % 2 == 0);
            Assert.Equal(2, _hashSet.Count);
            Assert.True(_hashSet.Contains(1));
            Assert.True(_hashSet.Contains(3));
        }

        [Fact]
        public void TrimExcess_ReducesCapacity()
        {
            _hashSet.Add(1);
            _hashSet.Add(2);
            _hashSet.TrimExcess();
            Assert.Equal(2, _hashSet.Count);
            Assert.True(_hashSet.Contains(1));
            Assert.True(_hashSet.Contains(2));
        }

        [Fact]
        public void Constructor_NegativeCapacity_Throws()
        {
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new HashSetArray<int>(-1));
            Assert.Contains("HashSetArray.Ctor.CapacityNegative", exception.Message);
        }

        [Fact]
        public void Constructor_NullCollection_Throws()
        {
            var exception = Assert.Throws<ArgumentNullException>(() => new HashSetArray<int>((IEnumerable<int>)null!));
            Assert.Contains("HashSetArray.Ctor.CollectionNull", exception.Message);
        }

        [Fact]
        public void CopyTo_NullArray_Throws()
        {
            _hashSet.Add(1);
            var exception = Assert.Throws<ArgumentNullException>(() => _hashSet.CopyTo(null!, 0));
            Assert.Contains("HashSetArray.CopyTo.ArrayNull", exception.Message);
        }

        [Fact]
        public void CopyTo_NegativeIndex_Throws()
        {
            _hashSet.Add(1);
            var array = new int[1];
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => _hashSet.CopyTo(array, -1));
            Assert.Contains("HashSetArray.CopyTo.IndexNegative", exception.Message);
        }

        [Fact]
        public void CopyTo_NegativeCount_Throws()
        {
            _hashSet.Add(1);
            var array = new int[1];
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => _hashSet.CopyTo(array, 0, -1));
            Assert.Contains("HashSetArray.CopyTo.CountNegative", exception.Message);
        }

        [Fact]
        public void CopyTo_InsufficientSpace_Throws()
        {
            _hashSet.Add(1);
            _hashSet.Add(2);
            var array = new int[1];
            var exception = Assert.Throws<ArgumentException>(() => _hashSet.CopyTo(array, 0));
            Assert.Contains("HashSetArray.CopyTo.InvalidRange", exception.Message);
        }

        [Fact]
        public void Enumerator_CurrentBeforeMoveNext_Throws()
        {
            _hashSet.Add(1);
            var enumerator = _hashSet.GetEnumerator();
            var exception = Assert.Throws<InvalidOperationException>(() => enumerator.Current);
            Assert.Contains("HashSetArrayEnumerator.Current.InvalidPosition", exception.Message);
        }

        [Fact]
        public void Enumerator_MoveNextAfterMutation_Throws()
        {
            _hashSet.Add(1);
            _hashSet.Add(2);
            var enumerator = _hashSet.GetEnumerator();
            Assert.True(enumerator.MoveNext());
            _hashSet.Add(3);
            var exception = Assert.Throws<InvalidOperationException>(() => enumerator.MoveNext());
            Assert.Contains("HashSetArrayEnumerator.MoveNext.CollectionModified", exception.Message);
        }

        [Fact]
        public void Enumerator_ResetAfterMutation_Throws()
        {
            _hashSet.Add(1);
            var enumerator = _hashSet.GetEnumerator();
            Assert.True(enumerator.MoveNext());
            _hashSet.Add(2);
            var exception = Assert.Throws<InvalidOperationException>(() => enumerator.Reset());
            Assert.Contains("HashSetArrayEnumerator.MoveNext.CollectionModified", exception.Message);
        }

        [Fact]
        public void Enumerator_AfterTrimExcess_Throws()
        {
            for (var i = 0; i < 20; i++)
            {
                _hashSet.Add(i);
            }

            for (var i = 0; i < 20; i += 2)
            {
                _hashSet.Remove(i);
            }

            var enumerator = _hashSet.GetEnumerator();
            Assert.True(enumerator.MoveNext());
            _hashSet.TrimExcess();
            var exception = Assert.Throws<InvalidOperationException>(() => enumerator.MoveNext());
            Assert.Contains("HashSetArrayEnumerator.MoveNext.CollectionModified", exception.Message);
        }

        [Fact]
        public void TrimExcess_KeepsRemainingItemsEnumerable()
        {
            for (var i = 0; i < 20; i++)
            {
                _hashSet.Add(i);
            }

            for (var i = 0; i < 20; i += 2)
            {
                _hashSet.Remove(i);
            }

            _hashSet.TrimExcess();

            var items = new HashSet<int>();
            foreach (var item in _hashSet)
            {
                items.Add(item);
            }

            Assert.Equal(10, items.Count);
            for (var i = 1; i < 20; i += 2)
            {
                Assert.Contains(i, items);
            }
        }

        [Fact]
        public void HashSetEquals_DifferentComparersAndSizes_ReturnsFalse()
        {
            var set1 = new HashSetArray<int> { 1, 2 };
            var set2 = new HashSetArray<int>(new AbsoluteValueComparer()) { 1 };
            Assert.False(HashSetArray<int>.HashSetEquals(set1, set2, EqualityComparer<int>.Default));
        }

        [Fact]
        public void HashSetEquals_DifferentComparersSameItems_ReturnsTrue()
        {
            var set1 = new HashSetArray<int> { 1, 2 };
            var set2 = new HashSetArray<int>(new AbsoluteValueComparer()) { -1, -2 };
            Assert.True(HashSetArray<int>.HashSetEquals(set1, set2, new AbsoluteValueComparer()));
        }

        [Fact]
        public void HashSetEquals_SameComparerDifferentSizes_ReturnsFalse()
        {
            var set1 = new HashSetArray<int> { 1, 2 };
            var set2 = new HashSetArray<int> { 1 };
            Assert.False(HashSetArray<int>.HashSetEquals(set1, set2, EqualityComparer<int>.Default));
        }

        [Fact]
        public void SetOperations_NullOther_Throw()
        {
            _hashSet.Add(1);
            Assert.Throws<ArgumentNullException>(() => _hashSet.UnionWith(null!));
            Assert.Throws<ArgumentNullException>(() => _hashSet.IntersectWith(null!));
            Assert.Throws<ArgumentNullException>(() => _hashSet.ExceptWith(null!));
            Assert.Throws<ArgumentNullException>(() => _hashSet.SymmetricExceptWith(null!));
            Assert.Throws<ArgumentNullException>(() => _hashSet.IsSubsetOf(null!));
            Assert.Throws<ArgumentNullException>(() => _hashSet.IsProperSubsetOf(null!));
            Assert.Throws<ArgumentNullException>(() => _hashSet.IsSupersetOf(null!));
            Assert.Throws<ArgumentNullException>(() => _hashSet.IsProperSupersetOf(null!));
            Assert.Throws<ArgumentNullException>(() => _hashSet.Overlaps(null!));
            Assert.Throws<ArgumentNullException>(() => _hashSet.SetEquals(null!));
        }

        [Fact]
        public void RemoveWhere_NullPredicate_Throws()
        {
            _hashSet.Add(1);
            var exception = Assert.Throws<ArgumentNullException>(() => _hashSet.RemoveWhere(null!));
            Assert.Contains("HashSetArray.RemoveWhere.MatchNull", exception.Message);
        }

        [Fact]
        public void AddRemove_WithCollisionsAndResize_PreservesItems()
        {
            var set = new HashSetArray<int>(new ConstantHashComparer());
            for (var i = 0; i < 50; i++)
            {
                set.Add(i);
            }

            for (var i = 0; i < 50; i += 2)
            {
                Assert.True(set.Remove(i));
            }

            for (var i = 50; i < 80; i++)
            {
                set.Add(i);
            }

            Assert.Equal(55, set.Count);
            for (var i = 1; i < 50; i += 2)
            {
                Assert.True(set.Contains(i));
            }

            for (var i = 50; i < 80; i++)
            {
                Assert.True(set.Contains(i));
            }
        }

        [Fact]
        public void CopyTo_AfterTrimExcessEmpty_DoesNotThrow()
        {
            _hashSet.Add(1);
            _hashSet.Clear();
            _hashSet.TrimExcess();
            var array = new int[1];
            _hashSet.CopyTo(array, 0);
            Assert.Equal(0, array[0]);
        }

        [Fact]
        public void Foreach_EnumeratesAllItems()
        {
            _hashSet.Add(1);
            _hashSet.Add(2);
            _hashSet.Add(3);
            var items = new List<int>();
            foreach (var item in _hashSet)
            {
                items.Add(item);
            }

            Assert.Equal(3, items.Count);
            Assert.Contains(1, items);
            Assert.Contains(2, items);
            Assert.Contains(3, items);
        }

        [Fact]
        public void IEnumerator_EnumeratesAllItems()
        {
            _hashSet.Add(4);
            _hashSet.Add(5);
            IEnumerator enumerator = _hashSet.GetEnumerator();
            var count = 0;
            while (enumerator.MoveNext())
            {
                count++;
            }

            Assert.Equal(2, count);
        }

        private sealed class AbsoluteValueComparer : IEqualityComparer<int>
        {
            public bool Equals(int x, int y) => Math.Abs(x) == Math.Abs(y);

            public int GetHashCode(int obj) => Math.Abs(obj);
        }

        private sealed class ConstantHashComparer : IEqualityComparer<int>
        {
            public bool Equals(int x, int y) => x == y;

            public int GetHashCode(int obj) => 1;
        }
    }
}
