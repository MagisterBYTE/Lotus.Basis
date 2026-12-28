using System;
using System.Runtime.InteropServices;

namespace Lotus.Core
{
    /**
     * \defgroup CoreECS Подсистема ECS
     * \ingroup Core
     * \brief Подсистема ECS - архитектурный шаблон представления объектов игрового мира. ECS состоит из
        сущностей, к которым прикреплены компоненты, содержащие данные, и систем, которые работают с компонентами
        сущностей. Компонент является носителем только данных и, как правило, не должен содержать логики.
     * @{
     */
    /// <summary>
    /// Неизменяемый дескриптор сущности в ECS (индекс слота + поколение).
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct TEcsEntity : IEquatable<TEcsEntity>, IComparable<TEcsEntity>
    {
        #region Const
        /// <summary>
        /// Пустая (невалидная) сущность.
        /// </summary>
        public static readonly TEcsEntity Null = new(0, 0);
        #endregion

        #region Fields
        /// <summary>
        /// Индекс слота сущности в мире.
        /// </summary>
        public readonly int Index;

        /// <summary>
        /// Поколение (версия) слота для защиты от устаревших ссылок.
        /// </summary>
        public readonly int Generation;
        #endregion

        #region Properties
        /// <summary>
        /// Статус пустой (неинициализированной) сущности.
        /// </summary>
        public bool IsNull => Generation == 0;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует сущность указанными параметрами.
        /// </summary>
        /// <param name="index">Индекс слота сущности.</param>
        /// <param name="generation">Поколение слота сущности.</param>
        public TEcsEntity(int index, int generation)
        {
            Index = index;
            Generation = generation;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет равен ли текущий объект другому объекту того же типа.
        /// </summary>
        /// <param name="obj">Сравниваемый объект.</param>
        /// <returns>Статус равенства объектов.</returns>
        public override bool Equals(object? obj)
        {
            return obj is TEcsEntity other && Equals(other);
        }

        /// <summary>
        /// Проверка равенства сущностей по значению.
        /// </summary>
        /// <param name="other">Сущность.</param>
        /// <returns>Статус равенства сущностей.</returns>
        public bool Equals(TEcsEntity other)
        {
            return Index == other.Index && Generation == other.Generation;
        }

        /// <summary>
        /// Сравнение сущностей для упорядочивания.
        /// </summary>
        /// <param name="other">Сущность.</param>
        /// <returns>Статус сравнения сущностей.</returns>
        public int CompareTo(TEcsEntity other)
        {
            var indexComparison = Index.CompareTo(other.Index);
            return indexComparison != 0 ? indexComparison : Generation.CompareTo(other.Generation);
        }

        /// <summary>
        /// Получение хеш-кода сущности.
        /// </summary>
        /// <returns>Хеш-код сущности.</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(Index, Generation);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление сущности.</returns>
        public override string ToString()
        {
            return IsNull ? "Entity(Null)" : $"Entity({Index}:v{Generation})";
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сравнение сущностей на равенство.
        /// </summary>
        /// <param name="left">Первая сущность.</param>
        /// <param name="right">Вторая сущность.</param>
        /// <returns>Статус равенства сущностей.</returns>
        public static bool operator ==(TEcsEntity left, TEcsEntity right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Сравнение сущностей на неравенство.
        /// </summary>
        /// <param name="left">Первая сущность.</param>
        /// <param name="right">Вторая сущность.</param>
        /// <returns>Статус неравенства сущностей.</returns>
        public static bool operator !=(TEcsEntity left, TEcsEntity right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Реализация лексикографического порядка отношений сущностей.
        /// </summary>
        /// <param name="left">Левая сущность.</param>
        /// <param name="right">Правая сущность.</param>
        /// <returns>Статус меньше.</returns>
        public static bool operator <(TEcsEntity left, TEcsEntity right)
        {
            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Реализация лексикографического порядка отношений сущностей.
        /// </summary>
        /// <param name="left">Левая сущность.</param>
        /// <param name="right">Правая сущность.</param>
        /// <returns>Статус больше.</returns>
        public static bool operator >(TEcsEntity left, TEcsEntity right)
        {
            return left.CompareTo(right) > 0;
        }
        #endregion
    }
    /**@}*/
}