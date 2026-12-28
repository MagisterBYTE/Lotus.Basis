using System;
using System.Runtime.CompilerServices;

namespace Lotus.Core
{
    /** \addtogroup CoreECS
     *@{*/
    /// <summary>
    /// Интерфейс фильтра компонентов для хранения списка сущностей с набором определённых компонентов.
    /// </summary>
    public interface ILotusEcsFilterComponent
    {
        /// <summary>
        /// Текущее количество сущностей в фильтре.
        /// </summary>
        int CountEntities { get; }

        /// <summary>
        /// Проверка наличия сущности в фильтре по её индексу.
        /// </summary>
        /// <param name="entityIndex">Индекс слота сущности.</param>
        /// <returns>Статус наличия сущности.</returns>
        bool HasEntity(int entityIndex);

        /// <summary>
        /// Удалить сущность из фильтра по её индексу.
        /// </summary>
        /// <param name="entityIndex">Индекс слота сущности.</param>
        void RemoveEntity(int entityIndex);

        /// <summary>
        /// Включить сущности с указанным типом компонента в фильтр.
        /// </summary>
        /// <param name="componentType">Тип компонента.</param>
        /// <returns>Фильтр.</returns>
        ILotusEcsFilterComponent Include(Type componentType);

        /// <summary>
        /// Исключить сущности с указанным типом компонента из фильтра.
        /// </summary>
        /// <param name="componentType">Тип компонента.</param>
        /// <returns>Фильтр.</returns>
        ILotusEcsFilterComponent Exclude(Type componentType);

        /// <summary>
        /// Проверка на наличие типа компонента в правилах фильтра (включённых или исключённых).
        /// </summary>
        /// <param name="componentType">Тип компонента.</param>
        /// <returns>Статус наличия.</returns>
        bool Exists(Type componentType);

        /// <summary>
        /// Полностью пересчитать сущности фильтра по текущим данным мира.
        /// </summary>
        void UpdateFilter();

        /// <summary>
        /// Точечно проверить и обновить статус конкретной сущности в фильтре за O(M).
        /// </summary>
        /// <param name="entityIndex">Индекс слота сущности.</param>
        void OnEntityComponentsChanged(int entityIndex);

        /// <summary>
        /// Получить срез индексов сущностей, подходящих под фильтр.
        /// </summary>
        /// <returns>Срез индексов сущностей.</returns>
        ReadOnlySpan<int> GetEntitiesSpan();
    }

    /// <summary>
    /// Фильтр компонентов (архетип сущностей с заданным набором включённых и исключённых компонентов).
    /// </summary>
    public class CEcsFilterComponent : ILotusEcsFilterComponent
    {
        #region Fields
        protected internal CEcsWorld? _world;
        protected internal SparseSet _entities;
        protected internal ListArray<Type> _includedComponents;
        protected internal ListArray<Type> _excludedComponents;
        #endregion

        #region Properties
        /// <summary>
        /// Мир, которому принадлежит фильтр.
        /// </summary>
        public CEcsWorld? World
        {
            get => _world;
            set => _world = value;
        }

        /// <summary>
        /// Текущее количество сущностей в фильтре.
        /// </summary>
        public int CountEntities => _entities.Count;

        /// <summary>
        /// Список типов компонентов, которые должны присутствовать у сущности.
        /// </summary>
        public ListArray<Type> IncludedComponents => _includedComponents;

        /// <summary>
        /// Список типов компонентов, которые должны отсутствовать у сущности.
        /// </summary>
        public ListArray<Type> ExcludedComponents => _excludedComponents;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует фильтр предустановленными размерами.
        /// </summary>
        public CEcsFilterComponent()
        {
            _entities = new SparseSet(32, 128);
            _includedComponents = new ListArray<Type>(8);
            _excludedComponents = new ListArray<Type>(4);
        }

