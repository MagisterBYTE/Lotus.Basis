namespace Lotus.Core
{
    /** \addtogroup CoreLogger
	*@{*/
    /// <summary>
    /// Интерфейс регистратора (логгера) для визуального отображения оповещений.
    /// </summary>
    /// <remarks>
    /// Основная задача интерфейса — представить механизм для визуального отображения оповещений.
    /// </remarks>
    public interface ILotusLoggerView
    {
        #region Main methods
        /// <summary>
        /// Общее оповещение.
        /// </summary>
        /// <param name="text">Текст сообщения.</param>
        /// <param name="type">Тип сообщения.</param>
        void Log(string text, TLogType type);

        /// <summary>
        /// Общее оповещение.
        /// </summary>
        /// <param name="message">Сообщение.</param>
        void Log(LogMessage message);

        /// <summary>
        /// Оповещение определённого модуля/подсистемы.
        /// </summary>
        /// <param name="moduleName">Имя модуля/подсистемы.</param>
        /// <param name="text">Текст сообщения.</param>
        /// <param name="type">Тип сообщения.</param>
        void LogModule(string moduleName, string text, TLogType type);
        #endregion
    }

    /// <summary>
    /// Методы расширения для интерфейса <see cref="ILotusLoggerView"/>.
    /// </summary>
    public static class XLoggerViewExtensions
    {
        #region Static methods
        /// <summary>
        /// Отправить текстовое сообщение через структурированный объект <see cref="LogMessage"/>.
        /// </summary>
        /// <param name="view">Экземпляр логгера.</param>
        /// <param name="text">Текст сообщения.</param>
        /// <param name="type">Тип сообщения.</param>
        public static void LogText(this ILotusLoggerView? view, string text, TLogType type = TLogType.Info)
        {
            if (view != null)
            {
                view.Log(new LogMessage(text, type));
            }
        }

        /// <summary>
        /// Отправить сообщение модуля через структурированный объект <see cref="LogMessage"/>.
        /// </summary>
        /// <param name="view">Экземпляр логгера.</param>
        /// <param name="moduleName">Имя модуля.</param>
        /// <param name="text">Текст сообщения.</param>
        /// <param name="type">Тип сообщения.</param>
        public static void LogModuleText(this ILotusLoggerView? view, string moduleName, string text, TLogType type = TLogType.Info)
        {
            if (view != null)
            {
                view.Log(new LogMessage(moduleName, text, type));
            }
        }
        #endregion
    }
    /**@}*/
}
