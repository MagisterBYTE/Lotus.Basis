using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lotus.Core
{
    /** \addtogroup CoreCommonTypes
    *@{*/
    /// <summary>
    /// Универсальный реактивный класс-обертка, информирующий об изменении своего значения.
    /// </summary>
    /// <typeparam name="TValue">Тип хранимого значения.</typeparam>
    [Serializable]
    [JsonConverter(typeof(ValueObservedJsonConverterFactory))]
    public class ValueObserved<TValue> : INotifyPropertyChanged, IEquatable<ValueObserved<TValue>>, IComparable<ValueObserved<TValue>>, ICloneable
#if UNITY_2017_1_OR_NEWER
        , UnityEngine.ISerializationCallbackReceiver
#endif
    {
        #region Fields
#if UNITY_2017_1_OR_NEWER
        [UnityEngine.SerializeField]
#endif
        protected internal TValue _value;

        [NonSerialized]
        protected internal Action<TValue>? _onChanged;

        [NonSerialized]
        private TValue _lastSerializedValue;
        #endregion

        #region Events
        /// <inheritdoc/>
        public event PropertyChangedEventHandler? PropertyChanged;
        #endregion

        #region Properties
        /// <summary>
        /// Значение.
        /// </summary>
        [JsonPropertyName("value")]
        public TValue Value
        {
            get => _value;
            set
            {
                if (EqualityComparer<TValue>.Default.Equals(_value, value))
                    return;

                _value = value;
                _lastSerializedValue = value;
                NotifyValueChanged();
            }
        }

        /// <summary>
        /// Делегат для подписки на изменение значения.
        /// </summary>
        [JsonIgnore]
        public Action<TValue>? OnChanged
        {
            get => _onChanged;
            set => _onChanged = value;
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию (необходим для десериализации и Unity).
        /// </summary>
        public ValueObserved()
        {
            _value = default!;
            _lastSerializedValue = _value;
        }

        /// <summary>
        /// Конструктор инициализирует объект указанным значением.
        /// </summary>
        /// <param name="value">Начальное значение.</param>
        public ValueObserved(TValue value)
        {
            _value = value;
            _lastSerializedValue = value;
        }

        /// <summary>
        /// Конструктор инициализирует объект указанным значением и обработчиком изменения.
        /// </summary>
        /// <param name="value">Начальное значение.</param>
        /// <param name="onChanged">Обработчик события изменения значения.</param>
        public ValueObserved(TValue value, Action<TValue>? onChanged)
        {
            _value = value;
            _lastSerializedValue = value;
            _onChanged = onChanged;
        }

        /// <summary>
        /// Конструктор копирования (копирует только значение без переноса подписчиков).
        /// </summary>
        /// <param name="source">Исходный объект.</param>
        public ValueObserved(ValueObserved<TValue> source)
        {
            ArgumentNullException.ThrowIfNull(source);
            _value = source._value;
            _lastSerializedValue = source._value;
        }
        #endregion

        #region Operators
        /// <summary>
        /// Неявное преобразование в хранимое значение <typeparamref name="TValue"/>.
        /// </summary>
        /// <param name="item">Объект для преобразования.</param>
        /// <returns>Хранимое значение.</returns>
        public static implicit operator TValue(ValueObserved<TValue> item)
        {
            ArgumentNullException.ThrowIfNull(item);
            return item._value;
        }

        /// <summary>
        /// Явное преобразование из значения <typeparamref name="TValue"/> (предотвращает случайное затирание подписок при присваивании).
        /// </summary>
        /// <param name="value">Значение для преобразования.</param>
        /// <returns>Объект типа <see cref="ValueObserved{TValue}"/>.</returns>
        public static explicit operator ValueObserved<TValue>(TValue value) => new(value);

        /// <summary>
        /// Проверяет равенство двух объектов.
        /// </summary>
        /// <param name="left">Левый объект для сравнения.</param>
        /// <param name="right">Правый объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public static bool operator ==(ValueObserved<TValue>? left, ValueObserved<TValue>? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left.Equals(right);
        }

        /// <summary>
        /// Проверяет неравенство двух объектов.
        /// </summary>
        /// <param name="left">Левый объект для сравнения.</param>
        /// <param name="right">Правый объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public static bool operator !=(ValueObserved<TValue>? left, ValueObserved<TValue>? right) => !(left == right);

        /// <summary>
        /// Проверяет, меньше ли значение левого объекта значения правого объекта.
        /// </summary>
        /// <param name="left">Левый объект для сравнения.</param>
        /// <param name="right">Правый объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public static bool operator <(ValueObserved<TValue> left, ValueObserved<TValue> right)
        {
            ArgumentNullException.ThrowIfNull(left);
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Проверяет, меньше или равно значение левого объекта значению правого объекта.
        /// </summary>
        /// <param name="left">Левый объект для сравнения.</param>
        /// <param name="right">Правый объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public static bool operator <=(ValueObserved<TValue> left, ValueObserved<TValue> right)
        {
            ArgumentNullException.ThrowIfNull(left);
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Проверяет, больше ли значение левого объекта значения правого объекта.
        /// </summary>
        /// <param name="left">Левый объект для сравнения.</param>
        /// <param name="right">Правый объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public static bool operator >(ValueObserved<TValue> left, ValueObserved<TValue> right)
        {
            ArgumentNullException.ThrowIfNull(left);
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Проверяет, больше или равно значение левого объекта значению правого объекта.
        /// </summary>
        /// <param name="left">Левый объект для сравнения.</param>
        /// <param name="right">Правый объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public static bool operator >=(ValueObserved<TValue> left, ValueObserved<TValue> right)
        {
            ArgumentNullException.ThrowIfNull(left);
            return left.CompareTo(right) >= 0;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Создает копию объекта со значением оригинала, но без его подписчиков.
        /// </summary>
        /// <returns>Копия объекта.</returns>
        public virtual ValueObserved<TValue> Clone() => new(this);

        /// <summary>
        /// Создает копию объекта со значением оригинала, но без его подписчиков.
        /// </summary>
        /// <returns>Копия объекта.</returns>
        object ICloneable.Clone() => Clone();

        /// <summary>
        /// Проверяет равенство двух объектов.
        /// </summary>
        /// <param name="other">Объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public bool Equals(ValueObserved<TValue>? other)
        {
            if (other is null)
                return false;
            if (ReferenceEquals(this, other))
                return true;

            return EqualityComparer<TValue>.Default.Equals(_value, other._value);
        }

        /// <summary>
        /// Проверяет равенство двух объектов.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public override bool Equals(object? obj) => Equals(obj as ValueObserved<TValue>);

        /// <summary>
        /// Получает хэш-код объекта.
        /// </summary>
        /// <returns>Хэш-код объекта.</returns>
        public override int GetHashCode() => _value is null ? 0 : EqualityComparer<TValue>.Default.GetHashCode(_value);

        /// <summary>
        /// Сравнивает два объекта.
        /// </summary>
        /// <param name="other">Объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public int CompareTo(ValueObserved<TValue>? other)
        {
            if (other is null)
                return 1;

            return Comparer<TValue>.Default.Compare(_value, other._value);
        }

        /// <summary>
        /// Преобразует объект в строку.
        /// </summary>
        /// <returns>Строковое представление объекта.</returns>
        public override string ToString() => _value?.ToString() ?? string.Empty;
        #endregion

        #region Main methods
        /// <summary>
        /// Установка значения с возможностью подавления уведомлений.
        /// </summary>
        /// <param name="value">Новое значение.</param>
        /// <param name="notify">Вызывать ли события изменения при обновлении значения.</param>
        public void SetValue(TValue value, bool notify = false)
        {
            if (EqualityComparer<TValue>.Default.Equals(_value, value))
                return;

            _value = value;
            _lastSerializedValue = value;

            if (notify)
            {
                NotifyValueChanged();
            }
        }

        /// <summary>
        /// Принудительное информирование подписчиков о текущем значении.
        /// </summary>
        public void NotifyValueChanged()
        {
            _onChanged?.Invoke(_value);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
        }
        #endregion

#if UNITY_2017_1_OR_NEWER
        #region Unity Serialization
        /// <summary>
        /// Метод вызывается перед сериализацией объекта.
        /// </summary>
        void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize()
        {
            _lastSerializedValue = _value;
        }

        /// <summary>
        /// Метод вызывается после десериализации объекта.
        /// </summary>
        void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize()
        {
            if (!EqualityComparer<TValue>.Default.Equals(_value, _lastSerializedValue))
            {
                _lastSerializedValue = _value;
                NotifyValueChanged();
            }
        }
        #endregion
#endif
    }

    /// <summary>
    /// Логический тип, информирующий об изменении своего значения.
    /// </summary>
    [Serializable]
    [JsonConverter(typeof(ValueObservedJsonConverterFactory))]
    public class BoolObserved : ValueObserved<bool>
    {
        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public BoolObserved() : base(false)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект указанным значением.
        /// </summary>
        /// <param name="value">Значение.</param>
        public BoolObserved(bool value) : base(value)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект указанным значением и обработчиком изменения.
        /// </summary>
        /// <param name="value">Значение.</param>
        /// <param name="onChanged">Обработчик события изменения значения.</param>
        public BoolObserved(bool value, Action<bool>? onChanged) : base(value, onChanged)
        {
        }

        /// <summary>
        /// Конструктор копирования.
        /// </summary>
        /// <param name="source">Исходный объект.</param>
        public BoolObserved(ValueObserved<bool> source) : base(source)
        {
        }
        #endregion

        #region Operators
        /// <summary>
        /// Неявное преобразование в логическое значение.
        /// </summary>
        /// <param name="item">Объект для преобразования.</param>
        /// <returns>Логическое значение.</returns>
        public static implicit operator bool(BoolObserved item)
        {
            ArgumentNullException.ThrowIfNull(item);
            return item._value;
        }

        /// <summary>
        /// Явное преобразование из логического значения (предотвращает случайное затирание подписок при присваивании).
        /// </summary>
        /// <param name="value">Значение для преобразования.</param>
        /// <returns>Объект типа <see cref="BoolObserved"/>.</returns>
        public static explicit operator BoolObserved(bool value) => new(value);
        #endregion

        #region System methods
        /// <summary>
        /// Создает копию объекта со значением оригинала, но без его подписчиков.
        /// </summary>
        /// <returns>Копия объекта.</returns>
        public override BoolObserved Clone() => new(this);
        #endregion
    }

    /// <summary>
    /// Целочисленный тип, информирующий об изменении своего значения.
    /// </summary>
    [Serializable]
    [JsonConverter(typeof(ValueObservedJsonConverterFactory))]
    public class IntObserved : ValueObserved<int>
    {
        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public IntObserved() : base(0)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект указанным значением.
        /// </summary>
        /// <param name="value">Значение.</param>
        public IntObserved(int value) : base(value)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект указанным значением и обработчиком изменения.
        /// </summary>
        /// <param name="value">Значение.</param>
        /// <param name="onChanged">Обработчик события изменения значения.</param>
        public IntObserved(int value, Action<int>? onChanged) : base(value, onChanged)
        {
        }

        /// <summary>
        /// Конструктор копирования.
        /// </summary>
        /// <param name="source">Исходный объект.</param>
        public IntObserved(ValueObserved<int> source) : base(source)
        {
        }
        #endregion

        #region Operators
        /// <summary>
        /// Неявное преобразование в целое число.
        /// </summary>
        /// <param name="item">Объект для преобразования.</param>
        /// <returns>Целое число.</returns>
        public static implicit operator int(IntObserved item)
        {
            ArgumentNullException.ThrowIfNull(item);
            return item._value;
        }

        /// <summary>
        /// Явное преобразование из целого числа (предотвращает случайное затирание подписок при присваивании).
        /// </summary>
        /// <param name="value">Значение для преобразования.</param>
        /// <returns>Объект типа <see cref="IntObserved"/>.</returns>
        public static explicit operator IntObserved(int value) => new(value);
        #endregion

        #region System methods
        /// <summary>
        /// Создает копию объекта со значением оригинала, но без его подписчиков.
        /// </summary>
        /// <returns>Копия объекта.</returns>
        public override IntObserved Clone() => new(this);
        #endregion
    }

    /// <summary>
    /// Вещественный тип одинарной точности, информирующий об изменении своего значения.
    /// </summary>
    [Serializable]
    [JsonConverter(typeof(ValueObservedJsonConverterFactory))]
    public class SingleObserved : ValueObserved<float>
    {
        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public SingleObserved() : base(0f)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект указанным значением.
        /// </summary>
        /// <param name="value">Значение.</param>
        public SingleObserved(float value) : base(value)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект указанным значением и обработчиком изменения.
        /// </summary>
        /// <param name="value">Значение.</param>
        /// <param name="onChanged">Обработчик события изменения значения.</param>
        public SingleObserved(float value, Action<float>? onChanged) : base(value, onChanged)
        {
        }

        /// <summary>
        /// Конструктор копирования.
        /// </summary>
        /// <param name="source">Исходный объект.</param>
        public SingleObserved(ValueObserved<float> source) : base(source)
        {
        }
        #endregion

        #region Operators
        /// <summary>
        /// Неявное преобразование в вещественное число.
        /// </summary>
        /// <param name="item">Объект для преобразования.</param>
        /// <returns>Вещественное число.</returns>
        public static implicit operator float(SingleObserved item)
        {
            ArgumentNullException.ThrowIfNull(item);
            return item._value;
        }

        /// <summary>
        /// Явное преобразование из вещественного числа (предотвращает случайное затирание подписок при присваивании).
        /// </summary>
        /// <param name="value">Значение для преобразования.</param>
        /// <returns>Объект типа <see cref="SingleObserved"/>.</returns>
        public static explicit operator SingleObserved(float value) => new(value);
        #endregion

        #region System methods
        /// <summary>
        /// Создает копию объекта со значением оригинала, но без его подписчиков.
        /// </summary>
        /// <returns>Копия объекта.</returns>
        public override SingleObserved Clone() => new(this);
        #endregion
    }

    /// <summary>
    /// Строковый тип, информирующий об изменении своего значения.
    /// </summary>
    [Serializable]
    [JsonConverter(typeof(ValueObservedJsonConverterFactory))]
    public class StringObserved : ValueObserved<string>
    {
        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public StringObserved() : base(string.Empty)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект указанным значением.
        /// </summary>
        /// <param name="value">Значение.</param>
        public StringObserved(string value) : base(value ?? string.Empty)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект указанным значением и обработчиком изменения.
        /// </summary>
        /// <param name="value">Значение.</param>
        /// <param name="onChanged">Обработчик события изменения значения.</param>
        public StringObserved(string value, Action<string>? onChanged) : base(value ?? string.Empty, onChanged)
        {
        }

        /// <summary>
        /// Конструктор копирования.
        /// </summary>
        /// <param name="source">Исходный объект.</param>
        public StringObserved(ValueObserved<string> source) : base(source)
        {
        }
        #endregion

        #region Operators
        /// <summary>
        /// Неявное преобразование в строковое значение.
        /// </summary>
        /// <param name="item">Объект для преобразования.</param>
        /// <returns>Строковое значение.</returns>
        public static implicit operator string(StringObserved item)
        {
            ArgumentNullException.ThrowIfNull(item);
            return item._value ?? string.Empty;
        }

        /// <summary>
        /// Явное преобразование из строкового значения (предотвращает случайное затирание подписок при присваивании).
        /// </summary>
        /// <param name="value">Значение для преобразования.</param>
        /// <returns>Объект типа <see cref="StringObserved"/>.</returns>
        public static explicit operator StringObserved(string value) => new(value);
        #endregion

        #region System methods
        /// <summary>
        /// Создает копию объекта со значением оригинала, но без его подписчиков.
        /// </summary>
        /// <returns>Копия объекта.</returns>
        public override StringObserved Clone() => new(this);
        #endregion
    }

    /// <summary>
    /// Фабрика JSON-конвертеров для <see cref="ValueObserved{TValue}"/> и его наследников 
    /// (<see cref="IntObserved"/>, <see cref="BoolObserved"/>, <see cref="SingleObserved"/>, 
    /// <see cref="StringObserved"/> и др.).
    /// Сериализует обертку как плоское значение типа <c>TValue</c> и поддерживает обратную
    /// совместимость при чтении объекта <c>{ "value": ... }</c>.
    /// </summary>
    public sealed class ValueObservedJsonConverterFactory : JsonConverterFactory
    {
        #region Nested types
        /// <summary>
        /// Конвертер для <see cref="ValueObserved{TValue}"/> и его наследников.
        /// </summary>
        /// <typeparam name="TObserved">Тип объекта, наследующего <see cref="ValueObserved{TValue}"/>.</typeparam>
        /// <typeparam name="TValue">Тип значения.</typeparam>
        private sealed class ValueObservedJsonConverter<TObserved, TValue> : JsonConverter<TObserved>
            where TObserved : ValueObserved<TValue>, new()
        {
            /// <summary>
            /// Десериализует объект из JSON.
            /// </summary>
            /// <param name="reader">JSON-читатель.</param>
            /// <param name="typeToConvert">Тип для конвертации.</param>
            /// <param name="options">Опции сериализации.</param>
            /// <returns>Десериализованный объект.</returns>
            public override TObserved? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                if (reader.TokenType == JsonTokenType.Null)
                {
                    return null;
                }

                // Обратная совместимость: поддержка чтения формата { "value": ... }
                if (reader.TokenType == JsonTokenType.StartObject)
                {
                    var result = new TObserved();
                    while (reader.Read())
                    {
                        if (reader.TokenType == JsonTokenType.EndObject)
                        {
                            return result;
                        }

                        if (reader.TokenType == JsonTokenType.PropertyName)
                        {
                            var propName = reader.GetString();
                            reader.Read();

                            if (string.Equals(propName, "value", StringComparison.OrdinalIgnoreCase))
                            {
                                var val = JsonSerializer.Deserialize<TValue>(ref reader, options);
                                result.SetValue(val!, notify: false);
                            }
                            else
                            {
                                reader.Skip();
                            }
                        }
                    }
                    return result;
                }

                // Основной формат: плоское значение TValue
                var flatValue = JsonSerializer.Deserialize<TValue>(ref reader, options);
                var instance = new TObserved();
                instance.SetValue(flatValue!, notify: false);
                return instance;
            }

            /// <summary>
            /// Сериализует объект в JSON.
            /// </summary>
            /// <param name="writer">JSON-писатель.</param>
            /// <param name="value">Объект для сериализации.</param>
            /// <param name="options">Опции сериализации.</param>
            public override void Write(Utf8JsonWriter writer, TObserved value, JsonSerializerOptions options)
            {
                if (value is null)
                {
                    writer.WriteNullValue();
                    return;
                }

                JsonSerializer.Serialize(writer, value.Value, options);
            }
        }
        #endregion

        #region Public methods
        /// <summary>
        /// Проверяет, может ли конвертер обработать указанный тип.
        /// </summary>
        /// <param name="typeToConvert">Тип для проверки.</param>
        /// <returns>True, если конвертер может обработать тип, false в противном случае.</returns>
        public override bool CanConvert(Type typeToConvert)
        {
            return FindObservedBaseType(typeToConvert) is not null;
        }

        /// <summary>
        /// Создает конвертер для указанного типа.
        /// </summary>
        /// <param name="typeToConvert">Тип для создания конвертера.</param>
        /// <param name="options">Опции сериализации.</param>
        /// <returns>Конвертер для указанного типа.</returns>
        public override JsonConverter? CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
            var observedBaseType = FindObservedBaseType(typeToConvert)
                ?? throw new InvalidOperationException($"Тип '{typeToConvert}' не является наследником ValueObserved<T>.");

            var valueType = observedBaseType.GetGenericArguments()[0];
            var converterType = typeof(ValueObservedJsonConverter<,>).MakeGenericType(typeToConvert, valueType);

            return (JsonConverter?)Activator.CreateInstance(converterType);
        }

        /// <summary>
        /// Находит базовый тип <see cref="ValueObserved{TValue}"/> для указанного типа.
        /// </summary>
        /// <param name="type">Тип для поиска.</param>
        /// <returns>Базовый тип <see cref="ValueObserved{TValue}"/> или null, если тип не является наследником.</returns>
        private static Type? FindObservedBaseType(Type type)
        {
            var current = type;
            while (current is not null && current != typeof(object))
            {
                if (current.IsGenericType && current.GetGenericTypeDefinition() == typeof(ValueObserved<>))
                {
                    return current;
                }
                current = current.BaseType;
            }
            return null;
        }
        #endregion
    }
    /**@}*/
}