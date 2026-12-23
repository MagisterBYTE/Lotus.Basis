using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
#if !UNITY_2017_1_OR_NEWER
using System.Threading.Tasks;
#endif

namespace Lotus.Core
{
    /**
     * \defgroup CoreUtilities Подсистема утилит
     * \ingroup Core
     * \brief Подсистема утилит содержит различные вспомогательные утилиты которые не относятся к другим подсистемам.
     * @{
     */
    /// <summary>
    /// Статический класс для установки только нового значения и информирования об этом.
    /// </summary>
    /// <remarks>
    /// Применяется когда при изменении свойства требуется выполнить дополнительную работу.
    /// </remarks>
    public static class XValueSet
    {
        /// <summary>
        /// Универсальная установка нового значения свойства (без боксинга для структур).
        /// </summary>
        /// <typeparam name="TType">Тип объекта.</typeparam>
        /// <param name="currentValue">Текущее значение.</param>
        /// <param name="newValue">Новое значение.</param>
        /// <returns>Статус установки нового значения свойства.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Set<TType>(ref TType currentValue, in TType newValue)
        {
            if (EqualityComparer<TType>.Default.Equals(currentValue, newValue))
            {
                return false;
            }

            currentValue = newValue;
            return true;
        }

        /// <summary>
        /// Установка нового значения свойства типа значения.
        /// </summary>
        /// <typeparam name="TType">Тип объекта.</typeparam>
        /// <param name="currentValue">Текущее значение.</param>
        /// <param name="newValue">Новое значение.</param>
        /// <returns>Статус установки нового значения свойства.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool SetStruct<TType>(ref TType currentValue, in TType newValue) where TType : struct
        {
            if (EqualityComparer<TType>.Default.Equals(currentValue, newValue))
            {
                return false;
            }

            currentValue = newValue;
            return true;
        }

        /// <summary>
        /// Установка нового значения свойства ссылочного типа.
        /// </summary>
        /// <typeparam name="TType">Тип объекта.</typeparam>
        /// <param name="currentValue">Текущее значение.</param>
        /// <param name="newValue">Новое значение.</param>
        /// <returns>Статус установки нового значения свойства.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool SetClass<TType>(ref TType? currentValue, in TType? newValue) where TType : class
        {
            if (EqualityComparer<TType?>.Default.Equals(currentValue, newValue))
            {
                return false;
            }

            currentValue = newValue;
            return true;
        }
    }

    /// <summary>
    /// Статический класс для реализации утилизации экземпляра объекта и установки нулевой ссылки на объект.
    /// </summary>
    public static class XDisposer
    {
        /// <summary>
        /// Утилизация (освобождение от неуправляемых ресурсов) экземпляра объекта и установка нулевой ссылки на объект.
        /// </summary>
        /// <remarks>
        /// Этот метод скрывает некритические исключения, которые могут возникнуть во время утилизации объекта.
        /// </remarks>
        /// <typeparam name="TResource">Тип объекта.</typeparam>
        /// <param name="resource">Ссылка на экземпляр объекта для утилизации.</param>
        public static void SafeDispose<TResource>(ref TResource? resource) where TResource : class
        {
            if (resource == null)
            {
                return;
            }

            if (resource is IDisposable disposer)
            {
                try
                {
                    disposer.Dispose();
                }
                catch (Exception ex) when (!(ex is OutOfMemoryException || ex is StackOverflowException))
                {
                }
            }

            resource = null;
        }

        /// <summary>
        /// Утилизация структуры, реализующей <see cref="IDisposable"/>, и сброс её в значение по умолчанию.
        /// </summary>
        /// <typeparam name="TResource">Тип структуры.</typeparam>
        /// <param name="resource">Ссылка на экземпляр структуры для утилизации.</param>
        public static void SafeDisposeStruct<TResource>(ref TResource resource) where TResource : struct, IDisposable
        {
            try
            {
                resource.Dispose();
            }
            catch (Exception ex) when (!(ex is OutOfMemoryException || ex is StackOverflowException))
            {
            }

            resource = default;
        }

#if !UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Асинхронная утилизация экземпляра объекта.
        /// </summary>
        /// <typeparam name="TResource">Тип объекта.</typeparam>
        /// <param name="resource">Экземпляр объекта для утилизации.</param>
        public static async ValueTask SafeDisposeAsync<TResource>(TResource? resource) where TResource : class
        {
            if (resource == null)
            {
                return;
            }

            if (resource is IAsyncDisposable asyncDisposer)
            {
                try
                {
                    await asyncDisposer.DisposeAsync().ConfigureAwait(false);
                    return;
                }
                catch (Exception ex) when (!(ex is OutOfMemoryException || ex is StackOverflowException))
                {
                }
            }

            if (resource is IDisposable disposer)
            {
                try
                {
                    disposer.Dispose();
                }
                catch (Exception ex) when (!(ex is OutOfMemoryException || ex is StackOverflowException))
                {
                }
            }
        }
#endif
    }
    /**@}*/
}
