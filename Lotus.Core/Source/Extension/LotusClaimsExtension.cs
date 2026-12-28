using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Security.Claims;

namespace Lotus.Core
{
    /** \addtogroup CoreExtension
    *@{*/
    /// <summary>
    /// Статический класс, реализующий методы расширения для работы с утверждениями (<see cref="Claim"/>).
    /// Оптимизирован под .NET 10.
    /// </summary>
    public static class XClaimsExtension
    {
        #region IEnumerable<Claim> methods
        /// <summary>
        /// Поиск и получение первого значения утверждения с указанным типом.
        /// </summary>
        /// <param name="claims">Список утверждений.</param>
        /// <param name="claimType">Тип утверждения.</param>
        /// <returns>Значение первого найденного утверждения или <see langword="null"/>, если утверждение не найдено.</returns>
        public static string? FindFirstValue(this IEnumerable<Claim> claims, string claimType)
        {
            ArgumentNullException.ThrowIfNull(claims);
            ArgumentNullException.ThrowIfNull(claimType);

            foreach (var item in claims)
            {
                if (string.Equals(item.Type, claimType, StringComparison.OrdinalIgnoreCase))
                {
                    return item.Value;
                }
            }

            return null;
        }

        /// <summary>
        /// Поиск и получение типизированного значения первого утверждения с указанным типом.
        /// </summary>
        /// <typeparam name="TValue">Целевой тип значения (поддерживаются примитивы, <see cref="Guid"/>, <see cref="DateTime"/>, <see cref="Enum"/> и типы с <see cref="TypeConverter"/>).</typeparam>
        /// <param name="claims">Список утверждений.</param>
        /// <param name="claimType">Тип утверждения.</param>
        /// <param name="defaultValue">Значение по умолчанию, если утверждение не найдено или не удалось преобразовать.</param>
        /// <returns>Преобразованное значение утверждения или <paramref name="defaultValue"/>.</returns>
        public static TValue FindFirstValue<TValue>(this IEnumerable<Claim> claims, string claimType, TValue defaultValue = default!)
        {
            var rawValue = claims.FindFirstValue(claimType);
            if (!string.IsNullOrWhiteSpace(rawValue) && TryConvertValue(rawValue, out TValue result))
            {
                return result;
            }

            return defaultValue;
        }

        /// <summary>
        /// Попытка поиска и преобразования типизированного значения первого утверждения с указанным типом.
        /// </summary>
        /// <typeparam name="TValue">Целевой тип значения.</typeparam>
        /// <param name="claims">Список утверждений.</param>
        /// <param name="claimType">Тип утверждения.</param>
        /// <param name="value">Преобразованное значение утверждения.</param>
        /// <returns><see langword="true"/>, если утверждение найдено и успешно преобразовано; иначе <see langword="false"/>.</returns>
        public static bool TryFindFirstValue<TValue>(this IEnumerable<Claim> claims, string claimType, [MaybeNullWhen(false)] out TValue value)
        {
            var rawValue = claims.FindFirstValue(claimType);
            if (!string.IsNullOrWhiteSpace(rawValue) && TryConvertValue(rawValue, out value))
            {
                return true;
            }

            value = default!;
            return false;
        }

        /// <summary>
        /// Поиск и получение всех значений утверждений с указанным типом.
        /// </summary>
        /// <param name="claims">Список утверждений.</param>
        /// <param name="claimType">Тип утверждения.</param>
        /// <returns>Перечисление значений всех найденных утверждений.</returns>
        public static IEnumerable<string> FindAllValues(this IEnumerable<Claim> claims, string claimType)
        {
            ArgumentNullException.ThrowIfNull(claims);
            ArgumentNullException.ThrowIfNull(claimType);

            return FindAllValuesIterator(claims, claimType);
        }

        /// <summary>
        /// Итератор для поиска всех значений утверждений с указанным типом.
        /// </summary>
        /// <param name="claims">Список утверждений.</param>
        /// <param name="claimType">Тип утверждения.</param>
        /// <returns>Перечисление значений всех найденных утверждений.</returns>
        private static IEnumerable<string> FindAllValuesIterator(IEnumerable<Claim> claims, string claimType)
        {
            foreach (var item in claims)
            {
                if (string.Equals(item.Type, claimType, StringComparison.OrdinalIgnoreCase))
                {
                    yield return item.Value;
                }
            }
        }

