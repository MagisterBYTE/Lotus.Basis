using System;
using System.Text.Json;
using Xunit;

namespace Lotus.Core.Collections
{
    public class SparseSetJsonConverterTests
    {
        private static JsonSerializerOptions CreateOptions()
        {
            var options = new JsonSerializerOptions();
            options.Converters.Add(new SparseSetJsonConverterFactory());
            return options;
        }

        #region SparseSet (int) JSON Tests
        [Fact]
        public void SparseSet_SerializeAndDeserialize_RoundTrip()
        {
            var options = CreateOptions();
            var original = new SparseSet();
            original.AddValues(10, 42, 100);

            var json = JsonSerializer.Serialize(original, options);
            Assert.Equal("[10,42,100]", json);

            var deserialized = JsonSerializer.Deserialize<SparseSet>(json, options);
            Assert.NotNull(deserialized);
            Assert.Equal(3, deserialized.Count);
            Assert.True(deserialized.Contains(10));
            Assert.True(deserialized.Contains(42));
            Assert.True(deserialized.Contains(100));
        }

        [Fact]
        public void SparseSet_EmptyAndNull_SerializeAndDeserializeCorrectly()
        {
            var options = CreateOptions();

            var empty = new SparseSet();
            var emptyJson = JsonSerializer.Serialize(empty, options);
            Assert.Equal("[]", emptyJson);

            var deserializedEmpty = JsonSerializer.Deserialize<SparseSet>(emptyJson, options);
            Assert.NotNull(deserializedEmpty);
            Assert.True(deserializedEmpty.IsEmpty);

            SparseSet? nullSet = null;
            var nullJson = JsonSerializer.Serialize(nullSet, options);
            Assert.Equal("null", nullJson);

            var deserializedNull = JsonSerializer.Deserialize<SparseSet>(nullJson, options);
            Assert.Null(deserializedNull);
        }

        [Fact]
        public void SparseSet_Deserialize_DeduplicatesValues()
        {
            var options = CreateOptions();
            var json = "[5,10,5,20,10]";

            var deserialized = JsonSerializer.Deserialize<SparseSet>(json, options);
            Assert.NotNull(deserialized);
            Assert.Equal(3, deserialized.Count);
            Assert.True(deserialized.Contains(5));
            Assert.True(deserialized.Contains(10));
            Assert.True(deserialized.Contains(20));
        }

        [Theory]
        [InlineData("[-1, 5]")]
        [InlineData("[1, \"two\"]")]
        [InlineData("{\"0\": 1}")]
        [InlineData("[1.5]")]
        public void SparseSet_Deserialize_InvalidJson_ThrowsJsonException(string invalidJson)
        {
            var options = CreateOptions();

            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<SparseSet>(invalidJson, options));
        }
        #endregion

        #region SparseSet<TItem> JSON Tests
        [Fact]
        public void GenericSparseSet_PrimitiveItems_SerializeAndDeserialize_RoundTrip()
        {
            var options = CreateOptions();
            var original = new SparseSet<string>();
            original.AddOrUpdate(0, "Zero");
            original.AddOrUpdate(15, "Fifteen");
            original.AddOrUpdate(999, "NineNineNine");

            var json = JsonSerializer.Serialize(original, options);
            var deserialized = JsonSerializer.Deserialize<SparseSet<string>>(json, options);

            Assert.NotNull(deserialized);
            Assert.Equal(3, deserialized.Count);
            Assert.Equal("Zero", deserialized.GetValue(0));
            Assert.Equal("Fifteen", deserialized.GetValue(15));
            Assert.Equal("NineNineNine", deserialized.GetValue(999));
        }

        [Fact]
        public void GenericSparseSet_ComplexObjects_SerializeAndDeserialize_RoundTrip()
        {
            var options = CreateOptions();
            var original = new SparseSet<TestEntity>();
            original.AddOrUpdate(3, new TestEntity { Name = "Player", Health = 100 });
            original.AddOrUpdate(77, new TestEntity { Name = "Boss", Health = 5000 });

            var json = JsonSerializer.Serialize(original, options);
            var deserialized = JsonSerializer.Deserialize<SparseSet<TestEntity>>(json, options);

            Assert.NotNull(deserialized);
            Assert.Equal(2, deserialized.Count);
            Assert.Equal("Player", deserialized.GetValue(3).Name);
            Assert.Equal(100, deserialized.GetValue(3).Health);
            Assert.Equal("Boss", deserialized.GetValue(77).Name);
            Assert.Equal(5000, deserialized.GetValue(77).Health);
        }

        [Fact]
        public void GenericSparseSet_EmptyAndNull_SerializeAndDeserializeCorrectly()
        {
            var options = CreateOptions();

            var empty = new SparseSet<int>();
            var emptyJson = JsonSerializer.Serialize(empty, options);
            Assert.Equal("{}", emptyJson);

            var deserializedEmpty = JsonSerializer.Deserialize<SparseSet<int>>(emptyJson, options);
            Assert.NotNull(deserializedEmpty);
            Assert.True(deserializedEmpty.IsEmpty);

            SparseSet<int>? nullSet = null;
            var nullJson = JsonSerializer.Serialize(nullSet, options);
            Assert.Equal("null", nullJson);

            var deserializedNull = JsonSerializer.Deserialize<SparseSet<int>>(nullJson, options);
            Assert.Null(deserializedNull);
        }

        [Fact]
        public void GenericSparseSet_Deserialize_DuplicateKeys_UpdatesValue()
        {
            var options = CreateOptions();
            var json = "{\"10\":\"First\",\"10\":\"Second\"}";

            var deserialized = JsonSerializer.Deserialize<SparseSet<string>>(json, options);

            Assert.NotNull(deserialized);
            Assert.Equal(1, deserialized.Count);
            Assert.Equal("Second", deserialized.GetValue(10));
        }

        [Theory]
        [InlineData("{\"-1\": \"NegativeKey\"}")]
        [InlineData("{\"abc\": \"NonNumericKey\"}")]
        [InlineData("[1, 2, 3]")]
        public void GenericSparseSet_Deserialize_InvalidJson_ThrowsJsonException(string invalidJson)
        {
            var options = CreateOptions();

            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<SparseSet<string>>(invalidJson, options));
        }

        [Fact]
        public void DirectConverterRegistration_WithoutFactory_WorksCorrectly()
        {
            var options = new JsonSerializerOptions();
            options.Converters.Add(new SparseSetJsonConverter());
            options.Converters.Add(new SparseSetJsonConverter<int>(options));

            var intSet = new SparseSet();
            intSet.Add(7);

            var mapSet = new SparseSet<int>();
            mapSet.AddOrUpdate(7, 700);

            var restoredIntSet = JsonSerializer.Deserialize<SparseSet>(JsonSerializer.Serialize(intSet, options), options);
            var restoredMapSet = JsonSerializer.Deserialize<SparseSet<int>>(JsonSerializer.Serialize(mapSet, options), options);

            Assert.NotNull(restoredIntSet);
            Assert.True(restoredIntSet.Contains(7));

            Assert.NotNull(restoredMapSet);
            Assert.Equal(700, restoredMapSet.GetValue(7));
        }

        private sealed class TestEntity
        {
            public string Name { get; set; } = string.Empty;
            public int Health { get; set; }
        }
        #endregion
    }
}