        /// <summary>
        /// Конструктор инициализирует фильтр с учётом настроек мира.
        /// </summary>
        /// <param name="configs">Конфигурация начальных настроек мира.</param>
        public CEcsFilterComponent(CEcsWorldConfigs? configs)
        {
            var capacity = configs?.EntityCacheSize ?? 128;
            _entities = new SparseSet(capacity, capacity);
            _includedComponents = new ListArray<Type>(8);
            _excludedComponents = new ListArray<Type>(4);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Проверка наличия сущности в фильтре по её индексу.
        /// </summary>
        /// <param name="entityIndex">Индекс слота сущности.</param>
        /// <returns>Статус наличия сущности.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool HasEntity(int entityIndex)
        {
            return _entities.Contains(entityIndex);
        }

        /// <summary>
        /// Удалить сущность из фильтра по её индексу.
        /// </summary>
        /// <param name="entityIndex">Индекс слота сущности.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void RemoveEntity(int entityIndex)
        {
            _entities.Remove(entityIndex);
        }

        /// <summary>
        /// Включить сущности с указанным типом компонента в фильтр.
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента.</typeparam>
        /// <returns>Текущий фильтр (Fluent API).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public CEcsFilterComponent Include<TComponent>() where TComponent : struct
        {
            Include(typeof(TComponent));
            return this;
        }

        /// <summary>
        /// Включить сущности с указанным типом компонента в фильтр.
        /// </summary>
        /// <param name="componentType">Тип компонента.</param>
        /// <returns>Текущий фильтр.</returns>
        public ILotusEcsFilterComponent Include(Type componentType)
        {
            if (!_includedComponents.Contains(componentType))
            {
                _includedComponents.Add(componentType);
                UpdateFilter();
            }
            return this;
        }

        /// <summary>
        /// Исключить сущности с указанным типом компонента из фильтра.
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента.</typeparam>
        /// <returns>Текущий фильтр (Fluent API).</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public CEcsFilterComponent Exclude<TComponent>() where TComponent : struct
        {
            Exclude(typeof(TComponent));
            return this;
        }

        /// <summary>
        /// Исключить сущности с указанным типом компонента из фильтра.
        /// </summary>
        /// <param name="componentType">Тип компонента.</param>
        /// <returns>Текущий фильтр.</returns>
        public ILotusEcsFilterComponent Exclude(Type componentType)
        {
            if (!_excludedComponents.Contains(componentType))
            {
                _excludedComponents.Add(componentType);
                if (_world != null && _world._componentsData.TryGetValue(componentType, out var componentData))
                {
                    var excludeEntities = componentData.GetEntitiesSpan();
                    for (var i = 0; i < excludeEntities.Length; i++)
                    {
                        _entities.Remove(excludeEntities[i]);
                    }
                }
            }
            return this;
        }

        /// <summary>
        /// Проверка на наличие типа компонента в правилах фильтра.
        /// </summary>
        /// <typeparam name="TComponent">Тип компонента.</typeparam>
        /// <returns>Статус наличия.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Exists<TComponent>() where TComponent : struct
        {
            return Exists(typeof(TComponent));
        }

        /// <summary>
        /// Проверка на наличие типа компонента в правилах фильтра.
        /// </summary>
        /// <param name="componentType">Тип компонента.</param>
        /// <returns>Статус наличия.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Exists(Type componentType)
        {
            return _includedComponents.Contains(componentType) || _excludedComponents.Contains(componentType);
        }

        /// <summary>
        /// Проверка, удовлетворяет ли сущность всем правилам включения и исключения данного фильтра.
        /// </summary>
        /// <param name="entityIndex">Индекс слота сущности.</param>
        /// <returns>True, если сущность подходит под фильтр.</returns>
        public bool IsEntityMatch(int entityIndex)
        {
            if (_world == null || _includedComponents.Count == 0)
            {
                return false;
            }

            // Проверяем наличие всех обязательных компонентов
            for (var i = 0; i < _includedComponents.Count; i++)
            {
                if (!_world._componentsData.TryGetValue(_includedComponents[i], out var componentData) ||
                    !componentData.HasEntity(entityIndex))
                {
                    return false;
                }
            }

            // Проверяем отсутствие всех исключённых компонентов
            for (var i = 0; i < _excludedComponents.Count; i++)
            {
                if (_world._componentsData.TryGetValue(_excludedComponents[i], out var componentData) &&
                    componentData.HasEntity(entityIndex))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Точечно проверить и обновить статус конкретной сущности в фильтре после изменения её компонентов.
        /// </summary>
        /// <param name="entityIndex">Индекс слота сущности.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void OnEntityComponentsChanged(int entityIndex)
        {
            if (IsEntityMatch(entityIndex))
            {
                _entities.Add(entityIndex);
            }
            else
            {
                _entities.Remove(entityIndex);
            }
        }

        /// <summary>
        /// Полностью пересчитать сущности фильтра по текущим данным мира (используется при настройке фильтра или после загрузки снимка).
        /// </summary>
        public void UpdateFilter()
        {
            _entities.Clear();

            if (_world == null || _includedComponents.Count == 0)
            {
                return;
            }

            // Находим самый маленький пул среди включённых компонентов для минимизации итераций
            ILotusEcsComponentData? smallestPool = null;
            for (var i = 0; i < _includedComponents.Count; i++)
            {
                if (!_world._componentsData.TryGetValue(_includedComponents[i], out var pool) || pool.Count == 0)
                {
                    return; // Если хотя бы одного обязательного пула нет или он пуст — совпадений быть не может
                }

                if (smallestPool == null || pool.Count < smallestPool.Count)
                {
                    smallestPool = pool;
                }
            }

            if (smallestPool == null)
            {
                return;
            }

            var candidateEntities = smallestPool.GetEntitiesSpan();
            for (var i = 0; i < candidateEntities.Length; i++)
            {
                var entityIndex = candidateEntities[i];
                if (IsEntityMatch(entityIndex))
                {
                    _entities.Add(entityIndex);
                }
            }
        }

        /// <summary>
        /// Получить срез индексов сущностей, подходящих под фильтр (без выделения памяти и мусорного хвоста).
        /// </summary>
        /// <returns>Срез индексов сущностей.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlySpan<int> GetEntitiesSpan()
        {
            return _entities.AsSpan();
        }
        #endregion
    }
    /**@}*/
}
