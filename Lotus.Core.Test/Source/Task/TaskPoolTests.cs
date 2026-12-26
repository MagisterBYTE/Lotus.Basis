using System;
using Lotus.Core;
using Xunit;

namespace Lotus.Core.Task
{
    /// <summary>
    /// Проверяет, что подсистема задач корректно берёт оболочки <see cref="CTaskHolder"/> из пула
    /// и возвращает их обратно — как в типичном цикле Update игрового объекта Unity.
    /// </summary>
    public class TaskPoolTests
    {
        private sealed class InstantTask : TaskBase
        {
            public int StopCount { get; private set; }

            protected override void OnExecute()
            {
                Complete();
            }

            protected override void OnStop()
            {
                StopCount++;
            }
        }

        private sealed class HoldUntilStoppedTask : TaskBase
        {
            public int StopCount { get; private set; }

            protected override void OnExecute()
            {
            }

            protected override void OnStop()
            {
                StopCount++;
            }
        }

        [Fact]
        public void TaskExecutor_Prewarm_TakesAndReleasesHoldersThroughPool()
        {
            var executor = new TaskExecutor("Gameplay");
            var pool = executor.TaskHolderPools;

            Assert.Equal(10, pool.AvailableCount);
            Assert.Equal(0, pool.ActiveCount);

            var first = executor.AddTask(new InstantTask(), "FadeHud");
            Assert.True(first.IsPoolObject);
            Assert.Equal(9, pool.AvailableCount);
            Assert.Equal(1, pool.ActiveCount);

            executor.RemoveTask("FadeHud");

            Assert.Equal(10, pool.AvailableCount);
            Assert.Equal(0, pool.ActiveCount);
            Assert.Null(first.Task);
            Assert.Equal(string.Empty, first.Name);
            Assert.False(first.IsRunning);
            Assert.Null(first.OnTaskCompleted);
        }

        [Fact]
        public void TaskExecutor_ClearTasks_ReturnsAllHoldersAndStopsRunningUnityLikeWork()
        {
            var executor = new TaskExecutor("LevelRuntime");
            var running = new HoldUntilStoppedTask();
            var holder = executor.AddTask(running, "BossIntro");
            holder.OnTaskCompleted = () => { };
            executor.RunTask("BossIntro");

            executor.OnUpdate(0.016f);
            Assert.True(holder.IsRunning);

            // Аналог выгрузки сцены: все активные задачи снимаются, оболочки возвращаются в пул.
            executor.ClearTasks();

            Assert.Empty(executor.Tasks);
            Assert.Equal(1, running.StopCount);
            Assert.Equal(10, executor.TaskHolderPools.AvailableCount);
            Assert.Equal(0, executor.TaskHolderPools.ActiveCount);
            Assert.Null(holder.Task);
            Assert.Null(holder.OnTaskCompleted);
        }

        [Fact]
        public void TaskExecutor_ReusesHoldersAcrossRepeatedUnitySpawnsWithoutGrowingActiveCount()
        {
            var executor = new TaskExecutor("VfxSpawner");
            CTaskHolder? previous = null;

            // Повторяющийся спавн однотипных эффектов в бою: оболочки должны переиспользоваться.
            for (var wave = 0; wave < 25; wave++)
            {
                var holder = executor.AddTask(new InstantTask(), "HitFlash");
                if (previous != null)
                {
                    Assert.Same(previous, holder);
                }

                executor.RunTask("HitFlash");
                executor.OnUpdate(0.016f);
                Assert.True(holder.IsCompleted);

                executor.RemoveTask("HitFlash");
                previous = holder;

                Assert.Equal(0, executor.TaskHolderPools.ActiveCount);
            }

            Assert.Equal(10, executor.TaskHolderPools.AvailableCount);
        }

