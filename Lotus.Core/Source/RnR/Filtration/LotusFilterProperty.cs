using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;

namespace Lotus.Core
{
    /** \addtogroup CoreRequestAndResponse
    *@{*/
    /// <summary>
    /// Базовый интерфейс для фильтрации по свойству/полю объекта.
    /// </summary>
    public interface ILotusFilterProperty
    {
        /// <summary>
        /// Имя/путь свойства/поля, по которому осуществляется фильтрация.
        /// </summary>
        string PropertyPath { get; set; }

        /// <summary>
        /// Функция для фильтрации.
        /// </summary>
        TFilterFunction Function { get; set; }
    }

    /// <summary>
    /// Класс для фильтрации по свойству/полю объекта, поддерживающего интерфейс <see cref="IComparable"/>.
    /// </summary>
    /// <typeparam name="TPropertyType">Тип свойства.</typeparam>
    public class Filter<TPropertyType> : ILotusFilterProperty where TPropertyType : IComparable<TPropertyType>
    {
        #region Properties
        /// <summary>
        /// Имя/путь свойства/поля, по которому осуществляется фильтрация.
        /// </summary>
        public string PropertyPath { get; set; } = default!;

        /// <summary>
        /// Функция для фильтрации.
        /// </summary>
        public TFilterFunction Function { get; set; }

        /// <summary>
        /// Значение для фильтрации.
        /// </summary>
        public TPropertyType? Value { get; set; }
        #endregion
    }

    /// <summary>
    /// Класс для фильтрации по свойству/полю объекта строкового типа.
    /// </summary>
    public class FilterString : Filter<string>
    {
    }

    /// <summary>
    /// Универсальный класс для фильтрации по свойству/полю объекта.
    /// </summary>
    public class FilterByProperty : ILotusFilterProperty
    {
        #region Properties
        /// <summary>
        /// Имя/путь свойства/поля, по которому осуществляется фильтрация.
        /// </summary>
        public string PropertyPath { get; set; } = default!;

        /// <summary>
        /// Функция для фильтрации.
        /// </summary>
        public TFilterFunction Function { get; set; }

        /// <summary>
        /// Статус типа свойства Nullable.
        /// </summary>
        public bool? IsNullable { get; set; }

        /// <summary>
        /// Учитывать регистр при фильтрации строк.
        /// </summary>
        public bool? IsSensitiveCase { get; set; }

        /// <summary>
        /// Значение.
        /// </summary>
        public string? Value { get; set; }

