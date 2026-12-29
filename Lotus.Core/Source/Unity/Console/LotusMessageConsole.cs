#if UNITY_2017_1_OR_NEWER
using System;
using System.Collections.Generic;
using System.Text;

using UnityEngine;

namespace Lotus.Core
{
    /**
     * \defgroup CoreUnityConsole Подсистема консоли Unity
     * \ingroup Core
     * \brief Подсистема консоли для осуществления отладки, отображения сообщений, отправки команд и сообщений.
     * \details
        //## Возможности/особенности
        1. Показ/скрытие окна консоли, фильтрация и очистка списка сообщений из XLogger
        2. Исполнение зарегистрированных команд с передачей строки аргументов
        3. Отправка сообщений через XMessageDispatcher

        //## Использование
        1. Диспетчер консоли можно использовать вручную (непосредственно вызывать его методы в нужных местах)
        или посредством \ref Lotus.Core.LotusSystemDispatcher
     * @{
     */
    /// <summary>
    /// Режим работы строки ввода консоли
    /// </summary>
    public enum TConsoleInputMode
    {
        /// <summary>
        /// Ввод скрыт (только просмотр логов)
        /// </summary>
        None = 0,

        /// <summary>
        /// Выполнение зарегистрированных консольных команд
        /// </summary>
        Command = 1,

        /// <summary>
        /// Отправка сообщений через XMessageDispatcher
        /// </summary>
        Message = 2
    }

    /// <summary>
    /// Класс для хранения информации о сообщении, переданном через консоль
    /// </summary>
    /// <remarks>
    /// Экземпляры создаются как одиночные объекты и не размещаются в пуле.
    /// </remarks>
    public class CMessageConsole : MessageArgs
    {
        #region Static methods
        /// <summary>
        /// Создание сообщения из строки ввода (первое слово — имя, остаток строки — аргумент)
        /// </summary>
        /// <param name="inputString">Строка ввода</param>
        /// <returns>Сформированное сообщение</returns>
        public static CMessageConsole CreateFromInputString(string inputString)
        {
            if (string.IsNullOrWhiteSpace(inputString))
            {
                return new CMessageConsole(string.Empty, string.Empty);
            }

            var trimmed = inputString.Trim();
            var spaceIndex = trimmed.IndexOf(' ');
            if (spaceIndex < 0)
            {
                return new CMessageConsole(trimmed, string.Empty);
            }

            var name = trimmed.Substring(0, spaceIndex);
            var arg = trimmed.Substring(spaceIndex + 1).Trim();
            return new CMessageConsole(name, arg);
        }
        #endregion

        #region Properties
        /// <summary>
        /// Аргумент сообщения. Хранится в <see cref="MessageArgs.Data"/>.
        /// </summary>
        public string Argument
        {
            get { return _data as string ?? string.Empty; }
            set { _data = value ?? string.Empty; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями
        /// </summary>
        public CMessageConsole()
            : this(string.Empty, string.Empty)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами
        /// </summary>
        /// <param name="name">Имя сообщения</param>
        public CMessageConsole(string name)
            : this(name, string.Empty)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами
        /// </summary>
        /// <param name="name">Имя сообщения</param>
        /// <param name="argument">Аргумент сообщения</param>
        public CMessageConsole(string name, string argument)
            : base(name)
        {
            _data = argument ?? string.Empty;
        }
        #endregion
    }
    /**@}*/
}
#endif
