using System;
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
    /// Класс для представления параметра, значение которого представляет собой базовый объект.
    /// </summary>
    [Serializable]
    public class CParameterObject : ParameterItem<object>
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
            get { return TParameterValueType.Object; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public CParameterObject()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="value">Значение параметра.</param>
        public CParameterObject(string parameterName, object? value)
            : base(parameterName)
        {
            _value = value;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="id">Идентификатор параметра.</param>
        /// <param name="value">Значение параметра.</param>
        public CParameterObject(long id, object? value)
            : base(id)
        {
            _value = value;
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

            WriteObjectValueToJson(writer, _value);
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
                if (!isArray)
                {
                    writer.WriteStartObject();
                    WriteToJson(writer, isArray: false);
                    writer.WriteEndObject();
                }
                else
                {
                    WriteToJson(writer, isArray: true);
                }
            }

            memoryStream.Position = 0;
            using var reader = new StreamReader(memoryStream);
            streamWriter.Write(reader.ReadToEnd());
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Запись произвольного объекта в <see cref="Utf8JsonWriter"/>.
        /// </summary>
        /// <param name="writer">Средство записи JSON.</param>
        /// <param name="value">Значение объекта.</param>
        private static void WriteObjectValueToJson(Utf8JsonWriter writer, object? value)
        {
            switch (value)
            {
                case null:
                    writer.WriteNullValue();
                    break;
                case CParameters parameters:
                    parameters.WriteToJson(writer, isArray: true);
                    break;
                case IParameterItem parameterItem:
                    writer.WriteStartObject();
                    writer.WriteString(nameof(IParameterItem.Name), parameterItem.Name);
                    writer.WritePropertyName(nameof(IParameterItem.Value));
                    WriteObjectValueToJson(writer, parameterItem.Value);
                    writer.WriteEndObject();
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
