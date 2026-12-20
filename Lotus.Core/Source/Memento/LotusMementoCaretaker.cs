using System;

namespace Lotus.Core
{
    /** \addtogroup CoreMemento
	*@{*/
    /// <summary>
    /// Интерфейс смотрителя за объектом.
    /// </summary>
    /// <remarks>
    /// Смотритель может сохранить состояние объекта и восстановить его.
    /// </remarks>
    public interface ILotusMementoCaretaker
    {
        #region Properties
        /// <summary>
        /// Объект, состояние которого сохраняется и восстанавливается.
        /// </summary>
        ILotusMementoOriginator? MementoOriginator { get; set; }
        #endregion

        #region Methods
        /// <summary>
        /// Сохранить состояние объекта.
        /// </summary>
        /// <param name="stateName">Наименование состояния объекта.</param>
        void SaveState(string stateName);

        /// <summary>
        /// Восстановить состояние объекта.
        /// </summary>
        /// <param name="stateName">Наименование состояния объекта.</param>
        void RestoreState(string stateName);
        #endregion
    }

    /// <summary>
    /// Класс, реализующий смотрителя за объектом (не-generic версия).
    /// </summary>
    public class MementoCaretaker : ILotusMementoCaretaker
    {
        #region Fields
        protected ILotusMementoOriginator? _originator;
        protected object? _state;
        #endregion

        #region Properties
        /// <inheritdoc/>
        public ILotusMementoOriginator? MementoOriginator
        {
            get => _originator;
            set => _originator = value;
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public MementoCaretaker()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами и сразу сохраняет состояние.
        /// </summary>
        /// <param name="originator">Объект-источник состояния.</param>
        /// <param name="stateName">Наименование состояния объекта.</param>
        public MementoCaretaker(ILotusMementoOriginator originator, string stateName)
        {
            _originator = originator ?? throw new ArgumentNullException(nameof(originator));
            _state = originator.GetMemento(stateName);
        }
        #endregion

        #region Main methods
        /// <inheritdoc/>
        public virtual void SaveState(string stateName)
        {
            if (_originator != null)
            {
                _state = _originator.GetMemento(stateName);
            }
        }

        /// <inheritdoc/>
        public virtual void RestoreState(string stateName)
        {
            _originator?.SetMemento(_state, stateName);
        }
        #endregion
    }

    /// <summary>
    /// Типизированный класс смотрителя за объектом.
    /// </summary>
    /// <typeparam name="TState">Тип объекта-снимка состояния.</typeparam>
    public class MementoCaretaker<TState> : ILotusMementoCaretaker
    {
        #region Fields
        protected ILotusMementoOriginator<TState>? _originator;
        protected TState? _state;
        #endregion

        #region Properties
        /// <summary>
        /// Типизированный объект, состояние которого сохраняется и восстанавливается.
        /// </summary>
        public ILotusMementoOriginator<TState>? Originator
        {
            get => _originator;
            set => _originator = value;
        }

        /// <inheritdoc/>
        ILotusMementoOriginator? ILotusMementoCaretaker.MementoOriginator
        {
            get => _originator;
            set => _originator = value as ILotusMementoOriginator<TState>;
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public MementoCaretaker()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами и сразу сохраняет состояние.
        /// </summary>
        /// <param name="originator">Объект-источник состояния.</param>
        /// <param name="stateName">Наименование состояния объекта.</param>
        public MementoCaretaker(ILotusMementoOriginator<TState> originator, string stateName)
        {
            _originator = originator ?? throw new ArgumentNullException(nameof(originator));
            _state = originator.GetMemento(stateName);
        }
        #endregion

        #region Main methods
        /// <inheritdoc/>
        public virtual void SaveState(string stateName)
        {
            if (_originator != null)
            {
                _state = _originator.GetMemento(stateName);
            }
        }

        /// <inheritdoc/>
        public virtual void RestoreState(string stateName)
        {
            if (_originator != null && _state is not null)
            {
                _originator.SetMemento(_state, stateName);
            }
        }
        #endregion
    }

    /// <summary>
    /// Класс, реализующий смотрителя за объектом с поддержкой отмены/повторения действий.
    /// </summary>
    public class MementoCaretakerChanged : ILotusMementoCaretaker, ILotusMementoState
    {
        #region Fields
        protected ILotusMementoOriginator? _originator;
        protected object? _beforeState;
        protected object? _afterState;
        protected string _stateName;
        protected bool _hasAfterState;
        #endregion

