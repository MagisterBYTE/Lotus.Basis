using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

namespace Lotus.Core
{
    /** \addtogroup CoreProtection
    *@{*/
    /// <summary>
    /// Статический класс для работы с криптографическими хешами по различным алгоритмам.
    /// </summary>
    public static class XHashHelper
    {
        #region Const
        private const string _hexAlphabetLower = "0123456789abcdef";
        #endregion

        #region Static methods
        /// <summary>
        /// Вычисление хеша строки с использованием алгоритма SHA256.
        /// </summary>
        /// <param name="input">Входная строка.</param>
        /// <returns>Хеш строки в шестнадцатеричном формате (нижний регистр).</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="input"/> равен <see langword="null"/>.</exception>
        public static string GetHash(string input)
        {
            return GetSha256Hash(input);
        }

        /// <summary>
        /// Вычисление хеша массива байт с использованием алгоритма SHA256.
        /// </summary>
        /// <param name="data">Входные данные.</param>
        /// <returns>Хеш данных в шестнадцатеричном формате.</returns>
        public static string GetHash(ReadOnlySpan<byte> data)
        {
            return GetSha256Hash(data);
        }

        /// <summary>
        /// Вычисление хеша потока данных с использованием алгоритма SHA256.
        /// </summary>
        /// <param name="stream">Поток данных.</param>
        /// <returns>Хеш потока в шестнадцатеричном формате.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="stream"/> равен <see langword="null"/>.</exception>
        public static string GetHash(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));

            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(stream);
                return ToHexString(hashBytes);
            }
        }

        /// <summary>
        /// Проверка соответствия строки заданному хешу (SHA256) с защитой от атак по времени.
        /// </summary>
        /// <param name="input">Входная строка.</param>
        /// <param name="hash">Ожидаемый хеш строки.</param>
        /// <returns>Статус проверки.</returns>
        public static bool VerifyHash(string? input, string? hash)
        {
            if (input == null || hash == null)
            {
                return false;
            }

            var hashOfInput = GetSha256Hash(input);
            return FixedTimeEqualsIgnoreCase(hashOfInput.AsSpan(), hash.AsSpan());
        }
        #endregion

        #region Specific algorithms
        /// <summary>
        /// Вычисление хеша строки по алгоритму SHA256.
        /// </summary>
        /// <param name="input">Входная строка.</param>
        /// <returns>Хеш строки.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="input"/> равен <see langword="null"/>.</exception>
        public static string GetSha256Hash(string input)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));

            var maxByteCount = Encoding.UTF8.GetMaxByteCount(input.Length);
            if (maxByteCount <= 512)
            {
                Span<byte> utf8Buffer = stackalloc byte[maxByteCount];
                var actualBytes = Encoding.UTF8.GetBytes(input.AsSpan(), utf8Buffer);
                return GetSha256Hash(utf8Buffer.Slice(0, actualBytes));
            }

            var bytes = Encoding.UTF8.GetBytes(input);
            return GetSha256Hash(bytes.AsSpan());
        }

        /// <summary>
        /// Вычисление хеша данных по алгоритму SHA256.
        /// </summary>
        /// <param name="data">Входные данные.</param>
        /// <returns>Хеш данных.</returns>
        public static string GetSha256Hash(ReadOnlySpan<byte> data)
        {
            Span<byte> hashBuffer = stackalloc byte[32];
#if UNITY_2017_1_OR_NEWER
            using (var sha256 = SHA256.Create())
            {
                if (!sha256.TryComputeHash(data, hashBuffer, out _))
                {
                    var computed = sha256.ComputeHash(data.ToArray());
                    return ToHexString(computed);
                }
            }
#else
            SHA256.HashData(data, hashBuffer);
#endif
            return ToHexString(hashBuffer);
        }

        /// <summary>
        /// Вычисление хеша строки по алгоритму SHA512.
        /// </summary>
        /// <param name="input">Входная строка.</param>
        /// <returns>Хеш строки.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="input"/> равен <see langword="null"/>.</exception>
        public static string GetSha512Hash(string input)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));

            var bytes = Encoding.UTF8.GetBytes(input);
            Span<byte> hashBuffer = stackalloc byte[64];
#if UNITY_2017_1_OR_NEWER
            using (var sha512 = SHA512.Create())
            {
                var computed = sha512.ComputeHash(bytes);
                return ToHexString(computed);
            }
#else
            SHA512.HashData(bytes, hashBuffer);
            return ToHexString(hashBuffer);
#endif
        }

        /// <summary>
        /// Вычисление хеша строки по устаревшему алгоритму SHA1 (только для обратной совместимости и контрольных сумм).
        /// </summary>
        /// <param name="input">Входная строка.</param>
        /// <returns>Хеш строки.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="input"/> равен <see langword="null"/>.</exception>
        public static string GetSha1Hash(string input)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));

            var bytes = Encoding.UTF8.GetBytes(input);
            Span<byte> hashBuffer = stackalloc byte[20];
#if UNITY_2017_1_OR_NEWER
            using (var sha1 = SHA1.Create())
            {
                var computed = sha1.ComputeHash(bytes);
                return ToHexString(computed);
            }
#else
            SHA1.HashData(bytes, hashBuffer);
            return ToHexString(hashBuffer);
#endif
        }

        /// <summary>
        /// Проверка соответствия строки заданному хешу SHA1.
        /// </summary>
        /// <param name="input">Входная строка.</param>
        /// <param name="hash">Ожидаемый хеш строки.</param>
        /// <returns>Статус проверки.</returns>
        public static bool VerifySha1Hash(string? input, string? hash)
        {
            if (input == null || hash == null)
            {
                return false;
            }

            var hashOfInput = GetSha1Hash(input);
            return FixedTimeEqualsIgnoreCase(hashOfInput.AsSpan(), hash.AsSpan());
        }
        #endregion

        #region Helper methods
        /// <summary>
        /// Быстрое преобразование массива байт в шестнадцатеричную строку в нижнем регистре без лишних аллокаций.
        /// </summary>
        /// <param name="bytes">Байты хеша.</param>
        /// <returns>Строка в hex-формате.</returns>
        public static string ToHexString(ReadOnlySpan<byte> bytes)
        {
            if (bytes.IsEmpty)
            {
                return string.Empty;
            }

            var length = bytes.Length * 2;
            var chars = length <= 256 ? stackalloc char[length] : new char[length];

            for (var i = 0; i < bytes.Length; i++)
            {
                var b = bytes[i];
                chars[i * 2] = _hexAlphabetLower[b >> 4];
                chars[i * 2 + 1] = _hexAlphabetLower[b & 0x0F];
            }

            return new string(chars);
        }

        /// <summary>
        /// Сравнение двух hex-строк без учёта регистра за константное время (защита от timing-атак).
        /// </summary>
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        private static bool FixedTimeEqualsIgnoreCase(ReadOnlySpan<char> left, ReadOnlySpan<char> right)
        {
            if (left.Length != right.Length)
            {
                return false;
            }

            var diff = 0;
            for (var i = 0; i < left.Length; i++)
            {
                var c1 = ToLowerAscii(left[i]);
                var c2 = ToLowerAscii(right[i]);
                diff |= c1 ^ c2;
            }

            return diff == 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int ToLowerAscii(char c)
        {
            return (c >= 'A' && c <= 'Z') ? (c + 32) : c;
        }
        #endregion
    }
    /**@}*/
}