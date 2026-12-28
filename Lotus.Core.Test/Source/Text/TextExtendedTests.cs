using System;
using System.IO;
using Lotus.Core;
using Xunit;

namespace Lotus.Core.Text
{
    public class TextExtendedTests
    {
        #region CTextStr Tests
        [Fact]
        public void CTextStr_DefaultConstructor_InitializesEmptyString()
        {
            var text = new CTextStr();

            Assert.Equal(string.Empty, text.RawString);
            Assert.Equal(0, text.Length);
            Assert.Equal(0, text.RawLength);
            Assert.Equal(0, text.Indent);
            Assert.Equal(0, text.LengthText);
        }

        [Fact]
        public void CTextStr_NullHandling_NeverThrowsNullReference()
        {
            var textNullCtor = new CTextStr(null);
            Assert.Equal(string.Empty, textNullCtor.RawString);

            textNullCtor.RawString = null!;
            Assert.Equal(string.Empty, textNullCtor.RawString);

            CTextStr? nullObj = null;
            Assert.Equal(string.Empty, (string)nullObj);
            Assert.True(nullObj == null);
            Assert.False(nullObj != null);
            Assert.False(textNullCtor == null);
            Assert.True(textNullCtor != null);

            var combined = nullObj + new CTextStr("abc");
            Assert.Equal("abc", combined.RawString);
        }

        [Fact]
        public void CTextStr_Indent_GetAndSet_WorksCorrectly()
        {
            var text = new CTextStr("		public int Value;");

            Assert.Equal(2, text.Indent);
            Assert.Equal(17 + 8, text.LengthText);

            text.Indent = 4;
            Assert.Equal("				public int Value;", text.RawString);
            Assert.Equal(4, text.Indent);

            text.Indent = 1;
            Assert.Equal("	public int Value;", text.RawString);
            Assert.Equal(1, text.Indent);

            // Отрицательный отступ обнуляется и не затрагивает текст
            text.Indent = -5;
            Assert.Equal("public int Value;", text.RawString);
            Assert.Equal(0, text.Indent);
        }

        [Fact]
        public void CTextStr_CharPropertiesAndIndexer_GetAndSet_ModifyInPlace()
        {
            var text = new CTextStr("abcdef");

            Assert.Equal('a', text.CharFirst);
            Assert.Equal('b', text.CharSecond);
            Assert.Equal('e', text.CharPenultimate);
            Assert.Equal('f', text.CharLast);

            text.CharFirst = 'A';
            text.CharSecond = 'B';
            text.CharPenultimate = 'E';
            text.CharLast = 'F';
            text[2] = 'C';

            Assert.Equal("ABCdEF", text.RawString);
        }

        [Fact]
        public void CTextStr_CharProperties_OutOfRange_ThrowsArgumentOutOfRangeException()
        {
            var empty = new CTextStr();
            Assert.Throws<ArgumentOutOfRangeException>(() => empty.CharFirst = 'a');

            var single = new CTextStr("a");
            Assert.Throws<ArgumentOutOfRangeException>(() => single.CharSecond = 'b');
            Assert.Throws<ArgumentOutOfRangeException>(() => single.CharPenultimate = 'b');
        }

        [Fact]
        public void CTextStr_SetLength_TruncatesAndPadsCorrectly()
        {
            var text = new CTextStr("Hello");

            // Удлинение последним символом
            text.SetLength(8);
            Assert.Equal("Helloooo", text.RawString);

            // Обрезка
            text.SetLength(4);
            Assert.Equal("Hell", text.RawString);

            // Удлинение указанным символом
            text.SetLength(7, '-');
            Assert.Equal("Hell---", text.RawString);

            // Удлинение пустой строки заполняет пробелами
            var empty = new CTextStr();
            empty.SetLength(3);
            Assert.Equal("   ", empty.RawString);

            // SetLengthAndLastChar
            var line = new CTextStr("//==");
            line.SetLengthAndLastChar(6, '>');
            Assert.Equal("//===>", line.RawString);

            Assert.Throws<ArgumentOutOfRangeException>(() => text.SetLength(-1));
        }

        [Fact]
        public void CTextStr_SetLengthWithTabs_HandlesNormalAndShortTargets()
        {
            // 2 таба = 8 визуальных символов + 4 символа "code" = 12
            var text = new CTextStr("		code");

            // Дополнение до визуальной длины 15 (2 таба = 8 + 7 символов контента)
            text.SetLengthWithTabs(15, '.');
            Assert.Equal("		code...", text.RawString);
            Assert.Equal(15, text.LengthText);

            // Обрезка внутри контента до 10 (2 таба = 8 + 2 символа "co")
            text.SetLengthWithTabs(10);
            Assert.Equal("		co", text.RawString);
            Assert.Equal(10, text.LengthText);

            // Обрезка меньше ширины самих табов (6 -> 1 таб и 2 пробела)
            text.SetLengthWithTabs(6);
            Assert.Equal("	  ", text.RawString);
            Assert.Equal(6, text.LengthText);
        }

        [Fact]
        public void CTextStr_EqualsAndCompareTo_FollowsOrdinalContracts()
        {
            var a = new CTextStr("abc");
            var b = new CTextStr("abc");
            var c = new CTextStr("abd");

            Assert.True(a.Equals(b));
            Assert.True(a.Equals("abc"));
            Assert.True(a.Equals((object)"abc"));
            Assert.True(a.Equals((object)b));
            Assert.False(a.Equals((object?)null));

            Assert.Equal(0, a.CompareTo(b));
            Assert.Equal(0, a.CompareTo("abc"));
            Assert.True(a.CompareTo(c) < 0);
            Assert.Equal(1, a.CompareTo((CTextStr?)null));
            Assert.Equal(1, a.CompareTo((string?)null));
        }
        #endregion

