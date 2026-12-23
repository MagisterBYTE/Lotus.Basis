namespace Lotus.Core
{
    /**
     * \defgroup CoreMessage Подсистема сообщений
     * \ingroup Core
     * \brief Централизованная подсистема сообщений. Подсистема сообщений предназначена для уведомления всех подписчиков
        о произошедшем событии посредством соответствующих издателей.
     * \details
        ## Возможности/особенности
        1. Возможность отправить сообщение любым подписчикам или по конкретному имени/идентификатору
        2. Легкость реализации обработчика сообщений (универсального или типизированного без боксинга)
        3. Минимальные накладные расходы, высокая скорость работы за счет пула объектов
        4. Потокобезопасная постановка сообщений в очередь и защита от рекурсивного зацикливания
        5. Полностью интегрирована в систему Lotus в качестве основной

        ## Описание
        Подсистема сообщений основана на паттерне подписчик/издатель. Отправка сообщений происходит
        через издателя (\ref Lotus.Core.Publisher), а также через статический метод центрального диспетчера сообщений
        \ref Lotus.Core.XMessageDispatcher.
        Для обработки сообщения нужно реализовать интерфейс \ref Lotus.Core.ILotusMessageHandler или
        \ref Lotus.Core.ILotusMessageHandler{TData} и зарегистрировать компонент в диспетчере или издателе.
     * @{
     */
    /// <summary>
    /// Базовый класс для определения аргумента сообщения.
    /// </summary>
    /// <remarks>
    /// Реализует хранение данных о произошедшем событии и источнике события.
    /// Чтобы исключить накладные расходы, связанные с фрагментацией памяти малыми объектами, экземпляры управляются через пул.
    /// </remarks>
    public class MessageArgs : ILotusPoolObject, ILotusIdentifierId<int>
    {
        #region Fields
        protected internal int _id;
        protected internal string _name = string.Empty;
        protected internal object? _data;
        protected internal object? _sender;
        protected internal bool _isPoolObject;
        protected internal object? _ownerPool;
        #endregion

        #region Properties
        /// <summary>
        /// Уникальный идентификатор сообщения.
        /// </summary>
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        /// <summary>
        /// Наименование сообщения.
        /// </summary>
        public string Name
        {
            get { return _name; }
            set { _name = value ?? string.Empty; }
        }

        /// <summary>
        /// Данные сообщения.
        /// </summary>
        public virtual object? Data
        {
            get { return _data; }
            set { _data = value; }
        }

        /// <summary>
        /// Источник сообщения.
        /// </summary>
        public object? Sender
        {
            get { return _sender; }
            set { _sender = value; }
        }

#if UNITY_2017_1_OR_NEWER
        /// <summary>
        /// Источник сообщения - как пользовательский скрипт.
        /// </summary>
        public UnityEngine.MonoBehaviour? SenderBehaviour
        {
            get { return _sender as UnityEngine.MonoBehaviour; }
            set { _sender = value; }
        }
#endif

        /// <summary>
        /// Статус объекта из пула.
        /// </summary>
        public bool IsPoolObject
        {
            get { return _isPoolObject; }
        }

        /// <summary>
        /// Ссылка на пул-владелец, из которого был взят объект (для предотвращения возврата в чужой пул).
        /// </summary>
        internal object? OwnerPool
        {
            get { return _ownerPool; }
            set { _ownerPool = value; }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public MessageArgs()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="isPool">Статус размещения объекта в пуле.</param>
        public MessageArgs(bool isPool)
        {
            _isPoolObject = isPool;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="name">Имя сообщения.</param>
        /// <param name="isPool">Статус размещения объекта в пуле.</param>
        public MessageArgs(string? name, bool isPool = false)
        {
            _name = name ?? string.Empty;
            _isPoolObject = isPool;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="id">Уникальный идентификатор сообщения.</param>
        /// <param name="isPool">Статус размещения объекта в пуле.</param>
        public MessageArgs(int id, bool isPool = false)
        {
            _id = id;
            _isPoolObject = isPool;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="name">Имя сообщения.</param>
        /// <param name="id">Уникальный идентификатор сообщения.</param>
        /// <param name="isPool">Статус размещения объекта в пуле.</param>
        public MessageArgs(string? name, int id, bool isPool = false)
        {
            _name = name ?? string.Empty;
            _id = id;
            _isPoolObject = isPool;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="name">Имя сообщения.</param>
        /// <param name="sender">Компонент - источник события.</param>
        /// <param name="isPool">Статус размещения объекта в пуле.</param>
        public MessageArgs(string? name, object? sender, bool isPool = false)
        {
            _name = name ?? string.Empty;
            _sender = sender;
            _isPoolObject = isPool;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="id">Уникальный идентификатор сообщения.</param>
        /// <param name="sender">Источник события.</param>
        /// <param name="isPool">Статус размещения объекта в пуле.</param>
        public MessageArgs(int id, object? sender, bool isPool = false)
        {
            _id = id;
            _sender = sender;
            _isPoolObject = isPool;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="name">Имя сообщения.</param>
        /// <param name="id">Уникальный идентификатор сообщения.</param>
        /// <param name="sender">Компонент - источник события.</param>
        /// <param name="isPool">Статус размещения объекта в пуле.</param>
        public MessageArgs(string? name, int id, object? sender, bool isPool = false)
        {
            _name = name ?? string.Empty;
            _id = id;
            _sender = sender;
            _isPoolObject = isPool;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление сообщения.</returns>
        public override string ToString()
        {
            return $"Name <{_name}> | Id <{_id}> | Value[{Data}]";
        }
        #endregion

        #region ILotusPoolObject methods
        /// <summary>
        /// Псевдо-конструктор.
        /// </summary>
        /// <remarks>
        /// Вызывается диспетчером пула в момент взятия объекта из пула.
        /// </remarks>
        public virtual void OnPoolTake()
        {
        }

        /// <summary>
        /// Псевдо-деструктор.
        /// </summary>
        /// <remarks>
        /// Вызывается диспетчером пула в момент попадания объекта в пул.
        /// </remarks>
        public virtual void OnPoolRelease()
        {
            _data = null;
            _sender = null;
            _name = string.Empty;
            _id = 0;
        }
        #endregion

        #region Internal pool helpers
        /// <summary>
        /// Возврат объекта в пул-владелец, если он принадлежит пулу.
        /// </summary>
        internal virtual void ReleaseToOwnerPool()
        {
            if (_isPoolObject && _ownerPool is PoolManager<MessageArgs> pool)
            {
                pool.Release(this);
            }
        }
        #endregion
    }

    /// <summary>
    /// Типизированный класс аргумента сообщения без упаковки (boxing) значимых типов.
    /// </summary>
    /// <typeparam name="TData">Тип полезных данных сообщения.</typeparam>
    public class MessageArgs<TData> : MessageArgs
    {
        #region Fields
        protected internal TData? _typedData;
        #endregion

        #region Properties
        /// <summary>
        /// Типизированные данные сообщения без боксинга.
        /// </summary>
        public TData? TypedData
        {
            get { return _typedData; }
            set { _typedData = value; }
        }

        /// <summary>
        /// Данные сообщения (объектное представление для совместимости с нетипизированными обработчиками).
        /// </summary>
        public override object? Data
        {
            get { return _typedData; }
            set
            {
                if (value is TData typed)
                {
                    _typedData = typed;
                }
                else
                {
                    _typedData = default;
                }
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public MessageArgs()
        {
        }

        /// <summary>
        /// Конструктор с флагом пула.
        /// </summary>
        /// <param name="isPool">Статус размещения объекта в пуле.</param>
        public MessageArgs(bool isPool)
            : base(isPool)
        {
        }

        /// <summary>
        /// Конструктор с именем сообщения и данными.
        /// </summary>
        /// <param name="name">Имя сообщения.</param>
        /// <param name="data">Данные сообщения.</param>
        /// <param name="sender">Источник события.</param>
        /// <param name="isPool">Статус размещения объекта в пуле.</param>
        public MessageArgs(string? name, TData? data, object? sender = null, bool isPool = false)
            : base(name, sender, isPool)
        {
            _typedData = data;
        }

        /// <summary>
        /// Конструктор с идентификатором сообщения и данными.
        /// </summary>
        /// <param name="id">Идентификатор сообщения.</param>
        /// <param name="data">Данные сообщения.</param>
        /// <param name="sender">Источник события.</param>
        /// <param name="isPool">Статус размещения объекта в пуле.</param>
        public MessageArgs(int id, TData? data, object? sender = null, bool isPool = false)
            : base(id, sender, isPool)
        {
            _typedData = data;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление сообщения.</returns>
        public override string ToString()
        {
            return $"Name <{_name}> | Id <{_id}> | Value[{_typedData}]";
        }
        #endregion

        #region ILotusPoolObject methods
        /// <summary>
        /// Псевдо-деструктор.
        /// </summary>
        public override void OnPoolRelease()
        {
            base.OnPoolRelease();
            _typedData = default;
        }
        #endregion

        #region Internal pool helpers
        /// <summary>
        /// Возврат типизированного объекта в пул-владелец.
        /// </summary>
        internal override void ReleaseToOwnerPool()
        {
            if (_isPoolObject && _ownerPool is PoolManager<MessageArgs<TData>> pool)
            {
                pool.Release(this);
            }
        }
        #endregion
    }
    /**@}*/
}
