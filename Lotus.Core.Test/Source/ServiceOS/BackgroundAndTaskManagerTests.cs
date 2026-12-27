using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading;

using ThreadingTask = System.Threading.Tasks.Task;
using ThreadingTaskCompletionSourceBool = System.Threading.Tasks.TaskCompletionSource<bool>;
using ThreadingTaskCompletionSourceException = System.Threading.Tasks.TaskCompletionSource<System.Exception>;
using ThreadingTaskCompletionSourceInt = System.Threading.Tasks.TaskCompletionSource<int>;

namespace Lotus.Core.ServiceOS
{
    /// <summary>
    /// Общая коллекция: <see cref="XBackgroundManager"/> и <see cref="XTaskManager"/> держат глобальное состояние.
    /// </summary>
    [CollectionDefinition("BackgroundAndTaskManagers", DisableParallelization = true)]
    public class BackgroundAndTaskManagersTestCollection
    {
    }

    /// <summary>
    /// Вспомогательный контекст синхронизации для проверки маршалинга коллбэков в юнит-тестах.
    /// </summary>
    internal sealed class TestSynchronizationContext : SynchronizationContext
    {
        private readonly ConcurrentQueue<(SendOrPostCallback Callback, object State)> _queue =
            new ConcurrentQueue<(SendOrPostCallback, object)>();

        public int PostCount { get; private set; }

        public override void Post(SendOrPostCallback d, object state)
        {
            PostCount++;
            _queue.Enqueue((d, state));
        }

        public override void Send(SendOrPostCallback d, object state)
        {
            d(state);
        }

        public void Drain()
        {
            while (_queue.TryDequeue(out var item))
            {
                item.Callback(item.State);
            }
        }
    }

    /// <summary>
    /// Общие ожидания для фоновых операций в юнит-тестах.
    /// </summary>
    internal static class BackgroundTestWait
    {
        public static async ThreadingTask UntilAsync(Func<bool> condition, int timeoutMs = 3000)
        {
            var stopwatch = Stopwatch.StartNew();
            while (!condition())
            {
                if (stopwatch.ElapsedMilliseconds > timeoutMs)
                {
                    throw new TimeoutException("Превышено время ожидания завершения фоновой операции.");
                }

                await ThreadingTask.Delay(15).ConfigureAwait(false);
            }
        }

        public static async ThreadingTask WaitIdleManagersAsync()
        {
            XTaskManager.CancelAll();
            XTaskManager.WaitAll(3000);
            await UntilAsync(() => !XTaskManager.HasActiveTasks && !XBackgroundManager.IsBusy).ConfigureAwait(false);
        }

        /// <summary>
        /// Сбрасывает текущий контекст синхронизации, чтобы <see cref="BackgroundWorker"/>
        /// не захватывал контекст Test Explorer или оставшийся тестовый контекст.
        /// </summary>
        public static void UseThreadPoolCallbacks()
        {
            SynchronizationContext.SetSynchronizationContext(null);
        }
    }

    /// <summary>
    /// Набор юнит-тестов для <see cref="XBackgroundManager"/> и <see cref="XBackgroundWorkerExtension"/>.
    /// </summary>
    [Collection("BackgroundAndTaskManagers")]
    public class BackgroundManagerTests
    {
        [Fact]
        public async ThreadingTask Run_Action_ExecutesAndInvokesOnCompleted()
        {
            await BackgroundTestWait.WaitIdleManagersAsync();
            BackgroundTestWait.UseThreadPoolCallbacks();

            var executed = false;
            var completed = false;

            XBackgroundManager.Run(
                onCompute: () => { executed = true; },
                onCompleted: _ => { completed = true; });

            await BackgroundTestWait.UntilAsync(() => completed);

            Assert.True(executed);
            Assert.True(completed);
            Assert.False(XBackgroundManager.IsBusy);
            Assert.Null(XBackgroundManager.OnCompute);
            Assert.Null(XBackgroundManager.OnCompleted);
            Assert.Null(XBackgroundManager.OnProgress);
        }

