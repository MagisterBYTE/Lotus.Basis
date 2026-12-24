using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Lotus.Core
{
    /** \addtogroup CoreProtection
    *@{*/
    /// <summary>
    /// Неизменяемая структура-оболочка для защиты целого числа (32 бит) в памяти от поиска и подмены.
    /// </summary>
    public readonly struct TProtectionInt : IEquatable<TProtectionInt>, IEquatable<int>,
        IComparable<TProtectionInt>, IComparable<int>, IFormattable
    {
        #region Const
        /// <summary>
        /// Статическая маска по умолчанию (для обратной совместимости и сохранения с фиксированным ключом).
        /// </summary>
        public const uint XOR_MASK = 0xAAAAAAAA;
        #endregion

        #region Static fields
        private static int _seed = Environment.TickCount ^ 0x5A3C96E1;
        #endregion

        #region Fields
        private readonly uint _encryptedValue;
        private readonly uint _mask;
        #endregion

        #region Properties
        /// <summary>
        /// Сырое зашифрованное значение в памяти.
        /// </summary>
        public uint EncryptedValue => _encryptedValue;

        /// <summary>
        /// Текущая маска шифрования данного экземпляра.
        /// </summary>
        public uint Mask => _mask;

        /// <summary>
        /// Расшифрованное исходное значение.
        /// </summary>
        public int Value
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => unchecked((int)(_encryptedValue ^ _mask));
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует защищённое целое число со случайной динамической маской.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TProtectionInt(int value)
        {
            _mask = GenerateRandomMask();
            _encryptedValue = unchecked((uint)value) ^ _mask;
        }

        /// <summary>
        /// Инициализирует защищённое целое число с заданной маской.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        /// <param name="mask">Пользовательская маска шифрования.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TProtectionInt(int value, uint mask)
        {
            _mask = mask;
            _encryptedValue = unchecked((uint)value) ^ mask;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private TProtectionInt(uint encryptedValue, uint mask, bool isRaw)
        {
            _encryptedValue = encryptedValue;
            _mask = mask;
        }
        #endregion

        #region System methods
        /// <inheritdoc/>
        public bool Equals(TProtectionInt other) => Value == other.Value;

        /// <inheritdoc/>
        public bool Equals(int other) => Value == other;

        /// <inheritdoc/>
        public override bool Equals(object? obj)
        {
            if (obj is TProtectionInt protectedInt) return Value == protectedInt.Value;
            if (obj is int intValue) return Value == intValue;
            return false;
        }

        /// <inheritdoc/>
        public override int GetHashCode() => Value.GetHashCode();

        /// <inheritdoc/>
        public int CompareTo(TProtectionInt other) => Value.CompareTo(other.Value);

        /// <inheritdoc/>
        public int CompareTo(int other) => Value.CompareTo(other);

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
        public static bool operator ==(TProtectionInt left, TProtectionInt right) => left.Value == right.Value;

        /// <summary>
        /// Проверка на неравенство двух защищённых значений.
        /// </summary>
        /// <param name="left">Левый операнд.</param>
        /// <param name="right">Правый операнд.</param>
        /// <returns>Возвращает <see langword="true"/>, если значения не равны.</returns>
        public static bool operator !=(TProtectionInt left, TProtectionInt right) => left.Value != right.Value;
        #endregion

        #region Operators conversion
        /// <summary>
        /// Неявное преобразование в обычное целое число.
        /// </summary>
        /// <param name="value">Структура-оболочка для защиты целого числа.</param>
        /// <returns>Расшифрованное целое число.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator int(TProtectionInt value)
        {
            return unchecked((int)(value._encryptedValue ^ value._mask));
        }

        /// <summary>
        /// Неявное преобразование из обычного целого числа в защищённую структуру со случайной маской.
        /// </summary>
        /// <param name="value">Целое число.</param>
        /// <returns>Структура-оболочка для защиты целого числа.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator TProtectionInt(int value)
        {
            return new TProtectionInt(value);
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
        public static TProtectionInt FromEncrypted(uint encryptedValue, uint mask)
        {
            return new TProtectionInt(encryptedValue, mask, isRaw: true);
        }

        /// <summary>
        /// Распаковать защищённое число из 64-битного значения, полученного через <see cref="PackToLong"/>.
        /// </summary>
        /// <param name="packed">Упакованное 64-битное значение.</param>
        /// <returns>Восстановленная защищённая структура.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TProtectionInt UnpackFromLong(long packed)
        {
            var raw = unchecked((ulong)packed);
            var encryptedValue = (uint)(raw & 0xFFFFFFFFUL);
            var mask = (uint)(raw >> 32);
            return new TProtectionInt(encryptedValue, mask, isRaw: true);
        }

        /// <summary>
        /// Восстановить защищённое число (с новой случайной маской в памяти) из значения, зашифрованного статической маской.
        /// </summary>
        /// <param name="encryptedValue">Зашифрованное значение.</param>
        /// <param name="staticMask">Фиксированная маска, использованная при сохранении.</param>
        /// <returns>Защищённая структура со случайной маской в памяти.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TProtectionInt FromStaticMask(uint encryptedValue, uint staticMask = XOR_MASK)
        {
            var originalValue = unchecked((int)(encryptedValue ^ staticMask));
            return new TProtectionInt(originalValue);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Получить зашифрованное значение с использованием фиксированной маски (для сохранения без хранения маски).
        /// </summary>
        /// <param name="staticMask">Фиксированная маска.</param>
        /// <returns>Зашифрованное 32-битное число.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public uint GetEncryptedWithStaticMask(uint staticMask = XOR_MASK)
        {
            return unchecked((uint)Value) ^ staticMask;
        }

        /// <summary>
        /// Перешифровать текущее значение с новой случайной маской в памяти.
        /// </summary>
        /// <returns>Новый экземпляр с обновлённой маской.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TProtectionInt Shuffle()
        {
            return new TProtectionInt(Value);
        }
        #endregion

        #region Serialization methods
        /// <summary>
        /// Упаковать зашифрованное значение и маску в одно 64-битное число для сохранения.
        /// </summary>
        /// <returns>Упакованное 64-битное значение.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public long PackToLong()
        {
            var packed = ((ulong)_mask << 32) | _encryptedValue;
            return unchecked((long)packed);
        }
        #endregion

        #region Helper methods
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static uint GenerateRandomMask()
        {
            var next = Interlocked.Add(ref _seed, unchecked((int)0x9E3779B9));
            var x = unchecked((uint)next);
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            return x == 0 ? XOR_MASK : x;
        }
        #endregion
    }
    /**@}*/
}
