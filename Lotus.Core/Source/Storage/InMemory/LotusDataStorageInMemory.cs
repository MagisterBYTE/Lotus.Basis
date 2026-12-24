using System;
using System.Collections;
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
    /// In-memory реализация <see cref="ILotusDataStorage"/> на базе списков сущностей.
    /// </summary>
    public class DataStorageInMemory : DataStorageBase
    {
        #region Nested types
        /// <summary>
        /// In-memory построитель Include и ThenInclude: гидратирует навигационные свойства в списках структуры.
        /// </summary>
        private sealed class InMemoryIncludeBuilder<TEntity> : ILotusIncludeBuilder<TEntity>, ILotusThenIncludeSupport<TEntity>
            where TEntity : class
        {
            #region Fields
            private readonly DataStorageInMemory _storage;
            private readonly List<(Type OwnerType, PropertyInfo Navigation)> _steps = [];
            #endregion

            #region Constructors
            /// <summary>
            /// Конструктор инициализирует объект класса указанными параметрами.
            /// </summary>
            /// <param name="storage">Структура хранилища.</param>
            public InMemoryIncludeBuilder(DataStorageInMemory storage)
            {
                _storage = storage;
            }
            #endregion

            #region ILotusIncludeBuilder methods
            /// <inheritdoc/>
            public ILotusIncludableBuilder<TEntity, TProperty> Include<TProperty>(Expression<Func<TEntity, TProperty>> navigation)
            {
                XArgumentNull.ThrowIfNull(navigation, nameof(navigation));
                var property = GetNavigationProperty(navigation);
                _steps.Add((typeof(TEntity), property));
                return new InMemoryIncludableBuilder<TEntity, TProperty>(this);
            }

            /// <inheritdoc/>
            public ILotusIncludeBuilder<TEntity> Include(string navigationPropertyPath)
            {
                if (string.IsNullOrWhiteSpace(navigationPropertyPath))
                {
                    throw new ArgumentException("Путь навигации не может быть пустым.", nameof(navigationPropertyPath));
                }

                var segments = navigationPropertyPath.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                var currentType = typeof(TEntity);

                foreach (var segment in segments)
                {
                    var property = currentType.GetProperty(segment,
                        BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);
                    if (property is null)
                    {
                        throw new ArgumentException(
                            $"Свойство навигации '{segment}' не найдено в типе '{currentType.Name}'.",
                            nameof(navigationPropertyPath));
                    }

                    _steps.Add((currentType, property));
                    currentType = property.PropertyType.GetClassicCollectionItemType() ?? property.PropertyType;
                }

                return this;
            }

            /// <inheritdoc/>
            public ILotusIncludableBuilder<TEntity, TProperty> ThenInclude<TPreviousProperty, TProperty>(
                Expression<Func<TPreviousProperty, TProperty>> navigation)
            {
                XArgumentNull.ThrowIfNull(navigation, nameof(navigation));
                var property = GetNavigationProperty(navigation);
                _steps.Add((typeof(TPreviousProperty), property));
                return new InMemoryIncludableBuilder<TEntity, TProperty>(this);
            }
            #endregion

            #region Methods
            /// <summary>
            /// Применить навигационные свойства к сущностям.
            /// </summary>
            public void Apply()
            {
                foreach (var (ownerType, navigation) in _steps)
                {
                    _storage.HydrateNavigation(ownerType, navigation);
                }
            }
            #endregion

            #region Helpers
            /// <summary>
            /// Получить свойство навигации из выражения.
            /// </summary>
            /// <typeparam name="TSource">Тип источника.</typeparam>
            /// <typeparam name="TProperty">Тип свойства навигации.</typeparam>
            /// <param name="navigation">Выражение навигации.</param>
            private static PropertyInfo GetNavigationProperty<TSource, TProperty>(Expression<Func<TSource, TProperty>> navigation)
            {
                var body = navigation.Body;
                if (body is UnaryExpression unary && unary.NodeType == ExpressionType.Convert)
                {
                    body = unary.Operand;
                }

                if (body is MemberExpression member && member.Member is PropertyInfo property)
                {
                    return property;
                }

                throw new ArgumentException(
                    $"Выражение '{navigation}' должно обращаться к свойству навигации, например x => x.Role.",
                    nameof(navigation));
            }
            #endregion
        }

        /// <summary>
        /// In-memory построитель Include и ThenInclude: гидратирует навигационные свойства в списках структуры.
        /// </summary>
        private sealed class InMemoryIncludableBuilder<TEntity, TPreviousProperty>
            : ILotusIncludableBuilder<TEntity, TPreviousProperty>, ILotusThenIncludeSupport<TEntity>
            where TEntity : class
        {
            #region Fields
            private readonly InMemoryIncludeBuilder<TEntity> _root;
            #endregion

            #region Constructors
            /// <summary>
            /// Конструктор инициализирует объект класса указанными параметрами.
            /// </summary>
            /// <param name="root">Корень построителя Include и ThenInclude.</param>
            public InMemoryIncludableBuilder(InMemoryIncludeBuilder<TEntity> root)
            {
                _root = root ?? throw new ArgumentNullException(nameof(root));
            }
            #endregion

            #region ILotusIncludableBuilder methods
            /// <inheritdoc/>
            public ILotusIncludableBuilder<TEntity, TProperty> Include<TProperty>(Expression<Func<TEntity, TProperty>> navigation)
            {
                return _root.Include(navigation);
            }

            /// <inheritdoc/>
            public ILotusIncludeBuilder<TEntity> Include(string navigationPropertyPath)
            {
                return _root.Include(navigationPropertyPath);
            }

            /// <inheritdoc/>
            public ILotusIncludableBuilder<TEntity, TProperty> ThenInclude<TNextPrevious, TProperty>(
                Expression<Func<TNextPrevious, TProperty>> navigation)
            {
                return _root.ThenInclude(navigation);
            }
            #endregion
        }
        #endregion

        #region Fields
        protected internal readonly StorageStructureInMemory _structure;
        #endregion

        #region Properties
        /// <inheritdoc/>
        public override ILotusStorageStructure IStructure => _structure;

        /// <summary>
        /// Типизированная структура in-memory хранилища.
        /// </summary>
        public StorageStructureInMemory Structure => _structure;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="structure">Структура хранилища.</param>
        public DataStorageInMemory(StorageStructureInMemory structure)
        {
            _structure = structure ?? throw new ArgumentNullException(nameof(structure));
        }

        /// <summary>
        /// Конструктор по умолчанию создаёт пустую структуру.
        /// </summary>
        public DataStorageInMemory()
            : this(new StorageStructureInMemory())
        {
        }
        #endregion

        #region ILotusStorage methods
        /// <inheritdoc/>
        public override ILotusRepository<TEntity, TKey>? GetRepository<TEntity, TKey>()
        {
            XArgumentNull.ThrowIfNull(typeof(TEntity), nameof(TEntity));
            XArgumentNull.ThrowIfNull(typeof(TKey), nameof(TKey));

            var list = _structure.GetOrCreateList<TEntity>();
            return new RepositoryList<TEntity, TKey>(list);
        }

        /// <inheritdoc/>
        public override int SaveChanges()
        {
            return ResetChanges();
        }
        #endregion

        #region Relationships
        /// <summary>
        /// Восстановить навигационные связи по внешним ключам.
        /// </summary>
        /// <remarks>
        /// Вызывается после <c>Load</c> у файлового или WASM-хранилища.
        /// Переопределите в наследнике, чтобы явно заполнить навигационные свойства (например, <c>User.Role</c>).
        /// Базовая реализация пустая — связи не угадываются автоматически для всего графа.
        /// </remarks>
        protected virtual void FixupRelationships()
        {
        }

        /// <summary>
        /// Публичный вызов <see cref="FixupRelationships"/>.
        /// </summary>
        public void Fixup()
        {
            FixupRelationships();
        }

        /// <summary>
        /// Гидратация одной навигации для всех сущностей типа <typeparamref name="TEntity"/> в памяти.
        /// </summary>
        /// <remarks>
        /// Конвенции:
        /// <list type="bullet">
        /// <item>Ссылка: свойство <c>Role</c> + FK <c>RoleId</c> на текущей сущности.</item>
        /// <item>Коллекция: свойство <c>Users</c> типа <c>List&lt;User&gt;</c> + FK <c>{EntityName}Id</c> на связанной сущности (например, <c>RoleId</c>).</item>
        /// </list>
        /// </remarks>
        protected virtual void HydrateNavigation<TEntity>(PropertyInfo navigationProperty)
            where TEntity : class
        {
            HydrateNavigation(typeof(TEntity), navigationProperty);
        }

        /// <summary>
        /// Гидратация одной навигации для всех сущностей указанного типа <paramref name="entityType"/> в памяти.
        /// Поддерживает как корневой уровень (<c>Include</c>), так и вложенные уровни (<c>ThenInclude</c>).
        /// </summary>
        protected virtual void HydrateNavigation(Type entityType, PropertyInfo navigationProperty)
        {
            XArgumentNull.ThrowIfNull(entityType, nameof(entityType));
            XArgumentNull.ThrowIfNull(navigationProperty, nameof(navigationProperty));

            var collectionItemType = navigationProperty.PropertyType.GetClassicCollectionItemType();
            if (collectionItemType is not null)
            {
                HydrateCollectionNavigation(entityType, navigationProperty, collectionItemType);
                return;
            }

            HydrateReferenceNavigation(entityType, navigationProperty);
        }

        /// <summary>
        /// Гидратация ссылочной навигации (N:1 / 1:1), например <c>User.Role</c>.
        /// </summary>
        protected virtual void HydrateReferenceNavigation(Type entityType, PropertyInfo navigationProperty)
        {
            var relatedType = navigationProperty.PropertyType;
            if (!relatedType.IsClass || relatedType == typeof(string))
            {
                return;
            }

            var fkProperty = FindForeignKeyProperty(entityType, relatedType)
                ?? entityType.GetProperty(navigationProperty.Name + "Id",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);
            var relatedIdProperty = relatedType.GetProperty("Id",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);
            if (fkProperty is null || relatedIdProperty is null)
            {
                return;
            }

            var entities = _structure.GetOrCreateList(entityType);
            var relatedList = _structure.GetList(relatedType);
            if (relatedList is null || relatedList.Count == 0)
            {
                foreach (var entity in entities)
                {
                    if (entity is not null)
                    {
                        navigationProperty.SetValue(entity, null);
                    }
                }

                return;
            }

            var relatedById = new Dictionary<object, object>();
            foreach (var related in relatedList)
            {
                if (related is null)
                {
                    continue;
                }

                var id = relatedIdProperty.GetValue(related);
                if (id is not null)
                {
                    relatedById[id] = related;
                }
            }

            foreach (var entity in entities)
            {
                if (entity is null)
                {
                    continue;
                }

                var fkValue = fkProperty.GetValue(entity);
                if (fkValue is null)
                {
                    navigationProperty.SetValue(entity, null);
                    continue;
                }

                relatedById.TryGetValue(fkValue, out var related);
                navigationProperty.SetValue(entity, related);
            }
        }

        /// <summary>
        /// Гидратация коллекционной навигации (1:N), например <c>Role.Users</c>.
        /// </summary>
        protected virtual void HydrateCollectionNavigation(Type entityType, PropertyInfo navigationProperty, Type relatedType)
        {
            var entityIdProperty = entityType.GetProperty("Id",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);
            var fkProperty = FindForeignKeyProperty(relatedType, entityType);
            if (entityIdProperty is null || fkProperty is null)
            {
                return;
            }

            var entities = _structure.GetOrCreateList(entityType);
            var relatedList = _structure.GetList(relatedType) ?? Array.Empty<object>();

            foreach (var entity in entities)
            {
                if (entity is null)
                {
                    continue;
                }

                var entityId = entityIdProperty.GetValue(entity);
                var children = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(relatedType))!;

                if (entityId is not null)
                {
                    foreach (var related in relatedList)
                    {
                        if (related is null)
                        {
                            continue;
                        }

                        var fkValue = fkProperty.GetValue(related);
                        if (fkValue is not null && fkValue.Equals(entityId))
                        {
                            children.Add(related);
                        }
                    }
                }

                navigationProperty.SetValue(entity, children);
            }
        }

        /// <summary>
        /// Найти FK-свойство на <paramref name="dependentType"/>, указывающее на <paramref name="principalType"/>.
        /// </summary>
        /// <remarks>
        /// Пробует <c>{PrincipalName}Id</c> и вариант без суффикса <c>Entity</c>
        /// (например, <c>RoleEntity</c> → <c>RoleId</c>).
        /// </remarks>
        protected static PropertyInfo? FindForeignKeyProperty(Type dependentType, Type principalType)
        {
            var candidates = new List<string> { principalType.Name + "Id" };
            const string entitySuffix = "Entity";
            if (principalType.Name.EndsWith(entitySuffix, StringComparison.Ordinal)
                && principalType.Name.Length > entitySuffix.Length)
            {
                candidates.Add(principalType.Name[..^entitySuffix.Length] + "Id");
            }

            foreach (var name in candidates)
            {
                var property = dependentType.GetProperty(name,
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);
                if (property is not null)
                {
                    return property;
                }
            }

            return null;
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Найти индекс сущности по идентификатору.
        /// </summary>
        protected static int FindIndexById<TEntity, TKey>(List<TEntity> list, TKey id)
            where TEntity : class, ILotusIdentifierId<TKey>
            where TKey : notnull, IEquatable<TKey>
        {
            for (var i = 0; i < list.Count; i++)
            {
                if (list[i].Id.Equals(id))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Найти сущность по идентификатору.
        /// </summary>
        protected static TEntity? FindById<TEntity, TKey>(List<TEntity> list, TKey id)
            where TEntity : class, ILotusIdentifierId<TKey>
            where TKey : notnull, IEquatable<TKey>
        {
            var index = FindIndexById(list, id);
            return index >= 0 ? list[index] : null;
        }
        #endregion

        #region ILotusDataStorage methods
        /// <inheritdoc/>
        public override IQueryable<TEntity> Query<TEntity>()
        {
            return _structure.GetOrCreateList<TEntity>().AsQueryable();
        }

        /// <inheritdoc/>
        public override IQueryable<TEntity> Query<TEntity>(Action<ILotusIncludeBuilder<TEntity>> include)
        {
            XArgumentNull.ThrowIfNull(include, nameof(include));
            var builder = new InMemoryIncludeBuilder<TEntity>(this);
            include(builder);
            builder.Apply();
            return Query<TEntity>();
        }

        /// <inheritdoc/>
        public override TEntity? GetById<TEntity, TKey>(TKey id)
            where TEntity : class
        {
            return FindById(_structure.GetOrCreateList<TEntity>(), id);
        }

        /// <inheritdoc/>
        public override IList<TEntity> GetByIds<TEntity, TKey>(IEnumerable<TKey> ids)
        {
            XArgumentNull.ThrowIfNull(ids, nameof(ids));
            var idSet = ids as ISet<TKey> ?? ids.ToHashSet();
            var list = _structure.GetOrCreateList<TEntity>();
            var result = new List<TEntity>();
            foreach (var entity in list)
            {
                if (idSet.Contains(entity.Id))
                {
                    result.Add(entity);
                }
            }

            return result;
        }

        /// <inheritdoc/>
        public override TEntity? GetByName<TEntity>(string name)
            where TEntity : class
        {
            return _structure.GetOrCreateList<TEntity>().Find(x => x.Name == name);
        }

        /// <inheritdoc/>
        public override TEntity GetOrAdd<TEntity, TKey>(TKey id)
        {
            var list = _structure.GetOrCreateList<TEntity>();
            var existing = FindById(list, id);
            if (existing is not null)
            {
                return existing;
            }

            var entity = new TEntity { Id = id };
            list.Add(entity);
            MarkChanged();
            return entity;
        }

        /// <inheritdoc/>
        public override TEntity Add<TEntity>(TEntity entity)
        {
            XArgumentNull.ThrowIfNull(entity, nameof(entity));
            _structure.GetOrCreateList<TEntity>().Add(entity);
            MarkChanged();
            return entity;
        }

        /// <inheritdoc/>
        public override TEntity AddOrUpdate<TEntity, TKey>(TEntity entity)
        {
            XArgumentNull.ThrowIfNull(entity, nameof(entity));
            var list = _structure.GetOrCreateList<TEntity>();
            var index = FindIndexById(list, entity.Id);
            if (index < 0)
            {
                list.Add(entity);
                MarkChanged();
                return entity;
            }

            list[index] = entity;
            MarkChanged();
            return entity;
        }

        /// <inheritdoc/>
        public override void AddRange<TEntity>(IEnumerable<TEntity> entities)
        {
            XArgumentNull.ThrowIfNull(entities, nameof(entities));
            var items = entities as ICollection<TEntity> ?? entities.ToArray();
            _structure.GetOrCreateList<TEntity>().AddRange(items);
            MarkChanged(items.Count);
        }

        /// <inheritdoc/>
        public override TEntity Update<TEntity>(TEntity entity)
        {
            XArgumentNull.ThrowIfNull(entity, nameof(entity));
            MarkChanged();
            return entity;
        }

        /// <inheritdoc/>
        public override void UpdateRange<TEntity>(IEnumerable<TEntity> entities)
        {
            XArgumentNull.ThrowIfNull(entities, nameof(entities));
#if UNITY_2017_1_OR_NEWER
            var count = entities is ICollection<TEntity> collection
                ? collection.Count
                : entities.Count();
#else
            var count = entities.TryGetNonEnumeratedCount(out var nonEnumeratedCount)
                ? nonEnumeratedCount
                : entities.Count();
#endif
            MarkChanged(Math.Max(count, 1));
        }

        /// <inheritdoc/>
        public override void Remove<TEntity>(TEntity entity)
        {
            XArgumentNull.ThrowIfNull(entity, nameof(entity));
            if (_structure.GetOrCreateList<TEntity>().Remove(entity))
            {
                MarkChanged();
            }
        }

        /// <inheritdoc/>
        public override void RemoveRange<TEntity>(IEnumerable<TEntity> entities)
        {
            XArgumentNull.ThrowIfNull(entities, nameof(entities));
            var list = _structure.GetOrCreateList<TEntity>();
            var removed = 0;
            foreach (var entity in entities)
            {
                if (list.Remove(entity))
                {
                    removed++;
                }
            }

            if (removed > 0)
            {
                MarkChanged(removed);
            }
        }

        /// <inheritdoc/>
        public override void SyncRelatedCollections<TEntity, TKey>(IEnumerable<TEntity> entities)
        {
            XArgumentNull.ThrowIfNull(entities, nameof(entities));
            var newEntities = entities.ToList();
            var newIds = newEntities.Select(x => x.Id).ToHashSet();
            var list = _structure.GetOrCreateList<TEntity>();
            var changes = 0;

            for (var i = list.Count - 1; i >= 0; i--)
            {
                if (!newIds.Contains(list[i].Id))
                {
                    list.RemoveAt(i);
                    changes++;
                }
            }

            foreach (var newItem in newEntities)
            {
                var index = FindIndexById(list, newItem.Id);
                if (index < 0)
                {
                    list.Add(newItem);
                    changes++;
                }
                else if (!ReferenceEquals(list[index], newItem))
                {
                    list[index] = newItem;
                    changes++;
                }
            }

            if (changes > 0)
            {
                MarkChanged(changes);
            }
        }
        #endregion
    }
    /**@}*/
}
