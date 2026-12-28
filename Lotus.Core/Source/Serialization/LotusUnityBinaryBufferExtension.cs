#if UNITY_2017_1_OR_NEWER
using System;
using System.Buffers;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// Статический класс, реализующий методы расширения для чтения и записи базовых структур Unity
    /// в <see cref="IBufferWriter{T}"/> и <see cref="ReadOnlySpan{T}"/> в формате Little-Endian.
    /// </summary>
    public static class XBinaryBufferUnityExtension
    {
        #region Write Unity primitives
        /// <summary>
        /// Записывает вектор 2D в буфер.
        /// </summary>
        /// <param name="writer">Приемник байтов (например, <see cref="ArrayBufferWriter{T}"/> или сетевой пайплайн).</param>
        /// <param name="value">Значение вектора 2D.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteVector2(this IBufferWriter<byte> writer, Vector2 value)
        {
            var span = writer.GetSpan(sizeof(float) * 2);
            BinaryPrimitives.WriteSingleLittleEndian(span, value.x);
            BinaryPrimitives.WriteSingleLittleEndian(span.Slice(4), value.y);
            writer.Advance(sizeof(float) * 2);
        }

        /// <summary>
        /// Записывает вектор 3D в буфер.
        /// </summary>
        /// <param name="writer">Приемник байтов (например, <see cref="ArrayBufferWriter{T}"/> или сетевой пайплайн).</param>
        /// <param name="value">Значение вектора 3D.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteVector3(this IBufferWriter<byte> writer, Vector3 value)
        {
            var span = writer.GetSpan(sizeof(float) * 3);
            BinaryPrimitives.WriteSingleLittleEndian(span, value.x);
            BinaryPrimitives.WriteSingleLittleEndian(span.Slice(4), value.y);
            BinaryPrimitives.WriteSingleLittleEndian(span.Slice(8), value.z);
            writer.Advance(sizeof(float) * 3);
        }

        /// <summary>
        /// Записывает кватернион в буфер.
        /// </summary>
        /// <param name="writer">Приемник байтов (например, <see cref="ArrayBufferWriter{T}"/> или сетевой пайплайн).</param>
        /// <param name="value">Значение кватерниона.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteQuaternion(this IBufferWriter<byte> writer, Quaternion value)
        {
            var span = writer.GetSpan(sizeof(float) * 4);
            BinaryPrimitives.WriteSingleLittleEndian(span, value.x);
            BinaryPrimitives.WriteSingleLittleEndian(span.Slice(4), value.y);
            BinaryPrimitives.WriteSingleLittleEndian(span.Slice(8), value.z);
            BinaryPrimitives.WriteSingleLittleEndian(span.Slice(12), value.w);
            writer.Advance(sizeof(float) * 4);
        }

        /// <summary>
        /// Записывает цвет 32-bit в буфер.
        /// </summary>
        /// <param name="writer">Приемник байтов (например, <see cref="ArrayBufferWriter{T}"/> или сетевой пайплайн).</param>
        /// <param name="value">Значение цвета 32-bit.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteColor32(this IBufferWriter<byte> writer, Color32 value)
        {
            var span = writer.GetSpan(4);
            span[0] = value.r;
            span[1] = value.g;
            span[2] = value.b;
            span[3] = value.a;
            writer.Advance(4);
        }
        #endregion

        #region Read Unity primitives
        /// <summary>
        /// Читает вектор 2D из среза байтов.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Сдвиг в срезе байтов.</param>
        /// <returns>Значение вектора 2D.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 ReadVector2(this ReadOnlySpan<byte> source, ref int offset)
        {
            EnsureAvailable(source, offset, sizeof(float) * 2);
            var x = BinaryPrimitives.ReadSingleLittleEndian(source.Slice(offset, 4));
            var y = BinaryPrimitives.ReadSingleLittleEndian(source.Slice(offset + 4, 4));
            offset += sizeof(float) * 2;
            return new Vector2(x, y);
        }

        /// <summary>
        /// Читает вектор 3D из среза байтов.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Сдвиг в срезе байтов.</param>
        /// <returns>Значение вектора 3D.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 ReadVector3(this ReadOnlySpan<byte> source, ref int offset)
        {
            EnsureAvailable(source, offset, sizeof(float) * 3);
            var x = BinaryPrimitives.ReadSingleLittleEndian(source.Slice(offset, 4));
            var y = BinaryPrimitives.ReadSingleLittleEndian(source.Slice(offset + 4, 4));
            var z = BinaryPrimitives.ReadSingleLittleEndian(source.Slice(offset + 8, 4));
            offset += sizeof(float) * 3;
            return new Vector3(x, y, z);
        }

        /// <summary>
        /// Читает кватернион из среза байтов.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Сдвиг в срезе байтов.</param>
        /// <returns>Значение кватерниона.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Quaternion ReadQuaternion(this ReadOnlySpan<byte> source, ref int offset)
        {
            EnsureAvailable(source, offset, sizeof(float) * 4);
            var x = BinaryPrimitives.ReadSingleLittleEndian(source.Slice(offset, 4));
            var y = BinaryPrimitives.ReadSingleLittleEndian(source.Slice(offset + 4, 4));
            var z = BinaryPrimitives.ReadSingleLittleEndian(source.Slice(offset + 8, 4));
            var w = BinaryPrimitives.ReadSingleLittleEndian(source.Slice(offset + 12, 4));
            offset += sizeof(float) * 4;
            return new Quaternion(x, y, z, w);
        }

        /// <summary>
        /// Читает цвет 32-bit из среза байтов.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Сдвиг в срезе байтов.</param>
        /// <returns>Значение цвета 32-bit.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Color32 ReadColor32(this ReadOnlySpan<byte> source, ref int offset)
        {
            EnsureAvailable(source, offset, 4);
            var color = new Color32(source[offset], source[offset + 1], source[offset + 2], source[offset + 3]);
            offset += 4;
            return color;
        }
        #endregion

        #region Helpers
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
#endif
