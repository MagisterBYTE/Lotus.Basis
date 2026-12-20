using System;
using System.Collections.Generic;

namespace Lotus.Core
{
    /**
     * \defgroup CoreMemento Подсистема хранения состояний
     * \ingroup Core
     * \brief Подсистема хранения состояний обеспечивает сохранения состояния объекта/системы и возможность его последующего
	    восстановления. Является основой для шаблона проектирования повторении и отмены действия. 
     * @{
     */
    /// <summary>
    /// Интерфейс для представления состояния с возможностью отмены/повторения действия.
    /// </summary>
    public interface ILotusMementoState
    {
        /// <summary>
        /// Отмена последнего действия.
        /// </summary>
        void Undo();

        /// <summary>
        /// Повторение последнего действия.
        /// </summary>
        void Redo();
    }

    /// <summary>
    /// Составное (транзакционное) состояние, объединяющее несколько действий в один шаг отмены/повтора.
    /// </summary>
    public class CompositeMementoState : ILotusMementoState
    {
        #region Fields
        protected readonly List<ILotusMementoState> _states;
        protected readonly string? _description;
        #endregion

        #region Properties
        /// <summary>
        /// Список дочерних состояний в порядке их выполнения.
        /// </summary>
        public IReadOnlyList<ILotusMementoState> States => _states;

        /// <summary>
        /// Описание группы действий.
        /// </summary>
        public string? Description => _description;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует составное состояние набором дочерних состояний.
        /// </summary>
        /// <param name="states">Коллекция состояний в порядке выполнения.</param>
        /// <param name="description">Необязательное описание транзакции.</param>
        public CompositeMementoState(IEnumerable<ILotusMementoState> states, string? description = null)
        {
            if (states == null)
            {
                throw new ArgumentNullException(nameof(states));
            }

            _states = new List<ILotusMementoState>(states);
            _description = description;
        }
        #endregion

        #region ILotusMementoState methods
        /// <summary>
        /// Отменяет все вложенные действия в обратном порядке.
        /// </summary>
        public virtual void Undo()
        {
            for (var i = _states.Count - 1; i >= 0; i--)
            {
                _states[i].Undo();
            }
        }

        /// <summary>
        /// Повторяет все вложенные действия в прямом порядке.
        /// </summary>
        public virtual void Redo()
        {
            for (var i = 0; i < _states.Count; i++)
            {
                _states[i].Redo();
            }
        }
        #endregion
    }
    /**@}*/
}