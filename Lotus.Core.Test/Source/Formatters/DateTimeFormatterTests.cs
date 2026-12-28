using System;
using Lotus.Core;
using Xunit;

namespace Lotus.Core.Formatters
{
    public class DateTimeFormatterTests
    {
        #region Const
        [Fact]
        public void FormatConstants_MatchExpectedPatterns()
        {
            Assert.Equal("dd.MM.yyyy", XDateTimeFormatter.DateDefault);
            Assert.Equal("MM/dd/yyyy", XDateTimeFormatter.DateHistory);
            Assert.Equal("yyyy-MM-dd", XDateTimeFormatter.DateIso);
            Assert.Equal("HH:mm", XDateTimeFormatter.TimeDefault);
            Assert.Equal("HH:mm:ss", XDateTimeFormatter.TimeFull);
            Assert.Equal("yyyy'y_'MM'm_'dd'd_'HH'h_'mm'm_'ss", XDateTimeFormatter.DateTimeFile);
            Assert.Equal("yy'_'MM'_'dd'@'HH'_'mm'_'ss", XDateTimeFormatter.DateTimeFileShort);
        }
        #endregion

        #region Date
        [Fact]
        public void ToDate_And_ToIsoDate_FormatDateAndDateOnly()
        {
            var dateTime = new DateTime(2026, 3, 7, 9, 5, 2);
            var date = new DateOnly(2026, 3, 7);

            Assert.Equal("07.03.2026", XDateTimeFormatter.ToDate(dateTime));
            Assert.Equal("07.03.2026", XDateTimeFormatter.ToDate(date));
            Assert.Equal("2026-03-07", XDateTimeFormatter.ToIsoDate(dateTime));
            Assert.Equal("2026-03-07", XDateTimeFormatter.ToIsoDate(date));
        }

        [Fact]
        public void ToStrDateUTC_ConvertsToUtcAndFormatsIsoDate()
        {
            var utc = new DateTime(2026, 12, 28, 10, 0, 0, DateTimeKind.Utc);
            Assert.Equal("2026-12-28", XDateTimeFormatter.ToStrDateUTC(utc));

            var unspecified = new DateTime(2026, 12, 28, 0, 15, 0, DateTimeKind.Unspecified);
            Assert.Equal("2026-12-28", XDateTimeFormatter.ToStrDateUTC(unspecified));

            var local = new DateTime(2026, 12, 28, 0, 15, 0, DateTimeKind.Local);
            var expectedUtcString = local.ToUniversalTime().ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            Assert.Equal(expectedUtcString, XDateTimeFormatter.ToStrDateUTC(local));
        }
        #endregion

        #region Time
        [Fact]
        public void ToTime_FormatsDefaultAndFull()
        {
            var dateTime = new DateTime(2026, 3, 7, 9, 5, 2);
            Assert.Equal("09:05", XDateTimeFormatter.ToTime(dateTime));
            Assert.Equal("09:05:02", XDateTimeFormatter.ToTimeFull(dateTime));
        }
        #endregion

        #region DateTime
        [Fact]
        public void ToStrDateTime_FormatsFileNames()
        {
            var dt = new DateTime(2026, 3, 7, 9, 5, 2);
            Assert.Equal("07.03.2026 09:05:02", XDateTimeFormatter.ToDateTime(dt));
            Assert.Equal("2026y_03m_07d_09h_05m_02", XDateTimeFormatter.ToStrDateTime(dt));
            Assert.Equal("26_03_07@09_05_02", XDateTimeFormatter.ToStrDateTimeShort(dt));

            var dt1995 = new DateTime(1995, 11, 25, 23, 59, 59);
            Assert.Equal("95_11_25@23_59_59", XDateTimeFormatter.ToStrDateTimeShort(dt1995));

            var dt2105 = new DateTime(2105, 1, 2, 3, 4, 5);
            Assert.Equal("05_01_02@03_04_05", XDateTimeFormatter.ToStrDateTimeShort(dt2105));
        }
        #endregion
    }
}