        #region CTextLine Tests
        [Fact]
        public void CTextLine_ConstructorsAndDuplicate_PreserveMetadata()
        {
            var padded = new CTextLine("//", '-', 6);
            Assert.Equal("//----", padded.RawString);

            var truncated = new CTextLine("abcdef", '-', 3);
            Assert.Equal("abc", truncated.RawString);

            var line = new CTextLine("test")
            {
                Label = "Header",
                Index = 5
            };

            var copy = line.Duplicate();
            Assert.Equal("test", copy.RawString);
            Assert.Equal("Header", copy.Label);
            Assert.Equal(5, copy.Index);
            Assert.Null(copy.Owned);
        }
        #endregion

        #region CTextList Tests
        [Fact]
        public void CTextList_ConstructorsAndAdd_SyncIndicesAndOwned()
        {
            var list = new CTextList(new[] { "line0", "line1", "line2" });

            Assert.Equal(3, list.Lines.Count);
            for (var i = 0; i < 3; i++)
            {
                Assert.Equal(i, list.Lines[i].Index);
                Assert.Same(list, list.Lines[i].Owned);
            }

            list.CurrentIndent = 2;
            var added = new CTextLine("indented");
            list.Add(added);

            Assert.Equal(3, added.Index);
            Assert.Same(list, added.Owned);
            Assert.Equal(2, added.Indent);
            Assert.Equal("		indented", added.RawString);
        }

        [Fact]
        public void CTextList_RemoveToLine_RemovesPrefixAndResyncsIndices()
        {
            var list = new CTextList(new[] { "header1", "header2", "namespace App", "body" });

            list.RemoveToLine("namespace");

            Assert.Equal(2, list.Lines.Count);
            Assert.Equal("namespace App", list.Lines[0].RawString);
            Assert.Equal(0, list.Lines[0].Index);
            Assert.Equal("body", list.Lines[1].RawString);
            Assert.Equal(1, list.Lines[1].Index);
        }

        [Fact]
        public void CTextList_ReplaceFirstAndReplaceAll_MatchesTrimmedLines()
        {
            var list = new CTextList(new[] { "	var x = 1;", "	var x = 1;", "	var y = 2;" });

            list.ReplaceFirst("var x = 1;", "	var x = 10;");
            Assert.Equal("	var x = 10;", list.Lines[0].RawString);
            Assert.Equal("	var x = 1;", list.Lines[1].RawString);

            list.ReplaceAll("var x = 1;", "	var x = 20;");
            Assert.Equal("	var x = 10;", list.Lines[0].RawString);
            Assert.Equal("	var x = 20;", list.Lines[1].RawString);
        }

        [Fact]
        public void CTextList_AddDotToComment_AddsDotWithoutCorruptingAttributeNames()
        {
            var list = new CTextList(new[]
            {
                "/// <summary>",
                "/// Описание класса",
                "/// </summary>",
                "/// <param name=\"value\">value</param>",
                "/// <returns>Результат</returns>"
            });

            list.AddDotToComment();

            Assert.Equal("/// Описание класса.", list.Lines[1].RawString);
            // Имя атрибута name="value" не должно измениться
            Assert.Equal("/// <param name=\"value\">value.</param>", list.Lines[3].RawString);
            Assert.Equal("/// <returns>Результат.</returns>", list.Lines[4].RawString);
        }

        [Fact]
        public void CTextList_RemoveEmptyBracesAndInsertNamespace_UpdatesStructureAndIndices()
        {
            var list = new CTextList(new[]
            {
                "using System;",
                "namespace Lotus.Core",
                "{",
                "    {",
                "    }",
                "}"
            });

            list.InsertEmptyLineBeforeNamespace("namespace");
            Assert.Equal(string.Empty, list.Lines[1].RawString);
            Assert.Equal("namespace Lotus.Core", list.Lines[2].RawString);

            list.RemoveEmptyBraces("namespace");
            Assert.Equal(6, list.Lines.Count);
            for (var i = 0; i < list.Lines.Count; i++)
            {
                Assert.Equal(i, list.Lines[i].Index);
                Assert.Same(list, list.Lines[i].Owned);
            }
        }

        [Fact]
        public void CTextList_SetLengthWithTabsOnlyDelimiters_ModifiesOnlyDelimiterLines()
        {
            var list = new CTextList(new[]
            {
                "\t//---------",
                "\tpublic void Foo() { }",
                "\t//========"
            });

            list.SetLengthWithTabsOnlyDelimiters(12);

            Assert.Equal(12, list.Lines[0].LengthText);
            Assert.Equal("\t//------", list.Lines[0].RawString);
            Assert.Equal("\tpublic void Foo() { }", list.Lines[1].RawString);
            Assert.Equal(12, list.Lines[2].LengthText);
            Assert.Equal("\t//======", list.Lines[2].RawString);
        }

        [Fact]
        public void CTextList_Save_WritesFileAndHandlesEmptyList()
        {
            var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);

            try
            {
                var filePath = Path.Combine(tempDir, "TestOutput.cs");
                var list = new CTextList(new[] { "line 1", "line 2" });
                list.Save(filePath);

                Assert.True(File.Exists(filePath));
                var content = File.ReadAllText(filePath);
                Assert.Equal($"line 1{Environment.NewLine}line 2", content);

                // Сохранение пустого списка не должно выбрасывать исключение
                var emptyFilePath = Path.Combine(tempDir, "EmptyOutput.cs");
                var emptyList = new CTextList();
                emptyList.Save(emptyFilePath);
                Assert.True(File.Exists(emptyFilePath));
                Assert.Equal(string.Empty, File.ReadAllText(emptyFilePath));
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
        }
        #endregion
    }
}
