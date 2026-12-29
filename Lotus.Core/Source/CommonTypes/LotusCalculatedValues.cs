using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text.Json.Serialization;

namespace Lotus.Core
{
    /**
     * \defgroup CoreCommonTypes Подсистема общих типов
     * \ingroup Core
     * \brief Подсистема общих типов реализует общие кроссплатформенные типы данных.
     * @{
     */
    /// <summary>
    /// Универсальный реактивный класс-обертка для числового значения со смещением и флагом отключения расчетов.
    /// </summary>
    /// <typeparam name="TNumber">Числовой тип значения.</typeparam>
    public class NumberCalculated<TNumber> : PropertyChangedBase,
        ICloneable,
        IEquatable<NumberCalculated<TNumber>>,
        IComparable<NumberCalculated<TNumber>>,
        ILotusOwnedObject,
        ILotusNotCalculation
        where TNumber : struct, INumber<TNumber>
    {
        #region Fields
        protected internal TNumber _value;
        protected internal TNumber _supplement;
        protected internal bool _notCalculation;
        protected internal ILotusOwnerObject? _owner;
        #endregion

        #region Properties
        /// <summary>
        /// Базовое значение.
        /// </summary>
        [JsonPropertyName("value")]
        public TNumber Value
        {
            get => _value;
            set
            {
                if (EqualityComparer<TNumber>.Default.Equals(_value, value))
                    return;

                _value = value;
                _owner?.OnNotifyUpdated(this, _value, nameof(Value));

                OnPropertyChanged(nameof(Value));
                OnPropertyChanged(nameof(CalculatedValue));
            }
        }

        /// <summary>
        /// Смещение базового значения.
        /// </summary>
        [JsonPropertyName("supplement")]
        public TNumber Supplement
        {
            get => _supplement;
            set
            {
                if (EqualityComparer<TNumber>.Default.Equals(_supplement, value))
                    return;

                _supplement = value;
                _owner?.OnNotifyUpdated(this, _supplement, nameof(Supplement));

                OnPropertyChanged(nameof(Supplement));
                OnPropertyChanged(nameof(CalculatedValue));
            }
        }

        /// <summary>
        /// Вычисленное значение (равное <c>TNumber.Zero</c>, если <see cref="NotCalculation"/> установлен в <c>true</c>).
        /// </summary>
        [JsonIgnore]
        public TNumber CalculatedValue
        {
            get => _notCalculation ? TNumber.Zero : _value + _supplement;
            set
            {
                if (_notCalculation)
                    return;

                var newValue = value - _supplement;
                if (EqualityComparer<TNumber>.Default.Equals(_value, newValue))
                    return;

                _value = newValue;
                _owner?.OnNotifyUpdated(this, _value, nameof(Value));

                OnPropertyChanged(nameof(Value));
                OnPropertyChanged(nameof(CalculatedValue));
            }
        }

        /// <summary>
        /// Не учитывать параметр в расчетах.
        /// </summary>
        [JsonPropertyName("notCalculation")]
        public bool NotCalculation
        {
            get => _notCalculation;
            set
            {
                if (_notCalculation == value)
                    return;

                _notCalculation = value;
                _owner?.OnNotifyUpdated(this, _notCalculation, nameof(NotCalculation));

                OnPropertyChanged(nameof(NotCalculation));
                OnPropertyChanged(nameof(CalculatedValue));
            }
        }

        /// <summary>
        /// Владелец объекта.
        /// </summary>
        [JsonIgnore]
        public ILotusOwnerObject? IOwner
        {
            get => _owner;
            set => _owner = value;
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию (необходим для десериализации System.Text.Json).
        /// </summary>
        public NumberCalculated()
        {
            _value = TNumber.Zero;
            _supplement = TNumber.Zero;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="value">Базовое значение.</param>
        /// <param name="supplement">Смещение базового значения.</param>
        /// <param name="notCalculation">Не учитывать параметр в расчетах.</param>
        /// <param name="owner">Владелец значения.</param>
        public NumberCalculated(TNumber value, TNumber supplement = default, bool notCalculation = false, ILotusOwnerObject? owner = null)
        {
            _value = value;
            _supplement = supplement;
            _notCalculation = notCalculation;
            _owner = owner;
        }

        /// <summary>
        /// Конструктор копирования.
        /// </summary>
        /// <param name="source">Исходный объект.</param>
        /// <param name="keepOwner">Сохранять ли ссылку на владельца.</param>
        public NumberCalculated(NumberCalculated<TNumber> source, bool keepOwner = false)
        {
            ArgumentNullException.ThrowIfNull(source);

            _value = source._value;
            _supplement = source._supplement;
            _notCalculation = source._notCalculation;
            _owner = keepOwner ? source._owner : null;
        }
        #endregion

        #region Operators
        /// <summary>
        /// Неявное преобразование в вычисленное значение <typeparamref name="TNumber"/>.
        /// </summary>
        /// <param name="item">Объект для преобразования.</param>
        /// <returns>Вычисленное значение.</returns>
        public static implicit operator TNumber(NumberCalculated<TNumber> item)
        {
            ArgumentNullException.ThrowIfNull(item);
            return item.CalculatedValue;
        }

        /// <summary>
        /// Явное преобразование из значения <typeparamref name="TNumber"/>.
        /// </summary>
        /// <param name="value">Значение для преобразования.</param>
        /// <returns>Объект класса <see cref="NumberCalculated{TNumber}"/>.</returns>
        public static explicit operator NumberCalculated<TNumber>(TNumber value) => new(value);

        /// <summary>
        /// Оператор равенства.
        /// </summary>
        /// <param name="left">Левый операнд.</param>
        /// <param name="right">Правый операнд.</param>
        /// <returns>Результат сравнения.</returns>
        public static bool operator ==(NumberCalculated<TNumber>? left, NumberCalculated<TNumber>? right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left.Equals(right);
        }

        /// <summary>
        /// Оператор неравенства.
        /// </summary>
        /// <param name="left">Левый операнд.</param>
        /// <param name="right">Правый операнд.</param>
        /// <returns>Результат сравнения.</returns>
        public static bool operator !=(NumberCalculated<TNumber>? left, NumberCalculated<TNumber>? right) => !(left == right);

        /// <summary>
        /// Оператор меньше.
        /// </summary>
        /// <param name="left">Левый операнд.</param>
        /// <param name="right">Правый операнд.</param>
        /// <returns>Результат сравнения.</returns>
        public static bool operator <(NumberCalculated<TNumber> left, NumberCalculated<TNumber> right)
        {
            ArgumentNullException.ThrowIfNull(left);
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Оператор меньше или равен.
        /// </summary>
        /// <param name="left">Левый операнд.</param>
        /// <param name="right">Правый операнд.</param>
        /// <returns>Результат сравнения.</returns>
        public static bool operator <=(NumberCalculated<TNumber> left, NumberCalculated<TNumber> right)
        {
            ArgumentNullException.ThrowIfNull(left);
            return left.CompareTo(right) <= 0;
        }

        /// <summary>
        /// Оператор больше.
        /// </summary>
        /// <param name="left">Левый операнд.</param>
        /// <param name="right">Правый операнд.</param>
        /// <returns>Результат сравнения.</returns>
        public static bool operator >(NumberCalculated<TNumber> left, NumberCalculated<TNumber> right)
        {
            ArgumentNullException.ThrowIfNull(left);
            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Оператор больше или равен.
        /// </summary>
        /// <param name="left">Левый операнд.</param>
        /// <param name="right">Правый операнд.</param>
        /// <returns>Результат сравнения.</returns>
        public static bool operator >=(NumberCalculated<TNumber> left, NumberCalculated<TNumber> right)
        {
            ArgumentNullException.ThrowIfNull(left);
            return left.CompareTo(right) >= 0;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Создает копию объекта без привязки к владельцу.
        /// </summary>
        /// <returns>Копия объекта.</returns>
        public virtual NumberCalculated<TNumber> Clone(bool keepOwner = false)
        {
            return new NumberCalculated<TNumber>(this, keepOwner);
        }

        /// <summary>
        /// Создает копию объекта без привязки к владельцу.
        /// </summary>
        /// <returns>Копия объекта.</returns>
        object ICloneable.Clone() => Clone(keepOwner: false);

        /// <summary>
        /// Проверяет равенство объектов.
        /// </summary>
        /// <param name="other">Объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public bool Equals(NumberCalculated<TNumber>? other)
        {
            if (other is null)
                return false;
            if (ReferenceEquals(this, other))
                return true;

            return _notCalculation == other._notCalculation
                && EqualityComparer<TNumber>.Default.Equals(_value, other._value)
                && EqualityComparer<TNumber>.Default.Equals(_supplement, other._supplement);
        }

        /// <summary>
        /// Проверяет равенство объектов.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public override bool Equals(object? obj) => Equals(obj as NumberCalculated<TNumber>);

        /// <summary>
        /// Получает хэш-код объекта.
        /// </summary>
        /// <returns>Хэш-код объекта.</returns>
        public override int GetHashCode() => HashCode.Combine(_value, _supplement, _notCalculation);

        /// <summary>
        /// Сравнивает объекты.
        /// </summary>
        /// <param name="other">Объект для сравнения.</param>
        /// <returns>Результат сравнения.</returns>
        public int CompareTo(NumberCalculated<TNumber>? other)
        {
            if (other is null)
                return 1;

            return CalculatedValue.CompareTo(other.CalculatedValue);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление вычисленного значения.</returns>
        public override string ToString() => CalculatedValue.ToString() ?? string.Empty;
        #endregion
    }

    /// <summary>
    /// Класс, содержащий целое значение (<see cref="int"/>) и дополнительные свойства для его управления.
    /// </summary>
    public class IntCalculated : NumberCalculated<int>
    {
        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public IntCalculated() : base()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="value">Базовое значение.</param>
        /// <param name="supplement">Смещение базового значения.</param>
        /// <param name="notCalculation">Не учитывать параметр в расчетах.</param>
        /// <param name="owner">Владелец значения.</param>
        public IntCalculated(int value, int supplement = 0, bool notCalculation = false, ILotusOwnerObject? owner = null)
            : base(value, supplement, notCalculation, owner)
        {
        }

        /// <summary>
        /// Конструктор копирования.
        /// </summary>
        /// <param name="source">Исходный объект.</param>
        /// <param name="keepOwner">Сохранять ли ссылку на владельца.</param>
        public IntCalculated(NumberCalculated<int> source, bool keepOwner = false)
            : base(source, keepOwner)
        {
        }
        #endregion

        #region Operators
        /// <summary>
        /// Неявное преобразование в вычисленное значение <see cref="int"/>.
        /// </summary>
        /// <param name="item">Объект для преобразования.</param>
        /// <returns>Вычисленное значение.</returns>
        public static implicit operator int(IntCalculated item)
        {
            ArgumentNullException.ThrowIfNull(item);
            return item.CalculatedValue;
        }

        /// <summary>
        /// Явное преобразование из значения <see cref="int"/>.
        /// </summary>
        /// <param name="value">Значение для преобразования.</param>
        /// <returns>Объект класса <see cref="IntCalculated"/>.</returns>
        public static explicit operator IntCalculated(int value) => new(value);
        #endregion

        #region System methods
        /// <summary>
        /// Создает копию объекта без привязки к владельцу.
        /// </summary>
        /// <returns>Копия объекта.</returns>
        public override IntCalculated Clone(bool keepOwner = false)
        {
            return new IntCalculated(this, keepOwner);
        }
        #endregion
    }

    /// <summary>
    /// Класс, содержащий вещественное значение одинарной точности (<see cref="float"/>) и дополнительные свойства для его управления.
    /// </summary>
    public class FloatCalculated : NumberCalculated<float>
    {
        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public FloatCalculated() : base()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="value">Базовое значение.</param>
        /// <param name="supplement">Смещение базового значения.</param>
        /// <param name="notCalculation">Не учитывать параметр в расчетах.</param>
        /// <param name="owner">Владелец значения.</param>
        public FloatCalculated(float value, float supplement = 0f, bool notCalculation = false, ILotusOwnerObject? owner = null)
            : base(value, supplement, notCalculation, owner)
        {
        }

        /// <summary>
        /// Конструктор копирования.
        /// </summary>
        /// <param name="source">Исходный объект.</param>
        /// <param name="keepOwner">Сохранять ли ссылку на владельца.</param>
        public FloatCalculated(NumberCalculated<float> source, bool keepOwner = false)
            : base(source, keepOwner)
        {
        }
        #endregion

        #region Operators
        /// <summary>
        /// Неявное преобразование в вычисленное значение <see cref="float"/>.
        /// </summary>
        /// <param name="item">Объект для преобразования.</param>
        /// <returns>Вычисленное значение.</returns>
        public static implicit operator float(FloatCalculated item)
        {
            ArgumentNullException.ThrowIfNull(item);
            return item.CalculatedValue;
        }

        /// <summary>
        /// Явное преобразование из значения <see cref="float"/>.
        /// </summary>
        /// <param name="value">Значение для преобразования.</param>
        /// <returns>Объект класса <see cref="FloatCalculated"/>.</returns>
        public static explicit operator FloatCalculated(float value) => new(value);
        #endregion

        #region System methods
        /// <summary>
        /// Создает копию объекта без привязки к владельцу.
        /// </summary>
        /// <returns>Копия объекта.</returns>
        public override FloatCalculated Clone(bool keepOwner = false)
        {
            return new FloatCalculated(this, keepOwner);
        }
        #endregion
    }

    /// <summary>
    /// Класс, содержащий вещественное значение двойной точности (<see cref="double"/>) и дополнительные свойства для его управления.
    /// </summary>
    public class DoubleCalculated : NumberCalculated<double>
    {
        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public DoubleCalculated() : base()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="value">Базовое значение.</param>
        /// <param name="supplement">Смещение базового значения.</param>
        /// <param name="notCalculation">Не учитывать параметр в расчетах.</param>
        /// <param name="owner">Владелец значения.</param>
        public DoubleCalculated(double value, double supplement = 0.0, bool notCalculation = false, ILotusOwnerObject? owner = null)
            : base(value, supplement, notCalculation, owner)
        {
        }

        /// <summary>
        /// Конструктор копирования.
        /// </summary>
        /// <param name="source">Исходный объект.</param>
        /// <param name="keepOwner">Сохранять ли ссылку на владельца.</param>
        public DoubleCalculated(NumberCalculated<double> source, bool keepOwner = false)
            : base(source, keepOwner)
        {
        }
        #endregion

        #region Operators
        /// <summary>
        /// Неявное преобразование в вычисленное значение <see cref="double"/>.
        /// </summary>
        /// <param name="item">Объект для преобразования.</param>
        /// <returns>Вычисленное значение.</returns>
        public static implicit operator double(DoubleCalculated item)
        {
            ArgumentNullException.ThrowIfNull(item);
            return item.CalculatedValue;
        }

        /// <summary>
        /// Явное преобразование из значения <see cref="double"/>.
        /// </summary>
        /// <param name="value">Значение для преобразования.</param>
        /// <returns>Объект класса <see cref="DoubleCalculated"/>.</returns>
        public static explicit operator DoubleCalculated(double value) => new(value);
        #endregion

        #region System methods
        /// <summary>
        /// Создает копию объекта без привязки к владельцу.
        /// </summary>
        /// <returns>Копия объекта.</returns>
        public override DoubleCalculated Clone(bool keepOwner = false)
        {
            return new DoubleCalculated(this, keepOwner);
        }
        #endregion
    }
    /**@}*/
}