using System;
using System.Collections.ObjectModel;
using System.Threading;

using Lotus.Core;

namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Базовая реализация инструментальной панели вывода / лога событий.
    /// По умолчанию прикрепляется к нижней части окна и может открепляться или скрываться пользователем.
    /// </summary>
    public class LotusOutputPaneViewModel : LotusToolPaneBase, ILotusOutputPane
    {
        /// <summary>
        /// Фиксированный идентификатор панели вывода для сохранения раскладки окон.
        /// </summary>
        public const string DefaultContentId = "Lotus.ToolPane.Output";

        private readonly SynchronizationContext? _uiContext;
        private TLogType _filterLevel = TLogType.Trace;
        private string? _searchText;
        private bool _autoScroll = true;
        private bool _activateOnError = true;
        private int _maxMessages = 2000;

        /// <summary>
        /// Инициализирует новый экземпляр панели вывода.
        /// </summary>
        /// <param name="contentId">Фиксированный идентификатор панели.</param>
        /// <param name="title">Заголовок вкладки.</param>
        /// <param name="preferredHeight">Начальная высота панели в пикселях.</param>
        public LotusOutputPaneViewModel(
            string contentId = DefaultContentId,
            string title = "Вывод",
            double preferredHeight = 180.0)
            : base(
                contentId: contentId,
                title: title,
                preferredSide: LotusDockSide.Bottom,
                preferredWidth: 400.0,
                preferredHeight: preferredHeight,
                isVisible: true)
        {
            _uiContext = SynchronizationContext.Current;
            IconKey = "Icon.Output";
            Messages = new ObservableCollection<LogMessage>();
        }

        /// <inheritdoc />
        public ObservableCollection<LogMessage> Messages { get; }

        /// <inheritdoc />
        public TLogType FilterLevel
        {
            get => _filterLevel;
            set => SetProperty(ref _filterLevel, value);
        }

        /// <inheritdoc />
        public string? SearchText
        {
            get => _searchText;
            set => SetProperty(ref _searchText, value);
        }

        /// <inheritdoc />
        public bool AutoScroll
        {
            get => _autoScroll;
            set => SetProperty(ref _autoScroll, value);
        }

        /// <inheritdoc />
        public bool ActivateOnError
        {
            get => _activateOnError;
            set => SetProperty(ref _activateOnError, value);
        }

        /// <summary>
        /// Максимальное количество хранимых сообщений в памяти (при превышении удаляются самые старые).
        /// </summary>
        public int MaxMessages
        {
            get => _maxMessages;
            set => SetProperty(ref _maxMessages, Math.Max(100, value));
        }

        /// <inheritdoc />
        public void Append(LogMessage message)
        {
            if (message == null || IsDisposed)
            {
                return;
            }

            if (_uiContext != null && SynchronizationContext.Current != _uiContext)
            {
                _uiContext.Post(_ => AppendCore(message), null);
            }
            else
            {
                AppendCore(message);
            }
        }

        /// <inheritdoc />
        public void Clear()
        {
            if (IsDisposed)
            {
                return;
            }

            if (_uiContext != null && SynchronizationContext.Current != _uiContext)
            {
                _uiContext.Post(_ => Messages.Clear(), null);
            }
            else
            {
                Messages.Clear();
            }
        }

        private void AppendCore(LogMessage message)
        {
            if (IsDisposed)
            {
                return;
            }

            while (Messages.Count >= _maxMessages)
            {
                Messages.RemoveAt(0);
            }

            Messages.Add(message);

            if (ActivateOnError && IsErrorMessage(message))
            {
                Show();
            }
        }

        /// <summary>
        /// Определяет, является ли сообщение ошибкой, требующей автоматического раскрытия панели.
        /// </summary>
        protected virtual bool IsErrorMessage(LogMessage message)
        {
            return message.Type == TLogType.Error;
        }
    }
}
