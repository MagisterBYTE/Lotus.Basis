using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core
{
    /** \addtogroup CoreRepository
	*@{*/
    /// <summary>
    /// Потокобезопасная реализация репозитория <see cref="ILotusRepository{TEntity, TKey}"/> в памяти
    /// на основе списка <see cref="List{T}"/> и индекса ключей <see cref="Dictionary{TKey, TEntity}"/>.
    /// </summary>
    /// <typeparam name="TEntity">Тип сущности.</typeparam>
    /// <typeparam name="TKey">Тип ключа.</typeparam>
    public class RepositoryList<TEntity, TKey> : ILotusRepository<TEntity, TKey>, IDisposable
        where TEntity : class, ILotusIdentifierId<TKey>
        where TKey : notnull, IEquatable<TKey>
    {
        #region Fields
        /// <summary>
        /// Блокировка чтения/записи для потокобезопасного доступа.
        /// </summary>
        protected internal readonly ReaderWriterLockSlim _lock = new(LockRecursionPolicy.NoRecursion);

        /// <summary>
        /// Индекс сущностей по идентификатору.
        /// </summary>
        protected internal readonly Dictionary<TKey, TEntity> _index;

        /// <summary>
        /// Список сущностей репозитория.
        /// </summary>
        protected internal List<TEntity> _list;

        private bool _disposed;
        #endregion

        #region Properties
        /// <inheritdoc/>
        public bool SaveEachOperation { get; set; } = true;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public RepositoryList()
        {
            _list = new List<TEntity>();
            _index = new Dictionary<TKey, TEntity>();
        }

        /// <summary>
        /// Конструктор с инициализацией существующим списком сущностей.
        /// </summary>
        /// <param name="list">Список сущностей.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="list"/> равен <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если исходный список содержит <see langword="null"/>-элемент, сущность с <see langword="null"/>-идентификатором или дубликат идентификатора.</exception>
        public RepositoryList(List<TEntity> list)
        {
            _list = list ?? throw new ArgumentNullException(nameof(list));
            _index = new Dictionary<TKey, TEntity>(_list.Count);
            RebuildIndexUnsafe();
        }
        #endregion

        #region IDisposable methods
        /// <inheritdoc/>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Освобождение управляемых ресурсов репозитория.
        /// </summary>
        /// <param name="disposing"><see langword="true"/>, если вызов выполнен из <see cref="Dispose()"/>; иначе <see langword="false"/>.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }

            if (disposing)
            {
                _lock.Dispose();
            }

            _disposed = true;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Установка нового списка сущностей и перестроение внутреннего индекса.
        /// </summary>
        /// <param name="list">Список сущностей.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="list"/> равен <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если исходный список содержит <see langword="null"/>-элемент, сущность с <see langword="null"/>-идентификатором или дубликат идентификатора.</exception>
        public void SetList(List<TEntity> list)
        {
            if (list is null) throw new ArgumentNullException(nameof(list));

            _lock.EnterWriteLock();
            try
            {
                _list = list;
                RebuildIndexUnsafe();
            }
            finally
            {
                _lock.ExitWriteLock();
            }
        }
        #endregion

        #region Query methods
        /// <inheritdoc/>
        public IQueryable<TEntity> Query()
        {
            _lock.EnterReadLock();
            try
            {
                return _list.ToList().AsQueryable();
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }

        /// <inheritdoc/>
        public TEntity? FirstOrDefault(Expression<Func<TEntity, bool>>? predicate = null)
        {
            var compiled = predicate?.Compile();

            _lock.EnterReadLock();
            try
            {
                if (_list.Count == 0)
                {
                    return default;
                }

                if (compiled is null)
                {
                    return _list[0];
                }

                for (var i = 0; i < _list.Count; i++)
                {
                    if (compiled(_list[i]))
                    {
                        return _list[i];
                    }
                }

                return default;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }

        /// <inheritdoc/>
        public ValueTask<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            return new ValueTask<TEntity?>(FirstOrDefault(predicate));
        }
        #endregion

        #region Search methods
        /// <inheritdoc/>
        public TEntity? GetById(TKey id)
        {
            if (id is null) throw new ArgumentNullException(nameof(id));

            _lock.EnterReadLock();
            try
            {
                return _index.TryGetValue(id, out var entity) ? entity : null;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }

        /// <inheritdoc/>
        public ValueTask<TEntity?> GetByIdAsync(TKey id, CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            return new ValueTask<TEntity?>(GetById(id));
        }

        /// <inheritdoc/>
        public IList<TEntity> GetByIds(IEnumerable<TKey> ids)
        {
            if (ids is null) throw new ArgumentNullException(nameof(ids));

            var result = new List<TEntity>();

            _lock.EnterReadLock();
            try
            {
                foreach (var id in ids)
                {
                    if (id is not null && _index.TryGetValue(id, out var entity))
                    {
                        result.Add(entity);
                    }
                }
            }
            finally
            {
                _lock.ExitReadLock();
            }

            return result;
        }

        /// <inheritdoc/>
        public ValueTask<IList<TEntity>> GetByIdsAsync(IEnumerable<TKey> ids, CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            return new ValueTask<IList<TEntity>>(GetByIds(ids));
        }

        /// <inheritdoc/>
        public TEntity? GetByName(string name)
        {
            if (name is null) throw new ArgumentNullException(nameof(name));

            _lock.EnterReadLock();
            try
            {
                for (var i = 0; i < _list.Count; i++)
                {
                    if (_list[i] is ILotusNameable nameable && string.Equals(nameable.Name, name, StringComparison.Ordinal))
                    {
                        return _list[i];
                    }
                }

                return null;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }

        /// <inheritdoc/>
        public ValueTask<TEntity?> GetByNameAsync(string name, CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            return new ValueTask<TEntity?>(GetByName(name));
        }

        /// <inheritdoc/>
        public TEntity GetOrAdd(TKey id)
        {
            if (id is null) throw new ArgumentNullException(nameof(id));

            _lock.EnterUpgradeableReadLock();
            try
            {
                if (_index.TryGetValue(id, out var existing))
                {
                    return existing;
                }

                _lock.EnterWriteLock();
                try
                {
                    if (_index.TryGetValue(id, out existing))
                    {
                        return existing;
                    }

                    var created = (TEntity)Activator.CreateInstance(typeof(TEntity), id)!;
                    created.Id = id;
                    
                    _list.Add(created);
                    _index.Add(id, created);

                    if (SaveEachOperation)
                    {
                        OnFlushUnsafe();
                    }

                    return created;
                }
                finally
                {
                    _lock.ExitWriteLock();
                }
            }
            finally
            {
                _lock.ExitUpgradeableReadLock();
            }
        }

        /// <inheritdoc/>
        public ValueTask<TEntity> GetOrAddAsync(TKey id, CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            return new ValueTask<TEntity>(GetOrAdd(id));
        }
        #endregion

        #region Add methods
        /// <inheritdoc/>
        public TEntity Add(TEntity entity)
        {
            if (entity is null) throw new ArgumentNullException(nameof(entity));
            if (entity.Id is null)
            {
                throw new ArgumentException(
                    "Entity <Id> cannot be null. Code: RepositoryList.Add.IdRequired.",
                    nameof(entity));
            }

            _lock.EnterWriteLock();
            try
            {
                if (_index.ContainsKey(entity.Id))
                {
                    throw new ArgumentException(
                        $"Entity with identifier <{entity.Id}> already exists in the repository. Code: RepositoryList.Add.DuplicateId.",
                        nameof(entity));
                }

                _list.Add(entity);
                _index.Add(entity.Id, entity);

                if (SaveEachOperation)
                {
                    OnFlushUnsafe();
                }

                return entity;
            }
            finally
            {
                _lock.ExitWriteLock();
            }
        }

        /// <inheritdoc/>
        public ValueTask<TEntity> AddAsync(TEntity entity, CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            return new ValueTask<TEntity>(Add(entity));
        }

        /// <inheritdoc/>
        public void AddRange(IEnumerable<TEntity> entities)
        {
            if (entities is null) throw new ArgumentNullException(nameof(entities));

            var items = entities as IList<TEntity> ?? entities.ToList();
            if (items.Count == 0)
            {
                return;
            }

            _lock.EnterWriteLock();
            try
            {
                var batchKeys = new HashSet<TKey>();
                for (var i = 0; i < items.Count; i++)
                {
                    var item = items[i] ?? throw new ArgumentException(
                        "Collection contains a <null> element. Code: RepositoryList.AddRange.NullItem.",
                        nameof(entities));
                    if (item.Id is null)
                    {
                        throw new ArgumentException(
                            "Entity <Id> cannot be null. Code: RepositoryList.AddRange.IdRequired.",
                            nameof(entities));
                    }

                    if (_index.ContainsKey(item.Id) || !batchKeys.Add(item.Id))
                    {
                        throw new ArgumentException(
                            $"Duplicate identifier <{item.Id}> was found. Code: RepositoryList.AddRange.DuplicateId.",
                            nameof(entities));
                    }
                }

                for (var i = 0; i < items.Count; i++)
                {
                    var item = items[i];
                    _list.Add(item);
                    _index.Add(item.Id, item);
                }

                if (SaveEachOperation)
                {
                    OnFlushUnsafe();
                }
            }
            finally
            {
                _lock.ExitWriteLock();
            }
        }

        /// <inheritdoc/>
        public Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            AddRange(entities);
            return Task.CompletedTask;
        }
        #endregion

        #region Update methods
        /// <inheritdoc/>
        public TEntity Update(TEntity entity)
        {
            if (entity is null) throw new ArgumentNullException(nameof(entity));
            if (entity.Id is null)
            {
                throw new ArgumentException(
                    "Entity <Id> cannot be null. Code: RepositoryList.Update.IdRequired.",
                    nameof(entity));
            }

            _lock.EnterWriteLock();
            try
            {
                if (!_index.TryGetValue(entity.Id, out var existing))
                {
                    throw new KeyNotFoundException(
                        $"Entity with identifier <{entity.Id}> was not found in the repository. Code: RepositoryList.Update.NotFound.");
                }

                if (!ReferenceEquals(existing, entity))
                {
                    var listIndex = _list.IndexOf(existing);
                    if (listIndex >= 0)
                    {
                        _list[listIndex] = entity;
                    }
                    _index[entity.Id] = entity;
                }

                if (SaveEachOperation)
                {
                    OnFlushUnsafe();
                }

                return entity;
            }
            finally
            {
                _lock.ExitWriteLock();
            }
        }

        /// <inheritdoc/>
        public ValueTask<TEntity> UpdateAsync(TEntity entity, CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            return new ValueTask<TEntity>(Update(entity));
        }

        /// <inheritdoc/>
        public void UpdateRange(IEnumerable<TEntity> entities)
        {
            if (entities is null) throw new ArgumentNullException(nameof(entities));

            var items = entities as IList<TEntity> ?? entities.ToList();
            if (items.Count == 0)
            {
                return;
            }

            _lock.EnterWriteLock();
            try
            {
                for (var i = 0; i < items.Count; i++)
                {
                    var item = items[i] ?? throw new ArgumentException(
                        "Collection contains a <null> element. Code: RepositoryList.UpdateRange.NullItem.",
                        nameof(entities));
                    if (item.Id is null || !_index.ContainsKey(item.Id))
                    {
                        throw new KeyNotFoundException(
                            $"Entity with identifier <{item.Id}> was not found in the repository. Code: RepositoryList.UpdateRange.NotFound.");
                    }
                }

                for (var i = 0; i < items.Count; i++)
                {
                    var item = items[i];
                    var existing = _index[item.Id];
                    if (!ReferenceEquals(existing, item))
                    {
                        var listIndex = _list.IndexOf(existing);
                        if (listIndex >= 0)
                        {
                            _list[listIndex] = item;
                        }
                        _index[item.Id] = item;
                    }
                }

                if (SaveEachOperation)
                {
                    OnFlushUnsafe();
                }
            }
            finally
            {
                _lock.ExitWriteLock();
            }
        }

        /// <inheritdoc/>
        public Task UpdateRangeAsync(IEnumerable<TEntity> entities, CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            UpdateRange(entities);
            return Task.CompletedTask;
        }
        #endregion

        #region Remove methods
        /// <inheritdoc/>
        public void Remove(TEntity entity)
        {
            if (entity is null) throw new ArgumentNullException(nameof(entity));
            RemoveId(entity.Id);
        }

        /// <inheritdoc/>
        public Task RemoveAsync(TEntity entity, CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            Remove(entity);
            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        public void RemoveRange(IEnumerable<TEntity> entities)
        {
            if (entities is null) throw new ArgumentNullException(nameof(entities));

            var idsToRemove = new HashSet<TKey>();
            foreach (var entity in entities)
            {
                if (entity is not null && entity.Id is not null)
                {
                    idsToRemove.Add(entity.Id);
                }
            }

            if (idsToRemove.Count > 0)
            {
                RemoveIdsRange(idsToRemove);
            }
        }

        /// <inheritdoc/>
        public Task RemoveRangeAsync(IEnumerable<TEntity> entities, CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            RemoveRange(entities);
            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        public void RemoveId(TKey id)
        {
            if (id is null) throw new ArgumentNullException(nameof(id));

            _lock.EnterWriteLock();
            try
            {
                if (_index.Remove(id, out var existing))
                {
                    _list.Remove(existing);

                    if (SaveEachOperation)
                    {
                        OnFlushUnsafe();
                    }
                }
            }
            finally
            {
                _lock.ExitWriteLock();
            }
        }

        /// <inheritdoc/>
        public Task RemoveIdAsync(TKey id, CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            RemoveId(id);
            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        public void RemoveIdsRange(IEnumerable<TKey> ids)
        {
            if (ids is null) throw new ArgumentNullException(nameof(ids));

            var targetIds = ids as HashSet<TKey> ?? new HashSet<TKey>(ids);
            if (targetIds.Count == 0)
            {
                return;
            }

            _lock.EnterWriteLock();
            try
            {
                var removedAny = false;
                foreach (var id in targetIds)
                {
                    if (id is not null && _index.Remove(id))
                    {
                        removedAny = true;
                    }
                }

                if (removedAny)
                {
                    _list.RemoveAll(entity => targetIds.Contains(entity.Id));

                    if (SaveEachOperation)
                    {
                        OnFlushUnsafe();
                    }
                }
            }
            finally
            {
                _lock.ExitWriteLock();
            }
        }

        /// <inheritdoc/>
        public Task RemoveIdsRangeAsync(IEnumerable<TKey> ids, CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            RemoveIdsRange(ids);
            return Task.CompletedTask;
        }
        #endregion

        #region Save methods
        /// <inheritdoc/>
        public void Flush()
        {
            _lock.EnterWriteLock();
            try
            {
                OnFlushUnsafe();
            }
            finally
            {
                _lock.ExitWriteLock();
            }
        }

        /// <inheritdoc/>
        public Task FlushAsync(CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            return OnFlushAsync(token);
        }

        /// <summary>
        /// Виртуальный метод сохранения изменений (вызывается внутри блокировки записи).
        /// </summary>
        protected virtual void OnFlushUnsafe()
        {
        }

        /// <summary>
        /// Виртуальный метод асинхронного сохранения изменений.
        /// </summary>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Задача сохранения.</returns>
        protected virtual Task OnFlushAsync(CancellationToken token = default)
        {
            Flush();
            return Task.CompletedTask;
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Перестроение словаря индексов по текущему списку (вызывать только под WriteLock).
        /// </summary>
        private void RebuildIndexUnsafe()
        {
            _index.Clear();
            for (var i = 0; i < _list.Count; i++)
            {
                var entity = _list[i] ?? throw new ArgumentException(
                    "Source list contains a <null> element. Code: RepositoryList.RebuildIndexUnsafe.NullItem.");
                if (entity.Id is null)
                {
                    throw new ArgumentException(
                        "Source list contains an entity with a <null> identifier. Code: RepositoryList.RebuildIndexUnsafe.IdRequired.");
                }

                if (!_index.TryAdd(entity.Id, entity))
                {
                    throw new ArgumentException(
                        $"Source list contains a duplicate identifier <{entity.Id}>. Code: RepositoryList.RebuildIndexUnsafe.DuplicateId.");
                }
            }
        }
        #endregion
    }
    /**@}*/
}
