using System.Collections.Generic;
using System.IO;
using System.Numerics;

namespace Lotus.Maths
{
    /** \addtogroup MathSerialization
    *@{*/
    /// <summary>
    /// Методы расширения <see cref="BinaryWriter"/> и <see cref="BinaryReader"/> для <see cref="Size2{TNumber}"/>.
    /// </summary>
    public static class XMathBinarySize2Serialization
    {
        #region Write methods
        /// <summary>
        /// Записывает <see cref="Size2{TNumber}"/> в порядке Width, Height.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Бинарный поток, открытый для записи.</param>
        /// <param name="size">Записываемый размер.</param>
        public static void Write<TNumber>(this BinaryWriter writer, in Size2<TNumber> size)
            where TNumber : unmanaged, INumber<TNumber>
        {
            XMathBinaryNumber.Write(writer, size.Width);
            XMathBinaryNumber.Write(writer, size.Height);
        }

        /// <summary>
        /// Записывает список <see cref="Size2{TNumber}"/>. <see langword="null"/> и пустой список записываются длиной 0.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Бинарный поток, открытый для записи.</param>
        /// <param name="sizes">Записываемый список.</param>
        public static void Write<TNumber>(this BinaryWriter writer, IReadOnlyList<Size2<TNumber>>? sizes)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = sizes?.Count ?? 0;
            writer.Write(count);
            for (var i = 0; i < count; i++)
            {
                writer.Write(sizes![i]);
            }
        }
        #endregion

        #region Read methods
        /// <summary>
        /// Читает <see cref="Size2{TNumber}"/>.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="reader">Бинарный поток, открытый для чтения.</param>
        /// <returns>Прочитанный размер.</returns>
        public static Size2<TNumber> ReadSize2<TNumber>(this BinaryReader reader)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return new Size2<TNumber>(XMathBinaryNumber.Read<TNumber>(reader), XMathBinaryNumber.Read<TNumber>(reader));
        }

        /// <summary>
        /// Читает массив <see cref="Size2{TNumber}"/>. Длина 0 возвращает пустой массив.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="reader">Бинарный поток, открытый для чтения.</param>
        /// <returns>Прочитанный массив.</returns>
        public static Size2<TNumber>[] ReadSize2Array<TNumber>(this BinaryReader reader)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = reader.ReadInt32();
            XMathBinaryNumber.EnsureCount(count, "Size2");
            if (count == 0)
            {
                return [];
            }

            var sizes = new Size2<TNumber>[count];
            for (var i = 0; i < count; i++)
            {
                sizes[i] = reader.ReadSize2<TNumber>();
            }

            return sizes;
        }
        #endregion
    }
    /**@}*/
}
