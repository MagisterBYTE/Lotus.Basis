using System;
using System.IO;
using System.Linq;
using ThreadingTask = System.Threading.Tasks.Task;

namespace Lotus.Core.Storage.Service
{
    /// <summary>
    /// Эмуляция сервиса каталога на файловом JSON-хранилище.
    /// </summary>
    public class CatalogItemServiceFileJsonTests : CatalogItemServiceTestsBase, IDisposable
    {
        private readonly string _tempDirectory;
        private readonly string _jsonPath;

        /// <summary>
        /// Конструктор создаёт временный JSON-файл для хранилища.
        /// </summary>
        public CatalogItemServiceFileJsonTests()
        {
            _tempDirectory = Path.Combine(Path.GetTempPath(), $"lotus-catalog-json-{Guid.NewGuid():N}");
            Directory.CreateDirectory(_tempDirectory);
            _jsonPath = Path.Combine(_tempDirectory, "catalog.json");
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            if (Directory.Exists(_tempDirectory))
            {
                Directory.Delete(_tempDirectory, recursive: true);
            }
        }

        /// <inheritdoc/>
        protected override CatalogItemService CreateService()
        {
            return new CatalogItemService(OpenStorage());
        }

        [Fact]
        public async ThreadingTask JsonFile_PersistsCrudAcrossServiceRestart()
        {
            var writer = CreateService();
            var notebook = await writer.CreateAsync("Notebook", "Office", 12.5m);
            var mouse = await writer.CreateAsync("Mouse", "Hardware", 25m);
            await writer.UpdateAsync(notebook.Id, "Notebook Pro", "Office", 18m, isActive: true);
            Assert.True(await writer.DeleteAsync(mouse.Id));

            Assert.True(System.IO.File.Exists(_jsonPath));

            var reader = new CatalogItemService(OpenStorage());
            var restored = await reader.GetByIdAsync(notebook.Id);

            Assert.NotNull(restored);
            Assert.Equal("Notebook Pro", restored!.Name);
            Assert.Equal(18m, restored.Price);
            Assert.Equal("OfficePro", restored.Manufacturer!.Name);
            Assert.Equal("Germany", restored.Manufacturer.Country!.Name);
            Assert.Null(await reader.GetByIdAsync(mouse.Id));
            Assert.Single((await reader.ListAsync(new Request())).Payload);
        }

        [Fact]
        public async ThreadingTask JsonFile_PersistsFilteredListAfterReload()
        {
            var writer = CreateService();
            await SeedCatalogAsync(writer);

            var reader = new CatalogItemService(OpenStorage());
            var office = reader.Find(category: "Office");

            Assert.Equal(2, office.Count);
            Assert.Contains(office, x => x.Name == "Notebook");
            Assert.Contains(office, x => x.Name == "Pen");

            var request = new Request()
                .AddFilter(new FilterByProperty(nameof(CatalogItem.IsActive), TFilterFunction.Equals, "true"))
                .AddSort(nameof(CatalogItem.Name));
            var page = await reader.ListAsync(request);

            Assert.Equal(3, page.PageInfo.TotalCount);
            Assert.Equal(["Mouse", "Notebook", "Pen"], page.Payload.Select(x => x.Name).ToArray());
            Assert.All(page.Payload, item => Assert.NotNull(item.Manufacturer?.Country));

            var manufacturers = reader.GetManufacturers();
            Assert.Equal("USA", manufacturers.Single(x => x.Name == "Acme").Country!.Name);
            Assert.Contains(manufacturers.Single(x => x.Name == "OfficePro").Items, x => x.Name == "Pen");
        }

        private DataStorageFile OpenStorage()
        {
            var storage = new DataStorageFile(new CatalogStructure(), _jsonPath);
            storage.Load();
            return storage;
        }
    }
}
