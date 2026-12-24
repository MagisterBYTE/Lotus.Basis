using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core
{
    /** \addtogroup CoreStorage
    *@{*/
    /// <summary>
    /// Основной интерфейс совмещения концепции хранения данных и универсального доступа для управления сущностями хранилища.
    /// </summary>
    public interface ILotusDataStorage : ILotusStorage
    {
        /// <summary>
        /// Получить провайдер данных указанной сущности.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <returns>Провайдер данных.</returns>
        IQueryable<TEntity> Query<TEntity>() where TEntity : class;

        /// <summary>
        /// Получить провайдер данных указанной сущности с включением навигационных свойств.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="include">Конфигурация Include (например, <c>q => q.Include(u => u.Role)</c>).</param>
        /// <returns>Провайдер данных.</returns>
        IQueryable<TEntity> Query<TEntity>(Action<ILotusIncludeBuilder<TEntity>> include) where TEntity : class;

        /// <summary>
        /// Производит поиск сущности в БД или локальном хранилище по идентификатору.
        /// Если сущность ещё не добавлена в БД, но уже отслеживается в хранилище, вернёт её экземпляр.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <typeparam name="TKey">Тип идентификатора.</typeparam>
        /// <param name="id">Идентификатор сущности.</param>
        /// <returns>Найденная сущность или <c>null</c>.</returns>
        TEntity? GetById<TEntity, TKey>(TKey id)
            where TEntity : class, ILotusIdentifierId<TKey>
            where TKey : notnull, IEquatable<TKey>;

        /// <summary>
        /// Асинхронно производит поиск сущности в БД или локальном хранилище по идентификатору.
        /// Если сущность ещё не добавлена в БД, но уже отслеживается в хранилище, вернёт её экземпляр.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <typeparam name="TKey">Тип идентификатора.</typeparam>
        /// <param name="id">Идентификатор сущности.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Найденная сущность или <c>null</c>.</returns>
        ValueTask<TEntity?> GetByIdAsync<TEntity, TKey>(TKey id, CancellationToken token = default)
            where TEntity : class, ILotusIdentifierId<TKey>
            where TKey : notnull, IEquatable<TKey>;

        /// <summary>
        /// Производит поиск сущностей в БД или локальном хранилище по списку идентификаторов.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <typeparam name="TKey">Тип идентификатора.</typeparam>
        /// <param name="ids">Список идентификаторов.</param>
        /// <returns>Список найденных сущностей.</returns>
        IList<TEntity> GetByIds<TEntity, TKey>(IEnumerable<TKey> ids)
            where TEntity : class, ILotusIdentifierId<TKey>
            where TKey : notnull, IEquatable<TKey>;

        /// <summary>
        /// Асинхронно производит поиск сущностей в БД или локальном хранилище по списку идентификаторов.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <typeparam name="TKey">Тип идентификатора.</typeparam>
        /// <param name="ids">Список идентификаторов.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Список найденных сущностей.</returns>
        ValueTask<IList<TEntity>> GetByIdsAsync<TEntity, TKey>(IEnumerable<TKey> ids, CancellationToken token = default)
            where TEntity : class, ILotusIdentifierId<TKey>
            where TKey : notnull, IEquatable<TKey>;

        /// <summary>
        /// Производит поиск сущности в БД или локальном хранилище по её имени.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="name">Имя сущности.</param>
        /// <returns>Найденная сущность или <c>null</c>.</returns>
        TEntity? GetByName<TEntity>(string name) where TEntity : class, ILotusNameable;

        /// <summary>
        /// Асинхронно производит поиск сущности в БД или локальном хранилище по её имени.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="name">Имя сущности.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Найденная сущность или <c>null</c>.</returns>
        ValueTask<TEntity?> GetByNameAsync<TEntity>(string name, CancellationToken token = default)
            where TEntity : class, ILotusNameable;

        /// <summary>
        /// Производит поиск сущности в БД или локальном хранилище по идентификатору.
        /// Если сущность отсутствует, она будет создана с указанным идентификатором и добавлена в хранилище.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <typeparam name="TKey">Тип идентификатора.</typeparam>
        /// <param name="id">Идентификатор сущности.</param>
        /// <returns>Найденная или созданная сущность.</returns>
        TEntity GetOrAdd<TEntity, TKey>(TKey id)
            where TEntity : class, ILotusIdentifierId<TKey>, new()
            where TKey : notnull, IEquatable<TKey>;

        /// <summary>
        /// Асинхронно производит поиск сущности в БД или локальном хранилище по идентификатору.
        /// Если сущность отсутствует, она будет создана с указанным идентификатором и добавлена в хранилище.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <typeparam name="TKey">Тип идентификатора.</typeparam>
        /// <param name="id">Идентификатор сущности.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Найденная или созданная сущность.</returns>
        ValueTask<TEntity> GetOrAddAsync<TEntity, TKey>(TKey id, CancellationToken token = default)
            where TEntity : class, ILotusIdentifierId<TKey>, new()
            where TKey : notnull, IEquatable<TKey>;

        /// <summary>
        /// Добавить сущность в хранилище.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="entity">Сущность.</param>
        /// <returns>Добавленная сущность.</returns>
        TEntity Add<TEntity>(TEntity entity) where TEntity : class;

        /// <summary>
        /// Асинхронно добавить сущность в хранилище.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="entity">Сущность.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Добавленная сущность.</returns>
        ValueTask<TEntity> AddAsync<TEntity>(TEntity entity, CancellationToken token = default)
            where TEntity : class;

        /// <summary>
        /// Добавить или обновить сущность в хранилище.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <typeparam name="TKey">Тип идентификатора.</typeparam>
        /// <param name="entity">Сущность.</param>
        /// <returns>Созданная или обновленная сущность.</returns>
        TEntity AddOrUpdate<TEntity, TKey>(TEntity entity)
            where TEntity : class, ILotusIdentifierId<TKey>, new()
            where TKey : notnull, IEquatable<TKey>;

        /// <summary>
        /// Асинхронно добавить или обновить сущность в хранилище.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <typeparam name="TKey">Тип идентификатора.</typeparam>
        /// <param name="entity">Сущность.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Созданная или обновленная сущность.</returns>
        ValueTask<TEntity> AddOrUpdateAsync<TEntity, TKey>(TEntity entity, CancellationToken token = default)
            where TEntity : class, ILotusIdentifierId<TKey>, new()
            where TKey : notnull, IEquatable<TKey>;

        /// <summary>
        /// Добавить список сущностей в хранилище.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="entities">Список сущностей.</param>
        void AddRange<TEntity>(IEnumerable<TEntity> entities) where TEntity : class;

        /// <summary>
        /// Асинхронно добавить список сущностей в хранилище.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="entities">Список сущностей.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Задача выполнения.</returns>
        Task AddRangeAsync<TEntity>(IEnumerable<TEntity> entities, CancellationToken token = default)
            where TEntity : class;

        /// <summary>
        /// Обновить указанную сущность в хранилище.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="entity">Сущность.</param>
        /// <returns>Обновлённая сущность.</returns>
        TEntity Update<TEntity>(TEntity entity) where TEntity : class;

        /// <summary>
        /// Обновить указанные сущности в хранилище.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="entities">Список сущностей.</param>
        void UpdateRange<TEntity>(IEnumerable<TEntity> entities) where TEntity : class;

        /// <summary>
        /// Удалить указанную сущность из хранилища.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="entity">Сущность.</param>
        void Remove<TEntity>(TEntity entity) where TEntity : class;

        /// <summary>
        /// Удалить указанные сущности из хранилища.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="entities">Список сущностей.</param>
        void RemoveRange<TEntity>(IEnumerable<TEntity> entities) where TEntity : class;

        /// <summary>
        /// Синхронизирует коллекцию связанных объектов. Добавляет новые объекты (есть в новой коллекции и отсутствуют в старой)
        /// и удаляет старые (есть в старой коллекции и отсутствуют в новой).
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <typeparam name="TKey">Тип идентификатора.</typeparam>
        /// <param name="entities">Список сущностей.</param>
        void SyncRelatedCollections<TEntity, TKey>(IEnumerable<TEntity> entities)
            where TEntity : class, ILotusIdentifierId<TKey>, new()
            where TKey : notnull, IEquatable<TKey>;

        #region IQueryable
        /// <summary>
        /// Асинхронное получение единственного элемента по запросу.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>Единственный элемент или <c>null</c>.</returns>
        Task<TEntity?> SingleOrDefaultAsync<TEntity>(CancellationToken cancellationToken = default)
            where TEntity : class;

        /// <summary>
        /// Асинхронное получение единственного элемента по запросу с условием.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="predicate">Условие фильтрации.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>Единственный элемент или <c>null</c>.</returns>
        Task<TEntity?> SingleOrDefaultAsync<TEntity>(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
            where TEntity : class;

        /// <summary>
        /// Асинхронное получение единственного элемента из переданного запроса.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>Единственный элемент или <c>null</c>.</returns>
        Task<TEntity?> SingleOrDefaultAsync<TEntity>(IQueryable<TEntity> query, CancellationToken cancellationToken = default)
            where TEntity : class;

        /// <summary>
        /// Асинхронное получение единственного элемента из переданного запроса с условием.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <param name="predicate">Условие фильтрации.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>Единственный элемент или <c>null</c>.</returns>
        Task<TEntity?> SingleOrDefaultAsync<TEntity>(IQueryable<TEntity> query, Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
            where TEntity : class;

        /// <summary>
        /// Асинхронное получение первого элемента по запросу.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>Первый элемент или <c>null</c>.</returns>
        Task<TEntity?> FirstOrDefaultAsync<TEntity>(CancellationToken cancellationToken = default)
            where TEntity : class;

        /// <summary>
        /// Асинхронное получение первого элемента по запросу с условием.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="predicate">Условие фильтрации.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>Первый элемент или <c>null</c>.</returns>
        Task<TEntity?> FirstOrDefaultAsync<TEntity>(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
            where TEntity : class;

        /// <summary>
        /// Асинхронное получение первого элемента из переданного запроса.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>Первый элемент или <c>null</c>.</returns>
        Task<TEntity?> FirstOrDefaultAsync<TEntity>(IQueryable<TEntity> query, CancellationToken cancellationToken = default)
            where TEntity : class;

        /// <summary>
        /// Асинхронное получение первого элемента из переданного запроса с условием.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <param name="predicate">Условие фильтрации.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>Первый элемент или <c>null</c>.</returns>
        Task<TEntity?> FirstOrDefaultAsync<TEntity>(IQueryable<TEntity> query, Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
            where TEntity : class;
        #endregion

        #region Paging
        /// <summary>
        /// Получение постраничных данных с применением фильтрации, сортировки из запроса и проекцией в <typeparamref name="TResponse"/>.
        /// </summary>
        /// <remarks>
        /// Если запрос не отсортирован ни в <paramref name="query"/>, ни в <paramref name="request"/>, реализация должна
        /// применить детерминированную сортировку по умолчанию (например, по первичному ключу <c>Id</c>, если сущность реализует
        /// <see cref="ILotusIdentifierId{TKey}"/>), чтобы гарантировать стабильный порядок страниц в БД.
        /// </remarks>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <typeparam name="TResponse">Тип данных ответа.</typeparam>
        /// <param name="query">Исходный запрос.</param>
        /// <param name="request">Параметры фильтрации, сортировки и пагинации.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Постраничный ответ.</returns>
        Task<ResponsePage<TResponse>> PageAsync<TEntity, TResponse>(IQueryable<TEntity> query, Request request, CancellationToken token = default)
            where TEntity : class
            where TResponse : class;

        /// <summary>
        /// Получение постраничных данных с применением фильтрации и сортировки из запроса.
        /// </summary>
        /// <remarks>
        /// Если запрос не отсортирован ни в <paramref name="query"/>, ни в <paramref name="request"/>, реализация должна
        /// применить детерминированную сортировку по умолчанию (например, по <c>Id</c>).
        /// </remarks>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Исходный запрос.</param>
        /// <param name="request">Параметры фильтрации, сортировки и пагинации.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Постраничный ответ.</returns>
        Task<ResponsePage<TEntity>> PageAsync<TEntity>(IQueryable<TEntity> query, Request request, CancellationToken token = default)
            where TEntity : class;

        /// <summary>
        /// Получение постраничных данных с указанием номера и размера страницы и проекцией в <typeparamref name="TResponse"/>.
        /// </summary>
        /// <remarks>
        /// Если <paramref name="query"/> не отсортирован, реализация должна применить детерминированную сортировку по умолчанию (например, по <c>Id</c>).
        /// </remarks>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <typeparam name="TResponse">Тип данных ответа.</typeparam>
        /// <param name="query">Исходный запрос.</param>
        /// <param name="page">Номер страницы.</param>
        /// <param name="pageSize">Размер страницы.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Постраничный ответ.</returns>
        Task<ResponsePage<TResponse>> PageAsync<TEntity, TResponse>(IQueryable<TEntity> query, int page, int pageSize, CancellationToken token = default)
            where TEntity : class
            where TResponse : class;

        /// <summary>
        /// Получение постраничных данных с указанием номера и размера страницы.
        /// </summary>
        /// <remarks>
        /// Если <paramref name="query"/> не отсортирован, реализация должна применить детерминированную сортировку по умолчанию (например, по <c>Id</c>).
        /// </remarks>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Исходный запрос.</param>
        /// <param name="page">Номер страницы.</param>
        /// <param name="pageSize">Размер страницы.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Постраничный ответ.</returns>
        Task<ResponsePage<TEntity>> PageAsync<TEntity>(IQueryable<TEntity> query, int page, int pageSize, CancellationToken token = default)
            where TEntity : class;

        /// <summary>
        /// Получение первой страницы данных (с параметрами пагинации по умолчанию) и проекцией в <typeparamref name="TResponse"/>.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <typeparam name="TResponse">Тип данных ответа.</typeparam>
        /// <param name="query">Исходный запрос.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Постраничный ответ.</returns>
        Task<ResponsePage<TResponse>> PageAsync<TEntity, TResponse>(IQueryable<TEntity> query, CancellationToken token = default)
            where TEntity : class
            where TResponse : class;

        /// <summary>
        /// Получение первой страницы данных (с параметрами пагинации по умолчанию).
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Исходный запрос.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Постраничный ответ.</returns>
        Task<ResponsePage<TEntity>> PageAsync<TEntity>(IQueryable<TEntity> query, CancellationToken token = default)
            where TEntity : class;
        #endregion
    }
    /**@}*/
}