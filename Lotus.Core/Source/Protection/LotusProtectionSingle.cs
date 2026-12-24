using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Lotus.Core
{
    /** \addtogroup CoreProtection
    *@{*/
    /// <summary>
    /// Неизменяемая структура-оболочка для защиты вещественного числа (32 бит, float) в памяти от поиска и подмены.
    /// </summary>
    public readonly struct TProtectionSingle : IEquatable<TProtectionSingle>, IEquatable<float>,
        IComparable<TProtectionSingle>, IComparable<float>, IFormattable
    {
        #region Const
        /// <summary>
        /// Статическая маска по умолчанию (для обратной совместимости и сохранения с фиксированным ключом).
        /// </summary>
        public const uint XOR_MASK = 0xAAAAAAAA;
        #endregion

        #region Static fields
        private static int _seed = Environment.TickCount ^ 0x3D82A1F7;
        #endregion

        #region Fields
        private readonly uint _encryptedValue;
        private readonly uint _mask;
        #endregion

        #region Properties
        /// <summary>
        /// Сырое зашифрованное битовое представление в памяти (в виде <see cref="uint"/> во избежание нормализации NaN в FPU).
        /// </summary>
        public uint EncryptedValue => _encryptedValue;

        /// <summary>
        /// Текущая маска шифрования данного экземпляра.
        /// </summary>
        public uint Mask => _mask;

        /// <summary>
        /// Расшифрованное исходное вещественное значение.
        /// </summary>
        public float Value
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => UInt32BitsToSingle(_encryptedValue ^ _mask);
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Инициализирует защищённое вещественное число со случайной динамической маской.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TProtectionSingle(float value)
        {
            _mask = GenerateRandomMask();
            _encryptedValue = SingleToUInt32Bits(value) ^ _mask;
        }

        /// <summary>
        /// Инициализирует защищённое вещественное число с заданной маской.
        /// </summary>
        /// <param name="value">Исходное значение.</param>
        /// <param name="mask">Пользовательская маска шифрования.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TProtectionSingle(float value, uint mask)
        {
            _mask = mask;
            _encryptedValue = SingleToUInt32Bits(value) ^ mask;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private TProtectionSingle(uint encryptedValue, uint mask, bool isRaw)
        {
            _encryptedValue = encryptedValue;
            _mask = mask;
        }
        #endregion

        #region System methods
        /// <inheritdoc/>
        public bool Equals(TProtectionSingle other) => Value.Equals(other.Value);

        /// <inheritdoc/>
        public bool Equals(float other) => Value.Equals(other);

        /// <inheritdoc/>
        public override bool Equals(object? obj)
        {
            if (obj is TProtectionSingle protectedSingle) return Value.Equals(protectedSingle.Value);
            if (obj is float floatValue) return Value.Equals(floatValue);
            return false;
        }

        /// <inheritdoc/>
        public override int GetHashCode() => Value.GetHashCode();

        /// <inheritdoc/>
        public int CompareTo(TProtectionSingle other) => Value.CompareTo(other.Value);

        /// <inheritdoc/>
        public int CompareTo(float other) => Value.CompareTo(other);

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
        public static bool operator ==(TProtectionSingle left, TProtectionSingle right) => left.Value == right.Value;

        /// <summary>
        /// Проверка на неравенство двух защищённых значений.
        /// </summary>
        /// <param name="left">Левый операнд.</param>
        /// <param name="right">Правый операнд.</param>
        /// <returns>Возвращает <see langword="true"/>, если значения не равны.</returns>
        public static bool operator !=(TProtectionSingle left, TProtectionSingle right) => left.Value != right.Value;
        #endregion

        #region Operators conversion
        /// <summary>
        /// Неявное преобразование в обычное вещественное число.
        /// </summary>
        /// <param name="value">Структура-оболочка для защиты вещественного числа.</param>
        /// <returns>Расшифрованное вещественное число.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator float(TProtectionSingle value)
        {
            return UInt32BitsToSingle(value._encryptedValue ^ value._mask);
        }

        /// <summary>
        /// Неявное преобразование из обычного вещественного числа в защищённую структуру со случайной маской.
        /// </summary>
        /// <param name="value">Вещественное число.</param>
        /// <returns>Структура-оболочка для защиты вещественного числа.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator TProtectionSingle(float value)
        {
            return new TProtectionSingle(value);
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
        public static TProtectionSingle FromEncrypted(uint encryptedValue, uint mask)
        {
            return new TProtectionSingle(encryptedValue, mask, isRaw: true);
        }

        /// <summary>
        /// Распаковать защищённое вещественное число из 64-битного значения, полученного через <see cref="PackToLong"/>.
        /// </summary>
        /// <param name="packed">Упакованное 64-битное значение.</param>
        /// <returns>Восстановленная защищённая структура.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TProtectionSingle UnpackFromLong(long packed)
        {
            var raw = unchecked((ulong)packed);
            var encryptedValue = (uint)(raw & 0xFFFFFFFFUL);
            var mask = (uint)(raw >> 32);
            return new TProtectionSingle(encryptedValue, mask, isRaw: true);
        }

        /// <summary>
        /// Восстановить защищённое число (с новой случайной маской в памяти) из битового представления, зашифрованного статической маской.
        /// </summary>
        /// <param name="encryptedValue">Зашифрованное битовое значение.</param>
        /// <param name="staticMask">Фиксированная маска, использованная при сохранении.</param>
        /// <returns>Защищённая структура со случайной маской в памяти.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TProtectionSingle FromStaticMask(uint encryptedValue, uint staticMask = XOR_MASK)
        {
            var originalValue = UInt32BitsToSingle(encryptedValue ^ staticMask);
            return new TProtectionSingle(originalValue);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Получить зашифрованное битовое представление с использованием фиксированной маски (для сохранения без хранения маски).
        /// </summary>
        /// <param name="staticMask">Фиксированная маска.</param>
        /// <returns>Зашифрованное 32-битное битовое представление.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public uint GetEncryptedWithStaticMask(uint staticMask = XOR_MASK)
        {
            return SingleToUInt32Bits(Value) ^ staticMask;
        }

        /// <summary>
        /// Перешифровать текущее значение с новой случайной маской в памяти.
        /// </summary>
        /// <returns>Новый экземпляр с обновлённой маской.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TProtectionSingle Shuffle()
        {
            return new TProtectionSingle(Value);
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
        private static uint SingleToUInt32Bits(float value)
        {
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_0_OR_GREATER || NET5_0_OR_GREATER
            return BitConverter.SingleToUInt32Bits(value);
#else
            return unchecked((uint)BitConverter.DoubleToInt64Bits(value));
#endif
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static float UInt32BitsToSingle(uint value)
        {
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_0_OR_GREATER || NET5_0_OR_GREATER
            return BitConverter.UInt32BitsToSingle(value);
#else
            return (float)BitConverter.Int64BitsToDouble(unchecked((long)value));
#endif
        }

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
