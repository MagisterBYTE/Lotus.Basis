using System;
using System.Collections.Generic;

namespace Lotus.Core
{
    /** \addtogroup CoreECS
     *@{*/
    /// <summary>
    /// Базовый интерфейс определения системы для реализации логики в ECS.
    /// </summary>
    public interface ILotusEcsSystem
    {
        /// <summary>
        /// Статус недоступности (отключения) системы.
        /// </summary>
        bool IsDisabled { get; set; }

        /// <summary>
        /// Порядок исполнения системы (меньшее значение выполняется раньше).
        /// </summary>
        int OrderExecution { get; set; }
    }

    /// <summary>
    /// Интерфейс подсистемы для предварительной инициализации.
    /// </summary>
    public interface ILotusEcsPreInitSystem : ILotusEcsSystem
    {
        /// <summary>
        /// Предварительная инициализация подсистемы.
        /// </summary>
        /// <param name="systems">Контекст систем.</param>
        void PreInit(CEcsSystems systems);
    }

    /// <summary>
    /// Интерфейс подсистемы для основной инициализации.
    /// </summary>
    public interface ILotusEcsInitSystem : ILotusEcsSystem
    {
        /// <summary>
        /// Инициализация подсистемы.
        /// </summary>
        /// <param name="systems">Контекст систем.</param>
        void Init(CEcsSystems systems);
    }

    /// <summary>
    /// Интерфейс подсистемы для постоянного покадрового обновления.
    /// </summary>
    public interface ILotusEcsUpdateSystem : ILotusEcsSystem
    {
        /// <summary>
        /// Покадровое обновление подсистемы.
        /// </summary>
        /// <param name="systems">Контекст систем.</param>
        void Update(CEcsSystems systems);
    }

    /// <summary>
    /// Интерфейс подсистемы для позднего покадрового обновления.
    /// </summary>
    public interface ILotusEcsLateUpdateSystem : ILotusEcsSystem
    {
        /// <summary>
        /// Позднее покадровое обновление подсистемы.
        /// </summary>
        /// <param name="systems">Контекст систем.</param>
        void LateUpdate(CEcsSystems systems);
    }

    /// <summary>
    /// Интерфейс подсистемы для фиксированного по времени обновления (физика).
    /// </summary>
    public interface ILotusEcsFixedUpdateSystem : ILotusEcsSystem
    {
        /// <summary>
        /// Фиксированное обновление подсистемы.
        /// </summary>
        /// <param name="systems">Контекст систем.</param>
        void FixedUpdate(CEcsSystems systems);
    }

    /// <summary>
    /// Интерфейс подсистемы для освобождения ресурсов при завершении работы.
    /// </summary>
    public interface ILotusEcsDestroySystem : ILotusEcsSystem
    {
        /// <summary>
        /// Завершение работы подсистемы.
        /// </summary>
        /// <param name="systems">Контекст систем.</param>
        void Destroy(CEcsSystems systems);
    }

    /// <summary>
    /// Интерфейс подсистемы для финальной очистки после основного завершения работы.
    /// </summary>
    public interface ILotusEcsPostDestroySystem : ILotusEcsSystem
    {
        /// <summary>
        /// Финальная очистка подсистемы.
        /// </summary>
        /// <param name="systems">Контекст систем.</param>
        void PostDestroy(CEcsSystems systems);
    }

    /// <summary>
    /// Встроенная системная логика отложенного удаления сущностей, помеченных тегом <see cref="EcsDestroyTag"/>.
    /// </summary>
    public class CEcsDestroyEntitySystem : ILotusEcsInitSystem, ILotusEcsLateUpdateSystem
    {
        #region Fields
        private readonly List<CEcsFilterComponent> _destroyFilters = new(2);
        private int[] _removeBuffer = new int[64];
        #endregion

        #region Properties
        /// <summary>
        /// Статус недоступности системы.
        /// </summary>
        public bool IsDisabled { get; set; }

