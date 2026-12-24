using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Xml.Serialization;

namespace Lotus.Core
{
    /**
     * \defgroup CoreParameters Подсистема параметрических объектов
     * \ingroup Core
     * \brief Подсистема параметрических объектов обеспечивает представление и хранение информации в документоориентированном 
     * стиле.
     * \details Основной объект подсистемы — это параметрический объект, который хранит список записей в формате
     * имя=значение. При этом сама запись также может быть представлена в виде параметрического объекта. Это обеспечивает
     * представление иерархических структур данных.
     * @{
     */
    /// <summary>
    /// Определение допустимых типов значения для параметра.
    /// </summary>
    /// <remarks>
    /// Определение стандартных типов данных значения в контексте использования параметра.
    /// Типы значений спроектированы с учетом поддержки и реализации в современных документоориентированных СУБД.
    /// </remarks>
    public enum TParameterValueType
    {
        //
        // Основные типы данных.
        //
        /// <summary>
        /// Отсутствие определенного значения.
        /// </summary>
        Null,

        /// <summary>
        /// Логический тип.
        /// </summary>
        Boolean,

        /// <summary>
        /// Целый тип.
        /// </summary>
        Integer,

        /// <summary>
        /// Вещественный тип.
        /// </summary>
        Real,

        /// <summary>
        /// Тип даты-времени.
        /// </summary>
        DateTime,

        /// <summary>
        /// Строковый тип.
        /// </summary>
        String,

        /// <summary>
        /// Перечисление.
        /// </summary>
        Enum,

        /// <summary>
        /// Список объектов определённого типа.
        /// </summary>
        List,

        /// <summary>
        /// Базовый объект.
        /// </summary>
        Object,

        /// <summary>
        /// Список параметрических объектов.
        /// </summary>
        Parameters,

        //
        // Дополнительные типы данных.
        //
        /// <summary>
        /// Цвет.
        /// </summary>
        Color,

        /// <summary>
        /// Двухмерный объект данных.
        /// </summary>
        Vector2D,

        /// <summary>
        /// Трехмерный объект данных.
        /// </summary>
        Vector3D,

        /// <summary>
        /// Четырехмерный объект данных.
        /// </summary>
        Vector4D
    }

    /// <summary>
    /// Определение интерфейса для представления параметра — объекта, который содержит данные в формате имя=значение.
    /// </summary>
    public interface IParameterItem : ICloneable, ILotusNameable, ILotusIdentifierLong, ILotusOwnedObject, IComparable<IParameterItem>
    {
        #region Properties
        //
        // Основные параметры.
        //
        /// <summary>
        /// Тип данных значения.
        /// </summary>
        TParameterValueType ValueType { get; }

        /// <summary>
        /// Значение параметра.
        /// </summary>
        object? Value { get; set; }

        /// <summary>
        /// Активность параметра.
        /// </summary>
        /// <remarks>
        /// Условная активность параметра - на усмотрение пользователя.
        /// </remarks>
        bool IsActive { get; set; }

        /// <summary>
        /// Пользовательский тег данных.
        /// </summary>
        byte UserTag { get; set; }

        /// <summary>
        /// Пользовательский тип данных.
        /// </summary>
        byte UserData { get; set; }
        #endregion

        #region Main methods
        /// <summary>
        /// Запись в строковый поток в формате Json.
        /// </summary>
        /// <param name="streamWriter">Строковый поток.</param>
        /// <param name="depth">Текущая глубина вложенности.</param>
        /// <param name="isArray">Статус массива.</param>
        void WriteToJson(StreamWriter streamWriter, int depth, bool isArray);
        #endregion
    }

    /// <summary>
    /// Определение интерфейса для представления параметра — объекта, который содержит данные в формате имя=значение с конкретным типом данных.
    /// </summary>
    /// <typeparam name="TValue">Тип значения.</typeparam>
    public interface IParameterItem<TValue> : IParameterItem
    {
        #region Properties
        /// <summary>
        /// Значение параметра.
        /// </summary>
        new TValue? Value { get; set; }
        #endregion
    }

