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
        /// <summary>
        /// Логическое И (AND) для деревьев выражений.
        /// </summary>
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
                    $"Количество параметров выражений не совпадает ({first.Parameters.Count} и {second.Parameters.Count}).",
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

        /// <summary>
        /// Посетитель для замены параметров в дереве выражений.
        /// </summary>
        private sealed class ParameterRebinder(Dictionary<ParameterExpression, ParameterExpression> map) : ExpressionVisitor
        {
            private readonly Dictionary<ParameterExpression, ParameterExpression> _map = map ?? [];

            public static Expression ReplaceParameters(
                Dictionary<ParameterExpression, ParameterExpression> map,
                Expression exp)
            {
                return new ParameterRebinder(map).Visit(exp);
            }

            protected override Expression VisitParameter(ParameterExpression node)
            {
                return _map.TryGetValue(node, out var replacement)
                    ? replacement
                    : base.VisitParameter(node);
            }
        }
    }
    /**@}*/
}