        /// <summary>
        /// Поиск и получение множества уникальных значений из первого утверждения с указанным типом, разделённых символом.
        /// </summary>
        /// <param name="claims">Список утверждений.</param>
        /// <param name="claimType">Тип утверждения.</param>
        /// <param name="separator">Символ-разделитель значений.</param>
        /// <returns>Множество уникальных значений (без учёта регистра).</returns>
        public static HashSet<string> FindFirstValueAsHashSet(this IEnumerable<Claim> claims,
            string claimType, char separator = ',')
        {
            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            AddSplitValues(result, claims.FindFirstValue(claimType), separator);
            return result;
        }

        /// <summary>
        /// Поиск и получение объединённого множества уникальных значений из всех утверждений с указанным типом
        /// (поддерживает как отдельные утверждения, так и значения, разделённые символом).
        /// </summary>
        /// <param name="claims">Список утверждений.</param>
        /// <param name="claimType">Тип утверждения.</param>
        /// <param name="separator">Символ-разделитель значений внутри одного утверждения.</param>
        /// <returns>Множество уникальных значений (без учёта регистра).</returns>
        public static HashSet<string> FindAllValuesAsHashSet(this IEnumerable<Claim> claims,
            string claimType, char separator = ',')
        {
            ArgumentNullException.ThrowIfNull(claims);
            ArgumentNullException.ThrowIfNull(claimType);

            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var item in claims)
            {
                if (string.Equals(item.Type, claimType, StringComparison.OrdinalIgnoreCase))
                {
                    AddSplitValues(result, item.Value, separator);
                }
            }

            return result;
        }
        #endregion

        #region ClaimsPrincipal methods
        /// <summary>
        /// Поиск и получение первого значения утверждения с указанным типом в объекте <see cref="ClaimsPrincipal"/>.
        /// </summary>
        /// <param name="principal">Объект пользователя.</param>
        /// <param name="claimType">Тип утверждения.</param>
        /// <returns>Значение первого найденного утверждения или <see langword="null"/>, если утверждение не найдено.</returns>
        public static string? FindFirstClaimValue(this ClaimsPrincipal principal, string claimType)
        {
            ArgumentNullException.ThrowIfNull(principal);
            return principal.Claims.FindFirstValue(claimType);
        }

        /// <summary>
        /// Поиск и получение типизированного значения первого утверждения с указанным типом в объекте <see cref="ClaimsPrincipal"/>.
        /// </summary>
        /// <typeparam name="TValue">Целевой тип значения.</typeparam>
        /// <param name="principal">Объект пользователя.</param>
        /// <param name="claimType">Тип утверждения.</param>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <returns>Преобразованное значение утверждения или <paramref name="defaultValue"/>.</returns>
        public static TValue FindFirstValue<TValue>(this ClaimsPrincipal principal, string claimType, TValue defaultValue = default!)
        {
            ArgumentNullException.ThrowIfNull(principal);
            return principal.Claims.FindFirstValue(claimType, defaultValue);
        }

        /// <summary>
        /// Попытка поиска и преобразования типизированного значения первого утверждения в объекте <see cref="ClaimsPrincipal"/>.
        /// </summary>
        /// <typeparam name="TValue">Целевой тип значения.</typeparam>
        /// <param name="principal">Объект пользователя.</param>
        /// <param name="claimType">Тип утверждения.</param>
        /// <param name="value">Преобразованное значение утверждения.</param>
        /// <returns><see langword="true"/>, если утверждение найдено и успешно преобразовано; иначе <see langword="false"/>.</returns>
        public static bool TryFindFirstValue<TValue>(this ClaimsPrincipal principal, string claimType, [MaybeNullWhen(false)] out TValue value)
        {
            ArgumentNullException.ThrowIfNull(principal);
            return principal.Claims.TryFindFirstValue(claimType, out value);
        }

