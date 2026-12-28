using System;
using System.Threading.Tasks;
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
        }
        #endregion

        #region ToShortString Tests
        [Fact]
        public void ToShortString_HandlesStandardAndEdgeByteSizes()
        {
            Assert.Equal("0 B", 0.ToShortString());
            Assert.Equal("512 B", 512.ToShortString());
            Assert.Equal("1.5 KB", 1530.ToShortString());
            Assert.Equal("2.5 MB", 2_560_000.ToShortString());
            Assert.Equal("1.2 GB", 1_250_000_000.ToShortString());

            // Отрицательные числа и int.MinValue (без OverflowException)
            Assert.Equal("-500 B", (-500).ToShortString());
            Assert.Equal("-1.5 KB", (-1500).ToShortString());
            Assert.Equal("-2.1 GB", int.MinValue.ToShortString());

            // Большие значения long и двоичные префиксы
            Assert.Equal("1 KiB", 1024L.ToShortString(useBinaryUnits: true));
            Assert.Equal("1 MiB", (1024L * 1024L).ToShortString(useBinaryUnits: true));
            Assert.Equal("1 TiB", (1024L * 1024L * 1024L * 1024L).ToShortString(useBinaryUnits: true));
        }
        #endregion

        #region ToNormalizedString Tests
        [Fact]
        public void ToNormalizedString_FormatsNumbersAndSpecialValuesSafely()
        {
            Assert.Equal("0", 0f.ToNormalizedString());
            Assert.Equal("0", (-0.0f).ToNormalizedString());
            Assert.Equal("42", 42.0f.ToNormalizedString());
            Assert.Equal("-12.34", (-12.34f).ToNormalizedString());
            Assert.Equal("3.14159", 3.1415926f.ToNormalizedString());
            Assert.Equal("3.14", 3.1415926f.ToNormalizedString(maxDecimals: 2));

            // Особые значения IEEE 754 (не должны вешать поток)
            Assert.Equal("NaN", float.NaN.ToNormalizedString());
            Assert.Equal("Infinity", float.PositiveInfinity.ToNormalizedString());
            Assert.Equal("-Infinity", float.NegativeInfinity.ToNormalizedString());

            // Числа больше uint.MaxValue
            Assert.Equal("10000000000", 10_000_000_000f.ToNormalizedString());
        }

        [Fact]
        public async System.Threading.Tasks.Task ToNormalizedString_IsThreadSafeUnderParallelLoad()
        {
            await Parallel.ForEachAsync(System.Linq.Enumerable.Range(0, 1000), (i, _) =>
            {
                var val = i * 0.125f;
                var str = val.ToNormalizedString();
                Assert.False(string.IsNullOrEmpty(str));
                return ValueTask.CompletedTask;
            });
        }
        #endregion

        #region ToStringFormat Tests
        [Fact]
        public void ToStringFormat_FormatsTimeAndPercentagesAccurately()
        {
            // Формат T (MM:SS)
            Assert.Equal("00:00", 0f.ToStringFormat("T"));
            Assert.Equal("01:05", 65f.ToStringFormat("T"));
            Assert.Equal("-01:05", (-65f).ToStringFormat("T"));

            // Формат T1 (HH:MM:SS) — проверка граничного значения 3600
            Assert.Equal("00:59:59", 3599f.ToStringFormat("T1"));
            Assert.Equal("01:00:00", 3600f.ToStringFormat("T1"));
            Assert.Equal("01:01:05", 3665f.ToStringFormat("T1"));
            Assert.Equal("-01:01:05", (-3665f).ToStringFormat("T1"));

            // Проценты
            Assert.Equal("75%", 0.75f.ToStringFormat("P"));
            Assert.Equal("75.5%", 0.755f.ToStringFormat("P1"));
            Assert.Equal("75.55%", 0.7555f.ToStringFormat("P2"));

            // Стандартный формат с InvariantCulture
            Assert.Equal("12.3", 12.34f.ToStringFormat("F1"));
        }
        #endregion
    }
}
