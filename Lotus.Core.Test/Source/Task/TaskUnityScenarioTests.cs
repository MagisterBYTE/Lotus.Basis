using System;
using System.Collections;
using System.Collections.Generic;
using Lotus.Core;
using Xunit;

using ThreadingTask = System.Threading.Tasks.Task;

namespace Lotus.Core.Task
{
    /// <summary>
    /// Практические сценарии использования подсистемы задач в кадре Unity:
    /// Update-цикл, пауза Time.timeScale, UI-переходы, ожидание загрузки и выгрузка сцены.
    /// </summary>
    public class TaskUnityScenarioTests
    {
        /// <summary>
        /// Имитация MonoBehaviour: задачи крутятся только из Update с фиксированным deltaTime.
        /// </summary>
        private sealed class UnityUpdateLoop
        {
            public float DeltaTime { get; }
            public int FrameCount { get; private set; }
            public bool Paused { get; set; }

            public UnityUpdateLoop(float deltaTime = 0.02f)
            {
                DeltaTime = deltaTime;
            }

            public void Tick(TaskExecutor? tasks = null, TaskGroupExecutor? groups = null)
            {
                if (Paused)
                {
                    return;
                }

                FrameCount++;
                tasks?.OnUpdate(DeltaTime);
                groups?.OnUpdate(DeltaTime);
            }

            public void TickUntil(Func<bool> completed, TaskExecutor? tasks = null, TaskGroupExecutor? groups = null, int safetyFrames = 200)
            {
                var frames = 0;
                while (!completed() && frames++ < safetyFrames)
                {
                    Tick(tasks, groups);
                }
            }
        }

        private sealed class LoadProgressTask : TaskBase
        {
            private readonly int _steps;
            private int _done;

            public LoadProgressTask(int steps)
            {
                _steps = steps;
            }

            protected override void OnExecute()
            {
                _done++;
                _taskPercentCompletion = Math.Min(100.0f, (_done / (float)_steps) * 100.0f);
                if (_done >= _steps)
                {
                    Complete();
                }
            }
        }

        [Fact]
        public void UnityScenario_HudFadeAndUnlock_RunsFromUpdateLoop()
        {
            var loop = new UnityUpdateLoop(0.1f);
            float canvasAlpha = 0.0f;
            var unlocked = false;
            var executor = new TaskExecutor("Hud");

            var fade = new TweenFloatTask(0.0f, 1.0f, 0.3f, a => canvasAlpha = a, TEasingType.QuadOut, () => loop.DeltaTime);
            executor.AddTask(fade, "FadeIn");
            executor.RunTask("FadeIn", 0.0f, () => unlocked = true);

            loop.TickUntil(() => fade.IsTaskCompleted, executor);

            Assert.Equal(1.0f, canvasAlpha, 3);
            Assert.True(unlocked);
            Assert.True(fade.IsTaskCompleted);

            executor.RemoveTask("FadeIn");
            Assert.Equal(0, executor.TaskHolderPools.ActiveCount);
        }

        [Fact]
        public void UnityScenario_PauseMenu_StopsTaskProgressWhileTimeScaleIsZero()
        {
            var loop = new UnityUpdateLoop(0.05f);
            var executor = new TaskExecutor("Combat");
            var charge = new LoadProgressTask(4);
            executor.AddTask(charge, "ChargeShot");
            executor.RunTask("ChargeShot");

            loop.Tick(executor);
            Assert.Equal(1, (int)Math.Round(charge.TaskPercentCompletion / 25.0f));

            // Пауза меню: игровой цикл не вызывает OnUpdate, задача не должна продвигаться.
            loop.Paused = true;
            loop.Tick(executor);
            loop.Tick(executor);
            Assert.False(charge.IsTaskCompleted);
            Assert.Equal(25.0f, charge.TaskPercentCompletion, 1);

            loop.Paused = false;
            loop.TickUntil(() => charge.IsTaskCompleted, executor);
            Assert.True(charge.IsTaskCompleted);
        }