        /// <summary>
        /// Поиск и получение всех значений утверждений с указанным типом в объекте <see cref="ClaimsPrincipal"/>.
        /// </summary>
        /// <param name="principal">Объект пользователя.</param>
        /// <param name="claimType">Тип утверждения.</param>
        /// <returns>Перечисление значений всех найденных утверждений.</returns>
        public static IEnumerable<string> FindAllValues(this ClaimsPrincipal principal, string claimType)
        {
            ArgumentNullException.ThrowIfNull(principal);
            return principal.Claims.FindAllValues(claimType);
        }

        /// <summary>
        /// Поиск и получение множества уникальных значений из первого утверждения с указанным типом в объекте <see cref="ClaimsPrincipal"/>.
        /// </summary>
        /// <param name="principal">Объект пользователя.</param>
        /// <param name="claimType">Тип утверждения.</param>
        /// <param name="separator">Символ-разделитель значений.</param>
        /// <returns>Множество уникальных значений (без учёта регистра).</returns>
        public static HashSet<string> FindFirstValueAsHashSet(this ClaimsPrincipal principal,
            string claimType, char separator = ',')
        {
            ArgumentNullException.ThrowIfNull(principal);
            return principal.Claims.FindFirstValueAsHashSet(claimType, separator);
        }

        /// <summary>
        /// Поиск и получение объединённого множества уникальных значений из всех утверждений с указанным типом в объекте <see cref="ClaimsPrincipal"/>.
        /// </summary>
        /// <param name="principal">Объект пользователя.</param>
        /// <param name="claimType">Тип утверждения.</param>
        /// <param name="separator">Символ-разделитель значений.</param>
        /// <returns>Множество уникальных значений (без учёта регистра).</returns>
        public static HashSet<string> FindAllValuesAsHashSet(this ClaimsPrincipal principal,
            string claimType, char separator = ',')
        {
            ArgumentNullException.ThrowIfNull(principal);
            return principal.Claims.FindAllValuesAsHashSet(claimType, separator);
        }
        #endregion

        #region Helper methods
        /// <summary>
        /// Добавление значений из строки, разделённых символом, в множество уникальных значений.
        /// </summary>
        /// <param name="target">Целевое множество значений.</param>
        /// <param name="rawValue">Исходная строка с разделенными значениями.</param>
        /// <param name="separator">Символ-разделитель значений.</param>
        private static void AddSplitValues(HashSet<string> target, string? rawValue, char separator)
        {
            if (rawValue is null)
            {
                return;
            }

            var lookup = target.GetAlternateLookup<ReadOnlySpan<char>>();
            foreach (var segment in rawValue.AsSpan().Split(separator))
            {
                var part = rawValue.AsSpan(segment).Trim();
                if (!part.IsEmpty && !lookup.Contains(part))
                {
                    target.Add(part.ToString());
                }
            }
        }

