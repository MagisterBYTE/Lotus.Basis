using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text;

namespace Lotus.Core
{
    /**
     * \defgroup CoreProtection Подсистема защиты
     * \ingroup Core
     * \brief Подсистема защиты представляет собой подсистему работы с криптографическими средствами, работу с
     * утверждениями, а также механизмы обфускации и защиты в памяти для примитивных типов данных.
     * @{
     */
    /// <summary>
    /// Статический класс для обфускации строковых и бинарных данных.
    /// </summary>
    public static class XObfuscator
    {
        #region Const
        /// <summary>
        /// Базовая однобайтовая маска для простой обфускации.
        /// </summary>
        public const byte XOR_MASK = 0x53;
        #endregion

        #region Static fields
        /// <summary>
        /// Многобайтовый ключ по умолчанию для усиленной обфускации.
        /// </summary>
        private static readonly byte[] _defaultKey = { 0x53, 0xA7, 0x3C, 0x91, 0xE4, 0x2F, 0x68, 0xD5 };
        #endregion

        #region Static methods
        /// <summary>
        /// Закодировать строку с использованием многобайтового ключа с позиционным сдвигом.
        /// </summary>
        /// <param name="original">Оригинальная строка.</param>
        /// <param name="key">Ключ обфускации (если не задан, используется ключ по умолчанию).</param>
        /// <returns>Закодированная строка в формате Base64.</returns>
        public static string Encode(string? original, ReadOnlySpan<byte> key = default)
        {
            if (string.IsNullOrEmpty(original))
            {
                return string.Empty;
            }

            if (key.IsEmpty)
            {
                key = _defaultKey;
            }

            var maxByteCount = Encoding.UTF8.GetMaxByteCount(original.Length);
            byte[]? rentedBuffer = null;

            var buffer = maxByteCount <= 512
                ? stackalloc byte[maxByteCount]
                : (rentedBuffer = ArrayPool<byte>.Shared.Rent(maxByteCount));

            try
            {
                var actualLength = Encoding.UTF8.GetBytes(original.AsSpan(), buffer);
                var dataSpan = buffer.Slice(0, actualLength);

                ApplyRollingXor(dataSpan, key);

                return Convert.ToBase64String(dataSpan);
            }
            finally
            {
                if (rentedBuffer != null)
                {
                    ArrayPool<byte>.Shared.Return(rentedBuffer, clearArray: true);
                }
            }
        }

        /// <summary>
        /// Раскодировать строку, закодированную методом <see cref="Encode(string?, ReadOnlySpan{byte})"/>.
        /// </summary>
        /// <param name="encoded">Закодированная строка в формате Base64.</param>
        /// <param name="key">Ключ обфускации (должен совпадать с ключом при кодировании).</param>
        /// <returns>Оригинальная строка.</returns>
        /// <exception cref="FormatException">Выбрасывается, если входная строка имеет некорректный формат Base64 или повреждена.</exception>
        public static string Decode(string? encoded, ReadOnlySpan<byte> key = default)
        {
            if (TryDecode(encoded, out var result, key))
            {
                return result;
            }

            throw new FormatException(
                "Input string has an invalid Base64 format or is corrupted. Code: XObfuscator.Decode.InvalidBase64.");
        }

        /// <summary>
        /// Безопасно попытаться раскодировать строку без выброса исключений при ошибке формата.
        /// </summary>
        /// <param name="encoded">Закодированная строка в формате Base64.</param>
        /// <param name="result">Раскодированная строка или <see cref="string.Empty"/> при неудаче.</param>
        /// <param name="key">Ключ обфускации.</param>
        /// <returns><c>true</c>, если декодирование прошло успешно; иначе <c>false</c>.</returns>
        public static bool TryDecode(string? encoded, out string result, ReadOnlySpan<byte> key = default)
        {
            if (string.IsNullOrEmpty(encoded))
            {
                result = string.Empty;
                return encoded != null;
            }

            if (key.IsEmpty)
            {
                key = _defaultKey;
            }

            var maxDecodedLength = (encoded.Length * 3) / 4 + 4;
            byte[]? rentedBuffer = null;

            var buffer = maxDecodedLength <= 512
                ? stackalloc byte[maxDecodedLength]
                : (rentedBuffer = ArrayPool<byte>.Shared.Rent(maxDecodedLength));

            try
            {
                if (!Convert.TryFromBase64String(encoded, buffer, out var bytesWritten))
                {
                    result = string.Empty;
                    return false;
                }

                var dataSpan = buffer.Slice(0, bytesWritten);
                ApplyRollingXor(dataSpan, key);

                result = Encoding.UTF8.GetString(dataSpan);
                return true;
            }
            catch
            {
                result = string.Empty;
                return false;
            }
            finally
            {
                if (rentedBuffer != null)
                {
                    ArrayPool<byte>.Shared.Return(rentedBuffer, clearArray: true);
                }
            }
        }

