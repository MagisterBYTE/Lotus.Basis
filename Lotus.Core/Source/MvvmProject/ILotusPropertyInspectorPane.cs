using System.Collections.Generic;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Контракт инструментальной панели инспектора свойств.
    /// Отслеживает выделенные объекты в рабочей среде и предоставляет их для редактирования.
    /// </summary>
    public interface ILotusPropertyInspectorPane : ILotusToolPane
    {
        /// <summary>
        /// Текущий список выделенных объектов для отображения и группового редактирования.
        /// </summary>
        IReadOnlyList<object> SelectedObjects { get; set; }

        /// <summary>
        /// Первый выделенный объект (удобно для привязки в одиночном режиме редактирования).
        /// </summary>
        object? SelectedObject { get; }

        /// <summary>
        /// Текстовый фильтр поиска по именам и описаниям свойств.
        /// </summary>
        string? SearchText { get; set; }

        /// <summary>
        /// Режим отображения свойств только для чтения (например, если активный документ заблокирован).
        /// </summary>
        bool IsReadOnly { get; set; }

        /// <summary>
        /// Признак сортировки свойств по категориям (true) или по алфавиту (false).
        /// </summary>
        bool GroupByCategory { get; set; }

        /// <summary>
        /// Очищает текущий выбор объектов в инспекторе.
        /// </summary>
        void ClearSelection();
    }
}