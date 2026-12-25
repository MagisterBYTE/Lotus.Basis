using System;
using System.Collections.Generic;

namespace Lotus.Core
{
    /**
     * \defgroup CoreTypedef Подсистема константных типов
     * \ingroup Core
     * \brief Подсистема константных типов реализует тип, объекты которого создаются один раз и сравниваются по значению.
     * @{
     */
    /// <summary>
    /// Базовый класс для формирования константного типа на основании перечисления.
    /// </summary>
    /// <typeparam name="TEnum">Тип перечисления.</typeparam>
    public abstract class TypedefObject<TEnum> : PropertyChangedBase,
        IEquatable<TypedefObject<TEnum>>,
        IEquatable<TEnum>
        where TEnum : struct, Enum
    {
        #region Fields
        private readonly TEnum _type;
        #endregion

        #region Properties
        /// <summary>
        /// Перечисление соответствующего типа.
        /// </summary>
        public TEnum Type
        {
            get { return _type; }
            init { _type = value; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        protected TypedefObject()
        {
            _type = default;
        }

        /// <summary>
        /// Конструктор инициализирует объект указанным значением перечисления.
        /// </summary>
        /// <param name="type">Значение перечисления.</param>
        protected TypedefObject(TEnum type)
        {
            _type = type;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Проверка равенства объектов по значению.
        /// </summary>
        /// <param name="obj">Сравниваемый объект.</param>
        /// <returns>Статус равенства объектов.</returns>
        public override bool Equals(object? obj)
        {
            if (obj is TypedefObject<TEnum> other)
            {
                return Equals(other);
            }

            if (obj is TEnum enumValue)
            {
                return Equals(enumValue);
            }

            return false;
        }

        /// <summary>
        /// Проверка равенства объектов по значению.
        /// </summary>
        /// <param name="other">Сравниваемый объект.</param>
        /// <returns>Статус равенства объектов.</returns>
        public bool Equals(TypedefObject<TEnum>? other)
        {
            if (other is null)
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return EqualityComparer<TEnum>.Default.Equals(_type, other._type);
        }

        /// <summary>
        /// Проверка равенства объекта со значением перечисления.
        /// </summary>
        /// <param name="other">Значение перечисления.</param>
        /// <returns>Статус равенства объектов.</returns>
        public bool Equals(TEnum other)
        {
            return EqualityComparer<TEnum>.Default.Equals(_type, other);
        }

        /// <summary>
        /// Получение хеш-кода объекта.
        /// </summary>
        /// <returns>Хеш-код объекта.</returns>
        public override int GetHashCode()
        {
            return EqualityComparer<TEnum>.Default.GetHashCode(_type);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление.</returns>
        public override string ToString()
        {
            return $"Type: {_type}";
        }
        #endregion

        #region Operators
        /// <summary>
        /// Неявное преобразование в базовое перечисление.
        /// </summary>
        /// <param name="obj">Объект константного типа.</param>
        public static implicit operator TEnum(TypedefObject<TEnum>? obj)
        {
            return obj is not null ? obj._type : default;
        }

        /// <summary>
        /// Сравнение двух объектов на равенство.
        /// </summary>
        public static bool operator ==(TypedefObject<TEnum>? left, TypedefObject<TEnum>? right)
        {
            if (left is null)
            {
                return right is null;
            }

            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение двух объектов на неравенство.
        /// </summary>
        public static bool operator !=(TypedefObject<TEnum>? left, TypedefObject<TEnum>? right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Сравнение объекта и значения перечисления на равенство.
        /// </summary>
        public static bool operator ==(TypedefObject<TEnum>? left, TEnum right)
        {
            return left is not null && left.Equals(right);
        }

        /// <summary>
        /// Сравнение объекта и значения перечисления на неравенство.
        /// </summary>
        public static bool operator !=(TypedefObject<TEnum>? left, TEnum right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Сравнение значения перечисления и объекта на равенство.
        /// </summary>
        public static bool operator ==(TEnum left, TypedefObject<TEnum>? right)
        {
            return right is not null && right.Equals(left);
        }

        /// <summary>
        /// Сравнение значения перечисления и объекта на неравенство.
        /// </summary>
        public static bool operator !=(TEnum left, TypedefObject<TEnum>? right)
        {
            return !(left == right);
        }
        #endregion
    }
    /**@}*/
}
