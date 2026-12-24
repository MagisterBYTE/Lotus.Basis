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
    /// Класс для представления параметра, значение которого представляет список параметров.
    /// </summary>
    [Serializable]
    public class CParameters : ParameterItem<ListArray<IParameterItem>>, ILotusOwnerObject
    {
        #region Fields
        // Индекс параметров по имени для быстрого поиска и контроля уникальности.
        [NonSerialized]
        private Dictionary<string, IParameterItem>? _nameIndex;
        #endregion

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
            get { return TParameterValueType.Parameters; }
        }

        /// <summary>
        /// Количество параметров в контейнере.
        /// </summary>
        [XmlIgnore]
        public int Count
        {
            get { return _value?.Count ?? 0; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public CParameters()
        {
            _value = [];
            _nameIndex = new Dictionary<string, IParameterItem>(StringComparer.Ordinal);
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="parameters">Список параметров.</param>
        public CParameters(params IParameterItem[] parameters)
            : this()
        {
            AddRange(parameters);
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        public CParameters(string parameterName)
            : base(parameterName)
        {
            _value = [];
            _nameIndex = new Dictionary<string, IParameterItem>(StringComparer.Ordinal);
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="parameters">Список параметров.</param>
        public CParameters(string parameterName, params IParameterItem[] parameters)
            : this(parameterName)
        {
            AddRange(parameters);
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="id">Идентификатор параметра.</param>
        /// <param name="parameters">Список параметров.</param>
        public CParameters(long id, params IParameterItem[] parameters)
            : base(id)
        {
            _value = [];
            _nameIndex = new Dictionary<string, IParameterItem>(StringComparer.Ordinal);
            AddRange(parameters);
        }
        #endregion

        #region Protected methods
        /// <summary>
        /// Глубокое клонирование коллекции параметров.
        /// </summary>
        /// <param name="value">Исходный список параметров.</param>
        /// <returns>Копия списка параметров.</returns>
        protected override ListArray<IParameterItem>? CloneValue(ListArray<IParameterItem>? value)
        {
            if (value == null) return null;

            var clonedList = new ListArray<IParameterItem>(value.Count);
            for (var i = 0; i < value.Count; i++)
            {
                var item = value[i];
                if (item != null)
                {
                    var clonedItem = (IParameterItem)item.Clone();
                    clonedList.Add(clonedItem);
                }
            }

            return clonedList;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Получение дубликата объекта с восстановлением связей владельца.
        /// </summary>
        /// <param name="parameters">Параметры дублирования объекта.</param>
        /// <returns>Дубликат объекта.</returns>
        public override ParameterItem<ListArray<IParameterItem>> Duplicate(CParameters? parameters = null)
        {
            var clone = (CParameters)base.Duplicate(parameters);
            clone._nameIndex = new Dictionary<string, IParameterItem>(StringComparer.Ordinal);
            clone.UpdateOwnedObjects();
            return clone;
        }
        #endregion

        #region Indexer
        /// <summary>
        /// Доступ к параметру по индексу.
        /// </summary>
        /// <param name="index">Индекс параметра.</param>
        /// <returns>Параметр.</returns>
        public IParameterItem this[int index]
        {
            get { return _value![index]; }
        }

        /// <summary>
        /// Доступ к параметру по имени.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <returns>Параметр или <c>null</c>, если не найден.</returns>
        public IParameterItem? this[string parameterName]
        {
            get { return GetParameter(parameterName); }
        }
        #endregion

        #region Interface ILotusOwnerObject
        /// <summary>
        /// Присоединение указанного зависимого объекта.
        /// </summary>
        /// <param name="ownedObject">Объект.</param>
        /// <param name="add">Статус добавления в коллекцию.</param>
        public virtual void AttachOwnedObject(ILotusOwnedObject ownedObject, bool add)
        {
            if (ownedObject is IParameterItem item)
            {
                item.IOwner = this;
                if (add)
                {
                    AddParameter(item);
                }
                else
                {
                    EnsureIndex();
                    if (!string.IsNullOrEmpty(item.Name))
                    {
                        _nameIndex![item.Name] = item;
                    }
                }
            }
        }

        /// <summary>
        /// Отсоединение указанного зависимого объекта.
        /// </summary>
        /// <param name="ownedObject">Объект.</param>
        /// <param name="remove">Статус удаления из коллекции.</param>
        public virtual void DetachOwnedObject(ILotusOwnedObject ownedObject, bool remove)
        {
            if (ownedObject is IParameterItem item)
            {
                if (ReferenceEquals(item.IOwner, this))
                {
                    item.IOwner = null;
                }

                if (remove)
                {
                    RemoveParameter(item);
                }
                else if (_nameIndex != null && !string.IsNullOrEmpty(item.Name))
                {
                    _nameIndex.Remove(item.Name);
                }
            }
        }

        /// <summary>
        /// Обновление связей для зависимых объектов.
        /// </summary>
        public virtual void UpdateOwnedObjects()
        {
            _value ??= [];
            _nameIndex = new Dictionary<string, IParameterItem>(_value.Count, StringComparer.Ordinal);

            for (var i = 0; i < _value.Count; i++)
            {
                var item = _value[i];
                if (item != null)
                {
                    item.IOwner = this;
                    if (!string.IsNullOrEmpty(item.Name))
                    {
                        _nameIndex[item.Name] = item;
                    }
                }
            }
        }

        /// <summary>
        /// Информирование данного объекта о начале изменения данных указанного зависимого объекта.
        /// </summary>
        /// <param name="ownedObject">Зависимый объект.</param>
        /// <param name="data">Объект, данные которого будут меняться.</param>
        /// <param name="dataName">Имя данных.</param>
        /// <returns>Статус разрешения/согласования изменения данных.</returns>
        public virtual bool OnNotifyUpdating(ILotusOwnedObject ownedObject, object? data, string dataName)
        {
            if (ownedObject is IParameterItem item && string.Equals(dataName, nameof(IParameterItem.Name), StringComparison.Ordinal))
            {
                var newName = data as string ?? string.Empty;
                if (!string.IsNullOrEmpty(newName) && ContainsName(newName))
                {
                    var existing = GetParameter(newName);
                    if (existing != null && !ReferenceEquals(existing, item))
                    {
                        return false;
                    }
                }

                if (_nameIndex != null && !string.IsNullOrEmpty(item.Name))
                {
                    _nameIndex.Remove(item.Name);
                }
            }

            return true;
        }

        /// <summary>
        /// Информирование данного объекта об окончании изменения данных указанного объекта.
        /// </summary>
        /// <param name="ownedObject">Зависимый объект.</param>
        /// <param name="data">Объект, данные которого изменились.</param>
        /// <param name="dataName">Имя данных.</param>
        public virtual void OnNotifyUpdated(ILotusOwnedObject ownedObject, object? data, string dataName)
        {
            if (ownedObject is IParameterItem item && string.Equals(dataName, nameof(IParameterItem.Name), StringComparison.Ordinal))
            {
                EnsureIndex();
                if (!string.IsNullOrEmpty(item.Name))
                {
                    _nameIndex![item.Name] = item;
                }
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Проверка наличия параметра с указанным именем.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <returns><c>true</c>, если параметр существует.</returns>
        public bool ContainsName(string parameterName)
        {
            if (string.IsNullOrEmpty(parameterName)) return false;
            EnsureIndex();
            return _nameIndex!.ContainsKey(parameterName);
        }

        /// <summary>
        /// Получение параметра по имени.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <returns>Найденный параметр или <c>null</c>.</returns>
        public IParameterItem? GetParameter(string parameterName)
        {
            if (string.IsNullOrEmpty(parameterName)) return null;
            EnsureIndex();
            return _nameIndex!.TryGetValue(parameterName, out var parameter) ? parameter : null;
        }

        /// <summary>
        /// Получение типизированного параметра по имени.
        /// </summary>
        /// <typeparam name="TParameter">Тип параметра.</typeparam>
        /// <param name="parameterName">Имя параметра.</param>
        /// <returns>Найденный параметр или <c>null</c>.</returns>
        public TParameter? GetParameter<TParameter>(string parameterName) where TParameter : class, IParameterItem
        {
            return GetParameter(parameterName) as TParameter;
        }

        /// <summary>
        /// Добавление произвольного параметра в коллекцию.
        /// </summary>
        /// <param name="parameter">Добавляемый параметр.</param>
        /// <param name="replaceExisting">Заменять существующий параметр с тем же именем.</param>
        /// <returns><c>true</c>, если параметр добавлен или заменён.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="parameter"/> равен <see langword="null"/>.</exception>
        public bool AddParameter(IParameterItem parameter, bool replaceExisting = false)
        {
            ArgumentNullException.ThrowIfNull(parameter);

            _value ??= [];
            EnsureIndex();

            if (!string.IsNullOrEmpty(parameter.Name) && _nameIndex!.TryGetValue(parameter.Name, out var existing))
            {
                if (!replaceExisting)
                {
                    return false;
                }

                var index = _value.IndexOf(existing);
                if (ReferenceEquals(existing.IOwner, this))
                {
                    existing.IOwner = null;
                }

                parameter.IOwner = this;
                if (index >= 0)
                {
                    _value[index] = parameter;
                }
                else
                {
                    _value.Add(parameter);
                }

                _nameIndex[parameter.Name] = parameter;
                return true;
            }

            parameter.IOwner = this;
            _value.Add(parameter);

            if (!string.IsNullOrEmpty(parameter.Name))
            {
                _nameIndex![parameter.Name] = parameter;
            }

            return true;
        }

        /// <summary>
        /// Добавление набора параметров.
        /// </summary>
        /// <param name="parameters">Набор параметров.</param>
        public void AddRange(params IParameterItem[]? parameters)
        {
            if (parameters == null || parameters.Length == 0) return;

            for (var i = 0; i < parameters.Length; i++)
            {
                if (parameters[i] != null)
                {
                    AddParameter(parameters[i]);
                }
            }
        }

        /// <summary>
        /// Удаление параметра из коллекции.
        /// </summary>
        /// <param name="parameter">Удаляемый параметр.</param>
        /// <returns><c>true</c>, если параметр был удалён.</returns>
        public bool RemoveParameter(IParameterItem? parameter)
        {
            if (parameter == null || _value == null) return false;

            if (_value.Remove(parameter))
            {
                if (ReferenceEquals(parameter.IOwner, this))
                {
                    parameter.IOwner = null;
                }

                if (_nameIndex != null && !string.IsNullOrEmpty(parameter.Name))
                {
                    _nameIndex.Remove(parameter.Name);
                }

                return true;
            }

            return false;
        }

        /// <summary>
        /// Удаление параметра по имени.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <returns><c>true</c>, если параметр был удалён.</returns>
        public bool RemoveParameter(string parameterName)
        {
            var parameter = GetParameter(parameterName);
            return parameter != null && RemoveParameter(parameter);
        }

        /// <summary>
        /// Очистка всех параметров.
        /// </summary>
        public void Clear()
        {
            if (_value != null)
            {
                for (var i = 0; i < _value.Count; i++)
                {
                    var item = _value[i];
                    if (item != null && ReferenceEquals(item.IOwner, this))
                    {
                        item.IOwner = null;
                    }
                }

                _value.Clear();
            }

            _nameIndex?.Clear();
        }

        /// <summary>
        /// Запись параметров в формате JSON через <see cref="Utf8JsonWriter"/>.
        /// </summary>
        /// <param name="writer">Средство записи JSON.</param>
        /// <param name="isArray">Статус элемента массива (без записи имени свойства).</param>
        public override void WriteToJson(Utf8JsonWriter writer, bool isArray = false)
        {
            if (!isArray && !string.IsNullOrEmpty(Name))
            {
                writer.WritePropertyName(Name);
            }

            writer.WriteStartObject();

            if (_value != null)
            {
                for (var i = 0; i < _value.Count; i++)
                {
                    var item = _value[i];
                    if (item == null) continue;

                    WriteItemToJson(writer, item);
                }
            }

            writer.WriteEndObject();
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
                WriteToJson(writer, isArray: isArray || string.IsNullOrEmpty(Name));
            }

            memoryStream.Position = 0;
            using var reader = new StreamReader(memoryStream);
            streamWriter.Write(reader.ReadToEnd());
        }

        /// <summary>
        /// Получение первого параметра, имеющего указанный тип, или значение по умолчанию.
        /// </summary>
        /// <typeparam name="TType">Тип значения.</typeparam>
        /// <param name="defaultValue">Значение по умолчанию, если элемент не найден.</param>
        /// <returns>Первый найденный параметр с указанным типом или значение по умолчанию.</returns>
        public TType GetValueOfType<TType>(TType? defaultValue = default)
        {
            if (_value == null) return defaultValue!;

            for (var i = 0; i < _value.Count; i++)
            {
                if (_value[i].Value is TType result)
                {
                    return result;
                }
            }

            return defaultValue!;
        }
        #endregion

        #region Add methods
        /// <summary>
        /// Добавить логический параметр.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="parameterValue">Значение параметра.</param>
        /// <returns>Текущий список параметров.</returns>
        public CParameters AddBool(string parameterName, bool parameterValue)
        {
            AddParameter(new CParameterBool(parameterName, parameterValue), replaceExisting: true);
            return this;
        }

        /// <summary>
        /// Добавить целочисленный параметр.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="parameterValue">Значение параметра.</param>
        /// <returns>Текущий список параметров.</returns>
        public CParameters AddInteger(string parameterName, int parameterValue)
        {
            AddParameter(new CParameterInteger(parameterName, parameterValue), replaceExisting: true);
            return this;
        }

        /// <summary>
        /// Добавить вещественный параметр.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="parameterValue">Значение параметра.</param>
        /// <returns>Текущий список параметров.</returns>
        public CParameters AddReal(string parameterName, double parameterValue)
        {
            AddParameter(new CParameterReal(parameterName, parameterValue), replaceExisting: true);
            return this;
        }

        /// <summary>
        /// Добавить параметр даты-времени.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="parameterValue">Значение параметра.</param>
        /// <returns>Текущий список параметров.</returns>
        public CParameters AddDateTime(string parameterName, DateTime parameterValue)
        {
            AddParameter(new CParameterDatetime(parameterName, parameterValue), replaceExisting: true);
            return this;
        }

        /// <summary>
        /// Добавить строковый параметр.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="parameterValue">Значение параметра.</param>
        /// <returns>Текущий список параметров.</returns>
        public CParameters AddString(string parameterName, string? parameterValue)
        {
            AddParameter(new CParameterString(parameterName, parameterValue), replaceExisting: true);
            return this;
        }

        /// <summary>
        /// Добавить параметр-перечисление.
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="parameterValue">Значение параметра.</param>
        /// <returns>Текущий список параметров.</returns>
        public CParameters AddEnum<TEnum>(string parameterName, TEnum parameterValue) where TEnum : struct, Enum
        {
            AddParameter(new CParameterEnum<TEnum>(parameterName, parameterValue), replaceExisting: true);
            return this;
        }

        /// <summary>
        /// Добавить параметр, имеющий тип значения базового объекта.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="parameterValue">Значение параметра.</param>
        /// <param name="allowDuplicates">Разрешить дубликаты объектов.</param>
        /// <returns>Текущий список параметров.</returns>
        public CParameters AddObject(string parameterName, object? parameterValue, bool allowDuplicates = false)
        {
            if (allowDuplicates)
            {
                var item = new CParameterObject(parameterName, parameterValue)
                {
                    IOwner = this
                };
                _value ??= [];
                _value.Add(item);
                EnsureIndex();
                if (!string.IsNullOrEmpty(parameterName))
                {
                    _nameIndex![parameterName] = item;
                }
            }
            else
            {
                if (GetParameter(parameterName) is CParameterObject existingObj &&
                    Equals(existingObj.Value, parameterValue))
                {
                    return this;
                }

                AddParameter(new CParameterObject(parameterName, parameterValue), replaceExisting: true);
            }

            return this;
        }

        /// <summary>
        /// Добавить вложенный параметрический объект.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <returns>Созданный вложенный объект параметров.</returns>
        public CParameters AddParameters(string parameterName)
        {
            var nested = new CParameters(parameterName);
            AddParameter(nested, replaceExisting: true);
            return nested;
        }

        /// <summary>
        /// Добавить параметр, имеющий тип списка параметра.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <returns>Список.</returns>
        public CParameterList<IParameterItem> AddListParameter(string parameterName)
        {
            var parameterList = new CParameterList<IParameterItem>(parameterName);
            AddParameter(parameterList, replaceExisting: true);
            return parameterList;
        }

        /// <summary>
        /// Добавить параметр, имеющий тип шаблонного списка.
        /// </summary>
        /// <typeparam name="TItem">Тип элемента списка.</typeparam>
        /// <param name="parameterName">Имя параметра.</param>
        /// <returns>Список.</returns>
        public CParameterList<TItem> AddListTemplate<TItem>(string parameterName)
        {
            var parameterList = new CParameterList<TItem>(parameterName);
            AddParameter(parameterList, replaceExisting: true);
            return parameterList;
        }
        #endregion

        #region Get methods
        /// <summary>
        /// Получение логического параметра с указанным именем.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <returns>Параметр.</returns>
        public CParameterBool? GetBool(string parameterName)
        {
            return GetParameter<CParameterBool>(parameterName);
        }

        /// <summary>
        /// Получение значения логического параметра с указанным именем.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="parameterValueDefault">Значение параметра по умолчанию.</param>
        /// <returns>Значение параметра.</returns>
        public bool GetBoolValue(string parameterName, bool parameterValueDefault = false)
        {
            var parameter = GetBool(parameterName);
            return parameter != null ? parameter.Value : parameterValueDefault;
        }

        /// <summary>
        /// Получение целочисленного параметра с указанным именем.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <returns>Параметр.</returns>
        public CParameterInteger? GetInteger(string parameterName)
        {
            return GetParameter<CParameterInteger>(parameterName);
        }

        /// <summary>
        /// Получение значения целочисленного параметра с указанным именем.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="parameterValueDefault">Значение параметра по умолчанию.</param>
        /// <returns>Значение параметра.</returns>
        public int GetIntegerValue(string parameterName, int parameterValueDefault = -1)
        {
            var parameter = GetInteger(parameterName);
            return parameter != null ? parameter.Value : parameterValueDefault;
        }

        /// <summary>
        /// Получение вещественного параметра с указанным именем.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <returns>Параметр.</returns>
        public CParameterReal? GetReal(string parameterName)
        {
            return GetParameter<CParameterReal>(parameterName);
        }

        /// <summary>
        /// Получение значения вещественного параметра с указанным именем.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="parameterValueDefault">Значение параметра по умолчанию.</param>
        /// <returns>Значение параметра.</returns>
        public double GetRealValue(string parameterName, double parameterValueDefault = -1)
        {
            var parameter = GetReal(parameterName);
            return parameter != null ? parameter.Value : parameterValueDefault;
        }

        /// <summary>
        /// Получение параметра даты-времени с указанным именем.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <returns>Параметр.</returns>
        public CParameterDatetime? GetDateTime(string parameterName)
        {
            return GetParameter<CParameterDatetime>(parameterName);
        }

        /// <summary>
        /// Получение значения параметра даты-времени с указанным именем.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="parameterValueDefault">Значение параметра по умолчанию.</param>
        /// <returns>Значение параметра.</returns>
        public DateTime GetDateTimeValue(string parameterName, DateTime parameterValueDefault = default)
        {
            var parameter = GetDateTime(parameterName);
            return parameter != null ? parameter.Value : parameterValueDefault;
        }

        /// <summary>
        /// Получение строкового параметра с указанным именем.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <returns>Параметр.</returns>
        public CParameterString? GetString(string parameterName)
        {
            return GetParameter<CParameterString>(parameterName);
        }

        /// <summary>
        /// Получение значения строкового параметра с указанным именем.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="parameterValueDefault">Значение параметра по умолчанию.</param>
        /// <returns>Значение параметра.</returns>
        public string? GetStringValue(string parameterName, string parameterValueDefault = "")
        {
            var parameter = GetString(parameterName);
            return parameter != null ? parameter.Value : parameterValueDefault;
        }

        /// <summary>
        /// Получение вложенного параметрического объекта с указанным именем.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <returns>Вложенный объект параметров.</returns>
        public CParameters? GetParameters(string parameterName)
        {
            return GetParameter<CParameters>(parameterName);
        }
        #endregion

        #region Update methods
        /// <summary>
        /// Обновление значения логического параметра с указанным именем.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="newValue">Новое значение параметра.</param>
        /// <returns>Статус обновления значения параметра.</returns>
        public bool UpdateBoolValue(string parameterName, bool newValue)
        {
            var parameter = GetBool(parameterName);
            if (parameter == null) return false;

            parameter.Value = newValue;
            return true;
        }

        /// <summary>
        /// Обновление значения целочисленного параметра с указанным именем.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="newValue">Новое значение параметра.</param>
        /// <returns>Статус обновления значения параметра.</returns>
        public bool UpdateIntegerValue(string parameterName, int newValue)
        {
            var parameter = GetInteger(parameterName);
            if (parameter == null) return false;

            parameter.Value = newValue;
            return true;
        }

        /// <summary>
        /// Обновление значения вещественного параметра с указанным именем.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="newValue">Новое значение параметра.</param>
        /// <returns>Статус обновления значения параметра.</returns>
        public bool UpdateRealValue(string parameterName, double newValue)
        {
            var parameter = GetReal(parameterName);
            if (parameter == null) return false;

            parameter.Value = newValue;
            return true;
        }

        /// <summary>
        /// Обновление значения строкового параметра с указанным именем.
        /// </summary>
        /// <param name="parameterName">Имя параметра.</param>
        /// <param name="newValue">Новое значение параметра.</param>
        /// <returns>Статус обновления значения параметра.</returns>
        public bool UpdateStringValue(string parameterName, string? newValue)
        {
            var parameter = GetString(parameterName);
            if (parameter == null) return false;

            parameter.Value = newValue;
            return true;
        }
        #endregion

        #region Load methods
        /// <summary>
        /// Загрузка параметров из файла формата JSON.
        /// </summary>
        /// <param name="fileName">Полное имя файла.</param>
        public void Load(string fileName)
        {
            using var fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read);
            LoadFromJson(fileStream);
        }

        /// <summary>
        /// Загрузка параметров из потока формата JSON.
        /// </summary>
        /// <param name="stream">Поток данных JSON.</param>
        public void LoadFromJson(Stream stream)
        {
            using var jsonDoc = JsonDocument.Parse(stream);
            Clear();
            ReadJsonObject(jsonDoc.RootElement, this);
        }

        /// <summary>
        /// Загрузка параметров из JSON-строки.
        /// </summary>
        /// <param name="json">Строка в формате JSON.</param>
        public void LoadFromJsonString(string json)
        {
            using var jsonDoc = JsonDocument.Parse(json);
            Clear();
            ReadJsonObject(jsonDoc.RootElement, this);
        }
        #endregion

        #region Save methods
        /// <summary>
        /// Сохранение параметров в файл в формате Json.
        /// </summary>
        /// <param name="fileName">Полное имя файла.</param>
        /// <param name="human">Статус читаемого вида.</param>
        public void SaveToJson(string fileName, bool human = true)
        {
            using var fileStream = new FileStream(fileName, FileMode.Create, FileAccess.Write, FileShare.None);
            SaveToJson(fileStream, human);
        }

        /// <summary>
        /// Сохранение параметров в поток в формате Json.
        /// </summary>
        /// <param name="stream">Выходной поток.</param>
        /// <param name="human">Статус читаемого вида.</param>
        public void SaveToJson(Stream stream, bool human = true)
        {
            var options = new JsonWriterOptions
            {
                Indented = human
            };

            using var writer = new Utf8JsonWriter(stream, options);
            WriteToJson(writer, isArray: true);
            writer.Flush();
        }

        /// <summary>
        /// Сериализация параметров в JSON-строку.
        /// </summary>
        /// <param name="human">Статус читаемого вида.</param>
        /// <returns>Строка в формате JSON.</returns>
        public string ToJsonString(bool human = true)
        {
            using var memoryStream = new MemoryStream();
            SaveToJson(memoryStream, human);
            return System.Text.Encoding.UTF8.GetString(memoryStream.ToArray());
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Восстановление индекса имён при необходимости (например, после десериализации).
        /// </summary>
        private void EnsureIndex()
        {
            if (_nameIndex == null)
            {
                UpdateOwnedObjects();
            }
        }

        /// <summary>
        /// Запись дочернего параметра в <see cref="Utf8JsonWriter"/>.
        /// </summary>
        /// <param name="writer">Средство записи JSON.</param>
        /// <param name="item">Параметр.</param>
        private static void WriteItemToJson(Utf8JsonWriter writer, IParameterItem item)
        {
            switch (item)
            {
                case CParameterBool paramBool:
                    paramBool.WriteToJson(writer, isArray: false);
                    break;
                case CParameterInteger paramInt:
                    paramInt.WriteToJson(writer, isArray: false);
                    break;
                case CParameterReal paramReal:
                    paramReal.WriteToJson(writer, isArray: false);
                    break;
                case CParameterDatetime paramDate:
                    paramDate.WriteToJson(writer, isArray: false);
                    break;
                case CParameterString paramString:
                    paramString.WriteToJson(writer, isArray: false);
                    break;
                case CParameterObject paramObj:
                    paramObj.WriteToJson(writer, isArray: false);
                    break;
                case CParameters nestedParams:
                    nestedParams.WriteToJson(writer, isArray: false);
                    break;
                default:
                    // Поддержка generic-наследников (CParameterEnum<T>, CParameterList<T>) и пользовательских реализаций.
                    var writeMethod = item.GetType().GetMethod(
                        nameof(WriteToJson),
                        [typeof(Utf8JsonWriter), typeof(bool)]);

                    if (writeMethod != null)
                    {
                        writeMethod.Invoke(item, [writer, false]);
                    }
                    else
                    {
                        writer.WritePropertyName(item.Name);
                        WriteFallbackValue(writer, item.Value);
                    }
                    break;
            }
        }

        /// <summary>
        /// Резервная запись значения в JSON.
        /// </summary>
        private static void WriteFallbackValue(Utf8JsonWriter writer, object? value)
        {
            switch (value)
            {
                case null:
                    writer.WriteNullValue();
                    break;
                case bool b:
                    writer.WriteBooleanValue(b);
                    break;
                case int i:
                    writer.WriteNumberValue(i);
                    break;
                case long l:
                    writer.WriteNumberValue(l);
                    break;
                case double d:
                    writer.WriteNumberValue(d);
                    break;
                case float f:
                    writer.WriteNumberValue(f);
                    break;
                case DateTime dt:
                    writer.WriteStringValue(dt);
                    break;
                case Enum e:
                    writer.WriteStringValue(e.ToString());
                    break;
                default:
                    writer.WriteStringValue(Convert.ToString(value, CultureInfo.InvariantCulture));
                    break;
            }
        }

        /// <summary>
        /// Рекурсивное чтение JSON-объекта в контейнер параметров.
        /// </summary>
        private static void ReadJsonObject(JsonElement element, CParameters target)
        {
            if (element.ValueKind != JsonValueKind.Object) return;

            foreach (var property in element.EnumerateObject())
            {
                ReadJsonProperty(property.Name, property.Value, target);
            }
        }

        /// <summary>
        /// Чтение отдельного JSON-свойства в соответствующий параметр.
        /// </summary>
        private static void ReadJsonProperty(string name, JsonElement value, CParameters target)
        {
            switch (value.ValueKind)
            {
                case JsonValueKind.Object:
                    {
                        var nested = target.AddParameters(name);
                        ReadJsonObject(value, nested);
                    }
                    break;

                case JsonValueKind.Array:
                    {
                        var list = target.AddListParameter(name);
                        foreach (var arrayItem in value.EnumerateArray())
                        {
                            var elementParam = CreateParameterFromJsonElement(string.Empty, arrayItem);
                            if (elementParam != null)
                            {
                                elementParam.IOwner = target;
                                list.Value!.Add(elementParam);
                            }
                        }
                    }
                    break;

                case JsonValueKind.String:
                    {
                        if (value.TryGetDateTime(out var dateTime))
                        {
                            target.AddDateTime(name, dateTime);
                        }
                        else
                        {
                            target.AddString(name, value.GetString() ?? string.Empty);
                        }
                    }
                    break;

                case JsonValueKind.Number:
                    {
                        if (value.TryGetInt32(out var intVal))
                        {
                            target.AddInteger(name, intVal);
                        }
                        else
                        {
                            target.AddReal(name, value.GetDouble());
                        }
                    }
                    break;

                case JsonValueKind.True:
                    target.AddBool(name, true);
                    break;

                case JsonValueKind.False:
                    target.AddBool(name, false);
                    break;

                case JsonValueKind.Null:
                case JsonValueKind.Undefined:
                    target.AddParameter(new CParameterObject(name, null), replaceExisting: true);
                    break;
            }
        }

        /// <summary>
        /// Создание параметра из элемента JSON-массива.
        /// </summary>
        private static IParameterItem? CreateParameterFromJsonElement(string name, JsonElement element)
        {
            return element.ValueKind switch
            {
                JsonValueKind.Object => CreateNestedParameters(name, element),
                JsonValueKind.String => element.TryGetDateTime(out var dt)
                    ? new CParameterDatetime(name, dt)
                    : new CParameterString(name, element.GetString() ?? string.Empty),
                JsonValueKind.Number => element.TryGetInt32(out var intVal)
                    ? new CParameterInteger(name, intVal)
                    : new CParameterReal(name, element.GetDouble()),
                JsonValueKind.True => new CParameterBool(name, true),
                JsonValueKind.False => new CParameterBool(name, false),
                JsonValueKind.Null => new CParameterObject(name, null),
                _ => null
            };
        }

        /// <summary>
        /// Создание и заполнение вложенного <see cref="CParameters"/> из <see cref="JsonElement"/>.
        /// </summary>
        private static CParameters CreateNestedParameters(string name, JsonElement element)
        {
            var nested = new CParameters(name);
            ReadJsonObject(element, nested);
            return nested;
        }
        #endregion
    }
    /**@}*/
}
