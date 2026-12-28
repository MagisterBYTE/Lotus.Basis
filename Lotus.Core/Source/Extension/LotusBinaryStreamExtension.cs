using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Lotus.Core
{
    /** \addtogroup CoreExtension
    *@{*/
    /// <summary>
    /// Статический класс, реализующий методы расширения для <see cref="BinaryWriter"/> и <see cref="BinaryReader"/>.
    /// Оптимизирован под .NET 10 с использованием <see cref="Span{T}"/> и <see cref="MemoryMarshal"/>.
    /// </summary>
    public static class XBinaryStreamExtension
    {
        #region Const
        /// <summary>
        /// Нулевые данные по значению в контексте записи/чтения ссылочных объектов бинарного потока.
        /// </summary>
        public const int ZERO_DATA = -1;

        /// <summary>
        /// Существующие данные по значению в контексте записи/чтения ссылочных объектов бинарного потока.
        /// </summary>
        public const int EXIST_DATA = 1;

        /// <summary>
        /// Метка успешности.
        /// </summary>
        public const int SUCCESS_LABEL = 198418;
        #endregion

        #region Single Value Write / Read
        /// <summary>
        /// Запись структуры <see cref="DateTime"/> с сохранением <see cref="DateTimeKind"/>.
        /// </summary>
        /// <param name="writer">Средство записи данных в бинарном формате.</param>
        /// <param name="dateTime">Дата и время.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Write(this BinaryWriter writer, DateTime dateTime)
        {
            ArgumentNullException.ThrowIfNull(writer);
            writer.Write(dateTime.ToBinary());
        }

        /// <summary>
        /// Чтение структуры <see cref="DateTime"/> с восстановлением <see cref="DateTimeKind"/>.
        /// </summary>
        /// <param name="reader">Средство чтения данных в бинарном формате.</param>
        /// <returns>Объект <see cref="DateTime"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTime ReadDateTime(this BinaryReader reader)
        {
            ArgumentNullException.ThrowIfNull(reader);
            return DateTime.FromBinary(reader.ReadInt64());
        }

        /// <summary>
        /// Запись структуры <see cref="DateTimeOffset"/> (тики UTC и смещение в минутах).
        /// </summary>
        /// <param name="writer">Средство записи данных в бинарном формате.</param>
        /// <param name="dateTimeOffset">Дата и время со смещением.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Write(this BinaryWriter writer, DateTimeOffset dateTimeOffset)
        {
            ArgumentNullException.ThrowIfNull(writer);
            writer.Write(dateTimeOffset.Ticks);
            writer.Write((short)dateTimeOffset.Offset.TotalMinutes);
        }

        /// <summary>
        /// Чтение структуры <see cref="DateTimeOffset"/>.
        /// </summary>
        /// <param name="reader">Средство чтения данных в бинарном формате.</param>
        /// <returns>Объект <see cref="DateTimeOffset"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static DateTimeOffset ReadDateTimeOffset(this BinaryReader reader)
        {
            ArgumentNullException.ThrowIfNull(reader);
            var ticks = reader.ReadInt64();
            var offsetMinutes = reader.ReadInt16();
            return new DateTimeOffset(ticks, TimeSpan.FromMinutes(offsetMinutes));
        }

        /// <summary>
        /// Запись структуры <see cref="TimeSpan"/>.
        /// </summary>
        /// <param name="writer">Средство записи данных в бинарном формате.</param>
        /// <param name="timeSpan">Интервал времени.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Write(this BinaryWriter writer, TimeSpan timeSpan)
        {
            ArgumentNullException.ThrowIfNull(writer);
            writer.Write(timeSpan.Ticks);
        }

        /// <summary>
        /// Чтение структуры <see cref="TimeSpan"/>.
        /// </summary>
        /// <param name="reader">Средство чтения данных в бинарном формате.</param>
        /// <returns>Объект <see cref="TimeSpan"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TimeSpan ReadTimeSpan(this BinaryReader reader)
        {
            ArgumentNullException.ThrowIfNull(reader);
            return TimeSpan.FromTicks(reader.ReadInt64());
        }

        /// <summary>
        /// Запись структуры <see cref="Guid"/> (16 байт без аллокации массива).
        /// </summary>
        /// <param name="writer">Средство записи данных в бинарном формате.</param>
        /// <param name="guid">Уникальный идентификатор.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Write(this BinaryWriter writer, Guid guid)
        {
            ArgumentNullException.ThrowIfNull(writer);
            Span<byte> buffer = stackalloc byte[16];
            guid.TryWriteBytes(buffer);
            writer.Write(buffer);
        }

        /// <summary>
        /// Чтение структуры <see cref="Guid"/> (16 байт без аллокации массива).
        /// </summary>
        /// <param name="reader">Средство чтения данных в бинарном формате.</param>
        /// <returns>Объект <see cref="Guid"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Guid ReadGuid(this BinaryReader reader)
        {
            ArgumentNullException.ThrowIfNull(reader);
            Span<byte> buffer = stackalloc byte[16];
            reader.ReadExactly(buffer);
            return new Guid(buffer);
        }
        #endregion

        #region Specialized Write Methods
        /// <summary>
        /// Запись списка целых значений без префикса длины.
        /// </summary>
        /// <param name="writer">Средство записи данных в бинарном формате.</param>
        /// <param name="integers">Список целых значений.</param>
        public static void Write(this BinaryWriter writer, IList<int>? integers)
        {
            ArgumentNullException.ThrowIfNull(writer);

            if (integers == null || integers.Count == 0)
            {
                return;
            }

            if (integers is int[] array)
            {
                WriteUnmanagedSpan(writer, array.AsSpan());
                return;
            }

            if (integers is List<int> list)
            {
                WriteUnmanagedSpan(writer, CollectionsMarshal.AsSpan(list));
                return;
            }

            for (var i = 0; i < integers.Count; i++)
            {
                writer.Write(integers[i]);
            }
        }

        /// <summary>
        /// Запись списка вещественных значений одинарной точности без префикса длины.
        /// </summary>
        /// <param name="writer">Средство записи данных в бинарном формате.</param>
        /// <param name="floats">Список вещественных значений одинарной точности.</param>
        public static void Write(this BinaryWriter writer, IList<float>? floats)
        {
            ArgumentNullException.ThrowIfNull(writer);

            if (floats == null || floats.Count == 0)
            {
                return;
            }

            if (floats is float[] array)
            {
                WriteUnmanagedSpan(writer, array.AsSpan());
                return;
            }

            if (floats is List<float> list)
            {
                WriteUnmanagedSpan(writer, CollectionsMarshal.AsSpan(list));
                return;
            }

            for (var i = 0; i < floats.Count; i++)
            {
                writer.Write(floats[i]);
            }
        }

        /// <summary>
        /// Запись списка вещественных значений двойной точности без префикса длины.
        /// </summary>
        /// <param name="writer">Средство записи данных в бинарном формате.</param>
        /// <param name="doubles">Список вещественных значений двойной точности.</param>
        public static void Write(this BinaryWriter writer, IList<double>? doubles)
        {
            ArgumentNullException.ThrowIfNull(writer);

            if (doubles == null || doubles.Count == 0)
            {
                return;
            }

            if (doubles is double[] array)
            {
                WriteUnmanagedSpan(writer, array.AsSpan());
                return;
            }

            if (doubles is List<double> list)
            {
                WriteUnmanagedSpan(writer, CollectionsMarshal.AsSpan(list));
                return;
            }

            for (var i = 0; i < doubles.Count; i++)
            {
                writer.Write(doubles[i]);
            }
        }

        /// <summary>
        /// Запись области памяти неуправляемых значений (<see cref="ReadOnlySpan{T}"/>) одним блоком без аллокаций.
        /// </summary>
        /// <typeparam name="TUnmanaged">Неуправляемый тип элемента.</typeparam>
        /// <param name="writer">Средство записи данных в бинарном формате.</param>
        /// <param name="span">Область памяти для записи.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteUnmanagedSpan<TUnmanaged>(this BinaryWriter writer, ReadOnlySpan<TUnmanaged> span)
            where TUnmanaged : unmanaged
        {
            ArgumentNullException.ThrowIfNull(writer);

            if (span.IsEmpty)
            {
                return;
            }

            writer.Write(MemoryMarshal.AsBytes(span));
        }

        /// <summary>
        /// Запись списка примитивных и базовых типов данных без boxing.
        /// Поддерживаются: все числовые типы, <see cref="bool"/>, <see cref="char"/>, <see cref="decimal"/>,
        /// <see cref="Enum"/> (любого базового размера), <see cref="Guid"/>, <see cref="TimeSpan"/>,
        /// <see cref="DateTime"/>, <see cref="DateTimeOffset"/> и <see cref="string"/>.
        /// </summary>
        /// <typeparam name="TPrimitive">Тип элемента списка.</typeparam>
        /// <param name="writer">Средство записи данных в бинарном формате.</param>
        /// <param name="primitives">Список данных.</param>
        public static void Write<TPrimitive>(this BinaryWriter writer, IList<TPrimitive>? primitives)
        {
            ArgumentNullException.ThrowIfNull(writer);

            if (primitives == null || primitives.Count == 0)
            {
                return;
            }

            var typeItem = typeof(TPrimitive);

            // Быстрый zero-allocation путь для массивов и List<T> неуправляемых типов
            if (!RuntimeHelpers.IsReferenceOrContainsReferences<TPrimitive>() &&
                typeItem != typeof(DateTime) &&
                typeItem != typeof(DateTimeOffset) &&
                typeItem != typeof(decimal))
            {
                if (primitives is TPrimitive[] arr)
                {
                    writer.Write(MemoryMarshal.CreateReadOnlySpan(
                        ref Unsafe.As<TPrimitive, byte>(ref MemoryMarshal.GetArrayDataReference(arr)),
                        arr.Length * Unsafe.SizeOf<TPrimitive>()));
                    return;
                }

                if (primitives is List<TPrimitive> list)
                {
                    var span = CollectionsMarshal.AsSpan(list);
                    writer.Write(MemoryMarshal.CreateReadOnlySpan(
                        ref Unsafe.As<TPrimitive, byte>(ref MemoryMarshal.GetReference(span)),
                        span.Length * Unsafe.SizeOf<TPrimitive>()));
                    return;
                }
            }

            // Перечисления любого базового целочисленного типа (byte, short, int, long и т.д.)
            if (typeItem.IsEnum)
            {
                var size = Unsafe.SizeOf<TPrimitive>();
                for (var i = 0; i < primitives.Count; i++)
                {
                    var item = primitives[i];
                    switch (size)
                    {
                        case 1:
                            writer.Write(Unsafe.As<TPrimitive, byte>(ref item));
                            break;
                        case 2:
                            writer.Write(Unsafe.As<TPrimitive, short>(ref item));
                            break;
                        case 4:
                            writer.Write(Unsafe.As<TPrimitive, int>(ref item));
                            break;
                        case 8:
                            writer.Write(Unsafe.As<TPrimitive, long>(ref item));
                            break;
                        default:
                            throw new NotSupportedException($"Неподдерживаемый размер перечисления: {size}");
                    }
                }
                return;
            }

            if (typeItem == typeof(Guid))
            {
                var list = (IList<Guid>)primitives;
                for (var i = 0; i < list.Count; i++)
                {
                    writer.Write(list[i]);
                }
                return;
            }

            if (typeItem == typeof(TimeSpan))
            {
                var list = (IList<TimeSpan>)primitives;
                for (var i = 0; i < list.Count; i++)
                {
                    writer.Write(list[i]);
                }
                return;
            }

            if (typeItem == typeof(DateTimeOffset))
            {
                var list = (IList<DateTimeOffset>)primitives;
                for (var i = 0; i < list.Count; i++)
                {
                    writer.Write(list[i]);
                }
                return;
            }

            switch (Type.GetTypeCode(typeItem))
            {
                case TypeCode.Boolean:
                    {
                        var list = (IList<bool>)primitives;
                        for (var i = 0; i < list.Count; i++) writer.Write(list[i]);
                        break;
                    }
                case TypeCode.Char:
                    {
                        var list = (IList<char>)primitives;
                        for (var i = 0; i < list.Count; i++) writer.Write(list[i]);
                        break;
                    }
                case TypeCode.SByte:
                    {
                        var list = (IList<sbyte>)primitives;
                        for (var i = 0; i < list.Count; i++) writer.Write(list[i]);
                        break;
                    }
                case TypeCode.Byte:
                    {
                        var list = (IList<byte>)primitives;
                        for (var i = 0; i < list.Count; i++) writer.Write(list[i]);
                        break;
                    }
                case TypeCode.Int16:
                    {
                        var list = (IList<short>)primitives;
                        for (var i = 0; i < list.Count; i++) writer.Write(list[i]);
                        break;
                    }
                case TypeCode.UInt16:
                    {
                        var list = (IList<ushort>)primitives;
                        for (var i = 0; i < list.Count; i++) writer.Write(list[i]);
                        break;
                    }
                case TypeCode.Int32:
                    {
                        var list = (IList<int>)primitives;
                        for (var i = 0; i < list.Count; i++) writer.Write(list[i]);
                        break;
                    }
                case TypeCode.UInt32:
                    {
                        var list = (IList<uint>)primitives;
                        for (var i = 0; i < list.Count; i++) writer.Write(list[i]);
                        break;
                    }
                case TypeCode.Int64:
                    {
                        var list = (IList<long>)primitives;
                        for (var i = 0; i < list.Count; i++) writer.Write(list[i]);
                        break;
                    }
                case TypeCode.UInt64:
                    {
                        var list = (IList<ulong>)primitives;
                        for (var i = 0; i < list.Count; i++) writer.Write(list[i]);
                        break;
                    }
                case TypeCode.Single:
                    {
                        var list = (IList<float>)primitives;
                        for (var i = 0; i < list.Count; i++) writer.Write(list[i]);
                        break;
                    }
                case TypeCode.Double:
                    {
                        var list = (IList<double>)primitives;
                        for (var i = 0; i < list.Count; i++) writer.Write(list[i]);
                        break;
                    }
                case TypeCode.Decimal:
                    {
                        var list = (IList<decimal>)primitives;
                        for (var i = 0; i < list.Count; i++) writer.Write(list[i]);
                        break;
                    }
                case TypeCode.DateTime:
                    {
                        var list = (IList<DateTime>)primitives;
                        for (var i = 0; i < list.Count; i++) writer.Write(list[i]);
                        break;
                    }
                case TypeCode.String:
                    {
                        var list = (IList<string>)primitives;
                        for (var i = 0; i < list.Count; i++)
                        {
                            var str = list[i];
                            if (str is null)
                            {
                                writer.Write(false);
                            }
                            else
                            {
                                writer.Write(true);
                                writer.Write(str);
                            }
                        }
                        break;
                    }
                default:
                    throw new NotSupportedException($"Тип '{typeItem.FullName}' не поддерживается методом Write<TPrimitive>.");
            }
        }
        #endregion

        #region Specialized Read Methods
        /// <summary>
        /// Чтение массива целых значений заданной длины одним блоком без промежуточных аллокаций.
        /// </summary>
        /// <param name="reader">Средство чтения данных в бинарном формате.</param>
        /// <param name="count">Количество элементов.</param>
        /// <returns>Массив целых значений.</returns>
        public static int[] ReadIntegers(this BinaryReader reader, int count)
        {
            return reader.ReadUnmanagedArray<int>(count);
        }

        /// <summary>
        /// Чтение массива вещественных значений одинарной точности заданной длины одним блоком без промежуточных аллокаций.
        /// </summary>
        /// <param name="reader">Средство чтения данных в бинарном формате.</param>
        /// <param name="count">Количество элементов.</param>
        /// <returns>Массив вещественных значений одинарной точности.</returns>
        public static float[] ReadFloats(this BinaryReader reader, int count)
        {
            return reader.ReadUnmanagedArray<float>(count);
        }

        /// <summary>
        /// Чтение массива вещественных значений двойной точности заданной длины одним блоком без промежуточных аллокаций.
        /// </summary>
        /// <param name="reader">Средство чтения данных в бинарном формате.</param>
        /// <param name="count">Количество элементов.</param>
        /// <returns>Массив вещественных значений двойной точности.</returns>
        public static double[] ReadDoubles(this BinaryReader reader, int count)
        {
            return reader.ReadUnmanagedArray<double>(count);
        }

        /// <summary>
        /// Чтение массива неуправляемых структур (<typeparamref name="TUnmanaged"/>) одним блоком напрямую в целевой массив.
        /// При нехватке данных в потоке выбрасывает <see cref="EndOfStreamException"/>.
        /// </summary>
        /// <typeparam name="TUnmanaged">Неуправляемый тип элемента.</typeparam>
        /// <param name="reader">Средство чтения данных в бинарном формате.</param>
        /// <param name="count">Количество элементов.</param>
        /// <returns>Прочитанный массив.</returns>
        public static TUnmanaged[] ReadUnmanagedArray<TUnmanaged>(this BinaryReader reader, int count)
            where TUnmanaged : unmanaged
        {
            ArgumentNullException.ThrowIfNull(reader);
            ArgumentOutOfRangeException.ThrowIfNegative(count);

            if (count == 0)
            {
                return [];
            }

            var result = new TUnmanaged[count];
            reader.ReadExactly(MemoryMarshal.AsBytes(result.AsSpan()));
            return result;
        }

        /// <summary>
        /// Чтение массива примитивных и базовых типов данных заданной длины без boxing и промежуточных буферов.
        /// </summary>
        /// <typeparam name="TPrimitive">Тип элемента массива.</typeparam>
        /// <param name="reader">Средство чтения данных в бинарном формате.</param>
        /// <param name="count">Количество элементов.</param>
        /// <returns>Массив прочитанных данных.</returns>
        public static TPrimitive[] ReadPrimitives<TPrimitive>(this BinaryReader reader, int count)
        {
            ArgumentNullException.ThrowIfNull(reader);
            ArgumentOutOfRangeException.ThrowIfNegative(count);

            if (count == 0)
            {
                return [];
            }

            var typeItem = typeof(TPrimitive);
            var primitives = new TPrimitive[count];

            // Перечисления любого базового размера (1, 2, 4, 8 байт)
            if (typeItem.IsEnum)
            {
                var size = Unsafe.SizeOf<TPrimitive>();
                var byteSpan = MemoryMarshal.CreateSpan(
                    ref Unsafe.As<TPrimitive, byte>(ref MemoryMarshal.GetArrayDataReference(primitives)),
                    count * size);
                reader.ReadExactly(byteSpan);
                return primitives;
            }

            if (typeItem == typeof(Guid))
            {
                var span = MemoryMarshal.CreateSpan(
                    ref Unsafe.As<TPrimitive, byte>(ref MemoryMarshal.GetArrayDataReference(primitives)),
                    count * 16);
                reader.ReadExactly(span);
                return primitives;
            }

            if (typeItem == typeof(TimeSpan))
            {
                var span = MemoryMarshal.CreateSpan(
                    ref Unsafe.As<TPrimitive, byte>(ref MemoryMarshal.GetArrayDataReference(primitives)),
                    count * sizeof(long));
                reader.ReadExactly(span);
                return primitives;
            }

            if (typeItem == typeof(DateTimeOffset))
            {
                var arr = (DateTimeOffset[])(object)primitives;
                for (var i = 0; i < count; i++)
                {
                    arr[i] = reader.ReadDateTimeOffset();
                }
                return primitives;
            }

            switch (Type.GetTypeCode(typeItem))
            {
                case TypeCode.Boolean:
                case TypeCode.Char:
                case TypeCode.SByte:
                case TypeCode.Byte:
                case TypeCode.Int16:
                case TypeCode.UInt16:
                case TypeCode.Int32:
                case TypeCode.UInt32:
                case TypeCode.Int64:
                case TypeCode.UInt64:
                case TypeCode.Single:
                case TypeCode.Double:
                    {
                        var byteSpan = MemoryMarshal.CreateSpan(
                            ref Unsafe.As<TPrimitive, byte>(ref MemoryMarshal.GetArrayDataReference(primitives)),
                            count * Unsafe.SizeOf<TPrimitive>());
                        reader.ReadExactly(byteSpan);
                        break;
                    }
                case TypeCode.Decimal:
                    {
                        // Decimal не является примитивом CLR для Buffer.BlockCopy — читаем через BinaryReader.ReadDecimal()
                        var arr = (decimal[])(object)primitives;
                        for (var i = 0; i < count; i++)
                        {
                            arr[i] = reader.ReadDecimal();
                        }
                        break;
                    }
                case TypeCode.DateTime:
                    {
                        var arr = (DateTime[])(object)primitives;
                        for (var i = 0; i < count; i++)
                        {
                            arr[i] = reader.ReadDateTime();
                        }
                        break;
                    }
                case TypeCode.String:
                    {
                        var arr = (string?[])(object)primitives;
                        for (var i = 0; i < count; i++)
                        {
                            var hasValue = reader.ReadBoolean();
                            arr[i] = hasValue ? reader.ReadString() : null;
                        }
                        break;
                    }
                default:
                    throw new NotSupportedException($"Тип '{typeItem.FullName}' не поддерживается методом ReadPrimitives<TPrimitive>.");
            }

            return primitives;
        }
        #endregion

        #region Length-Prefixed Collection Helpers
        /// <summary>
        /// Запись коллекции примитивных/базовых типов с предварительной записью её длины (<see cref="ZERO_DATA"/> для <see langword="null"/>).
        /// </summary>
        /// <typeparam name="TPrimitive">Тип элемента коллекции.</typeparam>
        /// <param name="writer">Средство записи данных в бинарном формате.</param>
        /// <param name="primitives">Записываемая коллекция (может быть <see langword="null"/>).</param>
        public static void WriteWithCount<TPrimitive>(this BinaryWriter writer, IList<TPrimitive>? primitives)
        {
            ArgumentNullException.ThrowIfNull(writer);

            if (primitives == null)
            {
                writer.Write(ZERO_DATA);
                return;
            }

            writer.Write(primitives.Count);
            if (primitives.Count > 0)
            {
                writer.Write(primitives);
            }
        }

        /// <summary>
        /// Чтение массива примитивных/базовых типов, записанного методом <see cref="WriteWithCount{TPrimitive}"/>.
        /// </summary>
        /// <typeparam name="TPrimitive">Тип элемента массива.</typeparam>
        /// <param name="reader">Средство чтения данных в бинарном формате.</param>
        /// <returns>Массив элементов или <see langword="null"/>, если в поток был записан <see langword="null"/>.</returns>
        public static TPrimitive[]? ReadArrayWithCount<TPrimitive>(this BinaryReader reader)
        {
            ArgumentNullException.ThrowIfNull(reader);

            var count = reader.ReadInt32();
            if (count == ZERO_DATA)
            {
                return null;
            }

            if (count < 0)
            {
                throw new InvalidDataException($"Некорректная длина коллекции в бинарном потоке: {count}.");
            }

            return reader.ReadPrimitives<TPrimitive>(count);
        }
        #endregion
    }
    /**@}*/
}