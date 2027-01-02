using System;
using System.Buffers;
using System.Collections.Generic;
using System.Numerics;

namespace Lotus.Maths
{
    /** \addtogroup MathSerialization
    *@{*/
    /// <summary>
    /// Методы расширения <see cref="IBufferWriter{T}"/> и <see cref="ReadOnlySpan{T}"/> для векторов.
    /// </summary>
    public static class XMathBinaryBufferVectorSerialization
    {
        #region Write methods
        /// <summary>
        /// Записывает <see cref="Vector2{TNumber}"/> в буфер.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="vector">Записываемый вектор.</param>
        public static void Write<TNumber>(this IBufferWriter<byte> writer, in Vector2<TNumber> vector)
            where TNumber : unmanaged, INumber<TNumber>
        {
            WriteComponents(writer, vector.X, vector.Y);
        }

        /// <summary>
        /// Записывает список <see cref="Vector2{TNumber}"/>. <see langword="null"/> и пустой список записываются длиной 0.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="vectors">Записываемый список.</param>
        public static void Write<TNumber>(this IBufferWriter<byte> writer, IReadOnlyList<Vector2<TNumber>>? vectors)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = vectors?.Count ?? 0;
            writer.WriteInt32(count);
            for (var i = 0; i < count; i++)
            {
                writer.Write(vectors![i]);
            }
        }

        /// <summary>
        /// Записывает <see cref="Vector3{TNumber}"/> в буфер.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="vector">Записываемый вектор.</param>
        public static void Write<TNumber>(this IBufferWriter<byte> writer, in Vector3<TNumber> vector)
            where TNumber : unmanaged, INumber<TNumber>
        {
            WriteComponents(writer, vector.X, vector.Y, vector.Z);
        }

