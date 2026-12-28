using System;
using System.Buffers;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Text;

namespace Lotus.Core
{
    /** \addtogroup CoreExtension
    *@{*/
    /// <summary>
    /// Статический класс, реализующий методы расширения для чтения и записи примитивов
    /// в <see cref="IBufferWriter{T}"/> и <see cref="ReadOnlySpan{T}"/> в формате Little-Endian.
    /// Оптимизирован под .NET 10 с использованием <see cref="BinaryPrimitives"/>.
    /// </summary>
    public static class XBinaryBufferExtension
    {
        #region Write primitives
        /// <summary>
        /// Записывает байт в буфер.
        /// </summary>
        /// <param name="writer">Приемник байтов (например, <see cref="ArrayBufferWriter{T}"/> или сетевой пайплайн).</param>
        /// <param name="value">Значение байта.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteByte(this IBufferWriter<byte> writer, byte value)
        {
            var span = writer.GetSpan(1);
            span[0] = value;
            writer.Advance(1);
        }

        /// <summary>
        /// Записывает булевское значение в буфер.
        /// </summary>
        /// <param name="writer">Приемник байтов (например, <see cref="ArrayBufferWriter{T}"/> или сетевой пайплайн).</param>
        /// <param name="value">Значение булевского значения.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteBoolean(this IBufferWriter<byte> writer, bool value)
        {
            var span = writer.GetSpan(1);
            span[0] = value ? (byte)1 : (byte)0;
            writer.Advance(1);
        }

        /// <summary>
        /// Записывает 16-битное целое число в буфер.
        /// </summary>
        /// <param name="writer">Приемник байтов (например, <see cref="ArrayBufferWriter{T}"/> или сетевой пайплайн).</param>
        /// <param name="value">Значение 16-битного целого числа.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteInt16(this IBufferWriter<byte> writer, short value)
        {
            var span = writer.GetSpan(sizeof(short));
            BinaryPrimitives.WriteInt16LittleEndian(span, value);
            writer.Advance(sizeof(short));
        }

        /// <summary>
        /// Записывает 16-битное беззнаковое целое число в буфер.
        /// </summary>
        /// <param name="writer">Приемник байтов (например, <see cref="ArrayBufferWriter{T}"/> или сетевой пайплайн).</param>
        /// <param name="value">Значение 16-битного беззнакового целого числа.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteUInt16(this IBufferWriter<byte> writer, ushort value)
        {
            var span = writer.GetSpan(sizeof(ushort));
            BinaryPrimitives.WriteUInt16LittleEndian(span, value);
            writer.Advance(sizeof(ushort));
        }

        /// <summary>
        /// Записывает 32-битное целое число в буфер.
        /// </summary>
        /// <param name="writer">Приемник байтов (например, <see cref="ArrayBufferWriter{T}"/> или сетевой пайплайн).</param>
        /// <param name="value">Значение 32-битного целого числа.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteInt32(this IBufferWriter<byte> writer, int value)
        {
            var span = writer.GetSpan(sizeof(int));
            BinaryPrimitives.WriteInt32LittleEndian(span, value);
            writer.Advance(sizeof(int));
        }

        /// <summary>
        /// Записывает 32-битное беззнаковое целое число в буфер.
        /// </summary>
        /// <param name="writer">Приемник байтов (например, <see cref="ArrayBufferWriter{T}"/> или сетевой пайплайн).</param>
        /// <param name="value">Значение 32-битного беззнакового целого числа.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteUInt32(this IBufferWriter<byte> writer, uint value)
        {
            var span = writer.GetSpan(sizeof(uint));
            BinaryPrimitives.WriteUInt32LittleEndian(span, value);
            writer.Advance(sizeof(uint));
        }

        /// <summary>
        /// Записывает 64-битное целое число в буфер.
        /// </summary>
        /// <param name="writer">Приемник байтов (например, <see cref="ArrayBufferWriter{T}"/> или сетевой пайплайн).</param>
        /// <param name="value">Значение 64-битного целого числа.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteInt64(this IBufferWriter<byte> writer, long value)
        {
            var span = writer.GetSpan(sizeof(long));
            BinaryPrimitives.WriteInt64LittleEndian(span, value);
            writer.Advance(sizeof(long));
        }

        /// <summary>
        /// Записывает 64-битное беззнаковое целое число в буфер.
        /// </summary>
        /// <param name="writer">Приемник байтов (например, <see cref="ArrayBufferWriter{T}"/> или сетевой пайплайн).</param>
        /// <param name="value">Значение 64-битного беззнакового целого числа.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteUInt64(this IBufferWriter<byte> writer, ulong value)
        {
            var span = writer.GetSpan(sizeof(ulong));
            BinaryPrimitives.WriteUInt64LittleEndian(span, value);
            writer.Advance(sizeof(ulong));
        }

