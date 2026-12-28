using System;
using System.Collections.Generic;
using System.IO;

namespace Lotus.Core.Extensions
{
    public class BinaryStreamExtensionTests
    {
        private enum ByteEnum : byte
        {
            A = 1,
            B = 42,
            C = 255
        }

        private enum LongEnum : long
        {
            First = 100_000_000_000L,
            Second = -900_000_000_000L
        }

        private static T RoundTrip<T>(Action<BinaryWriter> writeAction, Func<BinaryReader, T> readFunc)
        {
            using var ms = new MemoryStream();
            using (var writer = new BinaryWriter(ms, System.Text.Encoding.UTF8, leaveOpen: true))
            {
                writeAction(writer);
            }

            ms.Position = 0;
            using var reader = new BinaryReader(ms, System.Text.Encoding.UTF8, leaveOpen: true);
            return readFunc(reader);
        }

        #region Single Value Tests
        [Fact]
        public void DateTime_RoundTrip_PreservesTicksAndDateTimeKind()
        {
            var utc = new DateTime(2026, 12, 28, 10, 30, 45, DateTimeKind.Utc);
            var local = new DateTime(2026, 12, 28, 13, 30, 45, DateTimeKind.Local);
            var unspec = new DateTime(2026, 12, 28, 10, 30, 45, DateTimeKind.Unspecified);

            var readUtc = RoundTrip(w => w.Write(utc), r => r.ReadDateTime());
            var readLocal = RoundTrip(w => w.Write(local), r => r.ReadDateTime());
            var readUnspec = RoundTrip(w => w.Write(unspec), r => r.ReadDateTime());

            Assert.Equal(utc, readUtc);
            Assert.Equal(DateTimeKind.Utc, readUtc.Kind);

            Assert.Equal(local, readLocal);
            Assert.Equal(DateTimeKind.Local, readLocal.Kind);

            Assert.Equal(unspec, readUnspec);
            Assert.Equal(DateTimeKind.Unspecified, readUnspec.Kind);
        }

        [Fact]
        public void Guid_TimeSpan_DateTimeOffset_RoundTrip_Accurately()
        {
            var guid = Guid.NewGuid();
            var span = TimeSpan.FromMinutes(123.45);
            var dto = new DateTimeOffset(2026, 12, 28, 15, 0, 0, TimeSpan.FromHours(3));

            Assert.Equal(guid, RoundTrip(w => w.Write(guid), r => r.ReadGuid()));
            Assert.Equal(span, RoundTrip(w => w.Write(span), r => r.ReadTimeSpan()));
            Assert.Equal(dto, RoundTrip(w => w.Write(dto), r => r.ReadDateTimeOffset()));
        }
        #endregion

        #region Collections & Primitives Tests
        [Fact]
        public void Integers_Floats_Doubles_RoundTrip_WorkForArraysAndLists()
        {
            var ints = new List<int> { -10, 0, 42, int.MaxValue, int.MinValue };
            var floats = new[] { -1.5f, 0f, 3.14159f };
            var doubles = new List<double> { Math.PI, Math.E, -123456.789 };

            Assert.Equal(ints, RoundTrip(w => w.Write(ints), r => r.ReadIntegers(ints.Count)));
            Assert.Equal(floats, RoundTrip(w => w.Write(floats), r => r.ReadFloats(floats.Length)));
            Assert.Equal(doubles, RoundTrip(w => w.Write(doubles), r => r.ReadDoubles(doubles.Count)));
        }

        [Fact]
        public void Decimal_RoundTrip_DoesNotThrowBufferBlockCopyException()
        {
            // В оригинале ReadPrimitives<decimal> падал с ArgumentException в Buffer.BlockCopy
            var decimals = new[] { 0m, 12345.6789m, -999999999999.123456m, decimal.MaxValue };
            var read = RoundTrip(w => w.Write<decimal>(decimals), r => r.ReadPrimitives<decimal>(decimals.Length));

            Assert.Equal(decimals, read);
        }

        [Fact]
        public void EnumsOfVariousUnderlyingSizes_RoundTrip_WithoutInvalidCastException()
        {
            var byteEnums = new[] { ByteEnum.A, ByteEnum.B, ByteEnum.C };
            var readByteEnums = RoundTrip(w => w.Write<ByteEnum>(byteEnums), r => r.ReadPrimitives<ByteEnum>(byteEnums.Length));
            Assert.Equal(byteEnums, readByteEnums);

            var longEnums = new[] { LongEnum.First, LongEnum.Second };
            var readLongEnums = RoundTrip(w => w.Write<LongEnum>(longEnums), r => r.ReadPrimitives<LongEnum>(longEnums.Length));
            Assert.Equal(longEnums, readLongEnums);
        }

        [Fact]
        public void Strings_WithNulls_And_Guids_RoundTrip_ViaReadPrimitives()
        {
            var strings = new string?[] { "Hello", null, "", "Мир" };
            var readStrings = RoundTrip(w => w.Write<string?>(strings), r => r.ReadPrimitives<string?>(strings.Length));
            Assert.Equal(strings, readStrings);

            var guids = new[] { Guid.NewGuid(), Guid.Empty, Guid.NewGuid() };
            var readGuids = RoundTrip(w => w.Write<Guid>(guids), r => r.ReadPrimitives<Guid>(guids.Length));
            Assert.Equal(guids, readGuids);
        }

        [Fact]
        public void TruncatedStream_ThrowsEndOfStreamException_InsteadOfSilentPartialRead()
        {
            using var ms = new MemoryStream();
            using (var writer = new BinaryWriter(ms, System.Text.Encoding.UTF8, leaveOpen: true))
            {
                // Записываем только 2 числа (8 байт)
                writer.Write(new[] { 1, 2 });
            }

            ms.Position = 0;
            using var reader = new BinaryReader(ms);

            // Пытаемся прочитать 5 чисел (20 байт) — должно выброситься EndOfStreamException
            Assert.Throws<EndOfStreamException>(() => reader.ReadIntegers(5));
        }

        [Fact]
        public void WriteWithCount_And_ReadArrayWithCount_HandleNullEmptyAndPopulatedLists()
        {
            Assert.Null(RoundTrip(w => w.WriteWithCount<int>(null), r => r.ReadArrayWithCount<int>()));
            Assert.Empty(RoundTrip(w => w.WriteWithCount(Array.Empty<int>()), r => r.ReadArrayWithCount<int>())!);

            var data = new List<double> { 1.1, 2.2, 3.3 };
            var read = RoundTrip(w => w.WriteWithCount(data), r => r.ReadArrayWithCount<double>());
            Assert.Equal(data, read);
        }
        #endregion
    }
}
