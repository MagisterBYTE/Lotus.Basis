#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
#endif

namespace Lotus.Core.Text
{
    /// <summary>
    /// Статический класс для тестирования методов подсистемы текстовых данных базового ядра.
    /// </summary>
    public static class TextTests
    {
        /// <summary>
        /// Тестирование методов подсистемы текстовых данных.
        /// </summary>
        [Fact]
        public static void TestText()
        {
            CTextLine textLine = "1111";
            textLine += "222_" + "222";

            Assert.Equal("1111222_222", textLine.RawString);

            textLine.CharFirst = 'w';
            textLine.CharLast = 'w';

            Assert.Equal("w111222_22w", textLine.RawString);

            textLine.SetLength(4);
            Assert.Equal("w111", textLine.RawString);

            textLine = "w111222_22w";
            textLine.SetLength(14);
            Assert.Equal("w111222_22wwww", textLine.RawString);

            textLine = "===";
            textLine.SetLengthAndLastChar(8, ']');
            Assert.Equal("=======]", textLine.RawString);

            Assert.Equal(0, textLine.Indent);
            textLine = "===";
            textLine.Indent = 2;
            Assert.Equal(2, textLine.Indent);
            Assert.Equal("\t\t===", textLine.RawString);

            textLine.Indent = 1;
            Assert.Equal(1, textLine.Indent);
            Assert.Equal("\t===", textLine.RawString);

            textLine.Indent = 4;
            Assert.Equal(4, textLine.Indent);
            Assert.Equal("\t\t\t\t===", textLine.RawString);

            textLine.CharFirst = '4';
            Assert.Equal(0, textLine.Indent);
            Assert.Equal("4\t\t\t===", textLine.RawString);

            textLine.CharFirst = XCharHelper.Tab;
            textLine.CharSecond = '1';
            Assert.Equal(1, textLine.Indent);
            Assert.Equal("\t1\t\t===", textLine.RawString);

            textLine = "12345";
            Assert.Equal("12345", textLine.RawString);
        }
    }
}
