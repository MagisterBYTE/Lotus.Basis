using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Lotus.Core;
using Xunit;

namespace Lotus.Core.ECS
{
    /// <summary>
    /// Набор модульных тестов и комплексный пример использования подсистемы CoreECS (.NET 10).
    /// </summary>
    public class EcsExtendedTests
    {
        #region Test Components
        [StructLayout(LayoutKind.Sequential)]
        private struct PositionComponent
        {
            public float X;
            public float Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct VelocityComponent
        {
            public float Vx;
            public float Vy;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct TargetLinkComponent
        {
            public TEcsEntity Target;
        }

        private struct NameComponent
        {
            public string Name;
        }
        #endregion

        #region Test Systems
        private sealed class MovementSystem : ILotusEcsInitSystem, ILotusEcsUpdateSystem
        {
            private CEcsFilterComponent _filter = null!;
            private CEcsComponentData<PositionComponent> _positions = null!;
            private CEcsComponentData<VelocityComponent> _velocities = null!;

            public bool IsDisabled { get; set; }
            public int OrderExecution { get; set; }
            public float DeltaTime { get; set; } = 1.0f;

            public void Init(CEcsSystems systems)
            {
                var world = systems.World;
                _filter = world.CreateFilterComponent()
                    .Include<PositionComponent>()
                    .Include<VelocityComponent>()
                    .Exclude<EcsDisabledTag>();

                _positions = world.GetOrCreateComponentData<PositionComponent>();
                _velocities = world.GetOrCreateComponentData<VelocityComponent>();
            }

            public void Update(CEcsSystems systems)
            {
                var entities = _filter.GetEntitiesSpan();
                for (var i = 0; i < entities.Length; i++)
                {
                    var entityIndex = entities[i];
                    ref var pos = ref _positions.GetValue(entityIndex);
                    ref readonly var vel = ref _velocities.GetValue(entityIndex);

                    pos.X += vel.Vx * DeltaTime;
                    pos.Y += vel.Vy * DeltaTime;
                }
            }
        }

        private sealed class OrderTrackerSystem : ILotusEcsUpdateSystem
        {
            private readonly string _name;
            private readonly List<string> _log;

            public bool IsDisabled { get; set; }
            public int OrderExecution { get; set; }

            public OrderTrackerSystem(string name, int order, List<string> log)
            {
                _name = name;
                OrderExecution = order;
                _log = log;
            }

            public void Update(CEcsSystems systems)
            {
                _log.Add(_name);
            }
        }
        #endregion

        #region Entity & Generation Tests
        [Fact]
        public void Entity_LifecycleAndGenerations_ShouldPreventDanglingReferences()
        {
            var world = new CEcsWorld();

            var entity1 = world.NewEntity();
            Assert.False(entity1.IsNull);
            Assert.Equal(1, entity1.Index);
            Assert.Equal(1, entity1.Generation);
            Assert.True(world.IsAlive(entity1));
            Assert.Equal(1, world.CountEntity);

            world.AddComponent(entity1, new PositionComponent { X = 10, Y = 20 });
            Assert.Equal(1, world.GetComponentCount(entity1));

            // Удаляем сущность: её компоненты должны очиститься, а поколение слота увеличиться
            Assert.True(world.RemoveEntity(entity1));
            Assert.False(world.IsAlive(entity1));
            Assert.False(world.RemoveEntity(entity1));
            Assert.Equal(0, world.CountEntity);

            // Создаём новую сущность — она должна переиспользовать слот 1 с поколением 2
            var entity2 = world.NewEntity();
            Assert.Equal(1, entity2.Index);
            Assert.Equal(2, entity2.Generation);
            Assert.NotEqual(entity1, entity2);
            Assert.True(world.IsAlive(entity2));
            Assert.False(world.IsAlive(entity1));

            // Новая сущность не должна унаследовать старые компоненты предыдущей сущности
            Assert.False(world.HasComponent<PositionComponent>(entity2));
            Assert.Equal(0, world.GetComponentCount(entity2));

            // Обращение по устаревшей ссылке entity1 должно выбрасывать исключение
            Assert.Throws<InvalidOperationException>(() => world.GetComponent<PositionComponent>(entity1));
        }

        [Fact]
        public void Entity_SystemComponents_ShouldWorkAsExpected()
        {
            var world = new CEcsWorld();
            var entity = world.NewEntity();

            world.AddComponent<EcsDisabledTag>(entity);
            world.AddComponent<EcsMarkedTag>(entity);
            world.AddComponent<EcsLayerComponent>(entity, 5);
            world.AddComponent<EcsTagComponent>(entity, 12);
            world.AddComponent<EcsGroupComponent>(entity, 3);

            Assert.True(world.HasComponent<EcsDisabledTag>(entity));
            Assert.True(world.HasComponent<EcsMarkedTag>(entity));
            Assert.Equal(5, (byte)world.GetComponent<EcsLayerComponent>(entity));
            Assert.Equal(12, (byte)world.GetComponent<EcsTagComponent>(entity));
            Assert.Equal(3, (byte)world.GetComponent<EcsGroupComponent>(entity));
        }
        #endregion

        #region Filter Tests
        [Fact]
        public void Filter_SingleAndMultipleComponents_ShouldUpdateDynamically()
        {
            var world = new CEcsWorld();

            // Фильтр с одним компонентом
            var singleFilter = world.CreateFilterComponent().Include<PositionComponent>();

            // Составной фильтр с исключением системного тега EcsDisabledTag
            var activeMovableFilter = world.CreateFilterComponent()
                .Include<PositionComponent>()
                .Include<VelocityComponent>()
                .Exclude<EcsDisabledTag>();

            var e1 = world.NewEntity();
            var e2 = world.NewEntity();

            world.AddComponent<PositionComponent>(e1);
            Assert.Equal(1, singleFilter.CountEntities);
            Assert.Equal(0, activeMovableFilter.CountEntities);

            world.AddComponent<VelocityComponent>(e1);
            Assert.Equal(1, activeMovableFilter.CountEntities);
            Assert.True(activeMovableFilter.HasEntity(e1.Index));

            // Добавляем EcsDisabledTag -> сущность должна исчезнуть из activeMovableFilter, но остаться в singleFilter
            world.AddComponent<EcsDisabledTag>(e1);
            Assert.Equal(1, singleFilter.CountEntities);
            Assert.Equal(0, activeMovableFilter.CountEntities);

            // Убираем EcsDisabledTag -> сущность возвращается в activeMovableFilter
            world.RemoveComponent<EcsDisabledTag>(e1);
            Assert.Equal(1, activeMovableFilter.CountEntities);

            // Удаляем VelocityComponent -> сущность покидает activeMovableFilter
            world.RemoveComponent<VelocityComponent>(e1);
            Assert.Equal(0, activeMovableFilter.CountEntities);

            // Проверяем фильтр, созданный ПОСЛЕ добавления компонентов
            world.AddComponent<PositionComponent>(e2);
            var lateFilter = world.CreateFilterComponent().Include<PositionComponent>();
            Assert.Equal(2, lateFilter.CountEntities);
        }
        #endregion

        #region Systems & Execution Order Tests
        [Fact]
        public void Systems_ExecutionOrderAndDestroyEntitySystem_ShouldWorkCorrectly()
        {
            var world = new CEcsWorld();
            var executionLog = new List<string>();

            var systems = new CEcsSystems(world)
                .Add(new OrderTrackerSystem("Second", 10, executionLog))
                .Add(new OrderTrackerSystem("First", -5, executionLog))
                .Add(new OrderTrackerSystem("Third_A", 20, executionLog))
                .Add(new OrderTrackerSystem("Third_B", 20, executionLog))
                .AddDestroyEntitySystem();

            systems.OnInitSystems();

            var survivor = world.NewEntity();
            var doomed = world.NewEntity();
            world.AddComponent<EcsDestroyTag>(doomed);

            systems.OnUpdateSystems();
            systems.OnLateUpdateSystems();

            // Проверяем стабильную сортировку по OrderExecution
            Assert.Equal(new[] { "First", "Second", "Third_A", "Third_B" }, executionLog);

            // Проверяем работу CEcsDestroyEntitySystem в LateUpdate
            Assert.True(world.IsAlive(survivor));
            Assert.False(world.IsAlive(doomed));
        }
        #endregion

        #region Binary Snapshot Serialization Tests
        [Fact]
        public void Snapshot_SaveAndLoad_ShouldRestoreFullWorldStateAndEntityReferences()
        {
            // 1. Настраиваем исходный мир и регистрируем компоненты
            var sourceWorld = new CEcsWorld();
            RegisterTestComponents(sourceWorld);

            // Создаём и удаляем временную сущность, чтобы сдвинуть счётчики и поколения
            var temp = sourceWorld.NewEntity();
            sourceWorld.RemoveEntity(temp);

            var hero = sourceWorld.NewEntity(); // Index = 1, Generation = 2
            sourceWorld.AddComponent(hero, new PositionComponent { X = 100f, Y = 250f });
            sourceWorld.AddComponent(hero, new VelocityComponent { Vx = 5f, Vy = -2f });
            sourceWorld.AddComponent<EcsLayerComponent>(hero, 7);
            sourceWorld.AddComponent(hero, new NameComponent { Name = "Knight" });

            var enemy = sourceWorld.NewEntity(); // Index = 2, Generation = 1
            sourceWorld.AddComponent(enemy, new PositionComponent { X = 300f, Y = 400f });
            sourceWorld.AddComponent(enemy, new TargetLinkComponent { Target = hero });
            sourceWorld.AddComponent<EcsDisabledTag>(enemy);

            // 2. Сохраняем полный снимок мира в массив байтов
            byte[] snapshotBytes = sourceWorld.SaveSnapshotToBytes();
            Assert.NotEmpty(snapshotBytes);

            // 3. Создаём новый мир, заранее настраиваем фильтр и загружаем снимок
            var targetWorld = new CEcsWorld();
            RegisterTestComponents(targetWorld);

            var activeFilter = targetWorld.CreateFilterComponent()
                .Include<PositionComponent>()
                .Exclude<EcsDisabledTag>();

            targetWorld.LoadSnapshotFromBytes(snapshotBytes);

            // 4. Проверяем полное восстановление сущностей, поколений, ссылок и фильтров
            Assert.Equal(2, targetWorld.CountEntity);
            Assert.True(targetWorld.IsAlive(hero));
            Assert.True(targetWorld.IsAlive(enemy));
            Assert.False(targetWorld.IsAlive(temp));

            ref readonly var loadedHeroPos = ref targetWorld.GetComponent<PositionComponent>(hero);
            Assert.Equal(100f, loadedHeroPos.X);
            Assert.Equal(250f, loadedHeroPos.Y);
            Assert.Equal(7, (byte)targetWorld.GetComponent<EcsLayerComponent>(hero));
            Assert.Equal("Knight", targetWorld.GetComponent<NameComponent>(hero).Name);

            // Ссылка TEcsEntity внутри TargetLinkComponent осталась валидной без ремаппинга
            var loadedTarget = targetWorld.GetComponent<TargetLinkComponent>(enemy).Target;
            Assert.Equal(hero, loadedTarget);
            Assert.True(targetWorld.IsAlive(loadedTarget));

            // Фильтр пересобрался автоматически: hero активен, enemy исключён по EcsDisabledTag
            Assert.Equal(1, activeFilter.CountEntities);
            Assert.True(activeFilter.HasEntity(hero.Index));
            Assert.False(activeFilter.HasEntity(enemy.Index));
        }

        private static void RegisterTestComponents(CEcsWorld world)
        {
            world.RegisterComponent<PositionComponent>("Game.Position");
            world.RegisterComponent<VelocityComponent>("Game.Velocity");
            world.RegisterComponent<TargetLinkComponent>("Game.TargetLink");

            // Компонент со ссылочным полем string требует пользовательского сериализатора
            world.RegisterComponent<NameComponent>(
                "Game.Name",
                writer: static (BinaryWriter w, in NameComponent c) => w.Write(c.Name ?? string.Empty),
                reader: static (BinaryReader r) => new NameComponent { Name = r.ReadString() });
        }
        #endregion

        #region End-to-End Usage Example
        [Fact]
        public void EndToEnd_CompleteWorkflowExample()
        {
            // 1. Создание мира и регистрация компонентов для сохранения
            var world = new CEcsWorld();
            world.RegisterComponent<PositionComponent>("Pos");
            world.RegisterComponent<VelocityComponent>("Vel");

            // 2. Настройка систем и запуск инициализации
            var movementSystem = new MovementSystem { DeltaTime = 0.5f };
            var systems = new CEcsSystems(world)
                .Add(movementSystem)
                .AddDestroyEntitySystem();

            systems.OnInitSystems();

            // 3. Создание игровых сущностей
            var player = world.NewEntity();
            world.AddComponent(player, new PositionComponent { X = 0f, Y = 0f });
            world.AddComponent(player, new VelocityComponent { Vx = 10f, Vy = 20f });

            var pausedNpc = world.NewEntity();
            world.AddComponent(pausedNpc, new PositionComponent { X = 50f, Y = 50f });
            world.AddComponent(pausedNpc, new VelocityComponent { Vx = 10f, Vy = 10f });
            world.AddComponent<EcsDisabledTag>(pausedNpc); // Отключён от обработки системами

            var projectile = world.NewEntity();
            world.AddComponent<EcsDestroyTag>(projectile); // Будет удалён в LateUpdate

            // 4. Игровой кадр (Update + LateUpdate)
            systems.OnUpdateSystems();
            systems.OnLateUpdateSystems();

            // Игрок сдвинулся, отключённый NPC остался на месте, снаряд удалён
            Assert.Equal(5f, world.GetComponent<PositionComponent>(player).X);
            Assert.Equal(10f, world.GetComponent<PositionComponent>(player).Y);
            Assert.Equal(50f, world.GetComponent<PositionComponent>(pausedNpc).X);
            Assert.False(world.IsAlive(projectile));

            // 5. Сохранение мира в поток и восстановление в другой мир
            using var memoryStream = new MemoryStream();
            using (var writer = new BinaryWriter(memoryStream, System.Text.Encoding.UTF8, leaveOpen: true))
            {
                world.SaveSnapshot(writer);
            }

            memoryStream.Position = 0;

            var restoredWorld = new CEcsWorld();
            restoredWorld.RegisterComponent<PositionComponent>("Pos");
            restoredWorld.RegisterComponent<VelocityComponent>("Vel");

            using (var reader = new BinaryReader(memoryStream, System.Text.Encoding.UTF8, leaveOpen: true))
            {
                restoredWorld.LoadSnapshot(reader);
            }

            Assert.Equal(5f, restoredWorld.GetComponent<PositionComponent>(player).X);
            Assert.True(restoredWorld.HasComponent<EcsDisabledTag>(pausedNpc));
            Assert.False(restoredWorld.IsAlive(projectile));
        }
        #endregion
    }
}
