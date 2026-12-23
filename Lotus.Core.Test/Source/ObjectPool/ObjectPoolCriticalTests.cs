using System;

namespace Lotus.Core.ObjectPool
{
    /// <summary>
    /// Тесты для критических участков ObjectPool.
    /// </summary>
    public class ObjectPoolCriticalTests
    {
        /// <summary>
        /// Служебный класс для тестирования.
        /// </summary>
        private class TestPoolObject : ILotusPoolObject
        {
            private bool _isPoolObject;

            public int Value { get; set; }

            public bool OnPoolTakeCalled { get; private set; }

            public bool OnPoolReleaseCalled { get; private set; }

            public bool IsPoolObject => _isPoolObject;

            public void OnPoolTake()
            {
                _isPoolObject = true;
                OnPoolTakeCalled = true;
            }

            public void OnPoolRelease()
            {
                _isPoolObject = false;
                OnPoolReleaseCalled = true;
            }
        }

        /// <summary>
        /// Тест Take - корректная выдача объекта из предварительно заполненного пула.
        /// </summary>
        [Fact]
        public void Take_WithPoolObjects_ReturnsCorrectObject()
        {
            var manager = new PoolManager<TestPoolObject>(5, () => new TestPoolObject { Value = 100 });

            var poolObject = manager.Take();

            Assert.NotNull(poolObject);
            Assert.Equal(100, poolObject.Value);
            Assert.True(poolObject.OnPoolTakeCalled);
            Assert.True(poolObject.IsPoolObject);
            Assert.Equal(4, manager.AvailableCount);
        }

        /// <summary>
        /// Тест Take - автоматическое расширение пула при пустом пуле.
        /// </summary>
        [Fact]
        public void Take_WithEmptyPool_ResizesPool()
        {
            var initialCapacity = 2;
            var manager = new PoolManager<TestPoolObject>(initialCapacity, () => new TestPoolObject());

            var obj1 = manager.Take();
            var obj2 = manager.Take();
            var obj3 = manager.Take();

            Assert.NotNull(obj1);
            Assert.NotNull(obj2);
            Assert.NotNull(obj3);
            Assert.True(manager.Capacity > initialCapacity);
        }

        /// <summary>
        /// Тест Release - возврат объекта в пул.
        /// </summary>
        [Fact]
        public void Release_WithPoolObject_ReturnsToPool()
        {
            var manager = new PoolManager<TestPoolObject>(5, () => new TestPoolObject { Value = 100 });
            var poolObject = manager.Take();
            var initialCount = manager.AvailableCount;

            var released = manager.Release(poolObject);

            Assert.True(released);
            Assert.True(poolObject.OnPoolReleaseCalled);
            Assert.False(poolObject.IsPoolObject);
            Assert.Equal(initialCount + 1, manager.AvailableCount);
        }

        /// <summary>
        /// Тест Take и Release - циклическое использование объектов.
        /// </summary>
        [Fact]
        public void TakeAndRelease_CyclicUsage_WorksCorrectly()
        {
            var manager = new PoolManager<TestPoolObject>(3, () => new TestPoolObject { Value = 50 });

            var obj1 = manager.Take();
            obj1.Value = 200;
            manager.Release(obj1);

            var obj2 = manager.Take();
            obj2.Value = 300;
            manager.Release(obj2);

            var obj3 = manager.Take();

            Assert.NotNull(obj3);
            Assert.Equal(2, manager.AvailableCount);
        }

        /// <summary>
        /// Тест PoolManagerBase - базовый функционал без OnPoolTake/OnPoolRelease.
        /// </summary>
        [Fact]
        public void PoolManagerBase_Take_WorksWithoutPoolObjectInterface()
        {
            var manager = new PoolManagerBase<TestPoolObject>(3, () => new TestPoolObject { Value = 100 });

            var poolObject = manager.Take();

            Assert.NotNull(poolObject);
            Assert.False(poolObject.OnPoolTakeCalled);
        }

        /// <summary>
        /// Тест Rent - автоматический возврат объекта при выходе из блока using.
        /// </summary>
        [Fact]
        public void Rent_WithUsing_ReturnsObjectToPool()
        {
            var manager = new PoolManager<TestPoolObject>(2, () => new TestPoolObject { Value = 7 });

            TestPoolObject rented;
            using (manager.Rent(out rented))
            {
                Assert.NotNull(rented);
                Assert.Equal(1, manager.AvailableCount);
            }

            Assert.Equal(2, manager.AvailableCount);
            Assert.True(rented.OnPoolReleaseCalled);
        }
    }
}
