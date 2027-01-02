using System;
using System.Buffers.Binary;
using System.IO;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Lotus.Maths
{
    /** \addtogroup MathSerialization
    *@{*/
    /// <summary>
    /// Запись и чтение числовых компонентов математических структур в формате Little-Endian.
    /// </summary>
    /// <remarks>
    /// Поддерживаются <see cref="float"/>, <see cref="double"/> и <see cref="int"/>.
    /// </remarks>
    internal static class XMathBinaryNumber
    {
        #region Methods
        /// <summary>
        /// Возвращает размер значения <typeparamref name="TNumber"/> в байтах.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонента.</typeparam>
        /// <returns>Размер в байтах.</returns>
        public static int GetSize<TNumber>()
            where TNumber : unmanaged, INumber<TNumber>
        {
            if (typeof(TNumber) == typeof(float))
            {
                return sizeof(float);
            }

            if (typeof(TNumber) == typeof(double))
            {
                return sizeof(double);
            }

            if (typeof(TNumber) == typeof(int))
            {
                return sizeof(int);
            }

            throw CreateUnsupportedException<TNumber>();
        }

        /// <summary>
        /// Записывает число в <see cref="BinaryWriter"/>.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонента.</typeparam>
        /// <param name="writer">Бинарный поток, открытый для записи.</param>
        /// <param name="value">Записываемое значение.</param>
        public static void Write<TNumber>(BinaryWriter writer, TNumber value)
            where TNumber : unmanaged, INumber<TNumber>
        {
            if (typeof(TNumber) == typeof(float))
            {
                writer.Write(Unsafe.BitCast<TNumber, float>(value));
                return;
            }

            if (typeof(TNumber) == typeof(double))
            {
                writer.Write(Unsafe.BitCast<TNumber, double>(value));
                return;
            }

            if (typeof(TNumber) == typeof(int))
            {
                writer.Write(Unsafe.BitCast<TNumber, int>(value));
                return;
            }

            throw CreateUnsupportedException<TNumber>();
        }

        /// <summary>
        /// Читает число из <see cref="BinaryReader"/>.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонента.</typeparam>
        /// <param name="reader">Бинарный поток, открытый для чтения.</param>
        /// <returns>Прочитанное значение.</returns>
        public static TNumber Read<TNumber>(BinaryReader reader)
            where TNumber : unmanaged, INumber<TNumber>
        {
            if (typeof(TNumber) == typeof(float))
            {
                return Unsafe.BitCast<float, TNumber>(reader.ReadSingle());
            }

            if (typeof(TNumber) == typeof(double))
            {
                return Unsafe.BitCast<double, TNumber>(reader.ReadDouble());
            }

            if (typeof(TNumber) == typeof(int))
            {
                return Unsafe.BitCast<int, TNumber>(reader.ReadInt32());
            }

            throw CreateUnsupportedException<TNumber>();
        }

        /// <summary>
        /// Записывает число в срез байтов в формате Little-Endian.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонента.</typeparam>
        /// <param name="destination">Срез для записи.</param>
        /// <param name="value">Записываемое значение.</param>
        /// <returns>Количество записанных байтов.</returns>
        public static int Write<TNumber>(Span<byte> destination, TNumber value)
            where TNumber : unmanaged, INumber<TNumber>
        {
            if (typeof(TNumber) == typeof(float))
            {
                BinaryPrimitives.WriteSingleLittleEndian(destination, Unsafe.BitCast<TNumber, float>(value));
                return sizeof(float);
            }

            if (typeof(TNumber) == typeof(double))
            {
                BinaryPrimitives.WriteDoubleLittleEndian(destination, Unsafe.BitCast<TNumber, double>(value));
                return sizeof(double);
            }

            if (typeof(TNumber) == typeof(int))
            {
                BinaryPrimitives.WriteInt32LittleEndian(destination, Unsafe.BitCast<TNumber, int>(value));
                return sizeof(int);
            }

            throw CreateUnsupportedException<TNumber>();
        }

        /// <summary>
        /// Читает число из среза байтов и сдвигает позицию.
        /// </summary>
        /// <typeparam name="TNumber">Числовой тип компонента.</typeparam>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущая позиция в срезе.</param>
        /// <returns>Прочитанное значение.</returns>
        public static TNumber Read<TNumber>(ReadOnlySpan<byte> source, ref int offset)
            where TNumber : unmanaged, INumber<TNumber>
        {
            var size = GetSize<TNumber>();
            EnsureAvailable(source, offset, size);

            TNumber value;
            if (typeof(TNumber) == typeof(float))
            {
                value = Unsafe.BitCast<float, TNumber>(BinaryPrimitives.ReadSingleLittleEndian(source.Slice(offset, size)));
            }
            else if (typeof(TNumber) == typeof(double))
            {
                value = Unsafe.BitCast<double, TNumber>(BinaryPrimitives.ReadDoubleLittleEndian(source.Slice(offset, size)));
            }
            else if (typeof(TNumber) == typeof(int))
            {
                value = Unsafe.BitCast<int, TNumber>(BinaryPrimitives.ReadInt32LittleEndian(source.Slice(offset, size)));
            }
            else
            {
                throw CreateUnsupportedException<TNumber>();
            }

            offset += size;
            return value;
        }

        /// <summary>
        /// Проверяет, что в срезе достаточно байтов.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="offset">Текущая позиция в срезе.</param>
        /// <param name="requiredBytes">Необходимое количество байтов.</param>
        public static void EnsureAvailable(ReadOnlySpan<byte> source, int offset, int requiredBytes)
        {
            if ((uint)offset > (uint)source.Length || requiredBytes > source.Length - offset)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(source),
                    $"Недостаточно данных в бинарном буфере: требуется {requiredBytes} байт(а), доступно {Math.Max(0, source.Length - offset)}.");
            }
        }

        /// <summary>
        /// Читает длину коллекции. Отрицательная длина недопустима.
        /// </summary>
        /// <param name="count">Прочитанная длина.</param>
        /// <param name="typeName">Имя элемента коллекции.</param>
        public static void EnsureCount(int count, string typeName)
        {
            if (count < 0)
            {
                throw new InvalidDataException($"Отрицательная длина коллекции {typeName}: {count}.");
            }
        }

        private static NotSupportedException CreateUnsupportedException<TNumber>()
        {
            return new NotSupportedException(
                $"Бинарная сериализация типа {typeof(TNumber).Name} не поддерживается. Ожидались float, double или int.");
        }
        #endregion
    }
    /**@}*/
}
