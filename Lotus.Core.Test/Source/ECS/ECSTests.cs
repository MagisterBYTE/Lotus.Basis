#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
#endif

namespace Lotus.Core.ECS
{
    /// <summary>
    /// Статический класс для тестирования методов подсистемы ECS базового ядра.
    /// </summary>
    public static class EcsTests
    {
        /// <summary>
        /// Служебный класс для тестирования.
        /// </summary>
        public struct TWeapon
        {
            public int Fire;
        }

        /// <summary>
        /// Служебный класс для тестирования.
        /// </summary>
        public struct THealth
        {
            public int Live;
        }

        /// <summary>
        /// Служебный класс для тестирования.
        /// </summary>
        public struct TPlayer
        {
            public int Id;
        }

        /// <summary>
        /// Служебный класс для тестирования.
        /// </summary>
        public struct TDeadStatus
        {
            public bool IsDead;
        }

        /// <summary>
        /// Тестирование методов подсистемы ECS.
        /// </summary>
        [Fact]
        public static void TestECS()
        {
            var world = new CEcsWorld();

            var pety = world.NewEntity();
            var sany = world.NewEntity();
            var igor = world.NewEntity();

            world.AddComponent<TWeapon>(pety);
            world.AddComponent<THealth>(pety);
            world.AddComponent<TPlayer>(pety);

            world.AddComponent<TWeapon>(sany);
            world.AddComponent<THealth>(sany);

            world.AddComponent<THealth>(igor);
            world.AddComponent<TPlayer>(igor);

            var filterHealth = world.CreateFilterComponent();
            filterHealth.Include<THealth>().Include<TPlayer>();

            var filterEntities = filterHealth.GetEntitiesSpan();
            Assert.Equal(filterHealth.CountEntities, 2);
            for (var i = 0; i < filterHealth.CountEntities; i++)
            {
                var entity = world.GetEntity(filterEntities[i]);
                ref var health = ref world.GetComponent<THealth>(entity);
                health.Live = 325;

                ref var player = ref world.GetComponent<TPlayer>(entity);
                player.Id = 17;
            }

            filterHealth.Include<TDeadStatus>();
            filterEntities = filterHealth.GetEntitiesSpan();
            Assert.Equal(filterHealth.CountEntities, 0);
            for (var i = 0; i < filterHealth.CountEntities; i++)
            {
                var entity = world.GetEntity(filterEntities[i]);
                ref var health = ref world.GetComponent<THealth>(entity);
                health.Live = 325;

                ref var player = ref world.GetComponent<TPlayer>(entity);
                player.Id = 17;
            }

            Assert.Equal(world.HasComponent<TWeapon>(pety), true);
            Assert.Equal(world.HasComponent<THealth>(pety), true);
            Assert.Equal(world.HasComponent<TPlayer>(pety), true);

            Assert.Equal(world.HasComponent<TWeapon>(sany), true);
            Assert.Equal(world.HasComponent<THealth>(sany), true);

            Assert.Equal(world.HasComponent<THealth>(igor), true);
            Assert.Equal(world.HasComponent<TPlayer>(igor), true);
        }
    }
}