    /// <summary>
    /// Базовый класс для представления параметра — объекта, который содержит данные в формате имя=значение.
    /// </summary>
    /// <typeparam name="TValue">Тип значения.</typeparam>
    [Serializable]
    public abstract class ParameterItem<TValue> : PropertyChangedBase, IParameterItem<TValue>,
        IComparable<ParameterItem<TValue>>, ILotusDuplicate<ParameterItem<TValue>>
    {
        #region Static fields
        //
        // Константы для информирования об изменении свойств.

        // Основные параметры.
        protected static readonly PropertyChangedEventArgs _propertyArgsName = new(nameof(Name));
        protected static readonly PropertyChangedEventArgs _propertyArgsId = new(nameof(Id));
        protected static readonly PropertyChangedEventArgs _propertyArgsValue = new(nameof(Value));
        protected static readonly PropertyChangedEventArgs _propertyArgsIsActive = new(nameof(IsActive));
        protected static readonly PropertyChangedEventArgs _propertyArgsUserTag = new(nameof(UserTag));
        protected static readonly PropertyChangedEventArgs _propertyArgsUserData = new(nameof(UserData));
        #endregion

        #region Fields
        // Основные параметры.
        protected internal string _name;
        protected internal TValue? _value;
        protected internal long _id;
        protected internal bool _isActive;
        protected internal byte _userTag;
        protected internal byte _userData;

        // Владелец.
        protected internal ILotusOwnerObject? _owner;
        #endregion

        #region Properties
        //
        // Основные параметры.
        //
        /// <summary>
        /// Наименование параметра.
        /// </summary>
        /// <remarks>
        /// Имя параметра должно быть уникальным в пределах параметрического объекта.
        /// </remarks>
        [XmlAttribute]
        public string Name
        {
            get { return _name; }
            set
            {
                var newName = value ?? string.Empty;
                if (string.Equals(_name, newName, StringComparison.Ordinal)) return;

                if (_owner != null && !_owner.OnNotifyUpdating(this, newName, nameof(Name)))
                {
                    return;
                }

                _name = newName;
                OnPropertyChanged(_propertyArgsName);
                _owner?.OnNotifyUpdated(this, _name, nameof(Name));
            }
        }

        /// <summary>
        /// Тип данных значения.
        /// </summary>
        [XmlAttribute]
        public virtual TParameterValueType ValueType
        {
            get { return TParameterValueType.Null; }
        }

        /// <summary>
        /// Значение параметра.
        /// </summary>
        [XmlIgnore]
        object? IParameterItem.Value
        {
            get { return _value; }
            set
            {
                if (value == null)
                {
                    Value = default;
                }
                else if (value is TValue typedValue)
                {
                    Value = typedValue;
                }
                else
                {
                    Value = ConvertUntypedValue(value);
                }
            }
        }

        /// <summary>
        /// Значение параметра.
        /// </summary>
        [XmlElement]
        public TValue? Value
        {
            get { return _value; }
            set
            {
                if (EqualityComparer<TValue>.Default.Equals(_value!, value!)) return;

                if (_owner != null && !_owner.OnNotifyUpdating(this, value, nameof(Value)))
                {
                    return;
                }

                _value = value;
                OnPropertyChanged(_propertyArgsValue);
                _owner?.OnNotifyUpdated(this, _value, nameof(Value));
            }
        }

        /// <summary>
        /// Уникальный идентификатор параметра.
        /// </summary>
        [XmlAttribute]
        public long Id
        {
            get { return _id; }
            set
            {
                if (_id == value) return;

                if (_owner != null && !_owner.OnNotifyUpdating(this, value, nameof(Id)))
                {
                    return;
                }

                _id = value;
                OnPropertyChanged(_propertyArgsId);
                _owner?.OnNotifyUpdated(this, _id, nameof(Id));
            }
        }

        /// <summary>
        /// Активность параметра.
        /// </summary>
        /// <remarks>
        /// Условная активность параметра - на усмотрение пользователя.
        /// </remarks>
        [XmlAttribute]
        public bool IsActive
        {
            get { return _isActive; }
            set
            {
                if (_isActive == value) return;

                if (_owner != null && !_owner.OnNotifyUpdating(this, value, nameof(IsActive)))
                {
                    return;
                }

                _isActive = value;
                OnPropertyChanged(_propertyArgsIsActive);
                _owner?.OnNotifyUpdated(this, _isActive, nameof(IsActive));
            }
        }

        /// <summary>
        /// Пользовательский тег данных.
        /// </summary>
        [XmlAttribute]
        public byte UserTag
        {
            get { return _userTag; }
            set
            {
                if (_userTag == value) return;

                if (_owner != null && !_owner.OnNotifyUpdating(this, value, nameof(UserTag)))
                {
                    return;
                }

                _userTag = value;
                OnPropertyChanged(_propertyArgsUserTag);
                _owner?.OnNotifyUpdated(this, _userTag, nameof(UserTag));
            }
        }

        /// <summary>
        /// Пользовательский тип данных.
        /// </summary>
        [XmlAttribute]
        public byte UserData
        {
            get { return _userData; }
            set
            {
                if (_userData == value) return;

                if (_owner != null && !_owner.OnNotifyUpdating(this, value, nameof(UserData)))
                {
                    return;
                }

                _userData = value;
                OnPropertyChanged(_propertyArgsUserData);
                _owner?.OnNotifyUpdated(this, _userData, nameof(UserData));
            }
        }

        /// <summary>
        /// Владелец параметра.
        /// </summary>
        [XmlIgnore]
        public ILotusOwnerObject? IOwner
        {
            get { return _owner; }
            set { _owner = value; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        protected ParameterItem()
        {
            _name = string.Empty;
            _id = XGenerateId.Generate(this);
            _isActive = true;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        protected ParameterItem(string? parameterName)
        {
            _name = parameterName ?? string.Empty;
            _id = XGenerateId.Generate(this);
            _isActive = true;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="id">Идентификатор параметра.</param>
        protected ParameterItem(long id)
        {
            _name = string.Empty;
            _id = id;
            _isActive = true;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Сравнение параметров для упорядочивания.
        /// </summary>
        /// <param name="other">Параметр.</param>
        /// <returns>Статус сравнения параметров.</returns>
        public int CompareTo(IParameterItem? other)
        {
            return string.CompareOrdinal(_name, other?.Name);
        }

        /// <summary>
        /// Сравнение параметров для упорядочивания.
        /// </summary>
        /// <param name="other">Параметр.</param>
        /// <returns>Статус сравнения параметров.</returns>
        public int CompareTo(ParameterItem<TValue>? other)
        {
            return string.CompareOrdinal(_name, other?.Name);
        }

        /// <summary>
        /// Полное копирование параметра.
        /// </summary>
        /// <returns>Копия объекта параметра.</returns>
        public virtual object Clone()
        {
            return Duplicate();
        }

        /// <summary>
        /// Получение дубликата объекта.
        /// </summary>
        /// <param name="parameters">Параметры дублирования объекта.</param>
        /// <returns>Дубликат объекта.</returns>
        public virtual ParameterItem<TValue> Duplicate(CParameters? parameters = null)
        {
            var clone = (ParameterItem<TValue>)MemberwiseClone();
            clone._owner = null;
            clone._id = XGenerateId.Generate(clone);
            clone._value = CloneValue(_value);
            return clone;
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление параметра.</returns>
        public override string ToString()
        {
            return $"{_name} = {_value}";
        }
        #endregion

        #region Protected methods
        /// <summary>
        /// Глубокое клонирование значения параметра.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        /// <returns>Копия значения.</returns>
        protected virtual TValue? CloneValue(TValue? value)
        {
            if (value is ICloneable cloneable)
            {
                return (TValue)cloneable.Clone();
            }

            return value;
        }

        /// <summary>
        /// Попытка преобразования нетипизированного значения к целевому типу параметра.
        /// </summary>
        /// <param name="value">Входное значение.</param>
        /// <returns>Преобразованное значение.</returns>
        protected virtual TValue? ConvertUntypedValue(object value)
        {
            var targetType = Nullable.GetUnderlyingType(typeof(TValue)) ?? typeof(TValue);

            if (targetType.IsEnum)
            {
                if (value is string strValue)
                {
                    return (TValue)Enum.Parse(targetType, strValue, ignoreCase: true);
                }

                return (TValue)Enum.ToObject(targetType, value);
            }

            return (TValue)Convert.ChangeType(value, targetType);
        }
        #endregion

        #region Serialization methods
        /// <summary>
        /// Запись параметра в формате JSON через <see cref="Utf8JsonWriter"/>.
        /// </summary>
        /// <param name="writer">Средство записи JSON.</param>
        /// <param name="isArray">Статус элемента массива.</param>
        public abstract void WriteToJson(Utf8JsonWriter writer, bool isArray = false);

        /// <summary>
        /// Запись в строковый поток в формате Json.
        /// </summary>
        /// <param name="streamWriter">Строковый поток.</param>
        /// <param name="depth">Текущая глубина вложенности.</param>
        /// <param name="isArray">Статус массива.</param>
        public abstract void WriteToJson(StreamWriter streamWriter, int depth, bool isArray);
        #endregion
    }
    /**@}*/
}

