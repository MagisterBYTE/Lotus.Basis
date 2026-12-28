using System;

namespace Lotus.Core
{
    /**
     * \defgroup CoreText Подсистема текстовых данных
     * \ingroup Core
     * \brief Подсистема текстовых данных реализуется базовый механизм для автоматической генерации текстовых данных, 
        их семантического и синтаксического редактирования, включая кодогенерацию и расширенное редактирование 
        текстовых файлов.
     * @{
     */
    /// <summary>
    /// Класс оболочка на стандартной строкой.
    /// </summary>
    public class CTextStr : IEquatable<CTextStr>, IEquatable<string>, IComparable<CTextStr>, IComparable<string>
    {
        #region Static fields
        /// <summary>
        /// Стандартная ширина одного символа табуляции в пробелах.
        /// </summary>
        public const int DefaultTabWidth = 4;
        #endregion

        #region Fields
        protected string _rawString;
        #endregion

        #region Properties
        //
        // ОСНОВНЫЕ ПАРАМЕТРЫ
        //
        /// <summary>
        /// Уровень вложенности строки.
        /// </summary>
        /// <remarks>
        /// Уровень вложенности строки определяет какое количество знаков табуляции находится в начале строки.
        /// </remarks>
        public int Indent
        {
            get => GetTabsStart();
            set
            {
                var targetIndent = Math.Max(0, value);
                var count = GetTabsStart();
                if (targetIndent > count)
                {
                    _rawString = _rawString.Insert(count, new string(XCharHelper.Tab, targetIndent - count));
                }
                else if (targetIndent < count)
                {
                    _rawString = _rawString.Remove(0, count - targetIndent);
                }
            }
        }

        /// <summary>
        /// Длина строки.
        /// </summary>
        /// <remarks>
        /// В случае установки длины строки больше существующей она дополняется последним символом.
        /// </remarks>
        public int Length
        {
            get => _rawString.Length;
            set => SetLength(value);
        }

        /// <summary>
        /// Длина строки с учетом отступов (при ширине табуляции по умолчанию 4 пробела).
        /// </summary>
        public int LengthText
        {
            get
            {
                var tabs = GetTabsStart();
                return _rawString.Length - tabs + (tabs * DefaultTabWidth);
            }
        }

        /// <summary>
        /// Исходная строка.
        /// </summary>
        public string RawString
        {
            get => _rawString;
            set => _rawString = value ?? string.Empty;
        }

        /// <summary>
        /// Длина исходной строки.
        /// </summary>
        public int RawLength => _rawString.Length;

        //
        // ДОСТУП К СИМВОЛАМ
        //
        /// <summary>
        /// Первый символ строки.
        /// </summary>
        public char CharFirst
        {
            get => _rawString[0];
            set => SetCharAt(0, value);
        }

        /// <summary>
        /// Второй символ строки.
        /// </summary>
        public char CharSecond
        {
            get => _rawString[1];
            set => SetCharAt(1, value);
        }

        /// <summary>
        /// Предпоследний символ строки.
        /// </summary>
        public char CharPenultimate
        {
            get => _rawString[_rawString.Length - 2];
            set => SetCharAt(_rawString.Length - 2, value);
        }

