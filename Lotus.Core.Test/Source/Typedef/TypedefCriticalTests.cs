namespace Lotus.Core.Typedef
{
    /// <summary>
    /// Тесты для критических участков Typedef: равенство по значению и null-семантика операторов.
    /// </summary>
    [Collection("Typedef")]
    public class TypedefCriticalTests
    {
        private enum TTestValue
        {
            Value1,
            Value2,
            Value3
        }

        private sealed class TestTypedefObject : TypedefObject<TTestValue>
        {
            public TestTypedefObject()
            {
            }

            public TestTypedefObject(TTestValue value)
                : base(value)
            {
            }
        }

        /// <summary>
        /// Тест TypedefObject - равенство с null: null равен только null.
        /// </summary>
        [Fact]
        public void TypedefObject_Equals_WhenXIsNull_ShouldReturnYIsNull()
        {
            TypedefObject<TTestValue>? x = null;
            var y = new TestTypedefObject(TTestValue.Value1);

            Assert.False(x == y);
            Assert.True(x == null);
            Assert.True(y != x);
            Assert.False(x != null);
        }

        /// <summary>
        /// Тест TypedefObject - объекты с одинаковым Type равны, с разным Type не равны.
        /// </summary>
        [Fact]
        public void TypedefObject_Equals_WhenBothNotNull_ShouldCompareTypes()
        {
            var obj1 = new TestTypedefObject(TTestValue.Value1);
            var obj2 = new TestTypedefObject(TTestValue.Value1);
            var obj3 = new TestTypedefObject(TTestValue.Value2);

            Assert.True(obj1.Equals(obj2));
            Assert.False(obj1.Equals(obj3));
            Assert.True(obj1 == obj2);
            Assert.False(obj1 == obj3);
        }

        /// <summary>
        /// Тест TypedefObject - непустой объект не равен null.
        /// </summary>
        [Fact]
        public void TypedefObject_Equals_WhenYIsNull_ShouldReturnFalse()
        {
            var x = new TestTypedefObject(TTestValue.Value1);
            TypedefObject<TTestValue>? y = null;

            Assert.False(x.Equals(y));
            Assert.False(x == y);
            Assert.True(x != y);
        }

        /// <summary>
        /// Тест TypedefObject - Equals корректно работает для прямого вызова.
        /// </summary>
        [Fact]
        public void TypedefObject_Equals_DirectCall_ShouldWorkCorrectly()
        {
            var obj1 = new TestTypedefObject(TTestValue.Value1);
            var obj2 = new TestTypedefObject(TTestValue.Value1);
            var obj3 = new TestTypedefObject(TTestValue.Value2);

            Assert.True(obj1.Equals(obj2));
            Assert.False(obj1.Equals(obj3));
            Assert.False(obj1.Equals((TypedefObject<TTestValue>?)null));
            Assert.True(obj1.Equals((object)obj2));
            Assert.False(obj1.Equals((object?)null));
            Assert.False(obj1.Equals("Value1"));
        }

        /// <summary>
        /// Тест TypedefObject - Equals с enum корректно работает.
        /// </summary>
        [Fact]
        public void TypedefObject_Equals_WithEnum_ShouldWorkCorrectly()
        {
            var obj = new TestTypedefObject(TTestValue.Value1);

            Assert.True(obj.Equals(TTestValue.Value1));
            Assert.False(obj.Equals(TTestValue.Value2));
            Assert.True(obj.Equals((object)TTestValue.Value1));
            Assert.False(obj.Equals((object)TTestValue.Value2));
            Assert.True(obj == TTestValue.Value1);
            Assert.False(obj != TTestValue.Value1);
            Assert.True(TTestValue.Value1 == obj);
            Assert.True(obj != TTestValue.Value2);
            Assert.True(TTestValue.Value2 != obj);
            Assert.False((TypedefObject<TTestValue>?)null == TTestValue.Value1);
            Assert.True((TypedefObject<TTestValue>?)null != TTestValue.Value1);
        }
    }
}
