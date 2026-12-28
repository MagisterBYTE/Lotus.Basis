using System;

namespace Lotus.Core.ECS
{
    /// <summary>
    /// Тесты для критических участков ECS системы.
    /// </summary>
    public class EcsCriticalTests
    {
        /// <summary>
        /// Служебный класс для тестирования.
        /// </summary>
        public struct TTestComponent
        {
            public int Value;
        }

        /// <summary>
        /// Тест GetEntity - возвращает Null для несуществующего индекса.
        /// </summary>
        [Fact]
        public void GetEntity_WithNonExistentId_ReturnsDummyEntity()
        {
            var world = new CEcsWorld();
            var entity = world.NewEntity();

            var nonExistentId = entity.Index + 1000;
            var result = world.GetEntity(nonExistentId);

            Assert.True(result.IsNull);
        }

        /// <summary>
        /// Тест GetEntity - возвращает правильную сущность для существующего индекса.
        /// </summary>
        [Fact]
        public void GetEntity_WithExistentId_ReturnsCorrectEntity()
        {
            var world = new CEcsWorld();
            var entity = world.NewEntity();

            var result = world.GetEntity(entity.Index);

            Assert.Equal(entity, result);
        }

        /// <summary>
        /// Тест RemoveEntity - корректно удаляет сущность и обновляет индексы.
        /// </summary>
        [Fact]
        public void RemoveEntity_RemovesEntityAndUpdatesIndices()
        {
            var world = new CEcsWorld();
            var entity1 = world.NewEntity();
            var entity2 = world.NewEntity();
            var entity3 = world.NewEntity();

            Assert.Equal(3, world.CountEntity);
            Assert.True(world.IsAlive(entity2));

            world.RemoveEntity(entity2);

            Assert.Equal(2, world.CountEntity);
            Assert.False(world.IsAlive(entity2));
            Assert.True(world.GetEntity(entity2.Index).IsNull);
            Assert.True(world.IsAlive(entity1));
            Assert.True(world.IsAlive(entity3));
        }

        /// <summary>
        /// Тест AddComponent - выбрасывает исключение при попытке добавить существующий компонент.
        /// </summary>
        [Fact]
        public void AddComponent_WithExistingComponent_ThrowsException()
        {
            var world = new CEcsWorld();
            var entity = world.NewEntity();

            world.AddComponent<TTestComponent>(entity);
            ref var component = ref world.GetComponent<TTestComponent>(entity);
            component.Value = 100;

            Assert.Throws<InvalidOperationException>(() =>
            {
                world.AddComponent<TTestComponent>(entity);
            });
        }

        /// <summary>
        /// Тест GetComponent - выбрасывает исключение для несуществующего компонента.
        /// </summary>
        [Fact]
        public void GetComponent_WithNonExistentComponent_ThrowsException()
        {
            var world = new CEcsWorld();
            var entity = world.NewEntity();

            Assert.Throws<InvalidOperationException>(() =>
            {
                world.GetComponent<TTestComponent>(entity);
            });
        }

        /// <summary>
        /// Тест GetOrAddComponent - возвращает существующий компонент.
        /// </summary>
        [Fact]
        public void GetOrAddComponent_WithExistingComponent_ReturnsExisting()
        {
            var world = new CEcsWorld();
            var entity = world.NewEntity();

            ref var component1 = ref world.GetOrAddComponent<TTestComponent>(entity);
            component1.Value = 100;

            ref var component2 = ref world.GetOrAddComponent<TTestComponent>(entity);

            Assert.Equal(100, component2.Value);
            Assert.Equal(1, world.GetComponentData<TTestComponent>()!.Count);
        }

        /// <summary>
        /// Тест GetOrAddComponent - создает новый компонент если не существует.
        /// </summary>
        [Fact]
        public void GetOrAddComponent_WithNonExistentComponent_CreatesNew()
        {
            var world = new CEcsWorld();
            var entity = world.NewEntity();

            ref var component = ref world.GetOrAddComponent<TTestComponent>(entity);
            component.Value = 200;

            Assert.Equal(200, component.Value);
            Assert.True(world.HasComponent<TTestComponent>(entity));
        }

        /// <summary>
        /// Тест RemoveComponent - корректно удаляет компонент и обновляет счетчик.
        /// </summary>
        [Fact]
        public void RemoveComponent_RemovesComponentAndUpdatesCount()
        {
            var world = new CEcsWorld();
            var entity = world.NewEntity();

            world.AddComponent<TTestComponent>(entity);
            Assert.True(world.HasComponent<TTestComponent>(entity));
            Assert.Equal(1, world.GetComponentCount(entity));

            world.RemoveComponent<TTestComponent>(entity);
            Assert.False(world.HasComponent<TTestComponent>(entity));
            Assert.Equal(0, world.GetComponentCount(entity));
        }

        /// <summary>
        /// Тест RemoveEntity - корректно обрабатывает удаление сущности с компонентами.
        /// </summary>
        [Fact]
        public void RemoveEntity_WithComponents_HandlesCorrectly()
        {
            var world = new CEcsWorld();
            var entity = world.NewEntity();

            world.AddComponent<TTestComponent>(entity);
            Assert.True(world.HasComponent<TTestComponent>(entity));

            world.RemoveEntity(entity);
            Assert.False(world.IsAlive(entity));
        }

        /// <summary>
        /// Тест IsAlive - корректно проверяет существование сущности.
        /// </summary>
        [Fact]
        public void ContainsEntity_ChecksExistenceCorrectly()
        {
            var world = new CEcsWorld();
            var entity = world.NewEntity();

            Assert.True(world.IsAlive(entity));
        }
    }
}
