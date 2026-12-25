using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading;

namespace Lotus.Core.Storage.Service
{
    /// <summary>
    /// Страна производителя.
    /// </summary>
    public class Country : ILotusIdentifierId<int>, ILotusNameable
    {
        /// <summary>
        /// Идентификатор.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Имя.
        /// </summary>
        public string Name { get; set; } = string.Empty;
    }

    /// <summary>
    /// Производитель элемента каталога.
    /// </summary>
    public class Manufacturer : ILotusIdentifierId<int>, ILotusNameable
    {
        /// <summary>
        /// Идентификатор.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Имя.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Внешний ключ страны.
        /// </summary>
        public int CountryId { get; set; }

        /// <summary>
        /// Страна производителя.
        /// </summary>
        [JsonIgnore]
        public Country? Country { get; set; }

        /// <summary>
        /// Элементы каталога производителя.
        /// </summary>
        [JsonIgnore]
        public List<CatalogItem> Items { get; set; } = [];
    }

    /// <summary>
    /// Тестовая сущность каталога для эмуляции сервиса поверх <see cref="ILotusDataStorage"/>.
    /// </summary>
    public class CatalogItem : ILotusIdentifierId<int>, ILotusNameable
    {
        /// <summary>
        /// Идентификатор.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Имя.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Категория.
        /// </summary>
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Цена.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Признак активности.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Внешний ключ производителя.
        /// </summary>
        public int ManufacturerId { get; set; }

        /// <summary>
        /// Производитель.
        /// </summary>
        [JsonIgnore]
        public Manufacturer? Manufacturer { get; set; }
    }

    /// <summary>
    /// Структура хранилища каталога.
    /// </summary>
    public class CatalogStructure : StorageStructureInMemory
    {
        /// <summary>
        /// Элементы каталога.
        /// </summary>
        public List<CatalogItem> Items { get; set; } = [];

        /// <summary>
        /// Производители.
        /// </summary>
        public List<Manufacturer> Manufacturers { get; set; } = [];

        /// <summary>
        /// Страны.
        /// </summary>
        public List<Country> Countries { get; set; } = [];

        /// <summary>
        /// Конструктор регистрирует списки из public-свойств.
        /// </summary>
        public CatalogStructure()
            : base(registerFromProperties: true)
        {
        }
    }

    /// <summary>
    /// Эмуляция прикладного сервиса: CRUD, фильтрация и Include через <see cref="ILotusDataStorage"/>.
    /// </summary>
    public sealed class CatalogItemService
    {
        #region Const
        /// <summary>
        /// Идентификатор производителя офисных товаров.
        /// </summary>
        public const int OfficeManufacturerId = 2;

        /// <summary>
        /// Идентификатор производителя комплектующих.
        /// </summary>
        public const int HardwareManufacturerId = 1;
        #endregion

