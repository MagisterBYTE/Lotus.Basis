using System.Collections.ObjectModel;


namespace Lotus.Core.MvvmProject
{
    /// <summary>
    /// Контракт инструментальной панели вывода / лога событий (наследуется от ILotusToolPane, 
    /// поэтому может открепляться, перемещаться и скрываться в системе докинга).
    /// </summary>
    public interface ILotusOutputPane : ILotusToolPane
    {
        /// <summary>
        /// Коллекция сообщений лога, отображаемая в панели.
        /// </summary>
        ObservableCollection<LogMessage> Messages { get; }

        /// <summary>
        /// Минимальный отображаемый уровень важности сообщений (фильтр Trace / Info / Warning / Error).
        /// </summary>
        TLogType FilterLevel { get; set; }

        /// <summary>
        /// Текстовый фильтр поиска по сообщениям лога.
        /// </summary>
        string? SearchText { get; set; }

        /// <summary>
        /// Включена ли автоматическая прокрутка списка к последнему сообщению.
        /// </summary>
        bool AutoScroll { get; set; }

        /// <summary>
        /// Признак того, что панель должна автоматически открываться или подсвечиваться при появлении ошибки.
        /// </summary>
        bool ActivateOnError { get; set; }

        /// <summary>
        /// Добавляет запись в лог панели.
        /// </summary>
        /// <param name="message">Структурированное сообщение лога.</param>
        void Append(LogMessage message);

        /// <summary>
        /// Очищает все сообщения в панели вывода.
        /// </summary>
        void Clear();
    }
}