        [Fact]
        public void TaskExecutor_ExpandsPoolWhenConcurrentTasksExceedPrewarm()
        {
            var executor = new TaskExecutor("ProjectileStorm");

            for (var i = 0; i < 12; i++)
            {
                executor.AddTask(new HoldUntilStoppedTask(), "Bullet" + i);
            }

            Assert.Equal(12, executor.Tasks.Count);
            Assert.Equal(12, executor.TaskHolderPools.ActiveCount);
            Assert.True(executor.TaskHolderPools.Capacity >= 12);

            executor.ClearTasks();

            Assert.Equal(0, executor.TaskHolderPools.ActiveCount);
            Assert.Equal(executor.TaskHolderPools.Capacity, executor.TaskHolderPools.AvailableCount);
        }

        [Fact]
        public void TaskExecutor_RemoveTask_DoesNotLeakCallbackIntoNextPooledHolder()
        {
            var executor = new TaskExecutor();
            var leaked = 0;

            var first = executor.AddTask(new InstantTask(), "WindowOpen");
            first.OnTaskCompleted = () => leaked++;
            executor.RunTask("WindowOpen");
            executor.OnUpdate(0.016f);
            Assert.Equal(1, leaked);

            executor.RemoveTask("WindowOpen");

            var second = executor.AddTask(new InstantTask(), "WindowClose");
            Assert.Same(first, second);
            Assert.Null(second.OnTaskCompleted);

            second.OnTaskCompleted = () => leaked += 10;
            executor.RunTask("WindowClose");
            executor.OnUpdate(0.016f);

            Assert.Equal(11, leaked);
        }

        [Fact]
        public void GroupTask_TakesHoldersFromExecutorPoolAndReturnsThemOnClear()
        {
            var executor = new TaskGroupExecutor("Cutscene");
            var group = executor.AddGroupTask(
                "Intro",
                TTaskExecuteMode.Sequentially,
                TTaskMethod.EachFrame,
                new InstantTask(),
                new InstantTask(),
                new InstantTask());

            Assert.Equal(3, group.Tasks.Count);
            Assert.Equal(7, executor.TaskHolderPools.AvailableCount);
            Assert.Equal(3, executor.TaskHolderPools.ActiveCount);
            Assert.All(group.Tasks, holder => Assert.True(holder.IsPoolObject));

            executor.ClearGroupTask("Intro");

            Assert.Empty(group.Tasks);
            Assert.Equal(10, executor.TaskHolderPools.AvailableCount);
            Assert.Equal(0, executor.TaskHolderPools.ActiveCount);
        }

        [Fact]
        public void GroupTask_AutoRemoveOnComplete_ReturnsHoldersToPool()
        {
            var executor = new TaskGroupExecutor("Ui");
            executor
                .AddGroupTask("Toast", new InstantTask(), new InstantTask())
                .SetAutoRemove(true);

            executor.RunGroupTask("Toast");
            executor.OnUpdate(0.016f);

            Assert.False(executor.HasActiveGroups);
            Assert.Empty(executor.GroupTasks);
            Assert.Equal(10, executor.TaskHolderPools.AvailableCount);
            Assert.Equal(0, executor.TaskHolderPools.ActiveCount);
        }

        [Fact]
        public void GroupTask_ClearAll_ReturnsHoldersFromEveryActiveGroup()
        {
            var executor = new TaskGroupExecutor("Scene");
            executor.AddGroupTask("Hud", new HoldUntilStoppedTask(), new HoldUntilStoppedTask());
            executor.AddGroupTask("Ambient", new HoldUntilStoppedTask());
            executor.RunGroupTask("Hud");
            executor.RunGroupTask("Ambient");

            Assert.Equal(3, executor.TaskHolderPools.ActiveCount);

            executor.ClearAll();

            Assert.Empty(executor.GroupTasks);
            Assert.Equal(10, executor.TaskHolderPools.AvailableCount);
            Assert.Equal(0, executor.TaskHolderPools.ActiveCount);
        }

