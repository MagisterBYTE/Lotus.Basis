using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Lotus.Core.Extensions
{
    public class CollectionsExtensionTests
    {
        private sealed class TestNameable : ILotusNameable
        {
            public string Name { get; set; } = string.Empty;
        }

        private sealed class DummyItem
        {
            public int Value { get; set; }
        }

        #region IEnumerable Tests
        [Fact]
        public void RandomElement_NullOrEmpty_ReturnsDefault()
        {
            IEnumerable<int>? nullList = null;
            Assert.Equal(0, nullList!.RandomElement());
            Assert.Null(Array.Empty<string>().RandomElement());
            Assert.Equal(0, Enumerable.Empty<int>().RandomElement());
        }

        [Fact]
        public void RandomElement_ListAndLazyEnumerable_ReturnsElementFromCollection()
        {
            var list = new List<int> { 10, 20, 30, 40 };
            var itemFromList = list.RandomElement();
            Assert.Contains(itemFromList, list);

            var lazy = Enumerable.Range(100, 10);
            var itemFromLazy = lazy.RandomElement();
            Assert.InRange(itemFromLazy, 100, 109);
        }

        [Fact]
        public void ForEach_ExecutesActionAndPassesIndex()
        {
            var items = new[] { "a", "b", "c" };
            var collected = new List<string>();

            var returned = items.ForEach(x => collected.Add(x));
            Assert.Same(items, returned);
            Assert.Equal(items, collected);

            var indexed = new List<string>();
            items.ForEach((x, idx) => indexed.Add($"{idx}:{x}"));
            Assert.Equal(new[] { "0:a", "1:b", "2:c" }, indexed);
        }

        [Fact]
        public void AnyIs_ChecksElementTypesCorrectly()
        {
            var list = new ArrayList { 1, "text", 3.14 };

            Assert.True(list.AnyIs<string>());
            Assert.False(list.AnyIs<DummyItem>());
        }

        [Fact]
        public void Print_FormatsNullAsNullString()
        {
            var items = new string?[] { "first", null, "third" };
            var output = new List<string>();

            items.Print(s => output.Add(s));

            Assert.Equal(new[] { "first", "null", "third" }, output);
        }

        [Fact]
        public void WhereNotNullRef_FiltersNullReferences()
        {
            var items = new string?[] { "a", null, "b", null };
            var result = items.WhereNotNullRef().ToList();

            Assert.Equal(new[] { "a", "b" }, result);
        }

        [Fact]
        public void WhereNotNullValue_UnwrapsNullableStructs()
        {
            var items = new int?[] { 1, null, 2, null, 3 };
            var result = items.WhereNotNullValue().ToList();

            Assert.Equal(new[] { 1, 2, 3 }, result);
        }

        [Fact]
        public void ContainsName_FindsMatchingNameAndHandlesNullElements()
        {
            var items = new List<ILotusNameable>
            {
                null!,
                new TestNameable { Name = "Alpha" },
                new TestNameable { Name = "Beta" }
            };

            Assert.True(items.ContainsName("Beta"));
            Assert.False(items.ContainsName("beta"));
            Assert.True(items.ContainsName("beta", StringComparison.OrdinalIgnoreCase));
            Assert.False(items.ContainsName("Gamma"));
        }
        #endregion

        #region ICollection & String Tests
        [Fact]
        public void AddIfNotContains_AddsOnlyUniqueElements()
        {
            var list = new List<int> { 1, 2 };

            Assert.False(list.AddIfNotContains(2));
            Assert.True(list.AddIfNotContains(3));
            Assert.Equal(new[] { 1, 2, 3 }, list);
        }

        [Fact]
        public void ToTextString_JoinsStringsWithAndWithoutSpace()
        {
            var empty = Array.Empty<string>();
            Assert.Equal("empty", empty.ToTextString("empty", ',', true));

            var single = new[] { "one" };
            Assert.Equal("one", single.ToTextString("empty", ',', true));

            var multiple = new[] { "one", "two", "three" };
            Assert.Equal("one,two,three", multiple.ToTextString(',', false));
            Assert.Equal("one, two, three", multiple.ToTextString(',', true));
        }
        #endregion

        #region IList & IList<T> Tests
        [Fact]
        public void IList_SetAtAndGetAt_HandleBoundsSafely()
        {
            IList list = new ArrayList();

            Assert.Equal("fallback", list.GetAt(0, "fallback"));
            Assert.Empty(list);

            list.SetAt(2, "target", "pad");
            Assert.Equal(3, list.Count);
            Assert.Equal("pad", list[0]);
            Assert.Equal("pad", list[1]);
            Assert.Equal("target", list[2]);

            Assert.Equal("target", list.GetAt(10));
            Assert.Null(list.GetAt(-1));
        }

        [Theory]
        [InlineData(0, 10)]
        [InlineData(3, 10)]
        [InlineData(4, 20)]
        [InlineData(-1, 30)]
        [InlineData(-3, 10)]
        [InlineData(-4, 30)]
        public void GetLooped_WrapsPositiveAndNegativeIndices(int index, int expected)
        {
            IList<int> list = new List<int> { 10, 20, 30 };
            Assert.Equal(expected, list.GetLooped(index));

            IList nonGeneric = new ArrayList { 10, 20, 30 };
            Assert.Equal(expected, nonGeneric.GetLoopedObject(index));
        }

        [Fact]
        public void GetLooped_EmptyList_ThrowsInvalidOperationException()
        {
            IList<int> empty = new List<int>();
            Assert.Throws<InvalidOperationException>(() => empty.GetLooped(0));
            Assert.Throws<InvalidOperationException>(() => empty.GetLooped(-1));
            Assert.Throws<InvalidOperationException>(() => empty.SetLooped(0, 42));
        }

        [Fact]
        public void SetLooped_UpdatesWrappedIndex()
        {
            IList<int> list = new List<int> { 1, 2, 3 };
            list.SetLooped(-1, 99);
            list.SetLooped(3, 77);

            Assert.Equal(new[] { 77, 2, 99 }, list);
        }

        [Fact]
        public void MoveElementUpAndDown_MovesWithWrapAround()
        {
            var list = new List<string> { "A", "B", "C" };

            list.MoveElementUp(0); // A <-> C => [C, B, A]
            Assert.Equal(new[] { "C", "B", "A" }, list);

            list.MoveElementDown(2); // A <-> C => [A, B, C]
            Assert.Equal(new[] { "A", "B", "C" }, list);
        }

        [Fact]
        public void IndexOf_And_IndexOfOrDefault_HandlesNullableValueTypes()
        {
            var list = new List<int?> { null, 10, 20 };

            Assert.Equal(0, list.IndexOf((int?)null));
            Assert.Equal(2, list.IndexOf((int?)20));
            Assert.Equal(-1, list.IndexOf((int?)99));
            Assert.Equal(0, list.IndexOfOrDefault((int?)99));
        }

        [Fact]
        public void IsUnique_WorksForSmallAndLargeLists()
        {
            Assert.True(new List<int> { 1, 2, 3, 4 }.IsUnique());
            Assert.False(new List<int> { 1, 2, 3, 2 }.IsUnique());

            // Проверка ветки с HashSet (> 16 элементов)
            var largeUnique = Enumerable.Range(0, 50).ToList();
            Assert.True(largeUnique.IsUnique());

            largeUnique.Add(25);
            Assert.False(largeUnique.IsUnique());
        }

        [Fact]
        public void EqualElements_ComparesListsCorrectly()
        {
            var a = new List<int> { 1, 2, 3 };
            var b = new List<int> { 1, 2, 3 };
            var c = new List<int> { 1, 2, 4 };

            Assert.True(a.EqualElements(a));
            Assert.True(a.EqualElements(b));
            Assert.False(a.EqualElements(c));
            Assert.False(a.EqualElements(null!));
        }

        [Fact]
        public void Shift_RotatesElementsForwardAndBackward()
        {
            var list = new List<int> { 1, 2, 3, 4 };

            list.Shift(forward: true);
            Assert.Equal(new[] { 4, 1, 2, 3 }, list);

            list.Shift(forward: false);
            Assert.Equal(new[] { 1, 2, 3, 4 }, list);
        }

        [Fact]
        public void Shuffle_PreservesAllElements()
        {
            var original = Enumerable.Range(1, 20).ToList();
            var shuffled = new List<int>(original);

            shuffled.Shuffle();

            Assert.Equal(original.Count, shuffled.Count);
            Assert.Equal(original, shuffled.OrderBy(x => x));
        }
        #endregion

        #region Numeric & String Conversion Tests
        [Fact]
        public void GetNearestIndex_FloatAndDouble_UsesBinarySearchAccurately()
        {
            var floats = new List<float> { 0f, 10f, 20f, 35f, 100f };
            Assert.Equal(0, floats.GetNearestIndex(-5f));
            Assert.Equal(0, floats.GetNearestIndex(0f));
            Assert.Equal(1, floats.GetNearestIndex(14f));
            Assert.Equal(2, floats.GetNearestIndex(16f));
            Assert.Equal(3, floats.GetNearestIndex(35f));
            Assert.Equal(4, floats.GetNearestIndex(150f));
            Assert.Equal(20f, floats.GetNearestValue(16f));

            var doubles = new List<double> { 1.0, 5.0, 9.0 };
            Assert.Equal(1, doubles.GetNearestIndex(4.5));
            Assert.Equal(5.0, doubles.GetNearestValue(4.5));

            Assert.Equal(-1, new List<float>().GetNearestIndex(1f));
            Assert.Throws<InvalidOperationException>(() => new List<float>().GetNearestValue(1f));
        }

        [Fact]
        public void StringListConversions_ConvertToTypedArrays()
        {
            var nums = new List<string> { "10", "20", "invalid" };
            Assert.Equal(new[] { 10, 20, -1 }, nums.ToIntArray(-1));
            Assert.Equal(new[] { 10f, 20f, -1f }, nums.ToFloatArray(-1f));
            Assert.Equal(new[] { 10d, 20d, -1d }, nums.ToDoubleArray(-1d));

            var g1 = Guid.NewGuid();
            var g2 = Guid.NewGuid();
            var guids = new List<string> { g1.ToString(), g2.ToString() }.ToGuidArray();
            Assert.Equal(new[] { g1, g2 }, guids);
        }
        #endregion

        #region Array Tests
        [Fact]
        public void Array_SetAt_ResizesAndReturnsNewArray()
        {
            var arr = new[] { 1, 2 };
            arr = arr.SetAt(4, 99);

            Assert.Equal(5, arr.Length);
            Assert.Equal(new[] { 1, 2, 0, 0, 99 }, arr);
        }

        [Fact]
        public void Array_GetAt_NextElement_BackElement_WorkCorrectly()
        {
            var empty = Array.Empty<string>();
            Assert.Equal("def", empty.GetAt(0, "def"));

            var arr = new[] { "A", "B", "C" };
            Assert.Equal("C", arr.GetAt(10));
            Assert.Equal("def", arr.GetAt(-1, "def"));

            Assert.True(arr.ContainsElement("B"));
            Assert.False(arr.ContainsElement("Z"));

            Assert.Equal("B", arr.NextElement("A"));
            Assert.Equal("A", arr.NextElement("C"));

            Assert.Equal("C", arr.BackElement("A"));
            Assert.Equal("B", arr.BackElement("C"));
        }
        #endregion

        #region List<T> Specific Tests
        [Fact]
        public void List_SetAtAndGetAt_ExtendAndClampCorrectly()
        {
            var list = new List<int>();
            Assert.Equal(-1, list.GetAt(0, -1));
            Assert.Empty(list);

            list.SetAt(3, 55, fillValue: -5);
            Assert.Equal(new[] { -5, -5, -5, 55 }, list);
            Assert.Equal(55, list.GetAt(99));
        }

        [Fact]
        public void SortDescending_SortsInDescendingOrder()
        {
            var list = new List<int> { 3, 1, 4, 2, 5 };
            list.SortDescending();

            Assert.Equal(new[] { 5, 4, 3, 2, 1 }, list);
        }

        [Fact]
        public void TrimStart_HandlesAllBoundaryCases()
        {
            // Пустой список
            var empty = new List<int>();
            Assert.Equal(0, empty.TrimStart(10));

            // Меньше первого элемента
            var list1 = new List<int> { 10, 20, 30, 40 };
            Assert.Equal(0, list1.TrimStart(5));
            Assert.Equal(new[] { 10, 20, 30, 40 }, list1);

            // Равно первому элементу (included = false / true)
            Assert.Equal(0, list1.TrimStart(10, included: false));
            Assert.Equal(1, list1.TrimStart(10, included: true));
            Assert.Equal(new[] { 20, 30, 40 }, list1);

            // Элемент между существующими (проверка исправленного бага на i = 1)
            var list2 = new List<int> { 10, 25, 30, 40 };
            Assert.Equal(1, list2.TrimStart(15, included: true));
            Assert.Equal(new[] { 25, 30, 40 }, list2);

            // Точное совпадение в середине
            var list3 = new List<int> { 10, 20, 30, 40 };
            Assert.Equal(1, list3.TrimStart(20, included: false));
            Assert.Equal(new[] { 20, 30, 40 }, list3);

            var list4 = new List<int> { 10, 20, 30, 40 };
            Assert.Equal(2, list4.TrimStart(20, included: true));
            Assert.Equal(new[] { 30, 40 }, list4);

            // Больше или равно последнему элементу
            var list5 = new List<int> { 10, 20, 30 };
            Assert.Equal(2, list5.TrimStart(30, included: false));
            Assert.Equal(new[] { 30 }, list5);

            Assert.Equal(1, list5.TrimStart(30, included: true));
            Assert.Empty(list5);
        }
        #endregion

        #region Dictionary Tests
        [Fact]
        public void Dictionary_GetOrAdd_And_GetValueOrDefaultSafe_WorkCorrectly()
        {
            var dict = new Dictionary<string, int>();

            // Безопасное чтение не должно менять словарь
            Assert.Equal(42, dict.GetValueOrDefaultSafe("missing", 42));
            Assert.Empty(dict);

            // GetOrAdd со значением
            Assert.Equal(10, dict.GetOrAdd("a", 10));
            Assert.Equal(10, dict.GetOrAdd("a", 99));
            Assert.Single(dict);

            // GetOrAdd с конструктором new()
            var objDict = new Dictionary<string, DummyItem>();
            var created = objDict.GetOrAdd("item");
            created.Value = 777;

            Assert.Same(created, objDict.GetOrAdd("item"));
            Assert.Equal(777, objDict["item"].Value);
        }
        #endregion
    }
}
