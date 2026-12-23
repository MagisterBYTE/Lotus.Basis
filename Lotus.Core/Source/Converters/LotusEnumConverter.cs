using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Lotus.Core
{
    /** \addtogroup CoreConverters
    *@{*/
    /// <summary>
    /// Статический класс реализующий конвертацию в тип перечисления.
    /// </summary>
    public static class XEnumConverter
    {
        /// <summary>
        /// Преобразование в объект указанного типа перечисления строкового значения.
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="value">Значение.</param>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <returns>Объект перечисления.</returns>
        public static TEnum ToEnum<TEnum>(string? value, TEnum defaultValue = default) where TEnum : struct, Enum
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return defaultValue;
            }

            if (Enum.TryParse<TEnum>(value.AsSpan().Trim(), true, out var result))
            {
                return result;
            }

            return defaultValue;
        }

        /// <summary>
        /// Преобразование в объект указанного типа перечисления целочисленного значения.
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="value">Значение.</param>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <returns>Объект перечисления.</returns>
        public static TEnum ToEnum<TEnum>(int value, TEnum defaultValue = default) where TEnum : struct, Enum
        {
            try
            {
                return (TEnum)Enum.ToObject(typeof(TEnum), value);
            }
            catch
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// Преобразование в объект указанного типа перечисления обобщенного значения.
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="value">Значение.</param>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <returns>Объект перечисления.</returns>
        public static TEnum ToEnum<TEnum>(object? value, TEnum defaultValue = default) where TEnum : struct, Enum
        {
            if (value == null)
            {
                return defaultValue;
            }

            if (value is TEnum enumValue)
            {
                return enumValue;
            }

            if (value is string stringValue)
            {
                return ToEnum(stringValue, defaultValue);
            }

            try
            {
                return (TEnum)Enum.ToObject(typeof(TEnum), value);
            }
            catch
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// Преобразование в объект перечисления обобщенного значения.
        /// </summary>
        /// <param name="enumType">Тип перечисления.</param>
        /// <param name="value">Значение.</param>
        /// <returns>Объект перечисления.</returns>
        public static Enum? ToEnumOfType(
            [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] Type enumType,
            object? value)
        {
            if (enumType == null || !enumType.IsEnum)
            {
                return null;
            }

            if (value == null)
            {
                return Enum.ToObject(enumType, 0) as Enum;
            }

            if (value is Enum enumVal && enumVal.GetType() == enumType)
            {
                return enumVal;
            }

            if (value is string stringValue)
            {
                if (Enum.TryParse(enumType, stringValue.Trim(), true, out var parsed))
                {
                    return parsed as Enum;
                }
                return Enum.ToObject(enumType, 0) as Enum;
            }

            try
            {
                return Enum.ToObject(enumType, value) as Enum;
            }
            catch
            {
                return Enum.ToObject(enumType, 0) as Enum;
            }
        }

        /// <summary>
        /// Попытка преобразования в объект указанного типа перечисления обобщенного значения.
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="value">Значение.</param>
        /// <param name="result">Объект перечисления.</param>
        /// <returns>Статус успешности преобразования.</returns>
        public static bool TryToEnum<TEnum>(object? value, out TEnum result) where TEnum : struct, Enum
        {
            if (value == null)
            {
                result = default;
                return false;
            }

            if (value is TEnum enumValue)
            {
                result = enumValue;
                return true;
            }

            if (value is string stringValue)
            {
                return Enum.TryParse(stringValue.AsSpan().Trim(), true, out result);
            }

            try
            {
                result = (TEnum)Enum.ToObject(typeof(TEnum), value);
                return true;
            }
            catch
            {
                result = default;
                return false;
            }
        }

        /// <summary>
        /// Преобразование из строки в массив значений перечисления указанного типа.
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="valueEnum">Строка со значениями перечисления, разделёнными указанным сепаратором.</param>
        /// <param name="separator">Сепаратор для разделения значений.</param>
        /// <returns>Массив значений перечисления или пустой массив в случае ошибки.</returns>
        public static TEnum[] ToSplitEnums<TEnum>(string? valueEnum, string separator = ",") where TEnum : struct, Enum
        {
            if (string.IsNullOrWhiteSpace(valueEnum))
            {
                return [];
            }

            var valueEnums = valueEnum.Split(separator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (valueEnums.Length == 0)
            {
                return [];
            }

            var enums = new List<TEnum>(valueEnums.Length);
            foreach (var item in valueEnums)
            {
                if (Enum.TryParse<TEnum>(item, true, out var enumVal))
                {
                    enums.Add(enumVal);
                }
            }

            return [.. enums];
        }
    }
    /**@}*/
}
