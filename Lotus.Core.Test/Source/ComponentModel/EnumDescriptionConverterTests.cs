using System.ComponentModel;
using System.Globalization;
using Lotus.Core;
using Xunit;

namespace Lotus.Core.ComponentModel
{
    public class EnumDescriptionConverterTests
    {
        private enum SampleEnum
        {
            [Description("Первый")]
            First = 1,

            Second = 2
        }

        [Fact]
        public void ConvertToString_UsesDescriptionOrName()
        {
            var converter = new EnumDescriptionConverter<SampleEnum>();

            Assert.Equal("Первый", converter.ConvertTo(null, CultureInfo.InvariantCulture, SampleEnum.First, typeof(string)));
            Assert.Equal(nameof(SampleEnum.Second), converter.ConvertTo(null, CultureInfo.InvariantCulture, SampleEnum.Second, typeof(string)));
        }

        [Fact]
        public void ConvertFromString_MatchesDescriptionAndName()
        {
            var converter = new EnumDescriptionConverter<SampleEnum>();

            Assert.Equal(SampleEnum.First, converter.ConvertFrom(null, CultureInfo.InvariantCulture, "Первый"));
            Assert.Equal(SampleEnum.Second, converter.ConvertFrom(null, CultureInfo.InvariantCulture, "second"));
        }
    }
}
