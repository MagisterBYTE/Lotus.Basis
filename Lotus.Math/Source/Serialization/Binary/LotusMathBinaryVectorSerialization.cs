using System.Collections.Generic;
using System.IO;
using System.Numerics;

namespace Lotus.Maths
{
    /** \addtogroup MathSerialization
    *@{*/
    /// <summary>
    /// Методы расширения <see cref="BinaryWriter"/> и <see cref="BinaryReader"/> для векторов.
    /// </summary>
    public static class XMathBinaryVectorSerialization
    {
        #region Write methods
        /// <summary>
        /// Записывает <see cref="Vector2{TNumber}"/>.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Бинарный поток, открытый для записи.</param>
        /// <param name="vector">Записываемый вектор.</param>
        public static void Write<TNumber>(this BinaryWriter writer, in Vector2<TNumber> vector)
            where TNumber : unmanaged, INumber<TNumber>
        {
            XMathBinaryNumber.Write(writer, vector.X);
            XMathBinaryNumber.Write(writer, vector.Y);
        }

        /// <summary>
        /// Записывает список <see cref="Vector2{TNumber}"/>. <see langword="null"/> и пустой список записываются длиной 0.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Бинарный поток, открытый для записи.</param>
        /// <param name="vectors">Записываемый список.</param>
        public static void Write<TNumber>(this BinaryWriter writer, IReadOnlyList<Vector2<TNumber>>? vectors)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = vectors?.Count ?? 0;
            writer.Write(count);
            for (var i = 0; i < count; i++)
            {
                writer.Write(vectors![i]);
            }
        }

        /// <summary>
        /// Записывает <see cref="Vector3{TNumber}"/>.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Бинарный поток, открытый для записи.</param>
        /// <param name="vector">Записываемый вектор.</param>
        public static void Write<TNumber>(this BinaryWriter writer, in Vector3<TNumber> vector)
            where TNumber : unmanaged, INumber<TNumber>
        {
            XMathBinaryNumber.Write(writer, vector.X);
            XMathBinaryNumber.Write(writer, vector.Y);
            XMathBinaryNumber.Write(writer, vector.Z);
        }

        /// <summary>
        /// Записывает список <see cref="Vector3{TNumber}"/>. <see langword="null"/> и пустой список записываются длиной 0.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Бинарный поток, открытый для записи.</param>
        /// <param name="vectors">Записываемый список.</param>
        public static void Write<TNumber>(this BinaryWriter writer, IReadOnlyList<Vector3<TNumber>>? vectors)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = vectors?.Count ?? 0;
            writer.Write(count);
            for (var i = 0; i < count; i++)
            {
                writer.Write(vectors![i]);
            }
        }

        /// <summary>
        /// Записывает <see cref="Vector4{TNumber}"/>.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Бинарный поток, открытый для записи.</param>
        /// <param name="vector">Записываемый вектор.</param>
        public static void Write<TNumber>(this BinaryWriter writer, in Vector4<TNumber> vector)
            where TNumber : unmanaged, INumber<TNumber>
        {
            XMathBinaryNumber.Write(writer, vector.X);
            XMathBinaryNumber.Write(writer, vector.Y);
            XMathBinaryNumber.Write(writer, vector.Z);
            XMathBinaryNumber.Write(writer, vector.W);
        }

        /// <summary>
        /// Записывает список <see cref="Vector4{TNumber}"/>. <see langword="null"/> и пустой список записываются длиной 0.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Бинарный поток, открытый для записи.</param>
        /// <param name="vectors">Записываемый список.</param>
        public static void Write<TNumber>(this BinaryWriter writer, IReadOnlyList<Vector4<TNumber>>? vectors)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = vectors?.Count ?? 0;
            writer.Write(count);
            for (var i = 0; i < count; i++)
            {
                writer.Write(vectors![i]);
            }
        }
        #endregion

        #region Read methods
        /// <summary>
        /// Читает <see cref="Vector2{TNumber}"/>.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="reader">Бинарный поток, открытый для чтения.</param>
        /// <returns>Прочитанный вектор.</returns>
        public static Vector2<TNumber> ReadVector2<TNumber>(this BinaryReader reader)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return new Vector2<TNumber>(XMathBinaryNumber.Read<TNumber>(reader), XMathBinaryNumber.Read<TNumber>(reader));
        }

        /// <summary>
        /// Читает массив <see cref="Vector2{TNumber}"/>. Длина 0 возвращает пустой массив.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="reader">Бинарный поток, открытый для чтения.</param>
        /// <returns>Прочитанный массив.</returns>
        public static Vector2<TNumber>[] ReadVector2Array<TNumber>(this BinaryReader reader)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = reader.ReadInt32();
            XMathBinaryNumber.EnsureCount(count, "Vector2");
            if (count == 0)
            {
                return [];
            }

            var vectors = new Vector2<TNumber>[count];
            for (var i = 0; i < count; i++)
            {
                vectors[i] = reader.ReadVector2<TNumber>();
            }

            return vectors;
        }

        /// <summary>
        /// Читает <see cref="Vector3{TNumber}"/>.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="reader">Бинарный поток, открытый для чтения.</param>
        /// <returns>Прочитанный вектор.</returns>
        public static Vector3<TNumber> ReadVector3<TNumber>(this BinaryReader reader)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return new Vector3<TNumber>(
                XMathBinaryNumber.Read<TNumber>(reader),
                XMathBinaryNumber.Read<TNumber>(reader),
                XMathBinaryNumber.Read<TNumber>(reader));
        }

        /// <summary>
        /// Читает массив <see cref="Vector3{TNumber}"/>. Длина 0 возвращает пустой массив.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="reader">Бинарный поток, открытый для чтения.</param>
        /// <returns>Прочитанный массив.</returns>
        public static Vector3<TNumber>[] ReadVector3Array<TNumber>(this BinaryReader reader)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = reader.ReadInt32();
            XMathBinaryNumber.EnsureCount(count, "Vector3");
            if (count == 0)
            {
                return [];
            }

            var vectors = new Vector3<TNumber>[count];
            for (var i = 0; i < count; i++)
            {
                vectors[i] = reader.ReadVector3<TNumber>();
            }

            return vectors;
        }

        /// <summary>
        /// Читает <see cref="Vector4{TNumber}"/>.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="reader">Бинарный поток, открытый для чтения.</param>
        /// <returns>Прочитанный вектор.</returns>
        public static Vector4<TNumber> ReadVector4<TNumber>(this BinaryReader reader)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return new Vector4<TNumber>(
                XMathBinaryNumber.Read<TNumber>(reader),
                XMathBinaryNumber.Read<TNumber>(reader),
                XMathBinaryNumber.Read<TNumber>(reader),
                XMathBinaryNumber.Read<TNumber>(reader));
        }

        /// <summary>
        /// Читает массив <see cref="Vector4{TNumber}"/>. Длина 0 возвращает пустой массив.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="reader">Бинарный поток, открытый для чтения.</param>
        /// <returns>Прочитанный массив.</returns>
        public static Vector4<TNumber>[] ReadVector4Array<TNumber>(this BinaryReader reader)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = reader.ReadInt32();
            XMathBinaryNumber.EnsureCount(count, "Vector4");
            if (count == 0)
            {
                return [];
            }

            var vectors = new Vector4<TNumber>[count];
            for (var i = 0; i < count; i++)
            {
                vectors[i] = reader.ReadVector4<TNumber>();
            }

            return vectors;
        }
        #endregion
    }
    /**@}*/
}