        [Fact]
        public void UnityScenario_AbilityCooldown_UsesDelayTaskLikeWaitForSeconds()
        {
            var loop = new UnityUpdateLoop(0.1f);
            var ready = false;
            var executor = new TaskExecutor("Abilities");
            var cooldown = new DelayTask(0.3f, () => loop.DeltaTime);

            executor.AddTask(cooldown, "FireballCd");
            executor.RunTask("FireballCd", 0.0f, () => ready = true);

            loop.Tick(executor);
            Assert.False(ready);
            loop.Tick(executor);
            Assert.False(ready);
            loop.Tick(executor);

            Assert.True(cooldown.IsTaskCompleted);
            Assert.True(ready);
            Assert.Equal(100.0f, cooldown.TaskPercentCompletion, 1);
        }

        [Fact]
        public void UnityScenario_WaitUntilAddressablesLoaded_CompletesConditionTask()
        {
            var loop = new UnityUpdateLoop(0.016f);
            var loaded = false;
            var executor = new TaskExecutor("Bootstrap");
            var waitLoaded = new ConditionTask(() => loaded, timeout: 1.0f, deltaTimeProvider: () => loop.DeltaTime);

            executor.AddTask(waitLoaded, "WaitContent");
            executor.RunTask("WaitContent");

            loop.Tick(executor);
            loop.Tick(executor);
            Assert.False(waitLoaded.IsTaskCompleted);

            loaded = true;
            loop.Tick(executor);

            Assert.True(waitLoaded.IsTaskCompleted);
            Assert.False(waitLoaded.IsTimedOut);
        }

        [Fact]
        public void UnityScenario_CoroutineCutscene_YieldsFramesTimerAndNestedTask()
        {
            var loop = new UnityUpdateLoop(0.2f);
            var log = new List<string>();

            IEnumerator Cutscene()
            {
                log.Add("CameraBlend");
                yield return null;
                log.Add("Letterbox");
                yield return 0.4f;
                log.Add("NpcLine");
                yield return new ActionTask(() => log.Add("ShowSubtitle"));
                log.Add("CutsceneDone");
            }

            var executor = new TaskExecutor("CutscenePlayer");
            var routine = new CoroutineTaskAdapter(Cutscene, () => loop.DeltaTime);
            executor.AddTask(routine, "IntroCutscene");
            executor.RunTask("IntroCutscene");

            loop.TickUntil(() => routine.IsTaskCompleted, executor);

            Assert.Equal(new[] { "CameraBlend", "Letterbox", "NpcLine", "ShowSubtitle", "CutsceneDone" }, log);
            Assert.True(routine.IsTaskCompleted);
        }

        [Fact]
        public void UnityScenario_SceneLoadingBar_TracksGroupProgressFromTaskInfo()
        {
            var loop = new UnityUpdateLoop(0.016f);
            var groups = new TaskGroupExecutor("Loading");
            var scenes = new LoadProgressTask(2);
            var shaders = new LoadProgressTask(4);

            var group = groups.AddGroupTask("LoadLevel", TTaskExecuteMode.Parallel, TTaskMethod.EachFrame, scenes, shaders);
            groups.RunGroupTask("LoadLevel");

            loop.Tick(groups: groups);
            Assert.True(group.PercentCompletion > 0.0f);
            Assert.True(group.PercentCompletion < 100.0f);

            loop.TickUntil(() => group.IsCompleted, groups: groups);

            Assert.Equal(100.0f, group.PercentCompletion, 1);
            Assert.True(scenes.IsTaskCompleted);
            Assert.True(shaders.IsTaskCompleted);
        }

        [Fact]
        public void UnityScenario_WindowOpenClose_ReusesPooledHoldersWithoutLeakingCallbacks()
        {
            var loop = new UnityUpdateLoop(0.05f);
            var groups = new TaskGroupExecutor("Windows");
            var opened = 0;
            var closed = 0;

            void PlayWindowFlow(string windowName, Action onFinished)
            {
                float alpha = 0.0f;
                var fade = new TweenFloatTask(0.0f, 1.0f, 0.1f, a => alpha = a, TEasingType.Linear, () => loop.DeltaTime);
                groups
                    .AddGroupTask(windowName, fade)
                    .SetAutoRemove(true);
                groups.RunGroupTask(windowName, onFinished);
                loop.TickUntil(() => groups.GetGroupTask(windowName) == null, groups: groups);
                Assert.Equal(1.0f, alpha, 3);
            }

            PlayWindowFlow("Inventory", () => opened++);
            PlayWindowFlow("Inventory", () => opened++);
            PlayWindowFlow("Settings", () => closed++);

            Assert.Equal(2, opened);
            Assert.Equal(1, closed);
            Assert.Equal(0, groups.TaskHolderPools.ActiveCount);
            Assert.Equal(10, groups.TaskHolderPools.AvailableCount);
        }

