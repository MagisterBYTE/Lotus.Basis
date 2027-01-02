using System;
using System.Buffers;
using System.Collections.Generic;
using System.Numerics;

namespace Lotus.Maths
{
    /** \addtogroup MathSerialization
    *@{*/
    /// <summary>
    /// Методы расширения <see cref="IBufferWriter{T}"/> и <see cref="ReadOnlySpan{T}"/> для <see cref="Size2{TNumber}"/>.
    /// </summary>
    public static class XMathBinaryBufferSize2Serialization
    {
        #region Write methods
        /// <summary>
        /// Записывает <see cref="Size2{TNumber}"/> в буфер в порядке Width, Height.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="size">Записываемый размер.</param>
        public static void Write<TNumber>(this IBufferWriter<byte> writer, in Size2<TNumber> size)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var componentSize = XMathBinaryNumber.GetSize<TNumber>();
            var span = writer.GetSpan(componentSize * 2);
            var written = 0;
            written += XMathBinaryNumber.Write(span[written..], size.Width);
            written += XMathBinaryNumber.Write(span[written..], size.Height);
            writer.Advance(written);
        }

        /// <summary>
        /// Записывает список <see cref="Size2{TNumber}"/>. <see langword="null"/> и пустой список записываются длиной 0.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="sizes">Записываемый список.</param>
        public static void Write<TNumber>(this IBufferWriter<byte> writer, IReadOnlyList<Size2<TNumber>>? sizes)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = sizes?.Count ?? 0;
            writer.WriteInt32(count);
            for (var i = 0; i < count; i++)
            {
                writer.Write(sizes![i]);
            }
        }
        #endregion

        #region Read methods
        /// <summary>
        /// Читает <see cref="Size2{TNumber}"/> из среза байтов.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущая позиция в срезе.</param>
        /// <returns>Прочитанный размер.</returns>
        public static Size2<TNumber> ReadSize2<TNumber>(this ReadOnlySpan<byte> source, ref int offset)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return new Size2<TNumber>(
                XMathBinaryNumber.Read<TNumber>(source, ref offset),
                XMathBinaryNumber.Read<TNumber>(source, ref offset));
        }

        /// <summary>
        /// Читает массив <see cref="Size2{TNumber}"/>. Длина 0 возвращает пустой массив.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущая позиция в срезе.</param>
        /// <returns>Прочитанный массив.</returns>
        public static Size2<TNumber>[] ReadSize2Array<TNumber>(this ReadOnlySpan<byte> source, ref int offset)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = source.ReadInt32(ref offset);
            XMathBinaryNumber.EnsureCount(count, "Size2");
            if (count == 0)
            {
                return [];
            }

            var sizes = new Size2<TNumber>[count];
            for (var i = 0; i < count; i++)
            {
                sizes[i] = source.ReadSize2<TNumber>(ref offset);
            }

            return sizes;
        }
        #endregion
    }
    /**@}*/
}
