using System;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Lotus.Core
{
    /** \addtogroup CoreProtection
    *@{*/
    /// <summary>
    /// Неизменяемая структура-оболочка для защиты вещественного числа двойной точности (64 бит, double) в памяти от поиска и подмены.
    /// </summary>
    public readonly struct TProtectionDouble : IEquatable<TProtectionDouble>, IEquatable<double>,
        IComparable<TProtectionDouble>, IComparable<double>, IFormattable
    {
        #region Const
        /// <summary>
        /// Статическая маска по умолчанию (для обратной совместимости и сохранения с фиксированным ключом).
        /// </summary>
        public const ulong XOR_MASK = 0xAAAAAAAAAAAAAAAA;
        #endregion

        #region Static fields
        private static long _seed = DateTime.UtcNow.Ticks ^ 0x4E91C73B2D6A8F15L;
        #endregion

        #region Fields
        private readonly ulong _encryptedValue;
        private readonly ulong _mask;
        #endregion

        #region Properties
        /// <summary>
        /// Сырое зашифрованное битовое представление в памяти (в виде <see cref="ulong"/> во избежание нормализации NaN в FPU).
        /// </summary>
        public ulong EncryptedValue => _encryptedValue;

        /// <summary>
        /// Текущая маска шифрования данного экземпляра.
        /// </summary>
        public ulong Mask => _mask;

        /// <summary>
        /// Расшифрованное исходное вещественное значение.
        /// </summary>
        public double Value
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => BitConverter.UInt64BitsToDouble(_encryptedValue ^ _mask);
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует защищённое 64-битное вещественное число со случайной динамической маской.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TProtectionDouble(double value)
        {
            _mask = GenerateRandomMask();
            _encryptedValue = BitConverter.DoubleToUInt64Bits(value) ^ _mask;
        }

        /// <summary>
        /// Инициализирует защищённое 64-битное вещественное число с заданной маской.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        /// <param name="mask">Пользовательская маска шифрования.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TProtectionDouble(double value, ulong mask)
        {
            _mask = mask;
            _encryptedValue = BitConverter.DoubleToUInt64Bits(value) ^ mask;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private TProtectionDouble(ulong encryptedValue, ulong mask, bool isRaw)
        {
            _encryptedValue = encryptedValue;
            _mask = mask;
        }
        #endregion

        #region System methods
        /// <inheritdoc/>
        public bool Equals(TProtectionDouble other) => Value.Equals(other.Value);

        /// <inheritdoc/>
        public bool Equals(double other) => Value.Equals(other);

        /// <inheritdoc/>
        public override bool Equals(object? obj)
        {
            if (obj is TProtectionDouble protectedDouble) return Value.Equals(protectedDouble.Value);
            if (obj is double doubleValue) return Value.Equals(doubleValue);
            return false;
        }

        /// <inheritdoc/>
        public override int GetHashCode() => Value.GetHashCode();

        /// <inheritdoc/>
        public int CompareTo(TProtectionDouble other) => Value.CompareTo(other.Value);

        /// <inheritdoc/>
        public int CompareTo(double other) => Value.CompareTo(other);

        /// <inheritdoc/>
        public override string ToString() => Value.ToString();

        /// <summary>
        /// Преобразование значения в строку с указанным форматом.
        /// </summary>
        /// <param name="format">Формат преобразования.</param>
        /// <returns>Строковое представление значения.</returns>
        public string ToString(string? format) => Value.ToString(format);

        /// <inheritdoc/>
        public string ToString(string? format, IFormatProvider? formatProvider) => Value.ToString(format, formatProvider);
        #endregion

        #region Operators
        /// <summary>
        /// Проверка на равенство двух защищённых значений.
        /// </summary>
        /// <param name="left">Левый операнд.</param>
        /// <param name="right">Правый операнд.</param>
        /// <returns>Возвращает <see langword="true"/>, если значения равны.</returns>
        public static bool operator ==(TProtectionDouble left, TProtectionDouble right) => left.Value == right.Value;

        /// <summary>
        /// Проверка на неравенство двух защищённых значений.
        /// </summary>
        /// <param name="left">Левый операнд.</param>
        /// <param name="right">Правый операнд.</param>
        /// <returns>Возвращает <see langword="true"/>, если значения не равны.</returns>
        public static bool operator !=(TProtectionDouble left, TProtectionDouble right) => left.Value != right.Value;
        #endregion

        #region Operators conversion
        /// <summary>
        /// Неявное преобразование в обычное 64-битное вещественное число.
        /// </summary>
        /// <param name="value">Структура-оболочка для защиты вещественного числа.</param>
        /// <returns>Расшифрованное вещественное число.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator double(TProtectionDouble value)
        {
            return BitConverter.UInt64BitsToDouble(value._encryptedValue ^ value._mask);
        }

        /// <summary>
        /// Неявное преобразование из обычного 64-битного вещественного числа в защищённую структуру со случайной маской.
        /// </summary>
        /// <param name="value">Вещественное число.</param>
        /// <returns>Структура-оболочка для защиты вещественного числа.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator TProtectionDouble(double value)
        {
            return new TProtectionDouble(value);
        }
        #endregion

        #region Static methods
        /// <summary>
        /// Восстановить структуру из ранее сохранённых зашифрованного битового представления и маски.
        /// </summary>
        /// <param name="encryptedValue">Зашифрованное битовое значение.</param>
        /// <param name="mask">Маска, с которой было зашифровано значение.</param>
        /// <returns>Восстановленная защищённая структура.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TProtectionDouble FromEncrypted(ulong encryptedValue, ulong mask)
        {
            return new TProtectionDouble(encryptedValue, mask, isRaw: true);
        }

        /// <summary>
        /// Восстановить защищённое число (с новой случайной маской в памяти) из битового представления, зашифрованного статической маской.
        /// </summary>
        /// <param name="encryptedValue">Зашифрованное битовое значение.</param>
        /// <param name="staticMask">Фиксированная маска, использованная при сохранении.</param>
        /// <returns>Защищённая структура со случайной маской в памяти.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TProtectionDouble FromStaticMask(ulong encryptedValue, ulong staticMask = XOR_MASK)
        {
            var originalValue = BitConverter.UInt64BitsToDouble(encryptedValue ^ staticMask);
            return new TProtectionDouble(originalValue);
        }

        /// <summary>
        /// Распаковать защищённое вещественное число из строки Base64, полученной через <see cref="PackToBase64"/>.
        /// </summary>
        /// <param name="packed">Строка в формате Base64.</param>
        /// <returns>Восстановленная защищённая структура.</returns>
        /// <exception cref="FormatException">Выбрасывается, если строка имеет некорректный формат.</exception>
        public static TProtectionDouble UnpackFromBase64(string? packed)
        {
            if (string.IsNullOrEmpty(packed))
            {
                return default;
            }

            Span<byte> buffer = stackalloc byte[16];
            if (!Convert.TryFromBase64String(packed, buffer, out var bytesWritten) || bytesWritten != 16)
            {
                throw new FormatException(
                    "Packed TProtectionDouble value has an invalid format. Code: TProtectionDouble.UnpackFromBase64.InvalidFormat.");
            }

            var encryptedValue = BinaryPrimitives.ReadUInt64LittleEndian(buffer.Slice(0, 8));
            var mask = BinaryPrimitives.ReadUInt64LittleEndian(buffer.Slice(8, 8));
            return new TProtectionDouble(encryptedValue, mask, isRaw: true);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Получить зашифрованное битовое представление с использованием фиксированной маски (для сохранения без хранения маски).
        /// </summary>
        /// <param name="staticMask">Фиксированная маска.</param>
        /// <returns>Зашифрованное 64-битное битовое представление.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ulong GetEncryptedWithStaticMask(ulong staticMask = XOR_MASK)
        {
            return BitConverter.DoubleToUInt64Bits(Value) ^ staticMask;
        }

        /// <summary>
        /// Перешифровать текущее значение с новой случайной маской в памяти.
        /// </summary>
        /// <returns>Новый экземпляр с обновлённой маской.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TProtectionDouble Shuffle()
        {
            return new TProtectionDouble(Value);
        }
        #endregion

        #region Serialization methods
        /// <summary>
        /// Упаковать зашифрованное значение и маску в строку Base64 (16 байт) для сохранения.
        /// </summary>
        /// <returns>Строка в формате Base64.</returns>
        public string PackToBase64()
        {
            Span<byte> buffer = stackalloc byte[16];
            BinaryPrimitives.WriteUInt64LittleEndian(buffer.Slice(0, 8), _encryptedValue);
            BinaryPrimitives.WriteUInt64LittleEndian(buffer.Slice(8, 8), _mask);
            return Convert.ToBase64String(buffer);
        }
        #endregion

        #region Helper methods
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ulong GenerateRandomMask()
        {
            var z = unchecked((ulong)Interlocked.Add(ref _seed, unchecked((long)0x9E3779B97F4A7C15UL)));
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            z ^= z >> 31;
            return z == 0 ? XOR_MASK : z;
        }
        #endregion
    }
    /**@}*/
}