        /// <summary>
        /// Записывает список <see cref="Vector3{TNumber}"/>. <see langword="null"/> и пустой список записываются длиной 0.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="vectors">Записываемый список.</param>
        public static void Write<TNumber>(this IBufferWriter<byte> writer, IReadOnlyList<Vector3<TNumber>>? vectors)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = vectors?.Count ?? 0;
            writer.WriteInt32(count);
            for (var i = 0; i < count; i++)
            {
                writer.Write(vectors![i]);
            }
        }

        /// <summary>
        /// Записывает <see cref="Vector4{TNumber}"/> в буфер.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="vector">Записываемый вектор.</param>
        public static void Write<TNumber>(this IBufferWriter<byte> writer, in Vector4<TNumber> vector)
            where TNumber : unmanaged, INumber<TNumber>
        {
            WriteComponents(writer, vector.X, vector.Y, vector.Z, vector.W);
        }

        /// <summary>
        /// Записывает список <see cref="Vector4{TNumber}"/>. <see langword="null"/> и пустой список записываются длиной 0.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="writer">Приемник байтов.</param>
        /// <param name="vectors">Записываемый список.</param>
        public static void Write<TNumber>(this IBufferWriter<byte> writer, IReadOnlyList<Vector4<TNumber>>? vectors)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = vectors?.Count ?? 0;
            writer.WriteInt32(count);
            for (var i = 0; i < count; i++)
            {
                writer.Write(vectors![i]);
            }
        }
        #endregion

        #region Read methods
        /// <summary>
        /// Читает <see cref="Vector2{TNumber}"/> из среза байтов.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущая позиция в срезе.</param>
        /// <returns>Прочитанный вектор.</returns>
        public static Vector2<TNumber> ReadVector2<TNumber>(this ReadOnlySpan<byte> source, ref int offset)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return new Vector2<TNumber>(
                XMathBinaryNumber.Read<TNumber>(source, ref offset),
                XMathBinaryNumber.Read<TNumber>(source, ref offset));
        }

        /// <summary>
        /// Читает массив <see cref="Vector2{TNumber}"/>. Длина 0 возвращает пустой массив.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущая позиция в срезе.</param>
        /// <returns>Прочитанный массив.</returns>
        public static Vector2<TNumber>[] ReadVector2Array<TNumber>(this ReadOnlySpan<byte> source, ref int offset)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = source.ReadInt32(ref offset);
            XMathBinaryNumber.EnsureCount(count, "Vector2");
            if (count == 0)
            {
                return [];
            }

            var vectors = new Vector2<TNumber>[count];
            for (var i = 0; i < count; i++)
            {
                vectors[i] = source.ReadVector2<TNumber>(ref offset);
            }

            return vectors;
        }

        /// <summary>
        /// Читает <see cref="Vector3{TNumber}"/> из среза байтов.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущая позиция в срезе.</param>
        /// <returns>Прочитанный вектор.</returns>
        public static Vector3<TNumber> ReadVector3<TNumber>(this ReadOnlySpan<byte> source, ref int offset)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return new Vector3<TNumber>(
                XMathBinaryNumber.Read<TNumber>(source, ref offset),
                XMathBinaryNumber.Read<TNumber>(source, ref offset),
                XMathBinaryNumber.Read<TNumber>(source, ref offset));
        }

        /// <summary>
        /// Читает массив <see cref="Vector3{TNumber}"/>. Длина 0 возвращает пустой массив.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущая позиция в срезе.</param>
        /// <returns>Прочитанный массив.</returns>
        public static Vector3<TNumber>[] ReadVector3Array<TNumber>(this ReadOnlySpan<byte> source, ref int offset)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = source.ReadInt32(ref offset);
            XMathBinaryNumber.EnsureCount(count, "Vector3");
            if (count == 0)
            {
                return [];
            }

            var vectors = new Vector3<TNumber>[count];
            for (var i = 0; i < count; i++)
            {
                vectors[i] = source.ReadVector3<TNumber>(ref offset);
            }

            return vectors;
        }

        /// <summary>
        /// Читает <see cref="Vector4{TNumber}"/> из среза байтов.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущая позиция в срезе.</param>
        /// <returns>Прочитанный вектор.</returns>
        public static Vector4<TNumber> ReadVector4<TNumber>(this ReadOnlySpan<byte> source, ref int offset)
            where TNumber : unmanaged, INumber<TNumber>
        {
            return new Vector4<TNumber>(
                XMathBinaryNumber.Read<TNumber>(source, ref offset),
                XMathBinaryNumber.Read<TNumber>(source, ref offset),
                XMathBinaryNumber.Read<TNumber>(source, ref offset),
                XMathBinaryNumber.Read<TNumber>(source, ref offset));
        }

        /// <summary>
        /// Читает массив <see cref="Vector4{TNumber}"/>. Длина 0 возвращает пустой массив.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонентов.</typeparam>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущая позиция в срезе.</param>
        /// <returns>Прочитанный массив.</returns>
        public static Vector4<TNumber>[] ReadVector4Array<TNumber>(this ReadOnlySpan<byte> source, ref int offset)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var count = source.ReadInt32(ref offset);
            XMathBinaryNumber.EnsureCount(count, "Vector4");
            if (count == 0)
            {
                return [];
            }

            var vectors = new Vector4<TNumber>[count];
            for (var i = 0; i < count; i++)
            {
                vectors[i] = source.ReadVector4<TNumber>(ref offset);
            }

            return vectors;
        }
        #endregion

        #region Helpers
        private static void WriteComponents<TNumber>(IBufferWriter<byte> writer, params ReadOnlySpan<TNumber> components)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var componentSize = XMathBinaryNumber.GetSize<TNumber>();
            var span = writer.GetSpan(componentSize * components.Length);
            var written = 0;
            for (var i = 0; i < components.Length; i++)
            {
                written += XMathBinaryNumber.Write(span[written..], components[i]);
            }

            writer.Advance(written);
        }
        #endregion
    }
    /**@}*/
}