        /// <summary>
        /// Порядок исполнения (по умолчанию выполняется в конце кадра).
        /// </summary>
        public int OrderExecution { get; set; } = 10000;
        #endregion

        #region Main methods
        /// <summary>
        /// Инициализация фильтров удаления для всех миров в контексте систем.
        /// </summary>
        /// <param name="systems">Контекст систем.</param>
        public void Init(CEcsSystems systems)
        {
            _destroyFilters.Clear();
            for (var i = 0; i < systems.Worlds.Count; i++)
            {
                var filter = systems.Worlds[i].CreateFilterComponent().Include<EcsDestroyTag>();
                _destroyFilters.Add(filter);
            }
        }

        /// <summary>
        /// Удаление всех помеченных сущностей в конце кадра.
        /// </summary>
        /// <param name="systems">Контекст систем.</param>
        public void LateUpdate(CEcsSystems systems)
        {
            var worldCount = Math.Min(systems.Worlds.Count, _destroyFilters.Count);
            for (var w = 0; w < worldCount; w++)
            {
                var world = systems.Worlds[w];
                var filter = _destroyFilters[w];
                var count = filter.CountEntities;

                if (count == 0)
                {
                    continue;
                }

                // Копируем индексы во временный буфер, так как удаление сущности изменяет коллекцию фильтра
                if (_removeBuffer.Length < count)
                {
                    _removeBuffer = new int[Math.Max(count, _removeBuffer.Length << 1)];
                }

                filter.GetEntitiesSpan().CopyTo(_removeBuffer);

                for (var i = 0; i < count; i++)
                {
                    var entity = world.GetEntity(_removeBuffer[i]);
                    if (!entity.IsNull)
                    {
                        world.RemoveEntity(entity);
                    }
                }
            }
        }
        #endregion
    }

    /// <summary>
    /// Контейнер контекста ECS, управляющий мирами, жизненным циклом систем и порядком их выполнения.
    /// </summary>
    public class CEcsSystems
    {
        #region Fields
        // Список миров
        protected internal ListArray<CEcsWorld> _worlds;

        // Подсистемы логики
        protected internal ListArray<ILotusEcsPreInitSystem> _preInitSystems;
        protected internal ListArray<ILotusEcsInitSystem> _initSystems;
        protected internal ListArray<ILotusEcsUpdateSystem> _updateSystems;
        protected internal ListArray<ILotusEcsLateUpdateSystem> _lateUpdateSystems;
        protected internal ListArray<ILotusEcsFixedUpdateSystem> _fixedUpdateSystems;
        protected internal ListArray<ILotusEcsDestroySystem> _destroySystems;
        protected internal ListArray<ILotusEcsPostDestroySystem> _postDestroySystems;

        // Флаг необходимости пересортировки систем по OrderExecution
        protected internal bool _isDirtyOrder;
        #endregion

        #region Properties
        /// <summary>
        /// Основной (первый) мир в контексте систем.
        /// </summary>
        public CEcsWorld World => _worlds.Count > 0 ? _worlds[0] : throw new InvalidOperationException("No ECS world has been added to CEcsSystems.");

        /// <summary>
        /// Список миров.
        /// </summary>
        public ListArray<CEcsWorld> Worlds => _worlds;

        /// <summary>
        /// Список подсистем предварительной инициализации.
        /// </summary>
        public ListArray<ILotusEcsPreInitSystem> PreInitSystems => _preInitSystems;

        /// <summary>
        /// Список подсистем основной инициализации.
        /// </summary>
        public ListArray<ILotusEcsInitSystem> InitSystems => _initSystems;

        /// <summary>
        /// Список подсистем покадрового обновления.
        /// </summary>
        public ListArray<ILotusEcsUpdateSystem> UpdateSystems => _updateSystems;

        /// <summary>
        /// Список подсистем позднего обновления.
        /// </summary>
        public ListArray<ILotusEcsLateUpdateSystem> LateUpdateSystems => _lateUpdateSystems;

        /// <summary>
        /// Список подсистем фиксированного обновления.
        /// </summary>
        public ListArray<ILotusEcsFixedUpdateSystem> FixedUpdateSystems => _fixedUpdateSystems;

