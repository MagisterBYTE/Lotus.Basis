using System;
using System.Collections.Generic;

namespace Lotus.Core
{
    /** \addtogroup CoreMessage
    *@{*/
    /// <summary>
    /// Определение интерфейса издателя сообщений.
    /// </summary>
    public interface ILotusPublisher : ILotusNameable
    {
        /// <summary>
        /// Регистрация подписки на обработку всех сообщений.
        /// </summary>
        /// <param name="messageHandler">Интерфейс для обработки сообщений.</param>
        void RegisterMessageHandler(ILotusMessageHandler messageHandler);

        /// <summary>
        /// Регистрация подписки на обработку сообщений с указанным именем.
        /// </summary>
        /// <param name="messageName">Имя сообщения.</param>
        /// <param name="messageHandler">Интерфейс для обработки сообщений.</param>
        void RegisterMessageHandler(string messageName, ILotusMessageHandler messageHandler);

        /// <summary>
        /// Регистрация подписки на обработку сообщений с указанным идентификатором.
        /// </summary>
        /// <param name="messageId">Идентификатор сообщения.</param>
        /// <param name="messageHandler">Интерфейс для обработки сообщений.</param>
        void RegisterMessageHandler(int messageId, ILotusMessageHandler messageHandler);

        /// <summary>
        /// Регистрация типизированного обработчика на все сообщения типа <typeparamref name="TData"/>.
        /// </summary>
        /// <typeparam name="TData">Тип данных сообщения.</typeparam>
        /// <param name="messageHandler">Типизированный обработчик.</param>
        void RegisterMessageHandler<TData>(ILotusMessageHandler<TData> messageHandler);

        /// <summary>
        /// Регистрация типизированного обработчика на сообщения с указанным именем.
        /// </summary>
        /// <typeparam name="TData">Тип данных сообщения.</typeparam>
        /// <param name="messageName">Имя сообщения.</param>
        /// <param name="messageHandler">Типизированный обработчик.</param>
        void RegisterMessageHandler<TData>(string messageName, ILotusMessageHandler<TData> messageHandler);

        /// <summary>
        /// Регистрация типизированного обработчика на сообщения с указанным идентификатором.
        /// </summary>
        /// <typeparam name="TData">Тип данных сообщения.</typeparam>
        /// <param name="messageId">Идентификатор сообщения.</param>
        /// <param name="messageHandler">Типизированный обработчик.</param>
        void RegisterMessageHandler<TData>(int messageId, ILotusMessageHandler<TData> messageHandler);

        /// <summary>
        /// Отмена регистрации подписки на обработку всех сообщений.
        /// </summary>
        /// <param name="messageHandler">Интерфейс для обработки сообщений.</param>
        void UnRegisterMessageHandler(ILotusMessageHandler messageHandler);

        /// <summary>
        /// Отмена регистрации подписки на обработку сообщений с указанным именем.
        /// </summary>
        /// <param name="messageName">Имя сообщения.</param>
        /// <param name="messageHandler">Интерфейс для обработки сообщений.</param>
        void UnRegisterMessageHandler(string messageName, ILotusMessageHandler messageHandler);

        /// <summary>
        /// Отмена регистрации подписки на обработку сообщений с указанным идентификатором.
        /// </summary>
        /// <param name="messageId">Идентификатор сообщения.</param>
        /// <param name="messageHandler">Интерфейс для обработки сообщений.</param>
        void UnRegisterMessageHandler(int messageId, ILotusMessageHandler messageHandler);

        /// <summary>
        /// Отмена регистрации типизированного обработчика.
        /// </summary>
        /// <typeparam name="TData">Тип данных сообщения.</typeparam>
        /// <param name="messageHandler">Типизированный обработчик.</param>
        void UnRegisterMessageHandler<TData>(ILotusMessageHandler<TData> messageHandler);

        /// <summary>
        /// Отмена регистрации типизированного обработчика для указанного имени сообщения.
        /// </summary>
        /// <typeparam name="TData">Тип данных сообщения.</typeparam>
        /// <param name="messageName">Имя сообщения.</param>
        /// <param name="messageHandler">Типизированный обработчик.</param>
        void UnRegisterMessageHandler<TData>(string messageName, ILotusMessageHandler<TData> messageHandler);

