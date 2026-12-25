using System.Linq;
using ThreadingTask = System.Threading.Tasks.Task;

namespace Lotus.Core.Storage.Service
{
    /// <summary>
    /// Общие сценарии сервиса каталога: CRUD и фильтрация через <see cref="ILotusDataStorage"/>.
    /// </summary>
    public abstract class CatalogItemServiceTestsBase
    {
        /// <summary>
        /// Создать сервис с конкретным хранилищем.
        /// </summary>
        protected abstract CatalogItemService CreateService();

        [Fact]
        public async ThreadingTask Create_Get_Update_Delete_Work()
        {
            var service = CreateService();

            var created = await service.CreateAsync("Notebook", "Office", 12.5m);
            Assert.Equal(1, created.Id);
            Assert.Equal("Notebook", created.Name);

            var loaded = await service.GetByIdAsync(created.Id);
            Assert.NotNull(loaded);
            Assert.Equal("Office", loaded!.Category);
            Assert.Equal("OfficePro", loaded.Manufacturer!.Name);
            Assert.Equal("Germany", loaded.Manufacturer.Country!.Name);
            Assert.Equal("Notebook", (await service.GetByNameAsync("Notebook"))!.Name);

            var updated = await service.UpdateAsync(created.Id, "Notebook Pro", "Office", 18m, isActive: false);
            Assert.NotNull(updated);
            Assert.Equal("Notebook Pro", updated!.Name);
            Assert.Equal(18m, updated.Price);
            Assert.False(updated.IsActive);

            Assert.True(await service.DeleteAsync(created.Id));
            Assert.Null(await service.GetByIdAsync(created.Id));
            Assert.False(await service.DeleteAsync(created.Id));
        }

        [Fact]
        public async ThreadingTask Find_FiltersByCategoryAndActive()
        {
            var service = CreateService();
            await SeedCatalogAsync(service);

            var office = service.Find(category: "Office");
            Assert.Equal(2, office.Count);
            Assert.All(office, x => Assert.Equal("Office", x.Category));

            var activeHardware = service.Find(category: "Hardware", isActive: true);
            Assert.Single(activeHardware);
            Assert.Equal("Mouse", activeHardware[0].Name);

            var inactive = service.Find(isActive: false);
            Assert.Single(inactive);
            Assert.Equal("Legacy Cable", inactive[0].Name);
        }

        [Fact]
        public async ThreadingTask ListAsync_AppliesFilterSortAndPaging()
        {
            var service = CreateService();
            await SeedCatalogAsync(service);

            var request = new Request()
                .AddFilter(new FilterByProperty(nameof(CatalogItem.Category), TFilterFunction.Equals, "Office"))
                .AddFilter(new FilterByProperty(nameof(CatalogItem.Price), TFilterFunction.GreaterThanOrEqual, "10"))
                .AddSort(nameof(CatalogItem.Price), isDesc: true)
                .SetPage(0, 1);

            var page = await service.ListAsync(request);

            Assert.Equal(2, page.PageInfo.TotalCount);
            Assert.Single(page.Payload);
            Assert.Equal("Pen", page.Payload.First().Name);
            Assert.Equal(15m, page.Payload.First().Price);
            Assert.Equal("OfficePro", page.Payload.First().Manufacturer!.Name);
            Assert.Equal("Germany", page.Payload.First().Manufacturer!.Country!.Name);
        }

        [Fact]
        public async ThreadingTask ListAsync_ContainsFilter_MatchesName()
        {
            var service = CreateService();
            await SeedCatalogAsync(service);

            var request = new Request()
                .AddFilter(new FilterByProperty(nameof(CatalogItem.Name), TFilterFunction.Contains, "Note"))
                .AddSort(nameof(CatalogItem.Name));

            var page = await service.ListAsync(request);

            Assert.Single(page.Payload);
            Assert.Equal("Notebook", page.Payload.First().Name);
        }

        [Fact]
        public async ThreadingTask Update_MissingItem_ReturnsNull()
        {
            var service = CreateService();

            var updated = await service.UpdateAsync(42, "Missing", "Office", 1m, true);

            Assert.Null(updated);
        }

        [Fact]
        public async ThreadingTask GetById_Include_ThenInclude_LoadsManufacturerAndCountry()
        {
            var service = CreateService();
            await SeedCatalogAsync(service);

            var notebook = await service.GetByIdAsync(1);
            var mouse = await service.GetByNameAsync("Mouse");

            Assert.NotNull(notebook);
            Assert.Equal("OfficePro", notebook!.Manufacturer!.Name);
            Assert.Equal("Germany", notebook.Manufacturer.Country!.Name);

            Assert.NotNull(mouse);
            Assert.Equal("Acme", mouse!.Manufacturer!.Name);
            Assert.Equal("USA", mouse.Manufacturer.Country!.Name);
        }

        [Fact]
        public async ThreadingTask GetManufacturers_Include_ThenInclude_LoadsItemsAndNestedCountry()
        {
            var service = CreateService();
            await SeedCatalogAsync(service);

            var manufacturers = service.GetManufacturers();

            Assert.Equal(2, manufacturers.Count);

            var acme = manufacturers.Single(x => x.Name == "Acme");
            Assert.Equal("USA", acme.Country!.Name);
            Assert.Equal(2, acme.Items.Count);
            Assert.Contains(acme.Items, x => x.Name == "Mouse");
            Assert.Contains(acme.Items, x => x.Name == "Legacy Cable");
            Assert.All(acme.Items, item =>
            {
                Assert.Equal("Acme", item.Manufacturer!.Name);
                Assert.Equal("USA", item.Manufacturer.Country!.Name);
            });

            var officePro = manufacturers.Single(x => x.Name == "OfficePro");
            Assert.Equal("Germany", officePro.Country!.Name);
            Assert.Equal(2, officePro.Items.Count);
            Assert.All(officePro.Items, item => Assert.Equal("Office", item.Category));
        }

        /// <summary>
        /// Заполнить каталог типовым набором данных.
        /// </summary>
        protected static async ThreadingTask SeedCatalogAsync(CatalogItemService service)
        {
            await service.CreateAsync("Notebook", "Office", 12.5m);
            await service.CreateAsync("Pen", "Office", 15m);
            await service.CreateAsync("Mouse", "Hardware", 25m);
            await service.CreateAsync("Legacy Cable", "Hardware", 3m, isActive: false);
        }
    }
}