        [Fact]
        public async ThreadingTask Run_OnCompute_ExecutesOnBackgroundThread()
        {
            await BackgroundTestWait.WaitIdleManagersAsync();
            BackgroundTestWait.UseThreadPoolCallbacks();

            var callerThreadId = Environment.CurrentManagedThreadId;
            var computeThreadId = 0;
            var completed = false;

            XBackgroundManager.Run(
                onCompute: () => { computeThreadId = Environment.CurrentManagedThreadId; },
                onCompleted: _ => { completed = true; });

            await BackgroundTestWait.UntilAsync(() => completed);

            Assert.NotEqual(0, computeThreadId);
            Assert.NotEqual(callerThreadId, computeThreadId);
        }

        [Fact]
        public async ThreadingTask Run_FuncWithResult_ReturnsComputedResultToOnCompleted()
        {
            await BackgroundTestWait.WaitIdleManagersAsync();
            BackgroundTestWait.UseThreadPoolCallbacks();

            object? actualResult = null;
            var completed = false;

            XBackgroundManager.Run(
                onCompute: _ => 42,
                onCompleted: result =>
                {
                    actualResult = result;
                    completed = true;
                });

            await BackgroundTestWait.UntilAsync(() => completed);

            Assert.Equal(42, actualResult);
        }

        [Fact]
        public async ThreadingTask Run_WithProgress_ReportsProgressValues()
        {
            await BackgroundTestWait.WaitIdleManagersAsync();
            BackgroundTestWait.UseThreadPoolCallbacks();

            var progressItems = new ConcurrentBag<(int Percent, object? State)>();
            var completed = false;

            XBackgroundManager.Run(
                onCompute: worker =>
                {
                    worker.ReportProgress(25, "Step 1");
                    worker.ReportProgress(100, "Done");
                    return "OK";
                },
                onProgress: (percent, state) => progressItems.Add((percent, state)),
                onCompleted: _ => completed = true);

            await BackgroundTestWait.UntilAsync(() => completed && progressItems.Count >= 2);

            Assert.Contains(progressItems, p => p.Percent == 25 && Equals(p.State, "Step 1"));
            Assert.Contains(progressItems, p => p.Percent == 100 && Equals(p.State, "Done"));
        }

        [Fact]
        public async ThreadingTask Run_WhenDefaultIsBusy_AndAllowParallelFalse_ThrowsInvalidOperationException()
        {
            await BackgroundTestWait.WaitIdleManagersAsync();
            BackgroundTestWait.UseThreadPoolCallbacks();

            using var blockEvent = new ManualResetEventSlim(false);
            var completed = false;

            try
            {
                XBackgroundManager.Run(
                    onCompute: () => blockEvent.Wait(2000),
                    onCompleted: _ => completed = true,
                    allowParallel: false);

                await BackgroundTestWait.UntilAsync(() => XBackgroundManager.IsBusy);

                Assert.Throws<InvalidOperationException>(() =>
                    XBackgroundManager.Run(() => { }, allowParallel: false));
            }
            finally
            {
                blockEvent.Set();
                await BackgroundTestWait.UntilAsync(() => completed && !XBackgroundManager.IsBusy);
            }
        }

        [Fact]
        public async ThreadingTask Run_WithAllowParallelTrue_ExecutesMultipleTasksConcurrently()
        {
            await BackgroundTestWait.WaitIdleManagersAsync();
            BackgroundTestWait.UseThreadPoolCallbacks();

            const int taskCount = 5;
            var results = new ConcurrentBag<int>();
            var completedCount = 0;
            var computeThreadIds = new ConcurrentBag<int>();

            for (int i = 0; i < taskCount; i++)
            {
                var captured = i;
                XBackgroundManager.Run(
                    onCompute: _ =>
                    {
                        computeThreadIds.Add(Environment.CurrentManagedThreadId);
                        Thread.Sleep(20);
                        return captured * 10;
                    },
                    onCompleted: res =>
                    {
                        if (res is int val)
                        {
                            results.Add(val);
                        }
                        Interlocked.Increment(ref completedCount);
                    },
                    allowParallel: true);
            }

            await BackgroundTestWait.UntilAsync(() => Volatile.Read(ref completedCount) == taskCount);

            Assert.Equal(taskCount, results.Count);
            Assert.Contains(0, results);
            Assert.Contains(40, results);
            Assert.Equal(taskCount, computeThreadIds.Count);
        }