        /// <summary>
        /// Отмена регистрации типизированного обработчика для указанного идентификатора сообщения.
        /// </summary>
        /// <typeparam name="TData">Тип данных сообщения.</typeparam>
        /// <param name="messageId">Идентификатор сообщения.</param>
        /// <param name="messageHandler">Типизированный обработчик.</param>
        void UnRegisterMessageHandler<TData>(int messageId, ILotusMessageHandler<TData> messageHandler);
    }

    /// <summary>
    /// Издатель сообщений.
    /// </summary>
    /// <remarks>
    /// Реализация издателя сообщений, который хранит обработчики (глобальные, по имени, по идентификатору и типизированные)
    /// и обеспечивает потокобезопасную постановку в очередь и рассылку сообщений без утечек памяти.
    /// </remarks>
    public class Publisher : ILotusPublisher
    {
        #region Inner types
        /// <summary>
        /// Структура команды подписки на обработку сообщений.
        /// </summary>
        private readonly struct SubscriptionCommand
        {
            /// <summary>
            /// Флаг добавления или удаления подписки.
            /// </summary>
            public readonly bool IsAdd;
            /// <summary>
            /// Имя сообщения.
            /// </summary>
            public readonly string? NameKey;
            /// <summary>
            /// Идентификатор сообщения.
            /// </summary>
            public readonly int? IdKey;
            /// <summary>
            /// Обработчик сообщений.
            /// </summary>
            public readonly ILotusMessageHandler Handler;

            /// <summary>
            /// Конструктор инициализирует объект класса указанными параметрами.
            /// </summary>
            /// <param name="isAdd">Флаг добавления или удаления подписки.</param>
            /// <param name="nameKey">Имя сообщения.</param>
            /// <param name="idKey">Идентификатор сообщения.</param>
            /// <param name="handler">Обработчик сообщений.</param>
            public SubscriptionCommand(bool isAdd, string? nameKey, int? idKey, ILotusMessageHandler handler)
            {
                IsAdd = isAdd;
                NameKey = nameKey;
                IdKey = idKey;
                Handler = handler;
            }
        }

        /// <summary>
        /// Пул аргументов сообщений, который при выдаче привязывает объект к себе.
        /// </summary>
        /// <typeparam name="TMessage">Тип аргументов сообщения.</typeparam>
        private sealed class MessageArgsPool<TMessage> : PoolManager<TMessage>
            where TMessage : MessageArgs
        {
            /// <summary>
            /// Конструктор инициализирует пул указанными параметрами.
            /// </summary>
            /// <param name="initialCapacity">Начальная вместимость пула.</param>
            /// <param name="constructor">Фабрика создания аргументов сообщения.</param>
            public MessageArgsPool(int initialCapacity, Func<TMessage> constructor)
                : base(initialCapacity, constructor)
            {
            }

            /// <inheritdoc/>
            protected override void OnBeforeTake(TMessage poolObject)
            {
                base.OnBeforeTake(poolObject);
                poolObject._ownerPool = this;
                poolObject._isPoolObject = true;
                poolObject._isEnqueued = false;
            }

            /// <inheritdoc/>
            protected override void OnBeforeRelease(TMessage poolObject)
            {
                base.OnBeforeRelease(poolObject);
                poolObject._isPoolObject = false;
                poolObject._isEnqueued = false;
            }
        }
        #endregion

        #region Static methods
        /// <summary>
        /// Конструирование объекта базового класса для определения аргумента сообщения.
        /// </summary>
        /// <returns>Объект.</returns>
        public static MessageArgs ConstructorMessageArgs()
        {
            return new MessageArgs();
        }

        /// <summary>
        /// Конструирование типизированного объекта аргумента сообщения.
        /// </summary>
        /// <typeparam name="TData">Тип полезных данных сообщения.</typeparam>
        /// <returns>Типизированный объект аргумента сообщения.</returns>
        public static MessageArgs<TData> ConstructorMessageArgs<TData>()
        {
            return new MessageArgs<TData>();
        }
        #endregion

