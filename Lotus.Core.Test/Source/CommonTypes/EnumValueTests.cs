using System.ComponentModel;
using Lotus.Core;
using Xunit;

namespace Lotus.Core.CommonTypes
{
    public class EnumValueTests
    {
        private enum SampleEnum
        {
            [Description("Первый")]
            First = 1,

            Second = 2
        }

        [Fact]
        public void Constructor_UsesDescriptionOrName()
        {
            var withDescription = new EnumValue<SampleEnum>(SampleEnum.First);
            var withoutDescription = new EnumValue<SampleEnum>(SampleEnum.Second);

            Assert.Equal(SampleEnum.First, withDescription.Value);
            Assert.Equal("Первый", withDescription.Text);
            Assert.Equal(nameof(SampleEnum.Second), withoutDescription.Text);
        }

        [Fact]
        public void GetEnumValuesByDescription_ReturnsCachedList()
        {
            var first = EnumValue<SampleEnum>.GetEnumValuesByDescription();
            var second = EnumValue<SampleEnum>.GetEnumValuesByDescription();

            Assert.Same(first, second);
            Assert.Equal(2, first.Count);
            Assert.Equal("Первый", first[0].Text);
            Assert.Equal(SampleEnum.Second, first[1].Value);
        }
    }
}
