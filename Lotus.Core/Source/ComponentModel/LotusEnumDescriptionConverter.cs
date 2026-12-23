using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;

namespace Lotus.Core
{
    /** \addtogroup CoreComponentModel
    *@{*/
    /// <summary>
    /// Кроссплатформенный преобразователь типов для перечислений, использующий атрибут <see cref="DescriptionAttribute"/>
    /// для отображения понятных пользователю имен в интерфейсе.
    /// </summary>
    /// <typeparam name="TEnum">Тип перечисления.</typeparam>
    public class EnumDescriptionConverter<TEnum> : EnumConverter where TEnum : struct, Enum
    {
        #region Inner types
        private readonly record struct EnumEntry(TEnum Value, string Name, string Description);
        #endregion

        #region Static fields
        private static readonly EnumEntry[] _entries = BuildEntries();
        private static readonly Dictionary<TEnum, string> _valueToDescription = _entries.ToDictionary(e => e.Value, e => e.Description);
        private static readonly Dictionary<string, TEnum> _textToValue = BuildTextLookup(_entries);
        private static readonly StandardValuesCollection _standardValues = new(_entries.Select(e => e.Value).ToArray());
        #endregion

        #region Static methods
        /// <summary>
        /// Построение массива записей перечисления.
        /// </summary>
        /// <returns>Массив записей перечисления.</returns>
        private static EnumEntry[] BuildEntries()
        {
            var fields = typeof(TEnum).GetFields(BindingFlags.Public | BindingFlags.Static);
            var list = new List<EnumEntry>(fields.Length);

            foreach (var field in fields)
            {
                if (field.GetValue(null) is TEnum enumVal)
                {
                    var descAttr = field.GetCustomAttribute<DescriptionAttribute>();
                    var description = !string.IsNullOrEmpty(descAttr?.Description)
                        ? descAttr.Description
                        : field.Name;

                    list.Add(new EnumEntry(enumVal, field.Name, description));
                }
            }

            return list.ToArray();
        }

        /// <summary>
        /// Построение словаря текстовых значений перечисления.
        /// </summary>
        /// <param name="entries">Массив записей перечисления.</param>
        /// <returns>Словарь текстовых значений перечисления.</returns>
        private static Dictionary<string, TEnum> BuildTextLookup(EnumEntry[] entries)
        {
            var dict = new Dictionary<string, TEnum>(StringComparer.OrdinalIgnoreCase);
            foreach (var entry in entries)
            {
                dict[entry.Description] = entry.Value;
                if (!dict.ContainsKey(entry.Name))
                {
                    dict[entry.Name] = entry.Value;
                }
            }
            return dict;
        }
        #endregion

        #region Constructor
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="EnumDescriptionConverter{TEnum}"/>.
        /// </summary>
        public EnumDescriptionConverter()
            : base(typeof(TEnum))
        {
        }
        #endregion

        #region Override properties
        /// <inheritdoc />
        public override bool GetStandardValuesSupported(ITypeDescriptorContext? context) => true;

        /// <inheritdoc />
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext? context) => true;
        #endregion

        #region Override methods
        /// <inheritdoc />
        public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext? context)
        {
            return _standardValues;
        }

        /// <inheritdoc />
        public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        {
            return sourceType == typeof(string)
                || sourceType == typeof(TEnum)
                || base.CanConvertFrom(context, sourceType);
        }

        /// <inheritdoc />
        public override bool CanConvertTo(ITypeDescriptorContext? context, [NotNullWhen(true)] Type? destinationType)
        {
            return destinationType == typeof(string)
                || destinationType == typeof(TEnum)
                || base.CanConvertTo(context, destinationType);
        }

        /// <inheritdoc />
        public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destinationType)
        {
            if (value is TEnum enumValue)
            {
                if (destinationType == typeof(string))
                {
                    return _valueToDescription.TryGetValue(enumValue, out var desc)
                        ? desc
                        : enumValue.ToString();
                }

                if (destinationType == typeof(TEnum))
                {
                    return enumValue;
                }
            }

            return base.ConvertTo(context, culture, value, destinationType);
        }

        /// <inheritdoc />
        public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
        {
            if (value is TEnum enumValue)
            {
                return enumValue;
            }

            if (value is string strValue)
            {
                var trimmed = strValue.Trim();
                if (_textToValue.TryGetValue(trimmed, out var matched))
                {
                    return matched;
                }
            }

            return base.ConvertFrom(context, culture, value);
        }
        #endregion
    }
    /**@}*/
}