        /// <summary>
        /// Попытка преобразования строкового значения в типизированное значение.
        /// </summary>
        /// <typeparam name="TValue">Целевой тип значения.</typeparam>
        /// <param name="rawValue">Исходная строка с разделенными значениями.</param>
        /// <param name="value">Преобразованное значение утверждения.</param>
        /// <returns><see langword="true"/>, если преобразование успешно; иначе <see langword="false"/>.</returns>
        private static bool TryConvertValue<TValue>(string rawValue, out TValue value)
        {
            var targetType = typeof(TValue);
            var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;
            var span = rawValue.AsSpan().Trim();

            if (underlyingType == typeof(string))
            {
                value = (TValue)(object)rawValue;
                return true;
            }

            if (underlyingType.IsEnum)
            {
                if (Enum.TryParse(underlyingType, span, ignoreCase: true, out var enumResult))
                {
                    value = (TValue)enumResult!;
                    return true;
                }

                value = default!;
                return false;
            }

            if (underlyingType == typeof(Guid))
            {
                return TryAssign(Guid.TryParse(span, out var guidResult), guidResult, out value);
            }

            if (underlyingType == typeof(DateTime))
            {
                return TryAssign(
                    DateTime.TryParse(span, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var dateTimeResult),
                    dateTimeResult,
                    out value);
            }

            if (underlyingType == typeof(DateTimeOffset))
            {
                return TryAssign(
                    DateTimeOffset.TryParse(span, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var dateTimeOffsetResult),
                    dateTimeOffsetResult,
                    out value);
            }

            if (underlyingType == typeof(TimeSpan))
            {
                return TryAssign(TimeSpan.TryParse(span, CultureInfo.InvariantCulture, out var timeSpanResult), timeSpanResult, out value);
            }

            if (underlyingType == typeof(DateOnly))
            {
                return TryAssign(DateOnly.TryParse(span, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dateOnlyResult), dateOnlyResult, out value);
            }

            if (underlyingType == typeof(TimeOnly))
            {
                return TryAssign(TimeOnly.TryParse(span, CultureInfo.InvariantCulture, DateTimeStyles.None, out var timeOnlyResult), timeOnlyResult, out value);
            }

            switch (Type.GetTypeCode(underlyingType))
            {
                case TypeCode.Boolean:
                    return TryAssign(bool.TryParse(span, out var booleanResult), booleanResult, out value);
                case TypeCode.Char:
                    if (span.Length == 1)
                    {
                        return TryAssign(true, span[0], out value);
                    }

                    value = default!;
                    return false;
                case TypeCode.SByte:
                    return TryAssign(sbyte.TryParse(span, NumberStyles.Integer, CultureInfo.InvariantCulture, out var sbyteResult), sbyteResult, out value);
                case TypeCode.Byte:
                    return TryAssign(byte.TryParse(span, NumberStyles.Integer, CultureInfo.InvariantCulture, out var byteResult), byteResult, out value);
                case TypeCode.Int16:
                    return TryAssign(short.TryParse(span, NumberStyles.Integer, CultureInfo.InvariantCulture, out var int16Result), int16Result, out value);
                case TypeCode.UInt16:
                    return TryAssign(ushort.TryParse(span, NumberStyles.Integer, CultureInfo.InvariantCulture, out var uint16Result), uint16Result, out value);
                case TypeCode.Int32:
                    return TryAssign(int.TryParse(span, NumberStyles.Integer, CultureInfo.InvariantCulture, out var int32Result), int32Result, out value);
                case TypeCode.UInt32:
                    return TryAssign(uint.TryParse(span, NumberStyles.Integer, CultureInfo.InvariantCulture, out var uint32Result), uint32Result, out value);
                case TypeCode.Int64:
                    return TryAssign(long.TryParse(span, NumberStyles.Integer, CultureInfo.InvariantCulture, out var int64Result), int64Result, out value);
                case TypeCode.UInt64:
                    return TryAssign(ulong.TryParse(span, NumberStyles.Integer, CultureInfo.InvariantCulture, out var uint64Result), uint64Result, out value);
                case TypeCode.Single:
                    return TryAssign(float.TryParse(span, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var singleResult), singleResult, out value);
                case TypeCode.Double:
                    return TryAssign(double.TryParse(span, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var doubleResult), doubleResult, out value);
                case TypeCode.Decimal:
                    return TryAssign(decimal.TryParse(span, NumberStyles.Number, CultureInfo.InvariantCulture, out var decimalResult), decimalResult, out value);
            }

            try
            {
                var converter = TypeDescriptor.GetConverter(underlyingType);
                if (converter.CanConvertFrom(typeof(string)))
                {
                    var converted = converter.ConvertFromInvariantString(span.ToString());
                    if (converted is not null)
                    {
                        value = (TValue)converted;
                        return true;
                    }
                }
            }
            catch
            {
                // Игнорируем ошибки парсинга
            }

            value = default!;
            return false;
        }

        /// <summary>
        /// Попытка присвоения значения из парсинга.
        /// </summary>
        /// <typeparam name="TValue">Целевой тип значения.</typeparam>
        /// <typeparam name="TParsed">Тип парсинга.</typeparam>
        /// <param name="parsed">Результат парсинга.</param>
        /// <param name="parsedValue">Значение парсинга.</param>
        /// <param name="value">Преобразованное значение утверждения.</param>
        /// <returns><see langword="true"/>, если присвоение успешно; иначе <see langword="false"/>.</returns>
        private static bool TryAssign<TValue, TParsed>(bool parsed, TParsed parsedValue, out TValue value)
            where TParsed : struct
        {
            if (parsed)
            {
                value = (TValue)(object)parsedValue;
                return true;
            }

            value = default!;
            return false;
        }
        #endregion
    }
    /**@}*/
}
