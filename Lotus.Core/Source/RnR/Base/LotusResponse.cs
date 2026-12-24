using System;
using System.Text.Json.Serialization;

namespace Lotus.Core
{
    /** \addtogroup CoreRequestAndResponse
    *@{*/
    /// <summary>
    /// Базовый интерфейс получения данных.
    /// </summary>
    public interface ILotusResponse
    {
        /// <summary>
        /// Результат получения данных.
        /// </summary>
        ILotusResult? Result { get; set; }
    }

    /// <summary>
    /// Интерфейс получения типизированных данных.
    /// </summary>
    /// <typeparam name="TPayload">Тип данных.</typeparam>
    public interface ILotusResponse<TPayload> : ILotusResponse
    {
        /// <summary>
        /// Данные.
        /// </summary>
        TPayload Payload { get; set; }
    }

    /// <summary>
    /// Класс для получения данных.
    /// </summary>
    public class Response : ILotusResponse
    {
        #region Static fields
        /// <summary>
        /// Результат успешного выполнения.
        /// </summary>
        public static readonly Response Ok = new(Lotus.Core.Result.Ok) { _isReadOnly = true };
        #endregion

        #region Static methods
        /// <summary>
        /// Формирование данных в случае неуспешности выполнения метода/операции.
        /// </summary>
        /// <param name="result">Результат/ответ.</param>
        /// <returns>Данные.</returns>
        public static Response Failed(ILotusResult result)
        {
            return new Response(result);
        }

        /// <summary>
        /// Формирование данных в случае неуспешности выполнения метода/операции.
        /// </summary>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Данные.</returns>
        public static Response Failed(int? code = null, object? value = null)
        {
            return new Response(false, code, value);
        }

        /// <summary>
        /// Формирование данных в случае неуспешности выполнения метода/операции.
        /// </summary>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Данные.</returns>
        public static Response Failed(string message, int? code = null, object? value = null)
        {
            return new Response(false, message, code, value);
        }

        /// <summary>
        /// Формирование данных в случае успешности выполнения метода/операции.
        /// </summary>
        /// <param name="result">Результат/ответ.</param>
        /// <returns>Данные.</returns>
        public static Response Succeed(ILotusResult result)
        {
            return new Response(result);
        }

        /// <summary>
        /// Формирование данных в случае успешности выполнения метода/операции.
        /// </summary>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Данные.</returns>
        public static Response Succeed(int? code = null, object? value = null)
        {
            return new Response(true, code, value);
        }

        /// <summary>
        /// Формирование данных в случае успешности выполнения метода/операции.
        /// </summary>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Данные.</returns>
        public static Response Succeed(string message, int? code = null, object? value = null)
        {
            return new Response(true, message, code, value);
        }
        #endregion

        #region Fields
        private ILotusResult? _result;
        private protected bool _isReadOnly;
        #endregion

        #region Properties
        /// <summary>
        /// Результат получения данных.
        /// </summary>
        /// <exception cref="InvalidOperationException">Выбрасывается при попытке изменить статический read-only экземпляр.</exception>
        public ILotusResult? Result
        {
            get => _result;
            set
            {
                if (_isReadOnly)
                {
                    throw new InvalidOperationException(
                        "Cannot modify a static read-only <Response> instance. Code: Response.Result.ReadOnly.");
                }
                _result = value;
            }
        }

