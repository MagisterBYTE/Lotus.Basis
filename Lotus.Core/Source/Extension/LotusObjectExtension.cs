using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Lotus.Core
{
    /**
     * \defgroup CoreExtension Методы расширений
     * \ingroup Core
     * \brief Общие методы расширения для базовых типов платформы NET.
     * \details В подсистеме приведены только общие методы расширения базовых типов платформы NET направленных на 
        унификацию функциональных возможностей. Специфичные методы расширения будут реализованы в соответствующих 
        подсистемах.
     * @{
     */
    /// <summary>
    /// Статический класс, реализующий методы расширения для обобщённых ссылочных типов.
    /// </summary>
    public static class XObjectExtension
    {
        #region Null & Unity Lifetime Checks
        /// <summary>
        /// Безопасная проверка на отсутствие объекта (включая уничтоженные нативные объекты Unity).
        /// </summary>
        /// <typeparam name="TType">Тип объекта.</typeparam>
        /// <param name="obj">Проверяемый объект.</param>
        /// <returns>
        /// <see langword="true"/>, если объект равен <see langword="null"/> или уничтожен в Unity; иначе <see langword="false"/>.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsObjectNull<TType>([NotNullWhen(false)] this TType? obj)
            where TType : class
        {
#if UNITY_2017_1_OR_NEWER
            if (obj is UnityEngine.Object unityObj)
            {
                return unityObj == null;
            }
#endif
            return obj is null;
        }

        /// <summary>
        /// Безопасная проверка на существование объекта (включая проверку, что нативный объект Unity не уничтожен).
        /// </summary>
        /// <typeparam name="TType">Тип объекта.</typeparam>
        /// <param name="obj">Проверяемый объект.</param>
        /// <returns>
        /// <see langword="true"/>, если объект существует и не уничтожен; иначе <see langword="false"/>.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsObjectNotNull<TType>([NotNullWhen(true)] this TType? obj)
            where TType : class
        {
            return !obj.IsObjectNull();
        }

        /// <summary>
        /// Преобразует «уничтоженный» объект Unity (fake-null) в настоящий C# <see langword="null"/>,
        /// позволяя безопасно использовать операторы <c>?.</c> и <c>??</c>.
        /// </summary>
        /// <typeparam name="TType">Тип объекта.</typeparam>
        /// <param name="obj">Исходный объект.</param>
        /// <returns>Живой объект или настоящий <see langword="null"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TType? OrNull<TType>(this TType? obj)
            where TType : class
        {
            return obj.IsObjectNull() ? null : obj;
        }
        #endregion

        #region Fluent Helpers
        /// <summary>
        /// Выполнение действия настройки над объектом и возврат самого объекта (fluent-инициализация).
        /// </summary>
        /// <typeparam name="TType">Тип объекта.</typeparam>
        /// <param name="obj">Исходный объект.</param>
        /// <param name="configure">Делегат настройки объекта.</param>
        /// <returns>Исходный объект.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TType With<TType>(this TType obj, Action<TType> configure)
            where TType : class
        {
            ArgumentNullException.ThrowIfNull(obj);
            ArgumentNullException.ThrowIfNull(configure);

            configure(obj);
            return obj;
        }

        /// <summary>
        /// Проекция (преобразование) объекта в значение другого типа.
        /// </summary>
        /// <typeparam name="TIn">Исходный тип.</typeparam>
        /// <typeparam name="TOut">Целевой тип.</typeparam>
        /// <param name="obj">Исходный объект.</param>
        /// <param name="selector">Функция преобразования.</param>
        /// <returns>Результат преобразования.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TOut Map<TIn, TOut>(this TIn obj, Func<TIn, TOut> selector)
            where TIn : class
        {
            ArgumentNullException.ThrowIfNull(obj);
            ArgumentNullException.ThrowIfNull(selector);

            return selector(obj);
        }

        /// <summary>
        /// Безопасное приведение объекта к целевому типу <typeparamref name="TTarget"/> или возврат <see langword="null"/>.
        /// </summary>
        /// <typeparam name="TTarget">Целевой ссылочный тип.</typeparam>
        /// <param name="obj">Исходный объект.</param>
        /// <returns>Объект типа <typeparamref name="TTarget"/> или <see langword="null"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TTarget? AsOrNull<TTarget>(this object? obj)
            where TTarget : class
        {
            return obj.OrNull() as TTarget;
        }
        #endregion
    }
    /**@}*/
}