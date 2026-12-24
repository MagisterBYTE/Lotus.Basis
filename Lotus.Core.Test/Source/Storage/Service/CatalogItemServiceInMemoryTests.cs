namespace Lotus.Core.Storage.Service
{
    /// <summary>
    /// Эмуляция сервиса каталога на in-memory хранилище.
    /// </summary>
    public class CatalogItemServiceInMemoryTests : CatalogItemServiceTestsBase
    {
        private DataStorageInMemory? _storage;

        /// <inheritdoc/>
        protected override CatalogItemService CreateService()
        {
            _storage ??= new DataStorageInMemory(new CatalogStructure());
            return new CatalogItemService(_storage);
        }

        [Fact]
        public async System.Threading.Tasks.Task SameStorage_KeepsMutationsWithoutFile()
        {
            var service = CreateService();
            var created = await service.CreateAsync("Sticker", "Office", 1m);

            var again = CreateService();
            var loaded = await again.GetByIdAsync(created.Id);

            Assert.NotNull(loaded);
            Assert.Equal("Sticker", loaded!.Name);
            Assert.IsType<DataStorageInMemory>(_storage);
        }
    }
}