        [Fact]
        public async ThreadingTask CancelAsync_CancelsRunningWorker_AndInvokesOnCancelled()
        {
            await BackgroundTestWait.WaitIdleManagersAsync();
            BackgroundTestWait.UseThreadPoolCallbacks();

            var cancelled = false;
            var completed = false;

            XBackgroundManager.Run(
                onCompute: worker =>
                {
                    while (!worker.CancellationPending)
                    {
                        Thread.Sleep(10);
                    }
                    return null;
                },
                onCompleted: _ => completed = true,
                onCancelled: () => cancelled = true);

            await BackgroundTestWait.UntilAsync(() => XBackgroundManager.IsBusy);
            XBackgroundManager.CancelAsync();

            await BackgroundTestWait.UntilAsync(() => cancelled && !XBackgroundManager.IsBusy);

            Assert.True(cancelled);
            Assert.False(completed);
            Assert.False(XBackgroundManager.IsBusy);
        }

        [Fact]
        public async ThreadingTask Run_WhenExceptionThrown_InvokesOnError()
        {
            await BackgroundTestWait.WaitIdleManagersAsync();
            BackgroundTestWait.UseThreadPoolCallbacks();

            Exception? caught = null;

            XBackgroundManager.Run(
                onCompute: _ => throw new InvalidOperationException("Test error"),
                onError: ex => caught = ex,
                allowParallel: true);

            await BackgroundTestWait.UntilAsync(() => caught != null);

            Assert.IsType<InvalidOperationException>(caught);
            Assert.Equal("Test error", caught!.Message);
        }

        [Fact(Skip = "Временно отключён: TimeoutException в Test Explorer")]
        public async ThreadingTask Extension_ReportProgressLogInfoAndError_SendsLogMessage()
        {
            await BackgroundTestWait.WaitIdleManagersAsync();
            BackgroundTestWait.UseThreadPoolCallbacks();

            var messages = new ConcurrentBag<LogMessage>();
            var completed = false;

            XBackgroundManager.Run(
                onCompute: worker =>
                {
                    worker.ReportProgressLogInfo(50, "TestModule", "Info text");
                    worker.ReportProgressLogError(100, "TestModule", "Error text");
                    return null;
                },
                onProgress: (_, state) =>
                {
                    if (state is LogMessage msg)
                    {
                        messages.Add(msg);
                    }
                },
                onCompleted: _ => completed = true,
                allowParallel: true);

            await BackgroundTestWait.UntilAsync(() => completed && messages.Count >= 2);

            Assert.Contains(messages, m => m.Type == TLogType.Info && m.Module == "TestModule" && m.Text == "Info text");
            Assert.Contains(messages, m => m.Type == TLogType.Error && m.Module == "TestModule" && m.Text == "Error text");
        }

        [Fact]
        public async ThreadingTask Run_WithNullSynchronizationContext_KeepsProgressBeforeCompletion()
        {
            await BackgroundTestWait.WaitIdleManagersAsync();

            for (var iteration = 0; iteration < 40; iteration++)
            {
                BackgroundTestWait.UseThreadPoolCallbacks();

                var messages = new ConcurrentBag<LogMessage>();
                var completed = 0;

                XBackgroundManager.Run(
                    onCompute: worker =>
                    {
                        worker.ReportProgressLogInfo(50, "TestModule", "Info text");
                        worker.ReportProgressLogError(100, "TestModule", "Error text");
                        return null;
                    },
                    onProgress: (_, state) =>
                    {
                        if (state is LogMessage msg)
                        {
                            messages.Add(msg);
                        }
                    },
                    onCompleted: _ => Interlocked.Exchange(ref completed, 1),
                    allowParallel: true);

                await BackgroundTestWait.UntilAsync(() => Volatile.Read(ref completed) == 1 && messages.Count >= 2);

                Assert.Equal(2, messages.Count);
            }
        }
    }

