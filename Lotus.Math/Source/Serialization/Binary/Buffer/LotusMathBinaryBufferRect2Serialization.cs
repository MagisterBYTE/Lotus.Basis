using System;
using System.Buffers;
using System.Collections.Generic;
using System.Numerics;

namespace Lotus.Maths
{
    /** \addtogroup MathSerialization
    *@{*/
    /// <summary>
    /// Методы расширения <see cref="IBufferWriter{T}"/> и <see cref="ReadOnlySpan{T}"/> для <see cref="Rect2{TNumber}"/>.
    /// </summary>
    public static class XMathBinaryBufferRect2Serialization
    {
        #region Write methods
        /// <summary>
        /// Записывает <see cref="Rect2{TNumber}"/> в буфер в порядке X, Y, Width, Height.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="rect">Записываемый прямоугольник.</param>
        public static void Write<TNumber>(this IBufferWriter<byte> writer, in Rect2<TNumber> rect)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var componentSize = XMathBinaryNumber.GetSize<TNumber>();
            var span = writer.GetSpan(componentSize * 4);
            var written = 0;
            written += XMathBinaryNumber.Write(span[written..], rect.X);
            written += XMathBinaryNumber.Write(span[written..], rect.Y);
            written += XMathBinaryNumber.Write(span[written..], rect.Width);
            written += XMathBinaryNumber.Write(span[written..], rect.Height);
            writer.Advance(written);
        }

        /// <summary>
        /// Записывает список <see cref="Rect2{TNumber}"/>. <see langword="null"/> и пустой список записываются длиной 0.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="rects">Записываемый список.</param>
        public static void Write<TNumber>(this IBufferWriter<byte> writer, IReadOnlyList<Rect2<TNumber>>? rects)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = rects?.Count ?? 0;
            writer.WriteInt32(count);
            for (var i = 0; i < count; i++)
            {
                writer.Write(rects![i]);
            }
        }
        #endregion

        #region Read methods
        /// <summary>
        /// Читает <see cref="Rect2{TNumber}"/> из среза байтов.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущая позиция в срезе.</param>
        /// <returns>Прочитанный прямоугольник.</returns>
        public static Rect2<TNumber> ReadRect2<TNumber>(this ReadOnlySpan<byte> source, ref int offset)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return new Rect2<TNumber>(
                XMathBinaryNumber.Read<TNumber>(source, ref offset),
                XMathBinaryNumber.Read<TNumber>(source, ref offset),
                XMathBinaryNumber.Read<TNumber>(source, ref offset),
                XMathBinaryNumber.Read<TNumber>(source, ref offset));
        }

        /// <summary>
        /// Читает массив <see cref="Rect2{TNumber}"/>. Длина 0 возвращает пустой массив.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущая позиция в срезе.</param>
        /// <returns>Прочитанный массив.</returns>
        public static Rect2<TNumber>[] ReadRect2Array<TNumber>(this ReadOnlySpan<byte> source, ref int offset)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = source.ReadInt32(ref offset);
            XMathBinaryNumber.EnsureCount(count, "Rect2");
            if (count == 0)
            {
                return [];
            }

            var rects = new Rect2<TNumber>[count];
            for (var i = 0; i < count; i++)
            {
                rects[i] = source.ReadRect2<TNumber>(ref offset);
            }

            return rects;
        }
        #endregion
    }
    /**@}*/
}
