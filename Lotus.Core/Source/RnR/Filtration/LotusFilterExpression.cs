using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Lotus.Core
{
    /** \addtogroup CoreRequestAndResponse
    *@{*/
    /// <summary>
    /// Статический класс, содержащий фильтры для запросов в виде деревьев выражений.
    /// </summary>
    public static class XFilterExpression
    {
        #region Static fields
        private static readonly MethodInfo _stringToLowerMethod =
            typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!;

        private static readonly MethodInfo _stringContainsMethod =
            typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!;

        private static readonly MethodInfo _stringStartsWithMethod =
            typeof(string).GetMethod(nameof(string.StartsWith), [typeof(string)])!;

        private static readonly MethodInfo _stringEndsWithMethod =
            typeof(string).GetMethod(nameof(string.EndsWith), [typeof(string)])!;
        #endregion

        #region Static methods
        /// <summary>
        /// Получить выражение доступа к свойству (включая вложенные пути) с выбросом исключения при отсутствии свойства.
        /// </summary>
        /// <param name="parameter">Параметр выражения.</param>
        /// <param name="propertyPath">Имя или путь свойства.</param>
        /// <returns>Выражение доступа к свойству.</returns>
        /// <exception cref="ArgumentException">Выбрасывается, если путь свойства пуст, некорректен или свойство не найдено.</exception>
        public static MemberExpression ResolvePropertyExpression(ParameterExpression parameter, string propertyPath)
        {
            if (string.IsNullOrWhiteSpace(propertyPath))
            {
                throw new ArgumentException(
                    "Property path <propertyPath> cannot be null or empty. Code: XFilterExpression.ResolvePropertyExpression.EmptyPath.",
                    nameof(propertyPath));
            }

            Expression current = parameter;
            var parts = propertyPath.Split('.');

            foreach (var part in parts)
            {
                if (string.IsNullOrWhiteSpace(part))
                {
                    throw new ArgumentException(
                        $"Invalid property path <{propertyPath}>. Code: XFilterExpression.ResolvePropertyExpression.InvalidPath.",
                        nameof(propertyPath));
                }

                var property = current.Type.GetProperty(part,
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);

                if (property == null)
                {
                    throw new ArgumentException(
                        $"Property <{part}> in path <{propertyPath}> was not found on type <{current.Type.FullName}>. Code: XFilterExpression.ResolvePropertyExpression.PropertyNotFound.",
                        nameof(propertyPath));
                }

                current = Expression.Property(current, property);
            }

            return (MemberExpression)current;
        }

        /// <summary>
        /// Получить выражение фильтра по данным фильтрации по свойству.
        /// </summary>
        /// <typeparam name="TItem">Тип объекта.</typeparam>
        /// <param name="filterProperty">Данные для фильтрации по свойству.</param>
        /// <returns>Выражение фильтра.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="filterProperty"/> равен <see langword="null"/>.</exception>
        /// <exception cref="NotSupportedException">Выбрасывается, если функция фильтрации не поддерживается.</exception>
        public static Expression<Func<TItem, bool>> GetFilter<TItem>(FilterByProperty filterProperty)
        {
            ArgumentNullException.ThrowIfNull(filterProperty);

            var parameterExpression = Expression.Parameter(typeof(TItem), "p");
            var propertyExpression = ResolvePropertyExpression(parameterExpression, filterProperty.PropertyPath);
            var propertyInfo = (propertyExpression.Member as PropertyInfo)!;
            var propertyType = propertyInfo.PropertyType;

            Expression body = filterProperty.Function switch
            {
                TFilterFunction.Equals => BuildEqualsExpression(propertyExpression, propertyType, filterProperty),
                TFilterFunction.NotEqual => BuildNotEqualExpression(propertyExpression, propertyType, filterProperty),
                TFilterFunction.LessThan => Expression.LessThan(propertyExpression, filterProperty.GetConstantExpression(propertyType)),
                TFilterFunction.LessThanOrEqual => Expression.LessThanOrEqual(propertyExpression, filterProperty.GetConstantExpression(propertyType)),
                TFilterFunction.GreaterThan => Expression.GreaterThan(propertyExpression, filterProperty.GetConstantExpression(propertyType)),
                TFilterFunction.GreaterThanOrEqual => Expression.GreaterThanOrEqual(propertyExpression, filterProperty.GetConstantExpression(propertyType)),
                TFilterFunction.Between => BuildBetweenExpression(propertyExpression, propertyType, filterProperty),
                TFilterFunction.Contains => BuildStringMethodExpression(propertyExpression, propertyType, filterProperty, _stringContainsMethod),
                TFilterFunction.Like => BuildStringMethodExpression(propertyExpression, propertyType, filterProperty, _stringContainsMethod, forceCaseInsensitive: true),
                TFilterFunction.StartsWith => BuildStringMethodExpression(propertyExpression, propertyType, filterProperty, _stringStartsWithMethod),
                TFilterFunction.EndsWith => BuildStringMethodExpression(propertyExpression, propertyType, filterProperty, _stringEndsWithMethod),
                TFilterFunction.NotEmpty => BuildNotEmptyExpression(propertyExpression, propertyType),
                TFilterFunction.Empty => BuildEmptyExpression(propertyExpression, propertyType),
                TFilterFunction.IncludeAny => BuildIncludeAnyExpression(propertyExpression, propertyType, filterProperty),
                TFilterFunction.IncludeAll => BuildIncludeAllExpression(propertyExpression, propertyType, filterProperty),
                TFilterFunction.IncludeEquals => BuildIncludeEqualsExpression(propertyExpression, propertyType, filterProperty),
                TFilterFunction.IncludeNone => BuildIncludeNoneExpression(propertyExpression, propertyType, filterProperty),
                _ => throw new NotSupportedException(
                    $"Filter function <{filterProperty.Function}> is not supported. Code: XFilterExpression.GetFilter.UnsupportedFunction.")
            };

            return Expression.Lambda<Func<TItem, bool>>(body, parameterExpression);
        }
        #endregion

        #region Private methods
        private static Expression BuildEqualsExpression(MemberExpression propertyExpression, Type propertyType, FilterByProperty filterProperty)
        {
            if (propertyType == typeof(string) && filterProperty.IsSensitiveCase == false && filterProperty.Value != null)
            {
                var notNull = Expression.NotEqual(propertyExpression, Expression.Constant(null, typeof(string)));
                var leftLower = Expression.Call(propertyExpression, _stringToLowerMethod);
                var rightLower = Expression.Constant(filterProperty.Value.ToLowerInvariant(), typeof(string));
                return Expression.AndAlso(notNull, Expression.Equal(leftLower, rightLower));
            }

            return Expression.Equal(propertyExpression, filterProperty.GetConstantExpression(propertyType));
        }

        private static Expression BuildNotEqualExpression(MemberExpression propertyExpression, Type propertyType, FilterByProperty filterProperty)
        {
            if (propertyType == typeof(string) && filterProperty.IsSensitiveCase == false && filterProperty.Value != null)
            {
                var isNull = Expression.Equal(propertyExpression, Expression.Constant(null, typeof(string)));
                var leftLower = Expression.Call(propertyExpression, _stringToLowerMethod);
                var rightLower = Expression.Constant(filterProperty.Value.ToLowerInvariant(), typeof(string));
                return Expression.OrElse(isNull, Expression.NotEqual(leftLower, rightLower));
            }

            return Expression.NotEqual(propertyExpression, filterProperty.GetConstantExpression(propertyType));
        }

        private static Expression BuildBetweenExpression(MemberExpression propertyExpression, Type propertyType, FilterByProperty filterProperty)
        {
            var first = Expression.GreaterThanOrEqual(propertyExpression, filterProperty.GetConstantExpression(propertyType, 0));
            var second = Expression.LessThanOrEqual(propertyExpression, filterProperty.GetConstantExpression(propertyType, 1));
            return Expression.AndAlso(first, second);
        }

        private static Expression BuildStringMethodExpression(
            MemberExpression propertyExpression,
            Type propertyType,
            FilterByProperty filterProperty,
            MethodInfo stringMethod,
            bool forceCaseInsensitive = false)
        {
            if (propertyType != typeof(string))
            {
                if (stringMethod == _stringContainsMethod && propertyType.IsPrimitiveOrNullableType())
                {
                    return filterProperty.GetContainsInExpression(propertyType, propertyExpression);
                }

                throw new InvalidOperationException(
                    $"String filter <{filterProperty.Function}> cannot be applied to property <{filterProperty.PropertyPath}> of type <{propertyType}>. Code: XFilterExpression.BuildStringMethodExpression.TypeMismatch.");
            }

            var value = filterProperty.Value ?? string.Empty;
            var isSensitive = !forceCaseInsensitive && filterProperty.IsSensitiveCase.GetValueOrDefault();

            var notNull = Expression.NotEqual(propertyExpression, Expression.Constant(null, typeof(string)));

            if (isSensitive)
            {
                var call = Expression.Call(propertyExpression, stringMethod, Expression.Constant(value, typeof(string)));
                return Expression.AndAlso(notNull, call);
            }

            var leftLower = Expression.Call(propertyExpression, _stringToLowerMethod);
            var rightLower = Expression.Constant(value.ToLowerInvariant(), typeof(string));
            var callIgnoreCase = Expression.Call(leftLower, stringMethod, rightLower);

            return Expression.AndAlso(notNull, callIgnoreCase);
        }

        private static Expression BuildNotEmptyExpression(MemberExpression propertyExpression, Type propertyType)
        {
            if (propertyType == typeof(string))
            {
                var notNull = Expression.NotEqual(propertyExpression, Expression.Constant(null, typeof(string)));
                var notEmpty = Expression.NotEqual(propertyExpression, Expression.Constant(string.Empty, typeof(string)));
                return Expression.AndAlso(notNull, notEmpty);
            }

            if (propertyType.IsValueType && Nullable.GetUnderlyingType(propertyType) == null)
            {
                return Expression.Constant(true);
            }

            return Expression.NotEqual(propertyExpression, Expression.Constant(null, propertyType));
        }

        private static Expression BuildEmptyExpression(MemberExpression propertyExpression, Type propertyType)
        {
            if (propertyType == typeof(string))
            {
                var isNull = Expression.Equal(propertyExpression, Expression.Constant(null, typeof(string)));
                var isEmpty = Expression.Equal(propertyExpression, Expression.Constant(string.Empty, typeof(string)));
                return Expression.OrElse(isNull, isEmpty);
            }

            if (propertyType.IsValueType && Nullable.GetUnderlyingType(propertyType) == null)
            {
                return Expression.Constant(false);
            }

            return Expression.Equal(propertyExpression, Expression.Constant(null, propertyType));
        }

        private static Expression BuildIncludeAnyExpression(MemberExpression propertyExpression, Type propertyType, FilterByProperty filterProperty)
        {
            if (IsScalarType(propertyType))
            {
                return filterProperty.GetContainsInExpression(propertyType, propertyExpression);
            }

            var itemType = propertyType.GetClassicCollectionItemTypeOrThisType()!;
            var notNull = Expression.NotEqual(propertyExpression, Expression.Constant(null, propertyType));

            if (IsScalarType(itemType))
            {
                var anyMethod = XReflection.GetEnumerableAnyMethod(itemType);
                var itemParam = Expression.Parameter(itemType, "o");
                var containsMethod = XReflection.GetEnumerableContainsMethod(itemType);
                var constantArray = filterProperty.GetArrayExpression(itemType);
                var containsCall = Expression.Call(null, containsMethod, constantArray, itemParam);
                var lambda = Expression.Lambda(containsCall, itemParam);
                return Expression.AndAlso(notNull, Expression.Call(null, anyMethod, propertyExpression, lambda));
            }
            else
            {
                var anyMethod = XReflection.GetEnumerableAnyMethod(itemType);
                var lambda = filterProperty.GetContainsInPropertyExpression(itemType);
                return Expression.AndAlso(notNull, Expression.Call(null, anyMethod, propertyExpression, lambda));
            }
        }

        private static Expression BuildIncludeAllExpression(MemberExpression propertyExpression, Type propertyType, FilterByProperty filterProperty)
        {
            if (IsScalarType(propertyType))
            {
                if (filterProperty.Values is { Length: > 1 })
                {
                    var distinctValues = filterProperty.Values.Distinct().ToArray();
                    if (distinctValues.Length > 1)
                    {
                        return Expression.Constant(false);
                    }
                }
                return filterProperty.GetContainsInExpression(propertyType, propertyExpression);
            }

            var itemType = propertyType.GetClassicCollectionItemTypeOrThisType()!;
            var notNull = Expression.NotEqual(propertyExpression, Expression.Constant(null, propertyType));

            if (IsScalarType(itemType))
            {
                var containsMethod = XReflection.GetEnumerableContainsMethod(itemType);
                var distinctValues = filterProperty.Values!.Distinct().ToArray();
                Expression? combined = null;

                foreach (var val in distinctValues)
                {
                    var constant = FilterByProperty.GetConstantExpression(itemType, val)
                        ?? throw new InvalidOperationException(
                            $"Unable to parse <{val}> as <{itemType}>. Code: XFilterExpression.BuildIncludeAllExpression.ParseFailed.");
                    var call = Expression.Call(null, containsMethod, propertyExpression, constant);
                    combined = combined == null ? call : Expression.AndAlso(combined, call);
                }

                return Expression.AndAlso(notNull, combined ?? Expression.Constant(true));
            }
            else
            {
                var anyMethod = XReflection.GetEnumerableAnyMethod(itemType);
                var idProp = itemType.GetProperty("Id")
                    ?? throw new ArgumentException(
                        $"Property <Id> was not found on type <{itemType.FullName}>. Code: XFilterExpression.BuildIncludeAllExpression.IdPropertyNotFound.");
                var distinctValues = filterProperty.Values!.Distinct().ToArray();
                Expression? combined = null;

                foreach (var val in distinctValues)
                {
                    var itemParam = Expression.Parameter(itemType, "o");
                    var idAccess = Expression.Property(itemParam, idProp);
                    var constant = FilterByProperty.GetConstantExpression(idProp.PropertyType, val)
                        ?? throw new InvalidOperationException(
                            $"Unable to parse <{val}> as <{idProp.PropertyType}>. Code: XFilterExpression.BuildIncludeAllExpression.IdParseFailed.");
                    var eq = Expression.Equal(idAccess, constant);
                    var lambda = Expression.Lambda(eq, itemParam);
                    var anyCall = Expression.Call(null, anyMethod, propertyExpression, lambda);
                    combined = combined == null ? anyCall : Expression.AndAlso(combined, anyCall);
                }

                return Expression.AndAlso(notNull, combined ?? Expression.Constant(true));
            }
        }

        private static Expression BuildIncludeEqualsExpression(MemberExpression propertyExpression, Type propertyType, FilterByProperty filterProperty)
        {
            if (IsScalarType(propertyType))
            {
                return BuildIncludeAllExpression(propertyExpression, propertyType, filterProperty);
            }

            var itemType = propertyType.GetClassicCollectionItemTypeOrThisType()!;
            var notNull = Expression.NotEqual(propertyExpression, Expression.Constant(null, propertyType));

            var allRequiredPresent = BuildIncludeAllExpression(propertyExpression, propertyType, filterProperty);

            if (IsScalarType(itemType))
            {
                var allMethod = XReflection.GetEnumerableAllMethod(itemType);
                var itemParam = Expression.Parameter(itemType, "o");
                var containsMethod = XReflection.GetEnumerableContainsMethod(itemType);
                var constantArray = filterProperty.GetArrayExpression(itemType);
                var containsCall = Expression.Call(null, containsMethod, constantArray, itemParam);
                var lambda = Expression.Lambda(containsCall, itemParam);
                var noExtraItems = Expression.Call(null, allMethod, propertyExpression, lambda);

                return Expression.AndAlso(notNull, Expression.AndAlso(allRequiredPresent, noExtraItems));
            }
            else
            {
                var allMethod = XReflection.GetEnumerableAllMethod(itemType);
                var lambda = filterProperty.GetContainsInPropertyExpression(itemType);
                var noExtraItems = Expression.Call(null, allMethod, propertyExpression, lambda);

                return Expression.AndAlso(notNull, Expression.AndAlso(allRequiredPresent, noExtraItems));
            }
        }

        private static Expression BuildIncludeNoneExpression(MemberExpression propertyExpression, Type propertyType, FilterByProperty filterProperty)
        {
            if (IsScalarType(propertyType))
            {
                return filterProperty.GetNotContainsInExpression(propertyType, propertyExpression);
            }

            var itemType = propertyType.GetClassicCollectionItemTypeOrThisType()!;
            var isNull = Expression.Equal(propertyExpression, Expression.Constant(null, propertyType));

            if (IsScalarType(itemType))
            {
                var allMethod = XReflection.GetEnumerableAllMethod(itemType);
                var itemParam = Expression.Parameter(itemType, "o");
                var containsMethod = XReflection.GetEnumerableContainsMethod(itemType);
                var constantArray = filterProperty.GetArrayExpression(itemType);
                var notContains = Expression.Not(Expression.Call(null, containsMethod, constantArray, itemParam));
                var lambda = Expression.Lambda(notContains, itemParam);
                return Expression.OrElse(isNull, Expression.Call(null, allMethod, propertyExpression, lambda));
            }
            else
            {
                var allMethod = XReflection.GetEnumerableAllMethod(itemType);
                var lambda = filterProperty.GetNotContainsInPropertyExpression(itemType);
                return Expression.OrElse(isNull, Expression.Call(null, allMethod, propertyExpression, lambda));
            }
        }

        private static bool IsScalarType(Type type)
        {
            var target = Nullable.GetUnderlyingType(type) ?? type;
            return target.IsPrimitive || target.IsEnum || target == typeof(string) || target == typeof(decimal)
                || target == typeof(DateTime) || target == typeof(DateTimeOffset) || target == typeof(DateOnly)
                || target == typeof(TimeOnly) || target == typeof(Guid);
        }
        #endregion
    }
    /**@}*/
}
