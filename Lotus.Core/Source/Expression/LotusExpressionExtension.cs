using System;
using System.Linq.Expressions;

namespace Lotus.Core
{
    /**
     * \defgroup CoreExpression Подсистема деревьев выражений
     * \ingroup Core
     * \brief Подсистема деревьев выражений определяет паттерн «Спецификация» и построитель выражений.
     * @{
     */
    /// <summary>
    /// Статический класс, реализующий методы расширения деревьев выражений.
    /// </summary>
    public static class XExpressionExtension
    {
        #region Inner types
        private sealed class ParameterSubstitutionVisitor(
            ParameterExpression targetParameter,
            Expression replacement) : ExpressionVisitor
        {
            #region Static methods
            public static Expression Substitute(
                Expression body,
                ParameterExpression targetParameter,
                Expression replacement)
            {
                return new ParameterSubstitutionVisitor(targetParameter, replacement).Visit(body);
            }
            #endregion

            #region Main methods
            protected override Expression VisitParameter(ParameterExpression node)
            {
                return ReferenceEquals(node, targetParameter) ? replacement : base.VisitParameter(node);
            }
            #endregion
        }
        #endregion

        #region Static methods
        /// <summary>
        /// Скомпилировать дерево выражений или получить закэшированный делегат.
        /// </summary>
        /// <typeparam name="TIn">Тип входного параметра.</typeparam>
        /// <typeparam name="TOut">Тип выходного параметра.</typeparam>
        /// <param name="expression">Выражение.</param>
        /// <returns>Функтор.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="expression"/> равен <see langword="null"/>.</exception>
        public static Func<TIn, TOut> AsFunc<TIn, TOut>(this Expression<Func<TIn, TOut>> expression)
        {
            return XCompiledExpressions<TIn, TOut>.AsFunc(expression);
        }

        /// <summary>
        /// Композиция деревьев выражений без использования <c>Expression.Invoke</c>
        /// (полностью совместимо с EF Core и другими LINQ-провайдерами).
        /// </summary>
        /// <typeparam name="TSource">Тип источника.</typeparam>
        /// <typeparam name="TDestination">Тип цели.</typeparam>
        /// <typeparam name="TReturn">Результирующий тип.</typeparam>
        /// <param name="source">Исходное выражение, применяемое к <typeparamref name="TSource"/>.</param>
        /// <param name="mapFrom">Выражение проекции из <typeparamref name="TDestination"/> в <typeparamref name="TSource"/>.</param>
        /// <returns>Новое выражение от <typeparamref name="TDestination"/>.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="source"/> или <paramref name="mapFrom"/> равен <see langword="null"/>.</exception>
        public static Expression<Func<TDestination, TReturn>> From<TSource, TDestination, TReturn>(
            this Expression<Func<TSource, TReturn>> source,
            Expression<Func<TDestination, TSource>> mapFrom)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(mapFrom);

            var body = ParameterSubstitutionVisitor.Substitute(
                source.Body,
                source.Parameters[0],
                mapFrom.Body);

            return Expression.Lambda<Func<TDestination, TReturn>>(body, mapFrom.Parameters);
        }

        /// <summary>
        /// Получить выражение доступа к свойству или полю <c>parameter.propertyPath</c>.
        /// </summary>
        /// <remarks>
        /// Для доступа к вложенным свойствам или полям в качестве разделителя используется точка.
        /// </remarks>
        /// <param name="parameter">Параметр выражения.</param>
        /// <param name="propertyPath">Путь/имя свойства или поля.</param>
        /// <returns>Выражение доступа к члену типа.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="parameter"/> равен <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если <paramref name="propertyPath"/> пуст или не содержит ни одного валидного сегмента.</exception>
        public static MemberExpression GetPropertyExpression(this ParameterExpression parameter, string propertyPath)
        {
            ArgumentNullException.ThrowIfNull(parameter);
            ArgumentException.ThrowIfNullOrWhiteSpace(propertyPath);

            var span = propertyPath.AsSpan();
            Expression current = parameter;
            var hasSegments = false;

            while (!span.IsEmpty)
            {
                var dotIndex = span.IndexOf('.');
                ReadOnlySpan<char> segment;

                if (dotIndex < 0)
                {
                    segment = span;
                    span = default;
                }
                else
                {
                    segment = span[..dotIndex];
                    span = span[(dotIndex + 1)..];
                }

                if (segment.IsEmpty)
                    continue;

                current = Expression.PropertyOrField(current, segment.ToString());
                hasSegments = true;
            }

            if (!hasSegments)
                throw new ArgumentException(
                    $"The property path <{propertyPath}> does not contain any valid segment. Code: XExpressionExtension.GetPropertyExpression.NoValidSegments.",
                    nameof(propertyPath));

            return (MemberExpression)current;
        }

        /// <summary>
        /// Получить выражение <c>parameter.propertiesName[0].propertiesName[1]...</c>.
        /// </summary>
        /// <param name="parameter">Параметр выражения.</param>
        /// <param name="propertiesName">Список имён свойств или полей.</param>
        /// <returns>Выражение доступа к члену типа.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="parameter"/> или <paramref name="propertiesName"/> равен <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если список имён свойств пуст или содержит пустой элемент.</exception>
        public static MemberExpression GetPropertyExpression(this ParameterExpression parameter, params string[] propertiesName)
        {
            ArgumentNullException.ThrowIfNull(parameter);
            ArgumentNullException.ThrowIfNull(propertiesName);

            if (propertiesName.Length == 0)
                throw new ArgumentException(
                    "The list of property names cannot be empty. Code: XExpressionExtension.GetPropertyExpression.EmptyPropertyNames.",
                    nameof(propertiesName));

            Expression current = parameter;
            for (var i = 0; i < propertiesName.Length; i++)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(propertiesName[i], nameof(propertiesName));
                current = Expression.PropertyOrField(current, propertiesName[i]);
            }

            return (MemberExpression)current;
        }
        #endregion
    }
    /**@}*/
}
