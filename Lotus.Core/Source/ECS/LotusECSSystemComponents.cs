namespace Lotus.Core
{
    /** \addtogroup CoreECS
    *@{*/
    /// <summary>
    /// Системный тег-компонент, помечающий сущность как отключенную (неактивную).
    /// </summary>
    public struct EcsDisabledTag
    {
    }

    /// <summary>
    /// Системный тег-компонент, помечающий сущность на удаление в конце кадра.
    /// </summary>
    public struct EcsDestroyTag
    {
    }

    /// <summary>
    /// Системный тег-компонент, помечающий сущность как выделенную/маркированную.
    /// </summary>
    public struct EcsMarkedTag
    {
    }

    /// <summary>
    /// Системный компонент слоя расположения сущности.
    /// </summary>
    public struct EcsLayerComponent
    {
        #region Fields
        /// <summary>
        /// Значение слоя.
        /// </summary>
        public byte Value;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует компонент слоя указанным значением.
        /// </summary>
        /// <param name="value">Значение слоя.</param>
        public EcsLayerComponent(byte value)
        {
            Value = value;
        }
        #endregion

        #region Operators
        public static implicit operator byte(EcsLayerComponent component) => component.Value;
        public static implicit operator EcsLayerComponent(byte value) => new(value);
        #endregion
    }

    /// <summary>
    /// Системный компонент тега сущности.
    /// </summary>
    public struct EcsTagComponent
    {
        #region Fields
        /// <summary>
        /// Значение тега.
        /// </summary>
        public byte Value;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует компонент тега указанным значением.
        /// </summary>
        /// <param name="value">Значение тега.</param>
        public EcsTagComponent(byte value)
        {
            Value = value;
        }
        #endregion

        #region Operators
        public static implicit operator byte(EcsTagComponent component) => component.Value;
        public static implicit operator EcsTagComponent(byte value) => new(value);
        #endregion
    }

    /// <summary>
    /// Системный компонент группы сущности.
    /// </summary>
    public struct EcsGroupComponent
    {
        #region Fields
        /// <summary>
        /// Значение группы.
        /// </summary>
        public byte Value;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует компонент группы указанным значением.
        /// </summary>
        /// <param name="value">Значение группы.</param>
        public EcsGroupComponent(byte value)
        {
            Value = value;
        }
        #endregion

        #region Operators
        public static implicit operator byte(EcsGroupComponent component) => component.Value;
        public static implicit operator EcsGroupComponent(byte value) => new(value);
        #endregion
    }
    /**@}*/
}