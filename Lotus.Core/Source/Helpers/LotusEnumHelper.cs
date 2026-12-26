using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;

namespace Lotus.Core
{
    /** \addtogroup CoreHelpers
    *@{*/
    /// <summary>
    /// Статический класс реализующий дополнительные методы для работы с типом <see cref="Enum"/>.
    /// </summary>
    public static class XEnumHelper
    {
        /// <summary>
        /// Получение списка описания элементов перечисления.
        /// </summary>
        /// <remarks>
        /// Описание элемента перечисления отсутствует то используется его имя.
        /// </remarks>
        /// <param name="enumType">Тип перечисления.</param>
        /// <returns>Список описания элементов перечисления.</returns>
        public static List<string> GetDescriptions(Type enumType)
        {
            var values = new List<string>();
            foreach (var fi in enumType.GetFields())
            {
                if (Attribute.GetCustomAttribute(fi, typeof(DescriptionAttribute)) is DescriptionAttribute dna)
                {
                    values.Add(dna.Description);
                }
                else
                {
                    if (fi.Name != "value__")
                    {
                        values.Add(fi.Name);
                    }
                }
            }

            return values;
        }

        /// <summary>
        /// Получение описания либо имени указанного перечисления.
        /// </summary>
        /// <param name="enumType">Тип перечисления.</param>
        /// <param name="enumValue">Экземпляр перечисления.</param>
        /// <returns>Описание либо имя перечисления.</returns>
        public static string GetDescriptionOrName(Type enumType, Enum enumValue)
        {
            var fi = enumType.GetField(Enum.GetName(enumType, enumValue) ?? string.Empty);

            if (fi == null) return string.Empty;

            if (Attribute.GetCustomAttribute(fi, typeof(DescriptionAttribute)) is DescriptionAttribute dna)
            {
                return dna.Description;
            }
            else
            {
                return enumValue.ToString();
            }
        }

        /// <summary>
        /// Получение аббревиатуры либо имени указанного перечисления.
        /// </summary>
        /// <param name="enumType">Тип перечисления.</param>
        /// <param name="enumValue">Экземпляр перечисления.</param>
        /// <returns>Аббревиатура либо имя перечисления.</returns>
        public static string GetAbbreviationOrName(Type enumType, Enum enumValue)
        {
            var fi = enumType.GetField(Enum.GetName(enumType, enumValue) ?? string.Empty);

            if (fi == null) return string.Empty;

            if (Attribute.GetCustomAttribute(fi, typeof(LotusAbbreviationAttribute)) is LotusAbbreviationAttribute abbr)
            {
                return abbr.Name;
            }
            else
            {
                return enumValue.ToString();
            }
        }

        /// <summary>
        /// Конвертация описания или имени перечисления в объект перечисления.
        /// </summary>
        /// <param name="enumType">Тип перечисления.</param>
        /// <param name="value">Описание либо имя перечисления.</param>
        /// <returns>Экземпляр перечисления.</returns>
        public static Enum ConvertFromDescriptionOrName(Type enumType, string value)
        {
            foreach (var fi in enumType.GetFields())
            {
                if ((Attribute.GetCustomAttribute(fi, typeof(DescriptionAttribute)) is DescriptionAttribute dna) && (value == dna.Description))
                {
                    return (Enum)Enum.Parse(enumType, fi.Name);
                }
            }

            return (Enum)Enum.Parse(enumType, value);
        }

        /// <summary>
        /// Конвертация аббревиатуры или имени перечисления в объект перечисления.
        /// </summary>
        /// <param name="enumType">Тип перечисления.</param>
        /// <param name="value">Описание либо имя перечисления.</param>
        /// <returns>Экземпляр перечисления.</returns>
        public static Enum ConvertFromAbbreviationOrName(Type enumType, string value)
        {
            foreach (var fi in enumType.GetFields())
            {
                if ((Attribute.GetCustomAttribute(fi, typeof(LotusAbbreviationAttribute)) is LotusAbbreviationAttribute abbr) && (value == abbr.Name))
                {
                    return (Enum)Enum.Parse(enumType, fi.Name);
                }
            }

            return (Enum)Enum.Parse(enumType, value);
        }

    }
    /**@}*/
}