using System.Threading.Tasks;
using Lotus.Core;
using Xunit;
using ThreadingTask = System.Threading.Tasks.Task;

namespace Lotus.Core.Formatters
{
    public class NumberFormatterTests
    {
        #region Int
        [Fact]
        public void ToShortString_HandlesStandardAndEdgeByteSizes()
        {
            Assert.Equal("0 B", XNumberFormatter.ToShortString(0));
            Assert.Equal("512 B", XNumberFormatter.ToShortString(512));
            Assert.Equal("1.5 KB", XNumberFormatter.ToShortString(1530));
            Assert.Equal("2.5 MB", XNumberFormatter.ToShortString(2_560_000));
            Assert.Equal("1.2 GB", XNumberFormatter.ToShortString(1_250_000_000));

            Assert.Equal("-500 B", XNumberFormatter.ToShortString(-500));
            Assert.Equal("-1.5 KB", XNumberFormatter.ToShortString(-1500));
            Assert.Equal("-2.1 GB", XNumberFormatter.ToShortString(int.MinValue));

            Assert.Equal("1 KiB", XNumberFormatter.ToShortString(1024L, useBinaryUnits: true));
            Assert.Equal("1 MiB", XNumberFormatter.ToShortString(1024L * 1024L, useBinaryUnits: true));
            Assert.Equal("1 TiB", XNumberFormatter.ToShortString(1024L * 1024L * 1024L * 1024L, useBinaryUnits: true));
        }
        #endregion

        #region Float
        [Fact]
        public void ToNormalizedString_Float_FormatsNumbersAndSpecialValuesSafely()
        {
            Assert.Equal("0", XNumberFormatter.ToNormalizedString(0f));
            Assert.Equal("0", XNumberFormatter.ToNormalizedString(-0.0f));
            Assert.Equal("42", XNumberFormatter.ToNormalizedString(42.0f));
            Assert.Equal("-12.34", XNumberFormatter.ToNormalizedString(-12.34f));
            Assert.Equal("3.14159", XNumberFormatter.ToNormalizedString(3.1415926f));
            Assert.Equal("3.14", XNumberFormatter.ToNormalizedString(3.1415926f, maxDecimals: 2));

            Assert.Equal("NaN", XNumberFormatter.ToNormalizedString(float.NaN));
            Assert.Equal("Infinity", XNumberFormatter.ToNormalizedString(float.PositiveInfinity));
            Assert.Equal("-Infinity", XNumberFormatter.ToNormalizedString(float.NegativeInfinity));

            Assert.Equal("10000000000", XNumberFormatter.ToNormalizedString(10_000_000_000f));
        }

        [Fact]
        public async ThreadingTask ToNormalizedString_Float_IsThreadSafeUnderParallelLoad()
        {
            await Parallel.ForEachAsync(System.Linq.Enumerable.Range(0, 1000), (i, _) =>
            {
                var val = i * 0.125f;
                var str = XNumberFormatter.ToNormalizedString(val);
                Assert.False(string.IsNullOrEmpty(str));
                return ValueTask.CompletedTask;
            });
        }

        [Fact]
        public void ToStringFormat_Float_FormatsTimeAndPercentagesAccurately()
        {
            Assert.Equal("00:00", XNumberFormatter.ToStringFormat(0f, XNumberFormatter.Time));
            Assert.Equal("01:05", XNumberFormatter.ToStringFormat(65f, XNumberFormatter.Time));
            Assert.Equal("-01:05", XNumberFormatter.ToStringFormat(-65f, XNumberFormatter.Time));

            Assert.Equal("00:59:59", XNumberFormatter.ToStringFormat(3599f, XNumberFormatter.TimeFull));
            Assert.Equal("01:00:00", XNumberFormatter.ToStringFormat(3600f, XNumberFormatter.TimeFull));
            Assert.Equal("01:01:05", XNumberFormatter.ToStringFormat(3665f, XNumberFormatter.TimeFull));
            Assert.Equal("-01:01:05", XNumberFormatter.ToStringFormat(-3665f, XNumberFormatter.TimeFull));

            Assert.Equal("75%", XNumberFormatter.ToStringFormat(0.75f, XNumberFormatter.Percent));
            Assert.Equal("75.5%", XNumberFormatter.ToStringFormat(0.755f, XNumberFormatter.Percent1));
            Assert.Equal("75.55%", XNumberFormatter.ToStringFormat(0.7555f, XNumberFormatter.Percent2));

            Assert.Equal("12.3", XNumberFormatter.ToStringFormat(12.34f, "F1"));
        }
        #endregion

        #region Double
        [Fact]
        public void ToNormalizedString_Double_FormatsNumbersAndSpecialValuesSafely()
        {
            Assert.Equal("0", XNumberFormatter.ToNormalizedString(0d));
            Assert.Equal("0", XNumberFormatter.ToNormalizedString(-0.0d));
            Assert.Equal("42", XNumberFormatter.ToNormalizedString(42.0d));
            Assert.Equal("-12.34", XNumberFormatter.ToNormalizedString(-12.34d));
            Assert.Equal("3.14159", XNumberFormatter.ToNormalizedString(3.1415926d));
            Assert.Equal("3.14", XNumberFormatter.ToNormalizedString(3.1415926d, maxDecimals: 2));

            Assert.Equal("NaN", XNumberFormatter.ToNormalizedString(double.NaN));
            Assert.Equal("Infinity", XNumberFormatter.ToNormalizedString(double.PositiveInfinity));
            Assert.Equal("-Infinity", XNumberFormatter.ToNormalizedString(double.NegativeInfinity));
        }

        [Fact]
        public void ToStringFormat_Double_FormatsTimeAndPercentagesAccurately()
        {
            Assert.Equal("00:00", XNumberFormatter.ToStringFormat(0d, XNumberFormatter.Time));
            Assert.Equal("01:05", XNumberFormatter.ToStringFormat(65d, XNumberFormatter.Time));
            Assert.Equal("-01:05", XNumberFormatter.ToStringFormat(-65d, XNumberFormatter.Time));

            Assert.Equal("01:00:00", XNumberFormatter.ToStringFormat(3600d, XNumberFormatter.TimeFull));
            Assert.Equal("75%", XNumberFormatter.ToStringFormat(0.75d, XNumberFormatter.Percent));
            Assert.Equal("75.5%", XNumberFormatter.ToStringFormat(0.755d, XNumberFormatter.Percent1));
            Assert.Equal("12.3", XNumberFormatter.ToStringFormat(12.34d, "F1"));
        }
        #endregion

        #region Const
        [Fact]
        public void FormatConstants_MatchExpectedCodes()
        {
            Assert.Equal("{0:c}", XNumberFormatter.Monetary);
            Assert.Equal("C", XNumberFormatter.Currency);
            Assert.Equal("P", XNumberFormatter.Percent);
            Assert.Equal("P1", XNumberFormatter.Percent1);
            Assert.Equal("P2", XNumberFormatter.Percent2);
            Assert.Equal("T", XNumberFormatter.Time);
            Assert.Equal("T1", XNumberFormatter.TimeFull);
        }
        #endregion
    }
}
