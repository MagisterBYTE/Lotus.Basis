using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;

namespace Lotus.Core
{
    /** \addtogroup CoreExtension
    *@{*/
    /// <summary>
    /// Статический класс, реализующий методы расширения потоков чтения и записи XML данных для сериализации
    /// базовых классов платформы .NET в XML формат.
    /// </summary>
    public static class XXmlStreamExtension
    {
        #region Write methods
        /// <summary>
        /// Запись строкового значения в формат атрибутов.
        /// </summary>
        /// <param name="xmlWriter">Средство записи данных в формат XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="value">Строковое значение.</param>
        public static void WriteStringToAttribute(this XmlWriter xmlWriter, string name, string? value)
        {
            ArgumentNullException.ThrowIfNull(xmlWriter);
            ArgumentNullException.ThrowIfNull(name);

            xmlWriter.WriteAttributeString(name, value ?? string.Empty);
        }

        /// <summary>
        /// Запись логического значения в формат атрибутов (в стандарте XML: <c>true</c>/<c>false</c>).
        /// </summary>
        /// <param name="xmlWriter">Средство записи данных в формат XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="value">Логическое значение.</param>
        public static void WriteBooleanToAttribute(this XmlWriter xmlWriter, string name, bool value)
        {
            ArgumentNullException.ThrowIfNull(xmlWriter);
            ArgumentNullException.ThrowIfNull(name);

            xmlWriter.WriteAttributeString(name, XmlConvert.ToString(value));
        }

