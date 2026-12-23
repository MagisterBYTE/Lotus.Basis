using System;

namespace Lotus.Core.Utilities
{
    /// <summary>
    /// Граничные случаи упаковки: полная ширина поля, отрицательные значения и квантование float/double.
    /// </summary>
    public class PackedBoundaryTests
    {
        #region Integer 32-bit
        [Fact]
        public void PackUInt_WithBitCount32_ShouldRoundtripFullRange()
        {
            uint packed = 0;

            XPacked.PackUInt(ref packed, 0, 32, uint.MaxValue);
            Assert.Equal(uint.MaxValue, packed);
            Assert.Equal(uint.MaxValue, XPacked.UnpackUInt(packed, 0, 32));

            XPacked.PackUInt(ref packed, 0, 32, 0u);
            Assert.Equal(0u, XPacked.UnpackUInt(packed, 0, 32));

            XPacked.PackUInt(ref packed, 0, 32, 0x80000000u);
            Assert.Equal(0x80000000u, XPacked.UnpackUInt(packed, 0, 32));
        }

        [Fact]
        public void PackInteger_WithBitCount32_ShouldRoundtripMinMaxAndMinusOne()
        {
            int packed = 0;

            XPacked.PackInteger(ref packed, 0, 32, int.MaxValue);
            Assert.Equal(int.MaxValue, packed);
            Assert.Equal(int.MaxValue, XPacked.UnpackInteger(packed, 0, 32));
            Assert.Equal(int.MaxValue, XPacked.UnpackSignedInteger(packed, 0, 32));

            XPacked.PackInteger(ref packed, 0, 32, int.MinValue);
            Assert.Equal(int.MinValue, packed);
            Assert.Equal(int.MinValue, XPacked.UnpackInteger(packed, 0, 32));
            Assert.Equal(int.MinValue, XPacked.UnpackSignedInteger(packed, 0, 32));

            XPacked.PackInteger(ref packed, 0, 32, -1);
            Assert.Equal(-1, packed);
            Assert.Equal(-1, XPacked.UnpackInteger(packed, 0, 32));
            Assert.Equal(-1, XPacked.UnpackSignedInteger(packed, 0, 32));
        }

        [Fact]
        public void PackInteger_NegativeValue_ShouldKeepLowBitsAndSignExtend()
        {
            int packed = 0;
            const int bitStart = 4;
            const int bitCount = 8;

            XPacked.PackInteger(ref packed, bitStart, bitCount, -1);
            Assert.Equal(0xFF, XPacked.UnpackInteger(packed, bitStart, bitCount));
            Assert.Equal(-1, XPacked.UnpackSignedInteger(packed, bitStart, bitCount));

            XPacked.PackInteger(ref packed, bitStart, bitCount, -5);
            Assert.Equal(0xFB, XPacked.UnpackInteger(packed, bitStart, bitCount));
            Assert.Equal(-5, XPacked.UnpackSignedInteger(packed, bitStart, bitCount));

            XPacked.PackInteger(ref packed, bitStart, bitCount, -128);
            Assert.Equal(0x80, XPacked.UnpackInteger(packed, bitStart, bitCount));
            Assert.Equal(-128, XPacked.UnpackSignedInteger(packed, bitStart, bitCount));
        }

        [Fact]
        public void PackInteger_ShouldPreserveNeighborBits()
        {
            int packed = unchecked((int)0xFFFFFFFF);

            XPacked.PackInteger(ref packed, 8, 8, 0);

            Assert.Equal(unchecked((int)0xFFFF00FF), packed);
            Assert.Equal(0, XPacked.UnpackInteger(packed, 8, 8));
            Assert.Equal(0xFF, XPacked.UnpackInteger(packed, 0, 8));
            Assert.Equal(0xFFFF, XPacked.UnpackInteger(packed, 16, 16));
        }

        [Fact]
        public void PackInteger_LastBit_ShouldRoundtrip()
        {
            int packed = 0;

            XPacked.PackInteger(ref packed, 31, 1, 1);

            Assert.Equal(int.MinValue, packed);
            Assert.Equal(1, XPacked.UnpackInteger(packed, 31, 1));
            Assert.Equal(-1, XPacked.UnpackSignedInteger(packed, 31, 1));
        }

        [Fact]
        public void PackUInt_ShouldTruncateBitsAboveBitCount()
        {
            uint packed = 0;

            XPacked.PackUInt(ref packed, 0, 8, 0x1FFu);

            Assert.Equal(0xFFu, XPacked.UnpackUInt(packed, 0, 8));
        }
        #endregion

