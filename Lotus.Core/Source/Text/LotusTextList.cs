using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Lotus.Core
{
    /** \addtogroup CoreText
    *@{*/
    /// <summary>
    /// Список строк текстовых данных.
    /// </summary>
    public class CTextList
    {
        #region Fields
        protected internal ListArray<CTextLine> _lines;
        protected internal int _currentIndent;
        #endregion

        #region Properties
        /// <summary>
        /// Уровень вложенности строки при добавлении новых строк.
        /// </summary>
        public int CurrentIndent
        {
            get => _currentIndent;
            set => _currentIndent = Math.Max(0, value);
        }

        /// <summary>
        /// Список строк.
        /// </summary>
        public ListArray<CTextLine> Lines => _lines;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="capacity">Начальная максимальная емкость списка.</param>
        public CTextList(int capacity = 24)
        {
            _lines = new ListArray<CTextLine>(Math.Max(0, capacity));
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="str">Строка.</param>
        public CTextList(string? str)
        {
            _lines = new ListArray<CTextLine>(4);
            var line = new CTextLine(str)
            {
                Index = 0,
                Owned = this
            };
            _lines.Add(line);
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="strings">Набор строк.</param>
        public CTextList(IEnumerable<string>? strings)
        {
            _lines = new ListArray<CTextLine>(24);
            if (strings is null) return;

            var index = 0;
            foreach (var str in strings)
            {
                _lines.Add(new CTextLine(str)
                {
                    Index = index++,
                    Owned = this
                });
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Синхронизация индексов и владельца для всех строк списка.
        /// </summary>
        public void SyncIndices()
        {
            for (var i = 0; i < _lines.Count; i++)
            {
                _lines[i].Index = i;
                _lines[i].Owned = this;
            }
        }

        /// <summary>
        /// Добавление строки текстовых данных.
        /// </summary>
        /// <param name="line">Строка текстовых данных.</param>
        public void Add(CTextLine line)
        {
            ArgumentNullException.ThrowIfNull(line);

            line.Index = _lines.Count;
            line.Owned = this;
            line.Indent = _currentIndent;
            _lines.Add(line);
        }

        /// <summary>
        /// Добавление пустой новой строки.
        /// </summary>
        public void AddNewLine()
        {
            var line = new CTextLine(XStringHelper.NewLine)
            {
                Index = _lines.Count,
                Owned = this,
                Indent = _currentIndent
            };
            _lines.Add(line);
        }

        /// <summary>
        /// Добавление пустой строки.
        /// </summary>
        public void AddEmptyLine()
        {
            var line = new CTextLine(string.Empty)
            {
                Index = _lines.Count,
                Owned = this,
                Indent = _currentIndent
            };
            _lines.Add(line);
        }

        /// <summary>
        /// Удаление строк с начала до первого совпадения.
        /// </summary>
        /// <param name="lineTo">Строка совпадения.</param>
        public void RemoveToLine(string lineTo)
        {
            if (string.IsNullOrEmpty(lineTo)) return;

            var index = -1;
            for (var i = 0; i < _lines.Count; i++)
            {
                if (_lines[i].RawString.Contains(lineTo, StringComparison.Ordinal))
                {
                    index = i;
                    break;
                }
            }

            if (index > 0)
            {
                for (var i = 0; i < index; i++)
                {
                    _lines[i].Owned = null;
                    _lines[i].Index = -1;
                }
                _lines.RemoveRange(0, index);
                SyncIndices();
            }
        }

        /// <summary>
        /// Замена первого вхождения.
        /// </summary>
        /// <param name="oldLine">Искомая строка.</param>
        /// <param name="newLine">Новая строка.</param>
        public void ReplaceFirst(string oldLine, string newLine)
        {
            if (oldLine is null) return;

            var targetSpan = oldLine.AsSpan();
            for (var i = 0; i < _lines.Count; i++)
            {
                if (_lines[i].RawString.AsSpan().Trim().SequenceEqual(targetSpan))
                {
                    _lines[i].RawString = newLine ?? string.Empty;
                    break;
                }
            }
        }

        /// <summary>
        /// Замена всех вхождений.
        /// </summary>
        /// <param name="oldLine">Искомая строка.</param>
        /// <param name="newLine">Новая строка.</param>
        public void ReplaceAll(string oldLine, string newLine)
        {
            if (oldLine is null) return;

            var targetSpan = oldLine.AsSpan();
            var replacement = newLine ?? string.Empty;
            for (var i = 0; i < _lines.Count; i++)
            {
                if (_lines[i].RawString.AsSpan().Trim().SequenceEqual(targetSpan))
                {
                    _lines[i].RawString = replacement;
                }
            }
        }

        /// <summary>
        /// Добавить точку в конце XML-комментария.
        /// </summary>
        public void AddDotToComment()
        {
            const string summaryBegin = "<summary>";
            const string summaryEnd = "</summary>";
            const string remarksBegin = "<remarks>";
            const string remarksEnd = "</remarks>";
            const string paramBegin = "/// <param";
            const string paramEnd = "</param>";
            const string returnsBegin = "<returns>";
            const string returnsEnd = "</returns>";
            const string typeparamBegin = "/// <typeparam";
            const string typeparamEnd = "</typeparam>";

            for (var i = 0; i < _lines.Count; i++)
            {
                var prev = i > 0 ? _lines[i - 1].RawString.AsSpan().TrimEnd() : ReadOnlySpan<char>.Empty;
                var currentSpan = _lines[i].RawString.AsSpan().TrimEnd();
                var next = i < _lines.Count - 1 ? _lines[i + 1].RawString.AsSpan().TrimEnd() : ReadOnlySpan<char>.Empty;

                if (currentSpan.Contains("///".AsSpan(), StringComparison.Ordinal) &&
                    (prev.Contains(summaryBegin.AsSpan(), StringComparison.Ordinal) || next.Contains(summaryEnd.AsSpan(), StringComparison.Ordinal)))
                {
                    if (!currentSpan.IsEmpty && currentSpan[^1] != '.')
                    {
                        _lines[i].RawString = string.Concat(currentSpan, ".");
                        continue;
                    }
                }

                if (currentSpan.Contains("///".AsSpan(), StringComparison.Ordinal) &&
                    prev.Contains(remarksBegin.AsSpan(), StringComparison.Ordinal) &&
                    next.Contains(remarksEnd.AsSpan(), StringComparison.Ordinal))
                {
                    if (!currentSpan.IsEmpty && currentSpan[^1] != '.')
                    {
                        _lines[i].RawString = string.Concat(currentSpan, ".");
                        continue;
                    }
                }

                if (TryAppendDotBeforeTag(currentSpan, paramBegin, paramEnd, out var updatedParam))
                {
                    _lines[i].RawString = updatedParam;
                    continue;
                }

                if (TryAppendDotBeforeTag(currentSpan, returnsBegin, returnsEnd, out var updatedReturns))
                {
                    _lines[i].RawString = updatedReturns;
                    continue;
                }

                if (TryAppendDotBeforeTag(currentSpan, typeparamBegin, typeparamEnd, out var updatedTypeParam))
                {
                    _lines[i].RawString = updatedTypeParam;
                }
            }
        }

        /// <summary>
        /// Удалить пустые скобки.
        /// </summary>
        /// <param name="prevValue">Значение.</param>
        public void RemoveEmptyBraces(string prevValue)
        {
            if (string.IsNullOrEmpty(prevValue)) return;

            var removed = false;
            var findOpen = -1;
            for (var i = 0; i < _lines.Count; i++)
            {
                var prev2 = i > 1 ? _lines[i - 2].RawString.AsSpan().Trim() : ReadOnlySpan<char>.Empty;
                var prev = i > 0 ? _lines[i - 1].RawString.AsSpan().Trim() : ReadOnlySpan<char>.Empty;
                var current = _lines[i].RawString.AsSpan().Trim();

                if (current.Contains('{') && prev.Contains('{') && prev2.Contains(prevValue.AsSpan(), StringComparison.Ordinal))
                {
                    findOpen = i;
                    break;
                }
            }

            if (findOpen > 0)
            {
                _lines[findOpen].Owned = null;
                _lines[findOpen].Index = -1;
                _lines.RemoveAt(findOpen);
                removed = true;
            }

            var findClose = -1;
            for (var i = 0; i < _lines.Count; i++)
            {
                var prev = i > 0 ? _lines[i - 1].RawString.AsSpan().Trim() : ReadOnlySpan<char>.Empty;
                var current = _lines[i].RawString.AsSpan().Trim();
                var next = i < _lines.Count - 1 ? _lines[i + 1].RawString.AsSpan().Trim() : ReadOnlySpan<char>.Empty;

                if (current.Contains('}') && prev.Contains("/**@}*/".AsSpan(), StringComparison.Ordinal) && next.Contains('}'))
                {
                    findClose = i;
                    break;
                }
            }

            if (findClose > 0)
            {
                _lines[findClose].Owned = null;
                _lines[findClose].Index = -1;
                _lines.RemoveAt(findClose);
                removed = true;
            }

            if (removed)
            {
                SyncIndices();
            }
        }

        /// <summary>
        /// Удалить пустые регионы.
        /// </summary>
        public void RemoveRegions()
        {
            for (var i = 0; i < _lines.Count; i++)
            {
                var current = _lines[i].RawString.Trim();

                if (current.Contains("#region ", StringComparison.Ordinal))
                {
                    _lines[i].RawString = current.Replace("=", string.Empty, StringComparison.Ordinal)
                                                 .Replace("  ", " ", StringComparison.Ordinal);

                    if (_lines[i].RawString.Contains("МЕТОДЫ", StringComparison.Ordinal))
                    {
                        var text = _lines[i].RawString.RemoveFirstMatch("#region");
                        var texts = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        if (texts.Length > 1)
                        {
                            var tabs = _lines[i].GetTabsStart();
                            _lines[i].RawString = XStringHelper.Depths[tabs] + $"#region {texts[1]} methods";
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Удалить один начальный символ табуляции.
        /// </summary>
        public void RemoveTabs()
        {
            for (var i = 0; i < _lines.Count; i++)
            {
                var current = _lines[i].RawString;
                if (current.Length > 2 && current[0] == XCharHelper.Tab)
                {
                    _lines[i].RawString = current[1..];
                }
            }
        }

        /// <summary>
        /// Вставить пустую строку перед указанным пространством имени.
        /// </summary>
        /// <param name="nameSpace">Имя пространства имен.</param>
        public void InsertEmptyLineBeforeNamespace(string nameSpace)
        {
            if (string.IsNullOrEmpty(nameSpace)) return;

            var indexPaste = -1;
            for (var i = 0; i < _lines.Count; i++)
            {
                var prev = i > 0 ? _lines[i - 1].RawString.AsSpan().Trim() : ReadOnlySpan<char>.Empty;
                var current = _lines[i].RawString.AsSpan().Trim();

                if (current.Contains(nameSpace.AsSpan(), StringComparison.Ordinal) && !prev.IsEmpty)
                {
                    indexPaste = i;
                    break;
                }
            }

            if (indexPaste > 0)
            {
                var emptyLine = new CTextLine(string.Empty)
                {
                    Index = indexPaste,
                    Owned = this
                };
                _lines.Insert(indexPaste, emptyLine);
                SyncIndices();
            }
        }
        #endregion

        #region Limited methods
        /// <summary>
        /// Установить длины строк.
        /// </summary>
        /// <remarks>
        /// Если длина больше требуемой то строка заполняется последним символом.
        /// </remarks>
        /// <param name="length">Длина строки.</param>
        public void SetLength(int length)
        {
            for (var i = 0; i < _lines.Count; i++)
            {
                _lines[i].SetLength(length);
            }
        }

        /// <summary>
        /// Установить длины строк.
        /// </summary>
        /// <remarks>
        /// Если длина больше требуемой то строка заполняется указанным символом.
        /// </remarks>
        /// <param name="length">Длина строки.</param>
        /// <param name="symbol">Символ.</param>
        public void SetLength(int length, char symbol)
        {
            for (var i = 0; i < _lines.Count; i++)
            {
                _lines[i].SetLength(length, symbol);
            }
        }

        /// <summary>
        /// Установить длины строк с указанным последним символом.
        /// </summary>
        /// <remarks>
        /// Если длина больше требуемой то строка заполняется последним символом, но последний 
        /// символ всегда указанный.
        /// </remarks>
        /// <param name="length">Длина строки.</param>
        /// <param name="symbol">Символ.</param>
        public void SetLengthAndLastChar(int length, char symbol)
        {
            for (var i = 0; i < _lines.Count; i++)
            {
                _lines[i].SetLengthAndLastChar(length, symbol);
            }
        }

        /// <summary>
        /// Установить длины строк с учетом начальных символов табуляции.
        /// </summary>
        /// <remarks>
        /// Если длина больше требуемой то строка заполняется последним символом.
        /// </remarks>
        /// <param name="length">Длина строки.</param>
        /// <param name="tabsEquiv">Размер одного символа табуляции.</param>
        public void SetLengthWithTabs(int length, int tabsEquiv = CTextStr.DefaultTabWidth)
        {
            for (var i = 0; i < _lines.Count; i++)
            {
                _lines[i].SetLengthWithTabs(length, tabsEquiv);
            }
        }

        /// <summary>
        /// Установить длины строк с учетом начальных символов табуляции.
        /// </summary>
        /// <remarks>
        /// Если длина больше требуемой то строка заполняется указанным символом.
        /// </remarks>
        /// <param name="length">Длина строки.</param>
        /// <param name="symbol">Символ.</param>
        /// <param name="tabsEquiv">Размер одного символа табуляции.</param>
        public void SetLengthWithTabs(int length, char symbol, int tabsEquiv = CTextStr.DefaultTabWidth)
        {
            for (var i = 0; i < _lines.Count; i++)
            {
                _lines[i].SetLengthWithTabs(length, symbol, tabsEquiv);
            }
        }

        /// <summary>
        /// Установить длины строк с учетом начальных символов табуляции только для разделителей.
        /// </summary>
        /// <remarks>
        /// Если длина больше требуемой то строка заполняется последним символом.
        /// </remarks>
        /// <param name="length">Длина строки.</param>
        /// <param name="tabsEquiv">Размер одного символа табуляции.</param>
        public void SetLengthWithTabsOnlyDelimiters(int length, int tabsEquiv = CTextStr.DefaultTabWidth)
        {
            for (var i = 0; i < _lines.Count; i++)
            {
                var raw = _lines[i].RawString;
                if (raw.Contains("//---------", StringComparison.Ordinal) ||
                    raw.Contains("//========", StringComparison.Ordinal))
                {
                    _lines[i].SetLengthWithTabs(length, tabsEquiv);
                }
            }
        }
        #endregion

        #region Load/save methods
        /// <summary>
        /// Сохранение списка строк текстовых данных в файл.
        /// </summary>
        /// <param name="fileName">Имя файла.</param>
        public virtual void Save(string fileName)
        {
            // Формируем правильный путь
#if UNITY_2017_1_OR_NEWER
            var path = XFilePath.GetFileName(XCoreSettings.ASSETS_PATH, fileName, ".cs");
#else
            var path = XFilePath.GetFileName(Environment.CurrentDirectory, fileName, ".cs");
#endif
            // Создаем поток для записи с UTF-8 BOM
            using (var streamWriter = new StreamWriter(path, false, Encoding.UTF8))
            {
                if (_lines.Count > 0)
                {
                    for (var i = 0; i < _lines.Count - 1; i++)
                    {
                        streamWriter.WriteLine(_lines[i].RawString);
                    }

                    streamWriter.Write(_lines.ItemLast!.RawString);
                }
            }

#if UNITY_EDITOR
            // Обновляем в редакторе
            UnityEditor.AssetDatabase.Refresh(UnityEditor.ImportAssetOptions.Default);
#endif
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Безопасная вставка точки перед закрывающим XML-тегом без глобальной замены текста в строке.
        /// </summary>
        /// <param name="line">Строка.</param>
        /// <param name="beginMarker">Начало маркера.</param>
        /// <param name="endTag">Конец маркера.</param>
        /// <param name="result">Результат.</param>
        /// <returns>Статус добавления точки.</returns>
        private static bool TryAppendDotBeforeTag(ReadOnlySpan<char> line, string beginMarker, string endTag, out string result)
        {
            result = string.Empty;
            if (!line.Contains(beginMarker.AsSpan(), StringComparison.Ordinal))
            {
                return false;
            }

            var endTagIndex = line.LastIndexOf(endTag.AsSpan(), StringComparison.Ordinal);
            if (endTagIndex <= 0)
            {
                return false;
            }

            var contentStart = line[..endTagIndex].LastIndexOf('>') + 1;
            if (contentStart <= 0 || contentStart >= endTagIndex)
            {
                return false;
            }

            var innerText = line[contentStart..endTagIndex].TrimEnd();
            if (innerText.IsEmpty || innerText[^1] == '.')
            {
                return false;
            }

            result = string.Concat(line[..endTagIndex], ".", line[endTagIndex..]);
            return true;
        }
        #endregion
    }
    /**@}*/
}