using System.Collections.Generic;
using System.IO;
using System.Numerics;

namespace Lotus.Maths
{
    /** \addtogroup MathSerialization
    *@{*/
    /// <summary>
    /// Методы расширения <see cref="BinaryWriter"/> и <see cref="BinaryReader"/> для <see cref="Rect2{TNumber}"/>.
    /// </summary>
    public static class XMathBinaryRect2Serialization
    {
        #region Write methods
        /// <summary>
        /// Записывает <see cref="Rect2{TNumber}"/> в порядке X, Y, Width, Height.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Бинарный поток, открытый для записи.</param>
        /// <param name="rect">Записываемый прямоугольник.</param>
        public static void Write<TNumber>(this BinaryWriter writer, in Rect2<TNumber> rect)
            where TNumber : unmanaged, INumber<TNumber>
        {
            XMathBinaryNumber.Write(writer, rect.X);
            XMathBinaryNumber.Write(writer, rect.Y);
            XMathBinaryNumber.Write(writer, rect.Width);
            XMathBinaryNumber.Write(writer, rect.Height);
        }

        /// <summary>
        /// Записывает список <see cref="Rect2{TNumber}"/>. <see langword="null"/> и пустой список записываются длиной 0.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Бинарный поток, открытый для записи.</param>
        /// <param name="rects">Записываемый список.</param>
        public static void Write<TNumber>(this BinaryWriter writer, IReadOnlyList<Rect2<TNumber>>? rects)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = rects?.Count ?? 0;
            writer.Write(count);
            for (var i = 0; i < count; i++)
            {
                writer.Write(rects![i]);
            }
        }
        #endregion

        #region Read methods
        /// <summary>
        /// Читает <see cref="Rect2{TNumber}"/>.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="reader">Бинарный поток, открытый для чтения.</param>
        /// <returns>Прочитанный прямоугольник.</returns>
        public static Rect2<TNumber> ReadRect2<TNumber>(this BinaryReader reader)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return new Rect2<TNumber>(
                XMathBinaryNumber.Read<TNumber>(reader),
                XMathBinaryNumber.Read<TNumber>(reader),
                XMathBinaryNumber.Read<TNumber>(reader),
                XMathBinaryNumber.Read<TNumber>(reader));
        }

        /// <summary>
        /// Читает массив <see cref="Rect2{TNumber}"/>. Длина 0 возвращает пустой массив.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="reader">Бинарный поток, открытый для чтения.</param>
        /// <returns>Прочитанный массив.</returns>
        public static Rect2<TNumber>[] ReadRect2Array<TNumber>(this BinaryReader reader)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = reader.ReadInt32();
            XMathBinaryNumber.EnsureCount(count, "Rect2");
            if (count == 0)
            {
                return [];
            }

            var rects = new Rect2<TNumber>[count];
            for (var i = 0; i < count; i++)
            {
                rects[i] = reader.ReadRect2<TNumber>();
            }

            return rects;
        }
        #endregion
    }
    /**@}*/
}
