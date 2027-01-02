using System;
using System.Buffers;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;

namespace Lotus.Maths
{
    /** \addtogroup MathSerialization
    *@{*/
    /// <summary>
    /// Методы расширения для чтения и записи примитивов в <see cref="IBufferWriter{T}"/> и <see cref="ReadOnlySpan{T}"/>
    /// в формате Little-Endian.
    /// </summary>
    internal static class XMathBinaryBufferExtension
    {
        #region Write primitives
        /// <summary>
        /// Записывает 32-битное целое число в буфер.
        /// </summary>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="value">Записываемое значение.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteInt32(this IBufferWriter<byte> writer, int value)
        {
            var span = writer.GetSpan(sizeof(int));
            BinaryPrimitives.WriteInt32LittleEndian(span, value);
            writer.Advance(sizeof(int));
        }

        /// <summary>
        /// Записывает 32-битное число с плавающей точкой в буфер.
        /// </summary>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="value">Записываемое значение.</param>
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
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="value">Записываемое значение.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteDouble(this IBufferWriter<byte> writer, double value)
        {
            var span = writer.GetSpan(sizeof(double));
            BinaryPrimitives.WriteDoubleLittleEndian(span, value);
            writer.Advance(sizeof(double));
        }
        #endregion

        #region Read primitives
        /// <summary>
        /// Читает 32-битное целое число из среза байтов.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущая позиция в срезе.</param>
        /// <returns>Прочитанное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int ReadInt32(this ReadOnlySpan<byte> source, ref int offset)
        {
            XMathBinaryNumber.EnsureAvailable(source, offset, sizeof(int));
            var value = BinaryPrimitives.ReadInt32LittleEndian(source.Slice(offset, sizeof(int)));
            offset += sizeof(int);
            return value;
        }

        /// <summary>
        /// Читает 32-битное число с плавающей точкой из среза байтов.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущая позиция в срезе.</param>
        /// <returns>Прочитанное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float ReadSingle(this ReadOnlySpan<byte> source, ref int offset)
        {
            XMathBinaryNumber.EnsureAvailable(source, offset, sizeof(float));
            var value = BinaryPrimitives.ReadSingleLittleEndian(source.Slice(offset, sizeof(float)));
            offset += sizeof(float);
            return value;
        }

        /// <summary>
        /// Читает 64-битное число с плавающей точкой из среза байтов.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущая позиция в срезе.</param>
        /// <returns>Прочитанное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double ReadDouble(this ReadOnlySpan<byte> source, ref int offset)
        {
            XMathBinaryNumber.EnsureAvailable(source, offset, sizeof(double));
            var value = BinaryPrimitives.ReadDoubleLittleEndian(source.Slice(offset, sizeof(double)));
            offset += sizeof(double);
            return value;
        }
        #endregion
    }
    /**@}*/
}
