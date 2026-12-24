using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace Lotus.Core
{
    /** \addtogroup CoreStorage
    *@{*/
    /// <summary>
    /// Базовый абстрактный класс реализации <see cref="ILotusDataStorage"/> с общей логикой пагинации,
    /// фильтрации, сортировки, маппинга и выполнения запросов.
    /// </summary>
    public abstract class DataStorageBase : PropertyChangedBase, ILotusDataStorage
    {
        #region Nested types
        /// <summary>
        /// Посетитель выражения для проверки наличия сортировки.
        /// </summary>
        private sealed class OrderingExpressionVisitor : ExpressionVisitor
        {
            #region Fields
            private bool _hasOrdering;
            #endregion

            #region Constructors
            /// <summary>
            /// Конструктор инициализирует объект класса указанными параметрами.
            /// </summary>
            public OrderingExpressionVisitor()
            {
            }
            #endregion

            #region Methods
            /// <summary>
            /// Проверить, содержит ли выражение сортировку.
            /// </summary>
            /// <param name="expression">Выражение.</param>
            /// <returns><c>true</c>, если выражение содержит сортировку.</returns>
            public static bool ContainsOrdering(Expression expression)
            {
                var visitor = new OrderingExpressionVisitor();
                visitor.Visit(expression);
                return visitor._hasOrdering;
            }

            /// <inheritdoc/>
            protected override Expression VisitMethodCall(MethodCallExpression node)
            {
                if (_hasOrdering)
                {
                    return node;
                }

                if (node.Method.DeclaringType == typeof(Queryable) &&
                    (node.Method.Name == nameof(Queryable.OrderBy) ||
                     node.Method.Name == nameof(Queryable.OrderByDescending)))
                {
                    _hasOrdering = true;
                    return node;
                }

                return base.VisitMethodCall(node);
            }
            #endregion
        }
        #endregion

        #region Fields
        protected internal string _connectingData = string.Empty;
        protected internal bool _needSaved;
        protected internal int _pendingChanges;
        #endregion

        #region Properties
        /// <inheritdoc/>
        public string ConnectingData
        {
            get => _connectingData;
            set
            {
                var normalized = value ?? string.Empty;
                if (!string.Equals(_connectingData, normalized, StringComparison.Ordinal))
                {
                    _connectingData = normalized;
                    OnPropertyChanged();
                }
            }
        }

        /// <inheritdoc/>
        public bool NeedSaved
        {
            get => _needSaved;
            protected set
            {
                if (_needSaved != value)
                {
                    _needSaved = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <inheritdoc/>
        public abstract ILotusStorageStructure IStructure { get; }
        #endregion

        #region ILotusStorage methods
        /// <inheritdoc/>
        public abstract ILotusRepository<TEntity, TKey>? GetRepository<TEntity, TKey>()
            where TEntity : class, ILotusIdentifierId<TKey>
            where TKey : notnull, IEquatable<TKey>;

        /// <inheritdoc/>
        public abstract int SaveChanges();

        /// <inheritdoc/>
        public virtual ValueTask<int> SaveChangesAsync(CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            return new ValueTask<int>(SaveChanges());
        }
        #endregion

        #region Mapping
        /// <summary>
        /// Преобразование сущности в тип ответа.
        /// </summary>
        /// <remarks>
        /// По умолчанию поддерживается случай <typeparamref name="TEntity"/> == <typeparamref name="TResponse"/> (или наследование).
        /// Переопределите метод в наследнике для маппинга в DTO.
        /// </remarks>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <typeparam name="TResponse">Тип ответа.</typeparam>
        /// <param name="entity">Сущность.</param>
        /// <returns>Объект ответа.</returns>
        protected virtual TResponse MapToResponse<TEntity, TResponse>(TEntity entity)
            where TEntity : class
            where TResponse : class
        {
            if (entity is TResponse same)
            {
                return same;
            }

            throw new NotSupportedException(
                $"Переопределите метод {nameof(MapToResponse)} для преобразования {typeof(TEntity).Name} в {typeof(TResponse).Name}.");
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Пометить хранилище как изменённое.
        /// </summary>
        /// <param name="changeCount">Количество изменений.</param>
        protected void MarkChanged(int changeCount = 1)
        {
            if (changeCount > 0)
            {
                _pendingChanges += changeCount;
            }

            NeedSaved = true;
        }

        /// <summary>
        /// Сбросить счётчик несохранённых изменений и флаг <see cref="NeedSaved"/>.
        /// </summary>
        /// <returns>Количество зафиксированных изменений.</returns>
        protected int ResetChanges()
        {
            var count = _pendingChanges;
            _pendingChanges = 0;
            NeedSaved = false;
            return count;
        }

        /// <summary>
        /// Проверить, применена ли уже сортировка к дереву выражения запроса.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <returns><c>true</c>, если в запросе уже присутствует сортировка.</returns>
        protected static bool HasOrdering<TEntity>(IQueryable<TEntity> query)
        {
            return OrderingExpressionVisitor.ContainsOrdering(query.Expression);
        }

        /// <summary>
        /// Применить детерминированную сортировку по умолчанию (по свойству <c>Id</c>), если запрос ещё не отсортирован.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <returns>Запрос с гарантированной детерминированной сортировкой (если у сущности есть свойство <c>Id</c>).</returns>
        protected virtual IQueryable<TEntity> EnsureDeterministicOrder<TEntity>(IQueryable<TEntity> query)
            where TEntity : class
        {
            if (HasOrdering(query))
            {
                return query;
            }

            var idProperty = typeof(TEntity).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public);
            if (idProperty is not null && idProperty.CanRead)
            {
                return query.OrderByProperty(idProperty.Name);
            }

            return query;
        }

        /// <summary>
        /// Асинхронно подсчитать общее количество элементов в запросе.
        /// Переопределите для провайдеров с нативным асинхронным <c>CountAsync</c> (например, EF Core).
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Количество элементов.</returns>
        protected virtual Task<int> ExecuteCountAsync<TEntity>(IQueryable<TEntity> query, CancellationToken token = default)
            where TEntity : class
        {
            token.ThrowIfCancellationRequested();
            return Task.FromResult(query.Count());
        }

        /// <summary>
        /// Асинхронно материализовать запрос в массив элементов.
        /// Переопределите для провайдеров с нативным асинхронным <c>ToArrayAsync</c> (например, EF Core).
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="query">Запрос.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Массив элементов.</returns>
        protected virtual Task<TEntity[]> ExecuteToArrayAsync<TEntity>(IQueryable<TEntity> query, CancellationToken token = default)
            where TEntity : class
        {
            token.ThrowIfCancellationRequested();
            return Task.FromResult(query.ToArray());
        }
        #endregion

        #region ILotusDataStorage abstract / virtual methods
        /// <inheritdoc/>
        public abstract IQueryable<TEntity> Query<TEntity>() where TEntity : class;

        /// <inheritdoc/>
        public abstract IQueryable<TEntity> Query<TEntity>(Action<ILotusIncludeBuilder<TEntity>> include) where TEntity : class;

        /// <inheritdoc/>
        public abstract TEntity? GetById<TEntity, TKey>(TKey id)
            where TEntity : class, ILotusIdentifierId<TKey>
            where TKey : notnull, IEquatable<TKey>;

        /// <inheritdoc/>
        public virtual ValueTask<TEntity?> GetByIdAsync<TEntity, TKey>(TKey id, CancellationToken token = default)
            where TEntity : class, ILotusIdentifierId<TKey>
            where TKey : notnull, IEquatable<TKey>
        {
            token.ThrowIfCancellationRequested();
            return new ValueTask<TEntity?>(GetById<TEntity, TKey>(id));
        }

        /// <inheritdoc/>
        public abstract IList<TEntity> GetByIds<TEntity, TKey>(IEnumerable<TKey> ids)
            where TEntity : class, ILotusIdentifierId<TKey>
            where TKey : notnull, IEquatable<TKey>;

        /// <inheritdoc/>
        public virtual ValueTask<IList<TEntity>> GetByIdsAsync<TEntity, TKey>(IEnumerable<TKey> ids, CancellationToken token = default)
            where TEntity : class, ILotusIdentifierId<TKey>
            where TKey : notnull, IEquatable<TKey>
        {
            token.ThrowIfCancellationRequested();
            return new ValueTask<IList<TEntity>>(GetByIds<TEntity, TKey>(ids));
        }

        /// <inheritdoc/>
        public abstract TEntity? GetByName<TEntity>(string name) where TEntity : class, ILotusNameable;

        /// <inheritdoc/>
        public virtual ValueTask<TEntity?> GetByNameAsync<TEntity>(string name, CancellationToken token = default)
            where TEntity : class, ILotusNameable
        {
            token.ThrowIfCancellationRequested();
            return new ValueTask<TEntity?>(GetByName<TEntity>(name));
        }

        /// <inheritdoc/>
        public abstract TEntity GetOrAdd<TEntity, TKey>(TKey id)
            where TEntity : class, ILotusIdentifierId<TKey>, new()
            where TKey : notnull, IEquatable<TKey>;

        /// <inheritdoc/>
        public virtual ValueTask<TEntity> GetOrAddAsync<TEntity, TKey>(TKey id, CancellationToken token = default)
            where TEntity : class, ILotusIdentifierId<TKey>, new()
            where TKey : notnull, IEquatable<TKey>
        {
            token.ThrowIfCancellationRequested();
            return new ValueTask<TEntity>(GetOrAdd<TEntity, TKey>(id));
        }

        /// <inheritdoc/>
        public abstract TEntity Add<TEntity>(TEntity entity) where TEntity : class;

        /// <inheritdoc/>
        public virtual ValueTask<TEntity> AddAsync<TEntity>(TEntity entity, CancellationToken token = default)
            where TEntity : class
        {
            token.ThrowIfCancellationRequested();
            return new ValueTask<TEntity>(Add(entity));
        }

        /// <inheritdoc/>
        public abstract TEntity AddOrUpdate<TEntity, TKey>(TEntity entity)
            where TEntity : class, ILotusIdentifierId<TKey>, new()
            where TKey : notnull, IEquatable<TKey>;

        /// <inheritdoc/>
        public virtual ValueTask<TEntity> AddOrUpdateAsync<TEntity, TKey>(TEntity entity, CancellationToken token = default)
            where TEntity : class, ILotusIdentifierId<TKey>, new()
            where TKey : notnull, IEquatable<TKey>
        {
            token.ThrowIfCancellationRequested();
            return new ValueTask<TEntity>(AddOrUpdate<TEntity, TKey>(entity));
        }

        /// <inheritdoc/>
        public abstract void AddRange<TEntity>(IEnumerable<TEntity> entities) where TEntity : class;

        /// <inheritdoc/>
        public virtual Task AddRangeAsync<TEntity>(IEnumerable<TEntity> entities, CancellationToken token = default)
            where TEntity : class
        {
            token.ThrowIfCancellationRequested();
            AddRange(entities);
            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        public abstract TEntity Update<TEntity>(TEntity entity) where TEntity : class;

        /// <inheritdoc/>
        public abstract void UpdateRange<TEntity>(IEnumerable<TEntity> entities) where TEntity : class;

        /// <inheritdoc/>
        public abstract void Remove<TEntity>(TEntity entity) where TEntity : class;

        /// <inheritdoc/>
        public abstract void RemoveRange<TEntity>(IEnumerable<TEntity> entities) where TEntity : class;

        /// <inheritdoc/>
        public abstract void SyncRelatedCollections<TEntity, TKey>(IEnumerable<TEntity> entities)
            where TEntity : class, ILotusIdentifierId<TKey>, new()
            where TKey : notnull, IEquatable<TKey>;
        #endregion

        #region IQueryable terminals
        /// <inheritdoc/>
        public virtual Task<TEntity?> SingleOrDefaultAsync<TEntity>(CancellationToken cancellationToken = default)
            where TEntity : class
        {
            return SingleOrDefaultAsync(Query<TEntity>(), cancellationToken);
        }

        /// <inheritdoc/>
        public virtual Task<TEntity?> SingleOrDefaultAsync<TEntity>(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
            where TEntity : class
        {
            ArgumentNullException.ThrowIfNull(predicate);
            return SingleOrDefaultAsync(Query<TEntity>().Where(predicate), cancellationToken);
        }

        /// <inheritdoc/>
        public virtual Task<TEntity?> SingleOrDefaultAsync<TEntity>(IQueryable<TEntity> query, CancellationToken cancellationToken = default)
            where TEntity : class
        {
            ArgumentNullException.ThrowIfNull(query);
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(query.SingleOrDefault());
        }

        /// <inheritdoc/>
        public virtual Task<TEntity?> SingleOrDefaultAsync<TEntity>(IQueryable<TEntity> query, Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
            where TEntity : class
        {
            ArgumentNullException.ThrowIfNull(query);
            ArgumentNullException.ThrowIfNull(predicate);
            return SingleOrDefaultAsync(query.Where(predicate), cancellationToken);
        }

        /// <inheritdoc/>
        public virtual Task<TEntity?> FirstOrDefaultAsync<TEntity>(CancellationToken cancellationToken = default)
            where TEntity : class
        {
            return FirstOrDefaultAsync(Query<TEntity>(), cancellationToken);
        }

        /// <inheritdoc/>
        public virtual Task<TEntity?> FirstOrDefaultAsync<TEntity>(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
            where TEntity : class
        {
            ArgumentNullException.ThrowIfNull(predicate);
            return FirstOrDefaultAsync(Query<TEntity>().Where(predicate), cancellationToken);
        }

        /// <inheritdoc/>
        public virtual Task<TEntity?> FirstOrDefaultAsync<TEntity>(IQueryable<TEntity> query, CancellationToken cancellationToken = default)
            where TEntity : class
        {
            ArgumentNullException.ThrowIfNull(query);
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(query.FirstOrDefault());
        }

        /// <inheritdoc/>
        public virtual Task<TEntity?> FirstOrDefaultAsync<TEntity>(IQueryable<TEntity> query, Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
            where TEntity : class
        {
            ArgumentNullException.ThrowIfNull(query);
            ArgumentNullException.ThrowIfNull(predicate);
            return FirstOrDefaultAsync(query.Where(predicate), cancellationToken);
        }
        #endregion

        #region Paging
        /// <inheritdoc/>
        public virtual async Task<ResponsePage<TResponse>> PageAsync<TEntity, TResponse>(IQueryable<TEntity> query, Request request, CancellationToken token = default)
            where TEntity : class
            where TResponse : class
        {
            ArgumentNullException.ThrowIfNull(query);
            ArgumentNullException.ThrowIfNull(request);

            var processedQuery = query.Filter(request.Filtering).Sort(request.Sorting);

            if (request.PageInfo is null || request.PageInfo.PageSize <= 0)
            {
                return await PageAsync<TEntity, TResponse>(processedQuery, token).ConfigureAwait(false);
            }

            return await PageAsync<TEntity, TResponse>(processedQuery, request.PageInfo.PageNumber, request.PageInfo.PageSize, token).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public virtual async Task<ResponsePage<TEntity>> PageAsync<TEntity>(IQueryable<TEntity> query, Request request, CancellationToken token = default)
            where TEntity : class
        {
            ArgumentNullException.ThrowIfNull(query);
            ArgumentNullException.ThrowIfNull(request);

            var processedQuery = query.Filter(request.Filtering).Sort(request.Sorting);

            if (request.PageInfo is null || request.PageInfo.PageSize <= 0)
            {
                return await PageAsync(processedQuery, token).ConfigureAwait(false);
            }

            return await PageAsync(processedQuery, request.PageInfo.PageNumber, request.PageInfo.PageSize, token).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public virtual async Task<ResponsePage<TResponse>> PageAsync<TEntity, TResponse>(IQueryable<TEntity> query, int page, int pageSize, CancellationToken token = default)
            where TEntity : class
            where TResponse : class
        {
            ArgumentNullException.ThrowIfNull(query);

            if (pageSize <= 0)
            {
                return await PageAsync<TEntity, TResponse>(query, token).ConfigureAwait(false);
            }

            var orderedQuery = EnsureDeterministicOrder(query);
            var totalCount = await ExecuteCountAsync(orderedQuery, token).ConfigureAwait(false);

            if (totalCount == 0)
            {
                var emptyInfo = new PageInfoResponse
                {
                    PageNumber = Math.Max(0, page),
                    PageSize = pageSize,
                    CurrentPageSize = 0,
                    TotalCount = 0
                };
                return ResponsePage<TResponse>.Succeed(Array.Empty<TResponse>(), emptyInfo);
            }

            var entities = await ExecuteToArrayAsync(orderedQuery.Paginate(page, pageSize), token).ConfigureAwait(false);
            var data = entities.Select(MapToResponse<TEntity, TResponse>).ToArray();

            var pageInfo = new PageInfoResponse
            {
                PageNumber = Math.Max(0, page),
                PageSize = pageSize,
                CurrentPageSize = data.Length,
                TotalCount = totalCount
            };

            return ResponsePage<TResponse>.Succeed(data, pageInfo);
        }

        /// <inheritdoc/>
        public virtual async Task<ResponsePage<TEntity>> PageAsync<TEntity>(IQueryable<TEntity> query, int page, int pageSize, CancellationToken token = default)
            where TEntity : class
        {
            ArgumentNullException.ThrowIfNull(query);

            if (pageSize <= 0)
            {
                return await PageAsync(query, token).ConfigureAwait(false);
            }

            var orderedQuery = EnsureDeterministicOrder(query);
            var totalCount = await ExecuteCountAsync(orderedQuery, token).ConfigureAwait(false);

            if (totalCount == 0)
            {
                var emptyInfo = new PageInfoResponse
                {
                    PageNumber = Math.Max(0, page),
                    PageSize = pageSize,
                    CurrentPageSize = 0,
                    TotalCount = 0
                };
                return ResponsePage<TEntity>.Succeed(Array.Empty<TEntity>(), emptyInfo);
            }

            var data = await ExecuteToArrayAsync(orderedQuery.Paginate(page, pageSize), token).ConfigureAwait(false);

            var pageInfo = new PageInfoResponse
            {
                PageNumber = Math.Max(0, page),
                PageSize = pageSize,
                CurrentPageSize = data.Length,
                TotalCount = totalCount
            };

            return ResponsePage<TEntity>.Succeed(data, pageInfo);
        }

        /// <inheritdoc/>
        public virtual async Task<ResponsePage<TResponse>> PageAsync<TEntity, TResponse>(IQueryable<TEntity> query, CancellationToken token = default)
            where TEntity : class
            where TResponse : class
        {
            ArgumentNullException.ThrowIfNull(query);

            var entities = await ExecuteToArrayAsync(query, token).ConfigureAwait(false);
            var data = entities.Select(MapToResponse<TEntity, TResponse>).ToArray();
            var totalCount = data.Length;

            var pageInfo = new PageInfoResponse
            {
                PageNumber = 0,
                PageSize = totalCount,
                CurrentPageSize = totalCount,
                TotalCount = totalCount
            };

            return ResponsePage<TResponse>.Succeed(data, pageInfo);
        }

        /// <inheritdoc/>
        public virtual async Task<ResponsePage<TEntity>> PageAsync<TEntity>(IQueryable<TEntity> query, CancellationToken token = default)
            where TEntity : class
        {
            ArgumentNullException.ThrowIfNull(query);

            var data = await ExecuteToArrayAsync(query, token).ConfigureAwait(false);
            var totalCount = data.Length;

            var pageInfo = new PageInfoResponse
            {
                PageNumber = 0,
                PageSize = totalCount,
                CurrentPageSize = totalCount,
                TotalCount = totalCount
            };

            return ResponsePage<TEntity>.Succeed(data, pageInfo);
        }
        #endregion
    }
    /**@}*/
}
