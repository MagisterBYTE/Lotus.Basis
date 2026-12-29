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
        /// <remarks>
        /// Аргументы действительны только на время вызова: после обработки они могут быть возвращены в пул.
        /// Если данные нужны позже, сохраните их значения, а не ссылку на <paramref name="args"/>.
        /// </remarks>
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
        /// <remarks>
        /// Аргументы действительны только на время вызова: после обработки они могут быть возвращены в пул.
        /// Если данные нужны позже, сохраните их значения, а не ссылку на <paramref name="args"/>.
        /// </remarks>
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
        /// <summary>
        /// Внутренний обработчик.
        /// </summary>
        /// <value>Внутренний обработчик.</value>
        public ILotusMessageHandler<TData> InnerHandler => _handler;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="handler">Внутренний обработчик.</param>
        public TypedMessageHandlerAdapter(ILotusMessageHandler<TData> handler)
        {
            _handler = handler ?? throw new ArgumentNullException(nameof(handler));
        }
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет равенство текущего объекта и указанного объекта.
        /// </summary>
        /// <param name="other">Объект для сравнения.</param>
        /// <returns>true, если объекты равны; в противном случае false.</returns>
        public bool Equals(TypedMessageHandlerAdapter<TData>? other)
        {
            if (other is null) return false;
            return ReferenceEquals(_handler, other._handler) || _handler.Equals(other._handler);
        }

        /// <summary>
        /// Проверяет равенство текущего объекта и указанного объекта.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>true, если объекты равны; в противном случае false.</returns>
        public override bool Equals(object? obj)
        {
            return obj is TypedMessageHandlerAdapter<TData> other && Equals(other);
        }

        /// <summary>
        /// Возвращает хэш-код текущего объекта.
        /// </summary>
        /// <returns>Хэш-код текущего объекта.</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(_handler);
        }
        #endregion

        #region Interface ILotusMessageHandler
        /// <summary>
        /// Основной метод для обработки сообщения.
        /// </summary>
        /// <param name="args">Аргументы сообщения.</param>
        /// <returns>Результат обработки сообщения (см. <see cref="XMessageHandlerResultCode"/>).</returns>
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
