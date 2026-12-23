using System;

namespace Lotus.Core
{
    /** \addtogroup CoreDateTime
    *@{*/
    /// <summary>
    /// Коллекция, содержащая упорядоченные по дате объекты <see cref="ILotusDateTimeable"/> с определённым временным интервалом.
    /// </summary>
    /// <remarks>
    /// Сама коллекция образует определённый временной период, элементы которого расположены в соответствии с
    /// временным интервалом.
    /// </remarks>
    /// <typeparam name="TItemTimeable">Тип элемента списка.</typeparam>
    public class ListTimeInterval<TItemTimeable> : ListArray<TItemTimeable>
        where TItemTimeable : ILotusDateTimeable, new()
    {
        #region Fields
        // Основные параметры
        protected internal TTimeInterval _timeInterval;
        #endregion

        #region Properties
        //
        // ОСНОВНЫЕ ПАРАМЕТРЫ
        //
        /// <summary>
        /// Временной интервал.
        /// </summary>
        /// <remarks>
        /// Временной интервал обозначает, что свойство <see cref="ILotusDateTimeable.Date"/> элементов списка
        /// отличается на кратную величину интервала.
        /// </remarks>
        public TTimeInterval TimeInterval
        {
            get { return _timeInterval; }
            set { _timeInterval = value; }
        }

        /// <summary>
        /// Общее количество минут временного периода.
        /// </summary>
        public int CountMinutes
        {
            get
            {
                var span = DateLast - DateFirst;
                return span.HasValue ? (int)span.Value.TotalMinutes : 0;
            }
        }

        /// <summary>
        /// Общее количество часов временного периода.
        /// </summary>
        public int CountHours
        {
            get
            {
                var span = DateLast - DateFirst;
                return span.HasValue ? (int)span.Value.TotalHours : 0;
            }
        }

        /// <summary>
        /// Общее количество дней временного периода.
        /// </summary>
        public int CountDay
        {
            get
            {
                var span = DateLast - DateFirst;
                return span.HasValue ? (int)span.Value.TotalDays : 0;
            }
        }

        /// <summary>
        /// Общее количество недель временного периода.
        /// </summary>
        public int CountWeek
        {
            get
            {
                var span = DateLast - DateFirst;
                var countDays = span.HasValue ? span.Value.TotalDays : 0;
                return (int)Math.Ceiling(countDays / 7.0);
            }
        }

        //
        // ПРОИЗВОДНЫЕ ДАННЫЕ
        //
        /// <summary>
        /// Первый объект даты-времени.
        /// </summary>
        public DateTime? DateFirst
        {
            get { return _count > 0 ? ItemFirst?.Date : null; }
        }

        /// <summary>
        /// Предпоследний объект даты-времени.
        /// </summary>
        public DateTime? DatePenultimate
        {
            get { return _count > 1 ? ItemPenultimate?.Date : null; }
        }

        /// <summary>
        /// Последний объект даты-времени.
        /// </summary>
        public DateTime? DateLast
        {
            get { return _count > 0 ? ItemLast?.Date : null; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public ListTimeInterval()
            : base(120)
        {
            _timeInterval = TTimeInterval.Daily;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="capacity">Начальная максимальная емкость списка.</param>
        public ListTimeInterval(int capacity)
            : base(capacity)
        {
            _timeInterval = TTimeInterval.Daily;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="timeInterval">Временной интервал.</param>
        /// <param name="capacity">Начальная максимальная емкость списка.</param>
        public ListTimeInterval(TTimeInterval timeInterval, int capacity = 120)
            : base(capacity)
        {
            _timeInterval = timeInterval;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="timeInterval">Временной интервал.</param>
        /// <param name="startDate">Дата начала периода.</param>
        /// <param name="endDate">Дата окончания периода.</param>
        /// <param name="capacity">Начальная максимальная емкость списка.</param>
        public ListTimeInterval(TTimeInterval timeInterval, DateTime startDate, DateTime endDate, int capacity = 120)
            : base(capacity)
        {
            _timeInterval = timeInterval;
            AssignTimePeriod(startDate, endDate);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Присвоение и генерация элементов указанного временного периода.
        /// </summary>
        /// <param name="startDate">Дата начала периода.</param>
        /// <param name="endDate">Дата окончания периода.</param>
        public void AssignTimePeriod(DateTime startDate, DateTime endDate)
        {
            Clear();

            if (startDate > endDate)
            {
                return;
            }

            Add(new TItemTimeable { Date = startDate });

            var current = startDate;

            switch (_timeInterval)
            {
                case TTimeInterval.Minutely:
                    while (true)
                    {
                        current = current.AddMinutes(1);
                        if (current > endDate) break;
                        Add(new TItemTimeable { Date = current });
                    }
                    break;

                case TTimeInterval.Hourly:
                    while (true)
                    {
                        current = current.AddHours(1);
                        if (current > endDate) break;
                        Add(new TItemTimeable { Date = current });
                    }
                    break;

                case TTimeInterval.Daily:
                    while (true)
                    {
                        current = current.AddDays(1);
                        if (current > endDate) break;
                        Add(new TItemTimeable { Date = current });
                    }
                    break;

                case TTimeInterval.Weekly:
                    // Выравниваем к следующему понедельнику, сохраняя время суток
                    var daysUntilMonday = ((int)DayOfWeek.Monday - (int)current.DayOfWeek + 7) % 7;
                    if (daysUntilMonday == 0) daysUntilMonday = 7;
                    current = current.AddDays(daysUntilMonday);

                    while (current <= endDate)
                    {
                        Add(new TItemTimeable { Date = current });
                        current = current.AddDays(7);
                    }
                    break;

                case TTimeInterval.Monthly:
                    // Первое число следующего месяца
                    current = new DateTime(current.Year, current.Month, 1,
                        current.Hour, current.Minute, current.Second, current.Millisecond, current.Kind).AddMonths(1);

                    while (current <= endDate)
                    {
                        Add(new TItemTimeable { Date = current });
                        current = current.AddMonths(1);
                    }
                    break;

                case TTimeInterval.Yearly:
                    // Первый день следующего года
                    current = new DateTime(current.Year + 1, 1, 1,
                        current.Hour, current.Minute, current.Second, current.Millisecond, current.Kind);

                    while (current <= endDate)
                    {
                        Add(new TItemTimeable { Date = current });
                        current = current.AddYears(1);
                    }
                    break;
            }
        }

        /// <summary>
        /// Получение индекса элемента по указанным параметрам даты (UTC).
        /// </summary>
        /// <param name="year">Год.</param>
        /// <param name="month">Месяц.</param>
        /// <param name="day">День.</param>
        /// <returns>Индекс элемента или -1, если список пуст.</returns>
        public int GetIndexFromDate(int year, int month, int day)
        {
            return GetIndexFromDate(new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc));
        }

        /// <summary>
        /// Получение индекса элемента по дате с использованием бинарного поиска O(log N).
        /// Возвращает индекс точного совпадения или ближайшего предшествующего элемента.
        /// </summary>
        /// <param name="date">Дата.</param>
        /// <returns>Индекс элемента или -1, если список пуст.</returns>
        public int GetIndexFromDate(DateTime date)
        {
            if (_count == 0)
            {
                return -1;
            }

            if (date <= _arrayOfItems[0]!.Date)
            {
                return 0;
            }

            if (date >= _arrayOfItems[_count - 1]!.Date)
            {
                return _count - 1;
            }

            var low = 0;
            var high = _count - 1;

            while (low <= high)
            {
                var mid = low + ((high - low) >> 1);
                var midDate = _arrayOfItems[mid]!.Date;

                if (midDate == date)
                {
                    return mid;
                }

                if (midDate < date)
                {
                    low = mid + 1;
                }
                else
                {
                    high = mid - 1;
                }
            }

            // high указывает на последний элемент, у которого Date < date
            return high;
        }

        /// <summary>
        /// Получение интерполированного значения даты по указанному вещественному индексу.
        /// </summary>
        /// <param name="index">Вещественный индекс.</param>
        /// <returns>Интерполированная дата или null, если список пуст.</returns>
        public DateTime? GetInterpolatedDate(float index)
        {
            if (_count == 0)
            {
                return null;
            }

            if (index <= 0f)
            {
                return _arrayOfItems[0]!.Date;
            }

            var lastIdx = _count - 1;
            if (index >= lastIdx)
            {
                return _arrayOfItems[lastIdx]!.Date;
            }

            var startIndex = (int)Math.Floor(index);
            var endIndex = startIndex + 1;
            var delta = index - startIndex;

            return _arrayOfItems[startIndex]!.Date.GetInterpolatedDate(_arrayOfItems[endIndex]!.Date, delta);
        }

        /// <summary>
        /// Подсчет количества выходных дней (суббота и воскресенье).
        /// </summary>
        /// <returns>Количество выходных дней.</returns>
        public int CountWeekends()
        {
            var count = 0;

            for (var i = 0; i < _count; i++)
            {
                var dayOfWeek = _arrayOfItems[i]!.Date.DayOfWeek;
                if (dayOfWeek == DayOfWeek.Sunday || dayOfWeek == DayOfWeek.Saturday)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>
        /// Удаление выходных дней (суббота и воскресенье).
        /// </summary>
        /// <returns>Количество удаленных элементов.</returns>
        public int RemoveWeekends()
        {
            return RemoveAll((TItemTimeable? item) =>
            {
                if (item == null) return false;
                var dayOfWeek = item.Date.DayOfWeek;
                return dayOfWeek == DayOfWeek.Sunday || dayOfWeek == DayOfWeek.Saturday;
            });
        }

        /// <summary>
        /// Обрезать список с начала до указанной даты.
        /// </summary>
        /// <param name="date">Дата.</param>
        /// <param name="included">Включать указанную дату в удаление.</param>
        /// <returns>Количество удаленных элементов.</returns>
        public int TrimStart(DateTime date, bool included = true)
        {
            if (_count == 0) return 0;

            var dummy = new TItemTimeable { Date = date };
            return TrimClosestStart(dummy, included);
        }

        /// <summary>
        /// Обрезать список с конца до указанной даты.
        /// </summary>
        /// <param name="date">Дата.</param>
        /// <param name="included">Включать указанную дату в удаление.</param>
        /// <returns>Количество удаленных элементов.</returns>
        public int TrimEnd(DateTime date, bool included = true)
        {
            if (_count == 0) return 0;

            var dummy = new TItemTimeable { Date = date };
            return TrimClosestEnd(dummy, included);
        }

        /// <summary>
        /// Получение списка с указанным периодом по индексам (ссылки на исходные элементы).
        /// </summary>
        /// <typeparam name="TResult">Тип результирующего списка.</typeparam>
        /// <param name="startIndex">Начальный индекс периода.</param>
        /// <param name="endIndex">Конечный индекс периода.</param>
        /// <returns>Новый список за указанный период.</returns>
        public virtual TResult GetListPeriod<TResult>(int startIndex, int endIndex)
            where TResult : ListTimeInterval<TItemTimeable>, new()
        {
            var list = new TResult
            {
                TimeInterval = _timeInterval
            };

            if (_count == 0 || startIndex > endIndex)
            {
                return list;
            }

            var clampedStart = Math.Max(0, startIndex);
            var clampedEnd = Math.Min(_count - 1, endIndex);

            for (var i = clampedStart; i <= clampedEnd; i++)
            {
                list.Add(_arrayOfItems[i]);
            }

            list.SetIndexElement();
            return list;
        }

        /// <summary>
        /// Получение списка с указанным периодом по датам (ссылки на исходные элементы).
        /// </summary>
        /// <typeparam name="TResult">Тип результирующего списка.</typeparam>
        /// <param name="startDate">Дата начала периода.</param>
        /// <param name="endDate">Дата окончания периода.</param>
        /// <returns>Новый список за указанный период.</returns>
        public virtual TResult GetListPeriod<TResult>(DateTime startDate, DateTime endDate)
            where TResult : ListTimeInterval<TItemTimeable>, new()
        {
            var startIndex = GetIndexFromDate(startDate);
            var endIndex = GetIndexFromDate(endDate);

            return GetListPeriod<TResult>(startIndex, endIndex);
        }

        /// <summary>
        /// Дублирование списка с указанным периодом по индексам (глубокое клонирование элементов).
        /// </summary>
        /// <typeparam name="TResult">Тип результирующего списка.</typeparam>
        /// <param name="startIndex">Начальный индекс периода.</param>
        /// <param name="endIndex">Конечный индекс периода.</param>
        /// <returns>Новый список с клонированными элементами.</returns>
        public virtual TResult DuplicateListPeriod<TResult>(int startIndex, int endIndex)
            where TResult : ListTimeInterval<TItemTimeable>, new()
        {
            var list = new TResult
            {
                TimeInterval = _timeInterval
            };

            if (_count == 0 || startIndex > endIndex)
            {
                return list;
            }

            var clampedStart = Math.Max(0, startIndex);
            var clampedEnd = Math.Min(_count - 1, endIndex);

            for (var i = clampedStart; i <= clampedEnd; i++)
            {
                list.Add((TItemTimeable)_arrayOfItems[i]!.Clone());
            }

            list.SetIndexElement();
            return list;
        }

        /// <summary>
        /// Дублирование списка с указанным периодом по датам (глубокое клонирование элементов).
        /// </summary>
        /// <typeparam name="TResult">Тип результирующего списка.</typeparam>
        /// <param name="startDate">Дата начала периода.</param>
        /// <param name="endDate">Дата окончания периода.</param>
        /// <returns>Новый список с клонированными элементами.</returns>
        public virtual TResult DuplicateListPeriod<TResult>(DateTime startDate, DateTime endDate)
            where TResult : ListTimeInterval<TItemTimeable>, new()
        {
            var startIndex = GetIndexFromDate(startDate);
            var endIndex = GetIndexFromDate(endDate);

            return DuplicateListPeriod<TResult>(startIndex, endIndex);
        }

        /// <summary>
        /// Получение списка, агрегированного к указанному временному интервалу.
        /// </summary>
        /// <typeparam name="TResult">Тип результирующего списка.</typeparam>
        /// <param name="timeInterval">Целевой временной интервал.</param>
        /// <returns>Агрегированный список или null, если целевой интервал мельче исходного.</returns>
        public virtual TResult? GetConvertedListInterval<TResult>(TTimeInterval timeInterval)
            where TResult : ListTimeInterval<TItemTimeable>, new()
        {
            return GetConvertedListPeriodAndInterval<TResult>(timeInterval, 0, LastIndex);
        }

        /// <summary>
        /// Получение списка, агрегированного к указанному временному интервалу за выбранный период индексов.
        /// Поддерживает любое укрупнение таймфрейма (например, Minutely -> Hourly -> Daily -> Weekly -> Monthly -> Yearly).
        /// </summary>
        /// <typeparam name="TResult">Тип результирующего списка.</typeparam>
        /// <param name="timeInterval">Целевой временной интервал.</param>
        /// <param name="startIndex">Начальный индекс периода.</param>
        /// <param name="endIndex">Конечный индекс периода.</param>
        /// <returns>Агрегированный список или null, если целевой интервал мельче исходного.</returns>
        public virtual TResult? GetConvertedListPeriodAndInterval<TResult>(TTimeInterval timeInterval, int startIndex, int endIndex)
            where TResult : ListTimeInterval<TItemTimeable>, new()
        {
            // Нельзя детализировать данные в более мелкий интервал из более крупного
            if (timeInterval < _timeInterval)
            {
                return null;
            }

            if (timeInterval == _timeInterval)
            {
                return GetListPeriod<TResult>(startIndex, endIndex);
            }

            var list = new TResult
            {
                TimeInterval = timeInterval
            };

            if (_count == 0 || startIndex > endIndex)
            {
                return list;
            }

            var clampedStart = Math.Max(0, startIndex);
            var clampedEnd = Math.Min(_count - 1, endIndex);

            DateTime? currentBucketStart = null;

            for (var i = clampedStart; i <= clampedEnd; i++)
            {
                var item = _arrayOfItems[i]!;
                var bucketStart = GetBucketStart(item.Date, timeInterval);

                if (!currentBucketStart.HasValue || bucketStart != currentBucketStart.Value)
                {
                    currentBucketStart = bucketStart;
                    list.Add(item);
                }
            }

            list.SetIndexElement();
            return list;
        }

        /// <summary>
        /// Получение списка, агрегированного к указанному временному интервалу за выбранный период дат.
        /// </summary>
        /// <typeparam name="TResult">Тип результирующего списка.</typeparam>
        /// <param name="timeInterval">Целевой временной интервал.</param>
        /// <param name="startDate">Дата начала периода.</param>
        /// <param name="endDate">Дата окончания периода.</param>
        /// <returns>Агрегированный список или null, если целевой интервал мельче исходного.</returns>
        public virtual TResult? GetConvertedListPeriodAndInterval<TResult>(TTimeInterval timeInterval, DateTime startDate, DateTime endDate)
            where TResult : ListTimeInterval<TItemTimeable>, new()
        {
            var indexFrom = GetIndexFromDate(startDate);
            var indexTo = GetIndexFromDate(endDate);

            return GetConvertedListPeriodAndInterval<TResult>(timeInterval, indexFrom, indexTo);
        }

        /// <summary>
        /// Вычисляет нормализованное начало временного бакета для заданной даты и интервала.
        /// </summary>
        private static DateTime GetBucketStart(DateTime date, TTimeInterval interval)
        {
            switch (interval)
            {
                case TTimeInterval.Minutely:
                    return new DateTime(date.Year, date.Month, date.Day, date.Hour, date.Minute, 0, date.Kind);

                case TTimeInterval.Hourly:
                    return new DateTime(date.Year, date.Month, date.Day, date.Hour, 0, 0, date.Kind);

                case TTimeInterval.Daily:
                    return new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, date.Kind);

                case TTimeInterval.Weekly:
                    var diff = ((int)date.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
                    var monday = date.Date.AddDays(-diff);
                    return DateTime.SpecifyKind(monday, date.Kind);

                case TTimeInterval.Monthly:
                    return new DateTime(date.Year, date.Month, 1, 0, 0, 0, date.Kind);

                case TTimeInterval.Yearly:
                    return new DateTime(date.Year, 1, 1, 0, 0, 0, date.Kind);

                default:
                    return date;
            }
        }
        #endregion
    }
    /**@}*/
}
