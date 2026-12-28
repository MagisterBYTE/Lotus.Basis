using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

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
        #region Static fields
        private static readonly StandardValuesCollection _standardValues = new(Enum.GetValues<TEnum>());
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
                    return enumValue.GetDescriptionOrName();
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

            if (value is string strValue
                && XEnumExtension.TryParseDescriptionOrName<TEnum>(strValue, out var matched))
            {
                return matched;
            }

            return base.ConvertFrom(context, culture, value);
        }
        #endregion
    }
    /**@}*/
}
