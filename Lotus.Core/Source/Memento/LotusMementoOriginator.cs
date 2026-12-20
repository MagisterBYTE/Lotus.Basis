namespace Lotus.Core
{
    /** \addtogroup CoreMemento
	*@{*/
    /// <summary>
    /// Базовый интерфейс объекта, который имеет внутреннее состояние с возможностью его предоставить и восстановить.
    /// </summary>
    public interface ILotusMementoOriginator
    {
        /// <summary>
        /// Получить состояние объекта.
        /// </summary>
        /// <param name="stateName">Наименование состояния объекта.</param>
        /// <returns>Состояние объекта.</returns>
        object? GetMemento(string stateName);

        /// <summary>
        /// Установить состояние объекта.
        /// </summary>
        /// <param name="memento">Состояние объекта.</param>
        /// <param name="stateName">Наименование состояния объекта.</param>
        void SetMemento(object? memento, string stateName);
    }

    /// <summary>
    /// Типизированный интерфейс объекта, который имеет внутреннее состояние с возможностью его предоставить и восстановить.
    /// </summary>
    /// <typeparam name="TState">Тип объекта-снимка состояния.</typeparam>
    public interface ILotusMementoOriginator<TState> : ILotusMementoOriginator
    {
        /// <summary>
        /// Получить типизированное состояние объекта.
        /// </summary>
        /// <param name="stateName">Наименование состояния объекта.</param>
        /// <returns>Состояние объекта.</returns>
        new TState GetMemento(string stateName);

        /// <summary>
        /// Установить типизированное состояние объекта.
        /// </summary>
        /// <param name="memento">Состояние объекта.</param>
        /// <param name="stateName">Наименование состояния объекта.</param>
        void SetMemento(TState memento, string stateName);

        object? ILotusMementoOriginator.GetMemento(string stateName) => GetMemento(stateName);

        void ILotusMementoOriginator.SetMemento(object? memento, string stateName)
        {
            if (memento is TState typedMemento)
            {
                SetMemento(typedMemento, stateName);
            }
            else if (memento is null && default(TState) is null)
            {
                SetMemento(default!, stateName);
            }
        }
    }
    /**@}*/
}