        #region Fields
        protected internal string _name;
        protected internal readonly PoolManager<MessageArgs> _messageArgsPools;
        protected internal readonly Dictionary<Type, ILotusPoolManager> _typedPools;
        protected internal readonly ListArray<ILotusMessageHandler> _globalHandlers;
        protected internal readonly Dictionary<string, ListArray<ILotusMessageHandler>> _namedHandlers;
        protected internal readonly Dictionary<int, ListArray<ILotusMessageHandler>> _idHandlers;
        protected internal readonly QueueArray<MessageArgs> _queueMessages;

        private readonly object _syncRoot = new();
        private readonly List<SubscriptionCommand> _pendingCommands = new();
        private bool _isDispatching;
        #endregion

        #region Properties
        /// <summary>
        /// Имя издателя.
        /// </summary>
        public string Name
        {
            get { return _name; }
            set { _name = value ?? string.Empty; }
        }

        /// <summary>
        /// Пул объектов базового типа аргументов сообщения.
        /// </summary>
        /// <remarks>
        /// Объект, взятый из этого пула напрямую, можно отправить через <see cref="SendMessage(MessageArgs)"/>.
        /// После обработки издатель сам вернёт его в пул.
        /// </remarks>
        public PoolManager<MessageArgs> MessageArgsPools
        {
            get { return _messageArgsPools; }
        }

        /// <summary>
        /// Список глобальных обработчиков, получающих все сообщения.
        /// </summary>
        public ListArray<ILotusMessageHandler> MessageHandlers
        {
            get { return _globalHandlers; }
        }

