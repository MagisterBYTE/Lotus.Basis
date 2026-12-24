using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Lotus.Core.Storage.Service
{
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
        /// Конструктор регистрирует списки из public-свойств.
        /// </summary>
        public CatalogStructure()
            : base(registerFromProperties: true)
        {
        }
    }

    /// <summary>
    /// Эмуляция прикладного сервиса: CRUD и фильтрация через <see cref="ILotusDataStorage"/>.
    /// </summary>
    public sealed class CatalogItemService
    {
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
            var nextId = _storage.Query<CatalogItem>().Select(x => x.Id).DefaultIfEmpty(0).Max() + 1;
            var item = new CatalogItem
            {
                Id = nextId,
                Name = name,
                Category = category,
                Price = price,
                IsActive = isActive,
            };

            await _storage.AddAsync(item, token).ConfigureAwait(false);
            await _storage.SaveChangesAsync(token).ConfigureAwait(false);
            return item;
        }

        /// <summary>
        /// Получить элемент по идентификатору.
        /// </summary>
        public System.Threading.Tasks.ValueTask<CatalogItem?> GetByIdAsync(int id, CancellationToken token = default)
        {
            return _storage.GetByIdAsync<CatalogItem, int>(id, token);
        }

        /// <summary>
        /// Получить элемент по имени.
        /// </summary>
        public System.Threading.Tasks.ValueTask<CatalogItem?> GetByNameAsync(string name, CancellationToken token = default)
        {
            return _storage.GetByNameAsync<CatalogItem>(name, token);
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
            _storage.Update(item);
            await _storage.SaveChangesAsync(token).ConfigureAwait(false);
            return item;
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
        /// Получить страницу каталога с фильтрацией, сортировкой и пагинацией из <see cref="Request"/>.
        /// </summary>
        public System.Threading.Tasks.Task<ResponsePage<CatalogItem>> ListAsync(Request request, CancellationToken token = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            return _storage.PageAsync(_storage.Query<CatalogItem>(), request, token);
        }

        /// <summary>
        /// Отфильтровать каталог по категории и активности.
        /// </summary>
        public IReadOnlyList<CatalogItem> Find(string? category = null, bool? isActive = null)
        {
            var query = _storage.Query<CatalogItem>();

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
        #endregion
    }
}
