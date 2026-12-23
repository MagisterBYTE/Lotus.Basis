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
        #region Static fields
        private static int _maxCacheCapacity = 1024;
        #endregion

        #region Static properties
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
        #endregion
    }

    /// <summary>
    /// Потокобезопасный ограниченный кэш скомпилированных в делегаты деревьев выражений
    /// со структурным сравнением ключей.
    /// </summary>
    /// <typeparam name="TIn">Тип входного параметра.</typeparam>
    /// <typeparam name="TOut">Тип выходного параметра.</typeparam>
    public static class XCompiledExpressions<TIn, TOut>
    {
        #region Inner types
        private sealed class CacheEntry(Func<TIn, TOut> compiled)
        {
            #region Fields
            public readonly Func<TIn, TOut> Compiled = compiled;
            public long LastAccessTicks = Environment.TickCount64;
            #endregion
        }
        #endregion

        #region Static fields
        private static readonly ConcurrentDictionary<Expression<Func<TIn, TOut>>, CacheEntry> _cache =
            new(ExpressionEqualityComparer.Instance);

        private static int _evictionLock;
        #endregion

        #region Static properties
        /// <summary>
        /// Текущее количество закэшированных делегатов для данной пары типов.
        /// </summary>
        public static int Count => _cache.Count;
        #endregion

        #region Static methods
        /// <summary>
        /// Скомпилировать дерево выражений или получить закэшированный делегат.
        /// </summary>
        /// <param name="expression">Дерево выражений.</param>
        /// <returns>Скомпилированный функтор.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="expression"/> равен <see langword="null"/>.</exception>
        public static Func<TIn, TOut> AsFunc(Expression<Func<TIn, TOut>> expression)
        {
            ArgumentNullException.ThrowIfNull(expression);

            if (_cache.TryGetValue(expression, out var existing))
            {
                existing.LastAccessTicks = Environment.TickCount64;
                return existing.Compiled;
            }

            if (_cache.Count >= XCompiledExpressionsOptions.MaxCacheCapacity)
            {
                EvictOldestEntries();
            }

            var entry = _cache.GetOrAdd(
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
            _cache.Clear();
        }

        private static void EvictOldestEntries()
        {
            if (Interlocked.CompareExchange(ref _evictionLock, 1, 0) != 0)
                return;

            try
            {
                var capacity = XCompiledExpressionsOptions.MaxCacheCapacity;
                if (_cache.Count < capacity)
                    return;

                // Вытесняем 25% самых давно не используемых записей (approximate LRU).
                var targetEvictCount = Math.Max(1, capacity / 4);
                var snapshot = new List<KeyValuePair<Expression<Func<TIn, TOut>>, long>>(_cache.Count);

                foreach (var kvp in _cache)
                {
                    snapshot.Add(new KeyValuePair<Expression<Func<TIn, TOut>>, long>(kvp.Key, kvp.Value.LastAccessTicks));
                }

                snapshot.Sort(static (a, b) => a.Value.CompareTo(b.Value));

                var limit = Math.Min(targetEvictCount, snapshot.Count);
                for (var i = 0; i < limit; i++)
                {
                    _cache.TryRemove(snapshot[i].Key, out _);
                }
            }
            finally
            {
                Volatile.Write(ref _evictionLock, 0);
            }
        }
        #endregion
    }
    /**@}*/
}
