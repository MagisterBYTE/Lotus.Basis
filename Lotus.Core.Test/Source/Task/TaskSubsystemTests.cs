using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Lotus.Core;
using Xunit;

namespace Lotus.Core.Task
{
    /// <summary>
    /// Вспомогательная тестовая задача с контролируемым числом шагов и процентом прогресса.
    /// </summary>
    internal sealed class StepCounterTask : TaskBase
    {
        private readonly int _totalSteps;
        public int RunCount { get; private set; }
        public int ExecuteCount { get; private set; }
        public int StopCount { get; private set; }
        public int ResetCount { get; private set; }

        public StepCounterTask(int totalSteps = 1)
        {
            _totalSteps = totalSteps > 0 ? totalSteps : 1;
        }

        protected override void OnRun()
        {
            RunCount++;
            ExecuteCount = 0;
        }

        protected override void OnExecute()
        {
            ExecuteCount++;
            _taskPercentCompletion = Math.Min(100.0f, (ExecuteCount / (float)_totalSteps) * 100.0f);
            if (ExecuteCount >= _totalSteps)
            {
                Complete();
            }
        }

        protected override void OnStop()
        {
            StopCount++;
        }

        protected override void OnReset()
        {
            ResetCount++;
            ExecuteCount = 0;
        }
    }

    /// <summary>
    /// Набор юнит-тестов для <see cref="CTaskHolder"/>, <see cref="TaskExecutor"/>,
    /// <see cref="GroupTask"/>, <see cref="TaskGroupExecutor"/> и типовых задач.
    /// </summary>
    public class TaskSubsystemTests
    {
        [Fact]
        public void TaskExecutor_DoesNotExecuteTask_UntilRunTaskIsCalled()
        {
            var executor = new TaskExecutor("MainExecutor");
            var task = new StepCounterTask(2);
            executor.AddTask(task, "StepTask", TTaskMethod.EachFrame);

            executor.OnUpdate(0.016f);
            executor.OnUpdate(0.016f);

            Assert.Equal("MainExecutor", executor.Name);
            Assert.Equal(0, task.RunCount);
            Assert.Equal(0, task.ExecuteCount);
            Assert.False(task.IsTaskCompleted);
        }

        [Fact]
        public void TaskExecutor_RunPauseAndComplete_InvokesCallbackOnce()
        {
            var executor = new TaskExecutor();
            var task = new StepCounterTask(3);
            var completedCount = 0;

            executor.AddTask(task, "Job1", TTaskMethod.EachFrame);
            executor.RunTask("Job1", delayStart: 0.0f, onCompleted: () => completedCount++);

            executor.OnUpdate(0.016f);
            Assert.Equal(1, task.ExecuteCount);

            executor.PauseTask("Job1", true);
            executor.OnUpdate(0.016f);
            Assert.Equal(1, task.ExecuteCount);

            executor.PauseTask("Job1", false);
            executor.OnUpdate(0.016f);
            executor.OnUpdate(0.016f);

            Assert.True(task.IsTaskCompleted);
            Assert.Equal(3, task.ExecuteCount);
            Assert.Equal(1, completedCount);

            executor.OnUpdate(0.016f);
            Assert.Equal(1, completedCount);
        }

        [Fact]
        public void TaskHolder_DelayStartAndEveryFrame_RespectsTimingAndFrameStep()
        {
            var executor = new TaskExecutor();
            var task = new StepCounterTask(2);
            var started = false;

            var holder = executor.AddTask(task, "DelayedEvery3", TTaskMethod.EveryFrame);
            holder.MethodFrame = 3;
            holder.OnTaskStarted = () => started = true;

            executor.RunTask("DelayedEvery3", delayStart: 0.5f);

            executor.OnUpdate(0.3f);
            Assert.False(started);
            Assert.Equal(0, task.ExecuteCount);

            executor.OnUpdate(0.3f);
            Assert.True(started);
            Assert.Equal(0, task.ExecuteCount);

            executor.OnUpdate(0.016f);
            executor.OnUpdate(0.016f);
            Assert.Equal(0, task.ExecuteCount);

            executor.OnUpdate(0.016f);
            Assert.Equal(1, task.ExecuteCount);

            executor.OnUpdate(0.016f);
            executor.OnUpdate(0.016f);
            executor.OnUpdate(0.016f);
            Assert.True(task.IsTaskCompleted);
        }