        /// <summary>
        /// Записывает 32-битное число с плавающей точкой в буфер.
        /// </summary>
        /// <param name="writer">Приемник байтов (например, <see cref="ArrayBufferWriter{T}"/> или сетевой пайплайн).</param>
        /// <param name="value">Значение 32-битного числа с плавающей точкой.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteSingle(this IBufferWriter<byte> writer, float value)
        {
            var span = writer.GetSpan(sizeof(float));
            BinaryPrimitives.WriteSingleLittleEndian(span, value);
            writer.Advance(sizeof(float));
        }

        /// <summary>
        /// Записывает 64-битное число с плавающей точкой в буфер.
        /// </summary>
        /// <param name="writer">Приемник байтов (например, <see cref="ArrayBufferWriter{T}"/> или сетевой пайплайн).</param>
        /// <param name="value">Значение 64-битного числа с плавающей точкой.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteDouble(this IBufferWriter<byte> writer, double value)
        {
            var span = writer.GetSpan(sizeof(double));
            BinaryPrimitives.WriteDoubleLittleEndian(span, value);
            writer.Advance(sizeof(double));
        }

        /// <summary>
        /// Записывает строку UTF-8 с префиксом длины в 4 байта (-1 для null).
        /// </summary>
        /// <param name="writer">Приемник байтов (например, <see cref="ArrayBufferWriter{T}"/> или сетевой пайплайн).</param>
        /// <param name="value">Значение строки UTF-8.</param>
        public static void WriteStringUtf8(this IBufferWriter<byte> writer, string? value)
        {
            if (value == null)
            {
                writer.WriteInt32(-1);
                return;
            }

            if (value.Length == 0)
            {
                writer.WriteInt32(0);
                return;
            }

            var byteCount = Encoding.UTF8.GetByteCount(value);
            var span = writer.GetSpan(sizeof(int) + byteCount);
            BinaryPrimitives.WriteInt32LittleEndian(span, byteCount);
            Encoding.UTF8.GetBytes(value, span.Slice(sizeof(int), byteCount));
            writer.Advance(sizeof(int) + byteCount);
        }

        /// <summary>
        /// Записывает срез байтов с префиксом длины в 4 байта.
        /// </summary>
        /// <param name="writer">Приемник байтов (например, <see cref="ArrayBufferWriter{T}"/> или сетевой пайплайн).</param>
        /// <param name="data">Срез байтов.</param>
        public static void WriteBytes(this IBufferWriter<byte> writer, ReadOnlySpan<byte> data)
        {
            var span = writer.GetSpan(sizeof(int) + data.Length);
            BinaryPrimitives.WriteInt32LittleEndian(span, data.Length);
            data.CopyTo(span.Slice(sizeof(int)));
            writer.Advance(sizeof(int) + data.Length);
        }
        #endregion

        #region Read primitives
        /// <summary>
        /// Читает байт из среза байтов.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Сдвиг в срезе байтов.</param>
        /// <returns>Значение байта.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte ReadByte(this ReadOnlySpan<byte> source, ref int offset)
        {
            EnsureAvailable(source, offset, 1);
            return source[offset++];
        }

        /// <summary>
        /// Читает булевское значение из среза байтов.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Сдвиг в срезе байтов.</param>
        /// <returns>Значение булевского значения.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool ReadBoolean(this ReadOnlySpan<byte> source, ref int offset)
        {
            EnsureAvailable(source, offset, 1);
            return source[offset++] != 0;
        }

        /// <summary>
        /// Читает 16-битное целое число из среза байтов.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Сдвиг в срезе байтов.</param>
        /// <returns>Значение 16-битного целого числа.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static short ReadInt16(this ReadOnlySpan<byte> source, ref int offset)
        {
            EnsureAvailable(source, offset, sizeof(short));
            var value = BinaryPrimitives.ReadInt16LittleEndian(source.Slice(offset, sizeof(short)));
            offset += sizeof(short);
            return value;
        }

        /// <summary>
        /// Читает 16-битное беззнаковое целое число из среза байтов.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Сдвиг в срезе байтов.</param>
        /// <returns>Значение 16-битного беззнакового целого числа.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ushort ReadUInt16(this ReadOnlySpan<byte> source, ref int offset)
        {
            EnsureAvailable(source, offset, sizeof(ushort));
            var value = BinaryPrimitives.ReadUInt16LittleEndian(source.Slice(offset, sizeof(ushort)));
            offset += sizeof(ushort);
            return value;
        }

        /// <summary>
        /// Читает 32-битное целое число из среза байтов.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Сдвиг в срезе байтов.</param>
        /// <returns>Значение 32-битного целого числа.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int ReadInt32(this ReadOnlySpan<byte> source, ref int offset)
        {
            EnsureAvailable(source, offset, sizeof(int));
            var value = BinaryPrimitives.ReadInt32LittleEndian(source.Slice(offset, sizeof(int)));
            offset += sizeof(int);
            return value;
        }

