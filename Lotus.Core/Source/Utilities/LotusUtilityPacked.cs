using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Lotus.Core
{
    /** \addtogroup CoreUtilities
     * @{ */
    /// <summary>
    /// Статический класс для упаковки/распаковки данных в битовом формате.
    /// </summary>
    /// <remarks>
    /// Применяется для упаковки кэшированных данных, сетевой сериализации и компактного хранения параметров.
    /// </remarks>
    public static class XPacked
    {
        #region Integer (32-bit)
        /// <summary>
        /// Упаковка беззнакового значения типа <see cref="uint"/> в 32-битное битовое поле.
        /// </summary>
        /// <param name="pack">Переменная куда будут упаковываться данные.</param>
        /// <param name="bitStart">Стартовый бит с которого записываются данные (0..31).</param>
        /// <param name="bitCount">Количество бит для записи (1..32).</param>
        /// <param name="value">Значение для упаковки (будет записано только указанное количество бит).</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void PackUInt(ref uint pack, int bitStart, int bitCount, uint value)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 32, "bitStart must be in range [0..31]");
            Debug.Assert(bitCount >= 1 && bitCount <= 32 - bitStart, "bitCount must be in range [1..32-bitStart]");

            var mask = uint.MaxValue >> (32 - bitCount);
            pack = (pack & ~(mask << bitStart)) | ((value & mask) << bitStart);
        }

        /// <summary>
        /// Распаковка беззнакового значения типа <see cref="uint"/> из 32-битного битового поля.
        /// </summary>
        /// <param name="pack">Упакованные данные.</param>
        /// <param name="bitStart">Стартовый бит с которого начинается распаковка (0..31).</param>
        /// <param name="bitCount">Количество бит для чтения (1..32).</param>
        /// <returns>Распакованное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint UnpackUInt(uint pack, int bitStart, int bitCount)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 32, "bitStart must be in range [0..31]");
            Debug.Assert(bitCount >= 1 && bitCount <= 32 - bitStart, "bitCount must be in range [1..32-bitStart]");

            var mask = uint.MaxValue >> (32 - bitCount);
            return (pack >> bitStart) & mask;
        }

        /// <summary>
        /// Упаковка значения типа <see cref="int"/> в 32-битное битовое поле.
        /// </summary>
        /// <param name="pack">Переменная куда будут упаковываться данные.</param>
        /// <param name="bitStart">Стартовый бит с которого записываются данные (0..31).</param>
        /// <param name="bitCount">Количество бит для записи (1..32).</param>
        /// <param name="value">Значение для упаковки (будет записано только указанное количество бит).</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void PackInteger(ref int pack, int bitStart, int bitCount, int value)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 32, "bitStart must be in range [0..31]");
            Debug.Assert(bitCount >= 1 && bitCount <= 32 - bitStart, "bitCount must be in range [1..32-bitStart]");

            var mask = uint.MaxValue >> (32 - bitCount);
            var uPack = (uint)pack;
            uPack = (uPack & ~(mask << bitStart)) | (((uint)value & mask) << bitStart);
            pack = (int)uPack;
        }

        /// <summary>
        /// Распаковка беззнакового/положительного значения типа <see cref="int"/> из 32-битного битового поля.
        /// </summary>
        /// <param name="pack">Упакованные данные.</param>
        /// <param name="bitStart">Стартовый бит с которого начинается распаковка (0..31).</param>
        /// <param name="bitCount">Количество бит для чтения (1..32).</param>
        /// <returns>Распакованное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int UnpackInteger(int pack, int bitStart, int bitCount)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 32, "bitStart must be in range [0..31]");
            Debug.Assert(bitCount >= 1 && bitCount <= 32 - bitStart, "bitCount must be in range [1..32-bitStart]");

            var mask = uint.MaxValue >> (32 - bitCount);
            return (int)(((uint)pack >> bitStart) & mask);
        }

        /// <summary>
        /// Распаковка знакового значения типа <see cref="int"/> из 32-битного битового поля с расширением знакового бита.
        /// </summary>
        /// <param name="pack">Упакованные данные.</param>
        /// <param name="bitStart">Стартовый бит с которого начинается распаковка (0..31).</param>
        /// <param name="bitCount">Количество бит для чтения (1..32).</param>
        /// <returns>Распакованное знаковое значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int UnpackSignedInteger(int pack, int bitStart, int bitCount)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 32, "bitStart must be in range [0..31]");
            Debug.Assert(bitCount >= 1 && bitCount <= 32 - bitStart, "bitCount must be in range [1..32-bitStart]");

            var shift = 32 - bitCount;
            return (pack << (shift - bitStart)) >> shift;
        }
        #endregion

        #region Long (64-bit)
        /// <summary>
        /// Упаковка беззнакового значения типа <see cref="ulong"/> в 64-битное битовое поле.
        /// </summary>
        /// <param name="pack">Переменная куда будут упаковываться данные.</param>
        /// <param name="bitStart">Стартовый бит с которого записываются данные (0..63).</param>
        /// <param name="bitCount">Количество бит для записи (1..64).</param>
        /// <param name="value">Значение для упаковки (будет записано только указанное количество бит).</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void PackULong(ref ulong pack, int bitStart, int bitCount, ulong value)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 64, "bitStart must be in range [0..63]");
            Debug.Assert(bitCount >= 1 && bitCount <= 64 - bitStart, "bitCount must be in range [1..64-bitStart]");

            var mask = ulong.MaxValue >> (64 - bitCount);
            pack = (pack & ~(mask << bitStart)) | ((value & mask) << bitStart);
        }

        /// <summary>
        /// Распаковка беззнакового значения типа <see cref="ulong"/> из 64-битного битового поля.
        /// </summary>
        /// <param name="pack">Упакованные данные.</param>
        /// <param name="bitStart">Стартовый бит с которого начинается распаковка (0..63).</param>
        /// <param name="bitCount">Количество бит для чтения (1..64).</param>
        /// <returns>Распакованное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong UnpackULong(ulong pack, int bitStart, int bitCount)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 64, "bitStart must be in range [0..63]");
            Debug.Assert(bitCount >= 1 && bitCount <= 64 - bitStart, "bitCount must be in range [1..64-bitStart]");

            var mask = ulong.MaxValue >> (64 - bitCount);
            return (pack >> bitStart) & mask;
        }

        /// <summary>
        /// Упаковка значения типа <see cref="long"/> в 64-битное битовое поле.
        /// </summary>
        /// <param name="pack">Переменная куда будут упаковываться данные.</param>
        /// <param name="bitStart">Стартовый бит с которого записываются данные (0..63).</param>
        /// <param name="bitCount">Количество бит для записи (1..64).</param>
        /// <param name="value">Значение для упаковки (будет записано только указанное количество бит).</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void PackLong(ref long pack, int bitStart, int bitCount, long value)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 64, "bitStart must be in range [0..63]");
            Debug.Assert(bitCount >= 1 && bitCount <= 64 - bitStart, "bitCount must be in range [1..64-bitStart]");

            var mask = ulong.MaxValue >> (64 - bitCount);
            var uPack = (ulong)pack;
            uPack = (uPack & ~(mask << bitStart)) | (((ulong)value & mask) << bitStart);
            pack = (long)uPack;
        }

        /// <summary>
        /// Распаковка беззнакового/положительного значения типа <see cref="long"/> из 64-битного битового поля.
        /// </summary>
        /// <param name="pack">Упакованные данные.</param>
        /// <param name="bitStart">Стартовый бит с которого начинается распаковка (0..63).</param>
        /// <param name="bitCount">Количество бит для чтения (1..64).</param>
        /// <returns>Распакованное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long UnpackLong(long pack, int bitStart, int bitCount)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 64, "bitStart must be in range [0..63]");
            Debug.Assert(bitCount >= 1 && bitCount <= 64 - bitStart, "bitCount must be in range [1..64-bitStart]");

            var mask = ulong.MaxValue >> (64 - bitCount);
            return (long)(((ulong)pack >> bitStart) & mask);
        }

        /// <summary>
        /// Распаковка знакового значения типа <see cref="long"/> из 64-битного битового поля с расширением знакового бита.
        /// </summary>
        /// <param name="pack">Упакованные данные.</param>
        /// <param name="bitStart">Стартовый бит с которого начинается распаковка (0..63).</param>
        /// <param name="bitCount">Количество бит для чтения (1..64).</param>
        /// <returns>Распакованное знаковое значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long UnpackSignedLong(long pack, int bitStart, int bitCount)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 64, "bitStart must be in range [0..63]");
            Debug.Assert(bitCount >= 1 && bitCount <= 64 - bitStart, "bitCount must be in range [1..64-bitStart]");

            var shift = 64 - bitCount;
            return (pack << (shift - bitStart)) >> shift;
        }
        #endregion

        #region Boolean
        /// <summary>
        /// Упаковка значения типа <see cref="bool"/> в 32-битное битовое поле.
        /// </summary>
        /// <param name="pack">Переменная куда будут упаковываться данные.</param>
        /// <param name="bitStart">Стартовый бит с которого записываются данные (0..31).</param>
        /// <param name="value">Значение для упаковки (будет записан только 1 бит).</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void PackBoolean(ref int pack, int bitStart, bool value)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 32, "bitStart must be in range [0..31]");

            if (value)
            {
                pack |= 1 << bitStart;
            }
            else
            {
                pack &= ~(1 << bitStart);
            }
        }

        /// <summary>
        /// Распаковка значения типа <see cref="bool"/> из 32-битного битового поля.
        /// </summary>
        /// <param name="pack">Упакованные данные.</param>
        /// <param name="bitStart">Стартовый бит с которого начинается распаковка (0..31).</param>
        /// <returns>Распакованное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool UnpackBoolean(int pack, int bitStart)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 32, "bitStart must be in range [0..31]");

            return ((pack >> bitStart) & 1) != 0;
        }

        /// <summary>
        /// Упаковка значения типа <see cref="bool"/> в 64-битное битовое поле.
        /// </summary>
        /// <param name="pack">Переменная куда будут упаковываться данные.</param>
        /// <param name="bitStart">Стартовый бит с которого записываются данные (0..63).</param>
        /// <param name="value">Значение для упаковки (будет записан только 1 бит).</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void PackBoolean(ref long pack, int bitStart, bool value)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 64, "bitStart must be in range [0..63]");

            if (value)
            {
                pack |= 1L << bitStart;
            }
            else
            {
                pack &= ~(1L << bitStart);
            }
        }

        /// <summary>
        /// Распаковка значения типа <see cref="bool"/> из 64-битного битового поля.
        /// </summary>
        /// <param name="pack">Упакованные данные.</param>
        /// <param name="bitStart">Стартовый бит с которого начинается распаковка (0..63).</param>
        /// <returns>Распакованное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool UnpackBoolean(long pack, int bitStart)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 64, "bitStart must be in range [0..63]");

            return ((pack >> bitStart) & 1L) != 0;
        }
        #endregion

        #region Float & Double (Quantized / Fixed-Point)
        /// <summary>
        /// Квантованная упаковка числа <see cref="float"/> из диапазона [<paramref name="min"/>; <paramref name="max"/>]
        /// в указанное количество бит (<paramref name="bitCount"/>) 32-битного поля.
        /// </summary>
        /// <param name="pack">Переменная куда будут упаковываться данные.</param>
        /// <param name="bitStart">Стартовый бит с которого записываются данные (0..31).</param>
        /// <param name="bitCount">Количество бит для записи (1..31).</param>
        /// <param name="value">Значение для упаковки.</param>
        /// <param name="min">Минимальная граница диапазона.</param>
        /// <param name="max">Максимальная граница диапазона.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void PackFloat(ref int pack, int bitStart, int bitCount, float value, float min, float max)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 32, "bitStart must be in range [0..31]");
            Debug.Assert(bitCount >= 1 && bitCount <= 31 && bitCount <= 32 - bitStart, "bitCount must be in range [1..31]");
            Debug.Assert(max > min, "max must be greater than min");

            var maxInt = (1u << bitCount) - 1u;
            var normalized = (value - min) / (max - min);
            if (normalized <= 0f)
            {
                normalized = 0f;
            }
            else if (normalized >= 1f)
            {
                normalized = 1f;
            }

            var quantized = (uint)(normalized * maxInt + 0.5f);
            var uPack = (uint)pack;
            PackUInt(ref uPack, bitStart, bitCount, quantized);
            pack = (int)uPack;
        }

        /// <summary>
        /// Распаковка квантованного числа <see cref="float"/> из 32-битного битового поля в диапазон [<paramref name="min"/>; <paramref name="max"/>].
        /// </summary>
        /// <param name="pack">Упакованные данные.</param>
        /// <param name="bitStart">Стартовый бит с которого начинается распаковка (0..31).</param>
        /// <param name="bitCount">Количество бит для чтения (1..31).</param>
        /// <param name="min">Минимальная граница диапазона.</param>
        /// <param name="max">Максимальная граница диапазона.</param>
        /// <returns>Распакованное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float UnpackFloat(int pack, int bitStart, int bitCount, float min, float max)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 32, "bitStart must be in range [0..31]");
            Debug.Assert(bitCount >= 1 && bitCount <= 31 && bitCount <= 32 - bitStart, "bitCount must be in range [1..31]");
            Debug.Assert(max > min, "max must be greater than min");

            var maxInt = (1u << bitCount) - 1u;
            var quantized = UnpackUInt((uint)pack, bitStart, bitCount);
            return min + (quantized / (float)maxInt) * (max - min);
        }

        /// <summary>
        /// Квантованная упаковка числа <see cref="float"/> из диапазона [<paramref name="min"/>; <paramref name="max"/>]
        /// в указанное количество бит (<paramref name="bitCount"/>) 64-битного поля.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void PackFloat(ref long pack, int bitStart, int bitCount, float value, float min, float max)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 64, "bitStart must be in range [0..63]");
            Debug.Assert(bitCount >= 1 && bitCount <= 31 && bitCount <= 64 - bitStart, "bitCount must be in range [1..31]");
            Debug.Assert(max > min, "max must be greater than min");

            var maxInt = (1u << bitCount) - 1u;
            var normalized = (value - min) / (max - min);
            if (normalized <= 0f)
            {
                normalized = 0f;
            }
            else if (normalized >= 1f)
            {
                normalized = 1f;
            }

            var quantized = (ulong)(normalized * maxInt + 0.5f);
            var uPack = (ulong)pack;
            PackULong(ref uPack, bitStart, bitCount, quantized);
            pack = (long)uPack;
        }

        /// <summary>
        /// Распаковка квантованного числа <see cref="float"/> из 64-битного битового поля в диапазон [<paramref name="min"/>; <paramref name="max"/>].
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float UnpackFloat(long pack, int bitStart, int bitCount, float min, float max)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 64, "bitStart must be in range [0..63]");
            Debug.Assert(bitCount >= 1 && bitCount <= 31 && bitCount <= 64 - bitStart, "bitCount must be in range [1..31]");
            Debug.Assert(max > min, "max must be greater than min");

            var maxInt = (1u << bitCount) - 1u;
            var quantized = UnpackULong((ulong)pack, bitStart, bitCount);
            return min + (quantized / (float)maxInt) * (max - min);
        }

        /// <summary>
        /// Квантованная упаковка числа <see cref="double"/> из диапазона [<paramref name="min"/>; <paramref name="max"/>]
        /// в указанное количество бит (<paramref name="bitCount"/>) 64-битного поля.
        /// </summary>
        /// <param name="pack">Переменная куда будут упаковываться данные.</param>
        /// <param name="bitStart">Стартовый бит с которого записываются данные (0..63).</param>
        /// <param name="bitCount">Количество бит для записи (1..63).</param>
        /// <param name="value">Значение для упаковки.</param>
        /// <param name="min">Минимальная граница диапазона.</param>
        /// <param name="max">Максимальная граница диапазона.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void PackDouble(ref long pack, int bitStart, int bitCount, double value, double min, double max)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 64, "bitStart must be in range [0..63]");
            Debug.Assert(bitCount >= 1 && bitCount <= 63 && bitCount <= 64 - bitStart, "bitCount must be in range [1..63]");
            Debug.Assert(max > min, "max must be greater than min");

            var maxInt = (1UL << bitCount) - 1UL;
            var normalized = (value - min) / (max - min);
            if (normalized <= 0.0)
            {
                normalized = 0.0;
            }
            else if (normalized >= 1.0)
            {
                normalized = 1.0;
            }

            var quantized = (ulong)(normalized * maxInt + 0.5);
            var uPack = (ulong)pack;
            PackULong(ref uPack, bitStart, bitCount, quantized);
            pack = (long)uPack;
        }

        /// <summary>
        /// Распаковка квантованного числа <see cref="double"/> из 64-битного битового поля в диапазон [<paramref name="min"/>; <paramref name="max"/>].
        /// </summary>
        /// <param name="pack">Упакованные данные.</param>
        /// <param name="bitStart">Стартовый бит с которого начинается распаковка (0..63).</param>
        /// <param name="bitCount">Количество бит для чтения (1..63).</param>
        /// <param name="min">Минимальная граница диапазона.</param>
        /// <param name="max">Максимальная граница диапазона.</param>
        /// <returns>Распакованное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double UnpackDouble(long pack, int bitStart, int bitCount, double min, double max)
        {
            Debug.Assert(bitStart >= 0 && bitStart < 64, "bitStart must be in range [0..63]");
            Debug.Assert(bitCount >= 1 && bitCount <= 63 && bitCount <= 64 - bitStart, "bitCount must be in range [1..63]");
            Debug.Assert(max > min, "max must be greater than min");

            var maxInt = (1UL << bitCount) - 1UL;
            var quantized = UnpackULong((ulong)pack, bitStart, bitCount);
            return min + (quantized / (double)maxInt) * (max - min);
        }
        #endregion

        #region Float & Double (Raw IEEE 754 Bits)
        /// <summary>
        /// Полная побитовая упаковка числа <see cref="float"/> (32 бита IEEE 754) в 64-битное поле со смещением <paramref name="bitStart"/>.
        /// </summary>
        /// <param name="pack">Переменная куда будут упаковываться данные.</param>
        /// <param name="bitStart">Стартовый бит с которого записываются данные (0..32).</param>
        /// <param name="value">Значение для упаковки.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void PackFloatRaw(ref long pack, int bitStart, float value)
        {
            Debug.Assert(bitStart >= 0 && bitStart <= 32, "bitStart must be in range [0..32]");

            var raw = (uint)FloatToInt32Bits(value);
            var uPack = (ulong)pack;
            PackULong(ref uPack, bitStart, 32, raw);
            pack = (long)uPack;
        }

        /// <summary>
        /// Полная побитовая распаковка числа <see cref="float"/> (32 бита IEEE 754) из 64-битного поля со смещением <paramref name="bitStart"/>.
        /// </summary>
        /// <param name="pack">Упакованные данные.</param>
        /// <param name="bitStart">Стартовый бит с которого начинается распаковка (0..32).</param>
        /// <returns>Распакованное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float UnpackFloatRaw(long pack, int bitStart)
        {
            Debug.Assert(bitStart >= 0 && bitStart <= 32, "bitStart must be in range [0..32]");

            var raw = (int)UnpackULong((ulong)pack, bitStart, 32);
            return Int32BitsToFloat(raw);
        }

        /// <summary>
        /// Преобразование числа <see cref="float"/> в его 32-битное целое представление (IEEE 754).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int FloatToInt32Bits(float value)
        {
#if UNITY_2017_1_OR_NEWER && !NETSTANDARD2_1_OR_GREATER && !NETCOREAPP
            unsafe
            {
                return *(int*)&value;
            }
#else
            return BitConverter.SingleToInt32Bits(value);
#endif
        }

        /// <summary>
        /// Восстановление числа <see cref="float"/> из 32-битного целого представления (IEEE 754).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float Int32BitsToFloat(int bits)
        {
#if UNITY_2017_1_OR_NEWER && !NETSTANDARD2_1_OR_GREATER && !NETCOREAPP
            unsafe
            {
                return *(float*)&bits;
            }
#else
            return BitConverter.Int32BitsToSingle(bits);
#endif
        }

        /// <summary>
        /// Преобразование числа <see cref="double"/> в его 64-битное целое представление (IEEE 754).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long DoubleToInt64Bits(double value)
        {
            return BitConverter.DoubleToInt64Bits(value);
        }

        /// <summary>
        /// Восстановление числа <see cref="double"/> из 64-битного целого представления (IEEE 754).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double Int64BitsToDouble(long bits)
        {
            return BitConverter.Int64BitsToDouble(bits);
        }
        #endregion
    }
    /**@}*/
}
