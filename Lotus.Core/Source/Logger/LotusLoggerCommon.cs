using System;
using System.IO;
using System.Text;

namespace Lotus.Core
{
    /**
     * \defgroup CoreLogger Подсистема логирования
     * \ingroup Core
     * \brief Подсистема логирования представляет собой подсистему, предназначенную для трассировки, диагностики, отладки 
        и логирования процесса работы приложения.
     * \details
        ## Описание
        Центральный диспетчер подсистемы логирования \ref Lotus.Core.XLogger применяется для трассировки, диагностики, 
        отладки и логирования процесса работы приложения и обеспечивает хранение и регистрацию как всех 
        системных/межплатформенных сообщений, так и всех сообщений от бизнес-логики приложения.
    
        Сама подсистема лишь хранит все оповещения приложения, но не отображает их, так как отображение зависит от конечной
        платформы. Интерфейс регистратора(логгера) для отображения оповещений позволяет определить конкретный механизм 
        отображения в зависимости от платформы и иных целей.

       ## Использование
       1. Реализовать интерфейс(логгер) \ref Lotus.Core.ILotusLoggerView для вывода и отображения сообщений
       2. Присоединить объект-логгер к свойству \ref Lotus.Core.XLogger.Logger
     * @{
     */
    /// <summary>
    /// Тип сообщения.
    /// </summary>
    public enum TLogType
    {
        /// <summary>
        /// Полная трассировка сообщения
        /// </summary>
        Trace,

        /// <summary>
        /// Информационное сообщение.
        /// </summary>
        Info,

        /// <summary>
        /// Предупреждающее сообщение.
        /// </summary>
        Warning,

        /// <summary>
        /// Сообщение об ошибке.
        /// </summary>
        Error,

        /// <summary>
        /// Исключение.
        /// </summary>
        Exception,

        /// <summary>
        /// Информация об удачном выполнении задачи/операции.
        /// </summary>
        Succeed,

        /// <summary>
        /// Информация о неудачном выполнении задачи/операции.
        /// </summary>
        Failed
    }

    /// <summary>
    /// Структура сообщения лога.
    /// </summary>
    public class LogMessage
    {
        #region Properties
        /// <summary>
        /// Имя модуля/подсистемы.
        /// </summary>
        public string Module { get; set; }

        /// <summary>
        /// Текст сообщения.
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Имя метода, в котором произошел вызов.
        /// </summary>
        public string MemberName { get; set; }

        /// <summary>
        /// Полный путь к файлу, где произошел вызов.
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// Номер строки в файле, где произошел вызов.
        /// </summary>
        public int LineNumber { get; set; }

        /// <summary>
        /// Время сообщения (в секундах от старта или пользовательское).
        /// </summary>
        public float Time { get; set; }

        /// <summary>
        /// Дата и время создания сообщения.
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Тип сообщения.
        /// </summary>
        public TLogType Type { get; set; }

        /// <summary>
        /// Связанное исключение (если применимо).
        /// </summary>
        public Exception? Exception { get; set; }

        /// <summary>
        /// Стек вызовов (если применимо).
        /// </summary>
        public string? StackTrace { get; set; }

