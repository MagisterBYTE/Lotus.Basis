using System;
using System.Collections.Generic;
using System.Linq;

namespace Lotus.Core.Storage.InMemory
{
    /// <summary>
    /// Тесты для <see cref="StorageStructureInMemory"/>.
    /// </summary>
    public class StorageStructureInMemoryTests
    {
        private class Item : ILotusIdentifierId<int>
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
        }

        private class OtherItem : ILotusIdentifierId<int>
        {
            public int Id { get; set; }
        }

        private class TypedStructure : StorageStructureInMemory
        {
            public List<Item>? Items { get; set; }

            public TypedStructure()
                : base(registerFromProperties: true)
            {
            }
        }

        [Fact]
        public void RegisterFromProperties_CreatesNullListProperty()
        {
            var structure = new TypedStructure();

            Assert.NotNull(structure.Items);
            Assert.True(structure.IsRegistered<Item>());
            Assert.Same(structure.Items, structure.GetEntitiesList<Item>());
        }

        [Fact]
        public void GetOrCreateList_RegistersOnDemand()
        {
            var structure = new StorageStructureInMemory();

            Assert.False(structure.IsRegistered<Item>());
            var list = structure.GetOrCreateList<Item>();

            Assert.True(structure.IsRegistered<Item>());
            Assert.Same(list, structure.GetOrCreateList<Item>());
            Assert.Null(structure.GetEntities<OtherItem>());
        }

        [Fact]
        public void Register_ThrowsWhenListIsNull()
        {
            var structure = new StorageStructureInMemory();

            Assert.Throws<ArgumentNullException>(() => structure.Register<Item>(null!));
        }

        [Fact]
        public void ReplaceListContent_ClearsAndCopies()
        {
            var structure = new StorageStructureInMemory();
            structure.GetOrCreateList<Item>().Add(new Item { Id = 1, Name = "Old" });

            structure.ReplaceListContent(
            [
                new Item { Id = 2, Name = "New" },
            ]);

            var items = structure.GetEntitiesList<Item>();
            Assert.Single(items);
            Assert.Equal(2, items[0].Id);
        }

        [Fact]
        public void CopyListsFrom_ReplacesTargetContent()
        {
            var source = new TypedStructure();
            source.Items!.Add(new Item { Id = 1, Name = "FromSource" });

            var target = new TypedStructure();
            target.Items!.Add(new Item { Id = 9, Name = "Stale" });

            target.CopyListsFrom(source);

            Assert.Single(target.Items);
            Assert.Equal("FromSource", target.Items[0].Name);
            Assert.Same(target.Items, target.GetEntitiesList<Item>());
        }

        [Fact]
        public void GetEntities_ReturnsQueryableForRegisteredType()
        {
            var structure = new TypedStructure();
            structure.Items!.Add(new Item { Id = 1, Name = "A" });

            var query = structure.GetEntities<Item>();

            Assert.NotNull(query);
            Assert.Equal("A", query!.Single().Name);
        }
    }
}