        #region Long 64-bit
        [Fact]
        public void PackULong_WithBitCount64_ShouldRoundtripFullRange()
        {
            ulong packed = 0;

            XPacked.PackULong(ref packed, 0, 64, ulong.MaxValue);
            Assert.Equal(ulong.MaxValue, packed);
            Assert.Equal(ulong.MaxValue, XPacked.UnpackULong(packed, 0, 64));

            XPacked.PackULong(ref packed, 0, 64, 0UL);
            Assert.Equal(0UL, XPacked.UnpackULong(packed, 0, 64));

            XPacked.PackULong(ref packed, 0, 64, 0x8000000000000000UL);
            Assert.Equal(0x8000000000000000UL, XPacked.UnpackULong(packed, 0, 64));
        }

        [Fact]
        public void PackLong_WithBitCount64_ShouldRoundtripMinMaxAndMinusOne()
        {
            long packed = 0;

            XPacked.PackLong(ref packed, 0, 64, long.MaxValue);
            Assert.Equal(long.MaxValue, packed);
            Assert.Equal(long.MaxValue, XPacked.UnpackLong(packed, 0, 64));
            Assert.Equal(long.MaxValue, XPacked.UnpackSignedLong(packed, 0, 64));

            XPacked.PackLong(ref packed, 0, 64, long.MinValue);
            Assert.Equal(long.MinValue, packed);
            Assert.Equal(long.MinValue, XPacked.UnpackLong(packed, 0, 64));
            Assert.Equal(long.MinValue, XPacked.UnpackSignedLong(packed, 0, 64));

            XPacked.PackLong(ref packed, 0, 64, -1L);
            Assert.Equal(-1L, packed);
            Assert.Equal(-1L, XPacked.UnpackLong(packed, 0, 64));
            Assert.Equal(-1L, XPacked.UnpackSignedLong(packed, 0, 64));
        }

        [Fact]
        public void PackLong_NegativeValue_ShouldKeepLowBitsAndSignExtend()
        {
            long packed = 0;
            const int bitStart = 12;
            const int bitCount = 8;

            XPacked.PackLong(ref packed, bitStart, bitCount, -1L);
            Assert.Equal(0xFF, XPacked.UnpackLong(packed, bitStart, bitCount));
            Assert.Equal(-1L, XPacked.UnpackSignedLong(packed, bitStart, bitCount));

            XPacked.PackLong(ref packed, bitStart, bitCount, -5L);
            Assert.Equal(0xFB, XPacked.UnpackLong(packed, bitStart, bitCount));
            Assert.Equal(-5L, XPacked.UnpackSignedLong(packed, bitStart, bitCount));

            XPacked.PackLong(ref packed, bitStart, bitCount, -128L);
            Assert.Equal(0x80, XPacked.UnpackLong(packed, bitStart, bitCount));
            Assert.Equal(-128L, XPacked.UnpackSignedLong(packed, bitStart, bitCount));
        }

        [Fact]
        public void PackLong_ShouldPreserveNeighborBits()
        {
            long packed = -1L;

            XPacked.PackLong(ref packed, 16, 16, 0L);

            Assert.Equal(unchecked((long)0xFFFFFFFF0000FFFFUL), packed);
            Assert.Equal(0L, XPacked.UnpackLong(packed, 16, 16));
            Assert.Equal(0xFFFFL, XPacked.UnpackLong(packed, 0, 16));
            Assert.Equal(0xFFFFFFFFL, XPacked.UnpackLong(packed, 32, 32));
        }

        [Fact]
        public void PackLong_LastBit_ShouldRoundtrip()
        {
            long packed = 0;

            XPacked.PackLong(ref packed, 63, 1, 1L);

            Assert.Equal(long.MinValue, packed);
            Assert.Equal(1L, XPacked.UnpackLong(packed, 63, 1));
            Assert.Equal(-1L, XPacked.UnpackSignedLong(packed, 63, 1));
        }

        [Fact]
        public void PackULong_ShouldTruncateBitsAboveBitCount()
        {
            ulong packed = 0;

            XPacked.PackULong(ref packed, 0, 8, 0x1FFUL);

            Assert.Equal(0xFFUL, XPacked.UnpackULong(packed, 0, 8));
        }
        #endregion

        #region Boolean boundary bits
        [Fact]
        public void PackBoolean_Int_LastBit_ShouldRoundtrip()
        {
            int packed = 0;

            XPacked.PackBoolean(ref packed, 31, true);
            Assert.Equal(int.MinValue, packed);
            Assert.True(XPacked.UnpackBoolean(packed, 31));

            XPacked.PackBoolean(ref packed, 31, false);
            Assert.Equal(0, packed);
            Assert.False(XPacked.UnpackBoolean(packed, 31));
        }

