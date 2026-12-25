using System;
using System.Net;
using System.Threading.Tasks;

namespace Lotus.Core
{
    /** \addtogroup CoreResultsSystem
	*@{*/
    /// <summary>
    /// Класс, определяющий некий результат/ответ операции.
    /// </summary>
    public class Result : ILotusResult, ICloneable
    {
        #region Const
        /// <summary>
        /// Результат успешного выполнения операции.
        /// </summary>
        public static readonly Result Ok = new Result(true, true);

        /// <summary>
        /// Результат неуспешного выполнения операции.
        /// </summary>
        public static readonly Result Error = new Result(false, true);

        /// <summary>
        /// Результат неуспешного выполнения операции - BadRequest.
        /// </summary>
        public static readonly Result BadRequest = new Result(HttpStatusCode.BadRequest, false, "BadRequest", true);

        /// <summary>
        /// Результат неуспешного выполнения операции - Ресурс не найден.
        /// </summary>
        public static readonly Result NotFound = new Result(HttpStatusCode.NotFound, false, "NotFound", true);

        /// <summary>
        /// Результат неуспешного выполнения операции - Конфликт на сервере.
        /// </summary>
        public static readonly Result Conflict = new Result(HttpStatusCode.Conflict, false, "Conflict", true);

        /// <summary>
        /// Результат неуспешного выполнения операции - Нет авторизации.
        /// </summary>
        public static readonly Result Unauthorized = new Result(HttpStatusCode.Unauthorized, false, "Unauthorized", true);

        /// <summary>
        /// Результат неуспешного выполнения операции - Доступ к ресурсу запрещен.
        /// </summary>
        public static readonly Result Forbidden = new Result(HttpStatusCode.Forbidden, false, "Forbidden", true);
        #endregion

        #region Failed result methods
        /// <summary>
        /// Формирование результата/ответа о неуспешности выполнения операции.
        /// </summary>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static Result Failed(int? code = null, object? value = null)
        {
            return new Result(false, "Error", code, value);
        }

        /// <summary>
        /// Формирование результата/ответа о неуспешности выполнения операции.
        /// </summary>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static Result Failed(string message, int? code = null, object? value = null)
        {
            return new Result(false, message, code, value);
        }

        /// <summary>
        /// Формирование результата о неуспешности выполнения операции с кодом HttpStatusCode.
        /// </summary>
        /// <param name="httpCode">Код статуса Http.</param>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static Result Failed(HttpStatusCode? httpCode, string message, int? code = null, object? value = null)
        {
            return new Result(httpCode, false, message, code, value);
        }
        #endregion

        #region Failed result async methods
        /// <summary>
        /// Формирование результата/ответа о неуспешности выполнения операции.
        /// </summary>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static ValueTask<Result> FailedAsync(int? code = null, object? value = null)
        {
#if UNITY_2017_1_OR_NEWER
            return new ValueTask<Result>(new Result(false, "Error", code, value));
#else
            return XValueTask.FromResult(new Result(false, "Error", code, value));
#endif
        }

        /// <summary>
        /// Формирование результата/ответа о неуспешности выполнения операции.
        /// </summary>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static ValueTask<Result> FailedAsync(string message, int? code = null, object? value = null)
        {
#if UNITY_2017_1_OR_NEWER
            return new ValueTask<Result>(new Result(false, message, code, value));
#else
            return XValueTask.FromResult(new Result(false, message, code, value));
#endif
        }

        /// <summary>
        /// Формирование результата о неуспешности выполнения операции с кодом HttpStatusCode.
        /// </summary>
        /// <param name="httpCode">Код статуса Http.</param>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static ValueTask<Result> FailedAsync(HttpStatusCode? httpCode, string message, int? code = null, object? value = null)
        {
#if UNITY_2017_1_OR_NEWER
            return new ValueTask<Result>(new Result(httpCode, false, message, code, value));
#else
            return XValueTask.FromResult(new Result(httpCode, false, message, code, value));
#endif
        }
        #endregion

        #region Succeed result methods
        /// <summary>
        /// Формирование результата об успешности выполнения операции.
        /// </summary>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static Result Succeed(int? code = null, object? value = null)
        {
            return new Result(true, code, value);
        }