        [Fact]
        public void TaskExecutor_RemoveTask_ResetsPooledHolderState()
        {
            var executor = new TaskExecutor();
            var task1 = new StepCounterTask(1);
            var holder1 = executor.AddTask(task1, "FirstTask", TTaskMethod.EveryFrame);
            holder1.MethodFrame = 5;
            holder1.IsPause = true;

            executor.RemoveTask("FirstTask");

            var task2 = new StepCounterTask(1);
            var holder2 = executor.AddTask(task2);

            Assert.Same(holder1, holder2);
            Assert.Equal(string.Empty, holder2.Name);
            Assert.Equal(TTaskMethod.EachFrame, holder2.MethodMode);
            Assert.Equal(10, holder2.MethodFrame);
            Assert.False(holder2.IsPause);
            Assert.False(holder2.IsRunning);
        }

        [Fact]
        public void GroupTask_Parallel_NotifiesEachTaskCompletedExactlyOnce()
        {
            var groupExecutor = new TaskGroupExecutor("GroupExec");
            var fastTask = new StepCounterTask(1);
            var slowTask = new StepCounterTask(3);
            var completedTasks = new List<ILotusTask>();
            var groupCompletedCount = 0;

            var group = groupExecutor.AddGroupTask("ParallelGroup", TTaskExecuteMode.Parallel, TTaskMethod.EachFrame, fastTask, slowTask);
            group.OnEachTaskCompleted = t => completedTasks.Add(t);

            groupExecutor.RunGroupTask("ParallelGroup", () => groupCompletedCount++);

            groupExecutor.OnUpdate(0.016f);
            Assert.Single(completedTasks);
            Assert.Same(fastTask, completedTasks[0]);
            Assert.False(group.IsCompleted);

            groupExecutor.OnUpdate(0.016f);
            Assert.Single(completedTasks);

            groupExecutor.OnUpdate(0.016f);
            Assert.Equal(2, completedTasks.Count);
            Assert.Same(slowTask, completedTasks[1]);
            Assert.True(group.IsCompleted);
            Assert.Equal(1, groupCompletedCount);
            Assert.Equal(100.0f, group.PercentCompletion, 1);
        }

        [Fact]
        public void GroupTask_Sequentially_WithDelayBetweenTasks_ExecutesInOrder()
        {
            var groupExecutor = new TaskGroupExecutor();
            var order = new List<string>();
            var t1 = new ActionTask(() => order.Add("First"));
            var t2 = new ActionTask(() => order.Add("Second"));

            var group = groupExecutor
                .AddGroupTask("SeqGroup", TTaskExecuteMode.Sequentially, TTaskMethod.EachFrame, t1, t2)
                .SetDelayBetweenTasks(0.5f);

            groupExecutor.RunGroupTask("SeqGroup");

            groupExecutor.OnUpdate(0.016f);
            Assert.Equal(new[] { "First" }, order);
            Assert.False(group.IsCompleted);

            groupExecutor.OnUpdate(0.3f);
            Assert.Equal(new[] { "First" }, order);

            groupExecutor.OnUpdate(0.3f);
            groupExecutor.OnUpdate(0.016f);
            Assert.Equal(new[] { "First", "Second" }, order);
            Assert.True(group.IsCompleted);
        }

