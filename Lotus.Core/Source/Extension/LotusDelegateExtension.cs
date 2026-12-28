using System;

namespace Lotus.Core
{
    /** \addtogroup CoreExtension
    *@{*/
    /// <summary>
    /// Статический класс, реализующий методы расширений с делегатами.
    /// Оптимизирован под .NET 10.
    /// </summary>
    public static class XDelegateExtension
    {
        #region Inspection
        /// <summary>
        /// Проверка на наличие указанного обработчика в списке вызовов делегата.
        /// </summary>
        /// <typeparam name="TDelegate">Тип делегата.</typeparam>
        /// <param name="source">Исходный делегат (может быть <see langword="null"/>).</param>
        /// <param name="handler">Проверяемый обработчик.</param>
        /// <returns><see langword="true"/>, если обработчик присутствует в списке вызовов; иначе <see langword="false"/>.</returns>
        public static bool HasHandler<TDelegate>(this TDelegate? source, TDelegate? handler)
            where TDelegate : Delegate
        {
            if (source is null || handler is null)
            {
                return false;
            }

#if UNITY_2017_1_OR_NEWER
            var invocationList = source.GetInvocationList();
            for (var i = 0; i < invocationList.Length; i++)
            {
                if (invocationList[i].Equals(handler))
                {
                    return true;
                }
            }
#else
            foreach (var item in Delegate.EnumerateInvocationList(source))
            {
                if (item.Equals(handler))
                {
                    return true;
                }
            }
#endif

            return false;
        }

        /// <summary>
        /// Получение количества подписчиков в списке вызовов делегата.
        /// </summary>
        /// <typeparam name="TDelegate">Тип делегата.</typeparam>
        /// <param name="source">Исходный делегат (может быть <see langword="null"/>).</param>
        /// <returns>Количество подписчиков (0, если делегат равен <see langword="null"/>).</returns>
        public static int GetHandlerCount<TDelegate>(this TDelegate? source)
            where TDelegate : Delegate
        {
            if (source is null)
            {
                return 0;
            }

#if UNITY_2017_1_OR_NEWER
            return source.GetInvocationList().Length;
#else
            var count = 0;
            foreach (var _ in Delegate.EnumerateInvocationList(source))
            {
                count++;
            }

            return count;
#endif
        }
        #endregion

        #region Composition
        /// <summary>
        /// Добавление обработчика к делегату только в том случае, если он ещё не подписан.
        /// </summary>
        /// <typeparam name="TDelegate">Тип делегата.</typeparam>
        /// <param name="source">Исходный делегат (может быть <see langword="null"/>).</param>
        /// <param name="handler">Добавляемый обработчик.</param>
        /// <returns>Объединённый делегат.</returns>
        public static TDelegate? AddUnique<TDelegate>(this TDelegate? source, TDelegate? handler)
            where TDelegate : Delegate
        {
            if (handler is null)
            {
                return source;
            }

            if (source is null)
            {
                return handler;
            }

            return source.HasHandler(handler)
                ? source
                : (TDelegate)Delegate.Combine(source, handler);
        }

        /// <summary>
        /// Удаление всех вхождений указанного обработчика из делегата.
        /// </summary>
        /// <typeparam name="TDelegate">Тип делегата.</typeparam>
        /// <param name="source">Исходный делегат (может быть <see langword="null"/>).</param>
        /// <param name="handler">Удаляемый обработчик.</param>
        /// <returns>Делегат без указанного обработчика или <see langword="null"/>, если подписчиков не осталось.</returns>
        public static TDelegate? RemoveAll<TDelegate>(this TDelegate? source, TDelegate? handler)
            where TDelegate : Delegate
        {
            if (source is null || handler is null)
            {
                return source;
            }

            return (TDelegate?)Delegate.RemoveAll(source, handler);
        }
        #endregion

        #region Safe Invocation
        /// <summary>
        /// Безопасный вызов всех подписчиков <see cref="Action"/> с изоляцией исключений каждого обработчика.
        /// </summary>
        /// <param name="source">Делегат (может быть <see langword="null"/>).</param>
        /// <param name="onException">Необязательный обработчик исключений, возникших при вызове подписчиков.</param>
        public static void SafeInvoke(this Action? source, Action<Exception>? onException = null)
        {
            if (source is null)
            {
                return;
            }

#if UNITY_2017_1_OR_NEWER
            var invocationList = source.GetInvocationList();
            for (var i = 0; i < invocationList.Length; i++)
            {
                try
                {
                    ((Action)invocationList[i]).Invoke();
                }
                catch (Exception ex)
                {
                    onException?.Invoke(ex);
                }
            }
#else
            foreach (var handler in Delegate.EnumerateInvocationList(source))
            {
                try
                {
                    handler.Invoke();
                }
                catch (Exception ex)
                {
                    onException?.Invoke(ex);
                }
            }
#endif
        }

        /// <summary>
        /// Безопасный вызов всех подписчиков <see cref="Action{T}"/> с изоляцией исключений каждого обработчика.
        /// </summary>
        /// <typeparam name="T">Тип аргумента.</typeparam>
        /// <param name="source">Делегат (может быть <see langword="null"/>).</param>
        /// <param name="arg">Аргумент для передачи подписчикам.</param>
        /// <param name="onException">Необязательный обработчик исключений, возникших при вызове подписчиков.</param>
        public static void SafeInvoke<T>(this Action<T>? source, T arg, Action<Exception>? onException = null)
        {
            if (source is null)
            {
                return;
            }

#if UNITY_2017_1_OR_NEWER
            var invocationList = source.GetInvocationList();
            for (var i = 0; i < invocationList.Length; i++)
            {
                try
                {
                    ((Action<T>)invocationList[i]).Invoke(arg);
                }
                catch (Exception ex)
                {
                    onException?.Invoke(ex);
                }
            }
#else
            foreach (var handler in Delegate.EnumerateInvocationList(source))
            {
                try
                {
                    handler.Invoke(arg);
                }
                catch (Exception ex)
                {
                    onException?.Invoke(ex);
                }
            }
#endif
        }

        /// <summary>
        /// Безопасный вызов всех подписчиков <see cref="Action{T1, T2}"/> с изоляцией исключений каждого обработчика.
        /// </summary>
        /// <typeparam name="T1">Тип первого аргумента.</typeparam>
        /// <typeparam name="T2">Тип второго аргумента.</typeparam>
        /// <param name="source">Делегат (может быть <see langword="null"/>).</param>
        /// <param name="arg1">Первый аргумент.</param>
        /// <param name="arg2">Второй аргумент.</param>
        /// <param name="onException">Необязательный обработчик исключений, возникших при вызове подписчиков.</param>
        public static void SafeInvoke<T1, T2>(this Action<T1, T2>? source, T1 arg1, T2 arg2, Action<Exception>? onException = null)
        {
            if (source is null)
            {
                return;
            }

#if UNITY_2017_1_OR_NEWER
            var invocationList = source.GetInvocationList();
            for (var i = 0; i < invocationList.Length; i++)
            {
                try
                {
                    ((Action<T1, T2>)invocationList[i]).Invoke(arg1, arg2);
                }
                catch (Exception ex)
                {
                    onException?.Invoke(ex);
                }
            }
#else
            foreach (var handler in Delegate.EnumerateInvocationList(source))
            {
                try
                {
                    handler.Invoke(arg1, arg2);
                }
                catch (Exception ex)
                {
                    onException?.Invoke(ex);
                }
            }
#endif
        }
        #endregion
    }
    /**@}*/
}
