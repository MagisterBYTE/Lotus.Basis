namespace Lotus.Core
{
    /** \addtogroup CoreRequestAndResponse
	*@{*/
    /// <summary>
    /// Интерфейс для определения сортировки по одному свойству/полю объекта.
    /// </summary>
    public interface ILotusSortProperty
    {
        /// <summary>
        /// Имя/путь свойства/поля, по которому идёт сортировка.
        /// </summary>
        string PropertyPath { get; set; }

        /// <summary>
        /// Статус сортировки по убыванию.
        /// </summary>
        /// <remarks>
        /// По умолчанию сортировка всегда идёт по возрастанию.
        /// </remarks>
        bool? IsDesc { get; set; }
    }

    /// <summary>
    /// Класс для определения сортировки по одному свойству/полю объекта.
    /// </summary>
    public class SortByProperty : ILotusSortProperty
    {
        #region Properties
        /// <summary>
        /// Имя/путь свойства/поля, по которому идёт сортировка.
        /// </summary>
        public string PropertyPath { get; set; } = default!;

        /// <summary>
        /// Статус сортировки по убыванию.
        /// </summary>
        /// <remarks>
        /// По умолчанию сортировка всегда идёт по возрастанию.
        /// </remarks>
        public bool? IsDesc { get; set; }
        #endregion
    }
    /**@}*/
}