        /// <summary>
        /// Признак успешного выполнения операции.
        /// </summary>
        [JsonIgnore]
        public bool Succeeded => _result?.Succeeded ?? false;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса предустановленными значениями.
        /// </summary>
        public Response()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="result">Данные результата.</param>
        public Response(ILotusResult result)
        {
            _result = result;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="status">Статус выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        public Response(bool status, int? code = null, object? value = null)
        {
            _result = new Result(status, code, value);
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="status">Статус выполнения операции.</param>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        public Response(bool status, string message, int? code = null, object? value = null)
            : this(new Result(status, message, code, value))
        {
        }
        #endregion
    }

    /// <summary>
    /// Класс для получения типизированных данных.
    /// </summary>
    /// <typeparam name="TPayload">Тип данных.</typeparam>
    public class Response<TPayload> : Response, ILotusResponse<TPayload>
    {
        #region Static fields
        /// <summary>
        /// Результат успешного выполнения.
        /// </summary>
        public new static readonly Response<TPayload> Ok = new(Lotus.Core.Result.Ok) { _isReadOnly = true };
        #endregion

        #region Static methods
        /// <summary>
        /// Формирование данных в случае неуспешности выполнения метода/операции.
        /// </summary>
        /// <param name="result">Результат/ответ.</param>
        /// <returns>Данные.</returns>
        public new static Response<TPayload> Failed(ILotusResult result)
        {
            return new Response<TPayload>(result);
        }

        /// <summary>
        /// Формирование данных в случае неуспешности выполнения метода/операции.
        /// </summary>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Данные.</returns>
        public new static Response<TPayload> Failed(int? code = null, object? value = null)
        {
            return new Response<TPayload>(false, code, value);
        }

        /// <summary>
        /// Формирование данных в случае неуспешности выполнения метода/операции.
        /// </summary>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Данные.</returns>
        public new static Response<TPayload> Failed(string message, int? code = null, object? value = null)
        {
            return new Response<TPayload>(false, message, code, value);
        }

        /// <summary>
        /// Формирование данных в случае успешности выполнения метода/операции.
        /// </summary>
        /// <param name="payload">Полезные данные.</param>
        /// <returns>Данные.</returns>
        public static Response<TPayload> Succeed(TPayload payload)
        {
            return new Response<TPayload>(payload, Lotus.Core.Result.Ok);
        }

        /// <summary>
        /// Формирование данных в случае успешности выполнения метода/операции.
        /// </summary>
        /// <param name="result">Результат/ответ.</param>
        /// <returns>Данные.</returns>
        public new static Response<TPayload> Succeed(ILotusResult result)
        {
            return new Response<TPayload>(result);
        }

        /// <summary>
        /// Формирование данных в случае успешности выполнения метода/операции.
        /// </summary>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Данные.</returns>
        public new static Response<TPayload> Succeed(int? code = null, object? value = null)
        {
            return new Response<TPayload>(true, code, value);
        }

        /// <summary>
        /// Формирование данных в случае успешности выполнения метода/операции.
        /// </summary>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Данные.</returns>
        public new static Response<TPayload> Succeed(string message, int? code = null, object? value = null)
        {
            return new Response<TPayload>(true, message, code, value);
        }
        #endregion

        #region Fields
        private TPayload _payload = default!;
        #endregion

        #region Properties
        /// <summary>
        /// Данные.
        /// </summary>
        /// <exception cref="InvalidOperationException">Выбрасывается при попытке изменить статический read-only экземпляр.</exception>
        public TPayload Payload
        {
            get => _payload;
            set
            {
                if (_isReadOnly)
                {
                    throw new InvalidOperationException(
                        "Cannot modify a static read-only <Response> instance. Code: ResponseT.Payload.ReadOnly.");
                }
                _payload = value;
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса предустановленными значениями.
        /// </summary>
        public Response()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="payload">Данные.</param>
        public Response(TPayload payload)
        {
            _payload = payload;
            Result = Lotus.Core.Result.Ok;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="result">Ответ/результат операции.</param>
        public Response(ILotusResult result)
            : base(result)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="payload">Данные.</param>
        /// <param name="result">Ответ/результат операции.</param>
        public Response(TPayload payload, ILotusResult result)
            : base(result)
        {
            _payload = payload;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="status">Статус выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        public Response(bool status, int? code = null, object? value = null)
            : base(status, code, value)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="status">Статус выполнения операции.</param>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        public Response(bool status, string message, int? code = null, object? value = null)
            : base(status, message, code, value)
        {
        }
        #endregion
    }
    /**@}*/
}
