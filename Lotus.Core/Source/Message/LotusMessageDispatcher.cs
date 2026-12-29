using System;

namespace Lotus.Core
{
    /** \addtogroup CoreMessage
    *@{*/
    /// <summary>
    /// Центральный диспетчер для работы с сообщениями.
    /// </summary>
    /// <remarks>
    /// Реализация центрального диспетчера сообщений, который использует издателя по умолчанию и обеспечивает
    /// централизованную посылку, маршрутизацию и обработку сообщений.
    /// Методы центрального диспетчера нужно вызывать вручную в соответствующих местах.
    /// </remarks>
    public static class XMessageDispatcher
    {
        #region Const
        /// <summary>
        /// Имя издателя по умолчанию.
        /// </summary>
        public const string DefaultName = "Default";
        #endregion

        #region Fields
        private static readonly object _syncRoot = new();
        private static ListArray<Publisher>? _publishers;
        #endregion

        #region Properties
        /// <summary>
        /// Список всех издателей.
        /// </summary>
        public static ListArray<Publisher> Publishers
        {
            get
            {
                if (_publishers == null)
                {
                    OnInit();
                }
                return _publishers!;
            }
        }

        /// <summary>
        /// Издатель по умолчанию.
        /// </summary>
        public static Publisher Default
        {
            get
            {
                return Publishers[0];
            }
        }
        #endregion

        #region Dispatcher methods
        /// <summary>
        /// Перезапуск данных центрального диспетчера в режиме редактора (при отключенной перезагрузке домена в Unity).
        /// </summary>
#if UNITY_2017_1_OR_NEWER
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
#endif
        public static void OnResetEditor()
        {
            lock (_syncRoot)
            {
                if (_publishers != null)
                {
                    for (var i = 0; i < _publishers.Count; i++)
                    {
                        _publishers[i].Clear();
                    }
                    _publishers.Clear();
                    _publishers = null;
                }
            }
        }

        /// <summary>
        /// Первичная инициализация данных центрального диспетчера для работы с сообщениями.
        /// </summary>
        public static void OnInit()
        {
            lock (_syncRoot)
            {
                if (_publishers == null)
                {
                    _publishers = [new Publisher(DefaultName)];
                }
            }
        }

        /// <summary>
        /// Обработка сообщений по всем зарегистрированным издателям.
        /// </summary>
        public static void OnUpdate()
        {
            var publishers = Publishers;
            for (var i = 0; i < publishers.Count; i++)
            {
                publishers[i].OnUpdate();
            }
        }

        /// <summary>
        /// Получить существующего или создать нового издателя с указанным именем.
        /// </summary>
        /// <param name="name">Имя издателя.</param>
        /// <returns>Экземпляр издателя.</returns>
        public static Publisher GetOrCreatePublisher(string? name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return Default;
            }

            lock (_syncRoot)
            {
                var publishers = Publishers;
                for (var i = 0; i < publishers.Count; i++)
                {
                    if (string.Equals(publishers[i].Name, name, StringComparison.Ordinal))
                    {
                        return publishers[i];
                    }
                }

                var created = new Publisher(name);
                publishers.Add(in created);
                return created;
            }
        }

        /// <summary>
        /// Удалить именованного издателя (издатель по умолчанию не удаляется).
        /// </summary>
        /// <param name="name">Имя издателя.</param>
        /// <returns><c>true</c>, если издатель был найден и удален.</returns>
        public static bool RemovePublisher(string? name)
        {
            if (string.IsNullOrEmpty(name) || string.Equals(name, DefaultName, StringComparison.Ordinal))
            {
                return false;
            }

            lock (_syncRoot)
            {
                if (_publishers == null)
                {
                    return false;
                }

                for (var i = 1; i < _publishers.Count; i++)
                {
                    if (string.Equals(_publishers[i].Name, name, StringComparison.Ordinal))
                    {
                        _publishers[i].Clear();
                        _publishers.RemoveAt(i);
                        return true;
                    }
                }

                return false;
            }
        }
        #endregion

        #region ILotusMessageHandler methods
        /// <summary>
        /// Регистрация подписки на обработку всех сообщений.
        /// </summary>
        /// <param name="messageHandler">Интерфейс для обработки сообщений.</param>
        public static void RegisterMessageHandler(ILotusMessageHandler messageHandler)
        {
            Default.RegisterMessageHandler(messageHandler);
        }

        /// <summary>
        /// Регистрация подписки на обработку сообщений с указанным именем.
        /// </summary>
        /// <param name="messageName">Имя сообщения.</param>
        /// <param name="messageHandler">Интерфейс для обработки сообщений.</param>
        public static void RegisterMessageHandler(string messageName, ILotusMessageHandler messageHandler)
        {
            Default.RegisterMessageHandler(messageName, messageHandler);
        }

        /// <summary>
        /// Регистрация подписки на обработку сообщений с указанным идентификатором.
        /// </summary>
        /// <param name="messageId">Идентификатор сообщения.</param>
        /// <param name="messageHandler">Интерфейс для обработки сообщений.</param>
        public static void RegisterMessageHandler(int messageId, ILotusMessageHandler messageHandler)
        {
            Default.RegisterMessageHandler(messageId, messageHandler);
        }

        /// <summary>
        /// Регистрация типизированного обработчика на все сообщения типа <typeparamref name="TData"/>.
        /// </summary>
        /// <typeparam name="TData">Тип данных сообщения.</typeparam>
        /// <param name="messageHandler">Типизированный обработчик.</param>
        public static void RegisterMessageHandler<TData>(ILotusMessageHandler<TData> messageHandler)
        {
            Default.RegisterMessageHandler(messageHandler);
        }