        /// <summary>
        /// Краткая трассировка сообщения с указанием файла, строки и метода.
        /// </summary>
        public string TraceShort
        {
            get
            {
                var hasMember = !string.IsNullOrEmpty(MemberName);
                var fileName = string.IsNullOrEmpty(FilePath) ? string.Empty : Path.GetFileNameWithoutExtension(FilePath);
                var hasFile = !string.IsNullOrEmpty(fileName);

                if (!hasMember && !hasFile)
                {
                    return string.Empty;
                }

                if (!hasFile)
                {
                    return MemberName;
                }

                if (LineNumber > 0)
                {
                    return hasMember
                        ? $"{MemberName} [{fileName}:{LineNumber}]"
                        : $"[{fileName}:{LineNumber}]";
                }

                return hasMember
                    ? $"{MemberName} [{fileName}]"
                    : $"[{fileName}]";
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public LogMessage()
        {
            Module = string.Empty;
            Text = string.Empty;
            MemberName = string.Empty;
            FilePath = string.Empty;
            LineNumber = 0;
            Time = GetCurrentTime();
            Timestamp = DateTime.Now;
            Type = TLogType.Info;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="text">Текст сообщения.</param>
        /// <param name="type">Тип сообщения.</param>
        public LogMessage(string? text, TLogType type)
        {
            Module = string.Empty;
            Text = text ?? string.Empty;
            MemberName = string.Empty;
            FilePath = string.Empty;
            LineNumber = 0;
            Time = GetCurrentTime();
            Timestamp = DateTime.Now;
            Type = type;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="module">Имя модуля/подсистемы.</param>
        /// <param name="text">Текст сообщения.</param>
        /// <param name="type">Тип сообщения.</param>
        public LogMessage(string? module, string? text, TLogType type)
        {
            Module = module ?? string.Empty;
            Text = text ?? string.Empty;
            MemberName = string.Empty;
            FilePath = string.Empty;
            LineNumber = 0;
            Time = GetCurrentTime();
            Timestamp = DateTime.Now;
            Type = type;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Разборка строки трассировки на компоненты.
        /// </summary>
        /// <param name="trace">Строка трассировки.</param>
        public void ParseTrace(string? trace)
        {
            if (string.IsNullOrEmpty(trace))
            {
                return;
            }

            var items = trace.Split(XCharHelper.SeparatorNewCarriageLine, StringSplitOptions.RemoveEmptyEntries);
            if (items.Length > 0)
            {
                Text = items[0];

                if (items.Length > 1)
                {
                    var data = items[1];

                    // Находим имя файла.
                    var indexFile = data.IndexOf("(at", StringComparison.Ordinal);
                    if (indexFile > -1)
                    {
                        // Формируем имя метода.
                        var rawMember = data.Substring(0, indexFile).Trim();

                        // Удаляем сигнатуру аргументов, если присутствует.
                        var indexParen = rawMember.IndexOf('(');
                        if (indexParen > -1)
                        {
                            rawMember = rawMember.Substring(0, indexParen).Trim();
                        }

                        // Находим последнюю точку.
                        var indexDot = rawMember.LastIndexOf('.');
                        MemberName = indexDot > -1 ? rawMember.Substring(indexDot + 1).Trim() : rawMember;

                        // Формируем имя файла (пропускаем префикс "(at").
                        var filePart = data.Substring(indexFile + 3).Trim();
                        if (filePart.EndsWith(")", StringComparison.Ordinal))
                        {
                            filePart = filePart.Substring(0, filePart.Length - 1).Trim();
                        }

                        // Находим двоеточие и извлекаем номер строки.
                        var indexColon = filePart.LastIndexOf(':');
                        if (indexColon > -1)
                        {
                            var lineStr = filePart.Substring(indexColon + 1).Trim();
                            if (int.TryParse(lineStr, out var line))
                            {
                                LineNumber = line;
                            }

                            filePart = filePart.Substring(0, indexColon).Trim();
                        }

                        FilePath = Path.GetFileNameWithoutExtension(filePart);
                    }
                }
            }
        }

        /// <summary>
        /// Разборка полной трассировки стека на компоненты.
        /// </summary>
        /// <param name="trace">Строка трассировки.</param>
        public void ParseStackTrace(string? trace)
        {
            if (string.IsNullOrEmpty(trace))
            {
                return;
            }

            StackTrace = trace;

            // Получаем список строк трассировки.
            var items = trace.Split(XCharHelper.SeparatorNewCarriageLine, StringSplitOptions.RemoveEmptyEntries);
            if (items.Length > 0)
            {
                // Делаем обратный порядок, чтобы получить последовательность от корня к месту вызова.
                Array.Reverse(items);

                var memberBuilder = new StringBuilder();
                var fileBuilder = new StringBuilder();

                for (var i = 0; i < items.Length; i++)
                {
                    var lineTrace = items[i];
                    var extractedMember = ExtractMemberName(lineTrace);
                    var extractedFile = ExtractFileName(lineTrace);

                    if (i == 0)
                    {
                        memberBuilder.Append(extractedMember);
                        fileBuilder.Append(extractedFile);
                    }
                    else
                    {
                        var indent = (XStringHelper.HierarchySpaces != null && i < XStringHelper.HierarchySpaces.Length)
                            ? XStringHelper.HierarchySpaces[i]
                            : new string(' ', i * 2);

                        memberBuilder.Append(indent).Append(extractedMember);
                        fileBuilder.Append('\n').Append(extractedFile);
                    }
                }

                MemberName = memberBuilder.ToString();
                FilePath = fileBuilder.ToString();
            }
        }

        /// <summary>
        /// Извлечь имя метода из строки трассировки.
        /// </summary>
        /// <param name="lineTrace">Строка трассировки.</param>
        /// <returns>Имя метода.</returns>
        public string ExtractMemberName(string? lineTrace)
        {
            if (string.IsNullOrEmpty(lineTrace))
            {
                return string.Empty;
            }

            // Находим начало аргументов метода.
            var indexParen = lineTrace.IndexOf('(');
            var memberName = indexParen > -1 ? lineTrace.Substring(0, indexParen) : lineTrace;

            // Убираем возможный префикс "at " или "в ".
            memberName = memberName.Trim();
            if (memberName.StartsWith("at ", StringComparison.Ordinal))
            {
                memberName = memberName.Substring(3).Trim();
            }

            // Находим последнюю точку перед именем метода.
            var indexDot = memberName.LastIndexOf('.');
            if (indexDot > -1)
            {
                memberName = memberName.Substring(indexDot + 1);
            }

            return memberName.Trim('\n', '\r', ' ');
        }

        /// <summary>
        /// Извлечь имя файла из строки трассировки.
        /// </summary>
        /// <param name="lineTrace">Строка трассировки.</param>
        /// <returns>Имя файла.</returns>
        public string ExtractFileName(string? lineTrace)
        {
            if (string.IsNullOrEmpty(lineTrace))
            {
                return string.Empty;
            }

            // Находим начало блока файла "(at ...)" или " in ...".
            var indexFile = lineTrace.LastIndexOf("(at", StringComparison.Ordinal);
            string filePath;

            if (indexFile > -1)
            {
                filePath = lineTrace.Substring(indexFile + 3);
            }
            else
            {
                var indexIn = lineTrace.LastIndexOf(" in ", StringComparison.Ordinal);
                if (indexIn == -1)
                {
                    return string.Empty;
                }
                filePath = lineTrace.Substring(indexIn + 4);
            }

            // Находим двоеточие перед номером строки и удаляем до него.
            var indexColon = filePath.LastIndexOf(':');
            if (indexColon > -1)
            {
                filePath = filePath.Substring(0, indexColon);
            }

            filePath = filePath.Trim('\n', '\r', ' ', '(', ')');
            return string.IsNullOrEmpty(filePath) ? string.Empty : Path.GetFileName(filePath);
        }

        /// <summary>
        /// Форматирование сообщения в читаемую строку для вывода или сохранения в файл.
        /// </summary>
        /// <returns>Отформатированная строка сообщения.</returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append('[').Append(Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff")).Append("] ");
            sb.Append('[').Append(Type).Append(']');

            if (!string.IsNullOrEmpty(Module))
            {
                sb.Append(" [").Append(Module).Append(']');
            }

            sb.Append(' ').Append(Text);

            var trace = TraceShort;
            if (!string.IsNullOrEmpty(trace))
            {
                sb.Append(" (").Append(trace).Append(')');
            }

            if (Exception != null)
            {
                sb.AppendLine().Append(Exception);
            }

            return sb.ToString();
        }
        #endregion

        #region Private methods
        private static float GetCurrentTime()
        {
#if UNITY_2017_1_OR_NEWER
            return UnityEngine.Time.realtimeSinceStartup;
#else
            return 0f;
#endif
        }
        #endregion
    }
    /**@}*/
}