        /// <summary>
        /// Формирование результата об успешности выполнения операции.
        /// </summary>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static Result Succeed(string message, int? code = null, object? value = null)
        {
            return new Result(true, message, code, value);
        }

        /// <summary>
        /// Формирование результата об успешности выполнения операции с кодом HttpStatusCode.
        /// </summary>
        /// <param name="httpCode">Код статуса Http.</param>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static Result Succeed(HttpStatusCode? httpCode, string message, int? code = null, object? value = null)
        {
            return new Result(httpCode, true, message, code, value);
        }
        #endregion

        #region Succeed result async methods
        /// <summary>
        /// Формирование результата об успешности выполнения операции.
        /// </summary>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static ValueTask<Result> SucceedAsync(int? code = null, object? value = null)
        {
#if UNITY_2017_1_OR_NEWER
            return new ValueTask<Result>(new Result(true, code, value));
#else
            return XValueTask.FromResult(new Result(true, code, value));
#endif
        }

        /// <summary>
        /// Формирование результата об успешности выполнения операции.
        /// </summary>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static ValueTask<Result> SucceedAsync(string message, int? code = null, object? value = null)
        {
#if UNITY_2017_1_OR_NEWER
            return new ValueTask<Result>(new Result(true, message, code, value));
#else
            return XValueTask.FromResult(new Result(true, message, code, value));
#endif
        }

        /// <summary>
        /// Формирование результата об успешности выполнения операции с кодом HttpStatusCode.
        /// </summary>
        /// <param name="httpCode">Код статуса Http.</param>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static ValueTask<Result> SucceedAsync(HttpStatusCode? httpCode, string message, int? code = null, object? value = null)
        {
#if UNITY_2017_1_OR_NEWER
            return new ValueTask<Result>(new Result(httpCode, true, message, code, value));
#else
            return XValueTask.FromResult(new Result(httpCode, true, message, code, value));
#endif
        }
        #endregion

        #region Fields
        private readonly bool _isReadOnly;
        private bool _succeeded;
        private int? _code;
        private HttpStatusCode? _httpCode;
        private string _message = string.Empty;
        private object? _value;
        #endregion

        #region Properties
        /// <summary>
        /// Статус успешности выполнения операции.
        /// </summary>
        public bool Succeeded
        {
            get => _succeeded;
            set
            {
                ThrowIfReadOnly();
                _succeeded = value;
            }
        }

        /// <summary>
        /// Статус неуспешности выполнения операции.
        /// </summary>
        public bool Fail => !_succeeded;

        /// <summary>
        /// Код.
        /// </summary>
        public int? Code
        {
            get => _code;
            set
            {
                ThrowIfReadOnly();
                _code = value;
            }
        }

        /// <summary>
        /// Код статуса Http.
        /// </summary>
        public HttpStatusCode? HttpCode
        {
            get => _httpCode;
            set
            {
                ThrowIfReadOnly();
                _httpCode = value;
            }
        }

        /// <summary>
        /// Сообщение о результате выполнения операции.
        /// </summary>
        public string Message
        {
            get => _message;
            set
            {
                ThrowIfReadOnly();
                _message = value ?? string.Empty;
            }
        }