        /// <summary>
        /// Регистрация типизированного обработчика на сообщения с указанным именем.
        /// </summary>
        /// <typeparam name="TData">Тип данных сообщения.</typeparam>
        /// <param name="messageName">Имя сообщения.</param>
        /// <param name="messageHandler">Типизированный обработчик.</param>
        public static void RegisterMessageHandler<TData>(string messageName, ILotusMessageHandler<TData> messageHandler)
        {
            Default.RegisterMessageHandler(messageName, messageHandler);
        }

        /// <summary>
        /// Регистрация типизированного обработчика на сообщения с указанным идентификатором.
        /// </summary>
        /// <typeparam name="TData">Тип данных сообщения.</typeparam>
        /// <param name="messageId">Идентификатор сообщения.</param>
        /// <param name="messageHandler">Типизированный обработчик.</param>
        public static void RegisterMessageHandler<TData>(int messageId, ILotusMessageHandler<TData> messageHandler)
        {
            Default.RegisterMessageHandler(messageId, messageHandler);
        }

        /// <summary>
        /// Отмена регистрации подписки на обработку всех сообщений.
        /// </summary>
        /// <param name="messageHandler">Интерфейс для обработки сообщений.</param>
        public static void UnRegisterMessageHandler(ILotusMessageHandler messageHandler)
        {
            Default.UnRegisterMessageHandler(messageHandler);
        }

        /// <summary>
        /// Отмена регистрации подписки на обработку сообщений с указанным именем.
        /// </summary>
        /// <param name="messageName">Имя сообщения.</param>
        /// <param name="messageHandler">Интерфейс для обработки сообщений.</param>
        public static void UnRegisterMessageHandler(string messageName, ILotusMessageHandler messageHandler)
        {
            Default.UnRegisterMessageHandler(messageName, messageHandler);
        }

        /// <summary>
        /// Отмена регистрации подписки на обработку сообщений с указанным идентификатором.
        /// </summary>
        /// <param name="messageId">Идентификатор сообщения.</param>
        /// <param name="messageHandler">Интерфейс для обработки сообщений.</param>
        public static void UnRegisterMessageHandler(int messageId, ILotusMessageHandler messageHandler)
        {
            Default.UnRegisterMessageHandler(messageId, messageHandler);
        }

        /// <summary>
        /// Отмена регистрации типизированного обработчика.
        /// </summary>
        /// <typeparam name="TData">Тип данных сообщения.</typeparam>
        /// <param name="messageHandler">Типизированный обработчик.</param>
        public static void UnRegisterMessageHandler<TData>(ILotusMessageHandler<TData> messageHandler)
        {
            Default.UnRegisterMessageHandler(messageHandler);
        }

        /// <summary>
        /// Отмена регистрации типизированного обработчика для указанного имени сообщения.
        /// </summary>
        /// <typeparam name="TData">Тип данных сообщения.</typeparam>
        /// <param name="messageName">Имя сообщения.</param>
        /// <param name="messageHandler">Типизированный обработчик.</param>
        public static void UnRegisterMessageHandler<TData>(string messageName, ILotusMessageHandler<TData> messageHandler)
        {
            Default.UnRegisterMessageHandler(messageName, messageHandler);
        }

        /// <summary>
        /// Отмена регистрации типизированного обработчика для указанного идентификатора сообщения.
        /// </summary>
        /// <typeparam name="TData">Тип данных сообщения.</typeparam>
        /// <param name="messageId">Идентификатор сообщения.</param>
        /// <param name="messageHandler">Типизированный обработчик.</param>
        public static void UnRegisterMessageHandler<TData>(int messageId, ILotusMessageHandler<TData> messageHandler)
        {
            Default.UnRegisterMessageHandler(messageId, messageHandler);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Послать сообщение.
        /// </summary>
        /// <param name="message">Аргументы сообщения.</param>
        public static void SendMessage(MessageArgs? message)
        {
            Default.SendMessage(message);
        }

        /// <summary>
        /// Послать сообщение по имени.
        /// </summary>
        /// <param name="name">Имя сообщения.</param>
        /// <param name="data">Данные сообщения.</param>
        /// <param name="sender">Источник сообщения.</param>
        public static void SendMessage(string name, object? data = null, object? sender = null)
        {
            Default.SendMessage(name, data, sender);
        }

        /// <summary>
        /// Послать сообщение по идентификатору.
        /// </summary>
        /// <param name="id">Уникальный идентификатор сообщения.</param>
        /// <param name="data">Данные сообщения.</param>
        /// <param name="sender">Источник сообщения.</param>
        public static void SendMessage(int id, object? data = null, object? sender = null)
        {
            Default.SendMessage(id, data, sender);
        }

        /// <summary>
        /// Послать типизированное сообщение по имени без боксинга значимых типов.
        /// </summary>
        /// <typeparam name="TData">Тип полезных данных сообщения.</typeparam>
        /// <param name="name">Имя сообщения.</param>
        /// <param name="data">Типизированные данные сообщения.</param>
        /// <param name="sender">Источник сообщения.</param>
        public static void SendMessage<TData>(string name, TData? data, object? sender = null)
        {
            Default.SendMessage(name, data, sender);
        }

        /// <summary>
        /// Послать типизированное сообщение по идентификатору без боксинга значимых типов.
        /// </summary>
        /// <typeparam name="TData">Тип полезных данных сообщения.</typeparam>
        /// <param name="id">Уникальный идентификатор сообщения.</param>
        /// <param name="data">Типизированные данные сообщения.</param>
        /// <param name="sender">Источник сообщения.</param>
        public static void SendMessage<TData>(int id, TData? data, object? sender = null)
        {
            Default.SendMessage(id, data, sender);
        }
        #endregion
    }
    /**@}*/
}
