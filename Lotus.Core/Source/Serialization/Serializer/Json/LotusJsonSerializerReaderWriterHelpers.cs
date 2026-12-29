using System;
using System.Text.Json;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// Вспомогательные методы чтения и записи JSON без лишних аллокаций.
    /// Поддерживает компактный строковый формат числовых компонентов ("333;333;444").
    /// </summary>
    internal static class JsonSerializerReaderWriterHelpers
    {
        #region Methods
        /// <summary>
        /// Читает свойство с плавающей точкой из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <returns>Значение свойства с плавающей точкой.</returns>
        public static float ReadSingleProperty(ref Utf8JsonReader reader)
        {
            if (!reader.Read() || reader.TokenType != JsonTokenType.Number)
            {
                throw new JsonException($"Ожидалось число с плавающей точкой, но получен токен {reader.TokenType}.");
            }

            return reader.GetSingle();
        }

        /// <summary>
        /// Читает свойство целого числа из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <returns>Значение свойства целого числа.</returns>
        public static int ReadInt32Property(ref Utf8JsonReader reader)
        {
            if (!reader.Read() || reader.TokenType != JsonTokenType.Number)
            {
                throw new JsonException($"Ожидалось целое число, но получен токен {reader.TokenType}.");
            }

            return reader.GetInt32();
        }

        /// <summary>
        /// Читает свойство байта из JSON-читателя.
        /// </summary>
        /// <param name="reader">JSON-читатель.</param>
        /// <returns>Значение свойства байта.</returns>
        public static byte ReadByteProperty(ref Utf8JsonReader reader)
        {
            if (!reader.Read() || reader.TokenType != JsonTokenType.Number)
            {
                throw new JsonException($"Ожидалось целочисленное значение байта, но получен токен {reader.TokenType}.");
            }

            return reader.GetByte();
        }

        /// <summary>
        /// Разбирает строку с вещественными компонентами в массив значений.
        /// </summary>
        /// <param name="text">Строка с вещественными компонентами.</param>
        /// <param name="destination">Буфер для хранения значений.</param>
        /// <returns>Количество успешно разобранных значений.</returns>
        public static int ParseSingles(ReadOnlySpan<char> text, Span<float> destination)
        {
            return ParseValues(text, destination);
        }

        /// <summary>
        /// Разбирает строку с целочисленными компонентами в массив значений.
        /// </summary>
        /// <param name="text">Строка с целочисленными компонентами.</param>
        /// <param name="destination">Буфер для хранения значений.</param>
        /// <returns>Количество успешно разобранных значений.</returns>
        public static int ParseInt32s(ReadOnlySpan<char> text, Span<int> destination)
        {
            return ParseValues(text, destination);
        }

        /// <summary>
        /// Записывает вещественные компоненты компактной JSON-строкой.
        /// </summary>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="values">Компоненты.</param>
        public static void WriteFormattedSingles(Utf8JsonWriter writer, ReadOnlySpan<float> values)
        {
            WriteFormattedValues(writer, values);
        }

        /// <summary>
        /// Записывает целочисленные компоненты компактной JSON-строкой.
        /// </summary>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="values">Компоненты.</param>
        public static void WriteFormattedInt32s(Utf8JsonWriter writer, ReadOnlySpan<int> values)
        {
            WriteFormattedValues(writer, values);
        }

        /// <summary>
        /// Разбирает строку с числовыми компонентами через <see cref="XStructConverter"/>.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="text">Исходная строка.</param>
        /// <param name="destination">Буфер для записи компонентов.</param>
        /// <returns>Количество успешно разобранных значений.</returns>
        public static int ParseValues<T>(ReadOnlySpan<char> text, Span<T> destination)
            where T : unmanaged, System.Numerics.INumber<T>
        {
            try
            {
                return XStructConverter.ParseValues(text, destination);
            }
            catch (FormatException exception)
            {
                throw new JsonException(exception.Message, exception);
            }
        }

        /// <summary>
        /// Записывает числовые компоненты компактной JSON-строкой через <see cref="XStructConverter"/>.
        /// </summary>
        /// <typeparam name="T">Числовой тип компонента.</typeparam>
        /// <param name="writer">JSON-писатель.</param>
        /// <param name="values">Компоненты.</param>
        public static void WriteFormattedValues<T>(Utf8JsonWriter writer, ReadOnlySpan<T> values)
            where T : unmanaged, System.Numerics.INumber<T>
        {
            Span<char> buffer = stackalloc char[128];
            if (XStructConverter.TryFormat(buffer, out var written, values))
            {
                writer.WriteStringValue(buffer.Slice(0, written));
                return;
            }

            writer.WriteStringValue(string.Join(XStructConverter.DefaultSeparator, values.ToArray()));
        }
        #endregion
    }
    /**@}*/
}
