using System;
using System.IO;
using System.Text.Json;
using System.Xml.Serialization;

namespace Lotus.Core
{
    /** \addtogroup CoreParameters
     * @{
     */
    /// <summary>
    /// Класс для представления параметра, значение которого представляет собой логический тип.
    /// </summary>
    [Serializable]
    public class CParameterBool : ParameterItem<bool>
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
            get { return TParameterValueType.Boolean; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public CParameterBool()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="value">Значение параметра.</param>
        public CParameterBool(string parameterName, bool value)
            : base(parameterName)
        {
            _value = value;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="id">Идентификатор параметра.</param>
        /// <param name="value">Значение параметра.</param>
        public CParameterBool(long id, bool value)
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
            if (isArray)
            {
                writer.WriteBooleanValue(_value);
            }
            else
            {
                writer.WriteBoolean(Name, _value);
            }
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
    }

    /// <summary>
    /// Класс для представления параметра, значение которого представляет собой целый тип.
    /// </summary>
    [Serializable]
    public class CParameterInteger : ParameterItem<int>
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
            get { return TParameterValueType.Integer; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public CParameterInteger()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="value">Значение параметра.</param>
        public CParameterInteger(string parameterName, int value)
            : base(parameterName)
        {
            _value = value;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="id">Идентификатор параметра.</param>
        /// <param name="value">Значение параметра.</param>
        public CParameterInteger(long id, int value)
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
            if (isArray)
            {
                writer.WriteNumberValue(_value);
            }
            else
            {
                writer.WriteNumber(Name, _value);
            }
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
    }

    /// <summary>
    /// Класс для представления параметра, значение которого представляет собой вещественный тип.
    /// </summary>
    [Serializable]
    public class CParameterReal : ParameterItem<double>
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
            get { return TParameterValueType.Real; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public CParameterReal()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="value">Значение параметра.</param>
        public CParameterReal(string parameterName, double value)
            : base(parameterName)
        {
            _value = value;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="id">Идентификатор параметра.</param>
        /// <param name="value">Значение параметра.</param>
        public CParameterReal(long id, double value)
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
            if (isArray)
            {
                writer.WriteNumberValue(_value);
            }
            else
            {
                writer.WriteNumber(Name, _value);
            }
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
    }

    /// <summary>
    /// Класс для представления параметра, значение которого представляет собой тип даты-времени.
    /// </summary>
    [Serializable]
    public class CParameterDatetime : ParameterItem<DateTime>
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
            get { return TParameterValueType.DateTime; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public CParameterDatetime()
        {
            _value = DateTime.Now;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="value">Значение параметра.</param>
        public CParameterDatetime(string parameterName, DateTime value)
            : base(parameterName)
        {
            _value = value;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="id">Идентификатор параметра.</param>
        /// <param name="value">Значение параметра.</param>
        public CParameterDatetime(long id, DateTime value)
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
            if (isArray)
            {
                writer.WriteStringValue(_value);
            }
            else
            {
                writer.WriteString(Name, _value);
            }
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
    }

    /// <summary>
    /// Класс для представления параметра, значение которого представляет собой строковый тип.
    /// </summary>
    [Serializable]
    public class CParameterString : ParameterItem<string>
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
            get { return TParameterValueType.String; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public CParameterString()
        {
            _value = string.Empty;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="value">Значение параметра.</param>
        public CParameterString(string parameterName, string? value)
            : base(parameterName)
        {
            _value = value;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="id">Идентификатор параметра.</param>
        /// <param name="value">Значение параметра.</param>
        public CParameterString(long id, string? value)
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
            if (isArray)
            {
                writer.WriteStringValue(_value);
            }
            else
            {
                writer.WriteString(Name, _value);
            }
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
    }

    /// <summary>
    /// Класс для представления параметра, значение которого представляет собой тип перечисления.
    /// </summary>
    /// <typeparam name="TEnum">Тип перечисления.</typeparam>
    [Serializable]
    public class CParameterEnum<TEnum> : ParameterItem<TEnum> where TEnum : struct, Enum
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
            get { return TParameterValueType.Enum; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public CParameterEnum()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="value">Значение параметра.</param>
        public CParameterEnum(string parameterName, TEnum value)
            : base(parameterName)
        {
            _value = value;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="id">Идентификатор параметра.</param>
        /// <param name="value">Значение параметра.</param>
        public CParameterEnum(long id, TEnum value)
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
            var strValue = _value.ToString();
            if (isArray)
            {
                writer.WriteStringValue(strValue);
            }
            else
            {
                writer.WriteString(Name, strValue);
            }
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
    }
    /**@}*/
}
