using System;
using Lotus.Core;
using Xunit;

namespace Lotus.Core.Extensions
{
    public class DateTimeExtensionTests
    {
        #region Relative Days Tests
        [Fact]
        public void RelativeDays_ShiftDaysAndPreserveKindAndTime()
        {
            var baseDate = new DateTime(2026, 5, 15, 14, 30, 45, DateTimeKind.Utc);

            Assert.Equal(new DateTime(2026, 5, 13, 14, 30, 45, DateTimeKind.Utc), baseDate.TwoDaysAgo());
            Assert.Equal(DateTimeKind.Utc, baseDate.TwoDaysAgo().Kind);

            Assert.Equal(new DateTime(2026, 5, 14, 14, 30, 45, DateTimeKind.Utc), baseDate.Yesterday());
            Assert.Equal(new DateTime(2026, 5, 16, 14, 30, 45, DateTimeKind.Utc), baseDate.Tomorrow());

            DateTime afterTomorrow = baseDate.DayAfterTomorrow();
            Assert.Equal(new DateTime(2026, 5, 17, 14, 30, 45, DateTimeKind.Utc), afterTomorrow);
            Assert.Equal(DateTimeKind.Utc, afterTomorrow.Kind);
        }
        #endregion

        #region Period Boundaries Tests
        [Fact]
        public void StartOfDay_And_EndOfDay_ReturnExactBoundaries()
        {
            var dt = new DateTime(2026, 8, 20, 15, 42, 11, DateTimeKind.Local);

            var start = dt.StartOfDay();
            Assert.Equal(new DateTime(2026, 8, 20, 0, 0, 0, DateTimeKind.Local), start);
            Assert.Equal(DateTimeKind.Local, start.Kind);

            var end = dt.EndOfDay();
            Assert.Equal(new DateTime(2026, 8, 21, 0, 0, 0, DateTimeKind.Local).AddTicks(-1), end);
            Assert.Equal(DateTimeKind.Local, end.Kind);
        }

        [Fact]
        public void StartOfMonth_And_EndOfMonth_HandleLeapYears()
        {
            // Високосный 2024 год
            var leapFeb = new DateTime(2024, 2, 18, 12, 0, 0, DateTimeKind.Utc);
            Assert.Equal(new DateTime(2024, 2, 1, 0, 0, 0, DateTimeKind.Utc), leapFeb.StartOfMonth());
            Assert.Equal(new DateTime(2024, 3, 1, 0, 0, 0, DateTimeKind.Utc).AddTicks(-1), leapFeb.EndOfMonth());

            // Невисокосный 2026 год
            var nonLeapFeb = new DateTime(2026, 2, 18, 12, 0, 0, DateTimeKind.Utc);
            Assert.Equal(new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc).AddTicks(-1), nonLeapFeb.EndOfMonth());
        }

        [Fact]
        public void StartOfWeek_RespectsFirstDayOfWeek()
        {
            // Среда, 20 мая 2026
            var wednesday = new DateTime(2026, 5, 20, 18, 15, 0, DateTimeKind.Utc);

            // Понедельник — 18 мая 2026
            Assert.Equal(new DateTime(2026, 5, 18, 0, 0, 0, DateTimeKind.Utc), wednesday.StartOfWeek(DayOfWeek.Monday));

            // Воскресенье — 17 мая 2026
            Assert.Equal(new DateTime(2026, 5, 17, 0, 0, 0, DateTimeKind.Utc), wednesday.StartOfWeek(DayOfWeek.Sunday));
        }
        #endregion

        #region Interpolation & Checks Tests
        [Fact]
        public void GetInterpolatedDate_InterpolatesAndClampsAccurately()
        {
            var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var end = new DateTime(2026, 1, 11, 0, 0, 0, DateTimeKind.Utc);

            Assert.Equal(start, start.GetInterpolatedDate(end, 0.0));
            Assert.Equal(new DateTime(2026, 1, 6, 0, 0, 0, DateTimeKind.Utc), start.GetInterpolatedDate(end, 0.5));
            Assert.Equal(end, start.GetInterpolatedDate(end, 1.0));

            // Без clamp экстраполирует за границы
            Assert.Equal(new DateTime(2026, 1, 16, 0, 0, 0, DateTimeKind.Utc), start.GetInterpolatedDate(end, 1.5, clamp: false));

            // С clamp ограничивает диапазоном [0..1]
            Assert.Equal(start, start.GetInterpolatedDate(end, -0.5, clamp: true));
            Assert.Equal(end, start.GetInterpolatedDate(end, 1.5, clamp: true));
        }

