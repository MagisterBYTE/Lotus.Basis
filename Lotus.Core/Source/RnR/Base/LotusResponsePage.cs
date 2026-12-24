using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Lotus.Core
{
    /** \addtogroup CoreRequestAndResponse
    *@{*/
    /// <summary>
    /// Интерфейс для постраничного получения данных.
    /// </summary>
    /// <typeparam name="TData">Тип данных.</typeparam>
    public interface ILotusResponsePage<TData> : ILotusResponse
    {
        /// <summary>
        /// Данные.
        /// </summary>
        IReadOnlyCollection<TData> Payload { get; set; }

        /// <summary>
        /// Информация о странице.
        /// </summary>
        ILotusPageInfoResponse PageInfo { get; set; }
    }

    /// <summary>
    /// Класс для постраничного получения данных.
    /// </summary>
    /// <typeparam name="TData">Тип данных.</typeparam>
    public class ResponsePage<TData> : ILotusResponsePage<TData>
    {
        #region Static fields
        /// <summary>
        /// Пустой успешный постраничный ответ.
        /// </summary>
        public static readonly ResponsePage<TData> Empty = new(Array.Empty<TData>(), new PageInfoResponse(), Lotus.Core.Result.Ok)
        {
            _isReadOnly = true
        };
        #endregion

        #region Static methods
        /// <summary>
        /// Формирование постраничных данных в случае неуспешности выполнения метода/операции.
        /// </summary>
        /// <param name="result">Результат/ответ.</param>
        /// <returns>Постраничный ответ.</returns>
        public static ResponsePage<TData> Failed(ILotusResult result)
        {
            return new ResponsePage<TData>(result);
        }

        /// <summary>
        /// Формирование постраничных данных в случае неуспешности выполнения метода/операции.
        /// </summary>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Постраничный ответ.</returns>
        public static ResponsePage<TData> Failed(int? code = null, object? value = null)
        {
            return new ResponsePage<TData>(false, code, value);
        }

        /// <summary>
        /// Формирование постраничных данных в случае неуспешности выполнения метода/операции.
        /// </summary>
        /// <param name="message">Сообщение о результате выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        /// <returns>Постраничный ответ.</returns>
        public static ResponsePage<TData> Failed(string message, int? code = null, object? value = null)
        {
            return new ResponsePage<TData>(false, message, code, value);
        }

        /// <summary>
        /// Формирование постраничных данных в случае успешности выполнения метода/операции.
        /// </summary>
        /// <param name="payload">Коллекция элементов текущей страницы.</param>
        /// <param name="pageInfo">Информация о странице.</param>
        /// <returns>Постраничный ответ.</returns>
        public static ResponsePage<TData> Succeed(IReadOnlyCollection<TData> payload, ILotusPageInfoResponse pageInfo)
        {
            return new ResponsePage<TData>(payload, pageInfo, Lotus.Core.Result.Ok);
        }

        /// <summary>
        /// Формирование постраничных данных в случае успешности выполнения метода/операции.
        /// </summary>
        /// <param name="payload">Коллекция элементов текущей страницы.</param>
        /// <param name="pageNumber">Номер страницы (начиная с 0).</param>
        /// <param name="pageSize">Размер страницы.</param>
        /// <param name="totalCount">Общее количество элементов.</param>
        /// <returns>Постраничный ответ.</returns>
        public static ResponsePage<TData> Succeed(IReadOnlyCollection<TData> payload, int pageNumber, int pageSize, int totalCount)
        {
            var items = payload ?? Array.Empty<TData>();
            var pageInfo = new PageInfoResponse
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                CurrentPageSize = items.Count,
                TotalCount = totalCount
            };

            return new ResponsePage<TData>(items, pageInfo, Lotus.Core.Result.Ok);
        }
        #endregion

        #region Fields
        private ILotusResult? _result;
        private IReadOnlyCollection<TData> _payload = Array.Empty<TData>();
        private ILotusPageInfoResponse _pageInfo = new PageInfoResponse();
        private bool _isReadOnly;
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
                        "Cannot modify a static read-only <ResponsePage> instance. Code: ResponsePage.Result.ReadOnly.");
                }
                _result = value;
            }
        }

        /// <summary>
        /// Данные.
        /// </summary>
        /// <exception cref="InvalidOperationException">Выбрасывается при попытке изменить статический read-only экземпляр.</exception>
        public IReadOnlyCollection<TData> Payload
        {
            get => _payload;
            set
            {
                if (_isReadOnly)
                {
                    throw new InvalidOperationException(
                        "Cannot modify a static read-only <ResponsePage> instance. Code: ResponsePage.Payload.ReadOnly.");
                }
                _payload = value ?? Array.Empty<TData>();
            }
        }

        /// <summary>
        /// Информация о странице.
        /// </summary>
        /// <exception cref="InvalidOperationException">Выбрасывается при попытке изменить статический read-only экземпляр.</exception>
        public ILotusPageInfoResponse PageInfo
        {
            get => _pageInfo;
            set
            {
                if (_isReadOnly)
                {
                    throw new InvalidOperationException(
                        "Cannot modify a static read-only <ResponsePage> instance. Code: ResponsePage.PageInfo.ReadOnly.");
                }
                _pageInfo = value ?? new PageInfoResponse();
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
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public ResponsePage()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="result">Результат операции.</param>
        public ResponsePage(ILotusResult result)
        {
            _result = result;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="payload">Коллекция элементов текущей страницы.</param>
        /// <param name="pageInfo">Информация о странице.</param>
        public ResponsePage(IReadOnlyCollection<TData> payload, ILotusPageInfoResponse pageInfo)
            : this(payload, pageInfo, Lotus.Core.Result.Ok)
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="payload">Коллекция элементов текущей страницы.</param>
        /// <param name="pageInfo">Информация о странице.</param>
        /// <param name="result">Результат операции.</param>
        public ResponsePage(IReadOnlyCollection<TData> payload, ILotusPageInfoResponse pageInfo, ILotusResult result)
        {
            _payload = payload ?? Array.Empty<TData>();
            _pageInfo = pageInfo ?? new PageInfoResponse();
            _result = result;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="status">Статус выполнения операции.</param>
        /// <param name="code">Код.</param>
        /// <param name="value">Значение результата выполнения операции.</param>
        public ResponsePage(bool status, int? code = null, object? value = null)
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
        public ResponsePage(bool status, string message, int? code = null, object? value = null)
        {
            _result = new Result(status, message, code, value);
        }
        #endregion
    }
    /**@}*/
}
