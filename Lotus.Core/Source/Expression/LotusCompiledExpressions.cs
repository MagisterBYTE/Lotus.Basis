using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Lotus.Core
{
    /** \addtogroup CoreExpression
     *@{*/
    /// <summary>
    /// Глобальные настройки кэширования скомпилированных деревьев выражений.
    /// </summary>
    public static class XCompiledExpressionsOptions
    {
        private static int _maxCacheCapacity = 1024;

        /// <summary>
        /// Максимальный размер кэша на каждую пару типов <c>(TIn, TOut)</c>.
        /// По умолчанию: 1024. Минимальное значение: 16.
        /// </summary>
        public static int MaxCacheCapacity
        {
            get => _maxCacheCapacity;
            set => _maxCacheCapacity = Math.Max(16, value);
        }

        /// <summary>
        /// Использовать ли интерпретацию вместо IL-эмиссии при компиляции выражений.
        /// Полезно в средах с ограниченным JIT (например, .NET Wasm / iOS / NativeAOT).
        /// По умолчанию выбирается автоматически на основе <see cref="RuntimeFeature.IsDynamicCodeSupported"/>.
        /// </summary>
        public static bool PreferInterpretation { get; set; } = !RuntimeFeature.IsDynamicCodeSupported;
    }

    /// <summary>
    /// Потокобезопасный ограниченный кэш скомпилированных в делегаты деревьев выражений
    /// со структурным сравнением ключей.
    /// </summary>
    /// <typeparam name="TIn">Тип входного параметра.</typeparam>
    /// <typeparam name="TOut">Тип выходного параметра.</typeparam>
    public static class XCompiledExpressions<TIn, TOut>
    {
        private sealed class CacheEntry(Func<TIn, TOut> compiled)
        {
            public readonly Func<TIn, TOut> Compiled = compiled;
            public long LastAccessTicks = Environment.TickCount64;
        }

        private static readonly ConcurrentDictionary<Expression<Func<TIn, TOut>>, CacheEntry> Cache =
            new(ExpressionEqualityComparer.Instance);

        private static int _evictionLock;

        /// <summary>
        /// Текущее количество закэшированных делегатов для данной пары типов.
        /// </summary>
        public static int Count => Cache.Count;

        /// <summary>
        /// Скомпилировать дерево выражений или получить закэшированный делегат.
        /// </summary>
        /// <param name="expression">Дерево выражений.</param>
        /// <returns>Скомпилированный функтор.</returns>
        public static Func<TIn, TOut> AsFunc(Expression<Func<TIn, TOut>> expression)
        {
            ArgumentNullException.ThrowIfNull(expression);

            if (Cache.TryGetValue(expression, out var existing))
            {
                existing.LastAccessTicks = Environment.TickCount64;
                return existing.Compiled;
            }

            if (Cache.Count >= XCompiledExpressionsOptions.MaxCacheCapacity)
            {
                EvictOldestEntries();
            }

            var entry = Cache.GetOrAdd(
                expression,
                static expr => new CacheEntry(expr.Compile(XCompiledExpressionsOptions.PreferInterpretation)));

            entry.LastAccessTicks = Environment.TickCount64;
            return entry.Compiled;
        }

        /// <summary>
        /// Очистить кэш для данной пары типов.
        /// </summary>
        public static void Clear()
        {
            Cache.Clear();
        }

        private static void EvictOldestEntries()
        {
            if (Interlocked.CompareExchange(ref _evictionLock, 1, 0) != 0)
                return;

            try
            {
                var capacity = XCompiledExpressionsOptions.MaxCacheCapacity;
                if (Cache.Count < capacity)
                    return;

                // Вытесняем 25% самых давно не используемых записей (approximate LRU)
                var targetEvictCount = Math.Max(1, capacity / 4);
                var snapshot = new List<KeyValuePair<Expression<Func<TIn, TOut>>, long>>(Cache.Count);

                foreach (var kvp in Cache)
                {
                    snapshot.Add(new KeyValuePair<Expression<Func<TIn, TOut>>, long>(kvp.Key, kvp.Value.LastAccessTicks));
                }

                snapshot.Sort(static (a, b) => a.Value.CompareTo(b.Value));

                var limit = Math.Min(targetEvictCount, snapshot.Count);
                for (var i = 0; i < limit; i++)
                {
                    Cache.TryRemove(snapshot[i].Key, out _);
                }
            }
            finally
            {
                Volatile.Write(ref _evictionLock, 0);
            }
        }
    }
    /**@}*/
}