        [Fact]
        public void PackBoolean_Long_LastBit_ShouldRoundtrip()
        {
            long packed = 0;

            XPacked.PackBoolean(ref packed, 63, true);
            Assert.Equal(long.MinValue, packed);
            Assert.True(XPacked.UnpackBoolean(packed, 63));

            XPacked.PackBoolean(ref packed, 63, false);
            Assert.Equal(0L, packed);
            Assert.False(XPacked.UnpackBoolean(packed, 63));
        }
        #endregion

        #region Float quantization
        [Fact]
        public void PackFloat_IntPack_ShouldRoundtripRangeBounds()
        {
            int packed = 0;
            const float min = -10f;
            const float max = 10f;
            const int bitCount = 8;

            XPacked.PackFloat(ref packed, 0, bitCount, min, min, max);
            Assert.Equal(min, XPacked.UnpackFloat(packed, 0, bitCount, min, max));

            XPacked.PackFloat(ref packed, 0, bitCount, max, min, max);
            Assert.Equal(max, XPacked.UnpackFloat(packed, 0, bitCount, min, max));
        }

        [Fact]
        public void PackFloat_IntPack_ShouldClampOutOfRangeValues()
        {
            int packed = 0;
            const float min = 0f;
            const float max = 1f;
            const int bitCount = 8;

            XPacked.PackFloat(ref packed, 0, bitCount, -5f, min, max);
            Assert.Equal(min, XPacked.UnpackFloat(packed, 0, bitCount, min, max));

            XPacked.PackFloat(ref packed, 0, bitCount, 5f, min, max);
            Assert.Equal(max, XPacked.UnpackFloat(packed, 0, bitCount, min, max));
        }

        [Fact]
        public void PackFloat_IntPack_MidValue_ShouldStayWithinOneQuantum()
        {
            int packed = 0;
            const float min = -1f;
            const float max = 1f;
            const int bitCount = 10;
            const float value = 0.25f;

            XPacked.PackFloat(ref packed, 4, bitCount, value, min, max);
            var unpacked = XPacked.UnpackFloat(packed, 4, bitCount, min, max);

            AssertWithinQuantum(value, unpacked, min, max, bitCount);
        }

        [Fact]
        public void PackFloat_IntPack_BitCount1And31_ShouldRoundtripBounds()
        {
            int packed = 0;
            const float min = -2f;
            const float max = 2f;

            XPacked.PackFloat(ref packed, 0, 1, min, min, max);
            Assert.Equal(min, XPacked.UnpackFloat(packed, 0, 1, min, max));

            XPacked.PackFloat(ref packed, 0, 1, max, min, max);
            Assert.Equal(max, XPacked.UnpackFloat(packed, 0, 1, min, max));

            packed = 0;
            XPacked.PackFloat(ref packed, 0, 31, 0.5f, min, max);
            AssertWithinQuantum(0.5f, XPacked.UnpackFloat(packed, 0, 31, min, max), min, max, 31);
        }

        [Fact]
        public void PackFloat_IntPack_ShouldPreserveNeighborBits()
        {
            int packed = 0;
            XPacked.PackBoolean(ref packed, 0, true);
            XPacked.PackBoolean(ref packed, 31, true);

            XPacked.PackFloat(ref packed, 8, 8, 0.5f, 0f, 1f);

            Assert.True(XPacked.UnpackBoolean(packed, 0));
            Assert.True(XPacked.UnpackBoolean(packed, 31));
            AssertWithinQuantum(0.5f, XPacked.UnpackFloat(packed, 8, 8, 0f, 1f), 0f, 1f, 8);
        }

        [Fact]
        public void PackFloat_LongPack_ShouldRoundtripNegativeRangeAndClamp()
        {
            long packed = 0;
            const float min = -100f;
            const float max = 50f;
            const int bitCount = 12;

            XPacked.PackFloat(ref packed, 8, bitCount, min, min, max);
            Assert.Equal(min, XPacked.UnpackFloat(packed, 8, bitCount, min, max));

            XPacked.PackFloat(ref packed, 8, bitCount, max, min, max);
            Assert.Equal(max, XPacked.UnpackFloat(packed, 8, bitCount, min, max));

            XPacked.PackFloat(ref packed, 8, bitCount, -20f, min, max);
            AssertWithinQuantum(-20f, XPacked.UnpackFloat(packed, 8, bitCount, min, max), min, max, bitCount);

            XPacked.PackFloat(ref packed, 8, bitCount, -1000f, min, max);
            Assert.Equal(min, XPacked.UnpackFloat(packed, 8, bitCount, min, max));

            XPacked.PackFloat(ref packed, 8, bitCount, 1000f, min, max);
            Assert.Equal(max, XPacked.UnpackFloat(packed, 8, bitCount, min, max));
        }

