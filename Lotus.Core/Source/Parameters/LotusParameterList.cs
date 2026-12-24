using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Xml.Serialization;

namespace Lotus.Core
{
    /** \addtogroup CoreParameters
     * @{
     */
    /// <summary>
    /// Класс для представления параметра, значение которого представляет собой список указанного типа.
    /// </summary>
    /// <typeparam name="TType">Тип элемента списка.</typeparam>
    [Serializable]
    public class CParameterList<TType> : ParameterItem<ListArray<TType>>
    {
        #region Properties
        //
        // Основные параметры.
        //
        /// <summary>
        /// Тип данных значения.
        /// </summary>
        [XmlAttribute]
        public override TParameterValueType ValueType
        {
            get { return TParameterValueType.List; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public CParameterList()
        {
            _value = [];
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="items">Список элементов.</param>
        public CParameterList(string parameterName, params TType[] items)
            : base(parameterName)
        {
            _value = items != null && items.Length > 0 ? new ListArray<TType>(items) : [];
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="id">Идентификатор параметра.</param>
        /// <param name="items">Список элементов.</param>
        public CParameterList(long id, params TType[] items)
            : base(id)
        {
            _value = items != null && items.Length > 0 ? new ListArray<TType>(items) : [];
        }
        #endregion

        #region Protected methods
        /// <summary>
        /// Глубокое клонирование списка элементов.
        /// </summary>
        /// <param name="value">Исходный список.</param>
        /// <returns>Копия списка.</returns>
        protected override ListArray<TType>? CloneValue(ListArray<TType>? value)
        {
            if (value == null) return null;

            var clonedList = new ListArray<TType>(value.Count);
            for (var i = 0; i < value.Count; i++)
            {
                var item = value[i];
                if (item is ICloneable cloneable)
                {
                    clonedList.Add((TType)cloneable.Clone());
                }
                else
                {
                    clonedList.Add(item);
                }
            }

            return clonedList;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Запись параметра в формате JSON через <see cref="Utf8JsonWriter"/>.
        /// </summary>
        /// <param name="writer">Средство записи JSON.</param>
        /// <param name="isArray">Статус элемента массива.</param>
        public override void WriteToJson(Utf8JsonWriter writer, bool isArray = false)
        {
            if (!isArray)
            {
                writer.WritePropertyName(Name);
            }

            if (_value == null)
            {
                writer.WriteNullValue();
                return;
            }

            writer.WriteStartArray();

            for (var i = 0; i < _value.Count; i++)
            {
                WriteElementToJson(writer, _value[i]);
            }

            writer.WriteEndArray();
        }

        /// <summary>
        /// Запись в строковый поток в формате Json.
        /// </summary>
        /// <param name="streamWriter">Строковый поток.</param>
        /// <param name="depth">Текущая глубина вложенности.</param>
        /// <param name="isArray">Статус массива.</param>
        public override void WriteToJson(StreamWriter streamWriter, int depth, bool isArray)
        {
            var options = new JsonWriterOptions { Indented = true };
            using var memoryStream = new MemoryStream();
            using (var writer = new Utf8JsonWriter(memoryStream, options))
            {
                writer.WriteStartObject();
                WriteToJson(writer, isArray: false);
                writer.WriteEndObject();
            }

            memoryStream.Position = 0;
            using var reader = new StreamReader(memoryStream);
            streamWriter.Write(reader.ReadToEnd());
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Запись отдельного элемента списка в <see cref="Utf8JsonWriter"/>.
        /// </summary>
        /// <param name="writer">Средство записи JSON.</param>
        /// <param name="item">Элемент списка.</param>
        private static void WriteElementToJson(Utf8JsonWriter writer, TType? item)
        {
            if (item == null)
            {
                writer.WriteNullValue();
                return;
            }

            switch (item)
            {
                case CParameters parameters:
                    parameters.WriteToJson(writer, isArray: true);
                    break;
                case CParameterList<TType> nestedList:
                    nestedList.WriteToJson(writer, isArray: true);
                    break;
                case IParameterItem parameterItem:
                    writer.WriteStartObject();
                    writer.WriteString(nameof(IParameterItem.Name), parameterItem.Name);
                    writer.WritePropertyName(nameof(IParameterItem.Value));
                    WriteElementObjectToJson(writer, parameterItem.Value);
                    writer.WriteEndObject();
                    break;
                default:
                    WriteElementObjectToJson(writer, item);
                    break;
            }
        }

        /// <summary>
        /// Запись произвольного значения элемента в <see cref="Utf8JsonWriter"/>.
        /// </summary>
        /// <param name="writer">Средство записи JSON.</param>
        /// <param name="value">Значение.</param>
        private static void WriteElementObjectToJson(Utf8JsonWriter writer, object? value)
        {
            switch (value)
            {
                case null:
                    writer.WriteNullValue();
                    break;
                case bool boolVal:
                    writer.WriteBooleanValue(boolVal);
                    break;
                case byte byteVal:
                    writer.WriteNumberValue(byteVal);
                    break;
                case sbyte sbyteVal:
                    writer.WriteNumberValue(sbyteVal);
                    break;
                case short shortVal:
                    writer.WriteNumberValue(shortVal);
                    break;
                case ushort ushortVal:
                    writer.WriteNumberValue(ushortVal);
                    break;
                case int intVal:
                    writer.WriteNumberValue(intVal);
                    break;
                case uint uintVal:
                    writer.WriteNumberValue(uintVal);
                    break;
                case long longVal:
                    writer.WriteNumberValue(longVal);
                    break;
                case ulong ulongVal:
                    writer.WriteNumberValue(ulongVal);
                    break;
                case float floatVal:
                    writer.WriteNumberValue(floatVal);
                    break;
                case double doubleVal:
                    writer.WriteNumberValue(doubleVal);
                    break;
                case decimal decimalVal:
                    writer.WriteNumberValue(decimalVal);
                    break;
                case DateTime dateTimeVal:
                    writer.WriteStringValue(dateTimeVal);
                    break;
                case DateTimeOffset dateTimeOffsetVal:
                    writer.WriteStringValue(dateTimeOffsetVal);
                    break;
                case Guid guidVal:
                    writer.WriteStringValue(guidVal);
                    break;
                case Enum enumVal:
                    writer.WriteStringValue(enumVal.ToString());
                    break;
                case string strVal:
                    writer.WriteStringValue(strVal);
                    break;
                default:
                    writer.WriteStringValue(Convert.ToString(value, CultureInfo.InvariantCulture));
                    break;
            }
        }
        #endregion
    }
    /**@}*/
}
