using System;

namespace Lotus.Core
{
    /** \addtogroup CoreTypedef
    *@{*/
    /// <summary>
    /// Базовый класс для формирования константного типа на основании перечисления с поддержкой локализуемого имени.
    /// </summary>
    /// <typeparam name="TEnum">Тип перечисления.</typeparam>
    public abstract class TypedefObjectName<TEnum> : TypedefObject<TEnum>, ILotusNameable
        where TEnum : struct, Enum
    {
        #region Fields
        private string? _nameKey;
        private string _defaultName = string.Empty;
        #endregion

        #region Properties
        /// <summary>
        /// Ключ локализации. Если не задан явно, формируется автоматически в формате "{ИмяТипаПеречисления}.{Значение}".
        /// </summary>
        public string NameKey
        {
            get { return !string.IsNullOrEmpty(_nameKey) ? _nameKey : $"{typeof(TEnum).Name}.{Type}"; }
            init { _nameKey = value; }
        }

        /// <summary>
        /// Имя объекта по умолчанию (используется, если локализатор не задан или перевод по ключу не найден).
        /// </summary>
        public string DefaultName
        {
            get { return _defaultName; }
            init { _defaultName = value ?? string.Empty; }
        }

        /// <summary>
        /// Локализованное имя объекта.
        /// </summary>
        public string Name
        {
            get { return XTypedefLocalizer.Resolve(NameKey, !string.IsNullOrEmpty(_defaultName) ? _defaultName : NameKey); }
            set
            {
                if (_defaultName != value)
                {
                    _defaultName = value ?? string.Empty;
                    OnPropertyChanged(nameof(Name));
                    OnPropertyChanged(nameof(DefaultName));
                }
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        protected TypedefObjectName()
        {
            XTypedefLocalizer.LanguageChanged += OnLanguageChanged;
        }

        /// <summary>
        /// Конструктор инициализирует объект указанным значением перечисления.
        /// </summary>
        /// <param name="type">Значение перечисления.</param>
        protected TypedefObjectName(TEnum type)
            : base(type)
        {
            XTypedefLocalizer.LanguageChanged += OnLanguageChanged;
        }

        /// <summary>
        /// Конструктор инициализирует объект указанным значением перечисления и именем по умолчанию.
        /// </summary>
        /// <param name="type">Значение перечисления.</param>
        /// <param name="defaultName">Имя по умолчанию.</param>
        protected TypedefObjectName(TEnum type, string defaultName)
            : base(type)
        {
            _defaultName = defaultName ?? string.Empty;
            XTypedefLocalizer.LanguageChanged += OnLanguageChanged;
        }

        /// <summary>
        /// Конструктор инициализирует объект указанным значением перечисления, именем по умолчанию и ключом локализации.
        /// </summary>
        /// <param name="type">Значение перечисления.</param>
        /// <param name="defaultName">Имя по умолчанию.</param>
        /// <param name="nameKey">Ключ локализации.</param>
        protected TypedefObjectName(TEnum type, string defaultName, string nameKey)
            : base(type)
        {
            _defaultName = defaultName ?? string.Empty;
            _nameKey = nameKey;
            XTypedefLocalizer.LanguageChanged += OnLanguageChanged;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Текстовое представление.</returns>
        public override string ToString()
        {
            return $"{Name} ({Type})";
        }
        #endregion

        #region Event handlers
        /// <summary>
        /// Обработчик глобальной смены языка.
        /// </summary>
        private void OnLanguageChanged()
        {
            OnPropertyChanged(nameof(Name));
        }
        #endregion
    }
    /**@}*/
}
