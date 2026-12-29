using System;

namespace Lotus.Core.Converters
{
    /// <summary>
    /// Тесты для <see cref="XStructConverter"/>.
    /// </summary>
    public class StructConverterTests
    {
        [Fact]
        public void Format_SingleComponents_UsesDefaultSeparator()
        {
            Assert.Equal("1.5;2.5", XStructConverter.Format(1.5f, 2.5f));
            Assert.Equal("1.5;2.5;3.5", XStructConverter.Format(1.5f, 2.5f, 3.5f));
            Assert.Equal("1.5;2.5;3.5;4.5", XStructConverter.Format(1.5f, 2.5f, 3.5f, 4.5f));
        }

        [Fact]
        public void Format_IntegerComponents_SupportsCommaSeparator()
        {
            Assert.Equal("1,2", XStructConverter.Format(1, 2, XStructConverter.CommaSeparator));
            Assert.Equal("1,2,3", XStructConverter.Format(1, 2, 3, XStructConverter.CommaSeparator));
            Assert.Equal("1,2,3,4", XStructConverter.Format(1, 2, 3, 4, XStructConverter.CommaSeparator));
        }

        [Fact]
        public void FormatNamed_WritesNameValuePairs()
        {
            Assert.Equal("x=1.5;y=2.5", XStructConverter.FormatNamed("x", 1.5f, "y", 2.5f));
            Assert.Equal("x=1;y=2;z=3", XStructConverter.FormatNamed("x", 1, "y", 2, "z", 3));
            Assert.Equal("a=1,b=2,c=3,d=4", XStructConverter.FormatNamed("a", 1, "b", 2, "c", 3, "d", 4, XStructConverter.CommaSeparator));
        }

        [Fact]
        public void Parse_CompactAndNamedFormats_ReturnsTuples()
        {
            var compact = XStructConverter.Parse3<float>("1.5; 2.5; 3.5");
            Assert.Equal(1.5f, compact.X);
            Assert.Equal(2.5f, compact.Y);
            Assert.Equal(3.5f, compact.Z);

            var named = XStructConverter.Parse4<float>("x=1.5; y=2.5; z=3.5; w=4.5");
            Assert.Equal(1.5f, named.X);
            Assert.Equal(2.5f, named.Y);
            Assert.Equal(3.5f, named.Z);
            Assert.Equal(4.5f, named.W);
        }

        [Fact]
        public void Parse_NamedOutOfOrder_MapsByComponentName()
        {
            var result = XStructConverter.Parse3<float>("z=3; x=1; y=2");
            Assert.Equal(1f, result.X);
            Assert.Equal(2f, result.Y);
            Assert.Equal(3f, result.Z);
        }

        [Fact]
        public void Parse_NamedWithSpacesAroundEquals_ReturnsTuple()
        {
            var result = XStructConverter.Parse2<float>("name1 = 1.5; name2 = 2.5");
            Assert.Equal(1.5f, result.X);
            Assert.Equal(2.5f, result.Y);
        }

        [Fact]
        public void Parse_CommaSeparatorAndSpaces_ReturnsTuple()
        {
            var result = XStructConverter.Parse2<double>("1.25, 2.5");
            Assert.Equal(1.25, result.X);
            Assert.Equal(2.5, result.Y);
        }

        [Fact]
        public void Parse_CommaDecimalWithSemicolon_ReturnsTuple()
        {
            var result = XStructConverter.Parse2<float>("1,5; 2,25");
            Assert.Equal(1.5f, result.X);
            Assert.Equal(2.25f, result.Y);
        }

        [Fact]
        public void Parse_IntegerCompactAndNamedFormats_ReturnsTuples()
        {
            var compact = XStructConverter.Parse3<int>("10; 20; 30");
            Assert.Equal(10, compact.X);
            Assert.Equal(20, compact.Y);
            Assert.Equal(30, compact.Z);

            var named = XStructConverter.Parse4<int>("a=1; b=2; c=3; d=4");
            Assert.Equal(1, named.X);
            Assert.Equal(2, named.Y);
            Assert.Equal(3, named.Z);
            Assert.Equal(4, named.W);
        }

        [Fact]
        public void Parse_IntegerNamedXyzw_MapsByComponentName()
        {
            var result = XStructConverter.Parse2<int>("y=8; x=4");
            Assert.Equal(4, result.X);
            Assert.Equal(8, result.Y);
        }

        [Fact]
        public void TryParse_InvalidText_ReturnsFalse()
        {
            Assert.False(XStructConverter.TryParse2<float>("1.5", out _));
            Assert.False(XStructConverter.TryParse3<float>("1;2;3;4", out _));
            Assert.False(XStructConverter.TryParse2<int>("a=1", out _));
            Assert.False(XStructConverter.TryParse4<double>(null, out _));
        }

        [Fact]
        public void Parse_InvalidText_ThrowsFormatException()
        {
            Assert.Throws<FormatException>(() => XStructConverter.Parse2<float>("bad"));
        }

        [Fact]
        public void ParseValues_FillsDestinationAndReturnsCount()
        {
            Span<float> values = stackalloc float[3];
            var count = XStructConverter.ParseValues("1;2;3".AsSpan(), values);
            Assert.Equal(3, count);
            Assert.Equal(1f, values[0]);
            Assert.Equal(2f, values[1]);
            Assert.Equal(3f, values[2]);
        }

        [Fact]
        public void TryFormat_WritesCompactSpan()
        {
            Span<char> buffer = stackalloc char[32];
            Assert.True(XStructConverter.TryFormat(buffer, out var written, stackalloc float[] { 1f, 2f, 3f }));
            Assert.Equal("1;2;3", buffer[..written].ToString());
        }

        [Fact]
        public void Format_InvalidSeparator_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => XStructConverter.Format(1f, 2f, '|'));
        }
    }
}
