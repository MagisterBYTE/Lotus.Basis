using System;

namespace Lotus.Core
{
    /** \addtogroup CoreMessage
    *@{*/
    /// <summary>
    /// Статический класс для определения типовых кодов обработки сообщения.
    /// </summary>
    /// <remarks>
    /// Сообщение может быть обработано с возвратом любого результата за исключением системных.
    /// </remarks>
    public static class XMessageHandlerResultCode
    {
        #region Const
        /// <summary>
        /// Сообщение выполнено с отрицательным результатом.
        /// </summary>
        public const int NEGATIVE_RESULT = -1;

        /// <summary>
        /// Сообщение не обработано.
        /// </summary>
        public const int NOT_PROCESSED = 0;

        /// <summary>
        /// Сообщение обработано.
        /// </summary>
        public const int PROCESSED = 1;

        /// <summary>
        /// Сообщение обработано и дальнейшая рассылка другим подписчикам должна быть остановлена.
        /// </summary>
        public const int CONSUMED = 2;
        #endregion
    }

    /// <summary>
    /// Интерфейс для определения возможности обработки сообщения.
    /// </summary>
    public interface ILotusMessageHandler
    {
        /// <summary>
        /// Основной метод для обработки сообщения.
        /// </summary>
        /// <param name="args">Аргументы сообщения.</param>
        /// <returns>Результат обработки сообщения (см. <see cref="XMessageHandlerResultCode"/>).</returns>
        int OnMessageHandler(MessageArgs args);
    }

    /// <summary>
    /// Типизированный интерфейс для обработки сообщений с данными типа <typeparamref name="TData"/> без боксинга.
    /// </summary>
    /// <typeparam name="TData">Тип полезных данных сообщения.</typeparam>
    public interface ILotusMessageHandler<TData>
    {
        /// <summary>
        /// Основной метод для обработки типизированного сообщения.
        /// </summary>
        /// <param name="args">Типизированные аргументы сообщения.</param>
        /// <returns>Результат обработки сообщения (см. <see cref="XMessageHandlerResultCode"/>).</returns>
        int OnMessageHandler(MessageArgs<TData> args);
    }

    /// <summary>
    /// Внутренняя обертка для адаптации типизированного обработчика <see cref="ILotusMessageHandler{TData}"/>
    /// к общему интерфейсу <see cref="ILotusMessageHandler"/>.
    /// </summary>
    /// <typeparam name="TData">Тип данных сообщения.</typeparam>
    internal sealed class TypedMessageHandlerAdapter<TData> : ILotusMessageHandler, IEquatable<TypedMessageHandlerAdapter<TData>>
    {
        #region Fields
        private readonly ILotusMessageHandler<TData> _handler;
        #endregion

        #region Properties
        public ILotusMessageHandler<TData> InnerHandler => _handler;
        #endregion

        #region Constructors
        public TypedMessageHandlerAdapter(ILotusMessageHandler<TData> handler)
        {
            _handler = handler ?? throw new ArgumentNullException(nameof(handler));
        }
        #endregion

        #region System methods
        public bool Equals(TypedMessageHandlerAdapter<TData>? other)
        {
            if (other is null) return false;
            return ReferenceEquals(_handler, other._handler) || _handler.Equals(other._handler);
        }

        public override bool Equals(object? obj)
        {
            return obj is TypedMessageHandlerAdapter<TData> other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_handler);
        }
        #endregion

        #region Interface ILotusMessageHandler
        public int OnMessageHandler(MessageArgs args)
        {
            if (args is MessageArgs<TData> typedArgs)
            {
                return _handler.OnMessageHandler(typedArgs);
            }

            return XMessageHandlerResultCode.NOT_PROCESSED;
        }
        #endregion
    }
    /**@}*/
}