        /// <summary>
        /// Список подсистем завершения работы.
        /// </summary>
        public ListArray<ILotusEcsDestroySystem> DestroySystems => _destroySystems;

        /// <summary>
        /// Список подсистем финальной очистки.
        /// </summary>
        public ListArray<ILotusEcsPostDestroySystem> PostDestroySystems => _postDestroySystems;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует контейнер систем.
        /// </summary>
        public CEcsSystems()
        {
            _worlds = new ListArray<CEcsWorld>(2);

            _preInitSystems = new ListArray<ILotusEcsPreInitSystem>(16);
            _initSystems = new ListArray<ILotusEcsInitSystem>(16);
            _updateSystems = new ListArray<ILotusEcsUpdateSystem>(24);
            _lateUpdateSystems = new ListArray<ILotusEcsLateUpdateSystem>(16);
            _fixedUpdateSystems = new ListArray<ILotusEcsFixedUpdateSystem>(16);
            _destroySystems = new ListArray<ILotusEcsDestroySystem>(16);
            _postDestroySystems = new ListArray<ILotusEcsPostDestroySystem>(16);
        }

        /// <summary>
        /// Конструктор инициализирует контейнер систем с основным миром.
        /// </summary>
        /// <param name="defaultWorld">Основной мир ECS.</param>
        public CEcsSystems(CEcsWorld defaultWorld) : this()
        {
            AddWorld(defaultWorld);
        }
        #endregion

        #region Registration methods
        /// <summary>
        /// Добавить мир в контекст систем.
        /// </summary>
        /// <param name="world">Мир ECS.</param>
        /// <returns>Текущий контейнер систем (Fluent API).</returns>
        public CEcsSystems AddWorld(CEcsWorld world)
        {
            ArgumentNullException.ThrowIfNull(world);
            if (!_worlds.Contains(world))
            {
                _worlds.Add(world);
            }
            return this;
        }

        /// <summary>
        /// Добавить систему в контейнер (автоматически регистрирует её во всех реализованных ею этапах жизненного цикла).
        /// </summary>
        /// <param name="system">Экземпляр системы.</param>
        /// <returns>Текущий контейнер систем (Fluent API).</returns>
        public CEcsSystems Add(ILotusEcsSystem system)
        {
            ArgumentNullException.ThrowIfNull(system);

            if (system is ILotusEcsPreInitSystem preInitSystem)
            {
                _preInitSystems.Add(preInitSystem);
            }
            if (system is ILotusEcsInitSystem initSystem)
            {
                _initSystems.Add(initSystem);
            }
            if (system is ILotusEcsUpdateSystem updateSystem)
            {
                _updateSystems.Add(updateSystem);
            }
            if (system is ILotusEcsLateUpdateSystem lateUpdateSystem)
            {
                _lateUpdateSystems.Add(lateUpdateSystem);
            }
            if (system is ILotusEcsFixedUpdateSystem fixedUpdateSystem)
            {
                _fixedUpdateSystems.Add(fixedUpdateSystem);
            }
            if (system is ILotusEcsDestroySystem destroySystem)
            {
                _destroySystems.Add(destroySystem);
            }
            if (system is ILotusEcsPostDestroySystem postDestroySystem)
            {
                _postDestroySystems.Add(postDestroySystem);
            }

            _isDirtyOrder = true;
            return this;
        }

        /// <summary>
        /// Добавить встроенную систему очистки сущностей с тегом <see cref="EcsDestroyTag"/> в конце кадра.
        /// </summary>
        /// <returns>Текущий контейнер систем (Fluent API).</returns>
        public CEcsSystems AddDestroyEntitySystem()
        {
            return Add(new CEcsDestroyEntitySystem());
        }