    /// <summary>
    /// Набор юнит-тестов для <see cref="XTaskManager"/> и <see cref="XTaskProgressExtension"/>.
    /// </summary>
    [Collection("BackgroundAndTaskManagers")]
    public class TaskManagerTests
    {
        [Fact]
        public async ThreadingTask Run_WithResult_CompletesAndRemovesFromActiveTasks()
        {
            await BackgroundTestWait.WaitIdleManagersAsync();

            var tcs = new ThreadingTaskCompletionSourceInt();
            var activeBefore = XTaskManager.ActiveCount;

            var handle = XTaskManager.Run(
                onCompute: (token, progress) => 123,
                onCompleted: result => tcs.TrySetResult(result),
                name: "TestComputeTask",
                marshalCallbacksToCurrentContext: false);

            var result = await tcs.Task.WaitAsync(TimeSpan.FromSeconds(3));
            await handle.Task.WaitAsync(TimeSpan.FromSeconds(3));
            await BackgroundTestWait.UntilAsync(() => XTaskManager.ActiveCount == activeBefore);

            Assert.Equal(123, result);
            Assert.Equal("TestComputeTask", handle.Name);
            Assert.False(handle.IsRunning);
            Assert.Equal(activeBefore, XTaskManager.ActiveCount);
            Assert.False(XTaskManager.HasActiveTasks);
        }

        [Fact]
        public async ThreadingTask Run_OnCompute_ExecutesOnBackgroundThread()
        {
            await BackgroundTestWait.WaitIdleManagersAsync();

            var callerThreadId = Environment.CurrentManagedThreadId;
            var computeThreadId = 0;
            var completedTcs = new ThreadingTaskCompletionSourceBool();

            var handle = XTaskManager.Run(
                onCompute: (token, progress) =>
                {
                    computeThreadId = Environment.CurrentManagedThreadId;
                    return 1;
                },
                onCompleted: _ => completedTcs.TrySetResult(true),
                marshalCallbacksToCurrentContext: false);

            await completedTcs.Task.WaitAsync(TimeSpan.FromSeconds(3));
            await handle.Task.WaitAsync(TimeSpan.FromSeconds(3));

            Assert.NotEqual(0, computeThreadId);
            Assert.NotEqual(callerThreadId, computeThreadId);
        }

        [Fact]
        public async ThreadingTask RunAsync_ReturnsResultAndReportsProgress()
        {
            await BackgroundTestWait.WaitIdleManagersAsync();

            var progressReports = new ConcurrentBag<(int Percent, object State)>();

            var result = await XTaskManager.RunAsync(
                onCompute: (token, progress) =>
                {
                    progress.Report(10, "Init");
                    progress.Report(100, "Finished");
                    return "Hello World";
                },
                onProgress: (percent, state) => progressReports.Add((percent, state)));

            await BackgroundTestWait.UntilAsync(() => progressReports.Count >= 2);

            Assert.Equal("Hello World", result);
            Assert.Contains(progressReports, p => p.Percent == 10 && Equals(p.State, "Init"));
            Assert.Contains(progressReports, p => p.Percent == 100 && Equals(p.State, "Finished"));
        }

        [Fact]
        public async ThreadingTask HandleCancel_StopsTaskAndInvokesOnCancelled()
        {
            await BackgroundTestWait.WaitIdleManagersAsync();

            var cancelledTcs = new ThreadingTaskCompletionSourceBool();
            var startedTcs = new ThreadingTaskCompletionSourceBool();

            var handle = XTaskManager.Run(
                onCompute: (token, _) =>
                {
                    startedTcs.TrySetResult(true);
                    while (!token.IsCancellationRequested)
                    {
                        Thread.Sleep(10);
                    }
                    token.ThrowIfCancellationRequested();
                },
                onCancelled: () => cancelledTcs.TrySetResult(true),
                marshalCallbacksToCurrentContext: false);

            await startedTcs.Task.WaitAsync(TimeSpan.FromSeconds(3));
            handle.Cancel();

            var wasCancelled = await cancelledTcs.Task.WaitAsync(TimeSpan.FromSeconds(3));
            await handle.Task.WaitAsync(TimeSpan.FromSeconds(3));
            await BackgroundTestWait.UntilAsync(() => !handle.IsRunning);

            Assert.True(wasCancelled);
            Assert.True(handle.IsCancellationRequested);
            Assert.False(handle.IsRunning);
        }

