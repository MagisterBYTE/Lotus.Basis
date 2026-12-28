using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Lotus.Core
{
    /** \addtogroup CoreECS
     *@{*/
    /// <summary>
    /// Конфигурация начальных настроек мира ECS.
    /// </summary>
    public class CEcsWorldConfigs
    {
        #region Fields
        /// <summary>
        /// Максимальное количество сущностей в кэше.
        /// </summary>  
        public int EntityCacheSize = 1024;
        
        /// <summary>
        /// Максимальное количество компонентов в кэше.
        /// </summary>
        public int ComponentCacheSize = 1024;
        
        /// <summary>
        /// Максимальное количество пулов компонентов в кэше.
        /// </summary>
        public int PoolsCacheSize = 128;
        
        /// <summary>
        /// Максимальное количество фильтров в кэше.
        /// </summary>
        public int FiltersCacheSize = 32;
        #endregion
    }

    /// <summary>
    /// Мир ECS, управляющий жизненным циклом сущностей (Index + Generation), пулами компонентов,
    /// фильтрами и бинарной сериализацией полного снимка состояния.
    /// </summary>
    public class CEcsWorld
    {
        #region Const
        private const uint SnapshotMagic = 0x5343454C; // "LECS"
        private const int SnapshotVersion = 1;
        #endregion

        #region Fields
        // Конфигурация
        protected internal readonly CEcsWorldConfigs _configs;

        // Сущности (Index + Generation)
        protected internal int _countEntity;
        protected internal int _maxCountEntity;
        protected internal int _currentIdEntity = 1;
        protected internal int[] _generations;
        protected internal int[] _componentCounts;
        protected internal int[] _removedEntities;
        protected internal int _countRemovedEntity;

        // Компоненты и реестр типов для сериализации
        protected internal Dictionary<Type, ILotusEcsComponentData> _componentsData;
        protected internal Dictionary<string, Func<CEcsWorld, ILotusEcsComponentData>> _componentFactories;
        protected internal Dictionary<Type, string> _componentTypeKeys;

        // Фильтры
        protected internal ListArray<CEcsFilterComponent> _filterComponents;
        #endregion

        #region Properties
        /// <summary>
        /// Количество активных сущностей в мире.
        /// </summary>
        public int CountEntity => _countEntity;

        /// <summary>
        /// Словарь пулов компонентов.
        /// </summary>
        public Dictionary<Type, ILotusEcsComponentData> ComponentsData => _componentsData;

        /// <summary>
        /// Список зарегистрированных фильтров компонентов.
        /// </summary>
        public ListArray<CEcsFilterComponent> FilterComponents => _filterComponents;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует мир с указанными настройками.
        /// </summary>
        /// <param name="configs">Конфигурация начальных настроек мира.</param>
        public CEcsWorld(CEcsWorldConfigs? configs = null)
        {
            _configs = configs ?? new CEcsWorldConfigs();
            _maxCountEntity = Math.Max(16, _configs.EntityCacheSize);

            _generations = new int[_maxCountEntity];
            _componentCounts = new int[_maxCountEntity];
            _removedEntities = new int[_maxCountEntity];

            _componentsData = new Dictionary<Type, ILotusEcsComponentData>(_configs.PoolsCacheSize);
            _componentFactories = new Dictionary<string, Func<CEcsWorld, ILotusEcsComponentData>>(_configs.PoolsCacheSize);
            _componentTypeKeys = new Dictionary<Type, string>(_configs.PoolsCacheSize);

            _filterComponents = new ListArray<CEcsFilterComponent>(_configs.FiltersCacheSize);

            RegisterSystemComponents();
        }
        #endregion

        #region Registration methods
        /// <summary>
        /// Регистрация встроенных системных компонентов для поддержки сериализации из коробки.
        /// </summary>
        protected virtual void RegisterSystemComponents()
        {
            RegisterComponent<EcsDisabledTag>("Sys.Disabled");
            RegisterComponent<EcsDestroyTag>("Sys.Destroy");
            RegisterComponent<EcsMarkedTag>("Sys.Marked");
            RegisterComponent<EcsLayerComponent>("Sys.Layer");
            RegisterComponent<EcsTagComponent>("Sys.Tag");
            RegisterComponent<EcsGroupComponent>("Sys.Group");
        }

        /// <summary>
        /// Зарегистрировать тип компонента в мире под уникальным строковым ключом для бинарного сохранения/загрузки.
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента.</typeparam>
        /// <param name="typeKey">Уникальный строковый идентификатор типа (независимый от сборок и пространств имён).</param>
        /// <param name="writer">Опциональный пользовательский сериализатор (для структур со ссылочными полями).</param>
        /// <param name="reader">Опциональный пользовательский десериализатор (для структур со ссылочными полями).</param>
        public void RegisterComponent<TComponent>(
            string typeKey,
            EcsComponentWriter<TComponent>? writer = null,
            EcsComponentReader<TComponent>? reader = null) where TComponent : struct
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(typeKey);

            var componentType = typeof(TComponent);
            _componentTypeKeys[componentType] = typeKey;
            _componentFactories[typeKey] = world => world.GetOrCreatePoolInternal<TComponent>(writer, reader);

            // Пул создаём сразу, чтобы пользовательские сериализаторы были доступны
            // и при последующем AddComponent, и при сохранении снимка.
            GetOrCreatePoolInternal<TComponent>(writer, reader);
        }
        #endregion

        #region Entity methods
        /// <summary>
        /// Создать новую сущность в мире.
        /// </summary>
        /// <returns>Неизменяемый дескриптор сущности (Index + Generation).</returns>
        public TEcsEntity NewEntity()
        {
            int index;

            if (_countRemovedEntity > 0)
            {
                _countRemovedEntity--;
                index = _removedEntities[_countRemovedEntity];
            }
            else
            {
                index = _currentIdEntity;
                _currentIdEntity++;
            }

            if (index >= _maxCountEntity)
            {
                var newCapacity = Math.Max(index + 1, _maxCountEntity << 1);
                Array.Resize(ref _generations, newCapacity);
                Array.Resize(ref _componentCounts, newCapacity);
                Array.Resize(ref _removedEntities, newCapacity);
                _maxCountEntity = newCapacity;
            }

            // Живой слот хранит положительное поколение; свободный — 0 либо отрицательное следующее поколение.
            var storedGeneration = _generations[index];
            var generation = storedGeneration > 0
                ? storedGeneration
                : storedGeneration < 0
                    ? -storedGeneration
                    : 1;
            if (storedGeneration <= 0)
            {
                _generations[index] = generation;
            }

            _componentCounts[index] = 0;
            _countEntity++;

            return new TEcsEntity(index, generation);
        }

        /// <summary>
        /// Восстановить дескриптор живой сущности по её индексу слота.
        /// </summary>
        /// <param name="entityIndex">Индекс слота сущности.</param>
        /// <returns>Дескриптор сущности или <see cref="TEcsEntity.Null"/>, если слот неактивен.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TEcsEntity GetEntity(int entityIndex)
        {
            if ((uint)entityIndex < (uint)_maxCountEntity)
            {
                var generation = _generations[entityIndex];
                if (generation > 0)
                {
                    return new TEcsEntity(entityIndex, generation);
                }
            }
            return TEcsEntity.Null;
        }

        /// <summary>
        /// Проверить, жива ли сущность в мире (совпадает ли поколение слота).
        /// </summary>
        /// <param name="entity">Дескриптор сущности.</param>
        /// <returns>True, если сущность существует и актуальна.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsAlive(TEcsEntity entity)
        {
            return entity.Generation > 0
                && (uint)entity.Index < (uint)_maxCountEntity
                && _generations[entity.Index] == entity.Generation;
        }

        /// <summary>
        /// Получить текущее количество компонентов, прикреплённых к сущности.
        /// </summary>
        /// <param name="entity">Дескриптор сущности.</param>
        /// <returns>Количество компонентов или 0, если сущность мертва.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int GetComponentCount(TEcsEntity entity)
        {
            return IsAlive(entity) ? _componentCounts[entity.Index] : 0;
        }

        /// <summary>
        /// Удалить сущность из мира, очистить все её компоненты, обновить фильтры и инкрементировать поколение слота.
        /// </summary>
        /// <param name="entity">Дескриптор сущности.</param>
        /// <returns>True, если сущность была жива и успешно удалена.</returns>
        public bool RemoveEntity(TEcsEntity entity)
        {
            if (!IsAlive(entity))
            {
                return false;
            }

            var index = entity.Index;

            // Удаляем все прикреплённые компоненты из пулов
            if (_componentCounts[index] > 0)
            {
                foreach (var pool in _componentsData.Values)
                {
                    pool.RemoveEntity(index);
                }
                _componentCounts[index] = 0;
            }

            // Исключаем сущность из всех фильтров
            for (var i = 0; i < _filterComponents.Count; i++)
            {
                _filterComponents[i].RemoveEntity(index);
            }

            // Инкрементируем поколение и помечаем слот неактивным отрицательным значением,
            // чтобы GetEntity возвращал Null до повторной выдачи слота.
            var currentGeneration = _generations[index];
            if (currentGeneration < 0)
            {
                currentGeneration = -currentGeneration;
            }
            var nextGeneration = currentGeneration + 1;
            if (nextGeneration <= 0)
            {
                nextGeneration = 1;
            }
            _generations[index] = -nextGeneration;

            // Возвращаем слот в пул свободных индексов
            if (_countRemovedEntity >= _removedEntities.Length)
            {
                Array.Resize(ref _removedEntities, _removedEntities.Length << 1);
            }
            _removedEntities[_countRemovedEntity] = index;
            _countRemovedEntity++;
            _countEntity--;

            return true;
        }

        /// <summary>
        /// Полностью очистить мир от всех сущностей и компонентов (сохраняя зарегистрированные фильтры и фабрики типов).
        /// </summary>
        public void Clear()
        {
            foreach (var pool in _componentsData.Values)
            {
                pool.Clear();
            }

            for (var i = 0; i < _filterComponents.Count; i++)
            {
                _filterComponents[i].UpdateFilter();
            }

            Array.Clear(_generations, 0, _generations.Length);
            Array.Clear(_componentCounts, 0, _componentCounts.Length);
            Array.Clear(_removedEntities, 0, _removedEntities.Length);

            _countEntity = 0;
            _countRemovedEntity = 0;
            _currentIdEntity = 1;
        }

        /// <summary>
        /// Увеличить количество компонентов для сущности.
        /// </summary>
        /// <param name="entityIndex">Индекс слота сущности.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void IncrementComponentCount(int entityIndex)
        {
            if ((uint)entityIndex < (uint)_maxCountEntity)
            {
                _componentCounts[entityIndex]++;
            }
        }

        /// <summary>
        /// Уменьшить количество компонентов для сущности.
        /// </summary>
        /// <param name="entityIndex">Индекс слота сущности.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void DecrementComponentCount(int entityIndex)
        {
            if ((uint)entityIndex < (uint)_maxCountEntity && _componentCounts[entityIndex] > 0)
            {
                _componentCounts[entityIndex]--;
            }
        }
        #endregion

        #region Component methods
        /// <summary>
        /// Получить или создать пул компонентов для указанного типа.
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента.</typeparam>
        /// <param name="writer">Опциональный пользовательский сериализатор (для структур со ссылочными полями).</param>
        /// <param name="reader">Опциональный пользовательский десериализатор (для структур со ссылочными полями).</param>
        /// <returns>Пул компонентов.</returns>
        private CEcsComponentData<TComponent> GetOrCreatePoolInternal<TComponent>(
            EcsComponentWriter<TComponent>? writer = null,
            EcsComponentReader<TComponent>? reader = null) where TComponent : struct
        {
            var componentType = typeof(TComponent);
            if (_componentsData.TryGetValue(componentType, out var existing))
            {
                var existingPool = (CEcsComponentData<TComponent>)existing;
                if (writer != null && reader != null)
                {
                    existingPool.SetSerializer(writer, reader);
                }
                return existingPool;
            }

            var pool = new CEcsComponentData<TComponent>(_configs)
            {
                World = this
            };

            if (writer != null && reader != null)
            {
                pool.SetSerializer(writer, reader);
            }

            _componentsData.Add(componentType, pool);
            return pool;
        }

        /// <summary>
        /// Добавить компонент указанного типа к сущности.
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента.</typeparam>
        /// <param name="entity">Дескриптор сущности.</param>
        /// <returns>Ссылка на добавленный компонент.</returns>
        public ref TComponent AddComponent<TComponent>(TEcsEntity entity) where TComponent : struct
        {
            EnsureEntityAlive(entity);

            var pool = GetOrCreatePoolInternal<TComponent>();
            if (pool.HasEntity(entity.Index))
            {
                throw new InvalidOperationException($"Component <{typeof(TComponent).Name}> is already attached to {entity}.");
            }

            ref var value = ref pool.AddEntity(entity.Index);
            NotifyFiltersEntityChanged(entity.Index, typeof(TComponent));
            return ref value;
        }

        /// <summary>
        /// Добавить компонент указанного типа к сущности с начальным значением.
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента.</typeparam>
        /// <param name="entity">Дескриптор сущности.</param>
        /// <param name="initialValue">Начальное значение компонента.</param>
        /// <returns>Ссылка на добавленный компонент.</returns>
        public ref TComponent AddComponent<TComponent>(TEcsEntity entity, in TComponent initialValue) where TComponent : struct
        {
            ref var value = ref AddComponent<TComponent>(entity);
            value = initialValue;
            return ref value;
        }

        /// <summary>
        /// Получить существующий или добавить новый компонент указанного типа к сущности.
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента.</typeparam>
        /// <param name="entity">Дескриптор сущности.</param>
        /// <returns>Ссылка на существующий или добавленный компонент.</returns>
        public ref TComponent GetOrAddComponent<TComponent>(TEcsEntity entity) where TComponent : struct
        {
            EnsureEntityAlive(entity);

            var pool = GetOrCreatePoolInternal<TComponent>();
            if (pool.HasEntity(entity.Index))
            {
                return ref pool.GetValue(entity.Index);
            }

            ref var value = ref pool.AddEntity(entity.Index);
            NotifyFiltersEntityChanged(entity.Index, typeof(TComponent));
            return ref value;
        }

        /// <summary>
        /// Проверить наличие компонента указанного типа у сущности.
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента.</typeparam>
        /// <param name="entity">Дескриптор сущности.</param>
        /// <returns>True, если сущность жива и имеет данный компонент.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool HasComponent<TComponent>(TEcsEntity entity) where TComponent : struct
        {
            if (!IsAlive(entity))
            {
                return false;
            }

            return _componentsData.TryGetValue(typeof(TComponent), out var pool) && pool.HasEntity(entity.Index);
        }

        /// <summary>
        /// Получить ссылку на компонент указанного типа у сущности.
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента.</typeparam>
        /// <param name="entity">Дескриптор сущности.</param>
        /// <returns>Ссылка на компонент.</returns>
        public ref TComponent GetComponent<TComponent>(TEcsEntity entity) where TComponent : struct
        {
            EnsureEntityAlive(entity);

            if (_componentsData.TryGetValue(typeof(TComponent), out var pool))
            {
                var typedPool = (CEcsComponentData<TComponent>)pool;
                if (typedPool.HasEntity(entity.Index))
                {
                    return ref typedPool.GetValue(entity.Index);
                }
            }

            throw new InvalidOperationException($"Component <{typeof(TComponent).Name}> is not attached to {entity}.");
        }

        /// <summary>
        /// Установить или обновить значение компонента у сущности (при отсутствии — добавит).
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента.</typeparam>
        /// <param name="entity">Дескриптор сущности.</param>
        /// <param name="value">Новое значение компонента.</param>
        public void SetComponent<TComponent>(TEcsEntity entity, in TComponent value) where TComponent : struct
        {
            EnsureEntityAlive(entity);

            var pool = GetOrCreatePoolInternal<TComponent>();
            var isNew = !pool.HasEntity(entity.Index);
            pool.SetValue(entity.Index, in value);

            if (isNew)
            {
                NotifyFiltersEntityChanged(entity.Index, typeof(TComponent));
            }
        }

        /// <summary>
        /// Удалить компонент указанного типа у сущности.
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента.</typeparam>
        /// <param name="entity">Дескриптор сущности.</param>
        /// <returns>True, если компонент был найден и удалён.</returns>
        public bool RemoveComponent<TComponent>(TEcsEntity entity) where TComponent : struct
        {
            if (!IsAlive(entity))
            {
                return false;
            }

            var componentType = typeof(TComponent);
            if (_componentsData.TryGetValue(componentType, out var pool) && pool.RemoveEntity(entity.Index))
            {
                NotifyFiltersEntityChanged(entity.Index, componentType);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Получить типизированный пул компонентов.
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента.</typeparam>
        /// <returns>Пул компонентов или null, если пул ещё не создавался.</returns>
        public CEcsComponentData<TComponent>? GetComponentData<TComponent>() where TComponent : struct
        {
            if (_componentsData.TryGetValue(typeof(TComponent), out var pool))
            {
                return (CEcsComponentData<TComponent>)pool;
            }
            return null;
        }

        /// <summary>
        /// Получить или создать типизированный пул компонентов.
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента.</typeparam>
        /// <returns>Пул компонентов.</returns>
        public CEcsComponentData<TComponent> GetOrCreateComponentData<TComponent>() where TComponent : struct
        {
            return GetOrCreatePoolInternal<TComponent>();
        }

        /// <summary>
        /// Убедиться, что сущность жива.
        /// </summary>
        /// <param name="entity">Дескриптор сущности.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void EnsureEntityAlive(TEcsEntity entity)
        {
            if (!IsAlive(entity))
            {
                throw new InvalidOperationException($"Entity {entity} is not alive or has an outdated generation.");
            }
        }
        #endregion

        #region Filter methods
        /// <summary>
        /// Создать и зарегистрировать новый фильтр компонентов в мире.
        /// </summary>
        /// <returns>Созданный фильтр компонентов.</returns>
        public CEcsFilterComponent CreateFilterComponent()
        {
            var filterComponent = new CEcsFilterComponent(_configs)
            {
                World = this
            };
            _filterComponents.Add(filterComponent);
            return filterComponent;
        }

        /// <summary>
        /// Точечно уведомить только те фильтры, которые зависят от изменённого типа компонента.
        /// </summary>
        /// <param name="entityIndex">Индекс слота сущности.</param>
        /// <param name="changedComponentType">Тип добавленного или удалённого компонента.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected internal void NotifyFiltersEntityChanged(int entityIndex, Type changedComponentType)
        {
            for (var i = 0; i < _filterComponents.Count; i++)
            {
                var filter = _filterComponents[i];
                if (filter.Exists(changedComponentType))
                {
                    filter.OnEntityComponentsChanged(entityIndex);
                }
            }
        }
        #endregion

        #region Binary Snapshot Serialization
        /// <summary>
        /// Сохранить полный снимок состояния мира (сущности, поколения, пул свободных слотов и все пулы компонентов) в бинарный поток.
        /// </summary>
        /// <param name="writer">Бинарный писатель.</param>
        public void SaveSnapshot(BinaryWriter writer)
        {
            ArgumentNullException.ThrowIfNull(writer);

            // 1. Заголовок формата и версия
            writer.Write(SnapshotMagic);
            writer.Write(SnapshotVersion);

            // 2. Состояние слотов сущностей
            writer.Write(_countEntity);
            writer.Write(_currentIdEntity);
            writer.Write(_maxCountEntity);

            // Записываем поколения активного диапазона [0 .. _currentIdEntity)
            var genLength = Math.Min(_currentIdEntity, _generations.Length);
            writer.Write(genLength);
            if (genLength > 0)
            {
                writer.Write(MemoryMarshal.AsBytes(_generations.AsSpan(0, genLength)));
            }

            // Записываем пул свободных индексов
            writer.Write(_countRemovedEntity);
            if (_countRemovedEntity > 0)
            {
                writer.Write(MemoryMarshal.AsBytes(_removedEntities.AsSpan(0, _countRemovedEntity)));
            }

            // 3. Подсчитываем непустые пулы компонентов для записи
            var poolsToWrite = new List<(string Key, ILotusEcsComponentData Pool)>(_componentsData.Count);
            foreach (var kvp in _componentsData)
            {
                if (kvp.Value.Count == 0)
                {
                    continue;
                }

                if (!_componentTypeKeys.TryGetValue(kvp.Key, out var typeKey))
                {
                    throw new InvalidOperationException(
                        $"Component type '{kvp.Key.Name}' is not registered for serialization. Call world.RegisterComponent<{kvp.Key.Name}>(...) before saving.");
                }

                poolsToWrite.Add((typeKey, kvp.Value));
            }

            writer.Write(poolsToWrite.Count);
            for (var i = 0; i < poolsToWrite.Count; i++)
            {
                writer.Write(poolsToWrite[i].Key);
                poolsToWrite[i].Pool.Serialize(writer);
            }
        }

        /// <summary>
        /// Сохранить полный снимок состояния мира в массив байтов.
        /// </summary>
        /// <returns>Массив байтов снимка мира.</returns>
        public byte[] SaveSnapshotToBytes()
        {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            SaveSnapshot(writer);
            return stream.ToArray();
        }

        /// <summary>
        /// Загрузить полный снимок состояния мира из бинарного потока с восстановлением всех поколений, ссылок и фильтров.
        /// </summary>
        /// <param name="reader">Бинарный читатель.</param>
        public void LoadSnapshot(BinaryReader reader)
        {
            ArgumentNullException.ThrowIfNull(reader);

            var magic = reader.ReadUInt32();
            if (magic != SnapshotMagic)
            {
                throw new InvalidDataException("Invalid ECS snapshot header signature.");
            }

            var version = reader.ReadInt32();
            if (version != SnapshotVersion)
            {
                throw new NotSupportedException($"Unsupported ECS snapshot version: {version}.");
            }

            // Очищаем текущее состояние мира перед загрузкой
            foreach (var pool in _componentsData.Values)
            {
                pool.Clear();
            }

            // Восстанавливаем состояние слотов сущностей
            _countEntity = reader.ReadInt32();
            _currentIdEntity = reader.ReadInt32();
            var savedMaxCount = reader.ReadInt32();

            var requiredCapacity = Math.Max(_maxCountEntity, Math.Max(savedMaxCount, _currentIdEntity + 1));
            if (requiredCapacity > _maxCountEntity)
            {
                _generations = new int[requiredCapacity];
                _componentCounts = new int[requiredCapacity];
                _removedEntities = new int[requiredCapacity];
                _maxCountEntity = requiredCapacity;
            }
            else
            {
                Array.Clear(_generations, 0, _generations.Length);
                Array.Clear(_componentCounts, 0, _componentCounts.Length);
                Array.Clear(_removedEntities, 0, _removedEntities.Length);
            }

            var genLength = reader.ReadInt32();
            if (genLength > 0)
            {
                reader.BaseStream.ReadExactly(MemoryMarshal.AsBytes(_generations.AsSpan(0, genLength)));
            }

            _countRemovedEntity = reader.ReadInt32();
            if (_countRemovedEntity > 0)
            {
                if (_countRemovedEntity > _removedEntities.Length)
                {
                    _removedEntities = new int[_countRemovedEntity];
                }
                reader.BaseStream.ReadExactly(MemoryMarshal.AsBytes(_removedEntities.AsSpan(0, _countRemovedEntity)));
            }

            // Восстанавливаем пулы компонентов
            var poolCount = reader.ReadInt32();
            for (var i = 0; i < poolCount; i++)
            {
                var typeKey = reader.ReadString();
                if (!_componentFactories.TryGetValue(typeKey, out var factory))
                {
                    throw new InvalidOperationException(
                        $"Unknown component type key '{typeKey}' in snapshot. Register it via world.RegisterComponent<T>(\"{typeKey}\") before loading.");
                }

                var pool = factory(this);
                pool.Deserialize(reader);
            }

            // Пересобираем все фильтры мира под загруженные данные
            for (var i = 0; i < _filterComponents.Count; i++)
            {
                _filterComponents[i].UpdateFilter();
            }
        }

        /// <summary>
        /// Загрузить полный снимок состояния мира из массива байтов.
        /// </summary>
        /// <param name="data">Массив байтов снимка мира.</param>
        public void LoadSnapshotFromBytes(byte[] data)
        {
            ArgumentNullException.ThrowIfNull(data);
            using var stream = new MemoryStream(data, writable: false);
            using var reader = new BinaryReader(stream);
            LoadSnapshot(reader);
        }
        #endregion
    }
    /**@}*/
}
