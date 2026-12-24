using System;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Lotus.Core
{
    /** \addtogroup CoreProtection
    *@{*/
    /// <summary>
    /// Неизменяемая структура-оболочка для защиты целого числа (64 бит) в памяти от поиска и подмены.
    /// </summary>
    public readonly struct TProtectionLong : IEquatable<TProtectionLong>, IEquatable<long>,
        IComparable<TProtectionLong>, IComparable<long>, IFormattable
    {
        #region Const
        /// <summary>
        /// Статическая маска по умолчанию (для обратной совместимости и сохранения с фиксированным ключом).
        /// </summary>
        public const ulong XOR_MASK = 0xAAAAAAAAAAAAAAAA;
        #endregion

        #region Static fields
        private static long _seed = DateTime.UtcNow.Ticks ^ 0x5A3C96E17F4B2D81L;
        #endregion

        #region Fields
        private readonly ulong _encryptedValue;
        private readonly ulong _mask;
        #endregion

        #region Properties
        /// <summary>
        /// Сырое зашифрованное значение в памяти.
        /// </summary>
        public ulong EncryptedValue => _encryptedValue;

        /// <summary>
        /// Текущая маска шифрования данного экземпляра.
        /// </summary>
        public ulong Mask => _mask;

        /// <summary>
        /// Расшифрованное исходное значение.
        /// </summary>
        public long Value
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => unchecked((long)(_encryptedValue ^ _mask));
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует защищённое 64-битное целое число со случайной динамической маской.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TProtectionLong(long value)
        {
            _mask = GenerateRandomMask();
            _encryptedValue = unchecked((ulong)value) ^ _mask;
        }

        /// <summary>
        /// Инициализирует защищённое 64-битное целое число с заданной маской.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        /// <param name="mask">Пользовательская маска шифрования.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TProtectionLong(long value, ulong mask)
        {
            _mask = mask;
            _encryptedValue = unchecked((ulong)value) ^ mask;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private TProtectionLong(ulong encryptedValue, ulong mask, bool isRaw)
        {
            _encryptedValue = encryptedValue;
            _mask = mask;
        }
        #endregion

        #region System methods
        /// <inheritdoc/>
        public bool Equals(TProtectionLong other) => Value == other.Value;

        /// <inheritdoc/>
        public bool Equals(long other) => Value == other;

        /// <inheritdoc/>
        public override bool Equals(object? obj)
        {
            if (obj is TProtectionLong protectedLong) return Value == protectedLong.Value;
            if (obj is long longValue) return Value == longValue;
            return false;
        }

        /// <inheritdoc/>
        public override int GetHashCode() => Value.GetHashCode();

        /// <inheritdoc/>
        public int CompareTo(TProtectionLong other) => Value.CompareTo(other.Value);

        /// <inheritdoc/>
        public int CompareTo(long other) => Value.CompareTo(other);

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
        public static bool operator ==(TProtectionLong left, TProtectionLong right) => left.Value == right.Value;

        /// <summary>
        /// Проверка на неравенство двух защищённых значений.
        /// </summary>
        /// <param name="left">Левый операнд.</param>
        /// <param name="right">Правый операнд.</param>
        /// <returns>Возвращает <see langword="true"/>, если значения не равны.</returns>
        public static bool operator !=(TProtectionLong left, TProtectionLong right) => left.Value != right.Value;
        #endregion

        #region Operators conversion
        /// <summary>
        /// Неявное преобразование в обычное 64-битное целое число.
        /// </summary>
        /// <param name="value">Структура-оболочка для защиты целого числа.</param>
        /// <returns>Расшифрованное целое число.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator long(TProtectionLong value)
        {
            return unchecked((long)(value._encryptedValue ^ value._mask));
        }

        /// <summary>
        /// Неявное преобразование из обычного 64-битного целого числа в защищённую структуру со случайной маской.
        /// </summary>
        /// <param name="value">Целое число.</param>
        /// <returns>Структура-оболочка для защиты целого числа.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator TProtectionLong(long value)
        {
            return new TProtectionLong(value);
        }
        #endregion

        #region Static methods
        /// <summary>
        /// Восстановить структуру из ранее сохранённых зашифрованного значения и маски.
        /// </summary>
        /// <param name="encryptedValue">Зашифрованное значение.</param>
        /// <param name="mask">Маска, с которой было зашифровано значение.</param>
        /// <returns>Восстановленная защищённая структура.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TProtectionLong FromEncrypted(ulong encryptedValue, ulong mask)
        {
            return new TProtectionLong(encryptedValue, mask, isRaw: true);
        }

        /// <summary>
        /// Восстановить защищённое число (с новой случайной маской в памяти) из значения, зашифрованного статической маской.
        /// </summary>
        /// <param name="encryptedValue">Зашифрованное значение.</param>
        /// <param name="staticMask">Фиксированная маска, использованная при сохранении.</param>
        /// <returns>Защищённая структура со случайной маской в памяти.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TProtectionLong FromStaticMask(ulong encryptedValue, ulong staticMask = XOR_MASK)
        {
            var originalValue = unchecked((long)(encryptedValue ^ staticMask));
            return new TProtectionLong(originalValue);
        }

        /// <summary>
        /// Распаковать защищённое число из строки Base64, полученной через <see cref="PackToBase64"/>.
        /// </summary>
        /// <param name="packed">Строка в формате Base64.</param>
        /// <returns>Восстановленная защищённая структура.</returns>
        /// <exception cref="FormatException">Выбрасывается, если строка имеет некорректный формат.</exception>
        public static TProtectionLong UnpackFromBase64(string? packed)
        {
            if (string.IsNullOrEmpty(packed))
            {
                return default;
            }

            Span<byte> buffer = stackalloc byte[16];
            if (!Convert.TryFromBase64String(packed, buffer, out var bytesWritten) || bytesWritten != 16)
            {
                throw new FormatException(
                    "Packed TProtectionLong value has an invalid format. Code: TProtectionLong.UnpackFromBase64.InvalidFormat.");
            }

            var encryptedValue = BinaryPrimitives.ReadUInt64LittleEndian(buffer.Slice(0, 8));
            var mask = BinaryPrimitives.ReadUInt64LittleEndian(buffer.Slice(8, 8));
            return new TProtectionLong(encryptedValue, mask, isRaw: true);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Получить зашифрованное значение с использованием фиксированной маски (для сохранения без хранения маски).
        /// </summary>
        /// <param name="staticMask">Фиксированная маска.</param>
        /// <returns>Зашифрованное 64-битное число.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ulong GetEncryptedWithStaticMask(ulong staticMask = XOR_MASK)
        {
            return unchecked((ulong)Value) ^ staticMask;
        }

        /// <summary>
        /// Перешифровать текущее значение с новой случайной маской в памяти.
        /// </summary>
        /// <returns>Новый экземпляр с обновлённой маской.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TProtectionLong Shuffle()
        {
            return new TProtectionLong(Value);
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
