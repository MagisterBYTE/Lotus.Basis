using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Lotus.Core
{
    /** \addtogroup CoreStorage
    *@{*/
    /// <summary>
    /// Построитель включений навигационных свойств (аналог EF Include) без зависимости от EF Core.
    /// </summary>
    /// <typeparam name="TEntity">Тип корневой сущности.</typeparam>
    public interface ILotusIncludeBuilder<TEntity> where TEntity : class
    {
        /// <summary>
        /// Включить навигационное свойство в выборку или гидратацию.
        /// </summary>
        /// <typeparam name="TProperty">Тип навигационного свойства (ссылка или коллекция).</typeparam>
        /// <param name="navigation">Выражение навигации (например, <c>u => u.Role</c>).</param>
        /// <returns>Построитель для цепочки вложенных включений.</returns>
        ILotusIncludableBuilder<TEntity, TProperty> Include<TProperty>(Expression<Func<TEntity, TProperty>> navigation);

        /// <summary>
        /// Включить навигационное свойство по строковому пути (удобно для сериализации и передачи в WASM/API).
        /// </summary>
        /// <param name="navigationPropertyPath">Путь навигации через точку (например, <c>"Orders.OrderItems.Product"</c>).</param>
        /// <returns>Текущий построитель.</returns>
        ILotusIncludeBuilder<TEntity> Include(string navigationPropertyPath);
    }

    /// <summary>
    /// Построитель вложенных навигационных свойств (аналог EF ThenInclude) без зависимости от EF Core.
    /// </summary>
    /// <typeparam name="TEntity">Тип корневой сущности.</typeparam>
    /// <typeparam name="TPreviousProperty">Тип предыдущего навигационного свойства.</typeparam>
    public interface ILotusIncludableBuilder<TEntity, out TPreviousProperty> : ILotusIncludeBuilder<TEntity>
        where TEntity : class
    {
    }

    /// <summary>
    /// Методы расширения для построения вложенных включений навигационных свойств (<c>ThenInclude</c>).
    /// </summary>
    public static class LotusIncludeBuilderExtensions
    {
        /// <summary>
        /// Включить вложенное навигационное свойство после одиночной навигационной ссылки.
        /// </summary>
        /// <typeparam name="TEntity">Тип корневой сущности.</typeparam>
        /// <typeparam name="TPreviousProperty">Тип предыдущей навигационной сущности.</typeparam>
        /// <typeparam name="TProperty">Тип вложенного навигационного свойства.</typeparam>
        /// <param name="source">Построитель предыдущего включения.</param>
        /// <param name="navigation">Выражение вложенной навигации.</param>
        /// <returns>Построитель для дальнейшей цепочки включений.</returns>
        public static ILotusIncludableBuilder<TEntity, TProperty> ThenInclude<TEntity, TPreviousProperty, TProperty>(
            this ILotusIncludableBuilder<TEntity, TPreviousProperty> source,
            Expression<Func<TPreviousProperty, TProperty>> navigation)
            where TEntity : class
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(navigation);

            return source.ThenIncludeInternal(navigation);
        }

        /// <summary>
        /// Включить вложенное навигационное свойство после коллекции навигационных сущностей.
        /// </summary>
        /// <typeparam name="TEntity">Тип корневой сущности.</typeparam>
        /// <typeparam name="TPreviousProperty">Тип элемента коллекции предыдущей навигации.</typeparam>
        /// <typeparam name="TProperty">Тип вложенного навигационного свойства.</typeparam>
        /// <param name="source">Построитель предыдущего включения коллекции.</param>
        /// <param name="navigation">Выражение вложенной навигации для элемента коллекции.</param>
        /// <returns>Построитель для дальнейшей цепочки включений.</returns>
        public static ILotusIncludableBuilder<TEntity, TProperty> ThenInclude<TEntity, TPreviousProperty, TProperty>(
            this ILotusIncludableBuilder<TEntity, IEnumerable<TPreviousProperty>> source,
            Expression<Func<TPreviousProperty, TProperty>> navigation)
            where TEntity : class
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(navigation);

            return source.ThenIncludeInternal(navigation);
        }

        private static ILotusIncludableBuilder<TEntity, TProperty> ThenIncludeInternal<TEntity, TPreviousProperty, TProperty>(
            this ILotusIncludeBuilder<TEntity> source,
            Expression<Func<TPreviousProperty, TProperty>> navigation)
            where TEntity : class
        {
            if (source is ILotusThenIncludeSupport<TEntity> support)
            {
                return support.ThenInclude(navigation);
            }

            throw new NotSupportedException(
                $"Реализация {source.GetType().Name} не поддерживает ThenInclude. Реализуйте {nameof(ILotusThenIncludeSupport<TEntity>)}.");
        }
    }

    /// <summary>
    /// Внутренний контракт для провайдеров, поддерживающих цепочку <c>ThenInclude</c>.
    /// </summary>
    /// <typeparam name="TEntity">Тип корневой сущности.</typeparam>
    public interface ILotusThenIncludeSupport<TEntity> where TEntity : class
    {
        /// <summary>
        /// Добавить вложенное навигационное свойство к текущей цепочке.
        /// </summary>
        /// <typeparam name="TPreviousProperty">Тип предыдущей навигационной сущности.</typeparam>
        /// <typeparam name="TProperty">Тип вложенного навигационного свойства.</typeparam>
        /// <param name="navigation">Выражение вложенной навигации.</param>
        /// <returns>Построитель для дальнейшей цепочки включений.</returns>
        ILotusIncludableBuilder<TEntity, TProperty> ThenInclude<TPreviousProperty, TProperty>(
            Expression<Func<TPreviousProperty, TProperty>> navigation);
    }
    /**@}*/
}