        [Fact]
        public void IsBetween_HandlesInclusiveExclusiveAndReversedBounds()
        {
            var start = new DateTime(2026, 5, 10);
            var end = new DateTime(2026, 5, 20);
            var inside = new DateTime(2026, 5, 15);

            Assert.True(inside.IsBetween(start, end));
            Assert.True(inside.IsBetween(end, start)); // Перевёрнутые границы
            Assert.True(start.IsBetween(start, end, inclusive: true));
            Assert.False(start.IsBetween(start, end, inclusive: false));
        }

        [Fact]
        public void CheckDateRangeInRange_DetectsOverlapAndOpenEndedRange()
        {
            var beginRange = new DateTime(2026, 5, 10);
            var endRange = new DateTime(2026, 5, 20);

            Assert.True(new DateTime(2026, 5, 1).CheckDateRangeInRange(new DateTime(2026, 5, 12), beginRange, endRange));
            Assert.True(new DateTime(2026, 5, 15).CheckDateRangeInRange(null, beginRange, endRange));
            Assert.False(new DateTime(2026, 5, 21).CheckDateRangeInRange(null, beginRange, endRange));
            Assert.False(new DateTime(2026, 5, 1).CheckDateRangeInRange(new DateTime(2026, 5, 9), beginRange, endRange));

            var beginDate = new DateOnly(2026, 5, 10);
            var endDate = new DateOnly(2026, 5, 20);
            Assert.True(new DateOnly(2026, 5, 18).CheckDateRangeInRange(new DateOnly(2026, 5, 25), beginDate, endDate));
            Assert.False(new DateOnly(2026, 5, 1).CheckDateRangeInRange(new DateOnly(2026, 5, 9), beginDate, endDate));
        }

        [Fact]
        public void IsWeekend_DetectsSaturdayAndSunday()
        {
            Assert.False(new DateTime(2026, 5, 15).IsWeekend()); // Пятница
            Assert.True(new DateTime(2026, 5, 16).IsWeekend());  // Суббота
            Assert.True(new DateTime(2026, 5, 17).IsWeekend());  // Воскресенье
            Assert.False(new DateTime(2026, 5, 18).IsWeekend()); // Понедельник
        }
        #endregion

        #region Unix Timestamp Tests
        [Fact]
        public void ToUnixTimeSecondsAndMilliseconds_ReturnExpectedTimestamps()
        {
            var epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            Assert.Equal(0L, epoch.ToUnixTimeSeconds());
            Assert.Equal(0L, epoch.ToUnixTimeMilliseconds());

            var sample = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            Assert.Equal(1767225600L, sample.ToUnixTimeSeconds());
            Assert.Equal(1767225600000L, sample.ToUnixTimeMilliseconds());

            var unspecified = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
            Assert.Equal(sample.ToUnixTimeSeconds(), unspecified.ToUnixTimeSeconds());
            Assert.Equal(DateTimeKind.Utc, unspecified.AsUtc().Kind);
        }
        #endregion

        #region Formatting Tests
        [Fact]
        public void FormatterWrappers_DelegateToDateTimeFormatter()
        {
            var dt = new DateTime(2026, 3, 7, 9, 5, 2, DateTimeKind.Utc);
            Assert.Equal(XDateTimeFormatter.ToStrDateUTC(dt), dt.ToStrDateUTC());
            Assert.Equal(XDateTimeFormatter.ToStrDateTime(dt), dt.ToStrDateTime());
            Assert.Equal(XDateTimeFormatter.ToStrDateTimeShort(dt), dt.ToStrDateTimeShort());
        }
        #endregion
    }
}
