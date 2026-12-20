using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Lotus.Core
{
    /** \addtogroup CoreMemento
	*@{*/
    /// <summary>
    /// Интерфейс транзакционной области записи состояний.
    /// </summary>
    public interface ILotusMementoTransaction : IDisposable
    {
        /// <summary>
        /// Зафиксировать все накопленные в транзакции состояния в историю как единое действие.
        /// </summary>
        void Commit();

        /// <summary>
        /// Откатить все накопленные в транзакции действия и закрыть транзакцию без добавления в историю.
        /// </summary>
        void Rollback();
    }

    /// <summary>
    /// Интерфейс менеджера для отмены/повторения действия.
    /// </summary>
    public interface ILotusMementoManager
    {
        #region Properties
        /// <summary>
        /// Возможность отмены действия.
        /// </summary>
        bool CanUndo { get; }

        /// <summary>
        /// Возможность повтора действия.
        /// </summary>
        bool CanRedo { get; }

        /// <summary>
        /// Доступность менеджера.
        /// </summary>
        bool IsEnabled { get; set; }

        /// <summary>
        /// Максимальное количество хранимых состояний в истории (0 или меньше — без ограничений).
        /// </summary>
        int MaxHistoryCount { get; set; }

        /// <summary>
        /// Признак активной транзакции объединения действий.
        /// </summary>
        bool IsInTransaction { get; }
        #endregion

        #region Methods
        /// <summary>
        /// Отмена последнего действия.
        /// </summary>
        void Undo();

        /// <summary>
        /// Повторение последнего действия.
        /// </summary>
        void Redo();

        /// <summary>
        /// Добавление нового состояния элемента в историю действий.
        /// </summary>
        /// <param name="state">Состояние объекта.</param>
        void AddStateToHistory(ILotusMementoState state);

        /// <summary>
        /// Очистка списка истории действий.
        /// </summary>
        void ClearHistory();

        /// <summary>
        /// Начать транзакционное объединение действий (поддерживаются вложенные транзакции).
        /// </summary>
        /// <param name="description">Описание группы действий.</param>
        /// <returns>Объект транзакции; при вызове Dispose без Rollback автоматически выполняет Commit.</returns>
        ILotusMementoTransaction BeginTransaction(string? description = null);
        #endregion
    }

    /// <summary>
    /// Менеджер для отмены/повторения действия с поддержкой транзакций и лимита истории.
    /// </summary>
    public class MementoManager : PropertyChangedBase, ILotusMementoManager
    {
        #region Nested types
        private sealed class MementoTransactionScope : ILotusMementoTransaction
        {
            private readonly MementoManager _manager;
            private readonly List<ILotusMementoState> _buffer = new();
            private readonly string? _description;
            private bool _completed;

            public MementoTransactionScope(MementoManager manager, string? description)
            {
                _manager = manager;
                _description = description;
            }

            public void Add(ILotusMementoState state)
            {
                _buffer.Add(state);
            }

            public void Commit()
            {
                if (_completed)
                {
                    return;
                }

                _completed = true;
                _manager.CompleteTransaction(this, _buffer, _description, commit: true);
            }

            public void Rollback()
            {
                if (_completed)
                {
                    return;
                }

                _completed = true;
                for (var i = _buffer.Count - 1; i >= 0; i--)
                {
                    _buffer[i].Undo();
                }

                _buffer.Clear();
                _manager.CompleteTransaction(this, _buffer, _description, commit: false);
            }

            public void Dispose()
            {
                if (!_completed)
                {
                    Commit();
                }
            }
        }
        #endregion

        #region Static fields
        protected static readonly PropertyChangedEventArgs PropertyArgsCanUndo = new(nameof(CanUndo));
        protected static readonly PropertyChangedEventArgs PropertyArgsCanRedo = new(nameof(CanRedo));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsEnabled = new(nameof(IsEnabled));
        protected static readonly PropertyChangedEventArgs PropertyArgsMaxHistoryCount = new(nameof(MaxHistoryCount));
        protected static readonly PropertyChangedEventArgs PropertyArgsIsInTransaction = new(nameof(IsInTransaction));
        #endregion

        #region Fields
        protected readonly ListArray<ILotusMementoState> _historyStates;
        private readonly Stack<MementoTransactionScope> _transactionStack = new();
        protected int _nextUndo;
        protected bool _isEnabled;
        protected int _maxHistoryCount;
        #endregion

        #region Properties
        /// <summary>
        /// История состояния объектов.
        /// </summary>
        public ListArray<ILotusMementoState> HistoryStates => _historyStates;

        /// <inheritdoc/>
        public bool CanUndo => _isEnabled && !IsInTransaction && _nextUndo >= 0 && _nextUndo < _historyStates.Count;

        /// <inheritdoc/>
        public bool CanRedo => _isEnabled && !IsInTransaction && _nextUndo < _historyStates.Count - 1;

        /// <inheritdoc/>
        public bool IsInTransaction => _transactionStack.Count > 0;

        /// <inheritdoc/>
        public bool IsEnabled
        {
            get => _isEnabled;
            set
            {
                if (_isEnabled != value)
                {
                    _isEnabled = value;
                    OnPropertyChanged(PropertyArgsIsEnabled);
                    NotifyStateChanged();
                }
            }
        }

        /// <inheritdoc/>
        public int MaxHistoryCount
        {
            get => _maxHistoryCount;
            set
            {
                if (_maxHistoryCount != value)
                {
                    _maxHistoryCount = value;
                    EnforceHistoryLimit();
                    OnPropertyChanged(PropertyArgsMaxHistoryCount);
                    NotifyStateChanged();
                }
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует менеджер с лимитом истории в 100 записей.
        /// </summary>
        public MementoManager() : this(100)
        {
        }

        /// <summary>
        /// Конструктор инициализирует менеджер с заданным лимитом глубины истории.
        /// </summary>
        /// <param name="maxHistoryCount">Максимальное количество состояний в истории (0 или меньше — без ограничений).</param>
        public MementoManager(int maxHistoryCount)
        {
            _historyStates = new ListArray<ILotusMementoState>
            {
                IsNotify = true
            };
            _nextUndo = -1;
            _isEnabled = true;
            _maxHistoryCount = maxHistoryCount;
        }
        #endregion

        #region Main methods
        /// <inheritdoc/>
        public void ClearHistory()
        {
            _transactionStack.Clear();

            if (_historyStates.Count == 0 && _nextUndo == -1)
            {
                NotifyStateChanged();
                return;
            }

            _historyStates.Clear();
            _nextUndo = -1;
            OnPropertyChanged(PropertyArgsIsInTransaction);
            NotifyStateChanged();
        }

        /// <inheritdoc/>
        public void AddStateToHistory(ILotusMementoState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (!_isEnabled)
            {
                return;
            }

            if (_transactionStack.Count > 0)
            {
                _transactionStack.Peek().Add(state);
                return;
            }

            CommitSingleState(state);
        }

        /// <inheritdoc/>
        public ILotusMementoTransaction BeginTransaction(string? description = null)
        {
            var wasInTransaction = IsInTransaction;
            var scope = new MementoTransactionScope(this, description);
            _transactionStack.Push(scope);

            if (!wasInTransaction)
            {
                OnPropertyChanged(PropertyArgsIsInTransaction);
                NotifyStateChanged();
            }

            return scope;
        }

        /// <inheritdoc/>
        public void Undo()
        {
            if (!CanUndo)
            {
                return;
            }

            var state = _historyStates[_nextUndo];
            state.Undo();
            _nextUndo--;

            NotifyStateChanged();
        }

        /// <inheritdoc/>
        public void Redo()
        {
            if (!CanRedo)
            {
                return;
            }

            var itemToRedo = _nextUndo + 1;
            var state = _historyStates[itemToRedo];
            state.Redo();
            _nextUndo = itemToRedo;

            NotifyStateChanged();
        }

        private void CompleteTransaction(
            MementoTransactionScope scope,
            List<ILotusMementoState> buffer,
            string? description,
            bool commit)
        {
            if (_transactionStack.Count == 0 || !ReferenceEquals(_transactionStack.Peek(), scope))
            {
                throw new InvalidOperationException("Нарушен порядок закрытия вложенных транзакций MementoManager.");
            }

            _transactionStack.Pop();

            if (commit && _isEnabled && buffer.Count > 0)
            {
                ILotusMementoState aggregated = buffer.Count == 1
                    ? buffer[0]
                    : new CompositeMementoState(buffer, description);

                if (_transactionStack.Count > 0)
                {
                    _transactionStack.Peek().Add(aggregated);
                }
                else
                {
                    CommitSingleState(aggregated);
                }
            }

            if (_transactionStack.Count == 0)
            {
                OnPropertyChanged(PropertyArgsIsInTransaction);
                NotifyStateChanged();
            }
        }

        private void CommitSingleState(ILotusMementoState state)
        {
            TrimRedoBranch();

            _historyStates.Add(state);
            _nextUndo = _historyStates.Count - 1;

            EnforceHistoryLimit();
            NotifyStateChanged();
        }

        /// <summary>
        /// Удаление всех состояний, находящихся после текущего указателя отмены.
        /// </summary>
        private void TrimRedoBranch()
        {
            if (_historyStates.Count == 0 || _nextUndo >= _historyStates.Count - 1)
            {
                return;
            }

            var removeStartIndex = _nextUndo + 1;
            var removeCount = _historyStates.Count - removeStartIndex;
            _historyStates.RemoveRange(removeStartIndex, removeCount);
        }

        /// <summary>
        /// Удаление старейших записей при превышении лимита истории.
        /// </summary>
        private void EnforceHistoryLimit()
        {
            if (_maxHistoryCount <= 0 || _historyStates.Count <= _maxHistoryCount)
            {
                return;
            }

            var overflow = _historyStates.Count - _maxHistoryCount;
            _historyStates.RemoveRange(0, overflow);
            _nextUndo = Math.Max(-1, _nextUndo - overflow);
        }

        /// <summary>
        /// Уведомление об изменении доступности команд Undo/Redo.
        /// </summary>
        private void NotifyStateChanged()
        {
            OnPropertyChanged(PropertyArgsCanUndo);
            OnPropertyChanged(PropertyArgsCanRedo);
        }
        #endregion
    }
    /**@}*/
}