        [Fact]
        public void PackFloat_LongPack_BitCount31_ShouldStayWithinOneQuantum()
        {
            long packed = 0;
            const float min = -1f;
            const float max = 1f;

            XPacked.PackFloat(ref packed, 16, 31, -0.3f, min, max);
            AssertWithinQuantum(-0.3f, XPacked.UnpackFloat(packed, 16, 31, min, max), min, max, 31);
        }
        #endregion

        #region Double quantization
        [Fact]
        public void PackDouble_ShouldRoundtripRangeBounds()
        {
            long packed = 0;
            const double min = -10.0;
            const double max = 10.0;
            const int bitCount = 16;

            XPacked.PackDouble(ref packed, 0, bitCount, min, min, max);
            Assert.Equal(min, XPacked.UnpackDouble(packed, 0, bitCount, min, max));

            XPacked.PackDouble(ref packed, 0, bitCount, max, min, max);
            Assert.Equal(max, XPacked.UnpackDouble(packed, 0, bitCount, min, max));
        }

        [Fact]
        public void PackDouble_ShouldClampOutOfRangeValues()
        {
            long packed = 0;
            const double min = -1.0;
            const double max = 1.0;
            const int bitCount = 12;

            XPacked.PackDouble(ref packed, 0, bitCount, -8.0, min, max);
            Assert.Equal(min, XPacked.UnpackDouble(packed, 0, bitCount, min, max));

            XPacked.PackDouble(ref packed, 0, bitCount, 8.0, min, max);
            Assert.Equal(max, XPacked.UnpackDouble(packed, 0, bitCount, min, max));
        }

        [Fact]
        public void PackDouble_MidValue_ShouldStayWithinOneQuantum()
        {
            long packed = 0;
            const double min = -5.0;
            const double max = 5.0;
            const int bitCount = 20;
            const double value = -1.25;

            XPacked.PackDouble(ref packed, 4, bitCount, value, min, max);
            var unpacked = XPacked.UnpackDouble(packed, 4, bitCount, min, max);

            AssertWithinQuantum(value, unpacked, min, max, bitCount);
        }

        [Fact]
        public void PackDouble_BitCount1And63_ShouldRoundtripBoundsAndMidValue()
        {
            long packed = 0;
            const double min = -2.0;
            const double max = 2.0;

            XPacked.PackDouble(ref packed, 0, 1, min, min, max);
            Assert.Equal(min, XPacked.UnpackDouble(packed, 0, 1, min, max));

            XPacked.PackDouble(ref packed, 0, 1, max, min, max);
            Assert.Equal(max, XPacked.UnpackDouble(packed, 0, 1, min, max));

            packed = 0;
            XPacked.PackDouble(ref packed, 0, 63, 0.125, min, max);
            AssertWithinQuantum(0.125, XPacked.UnpackDouble(packed, 0, 63, min, max), min, max, 63);
        }

        [Fact]
        public void PackDouble_ShouldPreserveNeighborBits()
        {
            long packed = 0;
            XPacked.PackBoolean(ref packed, 0, true);
            XPacked.PackBoolean(ref packed, 63, true);

            XPacked.PackDouble(ref packed, 8, 16, -0.75, -1.0, 1.0);

            Assert.True(XPacked.UnpackBoolean(packed, 0));
            Assert.True(XPacked.UnpackBoolean(packed, 63));
            AssertWithinQuantum(-0.75, XPacked.UnpackDouble(packed, 8, 16, -1.0, 1.0), -1.0, 1.0, 16);
        }
        #endregion

        private static void AssertWithinQuantum(float original, float unpacked, float min, float max, int bitCount)
        {
            var maxInt = (1u << bitCount) - 1u;
            var quantum = (max - min) / maxInt;
            Assert.InRange(unpacked, original - quantum, original + quantum);
        }

        private static void AssertWithinQuantum(double original, double unpacked, double min, double max, int bitCount)
        {
            var maxInt = (1UL << bitCount) - 1UL;
            var quantum = (max - min) / maxInt;
            Assert.InRange(unpacked, original - quantum, original + quantum);
        }
    }
}
