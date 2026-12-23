using System;

namespace Lotus.Core.Inspector
{
    /** \addtogroup CoreInspector
    *@{*/
    /// <summary>
    /// Режим показа вложенного свойства в инспекторе.
    /// </summary>
    public enum TInspectorNestedMode
    {
        /// <summary>
        /// Умолчание инспектора: составное значение и ссылка раскрываются и открываются.
        /// </summary>
        Default,

        /// <summary>
        /// Ссылка: строка остаётся объектным редактором, содержимое можно открыть отдельно.
        /// </summary>
        Reference,

        /// <summary>
        /// Раскрытие: поля значения показываются под строкой родителя.
        /// </summary>
        Expand,

        /// <summary>
        /// Свой редактор: инспектор не раскрывает и не открывает содержимое.
        /// </summary>
        Editor
    }

    /// <summary>
    /// Атрибут режима показа вложенного свойства.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
    public sealed class LotusInspectorNestedMode : Attribute
    {
        #region Fields
        internal TInspectorNestedMode _nestedMode;
        #endregion

        #region Properties
        /// <summary>
        /// Режим показа вложенного свойства.
        /// </summary>
        public TInspectorNestedMode NestedMode
        {
            get { return _nestedMode; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="nestedMode">Режим показа вложенного свойства.</param>
        public LotusInspectorNestedMode(TInspectorNestedMode nestedMode)
        {
            _nestedMode = nestedMode;
        }
        #endregion
    }
    /**@}*/
}