        /// <summary>
        /// Результат выполнения операции.
        /// </summary>
        public virtual object? Value
        {
            get => _value;
            set
            {
                ThrowIfReadOnly();
                _value = value;
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса предустановленными значениями.
        /// </summary>
        public Result()
        {
        }

        /// <summary>
        /// Внутренний конструктор для создания неизменяемых предустановленных экземпляров.
        /// </summary>
        /// <param name="status">Статус выполнения операции.</param>
        /// <param name="isReadOnly">Признак запрета изменения объекта.</param>
        private protected Result(bool status, bool isReadOnly)
        {
            _succeeded = status;
            _isReadOnly = isReadOnly;
        }

        /// <summary>
        /// Внутренний конструктор для создания неизменяемых предустановленных экземпляров с HTTP-статусом.
        /// </summary>
        /// <param name="httpCode">Код статуса Http.</param>
        /// <param name="status">Статус выполнения операции.</param>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="isReadOnly">Признак запрета изменения объекта.</param>
        private protected Result(HttpStatusCode? httpCode, bool status, string message, bool isReadOnly)
        {
            _httpCode = httpCode;
            _succeeded = status;
            _message = message ?? string.Empty;
            _isReadOnly = isReadOnly;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="status">Статус выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        public Result(bool status, int? code = null, object? value = null)
        {
            _succeeded = status;
            _code = code;
            _value = value;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="status">Статус выполнения операции.</param>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        public Result(bool status, string message, int? code = null, object? value = null)
        {
            _message = message ?? string.Empty;
            _succeeded = status;
            _code = code;
            _value = value;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="httpCode">Код статуса Http.</param>
        /// <param name="status">Статус выполнения операции.</param>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        public Result(HttpStatusCode? httpCode, bool status, string message, int? code = null, object? value = null)
        {
            _httpCode = httpCode;
            _message = message ?? string.Empty;
            _succeeded = status;
            _code = code;
            _value = value;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Полное копирование объекта.
        /// </summary>
        /// <returns>Копия объекта.</returns>
        public object Clone()
        {
            return new Result(_httpCode, _succeeded, _message, _code, _value);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление объекта.</returns>
        public override string ToString()
        {
            return $"OK: {Succeeded} | Message: {Message}";
        }
        #endregion

        #region Functional methods
        /// <summary>
        /// Выполняет указанное действие при успешном результате.
        /// </summary>
        /// <param name="action">Действие при успехе.</param>
        /// <returns>Текущий экземпляр результата.</returns>
        public Result OnSuccess(Action action)
        {
            if (_succeeded && action != null)
            {
                action();
            }

            return this;
        }

        /// <summary>
        /// Выполняет указанное действие при неуспешном результате.
        /// </summary>
        /// <param name="action">Действие при ошибке.</param>
        /// <returns>Текущий экземпляр результата.</returns>
        public Result OnFailure(Action<Result> action)
        {
            if (!_succeeded && action != null)
            {
                action(this);
            }

            return this;
        }

        /// <summary>
        /// Сопоставление результата с образцом и возврат значения в зависимости от статуса.
        /// </summary>
        /// <typeparam name="TOut">Тип возвращаемого значения.</typeparam>
        /// <param name="onSuccess">Функция при успешном результате.</param>
        /// <param name="onFailure">Функция при неуспешном результате.</param>
        /// <returns>Результат выполнения выбранной ветки.</returns>
        public TOut Match<TOut>(Func<TOut> onSuccess, Func<Result, TOut> onFailure)
        {
            if (onSuccess == null) throw new ArgumentNullException(nameof(onSuccess));
            if (onFailure == null) throw new ArgumentNullException(nameof(onFailure));

            return _succeeded ? onSuccess() : onFailure(this);
        }

        /// <summary>
        /// Преобразует текущий результат в типизированный результат <see cref="Result{TOut}"/>.
        /// </summary>
        /// <typeparam name="TOut">Тип значения нового результата.</typeparam>
        /// <param name="mapper">Функция создания значения при успешном результате.</param>
        /// <returns>Типизированный результат.</returns>
        public Result<TOut> Map<TOut>(Func<TOut> mapper)
        {
            if (mapper == null) throw new ArgumentNullException(nameof(mapper));

            return _succeeded
                ? new Result<TOut>(_httpCode, true, _message, _code, mapper())
                : new Result<TOut>(_httpCode, false, _message, _code);
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Выбрасывает исключение, если объект является неизменяемым предустановленным экземпляром.
        /// </summary>
        protected void ThrowIfReadOnly()
        {
            if (_isReadOnly)
            {
                throw new InvalidOperationException("Невозможно изменить предопределенный неизменяемый экземпляр Result.");
            }
        }
        #endregion
    }

    /// <summary>
    /// Класс, определяющий некий результат/ответ операции с типизированным значением результата выполнения операции.
    /// </summary>
    /// <typeparam name="TValue">Тип значения результата операции.</typeparam>
    public class Result<TValue> : Result, ILotusResult<TValue>
    {
        #region Const
        /// <summary>
        /// Результат успешного выполнения операции.
        /// </summary>
        public new static readonly Result<TValue> Ok = new Result<TValue>(true, true);

        /// <summary>
        /// Результат неуспешного выполнения операции.
        /// </summary>
        public new static readonly Result<TValue> Error = new Result<TValue>(false, true);

        /// <summary>
        /// Результат неуспешного выполнения операции - BadRequest.
        /// </summary>
        public new static readonly Result<TValue> BadRequest = new Result<TValue>(HttpStatusCode.BadRequest, false, "BadRequest", true);

        /// <summary>
        /// Результат неуспешного выполнения операции - Ресурс не найден.
        /// </summary>
        public new static readonly Result<TValue> NotFound = new Result<TValue>(HttpStatusCode.NotFound, false, "NotFound", true);

        /// <summary>
        /// Результат неуспешного выполнения операции - Конфликт на сервере.
        /// </summary>
        public new static readonly Result<TValue> Conflict = new Result<TValue>(HttpStatusCode.Conflict, false, "Conflict", true);

        /// <summary>
        /// Результат неуспешного выполнения операции - Нет авторизации.
        /// </summary>
        public new static readonly Result<TValue> Unauthorized = new Result<TValue>(HttpStatusCode.Unauthorized, false, "Unauthorized", true);

        /// <summary>
        /// Результат неуспешного выполнения операции - Доступ к ресурсу запрещен.
        /// </summary>
        public new static readonly Result<TValue> Forbidden = new Result<TValue>(HttpStatusCode.Forbidden, false, "Forbidden", true);
        #endregion

        #region Failed result methods
        /// <summary>
        /// Формирование результата/ответа о неуспешности выполнения операции.
        /// </summary>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static Result<TValue> Failed(int? code = null, TValue? value = default)
        {
            return new Result<TValue>(false, "Error", code, value);
        }

        /// <summary>
        /// Формирование результата/ответа о неуспешности выполнения операции.
        /// </summary>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static Result<TValue> Failed(string message, int? code = null, TValue? value = default)
        {
            return new Result<TValue>(false, message, code, value);
        }

        /// <summary>
        /// Формирование результата о неуспешности выполнения операции с кодом HttpStatusCode.
        /// </summary>
        /// <param name="httpCode">Код статуса Http.</param>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static Result<TValue> Failed(HttpStatusCode? httpCode, string message, int? code = null, TValue? value = default)
        {
            return new Result<TValue>(httpCode, false, message, code, value);
        }
        #endregion

        #region Failed result async methods
        /// <summary>
        /// Формирование результата/ответа о неуспешности выполнения операции.
        /// </summary>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static ValueTask<Result<TValue>> FailedAsync(int? code = null, TValue? value = default)
        {
#if UNITY_2017_1_OR_NEWER
            return new ValueTask<Result<TValue>>(new Result<TValue>(false, "Error", code, value));
#else
            return XValueTask.FromResult(new Result<TValue>(false, "Error", code, value));
#endif
        }

        /// <summary>
        /// Формирование результата/ответа о неуспешности выполнения операции.
        /// </summary>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static ValueTask<Result<TValue>> FailedAsync(string message, int? code = null, TValue? value = default)
        {
#if UNITY_2017_1_OR_NEWER
            return new ValueTask<Result<TValue>>(new Result<TValue>(false, message, code, value));
#else
            return XValueTask.FromResult(new Result<TValue>(false, message, code, value));
#endif
        }

        /// <summary>
        /// Формирование результата о неуспешности выполнения операции с кодом HttpStatusCode.
        /// </summary>
        /// <param name="httpCode">Код статуса Http.</param>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static ValueTask<Result<TValue>> FailedAsync(HttpStatusCode? httpCode, string message, int? code = null, TValue? value = default)
        {
#if UNITY_2017_1_OR_NEWER
            return new ValueTask<Result<TValue>>(new Result<TValue>(httpCode, false, message, code, value));
#else
            return XValueTask.FromResult(new Result<TValue>(httpCode, false, message, code, value));
#endif
        }
        #endregion

        #region Succeed result methods
        /// <summary>
        /// Формирование результата об успешности выполнения операции.
        /// </summary>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static Result<TValue> Succeed(TValue? value)
        {
            return new Result<TValue>(true, null, value);
        }

        /// <summary>
        /// Формирование результата об успешности выполнения операции.
        /// </summary>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static Result<TValue> Succeed(int? code = null, TValue? value = default)
        {
            return new Result<TValue>(true, code, value);
        }

        /// <summary>
        /// Формирование результата об успешности выполнения операции.
        /// </summary>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static Result<TValue> Succeed(string message, int? code = null, TValue? value = default)
        {
            return new Result<TValue>(true, message, code, value);
        }

        /// <summary>
        /// Формирование результата об успешности выполнения операции с кодом HttpStatusCode.
        /// </summary>
        /// <param name="httpCode">Код статуса Http.</param>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static Result<TValue> Succeed(HttpStatusCode? httpCode, string message, int? code = null, TValue? value = default)
        {
            return new Result<TValue>(httpCode, true, message, code, value);
        }
        #endregion

        #region Succeed result async methods
        /// <summary>
        /// Формирование результата об успешности выполнения операции.
        /// </summary>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static ValueTask<Result<TValue>> SucceedAsync(TValue? value)
        {
#if UNITY_2017_1_OR_NEWER
            return new ValueTask<Result<TValue>>(new Result<TValue>(true, null, value));
#else
            return XValueTask.FromResult(new Result<TValue>(true, null, value));
#endif
        }

        /// <summary>
        /// Формирование результата об успешности выполнения операции.
        /// </summary>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static ValueTask<Result<TValue>> SucceedAsync(int? code = null, TValue? value = default)
        {
#if UNITY_2017_1_OR_NEWER
            return new ValueTask<Result<TValue>>(new Result<TValue>(true, code, value));
#else
            return XValueTask.FromResult(new Result<TValue>(true, code, value));
#endif
        }

        /// <summary>
        /// Формирование результата об успешности выполнения операции.
        /// </summary>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static ValueTask<Result<TValue>> SucceedAsync(string message, int? code = null, TValue? value = default)
        {
#if UNITY_2017_1_OR_NEWER
            return new ValueTask<Result<TValue>>(new Result<TValue>(true, message, code, value));
#else
            return XValueTask.FromResult(new Result<TValue>(true, message, code, value));
#endif
        }

        /// <summary>
        /// Формирование результата об успешности выполнения операции с кодом HttpStatusCode.
        /// </summary>
        /// <param name="httpCode">Код статуса Http.</param>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Результат выполнения операции.</returns>
        public static ValueTask<Result<TValue>> SucceedAsync(HttpStatusCode? httpCode, string message, int? code = null, TValue? value = default)
        {
#if UNITY_2017_1_OR_NEWER
            return new ValueTask<Result<TValue>>(new Result<TValue>(httpCode, true, message, code, value));
#else
            return XValueTask.FromResult(new Result<TValue>(httpCode, true, message, code, value));
#endif
        }
        #endregion

        #region From result methods
        /// <summary>
        /// Преобразование нетипизированного результата <see cref="Result"/> в <see cref="Result{TValue}"/>.
        /// Позволяет удобно пробрасывать ошибки (например, <c>Result.NotFound</c> или <c>Result.Failed(...)</c>).
        /// </summary>
        /// <param name="result">Базовый результат операции.</param>
        /// <returns>Типизированный результат операции.</returns>
        public static Result<TValue> From(Result? result)
        {
            if (result == null)
            {
                return Error;
            }

            var typedValue = result.Value is TValue val ? val : default;
            return new Result<TValue>(result.HttpCode, result.Succeeded, result.Message, result.Code, typedValue);
        }
        #endregion

        #region Properties
        /// <summary>
        /// Типизированное значение результата выполнения операции.
        /// Синхронизировано с базовым свойством <see cref="Result.Value"/>.
        /// </summary>
        public new TValue? Value
        {
            get => base.Value is TValue typed ? typed : default;
            set => base.Value = value;
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса предустановленными значениями.
        /// </summary>
        public Result()
        {
        }

        /// <summary>
        /// Внутренний конструктор для создания неизменяемых предустановленных экземпляров.
        /// </summary>
        /// <param name="status">Статус выполнения операции.</param>
        /// <param name="isReadOnly">Признак запрета изменения объекта.</param>
        private Result(bool status, bool isReadOnly)
            : base(status, isReadOnly)
        {
        }

        /// <summary>
        /// Внутренний конструктор для создания неизменяемых предустановленных экземпляров с HTTP-статусом.
        /// </summary>
        /// <param name="httpCode">Код статуса Http.</param>
        /// <param name="status">Статус выполнения операции.</param>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="isReadOnly">Признак запрета изменения объекта.</param>
        private Result(HttpStatusCode? httpCode, bool status, string message, bool isReadOnly)
            : base(httpCode, status, message, isReadOnly)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="status">Статус выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        public Result(bool status, int? code = null, TValue? value = default)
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
        public Result(bool status, string message, int? code = null, TValue? value = default)
            : base(status, message, code, value)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="httpCode">Код статуса Http.</param>
        /// <param name="status">Статус выполнения операции.</param>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        public Result(HttpStatusCode? httpCode, bool status, string message, int? code = null, TValue? value = default)
            : base(httpCode, status, message, code, value)
        {
        }
        #endregion

        #region Operators
        /// <summary>
        /// Неявное преобразование значения в успешный результат <see cref="Result{TValue}"/>.
        /// </summary>
        /// <param name="value">Значение результата операции.</param>
        public static implicit operator Result<TValue>(TValue? value)
        {
            return new Result<TValue>(true, null, value);
        }
        #endregion

        #region System methods
        /// <summary>
        /// Полное копирование объекта.
        /// </summary>
        /// <returns>Копия объекта.</returns>
        public new object Clone()
        {
            return new Result<TValue>(HttpCode, Succeeded, Message, Code, Value);
        }
        #endregion

        #region Functional methods  
        /// <summary>
        /// Выполняет указанное действие при успешном результате, передавая значение.
        /// </summary>
        /// <param name="action">Действие при успехе.</param>
        /// <returns>Текущий экземпляр результата.</returns>
        public Result<TValue> OnSuccess(Action<TValue?> action)
        {
            if (Succeeded && action != null)
            {
                action(Value);
            }

            return this;
        }

        /// <summary>
        /// Выполняет указанное действие при неуспешном результате.
        /// </summary>
        /// <param name="action">Действие при ошибке.</param>
        /// <returns>Текущий экземпляр результата.</returns>
        public Result<TValue> OnFailure(Action<Result<TValue>> action)
        {
            if (!Succeeded && action != null)
            {
                action(this);
            }

            return this;
        }

        /// <summary>
        /// Сопоставление результата с образцом и возврат значения в зависимости от статуса.
        /// </summary>
        /// <typeparam name="TOut">Тип возвращаемого значения.</typeparam>
        /// <param name="onSuccess">Функция при успешном результате.</param>
        /// <param name="onFailure">Функция при неуспешном результате.</param>
        /// <returns>Результат выполнения выбранной ветки.</returns>
        public TOut Match<TOut>(Func<TValue?, TOut> onSuccess, Func<Result<TValue>, TOut> onFailure)
        {
            if (onSuccess == null) throw new ArgumentNullException(nameof(onSuccess));
            if (onFailure == null) throw new ArgumentNullException(nameof(onFailure));

            return Succeeded ? onSuccess(Value) : onFailure(this);
        }

        /// <summary>
        /// Преобразует значение успешного результата в другой тип <typeparamref name="TOut"/>,
        /// сохраняя информацию об ошибке при неуспешном выполнении.
        /// </summary>
        /// <typeparam name="TOut">Тип нового значения.</typeparam>
        /// <param name="mapper">Функция преобразования значения.</param>
        /// <returns>Новый типизированный результат.</returns>
        public Result<TOut> Map<TOut>(Func<TValue?, TOut> mapper)
        {
            if (mapper == null) throw new ArgumentNullException(nameof(mapper));

            return Succeeded
                ? new Result<TOut>(HttpCode, true, Message, Code, mapper(Value))
                : new Result<TOut>(HttpCode, false, Message, Code);
        }

        /// <summary>
        /// Связывает текущий результат со следующей операцией, возвращающей <see cref="Result{TOut}"/> (FlatMap / Bind).
        /// </summary>
        /// <typeparam name="TOut">Тип значения следующего результата.</typeparam>
        /// <param name="binder">Функция следующей операции.</param>
        /// <returns>Результат выполнения следующей операции или исходная ошибка.</returns>
        public Result<TOut> Bind<TOut>(Func<TValue?, Result<TOut>> binder)
        {
            if (binder == null) throw new ArgumentNullException(nameof(binder));

            return Succeeded
                ? binder(Value)
                : new Result<TOut>(HttpCode, false, Message, Code);
        }
        #endregion
    }
    /**@}*/
}