        [Fact]
        public void UnityScenario_UnloadScene_ClearsExecutorsAndStopsCoroutines()
        {
            var loop = new UnityUpdateLoop(0.016f);
            var tasks = new TaskExecutor("SceneTasks");
            var groups = new TaskGroupExecutor("SceneGroups");
            var stopped = false;

            IEnumerator AmbientNpc()
            {
                try
                {
                    while (true)
                    {
                        yield return null;
                    }
                }
                finally
                {
                    stopped = true;
                }
            }

            var npcRoutine = new CoroutineTaskAdapter(AmbientNpc, () => loop.DeltaTime);
            tasks.AddTask(npcRoutine, "NpcIdle");
            tasks.RunTask("NpcIdle");
            groups.AddGroupTask("Weather", new DelayTask(10.0f, () => loop.DeltaTime));
            groups.RunGroupTask("Weather");

            loop.Tick(tasks, groups);
            Assert.Equal(1, tasks.TaskHolderPools.ActiveCount);
            Assert.Equal(1, groups.TaskHolderPools.ActiveCount);

            // OnDisable/OnDestroy корневого объекта сцены.
            tasks.ClearTasks();
            groups.ClearAll();

            Assert.True(stopped);
            Assert.Empty(tasks.Tasks);
            Assert.Empty(groups.GroupTasks);
            Assert.Equal(0, tasks.TaskHolderPools.ActiveCount);
            Assert.Equal(0, groups.TaskHolderPools.ActiveCount);
        }

        [Fact]
        public async ThreadingTask UnityScenario_AsyncSaveThenContinue_UsesAsyncTaskAdapterOnMainLoop()
        {
            var loop = new UnityUpdateLoop(0.016f);
            var executor = new TaskExecutor("SaveFlow");
            var continued = false;
            var save = new AsyncTaskAdapter(async () =>
            {
                await ThreadingTask.Delay(30);
            });

            executor.AddTask(save, "WriteSlot");
            executor.RunTask("WriteSlot", 0.0f, () => continued = true);

            var started = DateTime.UtcNow;
            while (!save.IsTaskCompleted && (DateTime.UtcNow - started).TotalSeconds < 2.0)
            {
                loop.Tick(executor);
                await ThreadingTask.Delay(5);
            }

            Assert.True(save.IsTaskCompleted);
            Assert.True(continued);
            Assert.Null(save.Exception);

            executor.RemoveTask("WriteSlot");
            Assert.Equal(0, executor.TaskHolderPools.ActiveCount);
        }

        [Fact]
        public void UnityScenario_SequentialTutorial_DelayBetweenStepsMatchesUiPacing()
        {
            var loop = new UnityUpdateLoop(0.1f);
            var order = new List<string>();
            var groups = new TaskGroupExecutor("Tutorial");

            groups
                .AddGroupTask(
                    "Ftue",
                    TTaskExecuteMode.Sequentially,
                    TTaskMethod.EachFrame,
                    new ActionTask(() => order.Add("HighlightMove")),
                    new ActionTask(() => order.Add("HighlightAttack")))
                .SetDelayBetweenTasks(0.2f);

            groups.RunGroupTask("Ftue");

            loop.Tick(groups: groups);
            Assert.Equal(new[] { "HighlightMove" }, order);

            loop.Tick(groups: groups);
            Assert.Equal(new[] { "HighlightMove" }, order);

            loop.TickUntil(() => groups.GetGroupTask("Ftue")!.IsCompleted, groups: groups);
            Assert.Equal(new[] { "HighlightMove", "HighlightAttack" }, order);
        }
    }
}
