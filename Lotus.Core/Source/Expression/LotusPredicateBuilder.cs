using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Lotus.Core
{
    /** \addtogroup CoreExpression
     *@{*/
    /// <summary>
    /// Построитель логических операторов для деревьев выражений.
    /// </summary>
    public static class XPredicateBuilder
    {
        #region Inner types
        /// <summary>
        /// Посетитель для замены параметров в дереве выражений.
        /// </summary>
        private sealed class ParameterRebinder(Dictionary<ParameterExpression, ParameterExpression> map) : ExpressionVisitor
        {
            #region Fields
            private readonly Dictionary<ParameterExpression, ParameterExpression> _map = map ?? [];
            #endregion

            #region Static methods
            public static Expression ReplaceParameters(
                Dictionary<ParameterExpression, ParameterExpression> map,
                Expression exp)
            {
                return new ParameterRebinder(map).Visit(exp);
            }
            #endregion

            #region Main methods
            protected override Expression VisitParameter(ParameterExpression node)
            {
                return _map.TryGetValue(node, out var replacement)
                    ? replacement
                    : base.VisitParameter(node);
            }
            #endregion
        }
        #endregion

        #region Static methods
        /// <summary>
        /// Логическое И (AND) для деревьев выражений.
        /// </summary>
        /// <typeparam name="T">Тип параметра выражения.</typeparam>
        /// <param name="first">Первое выражение.</param>
        /// <param name="second">Второе выражение.</param>
        /// <returns>Выражение, объединяющее операнды логическим И.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="first"/> или <paramref name="second"/> равен <see langword="null"/>.</exception>
        public static Expression<Func<T, bool>> And<T>(
            this Expression<Func<T, bool>> first,
            Expression<Func<T, bool>> second)
        {
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);

            return first.Compose<Func<T, bool>>(second, Expression.AndAlso);
        }

        /// <summary>
        /// Логическое ИЛИ (OR) для деревьев выражений.
        /// </summary>
        /// <typeparam name="T">Тип параметра выражения.</typeparam>
        /// <param name="first">Первое выражение.</param>
        /// <param name="second">Второе выражение.</param>
        /// <returns>Выражение, объединяющее операнды логическим ИЛИ.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="first"/> или <paramref name="second"/> равен <see langword="null"/>.</exception>
        public static Expression<Func<T, bool>> Or<T>(
            this Expression<Func<T, bool>> first,
            Expression<Func<T, bool>> second)
        {
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);

            return first.Compose<Func<T, bool>>(second, Expression.OrElse);
        }

        /// <summary>
        /// Логическое ОТРИЦАНИЕ (NOT) для деревьев выражений.
        /// </summary>
        /// <typeparam name="T">Тип параметра выражения.</typeparam>
        /// <param name="expression">Исходное выражение.</param>
        /// <returns>Выражение с инвертированным телом.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="expression"/> равен <see langword="null"/>.</exception>
        public static Expression<Func<T, bool>> Not<T>(
            this Expression<Func<T, bool>> expression)
        {
            ArgumentNullException.ThrowIfNull(expression);

            return Expression.Lambda<Func<T, bool>>(
                Expression.Not(expression.Body),
                expression.Parameters);
        }

        /// <summary>
        /// Связывание двух лямбда-выражений в одно с приведением параметров второго к параметрам первого.
        /// </summary>
        /// <typeparam name="T">Тип делегата результирующего выражения.</typeparam>
        /// <param name="first">Первое лямбда-выражение.</param>
        /// <param name="second">Второе лямбда-выражение.</param>
        /// <param name="merge">Функция объединения тел выражений.</param>
        /// <returns>Объединённое лямбда-выражение.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="first"/>, <paramref name="second"/> или <paramref name="merge"/> равен <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если количество параметров выражений не совпадает.</exception>
        public static Expression<T> Compose<T>(
            this LambdaExpression first,
            LambdaExpression second,
            Func<Expression, Expression, Expression> merge)
        {
            ArgumentNullException.ThrowIfNull(first);
            ArgumentNullException.ThrowIfNull(second);
            ArgumentNullException.ThrowIfNull(merge);

            if (first.Parameters.Count != second.Parameters.Count)
            {
                throw new ArgumentException(
                    $"The number of expression parameters does not match (<{first.Parameters.Count}> and <{second.Parameters.Count}>). Code: XPredicateBuilder.Compose.ParameterCountMismatch.",
                    nameof(second));
            }

            var map = new Dictionary<ParameterExpression, ParameterExpression>(first.Parameters.Count);
            for (var i = 0; i < first.Parameters.Count; i++)
            {
                map[second.Parameters[i]] = first.Parameters[i];
            }

            var reboundSecondBody = ParameterRebinder.ReplaceParameters(map, second.Body);
            return Expression.Lambda<T>(merge(first.Body, reboundSecondBody), first.Parameters);
        }
        #endregion
    }
    /**@}*/
}