        /// <summary>
        /// Последний символ строки.
        /// </summary>
        public char CharLast
        {
            get => _rawString[_rawString.Length - 1];
            set => SetCharAt(_rawString.Length - 1, value);
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса пустой строкой.
        /// </summary>
        public CTextStr()
        {
            _rawString = string.Empty;
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанной строкой.
        /// </summary>
        /// <param name="str">Строка.</param>
        public CTextStr(string? str)
        {
            _rawString = str ?? string.Empty;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Проверяет равен ли текущий объект другому объекту.
        /// </summary>
        /// <param name="obj">Сравниваемый объект.</param>
        /// <returns>Статус равенства объектов.</returns>
        public override bool Equals(object? obj)
        {
            return obj switch
            {
                CTextStr textStr => string.Equals(_rawString, textStr._rawString, StringComparison.Ordinal),
                string str => string.Equals(_rawString, str, StringComparison.Ordinal),
                _ => false
            };
        }

        /// <summary>
        /// Проверка равенства объектов по значению.
        /// </summary>
        /// <param name="other">Сравниваемый объект.</param>
        /// <returns>Статус равенства объектов.</returns>
        public bool Equals(CTextStr? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return string.Equals(_rawString, other._rawString, StringComparison.Ordinal);
        }

        /// <summary>
        /// Проверка равенства со стандартной строкой по значению.
        /// </summary>
        /// <param name="other">Сравниваемая строка.</param>
        /// <returns>Статус равенства строк.</returns>
        public bool Equals(string? other)
        {
            if (other is null) return false;

            return string.Equals(_rawString, other, StringComparison.Ordinal);
        }

        /// <summary>
        /// Сравнение строк для упорядочивания.
        /// </summary>
        /// <param name="other">Строка.</param>
        /// <returns>Статус сравнения.</returns>
        public int CompareTo(CTextStr? other)
        {
            if (other is null) return 1;
            if (ReferenceEquals(this, other)) return 0;

            return string.CompareOrdinal(_rawString, other._rawString);
        }

        /// <summary>
        /// Сравнение со стандартной строкой для упорядочивания.
        /// </summary>
        /// <param name="other">Строка.</param>
        /// <returns>Статус сравнения.</returns>
        public int CompareTo(string? other)
        {
            if (other is null) return 1;

            return string.CompareOrdinal(_rawString, other);
        }

        /// <summary>
        /// Получение хеш-кода строки.
        /// </summary>
        /// <returns>Хеш-код строки.</returns>
        public override int GetHashCode()
        {
            return _rawString.GetHashCode(StringComparison.Ordinal);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Строка.</returns>
        public override string ToString()
        {
            return _rawString;
        }
        #endregion

        #region Operators
        /// <summary>
        /// Сложение строк.
        /// </summary>
        /// <param name="left">Первая строка.</param>
        /// <param name="right">Вторая строка.</param>
        /// <returns>Объединённая строка.</returns>
        public static CTextStr operator +(CTextStr? left, CTextStr? right)
        {
            return new CTextStr((left?._rawString ?? string.Empty) + (right?._rawString ?? string.Empty));
        }

        /// <summary>
        /// Сравнение строк на равенство.
        /// </summary>
        /// <param name="left">Первая строка.</param>
        /// <param name="right">Вторая строка.</param>
        /// <returns>Статус равенства строк.</returns>
        public static bool operator ==(CTextStr? left, CTextStr? right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (left is null || right is null) return false;

            return string.Equals(left._rawString, right._rawString, StringComparison.Ordinal);
        }

        /// <summary>
        /// Сравнение строк на неравенство.
        /// </summary>
        /// <param name="left">Первая строка.</param>
        /// <param name="right">Вторая строка.</param>
        /// <returns>Статус неравенства строк.</returns>
        public static bool operator !=(CTextStr? left, CTextStr? right)
        {
            return !(left == right);
        }
        #endregion

        #region Operators conversion
        /// <summary>
        /// Неявное преобразование в объект типа <see cref="string"/>.
        /// </summary>
        /// <param name="textStr">Строка.</param>
        /// <returns>Строка.</returns>
        public static implicit operator string(CTextStr? textStr)
        {
            return textStr?._rawString ?? string.Empty;
        }

        /// <summary>
        /// Неявное преобразование в объект типа <see cref="CTextStr"/>.
        /// </summary>
        /// <param name="str">Строка.</param>
        /// <returns>Строка.</returns>
        public static implicit operator CTextStr(string? str)
        {
            return new CTextStr(str);
        }
        #endregion

        #region Indexer
        /// <summary>
        /// Индексация символов строки.
        /// </summary>
        /// <param name="index">Индекс символа.</param>
        /// <returns>Символ строки.</returns>
        public char this[int index]
        {
            get => _rawString[index];
            set => SetCharAt(index, value);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Получение количества символов табуляции с начала строки.
        /// </summary>
        /// <returns>Количество символов табуляции.</returns>
        public int GetTabsStart()
        {
            var index = _rawString.AsSpan().IndexOfAnyExcept(XCharHelper.Tab);
            return index == -1 ? _rawString.Length : index;
        }

        /// <summary>
        /// Установить длину строки.
        /// </summary>
        /// <remarks>
        /// Если требуемая длина больше текущей, строка дополняется последним символом (или пробелом, если строка пуста).
        /// </remarks>
        /// <param name="length">Требуемая длина строки.</param>
        public void SetLength(int length)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(length);

            var fillChar = _rawString.Length > 0 ? _rawString[^1] : XCharHelper.Space;
            SetLength(length, fillChar);
        }

        /// <summary>
        /// Установить длину строки.
        /// </summary>
        /// <remarks>
        /// Если требуемая длина больше текущей, строка дополняется указанным символом.
        /// </remarks>
        /// <param name="length">Требуемая длина строки.</param>
        /// <param name="symbol">Символ заполнения.</param>
        public void SetLength(int length, char symbol)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(length);

            if (_rawString.Length > length)
            {
                _rawString = _rawString[..length];
            }
            else if (_rawString.Length < length)
            {
                var padCount = length - _rawString.Length;
                _rawString = string.Create(length, (_rawString, symbol, padCount), static (span, state) =>
                {
                    state._rawString.AsSpan().CopyTo(span);
                    span[state._rawString.Length..].Fill(state.symbol);
                });
            }
        }

        /// <summary>
        /// Установить длину строки с указанным последним символом.
        /// </summary>
        /// <remarks>
        /// Если требуемая длина больше текущей, строка дополняется последним символом, но конечный символ всегда равен указанному.
        /// </remarks>
        /// <param name="length">Требуемая длина строки.</param>
        /// <param name="symbol">Конечный символ.</param>
        public void SetLengthAndLastChar(int length, char symbol)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(length);

            SetLength(length);
            if (length > 0)
            {
                SetCharAt(length - 1, symbol);
            }
        }

        /// <summary>
        /// Установить визуальную длину строки с учетом начальных символов табуляции.
        /// </summary>
        /// <remarks>
        /// Если требуемая длина больше текущей, строка дополняется последним символом (или пробелом, если строка пуста).
        /// </remarks>
        /// <param name="length">Требуемая визуальная длина строки.</param>
        /// <param name="tabsEquiv">Ширина одного символа табуляции в пробелах.</param>
        public void SetLengthWithTabs(int length, int tabsEquiv = DefaultTabWidth)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(length);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tabsEquiv);

            var fillChar = _rawString.Length > 0 ? _rawString[^1] : XCharHelper.Space;
            SetLengthWithTabs(length, fillChar, tabsEquiv);
        }