        [Fact]
        public void GroupTask_RepeatCountAndAutoRemove_WorksCorrectly()
        {
            var groupExecutor = new TaskGroupExecutor();
            var runs = 0;
            var task = new ActionTask(() => runs++);

            groupExecutor
                .AddGroupTask("LoopGroup", task)
                .SetLoop(isLoop: false, repeatCount: 2)
                .SetAutoRemove(true);

            groupExecutor.RunGroupTask("LoopGroup");

            groupExecutor.OnUpdate(0.016f);
            Assert.Equal(1, runs);
            Assert.True(groupExecutor.HasActiveGroups);

            groupExecutor.OnUpdate(0.016f);
            Assert.Equal(2, runs);

            groupExecutor.OnUpdate(0.016f);
            Assert.Equal(3, runs);
            Assert.False(groupExecutor.HasActiveGroups);
            Assert.Empty(groupExecutor.GroupTasks);
        }

        [Fact]
        public void TweenFloatTask_InterpolatesWithXEasingAndCompletes()
        {
            var dt = 0.25f;
            var recorded = new List<float>();
            float uiAlpha = 0.0f;

            // Пример использования в Unity: плавное появление CanvasGroup.alpha с QuadIn
            var fadeTask = new TweenFloatTask(
                startValue: 0.0f,
                endValue: 100.0f,
                duration: 1.0f,
                onValueChanged: val =>
                {
                    uiAlpha = val;
                    recorded.Add(val);
                },
                easingType: TEasingType.QuadIn,
                deltaTimeProvider: () => dt);

            fadeTask.RunTask();
            Assert.Equal(0.0f, uiAlpha, 2);

            // t = 0.25 -> QuadIn(0, 100, 0.25) = 6.25
            fadeTask.ExecuteTask();
            Assert.Equal(6.25f, uiAlpha, 2);
            Assert.Equal(25.0f, fadeTask.TaskPercentCompletion, 1);

            // t = 0.50 -> QuadIn(0, 100, 0.50) = 25.0
            fadeTask.ExecuteTask();
            Assert.Equal(25.0f, uiAlpha, 2);

            // t = 0.75 -> QuadIn(0, 100, 0.75) = 56.25
            fadeTask.ExecuteTask();
            Assert.Equal(56.25f, uiAlpha, 2);

            // t = 1.00 -> завершение на точном EndValue = 100.0
            fadeTask.ExecuteTask();
            Assert.Equal(100.0f, uiAlpha, 2);
            Assert.True(fadeTask.IsTaskCompleted);
            Assert.Equal(100.0f, fadeTask.TaskPercentCompletion, 1);
        }

        [Fact]
        public void TweenFloatTask_SupportsBounceEasingTypes()
        {
            var dt = 0.5f;
            float current = 0.0f;

            var bounceTask = new TweenFloatTask(
                startValue: 0.0f,
                endValue: 10.0f,
                duration: 1.0f,
                onValueChanged: val => current = val,
                easingType: TEasingType.BounceOut,
                deltaTimeProvider: () => dt);

            bounceTask.RunTask();
            bounceTask.ExecuteTask();

            var expectedMid = XEasing.BounceOut(0.0f, 10.0f, 0.5f);
            Assert.Equal(expectedMid, current, 3);
            Assert.False(bounceTask.IsTaskCompleted);

            bounceTask.ExecuteTask();
            Assert.Equal(10.0f, current, 3);
            Assert.True(bounceTask.IsTaskCompleted);
        }

