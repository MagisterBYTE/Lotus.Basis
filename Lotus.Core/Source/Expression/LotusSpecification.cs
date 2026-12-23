using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace Lotus.Core
{
    /** \addtogroup CoreExpression
     *@{*/
    /// <summary>
    /// Реализация паттерна «Спецификация» на основе деревьев выражений.
    /// </summary>
    /// <typeparam name="TItem">Тип проверяемого объекта.</typeparam>
    public class Specification<TItem>
    {
        #region Static fields
        /// <summary>
        /// Спецификация, которой удовлетворяют все элементы (<c>x =&gt; true</c>).
        /// </summary>
        public static readonly Specification<TItem> All = new(static _ => true);

        /// <summary>
        /// Спецификация, которой не удовлетворяет ни один элемент (<c>x =&gt; false</c>).
        /// </summary>
        public static readonly Specification<TItem> None = new(static _ => false);
        #endregion

        #region Fields
        private readonly Expression<Func<TItem, bool>> _expression;
        private Func<TItem, bool>? _func;
        #endregion

        #region Properties
        /// <summary>
        /// Внутреннее дерево выражений спецификации.
        /// </summary>
        public Expression<Func<TItem, bool>> Expression => _expression;
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует новый экземпляр спецификации.
        /// </summary>
        /// <param name="expression">Дерево выражений предиката.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="expression"/> равен <see langword="null"/>.</exception>
        public Specification(Expression<Func<TItem, bool>> expression)
        {
            _expression = expression ?? throw new ArgumentNullException(nameof(expression));
        }
        #endregion

        #region System methods
        /// <inheritdoc />
        public override string ToString()
        {
            return _expression.ToString();
        }
        #endregion

        #region Operators
        /// <summary>
        /// Определение оператора <c>false</c> для корректной работы условного оператора <c>&amp;&amp;</c>.
        /// </summary>
        /// <param name="_">Спецификация; значение не используется.</param>
        /// <returns>Всегда <see langword="false"/>.</returns>
        public static bool operator false(Specification<TItem>? _) => false;

        /// <summary>
        /// Определение оператора <c>true</c> для корректной работы условного оператора <c>||</c>.
        /// </summary>
        /// <param name="_">Спецификация; значение не используется.</param>
        /// <returns>Всегда <see langword="false"/>.</returns>
        public static bool operator true(Specification<TItem>? _) => false;

        /// <summary>
        /// Логическое И (AND) двух спецификаций.
        /// Если одна из спецификаций равна <see langword="null"/>, возвращается вторая.
        /// </summary>
        /// <param name="left">Левая спецификация.</param>
        /// <param name="right">Правая спецификация.</param>
        /// <returns>Спецификация, объединяющая операнды логическим И.</returns>
        public static Specification<TItem> operator &(Specification<TItem>? left, Specification<TItem>? right)
        {
            if (left is null) return right ?? All;
            if (right is null) return left;
            if (ReferenceEquals(left, All)) return right;
            if (ReferenceEquals(right, All)) return left;
            if (ReferenceEquals(left, None) || ReferenceEquals(right, None)) return None;

            return new Specification<TItem>(left._expression.And(right._expression));
        }

        /// <summary>
        /// Логическое ИЛИ (OR) двух спецификаций.
        /// Если одна из спецификаций равна <see langword="null"/>, возвращается вторая.
        /// </summary>
        /// <param name="left">Левая спецификация.</param>
        /// <param name="right">Правая спецификация.</param>
        /// <returns>Спецификация, объединяющая операнды логическим ИЛИ.</returns>
        public static Specification<TItem> operator |(Specification<TItem>? left, Specification<TItem>? right)
        {
            if (left is null) return right ?? None;
            if (right is null) return left;
            if (ReferenceEquals(left, None)) return right;
            if (ReferenceEquals(right, None)) return left;
            if (ReferenceEquals(left, All) || ReferenceEquals(right, All)) return All;

            return new Specification<TItem>(left._expression.Or(right._expression));
        }

        /// <summary>
        /// Логическое ОТРИЦАНИЕ (NOT) спецификации.
        /// </summary>
        /// <param name="spec">Исходная спецификация.</param>
        /// <returns>Спецификация с инвертированным условием.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="spec"/> равен <see langword="null"/>.</exception>
        public static Specification<TItem> operator !(Specification<TItem> spec)
        {
            ArgumentNullException.ThrowIfNull(spec);

            if (ReferenceEquals(spec, All)) return None;
            if (ReferenceEquals(spec, None)) return All;

            return new Specification<TItem>(spec._expression.Not());
        }
        #endregion

        #region Operators conversion
        /// <summary>
        /// Неявное преобразование спецификации к дереву выражений.
        /// </summary>
        /// <param name="spec">Исходная спецификация.</param>
        /// <returns>Дерево выражений спецификации или <see langword="null"/>.</returns>
        [return: NotNullIfNotNull(nameof(spec))]
        public static implicit operator Expression<Func<TItem, bool>>?(Specification<TItem>? spec)
        {
            return spec?._expression;
        }

        /// <summary>
        /// Неявное преобразование дерева выражений к спецификации.
        /// </summary>
        /// <param name="expression">Дерево выражений предиката.</param>
        /// <returns>Спецификация или <see langword="null"/>.</returns>
        [return: NotNullIfNotNull(nameof(expression))]
        public static implicit operator Specification<TItem>?(Expression<Func<TItem, bool>>? expression)
        {
            return expression is null ? null : new Specification<TItem>(expression);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Проверка объекта на соответствие спецификации (с использованием закэшированного делегата).
        /// </summary>
        /// <param name="obj">Проверяемый объект.</param>
        /// <returns><see langword="true"/>, если объект удовлетворяет спецификации; иначе <see langword="false"/>.</returns>
        public bool IsSatisfiedBy(TItem obj)
        {
            var func = _func ??= _expression.AsFunc();
            return func(obj);
        }

        /// <summary>
        /// Проецирование текущей спецификации на родительскую сущность <typeparamref name="TParent"/>
        /// без использования <c>Expression.Invoke</c> (совместимо с EF Core).
        /// </summary>
        /// <typeparam name="TParent">Тип родительского объекта.</typeparam>
        /// <param name="mapFrom">Выражение доступа от родителя к дочернему объекту.</param>
        /// <returns>Новая спецификация для <typeparamref name="TParent"/>.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="mapFrom"/> равен <see langword="null"/>.</exception>
        public Specification<TParent> From<TParent>(Expression<Func<TParent, TItem>> mapFrom)
        {
            ArgumentNullException.ThrowIfNull(mapFrom);
            return new Specification<TParent>(_expression.From(mapFrom));
        }
        #endregion
    }
    /**@}*/
}
