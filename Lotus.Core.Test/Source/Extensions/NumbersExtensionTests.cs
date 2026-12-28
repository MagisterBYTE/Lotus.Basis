using Lotus.Core;
using Xunit;

namespace Lotus.Core.Extensions
{
    public class NumbersExtensionTests
    {
        #region Generic Math Tests
        [Fact]
        public void Between_WorksForVariousNumericTypes()
        {
            Assert.True(5.Between(1, 10));
            Assert.True(1.Between(1, 10));
            Assert.True(10.Between(1, 10));
            Assert.False(0.Between(1, 10));

            Assert.True(2.5f.Between(2.0f, 3.0f));
            Assert.False(3.1f.Between(2.0f, 3.0f));

            Assert.True(100L.Between(50L, 200L));
        }

        [Fact]
        public void Clamp_And_Remap_CalculateCorrectValues()
        {
            Assert.Equal(10, 25.Clamp(0, 10));
            Assert.Equal(0, (-5).Clamp(0, 10));
            Assert.Equal(5, 5.Clamp(0, 10));

            // 5 в диапазоне [0..10] -> 50 в диапазоне [0..100]
            Assert.Equal(50f, 5f.Remap(0f, 10f, 0f, 100f));
            // Обратный диапазон
            Assert.Equal(75f, 0.25f.Remap(0f, 1f, 100f, 0f));
            // Вырожденный исходный диапазон
            Assert.Equal(10f, 5f.Remap(2f, 2f, 10f, 20f));
        }

        [Fact]
        public void Approximately_ComparesFloatingPointNumbersWithEpsilon()
        {
            Assert.True((0.1f + 0.2f).Approximately(0.3f));
            Assert.False(0.31f.Approximately(0.3f));
            Assert.True(0.31f.Approximately(0.3f, 0.02f));

            Assert.True((0.1d + 0.2d).Approximately(0.3d));
            Assert.False(0.31d.Approximately(0.3d));
            Assert.True(0.31d.Approximately(0.3d, 0.02d));
            Assert.True(1.5d.Approximately(1.5d, 0d));
        }
        #endregion

        #region Flags Tests
        [Fact]
        public void IsFlagSet_RequiresAllBitsOfFlag()
        {
            const int read = 1;
            const int write = 2;
            const int execute = 4;
            var value = read | execute;

            Assert.True(value.IsFlagSet(read));
            Assert.True(value.IsFlagSet(execute));
            Assert.True(value.IsFlagSet(read | execute));
            Assert.False(value.IsFlagSet(write));
            Assert.False(value.IsFlagSet(read | write));
        }

        [Fact]
        public void HasAnyFlag_DetectsAnyIntersectingBit()
        {
            const int read = 1;
            const int write = 2;
            const int execute = 4;
            var value = read | execute;

            Assert.True(value.HasAnyFlag(read));
            Assert.True(value.HasAnyFlag(read | write));
            Assert.False(value.HasAnyFlag(write));
        }
        #endregion

        #region Formatter Wrappers
        [Fact]
        public void FormatterWrappers_DelegateToNumberFormatter()
        {
            Assert.Equal(XNumberFormatter.ToShortString(1530), 1530.ToShortString());
            Assert.Equal(XNumberFormatter.ToNormalizedString(3.1415926f), 3.1415926f.ToNormalizedString());
            Assert.Equal(XNumberFormatter.ToNormalizedString(3.1415926), 3.1415926.ToNormalizedString());
            Assert.Equal(XNumberFormatter.ToStringFormat(65f, XNumberFormatter.Time), 65f.ToStringFormat(XNumberFormatter.Time));
            Assert.Equal(XNumberFormatter.ToStringFormat(65d, XNumberFormatter.Time), 65d.ToStringFormat(XNumberFormatter.Time));
        }
        #endregion
    }
}
