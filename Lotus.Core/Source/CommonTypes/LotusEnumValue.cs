using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Lotus.Core
{
    /** \addtogroup CoreCommonTypes
    *@{*/
    /// <summary>
    /// Класс-обертка для представления элемента перечисления как объекта с локализованным описанием.
    /// </summary>
    /// <typeparam name="TEnum">Тип перечисления.</typeparam>
    public class EnumValue<TEnum> : IEquatable<EnumValue<TEnum>>, IComparable<EnumValue<TEnum>>
        where TEnum : struct, Enum
    {
        #region Static fields
        private static readonly ConcurrentDictionary<string, IReadOnlyList<EnumValue<TEnum>>> _cacheByCulture = new();
        #endregion

        #region Static methods
        /// <summary>
        /// Получить кешированный список элементов перечисления с описанием из атрибута Description (с учетом текущей культуры).
        /// </summary>
        /// <returns>Неизменяемый список элементов перечисления.</returns>
        public static IReadOnlyList<EnumValue<TEnum>> GetEnumValuesByDescription()
        {
            return GetEnumValuesByDescription(CultureInfo.CurrentUICulture);
        }

        /// <summary>
        /// Получить кешированный список элементов перечисления с описанием из атрибута Description для указанной культуры.
        /// </summary>
        /// <param name="culture">Культура локализации.</param>
        /// <returns>Неизменяемый список элементов перечисления.</returns>
        public static IReadOnlyList<EnumValue<TEnum>> GetEnumValuesByDescription(CultureInfo culture)
        {
            ArgumentNullException.ThrowIfNull(culture);

            return _cacheByCulture.GetOrAdd(culture.Name, static _ =>
            {
                var values = Enum.GetValues<TEnum>();
                var list = new EnumValue<TEnum>[values.Length];

                for (var i = 0; i < values.Length; i++)
                {
                    var val = values[i];
                    list[i] = new EnumValue<TEnum>(val, XEnumHelper.GetDescriptionOrName(typeof(TEnum), val));
                }

                return list;
            });
        }

        /// <summary>
        /// Очистить кеш значений перечисления (например, при принудительной перезагрузке ресурсов локализации).
        /// </summary>
        public static void ClearCache()
        {
            _cacheByCulture.Clear();
        }
        #endregion

        #region Properties
        /// <summary>
        /// Значение перечисления.
        /// </summary>
        public TEnum Value { get; set; }

        /// <summary>
        /// Текстовое описание элемента перечисления.
        /// </summary>
        public string Text { get; set; } = string.Empty;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию (для привязки данных в UI и сериализации).
        /// </summary>
        public EnumValue()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект значением перечисления и автоматически получает его описание.
        /// </summary>
        /// <param name="value">Значение перечисления.</param>
        public EnumValue(TEnum value)
        {
            Value = value;
            Text = XEnumHelper.GetDescriptionOrName(typeof(TEnum), value);
        }

        /// <summary>
        /// Конструктор инициализирует объект указанными значением и текстом.
        /// </summary>
        /// <param name="value">Значение перечисления.</param>
        /// <param name="text">Текстовое описание.</param>
        public EnumValue(TEnum value, string text)
        {
            Value = value;
            Text = text ?? string.Empty;
        }
        #endregion

        #region Operators
        /// <summary>
        /// Неявное преобразование в значение перечисления <typeparamref name="TEnum"/>.
        /// </summary>
        /// <param name="item">Объект для преобразования.</param>
        /// <returns>Значение перечисления.</returns>
        public static implicit operator TEnum(EnumValue<TEnum> item)
        {
            ArgumentNullException.ThrowIfNull(item);
            return item.Value;
        }

        /// <summary>
        /// Явное преобразование из значения перечисления <typeparamref name="TEnum"/>.
        /// </summary>
        /// <param name="value">Значение перечисления.</param>
        /// <returns>Объект типа <see cref="EnumValue{TEnum}"/>.</returns>
        public static explicit operator EnumValue<TEnum>(TEnum value) => new(value);

        /// <summary>
        /// Проверяет равенство двух объектов.
        /// </summary>
        /// <param name="left">Левый объект для сравнения.</param>
        /// <param name="right">Правый объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public static bool operator ==(EnumValue<TEnum>? left, EnumValue<TEnum>? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left.Equals(right);
        }

        /// <summary>
        /// Проверяет неравенство двух объектов.
        /// </summary>
        /// <param name="left">Левый объект для сравнения.</param>
        /// <param name="right">Правый объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public static bool operator !=(EnumValue<TEnum>? left, EnumValue<TEnum>? right) => !(left == right);
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет равенство двух объектов.
        /// </summary>
        /// <param name="other">Объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public bool Equals(EnumValue<TEnum>? other)
        {
            if (other is null)
                return false;
            if (ReferenceEquals(this, other))
                return true;

            return EqualityComparer<TEnum>.Default.Equals(Value, other.Value);
        }

        /// <summary>
        /// Проверяет равенство двух объектов.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public override bool Equals(object? obj) => Equals(obj as EnumValue<TEnum>);

        /// <summary>
        /// Получает хэш-код объекта.
        /// </summary>
        /// <returns>Хэш-код объекта.</returns>
        public override int GetHashCode() => EqualityComparer<TEnum>.Default.GetHashCode(Value);

        /// <summary>
        /// Сравнивает два объекта.
        /// </summary>
        /// <param name="other">Объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public int CompareTo(EnumValue<TEnum>? other)
        {
            if (other is null)
                return 1;

            return Comparer<TEnum>.Default.Compare(Value, other.Value);
        }

        /// <summary>
        /// Преобразует объект в строку.
        /// </summary>
        /// <returns>Строковое представление объекта.</returns>
        public override string ToString() => string.IsNullOrEmpty(Text) ? Value.ToString() : Text;
        #endregion
    }
    /**@}*/
}