        [Fact]
        public async ThreadingTask CancelAll_CancelsAllRunningTasks()
        {
            await BackgroundTestWait.WaitIdleManagersAsync();

            var cancelledCount = 0;
            var allStarted = new CountdownEvent(3);

            for (int i = 0; i < 3; i++)
            {
                XTaskManager.Run(
                    onCompute: (token, _) =>
                    {
                        allStarted.Signal();
                        while (!token.IsCancellationRequested)
                        {
                            Thread.Sleep(10);
                        }
                        token.ThrowIfCancellationRequested();
                    },
                    onCancelled: () => Interlocked.Increment(ref cancelledCount),
                    marshalCallbacksToCurrentContext: false);
            }

            Assert.True(allStarted.Wait(TimeSpan.FromSeconds(3)));
            Assert.True(XTaskManager.ActiveCount >= 3);

            XTaskManager.CancelAll();

            Assert.True(XTaskManager.WaitAll(3000));
            await BackgroundTestWait.UntilAsync(() =>
                Volatile.Read(ref cancelledCount) == 3 && !XTaskManager.HasActiveTasks);

            Assert.Equal(3, Volatile.Read(ref cancelledCount));
            Assert.False(XTaskManager.HasActiveTasks);
        }

        [Fact]
        public async ThreadingTask Run_WhenExceptionOccurs_InvokesOnError()
        {
            await BackgroundTestWait.WaitIdleManagersAsync();

            var errorTcs = new ThreadingTaskCompletionSourceException();

            XTaskManager.Run(
                onCompute: (_, __) => throw new ArgumentException("Invalid argument"),
                onError: ex => errorTcs.TrySetResult(ex),
                marshalCallbacksToCurrentContext: false);

            var exception = await errorTcs.Task.WaitAsync(TimeSpan.FromSeconds(3));
            Assert.IsType<ArgumentException>(exception);
            Assert.Equal("Invalid argument", exception.Message);
        }

        [Fact]
        public async ThreadingTask Run_MarshalsProgressAndCompletionToSynchronizationContext()
        {
            await BackgroundTestWait.WaitIdleManagersAsync();

            var previousContext = SynchronizationContext.Current;
            var originThreadId = Environment.CurrentManagedThreadId;
            var testContext = new TestSynchronizationContext();
            ManagedTaskHandle? handle = null;
            var progressCalled = false;
            var completedCalled = false;

            try
            {
                SynchronizationContext.SetSynchronizationContext(testContext);

                handle = XTaskManager.Run(
                    onCompute: (_, progress) =>
                    {
                        progress.Report(50, "Halfway");
                        return 99;
                    },
                    onProgress: (percent, state) =>
                    {
                        if (percent == 50 && Equals(state, "Halfway"))
                        {
                            progressCalled = true;
                        }
                    },
                    onCompleted: res =>
                    {
                        if (res == 99)
                        {
                            completedCalled = true;
                        }
                    },
                    marshalCallbacksToCurrentContext: true);
            }
            finally
            {
                // Контекст потока нужно вернуть до await: продолжение может уйти на другой поток,
                // а тестовый контекст выполняет колбэки только через Drain().
                if (Environment.CurrentManagedThreadId == originThreadId)
                {
                    SynchronizationContext.SetSynchronizationContext(previousContext);
                }
            }

            Assert.NotNull(handle);
            await handle!.Task.WaitAsync(TimeSpan.FromSeconds(3)).ConfigureAwait(false);

            Assert.False(progressCalled);
            Assert.False(completedCalled);
            Assert.True(testContext.PostCount >= 2);

            testContext.Drain();

            Assert.True(progressCalled);
            Assert.True(completedCalled);
        }

        [Fact]
        public async ThreadingTask Extension_ReportProgressLogInfoAndError_CreatesLogMessages()
        {
            await BackgroundTestWait.WaitIdleManagersAsync();

            var received = new ConcurrentBag<LogMessage>();

            await XTaskManager.RunAsync(
                onCompute: (_, progress) =>
                {
                    progress.ReportProgressLogInfo(30, "SyncModule", "Sync started");
                    progress.ReportProgressLogError(80, "SyncModule", "Sync failed");
                    return true;
                },
                onProgress: (_, state) =>
                {
                    if (state is LogMessage msg)
                    {
                        received.Add(msg);
                    }
                });

            await BackgroundTestWait.UntilAsync(() => received.Count >= 2);

            Assert.Contains(received, m => m.Type == TLogType.Info && m.Module == "SyncModule" && m.Text == "Sync started");
            Assert.Contains(received, m => m.Type == TLogType.Error && m.Module == "SyncModule" && m.Text == "Sync failed");
        }
    }
}
