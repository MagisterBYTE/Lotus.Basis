using System;

namespace Lotus.Core
{
    /** \addtogroup CoreText
    *@{*/
    /// <summary>
    /// Строка текстовых данных.
    /// </summary>
    public class CTextLine : CTextStr, IComparable<CTextLine>, ILotusIndexable, ILotusDuplicate<CTextLine>
    {
        #region Fields
        protected internal string _label;
        protected internal int _index;
        protected internal CTextList? _owned;
        #endregion

        #region Properties
        //
        // ОСНОВНЫЕ ПАРАМЕТРЫ
        //
        /// <summary>
        /// Метка строки.
        /// </summary>
        /// <remarks>
        /// Метка служит для дополнительной идентификации строки.
        /// </remarks>
        public string Label
        {
            get => _label;
            set => _label = value ?? string.Empty;
        }

        /// <summary>
        /// Индекс строки в списке строк.
        /// </summary>
        public int Index
        {
            get => _index;
            set => _index = value;
        }

        /// <summary>
        /// Список строк текстовых данных - Владелец данной строки.
        /// </summary>
        public CTextList? Owned
        {
            get => _owned;
            set => _owned = value;
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public CTextLine()
        {
            _label = string.Empty;
            _index = -1;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="str">Строка.</param>
        public CTextLine(string? str)
            : base(str)
        {
            _label = string.Empty;
            _index = -1;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="prefix">Начальный префикс строки.</param>
        /// <param name="symbol">Символ для заполнения.</param>
        /// <param name="totalLength">Общая требуемая длина строки.</param>
        public CTextLine(string? prefix, char symbol, int totalLength)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(totalLength);

            _label = string.Empty;
            _index = -1;

            var safePrefix = prefix ?? string.Empty;
            if (safePrefix.Length >= totalLength)
            {
                _rawString = safePrefix[..totalLength];
            }
            else
            {
                _rawString = string.Create(totalLength, (safePrefix, symbol), static (span, state) =>
                {
                    state.safePrefix.AsSpan().CopyTo(span);
                    span[state.safePrefix.Length..].Fill(state.symbol);
                });
            }
        }
        #endregion

        #region System methods
        /// <summary>
        /// Сравнение строк текстовых данных для упорядочивания.
        /// </summary>
        /// <param name="other">Строка.</param>
        /// <returns>Статус сравнения.</returns>
        public int CompareTo(CTextLine? other)
        {
            if (other is null) return 1;
            if (ReferenceEquals(this, other)) return 0;

            return string.CompareOrdinal(_rawString, other._rawString);
        }

        /// <summary>
        /// Получение дубликата объекта.
        /// </summary>
        /// <param name="parameters">Параметры дублирования объекта.</param>
        /// <returns>Дубликат объекта.</returns>
        public CTextLine Duplicate(CParameters? parameters = null)
        {
            return new CTextLine(_rawString)
            {
                _label = _label,
                _index = _index
            };
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сложение строк.
        /// </summary>
        /// <param name="left">Первая строка текстовых данных.</param>
        /// <param name="right">Вторая строка текстовых данных.</param>
        /// <returns>Объединённая строка текстовых данных.</returns>
        public static CTextLine operator +(CTextLine? left, CTextLine? right)
        {
            return new CTextLine((left?._rawString ?? string.Empty) + (right?._rawString ?? string.Empty));
        }
        #endregion

        #region Operators conversion
        /// <summary>
        /// Неявное преобразование в объект типа <see cref="string"/>.
        /// </summary>
        /// <param name="textLine">Строка текстовых данных.</param>
        /// <returns>Строка.</returns>
        public static implicit operator string(CTextLine? textLine)
        {
            return textLine?._rawString ?? string.Empty;
        }

        /// <summary>
        /// Неявное преобразование в объект типа <see cref="CTextLine"/>.
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Строка текстовых данных.</returns>
        public static implicit operator CTextLine(string? str)
        {
            return new CTextLine(str);
        }
        #endregion
    }
    /**@}*/
}