        /// <summary>
        /// Читает 32-битное беззнаковое целое число из среза байтов.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Сдвиг в срезе байтов.</param>
        /// <returns>Значение 32-битного беззнакового целого числа.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint ReadUInt32(this ReadOnlySpan<byte> source, ref int offset)
        {
            EnsureAvailable(source, offset, sizeof(uint));
            var value = BinaryPrimitives.ReadUInt32LittleEndian(source.Slice(offset, sizeof(uint)));
            offset += sizeof(uint);
            return value;
        }

        /// <summary>
        /// Читает 64-битное целое число из среза байтов.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Сдвиг в срезе байтов.</param>
        /// <returns>Значение 64-битного целого числа.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long ReadInt64(this ReadOnlySpan<byte> source, ref int offset)
        {
            EnsureAvailable(source, offset, sizeof(long));
            var value = BinaryPrimitives.ReadInt64LittleEndian(source.Slice(offset, sizeof(long)));
            offset += sizeof(long);
            return value;
        }

        /// <summary>
        /// Читает 64-битное беззнаковое целое число из среза байтов.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Сдвиг в срезе байтов.</param>
        /// <returns>Значение 64-битного беззнакового целого числа.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong ReadUInt64(this ReadOnlySpan<byte> source, ref int offset)
        {
            EnsureAvailable(source, offset, sizeof(ulong));
            var value = BinaryPrimitives.ReadUInt64LittleEndian(source.Slice(offset, sizeof(ulong)));
            offset += sizeof(ulong);
            return value;
        }

        /// <summary>
        /// Читает 32-битное число с плавающей точкой из среза байтов.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Сдвиг в срезе байтов.</param>
        /// <returns>Значение 32-битного числа с плавающей точкой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float ReadSingle(this ReadOnlySpan<byte> source, ref int offset)
        {
            EnsureAvailable(source, offset, sizeof(float));
            var value = BinaryPrimitives.ReadSingleLittleEndian(source.Slice(offset, sizeof(float)));
            offset += sizeof(float);
            return value;
        }

        /// <summary>
        /// Читает 64-битное число с плавающей точкой из среза байтов.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Сдвиг в срезе байтов.</param>
        /// <returns>Значение 64-битного числа с плавающей точкой.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double ReadDouble(this ReadOnlySpan<byte> source, ref int offset)
        {
            EnsureAvailable(source, offset, sizeof(double));
            var value = BinaryPrimitives.ReadDoubleLittleEndian(source.Slice(offset, sizeof(double)));
            offset += sizeof(double);
            return value;
        }

        /// <summary>
        /// Читает строку UTF-8 с префиксом длины в 4 байта (-1 возвращает null).
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Сдвиг в срезе байтов.</param>
        /// <returns>Значение строки UTF-8.</returns>
        public static string? ReadStringUtf8(this ReadOnlySpan<byte> source, ref int offset)
        {
            var byteCount = source.ReadInt32(ref offset);
            if (byteCount < 0)
            {
                return null;
            }

            if (byteCount == 0)
            {
                return string.Empty;
            }

            EnsureAvailable(source, offset, byteCount);
            var result = Encoding.UTF8.GetString(source.Slice(offset, byteCount));
            offset += byteCount;
            return result;
        }

        /// <summary>
        /// Возвращает срез байтов без копирования (zero-copy) по префиксу длины в 4 байта.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Сдвиг в срезе байтов.</param>
        /// <returns>Срез байтов без копирования (zero-copy).</returns>
        public static ReadOnlySpan<byte> ReadBytesSlice(this ReadOnlySpan<byte> source, ref int offset)
        {
            var byteCount = source.ReadInt32(ref offset);
            if (byteCount <= 0)
            {
                return ReadOnlySpan<byte>.Empty;
            }

            EnsureAvailable(source, offset, byteCount);
            var slice = source.Slice(offset, byteCount);
            offset += byteCount;
            return slice;
        }

        /// <summary>
        /// Проверяет, доступно ли необходимое количество байтов в срезе байтов.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Сдвиг в срезе байтов.</param>
        /// <param name="requiredBytes">Необходимое количество байтов.</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если недостаточно данных в бинарном буфере.</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void EnsureAvailable(ReadOnlySpan<byte> source, int offset, int requiredBytes)
        {
            if ((uint)offset > (uint)source.Length || requiredBytes > source.Length - offset)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(source),
                    $"Недостаточно данных в бинарном буфере: требуется {requiredBytes} байт(а), доступно {Math.Max(0, source.Length - offset)}.");
            }
        }
        #endregion
    }
    /**@}*/
}