        /// <summary>
        /// Установить визуальную длину строки с учетом начальных символов табуляции.
        /// </summary>
        /// <remarks>
        /// Если требуемая длина больше текущей, строка дополняется указанным символом.
        /// </remarks>
        /// <param name="length">Требуемая визуальная длина строки.</param>
        /// <param name="symbol">Символ заполнения.</param>
        /// <param name="tabsEquiv">Ширина одного символа табуляции в пробелах.</param>
        public void SetLengthWithTabs(int length, char symbol, int tabsEquiv = DefaultTabWidth)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(length);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tabsEquiv);

            var countTabs = GetTabsStart();
            if (countTabs == 0)
            {
                SetLength(length, symbol);
                return;
            }

            var tabsVisualWidth = countTabs * tabsEquiv;

            // Если целевая визуальная длина не превышает ширину самих отступов
            if (length <= tabsVisualWidth)
            {
                var fullTabs = length / tabsEquiv;
                var extraSpaces = length % tabsEquiv;
                _rawString = string.Create(fullTabs + extraSpaces, (fullTabs, extraSpaces), static (span, state) =>
                {
                    span[..state.fullTabs].Fill(XCharHelper.Tab);
                    span[state.fullTabs..].Fill(XCharHelper.Space);
                });
                return;
            }

            var contentLengthTarget = length - tabsVisualWidth;
            var currentContentLength = _rawString.Length - countTabs;
            var newRawLength = countTabs + contentLengthTarget;

            _rawString = string.Create(newRawLength, (_rawString, countTabs, currentContentLength, contentLengthTarget, symbol), static (span, state) =>
            {
                span[..state.countTabs].Fill(XCharHelper.Tab);

                var copyCount = Math.Min(state.currentContentLength, state.contentLengthTarget);
                state._rawString.AsSpan(state.countTabs, copyCount).CopyTo(span[state.countTabs..]);

                if (state.contentLengthTarget > state.currentContentLength)
                {
                    span[(state.countTabs + copyCount)..].Fill(state.symbol);
                }
            });
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Замена символа по указанному индексу без промежуточных массивов.
        /// </summary>
        /// <param name="index">Индекс символа.</param>
        /// <param name="value">Новое значение символа.</param>
        private void SetCharAt(int index, char value)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(index);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, _rawString.Length);

            if (_rawString[index] == value) return;

            _rawString = string.Create(_rawString.Length, (_rawString, index, value), static (span, state) =>
            {
                state._rawString.AsSpan().CopyTo(span);
                span[state.index] = state.value;
            });
        }
        #endregion
    }
    /**@}*/
}