        /// <summary>
        /// Принудительно отсортировать все зарегистрированные системы по свойству <see cref="ILotusEcsSystem.OrderExecution"/>.
        /// </summary>
        public void SortSystems()
        {
            SortList(_preInitSystems);
            SortList(_initSystems);
            SortList(_updateSystems);
            SortList(_lateUpdateSystems);
            SortList(_fixedUpdateSystems);
            SortList(_destroySystems);
            SortList(_postDestroySystems);
            _isDirtyOrder = false;
        }

        private static void SortList<TSystem>(ListArray<TSystem> systems) where TSystem : ILotusEcsSystem
        {
            var count = systems.Count;
            if (count <= 1)
            {
                return;
            }

            // Стабильная сортировка вставками для сохранения порядка добавления при одинаковом OrderExecution
            for (var i = 1; i < count; i++)
            {
                var current = systems[i];
                var currentOrder = current.OrderExecution;
                var j = i - 1;

                while (j >= 0 && systems[j].OrderExecution > currentOrder)
                {
                    systems[j + 1] = systems[j];
                    j--;
                }
                systems[j + 1] = current;
            }
        }
        #endregion

        #region Lifecycle execution methods
        /// <summary>
        /// Исполнение всех активных подсистем предварительной инициализации.
        /// </summary>
        public void OnPreInitSystems()
        {
            if (_isDirtyOrder)
            {
                SortSystems();
            }

            for (var i = 0; i < _preInitSystems.Count; i++)
            {
                if (!_preInitSystems[i].IsDisabled)
                {
                    _preInitSystems[i].PreInit(this);
                }
            }
        }

        /// <summary>
        /// Исполнение всех активных подсистем основной инициализации.
        /// </summary>
        public void OnInitSystems()
        {
            if (_isDirtyOrder)
            {
                SortSystems();
            }

            for (var i = 0; i < _initSystems.Count; i++)
            {
                if (!_initSystems[i].IsDisabled)
                {
                    _initSystems[i].Init(this);
                }
            }
        }

        /// <summary>
        /// Исполнение всех активных подсистем покадрового обновления.
        /// </summary>
        public void OnUpdateSystems()
        {
            if (_isDirtyOrder)
            {
                SortSystems();
            }

            for (var i = 0; i < _updateSystems.Count; i++)
            {
                if (!_updateSystems[i].IsDisabled)
                {
                    _updateSystems[i].Update(this);
                }
            }
        }

        /// <summary>
        /// Исполнение всех активных подсистем позднего обновления.
        /// </summary>
        public void OnLateUpdateSystems()
        {
            if (_isDirtyOrder)
            {
                SortSystems();
            }

            for (var i = 0; i < _lateUpdateSystems.Count; i++)
            {
                if (!_lateUpdateSystems[i].IsDisabled)
                {
                    _lateUpdateSystems[i].LateUpdate(this);
                }
            }
        }

        /// <summary>
        /// Исполнение всех активных подсистем фиксированного обновления.
        /// </summary>
        public void OnFixedUpdateSystems()
        {
            if (_isDirtyOrder)
            {
                SortSystems();
            }

            for (var i = 0; i < _fixedUpdateSystems.Count; i++)
            {
                if (!_fixedUpdateSystems[i].IsDisabled)
                {
                    _fixedUpdateSystems[i].FixedUpdate(this);
                }
            }
        }

        /// <summary>
        /// Исполнение всех активных подсистем завершения работы.
        /// </summary>
        public void OnDestroySystems()
        {
            if (_isDirtyOrder)
            {
                SortSystems();
            }

            for (var i = 0; i < _destroySystems.Count; i++)
            {
                if (!_destroySystems[i].IsDisabled)
                {
                    _destroySystems[i].Destroy(this);
                }
            }
        }

        /// <summary>
        /// Исполнение всех активных подсистем финальной очистки.
        /// </summary>
        public void OnPostDestroySystems()
        {
            if (_isDirtyOrder)
            {
                SortSystems();
            }

            for (var i = 0; i < _postDestroySystems.Count; i++)
            {
                if (!_postDestroySystems[i].IsDisabled)
                {
                    _postDestroySystems[i].PostDestroy(this);
                }
            }
        }
        #endregion
    }
    /**@}*/
}