        [Fact]
        public void CoroutineTaskAdapter_ExecutesNestedRoutinesTimersAndSubTasks()
        {
            var dt = 0.2f;
            var log = new List<string>();

            IEnumerator SubRoutine()
            {
                log.Add("Sub:Step1");
                yield return null;
                log.Add("Sub:Step2");
            }

            IEnumerator MainUnityLikeRoutine()
            {
                log.Add("Main:Start");
                yield return null; // аналог ожидания следующего кадра в Unity

                log.Add("Main:BeforeNested");
                yield return SubRoutine(); // аналог yield return StartCoroutine(SubRoutine())

                log.Add("Main:BeforeTimer");
                yield return 0.4f; // ожидание 0.4 сек (аналог yield return new WaitForSeconds(0.4f))

                log.Add("Main:BeforeSubTask");
                yield return new ActionTask(() => log.Add("SubTask:Executed")); // ожидание другой ILotusTask

                log.Add("Main:End");
            }

            var coroutineTask = new CoroutineTaskAdapter(MainUnityLikeRoutine, () => dt);
            var executor = new TaskExecutor("UnityCoroutineSimulator");
            executor.AddTask(coroutineTask, "IntroSequence");
            executor.RunTask("IntroSequence");

            // Кадр 1: доходит до первого yield return null
            executor.OnUpdate(dt);
            Assert.Equal(new[] { "Main:Start" }, log);
            Assert.False(coroutineTask.IsTaskCompleted);

            // Кадр 2: входит в SubRoutine -> Sub:Step1 -> yield return null
            executor.OnUpdate(dt);
            Assert.Equal(new[] { "Main:Start", "Main:BeforeNested", "Sub:Step1" }, log);

            // Кадр 3: завершает SubRoutine -> Main:BeforeTimer -> ставит таймер на 0.4с
            executor.OnUpdate(dt);
            Assert.Equal(new[] { "Main:Start", "Main:BeforeNested", "Sub:Step1", "Sub:Step2", "Main:BeforeTimer" }, log);

            // Кадр 4: прошло 0.2с из 0.4с -> всё ещё ждём
            executor.OnUpdate(dt);
            Assert.Equal(5, log.Count);

            // Кадр 5: прошло 0.4с -> Main:BeforeSubTask -> запускает ActionTask
            executor.OnUpdate(dt);
            Assert.Equal(6, log.Count);
            Assert.Equal("Main:BeforeSubTask", log[5]);

            // Кадр 6: выполняет ActionTask -> Main:End -> корутина завершена
            executor.OnUpdate(dt);
            Assert.Equal(new[]
            {
                "Main:Start",
                "Main:BeforeNested",
                "Sub:Step1",
                "Sub:Step2",
                "Main:BeforeTimer",
                "Main:BeforeSubTask",
                "SubTask:Executed",
                "Main:End"
            }, log);
            Assert.True(coroutineTask.IsTaskCompleted);
        }

        [Fact]
        public void UnityScenario_UiTransitionSequence_CombinesTweenCoroutineAndDelay()
        {
            // Пример комплексного сценария для Unity (например, анимация появления окна + загрузка):
            // 1) Плавное появление панели (TweenFloatTask с QuadOut)
            // 2) Корутина подготовки данных (CoroutineTaskAdapter)
            // 3) Пауза перед разблокировкой кнопки (DelayTask)
            var dt = 0.25f;
            float panelAlpha = 0.0f;
            var timeline = new List<string>();
            var groupExecutor = new TaskGroupExecutor("UiFlow");

            var fadeIn = new TweenFloatTask(0.0f, 1.0f, 0.5f, a => panelAlpha = a, TEasingType.QuadOut, () => dt);
            var prepareRoutine = new CoroutineTaskAdapter(() => PrepareDataRoutine(timeline), () => dt);
            var unlockAction = new ActionTask(() => timeline.Add("ButtonUnlocked"));

            groupExecutor
                .AddGroupTask("ShowWindow", TTaskExecuteMode.Sequentially, TTaskMethod.EachFrame, fadeIn, prepareRoutine, unlockAction)
                .SetDelayBetweenTasks(0.25f)
                .SetAutoRemove(true);

            groupExecutor.RunGroupTask("ShowWindow");

            // Прокручиваем покадровый цикл Update до завершения всей цепочки
            var safetyFrames = 0;
            while (groupExecutor.HasActiveGroups && safetyFrames++ < 50)
            {
                groupExecutor.OnUpdate(dt);
            }

            Assert.Equal(1.0f, panelAlpha, 3);
            Assert.Equal(new[] { "LoadConfig", "BuildWidgets", "ButtonUnlocked" }, timeline);
            Assert.False(groupExecutor.HasActiveGroups);

            static IEnumerator PrepareDataRoutine(List<string> steps)
            {
                steps.Add("LoadConfig");
                yield return null;
                steps.Add("BuildWidgets");
            }
        }
    }
}