        /// <summary>
        /// Запись целочисленного значения в формат атрибутов.
        /// </summary>
        /// <param name="xmlWriter">Средство записи данных в формат XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="value">Целочисленное значение.</param>
        public static void WriteIntegerToAttribute(this XmlWriter xmlWriter, string name, int value)
        {
            ArgumentNullException.ThrowIfNull(xmlWriter);
            ArgumentNullException.ThrowIfNull(name);

            xmlWriter.WriteAttributeString(name, value.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Запись длинного целочисленного значения в формат атрибутов.
        /// </summary>
        /// <param name="xmlWriter">Средство записи данных в формат XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="value">Целочисленное значение.</param>
        public static void WriteLongToAttribute(this XmlWriter xmlWriter, string name, long value)
        {
            ArgumentNullException.ThrowIfNull(xmlWriter);
            ArgumentNullException.ThrowIfNull(name);

            xmlWriter.WriteAttributeString(name, value.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Запись вещественного значения одинарной точности в формат атрибутов (инвариантная культура).
        /// </summary>
        /// <param name="xmlWriter">Средство записи данных в формат XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="value">Вещественное значение.</param>
        public static void WriteSingleToAttribute(this XmlWriter xmlWriter, string name, float value)
        {
            ArgumentNullException.ThrowIfNull(xmlWriter);
            ArgumentNullException.ThrowIfNull(name);

            xmlWriter.WriteAttributeString(name, value.ToString("R", CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Запись вещественного значения двойной точности в формат атрибутов (инвариантная культура).
        /// </summary>
        /// <param name="xmlWriter">Средство записи данных в формат XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="value">Вещественное значение.</param>
        public static void WriteDoubleToAttribute(this XmlWriter xmlWriter, string name, double value)
        {
            ArgumentNullException.ThrowIfNull(xmlWriter);
            ArgumentNullException.ThrowIfNull(name);

            xmlWriter.WriteAttributeString(name, value.ToString("R", CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Запись списка целых значений в формат атрибутов через запятую.
        /// </summary>
        /// <param name="xmlWriter">Средство записи данных в формат XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="integers">Список целых значений.</param>
        /// <param name="itemsPerLine">Количество элементов на одну строку (0 — в одну строку).</param>
        public static void WriteIntegerListToAttribute(this XmlWriter xmlWriter, string name, IList<int>? integers, int itemsPerLine = 10)
        {
            ArgumentNullException.ThrowIfNull(xmlWriter);
            ArgumentNullException.ThrowIfNull(name);

            if (integers == null || integers.Count == 0)
            {
                return;
            }

            var sb = new StringBuilder(integers.Count * 6);
            for (var i = 0; i < integers.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append(',');
                    if (itemsPerLine > 0 && i % itemsPerLine == 0)
                    {
                        sb.Append('\n');
                    }
                }

                sb.Append(integers[i].ToString(CultureInfo.InvariantCulture));
            }

            xmlWriter.WriteAttributeString(name, sb.ToString());
        }

        /// <summary>
        /// Запись списка вещественных значений одинарной точности в формат атрибутов через запятую.
        /// </summary>
        /// <param name="xmlWriter">Средство записи данных в формат XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="floats">Список вещественных значений.</param>
        /// <param name="itemsPerLine">Количество элементов на одну строку (0 — в одну строку).</param>
        public static void WriteSingleListToAttribute(this XmlWriter xmlWriter, string name, IList<float>? floats, int itemsPerLine = 10)
        {
            ArgumentNullException.ThrowIfNull(xmlWriter);
            ArgumentNullException.ThrowIfNull(name);

            if (floats == null || floats.Count == 0)
            {
                return;
            }

            var sb = new StringBuilder(floats.Count * 8);
            for (var i = 0; i < floats.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append(',');
                    if (itemsPerLine > 0 && i % itemsPerLine == 0)
                    {
                        sb.Append('\n');
                    }
                }

                sb.Append(floats[i].ToString("R", CultureInfo.InvariantCulture));
            }

            xmlWriter.WriteAttributeString(name, sb.ToString());
        }

        /// <summary>
        /// Запись списка вещественных значений двойной точности в формат атрибутов через запятую.
        /// </summary>
        /// <param name="xmlWriter">Средство записи данных в формат XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="doubles">Список вещественных значений.</param>
        /// <param name="itemsPerLine">Количество элементов на одну строку (0 — в одну строку).</param>
        public static void WriteDoubleListToAttribute(this XmlWriter xmlWriter, string name, IList<double>? doubles, int itemsPerLine = 10)
        {
            ArgumentNullException.ThrowIfNull(xmlWriter);
            ArgumentNullException.ThrowIfNull(name);

            if (doubles == null || doubles.Count == 0)
            {
                return;
            }

            var sb = new StringBuilder(doubles.Count * 10);
            for (var i = 0; i < doubles.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append(',');
                    if (itemsPerLine > 0 && i % itemsPerLine == 0)
                    {
                        sb.Append('\n');
                    }
                }

                sb.Append(doubles[i].ToString("R", CultureInfo.InvariantCulture));
            }

            xmlWriter.WriteAttributeString(name, sb.ToString());
        }

        /// <summary>
        /// Запись значения перечисления в формат атрибутов.
        /// </summary>
        /// <param name="xmlWriter">Средство записи данных в формат XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="value">Перечисление.</param>
        public static void WriteEnumToAttribute<TEnum>(this XmlWriter xmlWriter, string name, TEnum value)
            where TEnum : struct, Enum
        {
            ArgumentNullException.ThrowIfNull(xmlWriter);
            ArgumentNullException.ThrowIfNull(name);

            xmlWriter.WriteAttributeString(name, value.ToString());
        }

        /// <summary>
        /// Запись даты-времени в формат атрибутов (ISO 8601 round-trip формат <c>"O"</c>).
        /// </summary>
        /// <param name="xmlWriter">Средство записи данных в формат XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="value">Дата-время.</param>
        public static void WriteDateTimeAttribute(this XmlWriter xmlWriter, string name, DateTime value)
        {
            ArgumentNullException.ThrowIfNull(xmlWriter);
            ArgumentNullException.ThrowIfNull(name);

            xmlWriter.WriteAttributeString(name, value.ToString("O", CultureInfo.InvariantCulture));
        }
        #endregion

        #region Read methods
        /// <summary>
        /// Проверка и при необходимости перемещение к следующему узлу типа <see cref="XmlNodeType.Element"/>.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <returns><see langword="true"/>, если элемент найден; иначе <see langword="false"/> (достигнут конец потока).</returns>
        public static bool MoveToNextElement(this XmlReader xmlReader)
        {
            ArgumentNullException.ThrowIfNull(xmlReader);

            if (xmlReader.NodeType == XmlNodeType.Element)
            {
                return true;
            }

            while (xmlReader.Read())
            {
                if (xmlReader.NodeType == XmlNodeType.Element)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Проверка и при необходимости перемещение к указанному элементу по имени.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="elementName">Имя элемента.</param>
        /// <returns><see langword="true"/>, если элемент найден; иначе <see langword="false"/>.</returns>
        public static bool MoveToElement(this XmlReader xmlReader, string elementName)
        {
            ArgumentNullException.ThrowIfNull(xmlReader);
            ArgumentNullException.ThrowIfNull(elementName);

            if (xmlReader.NodeType == XmlNodeType.Element &&
                string.Equals(xmlReader.Name, elementName, StringComparison.Ordinal))
            {
                return true;
            }

            return xmlReader.ReadToFollowing(elementName);
        }

        /// <summary>
        /// Чтение строкового значения из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию в случае отсутствия атрибута.</param>
        /// <returns>Строковое значение.</returns>
        public static string ReadStringFromAttribute(this XmlReader xmlReader, string name, string defaultValue = "")
        {
            ArgumentNullException.ThrowIfNull(xmlReader);
            ArgumentNullException.ThrowIfNull(name);

            return xmlReader.GetAttribute(name) ?? defaultValue;
        }

        /// <summary>
        /// Чтение логического значения из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию в случае отсутствия атрибута.</param>
        /// <returns>Логическое значение.</returns>
        public static bool ReadBooleanFromAttribute(this XmlReader xmlReader, string name, bool defaultValue = false)
        {
            ArgumentNullException.ThrowIfNull(xmlReader);
            ArgumentNullException.ThrowIfNull(name);

            var value = xmlReader.GetAttribute(name);
            return value != null ? XBooleanConverter.Parse(value, defaultValue) : defaultValue;
        }

        /// <summary>
        /// Чтение целочисленного значения из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию в случае отсутствия атрибута.</param>
        /// <returns>Целочисленное значение.</returns>
        public static int ReadIntegerFromAttribute(this XmlReader xmlReader, string name, int defaultValue = 0)
        {
            ArgumentNullException.ThrowIfNull(xmlReader);
            ArgumentNullException.ThrowIfNull(name);

            var value = xmlReader.GetAttribute(name);
            return value != null ? XNumberConverter.ParseInt(value, defaultValue) : defaultValue;
        }

        /// <summary>
        /// Чтение длинного целочисленного значения из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию в случае отсутствия атрибута.</param>
        /// <returns>Целочисленное значение.</returns>
        public static long ReadLongFromAttribute(this XmlReader xmlReader, string name, long defaultValue = -1)
        {
            ArgumentNullException.ThrowIfNull(xmlReader);
            ArgumentNullException.ThrowIfNull(name);

            var value = xmlReader.GetAttribute(name);
            return value != null ? XNumberConverter.ParseLong(value, defaultValue) : defaultValue;
        }

        /// <summary>
        /// Чтение вещественного значения одинарной точности из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию в случае отсутствия атрибута или ошибки разбора.</param>
        /// <returns>Вещественное значение.</returns>
        public static float ReadSingleFromAttribute(this XmlReader xmlReader, string name, float defaultValue = 0f)
        {
            ArgumentNullException.ThrowIfNull(xmlReader);
            ArgumentNullException.ThrowIfNull(name);

            var value = xmlReader.GetAttribute(name);
            return value != null ? XNumberConverter.ParseSingle(value, defaultValue) : defaultValue;
        }

        /// <summary>
        /// Чтение вещественного значения двойной точности из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию в случае отсутствия атрибута или ошибки разбора.</param>
        /// <returns>Вещественное значение.</returns>
        public static double ReadDoubleFromAttribute(this XmlReader xmlReader, string name, double defaultValue = 0d)
        {
            ArgumentNullException.ThrowIfNull(xmlReader);
            ArgumentNullException.ThrowIfNull(name);

            var value = xmlReader.GetAttribute(name);
            return value != null ? XNumberConverter.ParseDouble(value, defaultValue) : defaultValue;
        }

        /// <summary>
        /// Чтение массива целых значений из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <returns>Массив целых значений или <see langword="null"/>, если данные отсутствуют.</returns>
        public static int[]? ReadIntegersFromAttribute(this XmlReader xmlReader, string name)
        {
            ArgumentNullException.ThrowIfNull(xmlReader);
            ArgumentNullException.ThrowIfNull(name);

            var value = xmlReader.GetAttribute(name);
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            var values = value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (values.Length == 0)
            {
                return null;
            }

            var massive = new int[values.Length];
            for (var i = 0; i < values.Length; i++)
            {
                massive[i] = XNumberConverter.ParseInt(values[i]);
            }

            return massive;
        }

        /// <summary>
        /// Чтение массива вещественных значений одинарной точности из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <returns>Массив вещественных значений или <see langword="null"/>, если данные отсутствуют.</returns>
        public static float[]? ReadSinglesFromAttribute(this XmlReader xmlReader, string name)
        {
            ArgumentNullException.ThrowIfNull(xmlReader);
            ArgumentNullException.ThrowIfNull(name);

            var value = xmlReader.GetAttribute(name);
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            var values = value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (values.Length == 0)
            {
                return null;
            }

            var massive = new float[values.Length];
            for (var i = 0; i < values.Length; i++)
            {
                massive[i] = XNumberConverter.ParseSingle(values[i]);
            }

            return massive;
        }

        /// <summary>
        /// Чтение массива вещественных значений двойной точности из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <returns>Массив вещественных значений или <see langword="null"/>, если данные отсутствуют.</returns>
        public static double[]? ReadDoublesFromAttribute(this XmlReader xmlReader, string name)
        {
            ArgumentNullException.ThrowIfNull(xmlReader);
            ArgumentNullException.ThrowIfNull(name);

            var value = xmlReader.GetAttribute(name);
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            var values = value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (values.Length == 0)
            {
                return null;
            }

            var massive = new double[values.Length];
            for (var i = 0; i < values.Length; i++)
            {
                massive[i] = XNumberConverter.ParseDouble(values[i]);
            }

            return massive;
        }

        /// <summary>
        /// Чтение данных перечисления из формата атрибутов без выброса исключений при неверном значении.
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию в случае отсутствия или ошибки разбора атрибута.</param>
        /// <returns>Перечисление.</returns>
        public static TEnum ReadEnumFromAttribute<TEnum>(this XmlReader xmlReader, string name, TEnum defaultValue = default)
            where TEnum : struct, Enum
        {
            ArgumentNullException.ThrowIfNull(xmlReader);
            ArgumentNullException.ThrowIfNull(name);

            var value = xmlReader.GetAttribute(name);
            if (!string.IsNullOrWhiteSpace(value) && Enum.TryParse<TEnum>(value, ignoreCase: true, out var result))
            {
                return result;
            }

            return defaultValue;
        }

        /// <summary>
        /// Чтение данных даты-времени из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <returns>Дата-время (или <see cref="DateTime.Now"/>, если атрибут отсутствует).</returns>
        public static DateTime ReadDateTimeFromAttribute(this XmlReader xmlReader, string name)
        {
            return xmlReader.ReadDateTimeFromAttribute(name, DateTime.Now);
        }

        /// <summary>
        /// Чтение данных даты-времени из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию в случае отсутствия атрибута.</param>
        /// <returns>Дата-время.</returns>
        public static DateTime ReadDateTimeFromAttribute(this XmlReader xmlReader, string name, DateTime defaultValue)
        {
            ArgumentNullException.ThrowIfNull(xmlReader);
            ArgumentNullException.ThrowIfNull(name);

            var value = xmlReader.GetAttribute(name);
            if (!string.IsNullOrWhiteSpace(value))
            {
                if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var isoResult))
                {
                    return isoResult;
                }

                return XDateTimeConverter.Parse(value, defaultValue);
            }

            return defaultValue;
        }

        /// <summary>
        /// Чтение данных типа версии из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию в случае отсутствия или некорректного формата атрибута.</param>
        /// <returns>Версия или <see langword="null"/>.</returns>
        public static Version? ReadVersionFromAttribute(this XmlReader xmlReader, string name, Version? defaultValue = null)
        {
            ArgumentNullException.ThrowIfNull(xmlReader);
            ArgumentNullException.ThrowIfNull(name);

            var value = xmlReader.GetAttribute(name);
            if (!string.IsNullOrWhiteSpace(value) && Version.TryParse(value, out var version))
            {
                return version;
            }

            return defaultValue;
        }

        /// <summary>
        /// Чтение данных универсального идентификатора ресурса (<see cref="Uri"/>) из формата атрибутов.
        /// </summary>
        /// <param name="xmlReader">Средство чтения данных формата XML.</param>
        /// <param name="name">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию в случае отсутствия или некорректного URI.</param>
        /// <returns>Экземпляр <see cref="Uri"/> или <see langword="null"/>.</returns>
        public static Uri? ReadUriFromAttribute(this XmlReader xmlReader, string name, Uri? defaultValue = null)
        {
            ArgumentNullException.ThrowIfNull(xmlReader);
            ArgumentNullException.ThrowIfNull(name);

            var value = xmlReader.GetAttribute(name);
            if (!string.IsNullOrWhiteSpace(value) && Uri.TryCreate(value, UriKind.RelativeOrAbsolute, out var uri))
            {
                return uri;
            }

            return defaultValue;
        }
        #endregion
    }

    /// <summary>
    /// Статический класс, реализующий методы расширения объектной модели XML (<see cref="XmlNode"/>) для сериализации
    /// базовых классов платформы .NET в XML формат.
    /// </summary>
    public static class XXmlDocumentExtension
    {
        #region Private Helpers
        /// <summary>
        /// Поиск значения атрибута без учёта регистра имени (с приоритетом точного совпадения и без лишних аллокаций).
        /// </summary>
        /// <param name="node">Узел документа XML.</param>
        /// <param name="attributeName">Имя атрибута.</param>
        /// <returns>Значение атрибута или <see langword="null"/>.</returns>
        private static string? FindAttributeValue(XmlNode node, string attributeName)
        {
            var attributes = node.Attributes;
            if (attributes == null || attributes.Count == 0)
            {
                return null;
            }

            var exact = attributes[attributeName];
            if (exact != null)
            {
                return exact.Value;
            }

            for (var i = 0; i < attributes.Count; i++)
            {
                var attr = attributes[i];
                if (string.Equals(attr.Name, attributeName, StringComparison.OrdinalIgnoreCase))
                {
                    return attr.Value;
                }
            }

            return null;
        }
        #endregion

        #region Attribute methods
        /// <summary>
        /// Получение строкового значения атрибута по имени.
        /// </summary>
        /// <param name="node">Узел документа XML.</param>
        /// <param name="attributeName">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <returns>Значение атрибута.</returns>
        public static string GetAttributeValueFromName(this XmlNode node, string attributeName, string defaultValue = "")
        {
            ArgumentNullException.ThrowIfNull(node);
            ArgumentNullException.ThrowIfNull(attributeName);

            return FindAttributeValue(node, attributeName) ?? defaultValue;
        }

        /// <summary>
        /// Получение логического значения атрибута по имени.
        /// </summary>
        /// <param name="node">Узел документа XML.</param>
        /// <param name="attributeName">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <returns>Значение атрибута.</returns>
        public static bool GetAttributeValueFromNameAsBoolean(this XmlNode node, string attributeName, bool defaultValue = false)
        {
            ArgumentNullException.ThrowIfNull(node);
            ArgumentNullException.ThrowIfNull(attributeName);

            var value = FindAttributeValue(node, attributeName);
            return value != null ? XBooleanConverter.Parse(value, defaultValue) : defaultValue;
        }

        /// <summary>
        /// Получение целочисленного значения (<see cref="int"/>) атрибута по имени.
        /// </summary>
        /// <param name="node">Узел документа XML.</param>
        /// <param name="attributeName">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <returns>Значение атрибута.</returns>
        public static int GetAttributeValueFromNameAsInteger(this XmlNode node, string attributeName, int defaultValue = 0)
        {
            ArgumentNullException.ThrowIfNull(node);
            ArgumentNullException.ThrowIfNull(attributeName);

            var value = FindAttributeValue(node, attributeName);
            return value != null ? XNumberConverter.ParseInt(value, defaultValue) : defaultValue;
        }

        /// <summary>
        /// Получение длинного целочисленного значения (<see cref="long"/>) атрибута по имени.
        /// </summary>
        /// <param name="node">Узел документа XML.</param>
        /// <param name="attributeName">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <returns>Значение атрибута.</returns>
        public static long GetAttributeValueFromNameAsLong(this XmlNode node, string attributeName, long defaultValue = 0)
        {
            ArgumentNullException.ThrowIfNull(node);
            ArgumentNullException.ThrowIfNull(attributeName);

            var value = FindAttributeValue(node, attributeName);
            return value != null ? XNumberConverter.ParseLong(value, defaultValue) : defaultValue;
        }

        /// <summary>
        /// Получение вещественного значения (<see cref="float"/>) атрибута по имени.
        /// </summary>
        /// <param name="node">Узел документа XML.</param>
        /// <param name="attributeName">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <returns>Значение атрибута.</returns>
        public static float GetAttributeValueFromNameAsSingle(this XmlNode node, string attributeName, float defaultValue = 0f)
        {
            ArgumentNullException.ThrowIfNull(node);
            ArgumentNullException.ThrowIfNull(attributeName);

            var value = FindAttributeValue(node, attributeName);
            return value != null ? XNumberConverter.ParseSingle(value, defaultValue) : defaultValue;
        }

        /// <summary>
        /// Получение вещественного значения (<see cref="double"/>) атрибута по имени.
        /// </summary>
        /// <param name="node">Узел документа XML.</param>
        /// <param name="attributeName">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <returns>Значение атрибута.</returns>
        public static double GetAttributeValueFromNameAsDouble(this XmlNode node, string attributeName, double defaultValue = 0d)
        {
            ArgumentNullException.ThrowIfNull(node);
            ArgumentNullException.ThrowIfNull(attributeName);

            var value = FindAttributeValue(node, attributeName);
            return value != null ? XNumberConverter.ParseDouble(value, defaultValue) : defaultValue;
        }

        /// <summary>
        /// Получение десятичного значения (<see cref="decimal"/>) атрибута по имени.
        /// </summary>
        /// <param name="node">Узел документа XML.</param>
        /// <param name="attributeName">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <returns>Значение атрибута.</returns>
        public static decimal GetAttributeValueFromNameAsDecimal(this XmlNode node, string attributeName, decimal defaultValue = 0m)
        {
            ArgumentNullException.ThrowIfNull(node);
            ArgumentNullException.ThrowIfNull(attributeName);

            var value = FindAttributeValue(node, attributeName);
            return value != null ? XNumberConverter.ParseDecimal(value, defaultValue) : defaultValue;
        }

        /// <summary>
        /// Получение значения перечисления атрибута по имени без выброса исключений при ошибке разбора.
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="node">Узел документа XML.</param>
        /// <param name="attributeName">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <returns>Значение атрибута.</returns>
        public static TEnum GetAttributeValueFromNameAsEnum<TEnum>(this XmlNode node, string attributeName, TEnum defaultValue = default)
            where TEnum : struct, Enum
        {
            ArgumentNullException.ThrowIfNull(node);
            ArgumentNullException.ThrowIfNull(attributeName);

            var value = FindAttributeValue(node, attributeName);
            if (!string.IsNullOrWhiteSpace(value) && Enum.TryParse<TEnum>(value, ignoreCase: true, out var result))
            {
                return result;
            }

            return defaultValue;
        }

        /// <summary>
        /// Получение значения даты-времени атрибута по имени.
        /// </summary>
        /// <param name="node">Узел документа XML.</param>
        /// <param name="attributeName">Имя атрибута.</param>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <returns>Значение атрибута.</returns>
        public static DateTime GetAttributeValueFromNameAsDateTime(this XmlNode node, string attributeName, DateTime defaultValue = default)
        {
            ArgumentNullException.ThrowIfNull(node);
            ArgumentNullException.ThrowIfNull(attributeName);

            var value = FindAttributeValue(node, attributeName);
            if (!string.IsNullOrWhiteSpace(value))
            {
                if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var isoResult))
                {
                    return isoResult;
                }

                return XDateTimeConverter.Parse(value, defaultValue);
            }

            return defaultValue;
        }

        /// <summary>
        /// Получение значения атрибута <c>value</c> при совпадении атрибута <c>name</c> с <paramref name="attributeName"/>.
        /// </summary>
        /// <param name="node">Узел документа XML.</param>
        /// <param name="attributeName">Ожидаемое значение атрибута <c>name</c>.</param>
        /// <param name="defaultValue">Значение по умолчанию.</param>
        /// <returns>Значение атрибута <c>value</c> или <paramref name="defaultValue"/>.</returns>
        public static string GetAttributeValueFromDependentName(this XmlNode node, string attributeName, string defaultValue = "")
        {
            ArgumentNullException.ThrowIfNull(node);
            ArgumentNullException.ThrowIfNull(attributeName);

            var nameAttr = FindAttributeValue(node, "name");
            if (string.Equals(nameAttr, attributeName, StringComparison.Ordinal))
            {
                return FindAttributeValue(node, "value") ?? defaultValue;
            }

            return defaultValue;
        }
        #endregion
    }
    /**@}*/
}