using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core
{
    /**
     * \defgroup CoreRepository Подсистема репозитория
     * \ingroup Core
     * \brief Подсистема репозитория определяет базовый интерфейс репозитория.
     * @{
     */
    /// <summary>
    /// Определение основного интерфейса репозитория данных.
    /// </summary>
    /// <typeparam name="TEntity">Тип сущности.</typeparam>
    /// <typeparam name="TKey">Тип ключа.</typeparam>
    public interface ILotusRepository<TEntity, TKey>
        where TEntity : class, ILotusIdentifierId<TKey>, new()
        where TKey : notnull, IEquatable<TKey>
    {
        #region Properties
        /// <summary>
        /// Выполнять сохранение после каждой операции.
        /// </summary>
        /// <remarks>
        /// По умолчанию данный режим включён.
        /// </remarks>
        bool SaveEachOperation { get; set; }
        #endregion

        #region Query methods
        /// <summary>
        /// Получить провайдер данных указанной сущности.
        /// </summary>
        /// <returns>Провайдер данных.</returns>
        IQueryable<TEntity> Query();

        /// <summary>
        /// Получить первую сущность или значение по умолчанию, удовлетворяющую указанному предикату.
        /// </summary>
        /// <param name="predicate">Предикат фильтрации (если <see langword="null"/> — возвращается первый элемент).</param>
        /// <returns>Первая сущность или <see langword="null"/>.</returns>
        TEntity? FirstOrDefault(Expression<Func<TEntity, bool>>? predicate = null);

        /// <summary>
        /// Асинхронно получить первую сущность или значение по умолчанию, удовлетворяющую указанному предикату.
        /// </summary>
        /// <param name="predicate">Предикат фильтрации (если <see langword="null"/> — возвращается первый элемент).</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Первая сущность или <see langword="null"/>.</returns>
        ValueTask<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken token = default);
        #endregion

        #region Search methods
        /// <summary>
        /// Производит поиск сущности в БД или в хранилище по идентификатору.
        /// Если сущность ещё не добавлена в БД, но добавлена в хранилище, вернёт экземпляр.
        /// </summary>
        /// <param name="id">Идентификатор сущности.</param>
        /// <returns>Найденная сущность или <see langword="null"/>.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="id"/> равен <see langword="null"/>.</exception>
        TEntity? GetById(TKey id);

        /// <summary>
        /// Асинхронно производит поиск сущности в БД или в хранилище по идентификатору.
        /// Если сущность ещё не добавлена в БД, но добавлена в хранилище, вернёт экземпляр.
        /// </summary>
        /// <param name="id">Идентификатор сущности.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Найденная сущность или <see langword="null"/>.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="id"/> равен <see langword="null"/>.</exception>
        ValueTask<TEntity?> GetByIdAsync(TKey id, CancellationToken token = default);

        /// <summary>
        /// Производит поиск сущностей в БД или в хранилище по идентификаторам.
        /// </summary>
        /// <param name="ids">Список идентификаторов.</param>
        /// <returns>Список найденных сущностей.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="ids"/> равен <see langword="null"/>.</exception>
        IList<TEntity> GetByIds(IEnumerable<TKey> ids);

        /// <summary>
        /// Асинхронно производит поиск сущностей в БД или в хранилище по идентификаторам.
        /// </summary>
        /// <param name="ids">Список идентификаторов.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Список найденных сущностей.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="ids"/> равен <see langword="null"/>.</exception>
        ValueTask<IList<TEntity>> GetByIdsAsync(IEnumerable<TKey> ids, CancellationToken token = default);

        /// <summary>
        /// Производит поиск сущности в БД или в хранилище по её имени (если сущность реализует <see cref="ILotusNameable"/>).
        /// </summary>
        /// <param name="name">Имя сущности.</param>
        /// <returns>Найденная сущность или <see langword="null"/>.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="name"/> равен <see langword="null"/>.</exception>
        TEntity? GetByName(string name);

        /// <summary>
        /// Асинхронно производит поиск сущности в БД или в хранилище по её имени (если сущность реализует <see cref="ILotusNameable"/>).
        /// </summary>
        /// <param name="name">Имя сущности.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Найденная сущность или <see langword="null"/>.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="name"/> равен <see langword="null"/>.</exception>
        ValueTask<TEntity?> GetByNameAsync(string name, CancellationToken token = default);

        /// <summary>
        /// Производит поиск сущности в БД или в хранилище по идентификатору.
        /// Если сущность отсутствует, она будет создана с указанным идентификатором и добавлена в хранилище.
        /// </summary>
        /// <param name="id">Идентификатор сущности.</param>
        /// <returns>Найденная или созданная сущность.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="id"/> равен <see langword="null"/>.</exception>
        TEntity GetOrAdd(TKey id);

        /// <summary>
        /// Асинхронно производит поиск сущности в БД или в хранилище по идентификатору.
        /// Если сущность отсутствует, она будет создана с указанным идентификатором и добавлена в хранилище.
        /// </summary>
        /// <param name="id">Идентификатор сущности.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Найденная или созданная сущность.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="id"/> равен <see langword="null"/>.</exception>
        ValueTask<TEntity> GetOrAddAsync(TKey id, CancellationToken token = default);
        #endregion

        #region Add methods
        /// <summary>
        /// Добавить сущность.
        /// </summary>
        /// <param name="entity">Сущность.</param>
        /// <returns>Добавленная сущность.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="entity"/> равен <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если идентификатор сущности равен <see langword="null"/> или сущность с таким идентификатором уже существует.</exception>
        TEntity Add(TEntity entity);

        /// <summary>
        /// Асинхронно добавить сущность.
        /// </summary>
        /// <param name="entity">Сущность.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Добавленная сущность.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="entity"/> равен <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если идентификатор сущности равен <see langword="null"/> или сущность с таким идентификатором уже существует.</exception>
        ValueTask<TEntity> AddAsync(TEntity entity, CancellationToken token = default);

        /// <summary>
        /// Добавить список сущностей.
        /// </summary>
        /// <param name="entities">Список сущностей.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="entities"/> равен <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если коллекция содержит <see langword="null"/>-элемент, сущность с <see langword="null"/>-идентификатором или дубликат идентификатора.</exception>
        void AddRange(IEnumerable<TEntity> entities);

        /// <summary>
        /// Асинхронно добавить список сущностей.
        /// </summary>
        /// <param name="entities">Список сущностей.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Задача.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="entities"/> равен <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если коллекция содержит <see langword="null"/>-элемент, сущность с <see langword="null"/>-идентификатором или дубликат идентификатора.</exception>
        Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken token = default);
        #endregion

        #region Update methods
        /// <summary>
        /// Обновить указанную сущность.
        /// </summary>
        /// <param name="entity">Сущность.</param>
        /// <returns>Обновлённая сущность.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="entity"/> равен <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если идентификатор сущности равен <see langword="null"/>.</exception>
        /// <exception cref="KeyNotFoundException">Выбрасывается, если сущность с указанным идентификатором не найдена в репозитории.</exception>
        TEntity Update(TEntity entity);

        /// <summary>
        /// Асинхронно обновить указанную сущность.
        /// </summary>
        /// <param name="entity">Сущность.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Обновлённая сущность.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="entity"/> равен <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если идентификатор сущности равен <see langword="null"/>.</exception>
        /// <exception cref="KeyNotFoundException">Выбрасывается, если сущность с указанным идентификатором не найдена в репозитории.</exception>
        ValueTask<TEntity> UpdateAsync(TEntity entity, CancellationToken token = default);

        /// <summary>
        /// Обновить указанные сущности.
        /// </summary>
        /// <param name="entities">Список сущностей.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="entities"/> равен <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если коллекция содержит <see langword="null"/>-элемент.</exception>
        /// <exception cref="KeyNotFoundException">Выбрасывается, если идентификатор сущности равен <see langword="null"/> или сущность не найдена в репозитории.</exception>
        void UpdateRange(IEnumerable<TEntity> entities);

        /// <summary>
        /// Асинхронно обновить указанные сущности.
        /// </summary>
        /// <param name="entities">Список сущностей.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Задача.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="entities"/> равен <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если коллекция содержит <see langword="null"/>-элемент.</exception>
        /// <exception cref="KeyNotFoundException">Выбрасывается, если идентификатор сущности равен <see langword="null"/> или сущность не найдена в репозитории.</exception>
        Task UpdateRangeAsync(IEnumerable<TEntity> entities, CancellationToken token = default);
        #endregion

        #region Remove methods
        /// <summary>
        /// Удалить указанную сущность.
        /// </summary>
        /// <param name="entity">Сущность.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="entity"/> или её идентификатор равен <see langword="null"/>.</exception>
        void Remove(TEntity entity);

        /// <summary>
        /// Асинхронно удалить указанную сущность.
        /// </summary>
        /// <param name="entity">Сущность.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Задача.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="entity"/> или её идентификатор равен <see langword="null"/>.</exception>
        Task RemoveAsync(TEntity entity, CancellationToken token = default);

        /// <summary>
        /// Удалить указанные сущности.
        /// </summary>
        /// <param name="entities">Список сущностей.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="entities"/> равен <see langword="null"/>.</exception>
        void RemoveRange(IEnumerable<TEntity> entities);

        /// <summary>
        /// Асинхронно удалить указанные сущности.
        /// </summary>
        /// <param name="entities">Список сущностей.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Задача.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="entities"/> равен <see langword="null"/>.</exception>
        Task RemoveRangeAsync(IEnumerable<TEntity> entities, CancellationToken token = default);

        /// <summary>
        /// Удалить указанную сущность по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор сущности.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="id"/> равен <see langword="null"/>.</exception>
        void RemoveId(TKey id);

        /// <summary>
        /// Асинхронно удалить указанную сущность по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор сущности.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Задача.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="id"/> равен <see langword="null"/>.</exception>
        Task RemoveIdAsync(TKey id, CancellationToken token = default);

        /// <summary>
        /// Удалить указанные сущности по их идентификаторам.
        /// </summary>
        /// <param name="ids">Список идентификаторов сущностей.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="ids"/> равен <see langword="null"/>.</exception>
        void RemoveIdsRange(IEnumerable<TKey> ids);

        /// <summary>
        /// Асинхронно удалить указанные сущности по их идентификаторам.
        /// </summary>
        /// <param name="ids">Список идентификаторов сущностей.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Задача.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="ids"/> равен <see langword="null"/>.</exception>
        Task RemoveIdsRangeAsync(IEnumerable<TKey> ids, CancellationToken token = default);
        #endregion

        #region Save methods
        /// <summary>
        /// Сохранить в хранилище все изменения.
        /// </summary>
        void Flush();

        /// <summary>
        /// Асинхронно сохранить в хранилище все изменения.
        /// </summary>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Задача.</returns>
        Task FlushAsync(CancellationToken token = default);
        #endregion
    }
    /**@}*/
}