        #region Properties
        /// <inheritdoc/>
        public ILotusMementoOriginator? MementoOriginator
        {
            get => _originator;
            set => _originator = value;
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами и захватывает исходное состояние (до изменения).
        /// </summary>
        /// <param name="originator">Объект-источник состояния.</param>
        /// <param name="stateName">Наименование состояния объекта.</param>
        public MementoCaretakerChanged(ILotusMementoOriginator originator, string stateName)
        {
            _originator = originator ?? throw new ArgumentNullException(nameof(originator));
            _stateName = stateName ?? string.Empty;
            _beforeState = originator.GetMemento(_stateName);
            _hasAfterState = false;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Зафиксировать состояние объекта после выполнения действия.
        /// </summary>
        public virtual void CommitAfterState()
        {
            if (_originator != null)
            {
                _afterState = _originator.GetMemento(_stateName);
                _hasAfterState = true;
            }
        }

        /// <inheritdoc/>
        public virtual void SaveState(string stateName)
        {
            if (_originator != null)
            {
                _stateName = stateName ?? string.Empty;
                _beforeState = _originator.GetMemento(_stateName);
                _hasAfterState = false;
            }
        }

        /// <inheritdoc/>
        public virtual void RestoreState(string stateName)
        {
            if (_originator != null)
            {
                _stateName = stateName ?? string.Empty;
                _originator.SetMemento(_beforeState, _stateName);
            }
        }
        #endregion

        #region ILotusMementoState methods
        /// <inheritdoc/>
        public virtual void Undo()
        {
            if (_originator == null)
            {
                return;
            }

            if (!_hasAfterState)
            {
                _afterState = _originator.GetMemento(_stateName);
                _hasAfterState = true;
            }

            _originator.SetMemento(_beforeState, _stateName);
        }

        /// <inheritdoc/>
        public virtual void Redo()
        {
            if (_originator == null || !_hasAfterState)
            {
                return;
            }

            _originator.SetMemento(_afterState, _stateName);
        }
        #endregion
    }

    /// <summary>
    /// Типизированный класс смотрителя за объектом с поддержкой отмены/повторения действий.
    /// </summary>
    /// <typeparam name="TState">Тип объекта-снимка состояния.</typeparam>
    public class MementoCaretakerChanged<TState> : ILotusMementoCaretaker, ILotusMementoState
    {
        #region Fields
        protected ILotusMementoOriginator<TState>? _originator;
        protected TState? _beforeState;
        protected TState? _afterState;
        protected string _stateName;
        protected bool _hasAfterState;
        #endregion

        #region Properties
        /// <summary>
        /// Типизированный объект, состояние которого сохраняется и восстанавливается.
        /// </summary>
        public ILotusMementoOriginator<TState>? Originator
        {
            get => _originator;
            set => _originator = value;
        }

        /// <inheritdoc/>
        ILotusMementoOriginator? ILotusMementoCaretaker.MementoOriginator
        {
            get => _originator;
            set => _originator = value as ILotusMementoOriginator<TState>;
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами и захватывает исходное состояние (до изменения).
        /// </summary>
        /// <param name="originator">Объект-источник состояния.</param>
        /// <param name="stateName">Наименование состояния объекта.</param>
        public MementoCaretakerChanged(ILotusMementoOriginator<TState> originator, string stateName)
        {
            _originator = originator ?? throw new ArgumentNullException(nameof(originator));
            _stateName = stateName ?? string.Empty;
            _beforeState = originator.GetMemento(_stateName);
            _hasAfterState = false;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Зафиксировать состояние объекта после выполнения действия.
        /// </summary>
        public virtual void CommitAfterState()
        {
            if (_originator != null)
            {
                _afterState = _originator.GetMemento(_stateName);
                _hasAfterState = true;
            }
        }

        /// <inheritdoc/>
        public virtual void SaveState(string stateName)
        {
            if (_originator != null)
            {
                _stateName = stateName ?? string.Empty;
                _beforeState = _originator.GetMemento(_stateName);
                _hasAfterState = false;
            }
        }

        /// <inheritdoc/>
        public virtual void RestoreState(string stateName)
        {
            if (_originator != null && _beforeState is not null)
            {
                _stateName = stateName ?? string.Empty;
                _originator.SetMemento(_beforeState, _stateName);
            }
        }
        #endregion

        #region ILotusMementoState methods
        /// <inheritdoc/>
        public virtual void Undo()
        {
            if (_originator == null)
            {
                return;
            }

            if (!_hasAfterState)
            {
                _afterState = _originator.GetMemento(_stateName);
                _hasAfterState = true;
            }

            if (_beforeState is not null)
            {
                _originator.SetMemento(_beforeState, _stateName);
            }
        }

        /// <inheritdoc/>
        public virtual void Redo()
        {
            if (_originator == null || !_hasAfterState)
            {
                return;
            }

            if (_afterState is not null)
            {
                _originator.SetMemento(_afterState, _stateName);
            }
        }
        #endregion
    }
    /**@}*/
}