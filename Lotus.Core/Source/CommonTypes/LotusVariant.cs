using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lotus.Core
{
    /** \addtogroup CoreCommonTypes
    *@{*/
    /// <summary>
    /// Определение допустимых типов значений.
    /// </summary>
    /// <remarks>
    /// Определение стандартных типов данных значения в контексте использования универсального типа.
    /// Указанные типы данных имеют прямую поддержку в подсистеме сообщений.
    /// Также они охватывают более 90% функциональности, которая требуется в проектах с поддержкой универсального типа.
    /// Для Unity определена поддержка игровых объектов и наиболее распространённых ресурсов.
    /// </remarks>
    public enum TValueType
    {
        /// <summary>
        /// Отсутствие определенного значения.
        /// </summary>
        Void,

        /// <summary>
        /// Логический тип.
        /// </summary>
        Boolean,

        /// <summary>
        /// Целый тип.
        /// </summary>
        Integer,

        /// <summary>
        /// Перечисление.
        /// </summary>
        Enum,

        /// <summary>
        /// Вещественный тип.
        /// </summary>
        Float,

        /// <summary>
        /// Тип даты-времени.
        /// </summary>
        DateTime,

        /// <summary>
        /// Строковый тип.
        /// </summary>
        String,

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
        Vector4D,

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Игровой объект.
        /// </summary>
        GameObject,

        /// <summary>
        /// Ресурс Unity - двухмерная текстура.
        /// </summary>
        Texture2D,

        /// <summary>
        /// Ресурс Unity - спрайт.
        /// </summary>
        Sprite,

        /// <summary>
        /// Ресурс Unity - трехмерная модель.
        /// </summary>
        Model,

        /// <summary>
        /// Ресурс Unity - текстовые или бинарные данные.
        /// </summary>
        TextAsset,
#endif
        /// <summary>
        /// Базовый объект.
        /// </summary>
        SysObject
    }

    /// <summary>
    /// Универсальный тип данных.
    /// </summary>
    /// <remarks>
    /// Реализация универсального типа данных с поддержкой сериализации на уровне Unity и System.Text.Json.
    /// Данный тип хранит один из возможных предопределённых типов данных.
    /// При установке владельца интерфейса для уведомлений, объект уведомляет об изменении своих свойств.
    /// </remarks>
    [Serializable]
    [JsonConverter(typeof(VariantJsonConverter))]
    public class CVariant : IEquatable<CVariant>, IComparable<CVariant>, ILotusOwnedObject, ICloneable
    {
        #region Static methods
        /// <summary>
        /// Десериализация универсального типа данных из строки.
        /// </summary>
        /// <param name="data">Строка данных.</param>
        /// <returns>Универсальный тип данных.</returns>
        public static CVariant DeserializeFromString(string data)
        {
            if (string.IsNullOrEmpty(data))
            {
                return new CVariant();
            }

            if (data.StartsWith("[") && data.EndsWith("]"))
            {
                var typeName = data.Substring(1, data.Length - 2);
                if (Enum.TryParse<TValueType>(typeName, out var valueType))
                {
                    return new CVariant { _valueType = valueType };
                }
            }

            return new CVariant();
        }
        #endregion

        #region Fields
#if UNITY_2017_1_OR_NEWER
        [UnityEngine.SerializeField]
#endif
        protected internal TValueType _valueType;

#if UNITY_2017_1_OR_NEWER
        [UnityEngine.SerializeField]
#endif
        protected internal string _stringData = string.Empty;

#if UNITY_2017_1_OR_NEWER
        [UnityEngine.SerializeField]
        protected internal UnityEngine.Vector4 _numberData;
#else
        internal Vector4 _numberData;
#endif

        protected internal object? _referenceData;

#if UNITY_2017_1_OR_NEWER
        [UnityEngine.SerializeField]
        protected internal UnityEngine.Object? _unityData;
#endif

        [NonSerialized]
        protected internal ILotusOwnerObject? _owner;
        #endregion

        #region Helpers (Unified Vector4 access)
        /// <summary>
        /// Координата X.
        /// </summary>
        public float NumberX
        {
#if UNITY_2017_1_OR_NEWER
            get => _numberData.x;
            set => _numberData.x = value;
#else
            get => _numberData.X;
            set => _numberData.X = value;
#endif
        }

        /// <summary>
        /// Координата Y.
        /// </summary>
        public float NumberY
        {
#if UNITY_2017_1_OR_NEWER
            get => _numberData.y;
            set => _numberData.y = value;
#else
            get => _numberData.Y;
            set => _numberData.Y = value;
#endif
        }

        /// <summary>
        /// Координата Z.
        /// </summary>
        public float NumberZ
        {
#if UNITY_2017_1_OR_NEWER
            get => _numberData.z;
            set => _numberData.z = value;
#else
            get => _numberData.Z;
            set => _numberData.Z = value;
#endif
        }

        /// <summary>
        /// Координата W.
        /// </summary>
        public float NumberW
        {
#if UNITY_2017_1_OR_NEWER
            get => _numberData.w;
            set => _numberData.w = value;
#else
            get => _numberData.W;
            set => _numberData.W = value;
#endif
        }

        private void ResetStorage()
        {
            _stringData = string.Empty;
            _numberData = default;
            _referenceData = null;
#if UNITY_2017_1_OR_NEWER
            _unityData = null;
#endif
        }
        #endregion

        #region Properties
        /// <summary>
        /// Тип данных значения.
        /// </summary>
        public TValueType ValueType
        {
            get => _valueType;
            set
            {
                if (_valueType != value)
                {
                    _valueType = value;
                    _owner?.OnNotifyUpdated(this, _valueType, nameof(ValueType));
                }
            }
        }

        /// <summary>
        /// Логический тип.
        /// </summary>
        public bool BooleanValue
        {
            get => NumberX == 1f;
            set
            {
                ResetStorage();
                NumberX = value ? 1f : 0f;
                _valueType = TValueType.Boolean;
                _owner?.OnNotifyUpdated(this, value, nameof(BooleanValue));
            }
        }

        /// <summary>
        /// Целый тип.
        /// </summary>
        public int IntegerValue
        {
            get => (int)NumberX;
            set
            {
                ResetStorage();
                NumberX = value;
                _valueType = TValueType.Integer;
                _owner?.OnNotifyUpdated(this, value, nameof(IntegerValue));
            }
        }

        /// <summary>
        /// Перечисление.
        /// </summary>
        /// <remarks>
        /// Имя реального типа сохраняется в поле <see cref="_stringData"/>.
        /// </remarks>
        public Enum? EnumValue
        {
            get => _referenceData is Enum enumVal ? enumVal : null;
            set
            {
                ResetStorage();
                _referenceData = value;
                _valueType = TValueType.Enum;
                if (value != null)
                {
                    _stringData = value.GetType().FullName ?? value.GetType().Name;
                }
                _owner?.OnNotifyUpdated(this, value, nameof(EnumValue));
            }
        }

        /// <summary>
        /// Вещественный тип.
        /// </summary>
        public float FloatValue
        {
            get => NumberX;
            set
            {
                ResetStorage();
                NumberX = value;
                _valueType = TValueType.Float;
                _owner?.OnNotifyUpdated(this, value, nameof(FloatValue));
            }
        }

        /// <summary>
        /// Тип даты-времени.
        /// </summary>
        public DateTime DateTimeValue
        {
            get
            {
                if (DateTime.TryParseExact(_stringData, "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var exact))
                {
                    return exact;
                }
                return XDateTimeConverter.Parse(_stringData);
            }
            set
            {
                ResetStorage();
                _stringData = value.ToString("O", CultureInfo.InvariantCulture);
                _valueType = TValueType.DateTime;
                _owner?.OnNotifyUpdated(this, value, nameof(DateTimeValue));
            }
        }

        /// <summary>
        /// Строковый тип.
        /// </summary>
        public string StringValue
        {
            get => _stringData;
            set
            {
                ResetStorage();
                _stringData = value ?? string.Empty;
                _valueType = TValueType.String;
                _owner?.OnNotifyUpdated(this, _stringData, nameof(StringValue));
            }
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Двухмерный объект данных.
        /// </summary>
        public UnityEngine.Vector2 Vector2DValue
        {
            get => new UnityEngine.Vector2(_numberData.x, _numberData.y);
            set
            {
                ResetStorage();
                _numberData = value;
                _valueType = TValueType.Vector2D;
                _owner?.OnNotifyUpdated(this, value, nameof(Vector2DValue));
            }
        }

        /// <summary>
        /// Трехмерный объект данных.
        /// </summary>
        public UnityEngine.Vector3 Vector3DValue
        {
            get => new UnityEngine.Vector3(_numberData.x, _numberData.y, _numberData.z);
            set
            {
                ResetStorage();
                _numberData = value;
                _valueType = TValueType.Vector3D;
                _owner?.OnNotifyUpdated(this, value, nameof(Vector3DValue));
            }
        }

        /// <summary>
        /// Четырехмерный объект данных.
        /// </summary>
        public UnityEngine.Vector4 Vector4DValue
        {
            get => _numberData;
            set
            {
                ResetStorage();
                _numberData = value;
                _valueType = TValueType.Vector4D;
                _owner?.OnNotifyUpdated(this, value, nameof(Vector4DValue));
            }
        }

        /// <summary>
        /// Цвет.
        /// </summary>
        public UnityEngine.Color ColorValue
        {
            get => new UnityEngine.Color(_numberData.x, _numberData.y, _numberData.z, _numberData.w);
            set
            {
                ResetStorage();
                _numberData = new UnityEngine.Vector4(value.r, value.g, value.b, value.a);
                _valueType = TValueType.Color;
                _owner?.OnNotifyUpdated(this, value, nameof(ColorValue));
            }
        }
#else
        /// <summary>
        /// Двухмерный объект данных.
        /// </summary>
        public Vector2 Vector2DValue
        {
            get => new Vector2(_numberData.X, _numberData.Y);
            set
            {
                ResetStorage();
                _numberData = new Vector4(value.X, value.Y, 0f, 0f);
                _valueType = TValueType.Vector2D;
                _owner?.OnNotifyUpdated(this, value, nameof(Vector2DValue));
            }
        }

        /// <summary>
        /// Трехмерный объект данных.
        /// </summary>
        public Vector3 Vector3DValue
        {
            get => new Vector3(_numberData.X, _numberData.Y, _numberData.Z);
            set
            {
                ResetStorage();
                _numberData = new Vector4(value.X, value.Y, value.Z, 0f);
                _valueType = TValueType.Vector3D;
                _owner?.OnNotifyUpdated(this, value, nameof(Vector3DValue));
            }
        }

        /// <summary>
        /// Четырехмерный объект данных.
        /// </summary>
        public Vector4 Vector4DValue
        {
            get => _numberData;
            set
            {
                ResetStorage();
                _numberData = value;
                _valueType = TValueType.Vector4D;
                _owner?.OnNotifyUpdated(this, value, nameof(Vector4DValue));
            }
        }

        /// <summary>
        /// Цвет.
        /// </summary>
        public TColor ColorValue
        {
            get => new TColor((byte)_numberData.X, (byte)_numberData.Y, (byte)_numberData.Z, (byte)_numberData.W);
            set
            {
                ResetStorage();
                _numberData = new Vector4(value.R, value.G, value.B, value.A);
                _valueType = TValueType.Color;
                _owner?.OnNotifyUpdated(this, value, nameof(ColorValue));
            }
        }
#endif

        /// <summary>
        /// Базовый объект.
        /// </summary>
        /// <remarks>
        /// Имя реального типа объекта сохраняется в поле <see cref="_stringData"/>.
        /// </remarks>
        public object? SysObject
        {
            get => _referenceData;
            set
            {
                ResetStorage();
                _referenceData = value;
                _valueType = TValueType.SysObject;
                if (value != null)
                {
                    _stringData = value.GetType().FullName ?? value.GetType().Name;
                }
                _owner?.OnNotifyUpdated(this, value, nameof(SysObject));
            }
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Игровой объект.
        /// </summary>
        public UnityEngine.GameObject? GameObjectValue
        {
            get => _unityData as UnityEngine.GameObject;
            set
            {
                ResetStorage();
                _unityData = value;
                _valueType = TValueType.GameObject;
                _owner?.OnNotifyUpdated(this, value, nameof(GameObjectValue));
            }
        }

        /// <summary>
        /// Ресурс Unity - двухмерная текстура.
        /// </summary>
        public UnityEngine.Texture2D? Texture2DValue
        {
            get => _unityData as UnityEngine.Texture2D;
            set
            {
                ResetStorage();
                _unityData = value;
                _valueType = TValueType.Texture2D;
                _owner?.OnNotifyUpdated(this, value, nameof(Texture2DValue));
            }
        }

        /// <summary>
        /// Ресурс Unity - спрайт.
        /// </summary>
        public UnityEngine.Sprite? SpriteValue
        {
            get => _unityData as UnityEngine.Sprite;
            set
            {
                ResetStorage();
                _unityData = value;
                _valueType = TValueType.Sprite;
                _owner?.OnNotifyUpdated(this, value, nameof(SpriteValue));
            }
        }

        /// <summary>
        /// Ресурс Unity - трехмерная модель.
        /// </summary>
        public UnityEngine.GameObject? ModelValue
        {
            get => _unityData as UnityEngine.GameObject;
            set
            {
                ResetStorage();
                _unityData = value;
                _valueType = TValueType.Model;
                _owner?.OnNotifyUpdated(this, value, nameof(ModelValue));
            }
        }

        /// <summary>
        /// Ресурс Unity - текстовые или бинарные данные.
        /// </summary>
        public UnityEngine.TextAsset? TextAssetValue
        {
            get => _unityData as UnityEngine.TextAsset;
            set
            {
                ResetStorage();
                _unityData = value;
                _valueType = TValueType.TextAsset;
                _owner?.OnNotifyUpdated(this, value, nameof(TextAssetValue));
            }
        }
#endif

        /// <summary>
        /// Владелец.
        /// </summary>
        public ILotusOwnerObject? IOwner
        {
            get => _owner;
            set => _owner = value;
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует данные универсального типа нулевыми значениями.
        /// </summary>
        public CVariant()
        {
            _valueType = TValueType.Void;
        }

        /// <summary>
        /// Конструктор инициализирует данные универсального типа указанным объектом.
        /// </summary>
        /// <param name="obj">Объект.</param>
        public CVariant(object? obj)
        {
            Set(obj);
        }
        #endregion

        #region System methods
        /// <summary>
        /// Проверка равенства двух вариантов.
        /// </summary>
        /// <param name="other">Другой вариант для сравнения.</param>
        /// <returns>True, если варианты равны, false в противном случае.</returns>
        public bool Equals(CVariant? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            if (_valueType != other._valueType) return false;

            return _valueType switch
            {
                TValueType.Void => true,
                TValueType.Boolean => BooleanValue == other.BooleanValue,
                TValueType.Integer => IntegerValue == other.IntegerValue,
                TValueType.Float => FloatValue.Equals(other.FloatValue),
                TValueType.DateTime => DateTimeValue.Equals(other.DateTimeValue),
                TValueType.String => string.Equals(_stringData, other._stringData, StringComparison.Ordinal),
                TValueType.Enum => Equals(_referenceData, other._referenceData),
                TValueType.Color or TValueType.Vector2D or TValueType.Vector3D or TValueType.Vector4D => _numberData.Equals(other._numberData),
#if UNITY_2017_1_OR_NEWER
                TValueType.GameObject or TValueType.Texture2D or TValueType.Sprite or TValueType.Model or TValueType.TextAsset => _unityData == other._unityData,
#endif
                TValueType.SysObject => Equals(_referenceData, other._referenceData),
                _ => false
            };
        }

        /// <summary>
        /// Проверка равенства двух вариантов.
        /// </summary>
        /// <param name="obj">Другой вариант для сравнения.</param>
        /// <returns>True, если варианты равны, false в противном случае.</returns>
        public override bool Equals(object? obj) => Equals(obj as CVariant);

        /// <summary>
        /// Сравнение универсальных типов данных для упорядочивания.
        /// </summary>
        /// <param name="other">Другой вариант для сравнения.</param>
        /// <returns>0, если варианты равны, 1, если текущий вариант больше, -1, если текущий вариант меньше.</returns>
        public int CompareTo(CVariant? other)
        {
            if (other is null) return 1;
            if (_valueType != other._valueType) return _valueType.CompareTo(other._valueType);

            switch (_valueType)
            {
                case TValueType.Void:
                    return 0;
                case TValueType.Boolean:
                    return BooleanValue.CompareTo(other.BooleanValue);
                case TValueType.Integer:
                    return IntegerValue.CompareTo(other.IntegerValue);
                case TValueType.Enum:
                    if (_referenceData is IComparable compEnum) return compEnum.CompareTo(other._referenceData);
                    return string.CompareOrdinal(_referenceData?.ToString(), other._referenceData?.ToString());
                case TValueType.Float:
                    return FloatValue.CompareTo(other.FloatValue);
                case TValueType.DateTime:
                    return DateTimeValue.CompareTo(other.DateTimeValue);
                case TValueType.String:
                    return string.CompareOrdinal(StringValue, other.StringValue);
                case TValueType.Color:
#if UNITY_2017_1_OR_NEWER
                    var c1 = ColorValue;
                    var c2 = other.ColorValue;
                    var rCmp = c1.r.CompareTo(c2.r);
                    if (rCmp != 0) return rCmp;
                    var gCmp = c1.g.CompareTo(c2.g);
                    if (gCmp != 0) return gCmp;
                    var bCmp = c1.b.CompareTo(c2.b);
                    return bCmp != 0 ? bCmp : c1.a.CompareTo(c2.a);
#else
                    return ColorValue.CompareTo(other.ColorValue);
#endif
                case TValueType.Vector2D:
                case TValueType.Vector3D:
                case TValueType.Vector4D:
                    var xCmp = NumberX.CompareTo(other.NumberX);
                    if (xCmp != 0) return xCmp;
                    var yCmp = NumberY.CompareTo(other.NumberY);
                    if (yCmp != 0) return yCmp;
                    var zCmp = NumberZ.CompareTo(other.NumberZ);
                    return zCmp != 0 ? zCmp : NumberW.CompareTo(other.NumberW);
#if UNITY_2017_1_OR_NEWER
                case TValueType.GameObject:
                case TValueType.Texture2D:
                case TValueType.Sprite:
                case TValueType.Model:
                case TValueType.TextAsset:
                    var nameA = _unityData != null ? _unityData.name : null;
                    var nameB = other._unityData != null ? other._unityData.name : null;
                    return string.CompareOrdinal(nameA, nameB);
#endif
                case TValueType.SysObject:
                    if (_referenceData is IComparable compObj) return compObj.CompareTo(other._referenceData);
                    return string.CompareOrdinal(_referenceData?.ToString(), other._referenceData?.ToString());
                default:
                    return 0;
            }
        }

        /// <summary>
        /// Получение хеш-кода объекта универсального типа данных.
        /// </summary>
        /// <returns>Хэш-код объекта.</returns>
        public override int GetHashCode()
        {
#if UNITY_2017_1_OR_NEWER
            return HashCode.Combine(_valueType, _numberData, _stringData, _referenceData, _unityData);
#else
            return HashCode.Combine(_valueType, _numberData, _stringData, _referenceData);
#endif
        }

        /// <summary>
        /// Полное копирование объекта универсального типа данных (без переноса владельца).
        /// </summary>
        /// <returns>Копия объекта.</returns>
        public object Clone()
        {
            var copy = (CVariant)MemberwiseClone();
            copy._owner = null;
            return copy;
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление объекта.</returns>
        public override string ToString()
        {
            return _valueType switch
            {
                TValueType.Void => nameof(TValueType.Void),
                TValueType.Boolean => BooleanValue.ToString(),
                TValueType.Integer => IntegerValue.ToString(CultureInfo.InvariantCulture),
                TValueType.Enum => _referenceData?.ToString() ?? string.Empty,
                TValueType.Float => FloatValue.ToString(CultureInfo.InvariantCulture),
                TValueType.DateTime => DateTimeValue.ToString("O", CultureInfo.InvariantCulture),
                TValueType.String => StringValue,
                TValueType.Color => ColorValue.ToString(),
                TValueType.Vector2D => Vector2DValue.ToString(),
                TValueType.Vector3D => Vector3DValue.ToString(),
                TValueType.Vector4D => Vector4DValue.ToString(),
#if UNITY_2017_1_OR_NEWER
                TValueType.GameObject or TValueType.Texture2D or TValueType.Sprite or TValueType.Model or TValueType.TextAsset
                    => _unityData != null ? _unityData.name : string.Empty,
#endif
                TValueType.SysObject => _referenceData?.ToString() ?? string.Empty,
                _ => string.Empty
            };
        }

        /// <summary>
        /// Преобразование к текстовому представлению с форматом.
        /// </summary>
        /// <param name="format">Формат.</param>
        /// <returns>Текстовое представление объекта.</returns>
        public string ToString(string? format)
        {
            return _valueType switch
            {
                TValueType.Integer => IntegerValue.ToString(format, CultureInfo.InvariantCulture),
                TValueType.Float => FloatValue.ToString(format, CultureInfo.InvariantCulture),
                TValueType.DateTime => DateTimeValue.ToString(format ?? "O", CultureInfo.InvariantCulture),
                TValueType.Vector2D => Vector2DValue.ToString(format),
                TValueType.Vector3D => Vector3DValue.ToString(format),
                TValueType.Vector4D => Vector4DValue.ToString(format),
                _ => ToString()
            };
        }
        #endregion

        #region Operators
        /// <summary>
        /// Проверка равенства двух вариантов.
        /// </summary>
        /// <param name="left">Левый вариант для сравнения.</param>
        /// <param name="right">Правый вариант для сравнения.</param>
        /// <returns>True, если варианты равны, false в противном случае.</returns>
        public static bool operator ==(CVariant? left, CVariant? right)
        {
            if (left is null) return right is null;
            return left.Equals(right);
        }

        /// <summary>
        /// Проверка неравенства двух вариантов.
        /// </summary>
        /// <param name="left">Левый вариант для сравнения.</param>
        /// <param name="right">Правый вариант для сравнения.</param>
        /// <returns>True, если варианты не равны, false в противном случае.</returns>
        public static bool operator !=(CVariant? left, CVariant? right) => !(left == right);
        #endregion

        #region Main methods
        /// <summary>
        /// Установка значения универсального типа данных.
        /// </summary>
        /// <param name="value">Значение.</param>
        /// <returns>True, если значение установлено, false в противном случае.</returns>
        public void Set(object? value)
        {
            if (value == null)
            {
                Clear();
                return;
            }

            switch (value)
            {
                case bool b:
                    BooleanValue = b;
                    break;
                case int i:
                    IntegerValue = i;
                    break;
                case float f:
                    FloatValue = f;
                    break;
                case double d:
                    FloatValue = (float)d;
                    break;
                case DateTime dt:
                    DateTimeValue = dt;
                    break;
                case string s:
                    StringValue = s;
                    break;
                case Enum e:
                    EnumValue = e;
                    break;
#if UNITY_2017_1_OR_NEWER
                case UnityEngine.Color c:
                    ColorValue = c;
                    break;
                case UnityEngine.Color32 c32:
                    ColorValue = c32;
                    break;
                case UnityEngine.Vector2 v2:
                    Vector2DValue = v2;
                    break;
                case UnityEngine.Vector3 v3:
                    Vector3DValue = v3;
                    break;
                case UnityEngine.Vector4 v4:
                    Vector4DValue = v4;
                    break;
                case UnityEngine.GameObject go:
                    ResetStorage();
                    _unityData = go;
                    if (string.IsNullOrEmpty(go.scene.name))
                    {
                        _valueType = TValueType.Model;
                        _owner?.OnNotifyUpdated(this, go, nameof(ModelValue));
                    }
                    else
                    {
                        _valueType = TValueType.GameObject;
                        _owner?.OnNotifyUpdated(this, go, nameof(GameObjectValue));
                    }
                    break;
                case UnityEngine.Texture2D tex:
                    Texture2DValue = tex;
                    break;
                case UnityEngine.Sprite spr:
                    SpriteValue = spr;
                    break;
                case UnityEngine.TextAsset txt:
                    TextAssetValue = txt;
                    break;
#else
                case TColor tc:
                    ColorValue = tc;
                    break;
                case Vector2 v2:
                    Vector2DValue = v2;
                    break;
                case Vector3 v3:
                    Vector3DValue = v3;
                    break;
                case Vector4 v4:
                    Vector4DValue = v4;
                    break;
#endif
                default:
                    SysObject = value;
                    break;
            }
        }

        /// <summary>
        /// Установка типа универсального типа данных без значения.
        /// </summary>
        /// <param name="type">Тип.</param>
        public void Set(Type? type)
        {
            if (type == null)
            {
                Clear();
                return;
            }

            ResetStorage();

            if (type == typeof(bool))
            {
                _valueType = TValueType.Boolean;
            }
            else if (type == typeof(int))
            {
                _valueType = TValueType.Integer;
            }
            else if (type == typeof(float) || type == typeof(double))
            {
                _valueType = TValueType.Float;
            }
            else if (type == typeof(DateTime))
            {
                _valueType = TValueType.DateTime;
            }
            else if (type == typeof(string))
            {
                _valueType = TValueType.String;
            }
            else if (type.IsEnum)
            {
                _valueType = TValueType.Enum;
                _stringData = type.FullName ?? type.Name;
            }
#if UNITY_2017_1_OR_NEWER
            else if (type == typeof(UnityEngine.Color) || type == typeof(UnityEngine.Color32)) _valueType = TValueType.Color;
            else if (type == typeof(UnityEngine.Vector2)) _valueType = TValueType.Vector2D;
            else if (type == typeof(UnityEngine.Vector3)) _valueType = TValueType.Vector3D;
            else if (type == typeof(UnityEngine.Vector4)) _valueType = TValueType.Vector4D;
            else if (type == typeof(UnityEngine.GameObject)) _valueType = TValueType.GameObject;
            else if (type == typeof(UnityEngine.Texture2D)) _valueType = TValueType.Texture2D;
            else if (type == typeof(UnityEngine.Sprite)) _valueType = TValueType.Sprite;
            else if (type == typeof(UnityEngine.TextAsset)) _valueType = TValueType.TextAsset;
#else
            else if (type == typeof(TColor))
            {
                _valueType = TValueType.Color;
            }
            else if (type == typeof(Vector2))
            {
                _valueType = TValueType.Vector2D;
            }
            else if (type == typeof(Vector3))
            {
                _valueType = TValueType.Vector3D;
            }
            else if (type == typeof(Vector4))
            {
                _valueType = TValueType.Vector4D;
            }
#endif
            else
            {
                _valueType = TValueType.SysObject;
                _stringData = type.FullName ?? type.Name;
            }

            _owner?.OnNotifyUpdated(this, _valueType, nameof(ValueType));
        }

        /// <summary>
        /// Получение значения соответствующего типа.
        /// </summary>
        /// <returns>Значение.</returns>
        public object? Get()
        {
            return _valueType switch
            {
                TValueType.Void => null,
                TValueType.Boolean => BooleanValue,
                TValueType.Integer => IntegerValue,
                TValueType.Enum => _referenceData,
                TValueType.Float => FloatValue,
                TValueType.DateTime => DateTimeValue,
                TValueType.String => _stringData,
                TValueType.Color => ColorValue,
                TValueType.Vector2D => Vector2DValue,
                TValueType.Vector3D => Vector3DValue,
                TValueType.Vector4D => Vector4DValue,
#if UNITY_2017_1_OR_NEWER
                TValueType.GameObject or TValueType.Texture2D or TValueType.Sprite or TValueType.Model or TValueType.TextAsset => _unityData,
#endif
                TValueType.SysObject => _referenceData,
                _ => _referenceData
            };
        }

        /// <summary>
        /// Получение значения в виде строки.
        /// </summary>
        /// <returns>Строковое представление значения.</returns>
        public string GetAsString()
        {
            return _valueType switch
            {
                TValueType.Void => nameof(TValueType.Void),
                TValueType.Enum => _referenceData?.ToString() ?? "Null",
                TValueType.SysObject => _referenceData?.ToString() ?? "Null",
                _ => ToString()
            };
        }

        /// <summary>
        /// Очистка данных и освобождение ссылок.
        /// </summary>
        public void Clear()
        {
            ResetStorage();
            _valueType = TValueType.Void;
            _owner?.OnNotifyUpdated(this, _valueType, nameof(ValueType));
        }

        /// <summary>
        /// Сериализация типа данных в строку.
        /// </summary>
        /// <returns>Строка данных.</returns>
        public virtual string SerializeToString()
        {
            return $"[{_valueType}]";
        }
        #endregion
    }

    /// <summary>
    /// Конвертер System.Text.Json для <see cref="CVariant"/>.
    /// Для Unity-объектов в режиме редактора использует современный идентификатор <c>EntityId</c> (Unity 6.4+) / <c>GetInstanceID</c>.
    /// </summary>
    public sealed class VariantJsonConverter : JsonConverter<CVariant>
    {
        #region Static methods
        /// <summary>
        /// Применение десериализованного значения к варианту.
        /// </summary>
        /// <param name="variant">Вариант.</param>
        /// <param name="valueType">Тип значения.</param>
        /// <param name="enumTypeName">Имя типа перечисления.</param>
        /// <param name="valueElement">Элемент значения.</param>
        private static void ApplyDeserializedValue(CVariant variant, TValueType valueType, string? enumTypeName, JsonElement? valueElement)
        {
            if (valueType == TValueType.Void || valueElement is null || valueElement.Value.ValueKind == JsonValueKind.Null)
            {
                variant.ValueType = valueType;
                return;
            }

            var el = valueElement.Value;

            switch (valueType)
            {
                case TValueType.Boolean:
                    if (el.ValueKind == JsonValueKind.True || el.ValueKind == JsonValueKind.False)
                        variant.BooleanValue = el.GetBoolean();
                    break;

                case TValueType.Integer:
                    if (el.TryGetInt32(out var i))
                        variant.IntegerValue = i;
                    break;

                case TValueType.Float:
                    if (el.TryGetSingle(out var f))
                        variant.FloatValue = f;
                    break;

                case TValueType.DateTime:
                    if (el.ValueKind == JsonValueKind.String &&
                        DateTime.TryParseExact(el.GetString(), "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var dt))
                    {
                        variant.DateTimeValue = dt;
                    }
                    break;

                case TValueType.String:
                    variant.StringValue = el.GetString() ?? string.Empty;
                    break;

                case TValueType.Enum:
                    if (!string.IsNullOrEmpty(enumTypeName) && el.ValueKind == JsonValueKind.String)
                    {
                        var enumType = Type.GetType(enumTypeName);
                        if (enumType != null && enumType.IsEnum && Enum.TryParse(enumType, el.GetString(), out var parsedEnum))
                        {
                            variant.EnumValue = (Enum)parsedEnum!;
                        }
                    }
                    break;

                case TValueType.Color:
                    if (el.ValueKind == JsonValueKind.Array && el.GetArrayLength() >= 4)
                    {
#if UNITY_2017_1_OR_NEWER
                        variant.ColorValue = new UnityEngine.Color(
                            el[0].GetSingle(),
                            el[1].GetSingle(),
                            el[2].GetSingle(),
                            el[3].GetSingle());
#else
                        variant.ColorValue = new TColor(
                            el[0].GetByte(),
                            el[1].GetByte(),
                            el[2].GetByte(),
                            el[3].GetByte());
#endif
                    }
                    break;

                case TValueType.Vector2D:
                    if (el.ValueKind == JsonValueKind.Array && el.GetArrayLength() >= 2)
                    {
#if UNITY_2017_1_OR_NEWER
                        variant.Vector2DValue = new UnityEngine.Vector2(el[0].GetSingle(), el[1].GetSingle());
#else
                        variant.Vector2DValue = new Vector2(el[0].GetSingle(), el[1].GetSingle());
#endif
                    }
                    break;

                case TValueType.Vector3D:
                    if (el.ValueKind == JsonValueKind.Array && el.GetArrayLength() >= 3)
                    {
#if UNITY_2017_1_OR_NEWER
                        variant.Vector3DValue = new UnityEngine.Vector3(el[0].GetSingle(), el[1].GetSingle(), el[2].GetSingle());
#else
                        variant.Vector3DValue = new Vector3(el[0].GetSingle(), el[1].GetSingle(), el[2].GetSingle());
#endif
                    }
                    break;

                case TValueType.Vector4D:
                    if (el.ValueKind == JsonValueKind.Array && el.GetArrayLength() >= 4)
                    {
#if UNITY_2017_1_OR_NEWER
                        variant.Vector4DValue = new UnityEngine.Vector4(el[0].GetSingle(), el[1].GetSingle(), el[2].GetSingle(), el[3].GetSingle());
#else
                        variant.Vector4DValue = new Vector4(el[0].GetSingle(), el[1].GetSingle(), el[2].GetSingle(), el[3].GetSingle());
#endif
                    }
                    break;

#if UNITY_2017_1_OR_NEWER
                case TValueType.GameObject:
                case TValueType.Texture2D:
                case TValueType.Sprite:
                case TValueType.Model:
                case TValueType.TextAsset:
#if UNITY_EDITOR
                    if (el.ValueKind == JsonValueKind.Number)
                    {
#if UNITY_6000_4_OR_NEWER
                        if (el.TryGetUInt64(out var rawId) && rawId != 0)
                        {
                            var entityId = UnityEngine.EntityId.FromULong(rawId);
                            variant._unityData = UnityEditor.EditorUtility.EntityIdToObject(entityId);
                        }
#else
                        if (el.TryGetInt32(out var instanceId) && instanceId != 0)
                        {
                            variant._unityData = UnityEditor.EditorUtility.InstanceIDToObject(instanceId);
                        }
#endif
                    }
#endif
                    variant.ValueType = valueType;
                    break;
#endif

                case TValueType.SysObject:
                    if (el.ValueKind == JsonValueKind.String)
                    {
                        variant.SysObject = el.GetString();
                    }
                    break;
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Чтение варианта из JSON.
        /// </summary>
        /// <param name="reader">Читатель JSON.</param>
        /// <param name="typeToConvert">Тип для преобразования.</param>
        /// <param name="options">Опции сериализации.</param>
        /// <returns>Вариант.</returns>
        public override CVariant? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            if (reader.TokenType != JsonTokenType.StartObject)
            {
                throw new JsonException($"Ожидался объект JSON для {nameof(CVariant)}.");
            }

            var variant = new CVariant();
            var valueType = TValueType.Void;
            string? enumTypeName = null;
            JsonElement? valueElement = null;

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    break;
                }

                if (reader.TokenType != JsonTokenType.PropertyName)
                {
                    continue;
                }

                var propName = reader.GetString();
                reader.Read();

                if (string.Equals(propName, "type", StringComparison.OrdinalIgnoreCase))
                {
                    if (reader.TokenType == JsonTokenType.String &&
                        Enum.TryParse<TValueType>(reader.GetString(), true, out var parsedType))
                    {
                        valueType = parsedType;
                    }
                    else if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out var intType))
                    {
                        valueType = (TValueType)intType;
                    }
                }
                else if (string.Equals(propName, "enumType", StringComparison.OrdinalIgnoreCase))
                {
                    enumTypeName = reader.GetString();
                }
                else if (string.Equals(propName, "value", StringComparison.OrdinalIgnoreCase))
                {
                    using var doc = JsonDocument.ParseValue(ref reader);
                    valueElement = doc.RootElement.Clone();
                }
                else
                {
                    reader.Skip();
                }
            }

            ApplyDeserializedValue(variant, valueType, enumTypeName, valueElement);
            return variant;
        }

        /// <summary>
        /// Запись варианта в JSON.
        /// </summary>
        /// <param name="writer">Писатель JSON.</param>
        /// <param name="value">Вариант.</param>
        /// <param name="options">Опции сериализации.</param>
        public override void Write(Utf8JsonWriter writer, CVariant value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString("type", value.ValueType.ToString());

            switch (value.ValueType)
            {
                case TValueType.Void:
                    writer.WriteNull("value");
                    break;

                case TValueType.Boolean:
                    writer.WriteBoolean("value", value.BooleanValue);
                    break;

                case TValueType.Integer:
                    writer.WriteNumber("value", value.IntegerValue);
                    break;

                case TValueType.Float:
                    writer.WriteNumber("value", value.FloatValue);
                    break;

                case TValueType.DateTime:
                    writer.WriteString("value", value.DateTimeValue.ToString("O", CultureInfo.InvariantCulture));
                    break;

                case TValueType.String:
                    writer.WriteString("value", value.StringValue);
                    break;

                case TValueType.Enum:
                    if (value.EnumValue is Enum enumVal)
                    {
                        writer.WriteString("enumType", enumVal.GetType().AssemblyQualifiedName);
                        writer.WriteString("value", enumVal.ToString());
                    }
                    else
                    {
                        writer.WriteNull("value");
                    }
                    break;

                case TValueType.Color:
                    writer.WritePropertyName("value");
                    writer.WriteStartArray();
#if UNITY_2017_1_OR_NEWER
                    var c = value.ColorValue;
                    writer.WriteNumberValue(c.r);
                    writer.WriteNumberValue(c.g);
                    writer.WriteNumberValue(c.b);
                    writer.WriteNumberValue(c.a);
#else
                    var c = value.ColorValue;
                    writer.WriteNumberValue(c.R);
                    writer.WriteNumberValue(c.G);
                    writer.WriteNumberValue(c.B);
                    writer.WriteNumberValue(c.A);
#endif
                    writer.WriteEndArray();
                    break;

                case TValueType.Vector2D:
                    writer.WritePropertyName("value");
                    writer.WriteStartArray();
                    writer.WriteNumberValue(value.NumberX);
                    writer.WriteNumberValue(value.NumberY);
                    writer.WriteEndArray();
                    break;

                case TValueType.Vector3D:
                    writer.WritePropertyName("value");
                    writer.WriteStartArray();
                    writer.WriteNumberValue(value.NumberX);
                    writer.WriteNumberValue(value.NumberY);
                    writer.WriteNumberValue(value.NumberZ);
                    writer.WriteEndArray();
                    break;

                case TValueType.Vector4D:
                    writer.WritePropertyName("value");
                    writer.WriteStartArray();
                    writer.WriteNumberValue(value.NumberX);
                    writer.WriteNumberValue(value.NumberY);
                    writer.WriteNumberValue(value.NumberZ);
                    writer.WriteNumberValue(value.NumberW);
                    writer.WriteEndArray();
                    break;

#if UNITY_2017_1_OR_NEWER
                case TValueType.GameObject:
                case TValueType.Texture2D:
                case TValueType.Sprite:
                case TValueType.Model:
                case TValueType.TextAsset:
#if UNITY_EDITOR
                    if (value._unityData != null)
                    {
#if UNITY_6000_4_OR_NEWER
                        var entityId = value._unityData.GetEntityId();
                        writer.WriteNumber("value", UnityEngine.EntityId.ToULong(entityId));
#else
                        writer.WriteNumber("value", value._unityData.GetInstanceID());
#endif
                    }
                    else
                    {
                        writer.WriteNull("value");
                    }
#else
                    writer.WriteNull("value");
#endif
                    break;
#endif

                case TValueType.SysObject:
                    if (value.SysObject != null)
                    {
                        writer.WriteString("value", value.SysObject.ToString());
                    }
                    else
                    {
                        writer.WriteNull("value");
                    }
                    break;
            }

            writer.WriteEndObject();
        }
        #endregion
    }
    /**@}*/
}