        [Fact]
        public void GroupTask_ConstructedWithoutExecutor_RebindsHoldersWhenRegistered()
        {
            var executor = new TaskGroupExecutor("Runtime");
            var orphan = new GroupTask("ManualPopup");
            var popupTask = new InstantTask();
            orphan.Add(popupTask);

            Assert.False(orphan.Tasks[0].IsPoolObject);
            Assert.Equal(10, executor.TaskHolderPools.AvailableCount);

            // Типичный Unity-путь: группа собрана в коде окна, затем зарегистрирована в исполнителе сцены.
            executor.AddGroupTask(orphan);

            Assert.Same(executor, orphan.Executor);
            Assert.True(orphan.Tasks[0].IsPoolObject);
            Assert.Same(popupTask, orphan.Tasks[0].Task);
            Assert.Equal(9, executor.TaskHolderPools.AvailableCount);
            Assert.Equal(1, executor.TaskHolderPools.ActiveCount);

            executor.RemoveGroupTask(orphan);

            Assert.Empty(orphan.Tasks);
            Assert.Equal(10, executor.TaskHolderPools.AvailableCount);
            Assert.Equal(0, executor.TaskHolderPools.ActiveCount);
        }

        [Fact]
        public void GroupTask_ReboundToAnotherExecutor_ReturnsHoldersToOriginalPool()
        {
            var first = new TaskGroupExecutor("SceneA");
            var second = new TaskGroupExecutor("SceneB");
            var group = new GroupTask("SharedFlow", first);
            var task = new InstantTask();
            group.Add(task);

            Assert.Equal(1, first.TaskHolderPools.ActiveCount);
            Assert.Equal(0, second.TaskHolderPools.ActiveCount);

            second.AddGroupTask(group);

            Assert.Same(second, group.Executor);
            Assert.Same(task, group.Tasks[0].Task);
            Assert.Equal(0, first.TaskHolderPools.ActiveCount);
            Assert.Equal(10, first.TaskHolderPools.AvailableCount);
            Assert.Equal(1, second.TaskHolderPools.ActiveCount);

            group.Clear();

            Assert.Equal(0, second.TaskHolderPools.ActiveCount);
            Assert.Equal(10, second.TaskHolderPools.AvailableCount);
        }

        [Fact]
        public void GroupTask_RemoveCurrentSequentialTask_ReturnsHolderAndContinuesWithoutCorruptingPool()
        {
            var executor = new TaskGroupExecutor("Tutorial");
            var first = new HoldUntilStoppedTask();
            var second = new InstantTask();
            var group = executor.AddGroupTask("Steps", TTaskExecuteMode.Sequentially, TTaskMethod.EachFrame, first, second);
            var firstHolder = group.Tasks[0];

            executor.RunGroupTask("Steps");
            executor.OnUpdate(0.016f);
            Assert.Same(firstHolder, group.CurrentTask);

            group.Remove(first);

            Assert.Equal(1, first.StopCount);
            Assert.Single(group.Tasks);
            Assert.Equal(1, executor.TaskHolderPools.ActiveCount);
            Assert.Same(second, group.Tasks[0].Task);

            executor.OnUpdate(0.016f);
            Assert.True(group.IsCompleted);
            Assert.True(second.IsTaskCompleted);

            executor.RemoveGroupTask("Steps");
            Assert.Equal(0, executor.TaskHolderPools.ActiveCount);
        }

        [Fact]
        public void GroupTask_RepeatedAddRemove_ReusesPooledHolders()
        {
            var executor = new TaskGroupExecutor("Loot");
            CTaskHolder? reused = null;

            for (var i = 0; i < 15; i++)
            {
                var group = executor.AddGroupTask("Drop" + i, new InstantTask());
                var holder = group.Tasks[0];
                if (reused != null)
                {
                    Assert.Same(reused, holder);
                }

                executor.RunGroupTask("Drop" + i);
                executor.OnUpdate(0.016f);
                executor.RemoveGroupTask("Drop" + i);
                reused = holder;
            }

            Assert.Equal(10, executor.TaskHolderPools.AvailableCount);
            Assert.Equal(0, executor.TaskHolderPools.ActiveCount);
        }
    }
}