        /// <summary>
        /// Очередь сообщений.
        /// </summary>
        public QueueArray<MessageArgs> QueueMessages
        {
            get { return _queueMessages; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public Publisher()
            : this(string.Empty)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="name">Имя издателя.</param>
        public Publisher(string? name)
        {
            _name = name ?? string.Empty;
            _messageArgsPools = new MessageArgsPool<MessageArgs>(100, ConstructorMessageArgs);
            _typedPools = new Dictionary<Type, ILotusPoolManager>();
            _globalHandlers = new ListArray<ILotusMessageHandler>(16);
            _namedHandlers = new Dictionary<string, ListArray<ILotusMessageHandler>>(StringComparer.Ordinal);
            _idHandlers = new Dictionary<int, ListArray<ILotusMessageHandler>>();
            _queueMessages = new QueueArray<MessageArgs>(100);
        }
        #endregion

        #region ILotusPublisher methods
        /// <inheritdoc/>
        public virtual void RegisterMessageHandler(ILotusMessageHandler messageHandler)
        {
            if (messageHandler == null) return;

            lock (_syncRoot)
            {
                if (_isDispatching)
                {
                    _pendingCommands.Add(new SubscriptionCommand(true, null, null, messageHandler));
                    return;
                }

                AddGlobalHandlerInternal(messageHandler);
            }
        }

        /// <inheritdoc/>
        public virtual void RegisterMessageHandler(string messageName, ILotusMessageHandler messageHandler)
        {
            if (string.IsNullOrEmpty(messageName) || messageHandler == null) return;

            lock (_syncRoot)
            {
                if (_isDispatching)
                {
                    _pendingCommands.Add(new SubscriptionCommand(true, messageName, null, messageHandler));
                    return;
                }

                AddNamedHandlerInternal(messageName, messageHandler);
            }
        }

        /// <inheritdoc/>
        public virtual void RegisterMessageHandler(int messageId, ILotusMessageHandler messageHandler)
        {
            if (messageHandler == null) return;

            lock (_syncRoot)
            {
                if (_isDispatching)
                {
                    _pendingCommands.Add(new SubscriptionCommand(true, null, messageId, messageHandler));
                    return;
                }

                AddIdHandlerInternal(messageId, messageHandler);
            }
        }

        /// <inheritdoc/>
        public virtual void RegisterMessageHandler<TData>(ILotusMessageHandler<TData> messageHandler)
        {
            if (messageHandler == null) return;
            RegisterMessageHandler(new TypedMessageHandlerAdapter<TData>(messageHandler));
        }

        /// <inheritdoc/>
        public virtual void RegisterMessageHandler<TData>(string messageName, ILotusMessageHandler<TData> messageHandler)
        {
            if (string.IsNullOrEmpty(messageName) || messageHandler == null) return;
            RegisterMessageHandler(messageName, new TypedMessageHandlerAdapter<TData>(messageHandler));
        }

        /// <inheritdoc/>
        public virtual void RegisterMessageHandler<TData>(int messageId, ILotusMessageHandler<TData> messageHandler)
        {
            if (messageHandler == null) return;
            RegisterMessageHandler(messageId, new TypedMessageHandlerAdapter<TData>(messageHandler));
        }

        /// <inheritdoc/>
        public virtual void UnRegisterMessageHandler(ILotusMessageHandler messageHandler)
        {
            if (messageHandler == null) return;

            lock (_syncRoot)
            {
                if (_isDispatching)
                {
                    _pendingCommands.Add(new SubscriptionCommand(false, null, null, messageHandler));
                    return;
                }

                RemoveGlobalHandlerInternal(messageHandler);
            }
        }

        /// <inheritdoc/>
        public virtual void UnRegisterMessageHandler(string messageName, ILotusMessageHandler messageHandler)
        {
            if (string.IsNullOrEmpty(messageName) || messageHandler == null) return;

            lock (_syncRoot)
            {
                if (_isDispatching)
                {
                    _pendingCommands.Add(new SubscriptionCommand(false, messageName, null, messageHandler));
                    return;
                }

                RemoveNamedHandlerInternal(messageName, messageHandler);
            }
        }

        /// <inheritdoc/>
        public virtual void UnRegisterMessageHandler(int messageId, ILotusMessageHandler messageHandler)
        {
            if (messageHandler == null) return;

            lock (_syncRoot)
            {
                if (_isDispatching)
                {
                    _pendingCommands.Add(new SubscriptionCommand(false, null, messageId, messageHandler));
                    return;
                }

                RemoveIdHandlerInternal(messageId, messageHandler);
            }
        }

        /// <inheritdoc/>
        public virtual void UnRegisterMessageHandler<TData>(ILotusMessageHandler<TData> messageHandler)
        {
            if (messageHandler == null) return;
            UnRegisterMessageHandler(new TypedMessageHandlerAdapter<TData>(messageHandler));
        }

        /// <inheritdoc/>
        public virtual void UnRegisterMessageHandler<TData>(string messageName, ILotusMessageHandler<TData> messageHandler)
        {
            if (string.IsNullOrEmpty(messageName) || messageHandler == null) return;
            UnRegisterMessageHandler(messageName, new TypedMessageHandlerAdapter<TData>(messageHandler));
        }

        /// <inheritdoc/>
        public virtual void UnRegisterMessageHandler<TData>(int messageId, ILotusMessageHandler<TData> messageHandler)
        {
            if (messageHandler == null) return;
            UnRegisterMessageHandler(messageId, new TypedMessageHandlerAdapter<TData>(messageHandler));
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Получить пул типизированных аргументов сообщений.
        /// </summary>
        /// <typeparam name="TData">Тип полезных данных сообщения.</typeparam>
        /// <returns>Пул или <see langword="null"/>, если сообщения этого типа ещё не отправлялись.</returns>
        public ILotusPoolManager? GetTypedMessageArgsPool<TData>()
        {
            lock (_syncRoot)
            {
                return _typedPools.TryGetValue(typeof(TData), out var poolManager) ? poolManager : null;
            }
        }

        /// <summary>
        /// Обработка накопленных в очереди сообщений.
        /// </summary>
        /// <remarks>
        /// Обрабатывает только сообщения, присутствовавшие в очереди на момент старта вызова,
        /// предотвращая зацикливание при отправке новых сообщений из обработчиков.
        /// Также гарантированно возвращает объекты из пула даже при отсутствии подписчиков.
        /// </remarks>
        public void OnUpdate()
        {
            int countToProcess;
            lock (_syncRoot)
            {
                countToProcess = _queueMessages.Count;
                if (countToProcess == 0)
                {
                    return;
                }
                _isDispatching = true;
            }

            try
            {
                for (var msgIndex = 0; msgIndex < countToProcess; msgIndex++)
                {
                    MessageArgs? message;
                    lock (_syncRoot)
                    {
                        if (_queueMessages.Count == 0)
                        {
                            break;
                        }
                        message = _queueMessages.Dequeue();
                    }

                    if (message == null)
                    {
                        continue;
                    }

                    try
                    {
                        DispatchSingleMessage(message);
                    }
                    finally
                    {
                        // Возвращаем объект в пул-владелец даже без подписчиков или при исключении в обработчике.
                        lock (_syncRoot)
                        {
                            message.ReleaseToOwnerPool();
                        }
                    }
                }
            }
            finally
            {
                lock (_syncRoot)
                {
                    _isDispatching = false;
                    ApplyPendingCommands();
                }
            }
        }

        /// <summary>
        /// Очистка очереди сообщений, всех подписок и пулов.
        /// </summary>
        public void Clear()
        {
            lock (_syncRoot)
            {
                while (_queueMessages.Count > 0)
                {
                    var msg = _queueMessages.Dequeue();
                    msg?.ReleaseToOwnerPool();
                }

                _pendingCommands.Clear();
                _globalHandlers.Clear();
                _namedHandlers.Clear();
                _idHandlers.Clear();
                _messageArgsPools.Clear();

                foreach (var typedPool in _typedPools.Values)
                {
                    typedPool.Clear();
                }
                _typedPools.Clear();
            }
        }
        #endregion

        #region Send methods
        /// <summary>
        /// Послать готовый объект аргументов сообщения.
        /// </summary>
        /// <remarks>
        /// Объект из пула можно поставить в очередь только один раз за время его выдачи.
        /// Чтобы переслать обрабатываемое сообщение, отправьте новое сообщение с теми же данными.
        /// </remarks>
        /// <param name="message">Аргументы сообщения.</param>
        /// <exception cref="InvalidOperationException">
        /// Выбрасывается, если объект из пула уже находится в очереди или уже возвращён в пул.
        /// </exception>
        public void SendMessage(MessageArgs? message)
        {
            if (message == null) return;

            lock (_syncRoot)
            {
                if (message._ownerPool != null)
                {
                    if (!message._isPoolObject || message._isEnqueued)
                    {
                        throw new InvalidOperationException(
                            $"Pooled message <{message.Name}> is already enqueued or released. Code: Publisher.SendMessage.InvalidPooledMessage.");
                    }

                    message._isEnqueued = true;
                }

                _queueMessages.Enqueue(message);
            }
        }

        /// <summary>
        /// Послать сообщение по имени.
        /// </summary>
        /// <param name="name">Имя сообщения.</param>
        /// <param name="data">Данные сообщения.</param>
        /// <param name="sender">Источник сообщения.</param>
        public void SendMessage(string name, object? data = null, object? sender = null)
        {
            lock (_syncRoot)
            {
                var message = TakeBaseMessageArgs();
                message.Name = name;
                message.Data = data;
                message.Sender = sender;
                _queueMessages.Enqueue(message);
            }
        }

        /// <summary>
        /// Послать сообщение по идентификатору.
        /// </summary>
        /// <param name="id">Уникальный идентификатор сообщения.</param>
        /// <param name="data">Данные сообщения.</param>
        /// <param name="sender">Источник сообщения.</param>
        public void SendMessage(int id, object? data = null, object? sender = null)
        {
            lock (_syncRoot)
            {
                var message = TakeBaseMessageArgs();
                message.Id = id;
                message.Data = data;
                message.Sender = sender;
                _queueMessages.Enqueue(message);
            }
        }

        /// <summary>
        /// Послать типизированное сообщение по имени без боксинга значимых типов.
        /// </summary>
        /// <typeparam name="TData">Тип полезных данных сообщения.</typeparam>
        /// <param name="name">Имя сообщения.</param>
        /// <param name="data">Типизированные данные сообщения.</param>
        /// <param name="sender">Источник сообщения.</param>
        public void SendMessage<TData>(string name, TData? data, object? sender = null)
        {
            lock (_syncRoot)
            {
                var message = TakeTypedMessageArgs<TData>();
                message.Name = name;
                message.TypedData = data;
                message.Sender = sender;
                _queueMessages.Enqueue(message);
            }
        }

        /// <summary>
        /// Послать типизированное сообщение по идентификатору без боксинга значимых типов.
        /// </summary>
        /// <typeparam name="TData">Тип полезных данных сообщения.</typeparam>
        /// <param name="id">Уникальный идентификатор сообщения.</param>
        /// <param name="data">Типизированные данные сообщения.</param>
        /// <param name="sender">Источник сообщения.</param>
        public void SendMessage<TData>(int id, TData? data, object? sender = null)
        {
            lock (_syncRoot)
            {
                var message = TakeTypedMessageArgs<TData>();
                message.Id = id;
                message.TypedData = data;
                message.Sender = sender;
                _queueMessages.Enqueue(message);
            }
        }
        #endregion

        #region Private helpers
        /// <summary>
        /// Взятие базового объекта аргументов сообщения.
        /// </summary>
        /// <returns>Базовый объект аргументов сообщения.</returns>
        private MessageArgs TakeBaseMessageArgs()
        {
            var message = _messageArgsPools.Take();
            message._isEnqueued = true;
            return message;
        }

        /// <summary>
        /// Взятие типизированного объекта аргументов сообщения.
        /// </summary>
        /// <typeparam name="TData">Тип полезных данных сообщения.</typeparam>
        /// <returns>Типизированный объект аргументов сообщения.</returns>
        private MessageArgs<TData> TakeTypedMessageArgs<TData>()
        {
            var type = typeof(TData);
            if (!_typedPools.TryGetValue(type, out var poolManager) ||
                poolManager is not PoolManager<MessageArgs<TData>> typedPool)
            {
                typedPool = new MessageArgsPool<MessageArgs<TData>>(32, ConstructorMessageArgs<TData>);
                _typedPools[type] = typedPool;
            }

            var item = typedPool.Take();
            item._isEnqueued = true;
            return item;
        }

        /// <summary>
        /// Обработка одного сообщения.
        /// </summary>
        /// <param name="message">Аргументы сообщения.</param>
        private void DispatchSingleMessage(MessageArgs message)
        {
            // 1. Обработчики по имени.
            if (!string.IsNullOrEmpty(message.Name) &&
                _namedHandlers.TryGetValue(message.Name, out var namedList) &&
                namedList.Count > 0)
            {
                if (InvokeHandlerList(namedList, message))
                {
                    return;
                }
            }

            // 2. Обработчики по идентификатору.
            if (message.Id != 0 &&
                _idHandlers.TryGetValue(message.Id, out var idList) &&
                idList.Count > 0)
            {
                if (InvokeHandlerList(idList, message))
                {
                    return;
                }
            }

            // 3. Глобальные обработчики.
            if (_globalHandlers.Count > 0)
            {
                InvokeHandlerList(_globalHandlers, message);
            }
        }

        /// <summary>
        /// Вызов списка обработчиков сообщений.
        /// </summary>
        /// <param name="handlers">Список обработчиков сообщений.</param>
        /// <param name="message">Аргументы сообщения.</param>
        /// <returns>true, если сообщение было обработано; в противном случае false.</returns>
        private static bool InvokeHandlerList(ListArray<ILotusMessageHandler> handlers, MessageArgs message)
        {
            for (var i = 0; i < handlers.Count; i++)
            {
                var code = handlers[i].OnMessageHandler(message);

                if (code == XMessageHandlerResultCode.NEGATIVE_RESULT)
                {
#if UNITY_2017_1_OR_NEWER
                    UnityEngine.Debug.LogWarning(message.ToString());
#else
                    XLogger.LogWarning(message.ToString());
#endif
                }
                else if (code == XMessageHandlerResultCode.CONSUMED)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Добавление глобального обработчика сообщений.
        /// </summary>
        /// <param name="handler">Обработчик сообщений.</param>
        private void AddGlobalHandlerInternal(ILotusMessageHandler handler)
        {
            if (!_globalHandlers.Contains(handler))
            {
                _globalHandlers.Add(in handler);
            }
        }
        /// <summary>
        /// Удаление глобального обработчика сообщений.
        /// </summary>
        /// <param name="handler">Обработчик сообщений.</param>
        private void RemoveGlobalHandlerInternal(ILotusMessageHandler handler)
        {
            _globalHandlers.Remove(in handler);
        }

        /// <summary>
        /// Добавление обработчика сообщений по имени.
        /// </summary>
        /// <param name="name">Имя сообщения.</param>
        /// <param name="handler">Обработчик сообщений.</param>
        private void AddNamedHandlerInternal(string name, ILotusMessageHandler handler)
        {
            if (!_namedHandlers.TryGetValue(name, out var list))
            {
                list = new ListArray<ILotusMessageHandler>(4);
                _namedHandlers[name] = list;
            }

            if (!list.Contains(handler))
            {
                list.Add(in handler);
            }
        }

        /// <summary>
        /// Удаление обработчика сообщений по имени.
        /// </summary>
        /// <param name="name">Имя сообщения.</param>
        /// <param name="handler">Обработчик сообщений.</param>
        private void RemoveNamedHandlerInternal(string name, ILotusMessageHandler handler)
        {
            if (_namedHandlers.TryGetValue(name, out var list))
            {
                list.Remove(in handler);
                if (list.Count == 0)
                {
                    _namedHandlers.Remove(name);
                }
            }
        }

        /// <summary>
        /// Добавление обработчика сообщений по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор сообщения.</param>
        /// <param name="handler">Обработчик сообщений.</param>
        private void AddIdHandlerInternal(int id, ILotusMessageHandler handler)
        {
            if (!_idHandlers.TryGetValue(id, out var list))
            {
                list = new ListArray<ILotusMessageHandler>(4);
                _idHandlers[id] = list;
            }

            if (!list.Contains(handler))
            {
                list.Add(in handler);
            }
        }

        /// <summary>
        /// Удаление обработчика сообщений по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор сообщения.</param>
        /// <param name="handler">Обработчик сообщений.</param>
        private void RemoveIdHandlerInternal(int id, ILotusMessageHandler handler)
        {
            if (_idHandlers.TryGetValue(id, out var list))
            {
                list.Remove(in handler);
                if (list.Count == 0)
                {
                    _idHandlers.Remove(id);
                }
            }
        }

        /// <summary>
        /// Применение ожидающих команд.
        /// </summary>
        private void ApplyPendingCommands()
        {
            if (_pendingCommands.Count == 0)
            {
                return;
            }

            for (var i = 0; i < _pendingCommands.Count; i++)
            {
                var cmd = _pendingCommands[i];
                if (cmd.IsAdd)
                {
                    if (cmd.NameKey != null)
                        AddNamedHandlerInternal(cmd.NameKey, cmd.Handler);
                    else if (cmd.IdKey.HasValue)
                        AddIdHandlerInternal(cmd.IdKey.Value, cmd.Handler);
                    else
                        AddGlobalHandlerInternal(cmd.Handler);
                }
                else
                {
                    if (cmd.NameKey != null)
                        RemoveNamedHandlerInternal(cmd.NameKey, cmd.Handler);
                    else if (cmd.IdKey.HasValue)
                        RemoveIdHandlerInternal(cmd.IdKey.Value, cmd.Handler);
                    else
                        RemoveGlobalHandlerInternal(cmd.Handler);
                }
            }

            _pendingCommands.Clear();
        }
        #endregion
    }
    /**@}*/
}