        /// <summary>
        /// Закодировать строку с использованием строкового пароля/ключа.
        /// </summary>
        /// <param name="original">Оригинальная строка.</param>
        /// <param name="password">Строковый ключ.</param>
        /// <returns>Закодированная строка в формате Base64.</returns>
        public static string EncodeWithPassword(string? original, string? password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return Encode(original);
            }

            var keyBytes = Encoding.UTF8.GetBytes(password);
            return Encode(original, keyBytes);
        }

        /// <summary>
        /// Раскодировать строку с использованием строкового пароля/ключа.
        /// </summary>
        /// <param name="encoded">Закодированная строка в формате Base64.</param>
        /// <param name="password">Строковый ключ.</param>
        /// <returns>Оригинальная строка.</returns>
        public static string DecodeWithPassword(string? encoded, string? password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return Decode(encoded);
            }

            var keyBytes = Encoding.UTF8.GetBytes(password);
            return Decode(encoded, keyBytes);
        }
        #endregion

        #region Legacy & Raw XOR methods
        /// <summary>
        /// Простое кодирование строки статической однобайтовой маской <see cref="XOR_MASK"/> (для обратной совместимости).
        /// </summary>
        /// <param name="original">Оригинальная строка.</param>
        /// <returns>Закодированная строка в формате Base64.</returns>
        public static string EncodeSimple(string? original)
        {
            if (string.IsNullOrEmpty(original))
            {
                return string.Empty;
            }

            var data = Encoding.UTF8.GetBytes(original);
            ApplySingleMask(data, XOR_MASK);
            return Convert.ToBase64String(data);
        }

        /// <summary>
        /// Простое декодирование строки статической однобайтовой маской <see cref="XOR_MASK"/> (для обратной совместимости).
        /// </summary>
        /// <param name="encoded">Закодированная строка в формате Base64.</param>
        /// <returns>Оригинальная строка.</returns>
        /// <exception cref="FormatException">Выбрасывается, если входная строка имеет некорректный формат Base64.</exception>
        public static string DecodeSimple(string? encoded)
        {
            if (string.IsNullOrEmpty(encoded))
            {
                return string.Empty;
            }

            var data = Convert.FromBase64String(encoded);
            ApplySingleMask(data, XOR_MASK);
            return Encoding.UTF8.GetString(data);
        }

        /// <summary>
        /// Применить многобайтовый XOR с позиционным сдвигом к буферу данных на месте (in-place).
        /// </summary>
        /// <param name="data">Буфер данных.</param>
        /// <param name="key">Ключ обфускации.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void ApplyRollingXor(Span<byte> data, ReadOnlySpan<byte> key)
        {
            if (key.IsEmpty)
            {
                key = _defaultKey;
            }

            var keyLength = key.Length;
            for (var i = 0; i < data.Length; i++)
            {
                var rollingSalt = (byte)((i * 31) ^ (i >> 3));
                data[i] ^= (byte)(key[i % keyLength] ^ rollingSalt);
            }
        }

        /// <summary>
        /// Применить однобайтовую маску к буферу данных на месте (in-place).
        /// </summary>
        /// <param name="data">Буфер данных.</param>
        /// <param name="mask">Однобайтовая маска.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void ApplySingleMask(Span<byte> data, byte mask = XOR_MASK)
        {
            for (var i = 0; i < data.Length; i++)
            {
                data[i] ^= mask;
            }
        }
        #endregion
    }
    /**@}*/
}