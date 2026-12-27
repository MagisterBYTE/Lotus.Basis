using System;
using System.Buffers;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Text;

namespace Lotus.Core.Serialization
{
    /** \addtogroup CoreSerialization
    *@{*/
    /// <summary>
    /// Низкоаллокационный контракт бинарной сериализации объектов для сетевого обмена и быстрых буферов памяти.
    /// </summary>
    /// <remarks>
    /// Использует <see cref="IBufferWriter{T}"/> при записи и <see cref="ReadOnlySpan{T}"/> при чтении,
    /// исключая создание промежуточных <see cref="System.IO.MemoryStream"/>, <see cref="System.IO.BinaryWriter"/>
    /// и массивов в куче (GC-free).
    /// </remarks>
    public interface ILotusBinarySerializable
    {
        /// <summary>
        /// Записывает бинарное представление объекта в буфер.
        /// </summary>
        /// <param name="writer">Приемник байтов (например, <see cref="ArrayBufferWriter{T}"/> или сетевой пайплайн).</param>
        /// <param name="context">Необязательный контекст сериализации для разрешения ссылок и параметров.</param>
        void WriteToBuffer(IBufferWriter<byte> writer, SerializationContext? context = null);

        /// <summary>
        /// Читает бинарное представление объекта из непрерывного участка памяти.
        /// </summary>
        /// <param name="source">Входной срез байтов.</param>
        /// <param name="bytesRead">Количество байтов, фактически прочитанных из <paramref name="source"/>.</param>
        /// <param name="context">Необязательный контекст десериализации для связывания объектов по ID.</param>
        void ReadFromSpan(ReadOnlySpan<byte> source, out int bytesRead, SerializationContext? context = null);
    }
    /**@}*/
}