        #region Fields
        private readonly ILotusDataStorage _storage;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует сервис указанным хранилищем.
        /// </summary>
        /// <param name="storage">Хранилище данных.</param>
        public CatalogItemService(ILotusDataStorage storage)
        {
            _storage = storage ?? throw new ArgumentNullException(nameof(storage));
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Создать элемент каталога.
        /// </summary>
        public async System.Threading.Tasks.Task<CatalogItem> CreateAsync(
            string name,
            string category,
            decimal price,
            bool isActive = true,
            CancellationToken token = default)
        {
            await EnsureLookupsAsync(token).ConfigureAwait(false);

            var nextId = _storage.Query<CatalogItem>().Select(x => x.Id).DefaultIfEmpty(0).Max() + 1;
            var item = new CatalogItem
            {
                Id = nextId,
                Name = name,
                Category = category,
                Price = price,
                IsActive = isActive,
                ManufacturerId = ResolveManufacturerId(category),
            };

            await _storage.AddAsync(item, token).ConfigureAwait(false);
            await _storage.SaveChangesAsync(token).ConfigureAwait(false);
            return item;
        }

        /// <summary>
        /// Получить элемент по идентификатору вместе с производителем и страной.
        /// </summary>
        public async System.Threading.Tasks.Task<CatalogItem?> GetByIdAsync(int id, CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            return await _storage.FirstOrDefaultAsync(
                QueryItemsWithManufacturer(),
                x => x.Id == id,
                token).ConfigureAwait(false);
        }

        /// <summary>
        /// Получить элемент по имени вместе с производителем и страной.
        /// </summary>
        public async System.Threading.Tasks.Task<CatalogItem?> GetByNameAsync(string name, CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            return await _storage.FirstOrDefaultAsync(
                QueryItemsWithManufacturer(),
                x => x.Name == name,
                token).ConfigureAwait(false);
        }

        /// <summary>
        /// Обновить элемент каталога.
        /// </summary>
        public async System.Threading.Tasks.Task<CatalogItem?> UpdateAsync(
            int id,
            string name,
            string category,
            decimal price,
            bool isActive,
            CancellationToken token = default)
        {
            var item = await _storage.GetByIdAsync<CatalogItem, int>(id, token).ConfigureAwait(false);
            if (item is null)
            {
                return null;
            }

            item.Name = name;
            item.Category = category;
            item.Price = price;
            item.IsActive = isActive;
            item.ManufacturerId = ResolveManufacturerId(category);
            _storage.Update(item);
            await _storage.SaveChangesAsync(token).ConfigureAwait(false);
            return await GetByIdAsync(id, token).ConfigureAwait(false);
        }

        /// <summary>
        /// Удалить элемент каталога.
        /// </summary>
        public async System.Threading.Tasks.Task<bool> DeleteAsync(int id, CancellationToken token = default)
        {
            var item = await _storage.GetByIdAsync<CatalogItem, int>(id, token).ConfigureAwait(false);
            if (item is null)
            {
                return false;
            }

            _storage.Remove(item);
            await _storage.SaveChangesAsync(token).ConfigureAwait(false);
            return true;
        }

        /// <summary>
        /// Получить страницу каталога с фильтрацией, сортировкой, пагинацией и Include производителя.
        /// </summary>
        public System.Threading.Tasks.Task<ResponsePage<CatalogItem>> ListAsync(Request request, CancellationToken token = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            return _storage.PageAsync(QueryItemsWithManufacturer(), request, token);
        }

        /// <summary>
        /// Отфильтровать каталог по категории и активности.
        /// </summary>
        public IReadOnlyList<CatalogItem> Find(string? category = null, bool? isActive = null)
        {
            var query = QueryItemsWithManufacturer();

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Filter(new FilterByProperty(nameof(CatalogItem.Category), TFilterFunction.Equals, category));
            }

            if (isActive is not null)
            {
                query = query.Filter(new FilterByProperty(
                    nameof(CatalogItem.IsActive),
                    TFilterFunction.Equals,
                    isActive.Value ? "true" : "false"));
            }

            return query.OrderBy(x => x.Id).ToArray();
        }

        /// <summary>
        /// Получить производителей вместе с элементами каталога, производителем элемента и страной.
        /// </summary>
        public IReadOnlyList<Manufacturer> GetManufacturers()
        {
            return _storage.Query<Manufacturer>(q => q
                    .Include(m => m.Country)
                    .Include(m => m.Items)
                    .ThenInclude(i => i.Manufacturer)
                    .ThenInclude(m => m.Country))
                .OrderBy(x => x.Id)
                .ToArray();
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Запрос элементов каталога с Include производителя и ThenInclude страны.
        /// </summary>
        private IQueryable<CatalogItem> QueryItemsWithManufacturer()
        {
            return _storage.Query<CatalogItem>(q => q
                .Include(x => x.Manufacturer)
                .ThenInclude(m => m.Country));
        }

        /// <summary>
        /// Создать справочники стран и производителей, если их ещё нет.
        /// </summary>
        private async System.Threading.Tasks.Task EnsureLookupsAsync(CancellationToken token)
        {
            if (_storage.Query<Country>().Any() && _storage.Query<Manufacturer>().Any())
            {
                return;
            }

            if (!_storage.Query<Country>().Any())
            {
                await _storage.AddRangeAsync(
                [
                    new Country { Id = 1, Name = "USA" },
                    new Country { Id = 2, Name = "Germany" },
                ], token).ConfigureAwait(false);
            }

            if (!_storage.Query<Manufacturer>().Any())
            {
                await _storage.AddRangeAsync(
                [
                    new Manufacturer { Id = HardwareManufacturerId, Name = "Acme", CountryId = 1 },
                    new Manufacturer { Id = OfficeManufacturerId, Name = "OfficePro", CountryId = 2 },
                ], token).ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Выбрать производителя по категории каталога.
        /// </summary>
        private static int ResolveManufacturerId(string category)
        {
            return string.Equals(category, "Hardware", StringComparison.OrdinalIgnoreCase)
                ? HardwareManufacturerId
                : OfficeManufacturerId;
        }
        #endregion
    }
}