        /// <summary>
        /// Массив значений.
        /// </summary>
        public string[]? Values { get; set; }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public FilterByProperty()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами для одиночного значения.
        /// </summary>
        /// <param name="propertyPath">Имя/путь свойства.</param>
        /// <param name="function">Функция фильтрации.</param>
        /// <param name="value">Значение.</param>
        /// <param name="isSensitiveCase">Учитывать регистр при фильтрации строк.</param>
        public FilterByProperty(string propertyPath, TFilterFunction function, string? value = null, bool? isSensitiveCase = null)
        {
            PropertyPath = propertyPath;
            Function = function;
            Value = value;
            IsSensitiveCase = isSensitiveCase;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами для массива значений.
        /// </summary>
        /// <param name="propertyPath">Имя/путь свойства.</param>
        /// <param name="function">Функция фильтрации.</param>
        /// <param name="values">Массив значений.</param>
        public FilterByProperty(string propertyPath, TFilterFunction function, params string[] values)
        {
            PropertyPath = propertyPath;
            Function = function;
            Values = values;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление.</returns>
        public override string ToString()
        {
            return $"Name = {PropertyPath}, Function = {Function}";
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Проверка на валидность фильтра по свойству.
        /// </summary>
        /// <returns>Статус проверки.</returns>
        public bool IsValid()
        {
            if (Function == TFilterFunction.Empty || Function == TFilterFunction.NotEmpty)
            {
                return true;
            }

            if (Function == TFilterFunction.Between)
            {
                return Values != null && Values.Length >= 2
                    && !string.IsNullOrEmpty(Values[0])
                    && !string.IsNullOrEmpty(Values[1]);
            }

            if (Function == TFilterFunction.IncludeAny
                || Function == TFilterFunction.IncludeAll
                || Function == TFilterFunction.IncludeEquals
                || Function == TFilterFunction.IncludeNone)
            {
                return Values != null && Values.Length > 0;
            }

            if (Value == null)
            {
                return IsNullable == true && (Function == TFilterFunction.Equals || Function == TFilterFunction.NotEqual);
            }

            if (Value.Length == 0 && IsNullable == false)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Получить константу дерева выражения для искомого значения.
        /// </summary>
        /// <param name="propertyType">Тип свойства.</param>
        /// <param name="index">Индекс искомого значения; -1 означает значение по умолчанию.</param>
        /// <returns>Константа выражения.</returns>
        /// <exception cref="InvalidOperationException">Выбрасывается, если значение фильтра не задано или константу нельзя создать.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если индекс выходит за границы массива значений.</exception>
        public ConstantExpression GetConstantExpression(Type propertyType, int index = -1)
        {
            string? value;
            if (index == -1)
            {
                if (Value == null && IsNullable == true)
                {
                    return Expression.Constant(null, propertyType);
                }

                value = Value ?? throw new InvalidOperationException(
                    "Filter <Value> is required. Code: FilterByProperty.GetConstantExpression.ValueRequired.");
            }
            else
            {
                if (Values == null || index < 0 || index >= Values.Length)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(index),
                        $"Index <{index}> is out of range for <Values>. Code: FilterByProperty.GetConstantExpression.IndexOutOfRange.");
                }
                value = Values[index];
            }

            var constant = GetConstantExpression(propertyType, value);
            return constant ?? throw new InvalidOperationException(
                $"Unable to create constant expression for value <{value}> and type <{propertyType}>. Code: FilterByProperty.GetConstantExpression.ConstantCreateFailed.");
        }

        /// <summary>
        /// Получить константу массива дерева выражения для искомого значения.
        /// </summary>
        /// <param name="propertyType">Тип свойства.</param>
        /// <returns>Константа массива выражения.</returns>
        /// <exception cref="InvalidOperationException">Выбрасывается, если массив значений не задан.</exception>
        public NewArrayExpression GetArrayExpression(Type propertyType)
        {
            if (Values == null || Values.Length == 0)
            {
                throw new InvalidOperationException(
                    "Filter <Values> are required. Code: FilterByProperty.GetArrayExpression.ValuesRequired.");
            }

            var constants = new List<Expression>(Values.Length);

            foreach (var value in Values)
            {
                var constant = GetConstantExpression(propertyType, value);
                if (constant != null)
                {
                    constants.Add(constant);
                }
            }

            return Expression.NewArrayInit(propertyType, constants);
        }

        /// <summary>
        /// Получить выражение [o => Values.Contains(p)] для искомого значения.
        /// </summary>
        /// <param name="propertyType">Тип свойства.</param>
        /// <param name="propertyExpression">Выражение для объекта p.</param>
        /// <returns>Выражение вызова метода.</returns>
        public MethodCallExpression GetContainsInExpression(Type propertyType, MemberExpression propertyExpression)
        {
            var containsMethod = XReflection.GetEnumerableContainsMethod(propertyType);
            var constantIds = GetArrayExpression(propertyType);
            return Expression.Call(null, containsMethod, constantIds, propertyExpression);
        }

        /// <summary>
        /// Получить выражение [o => !(Values.Contains(p))] для искомого значения.
        /// </summary>
        /// <param name="propertyType">Тип свойства p.</param>
        /// <param name="propertyExpression">Выражение для объекта p.</param>
        /// <returns>Выражение.</returns>
        public Expression GetNotContainsInExpression(Type propertyType, MemberExpression propertyExpression)
        {
            var containsCall = GetContainsInExpression(propertyType, propertyExpression);
            return Expression.Not(containsCall);
        }

        /// <summary>
        /// Получить лямбду выражения [o => ids.Contains(p.Id)] для искомого значения.
        /// </summary>
        /// <param name="propertyType">Тип свойства p.</param>
        /// <param name="propertyNameId">Имя свойства Id.</param>
        /// <returns>Лямбда-выражения.</returns>
        public LambdaExpression GetContainsInPropertyExpression(Type propertyType, string propertyNameId = "Id")
        {
            var parameterExpression = Expression.Parameter(propertyType, "o");
            var propertyExpression = Expression.Property(parameterExpression, propertyNameId);
            var propertyInfoId = (propertyExpression.Member as PropertyInfo)!;

            var containsMethod = XReflection.GetEnumerableContainsMethod(propertyInfoId.PropertyType);
            var constantIds = GetArrayExpression(propertyInfoId.PropertyType);
            var containsCall = Expression.Call(null, containsMethod, constantIds, propertyExpression);

            return Expression.Lambda(containsCall, parameterExpression);
        }

        /// <summary>
        /// Получить лямбду выражения [o => !(ids.Contains(p.Id))] для искомого значения.
        /// </summary>
        /// <param name="propertyType">Тип свойства p.</param>
        /// <param name="propertyNameId">Имя свойства Id.</param>
        /// <returns>Лямбда-выражения.</returns>
        public LambdaExpression GetNotContainsInPropertyExpression(Type propertyType, string propertyNameId = "Id")
        {
            var parameterExpression = Expression.Parameter(propertyType, "o");
            var propertyExpression = Expression.Property(parameterExpression, propertyNameId);
            var propertyInfoId = (propertyExpression.Member as PropertyInfo)!;

            var containsMethod = XReflection.GetEnumerableContainsMethod(propertyInfoId.PropertyType);
            var constantIds = GetArrayExpression(propertyInfoId.PropertyType);
            var containsCall = Expression.Call(null, containsMethod, constantIds, propertyExpression);
            var containsNot = Expression.Not(containsCall);

            return Expression.Lambda(containsNot, parameterExpression);
        }

        /// <summary>
        /// Получить константу дерева выражения указанного значения в виде строки.
        /// </summary>
        /// <param name="propertyType">Тип свойства.</param>
        /// <param name="value">Значение.</param>
        /// <returns>Константа выражения.</returns>
        public static ConstantExpression? GetConstantExpression(Type propertyType, string? value)
        {
            var underlyingType = Nullable.GetUnderlyingType(propertyType);
            var isNullable = underlyingType != null;
            var targetType = underlyingType ?? propertyType;

            if (value == null)
            {
                if (isNullable || !targetType.IsValueType)
                {
                    return Expression.Constant(null, propertyType);
                }
                return null;
            }

            object? parsedValue = null;

            if (targetType.IsEnum)
            {
                if (Enum.TryParse(targetType, value, ignoreCase: true, out var enumResult))
                {
                    parsedValue = enumResult;
                }
                else
                {
                    var enumUnderlyingType = Enum.GetUnderlyingType(targetType);
                    var numericValue = Convert.ChangeType(value, enumUnderlyingType, CultureInfo.InvariantCulture);
                    parsedValue = Enum.ToObject(targetType, numericValue);
                }

                return Expression.Constant(parsedValue, propertyType);
            }

            var typeCode = Type.GetTypeCode(targetType);
            switch (typeCode)
            {
                case TypeCode.Boolean:
                    parsedValue = XBooleanConverter.Parse(value);
                    break;
                case TypeCode.Byte:
                    parsedValue = (byte)XNumberConverter.ParseInt(value);
                    break;
                case TypeCode.SByte:
                    parsedValue = (sbyte)XNumberConverter.ParseInt(value);
                    break;
                case TypeCode.Int16:
                    parsedValue = (short)XNumberConverter.ParseInt(value);
                    break;
                case TypeCode.UInt16:
                    parsedValue = (ushort)XNumberConverter.ParseInt(value);
                    break;
                case TypeCode.Int32:
                    parsedValue = XNumberConverter.ParseInt(value);
                    break;
                case TypeCode.UInt32:
                    parsedValue = (uint)XNumberConverter.ParseLong(value);
                    break;
                case TypeCode.Int64:
                    parsedValue = XNumberConverter.ParseLong(value);
                    break;
                case TypeCode.UInt64:
                    parsedValue = ulong.Parse(value, CultureInfo.InvariantCulture);
                    break;
                case TypeCode.Single:
                    parsedValue = XNumberConverter.ParseSingle(value);
                    break;
                case TypeCode.Double:
                    parsedValue = XNumberConverter.ParseDouble(value);
                    break;
                case TypeCode.Decimal:
                    parsedValue = XNumberConverter.ParseDecimal(value);
                    break;
                case TypeCode.String:
                    parsedValue = value;
                    break;
                case TypeCode.DateTime:
                    parsedValue = XDateTimeConverter.Parse(value).ToUniversalTime();
                    break;
            }

            if (parsedValue != null)
            {
                return Expression.Constant(parsedValue, propertyType);
            }

            if (targetType == typeof(Guid) && Guid.TryParse(value, out var guid))
            {
                return Expression.Constant(guid, propertyType);
            }

            if (targetType == typeof(DateTimeOffset) && DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var dto))
            {
                return Expression.Constant(dto.ToUniversalTime(), propertyType);
            }

            if (targetType == typeof(DateOnly) && DateOnly.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateOnly))
            {
                return Expression.Constant(dateOnly, propertyType);
            }

            if (targetType == typeof(TimeOnly) && TimeOnly.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var timeOnly))
            {
                return Expression.Constant(timeOnly, propertyType);
            }

            return null;
        }
        #endregion
    }
    /**@}*/
}
