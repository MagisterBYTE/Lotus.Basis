using System;
using System.Buffers;
using System.IO;
using Lotus.Core;
using Lotus.Core.Serialization;
using Xunit;

namespace Lotus.Core.Serialization
{
    public class BinaryCodecRegistryTests
    {
        #region Standalone Module Test Types (No Lotus.Core dependencies)
        /// <summary>
        /// Имитация математической структуры из независимого модуля (например, Lotus.Math),
        /// которая не знает о существовании Lotus.Core.Serialization.
        /// </summary>
        public readonly struct ExternalVector2D : IEquatable<ExternalVector2D>
        {
            public readonly double X;
            public readonly double Y;

            public ExternalVector2D(double x, double y)
            {
                X = x;
                Y = y;
            }

            public bool Equals(ExternalVector2D other) => X.Equals(other.X) && Y.Equals(other.Y);
            public override bool Equals(object? obj) => obj is ExternalVector2D other && Equals(other);
            public override int GetHashCode() => HashCode.Combine(X, Y);
        }

        /// <summary>
        /// Структура без зарегистрированного кодека для проверки диагностических исключений.
        /// </summary>
        public readonly struct UnregisteredMatrixStruct
        {
            public readonly float M11;
            public UnregisteredMatrixStruct(float m11) => M11 = m11;
        }

        /// <summary>
        /// Внешний кодек, связывающий ExternalVector2D и бинарный буфер Lotus.Core.
        /// </summary>
        public sealed class ExternalVector2DBinaryCodec : ILotusBinaryCodec<ExternalVector2D>
        {
            public void Write(IBufferWriter<byte> writer, in ExternalVector2D value, SerializationContext? context = null)
            {
                writer.WriteDouble(value.X);
                writer.WriteDouble(value.Y);
            }

            public ExternalVector2D Read(ReadOnlySpan<byte> source, ref int offset, SerializationContext? context = null)
            {
                var x = source.ReadDouble(ref offset);
                var y = source.ReadDouble(ref offset);
                return new ExternalVector2D(x, y);
            }
        }

        /// <summary>
        /// Сетевой пакет проекта, использующий структуру из внешнего модуля внутри себя.
        /// </summary>
        public sealed class WaypointSyncPacket : ILotusBinarySerializable
        {
            public int WaypointId { get; set; }
            public ExternalVector2D Position { get; set; }
            public ExternalVector2D Direction { get; set; }

            public void WriteToBuffer(IBufferWriter<byte> writer, SerializationContext? context = null)
            {
                writer.WriteInt32(WaypointId);
                writer.WriteValue(Position, context);
                writer.WriteValue(Direction, context);
            }

            public void ReadFromSpan(ReadOnlySpan<byte> source, out int bytesRead, SerializationContext? context = null)
            {
                var offset = 0;
                WaypointId = source.ReadInt32(ref offset);
                Position = source.ReadValue<ExternalVector2D>(ref offset, context);
                Direction = source.ReadValue<ExternalVector2D>(ref offset, context);
                bytesRead = offset;
            }
        }
        #endregion

        #region Tests
        [Fact]
        public void Registry_RegisterAndZeroAllocationRoundTrip_WorksCorrectly()
        {
            XBinaryCodecRegistry.Register(new ExternalVector2DBinaryCodec());

            Assert.True(XBinaryCodecRegistry.IsRegistered<ExternalVector2D>());
            Assert.False(XBinaryCodecRegistry.IsRegistered<UnregisteredMatrixStruct>());

            var serializer = new BinarySerializerService();
            var original = new ExternalVector2D(125.75, -840.125);

            var buffer = new ArrayBufferWriter<byte>(32);
            serializer.SerializeValueToBuffer(buffer, in original);

            Assert.Equal(16, buffer.WrittenCount); // 2 * sizeof(double)

            var restored = serializer.DeserializeValueFromSpan<ExternalVector2D>(buffer.WrittenSpan, out var bytesRead);

            Assert.Equal(16, bytesRead);
            Assert.Equal(original, restored);
        }

        [Fact]
        public void Registry_InsideCompositePacket_SerializesAndDeserializesFields()
        {
            XBinaryCodecRegistry.Register(new ExternalVector2DBinaryCodec());

            var serializer = new BinarySerializerService();
            var packet = new WaypointSyncPacket
            {
                WaypointId = 42,
                Position = new ExternalVector2D(10.5, 20.25),
                Direction = new ExternalVector2D(0.0, 1.0)
            };

            var buffer = new ArrayBufferWriter<byte>(64);
            serializer.SerializeToBuffer(buffer, packet);

            var restored = serializer.DeserializeFromSpan<WaypointSyncPacket>(buffer.WrittenSpan, out var bytesRead, null);

            Assert.Equal(buffer.WrittenCount, bytesRead);
            Assert.NotNull(restored);
            Assert.Equal(42, restored!.WaypointId);
            Assert.Equal(packet.Position, restored.Position);
            Assert.Equal(packet.Direction, restored.Direction);
        }

        [Fact]
        public void BinarySerializerService_StreamAndBytesExtensions_UseRegisteredCodecAutomatically()
        {
            XBinaryCodecRegistry.Register(new ExternalVector2DBinaryCodec());

            var serializer = new BinarySerializerService();
            var original = new ExternalVector2D(-33.33, 99.99);

            // Проверка через байтовый массив (ILotusSerializer / LotusSerializerExtensions)
            var bytes = serializer.SerializeToBytes(original);
            var restoredFromBytes = serializer.DeserializeFromBytes<ExternalVector2D>(bytes);
            Assert.Equal(original, restoredFromBytes);

            // Проверка через поток (MemoryStream)
            using var stream = new MemoryStream();
            serializer.Serialize(stream, original);
            stream.Position = 0;

            var restoredFromStream = serializer.Deserialize<ExternalVector2D>(stream);
            Assert.Equal(original, restoredFromStream);
        }

        [Fact]
        public void Registry_UnregisteredType_ThrowsClearNotSupportedException()
        {
            var serializer = new BinarySerializerService();
            var unregistered = new UnregisteredMatrixStruct(1.0f);
            var buffer = new ArrayBufferWriter<byte>(16);

            var exBuffer = Assert.Throws<NotSupportedException>(() =>
                serializer.SerializeValueToBuffer(buffer, in unregistered));
            Assert.Contains(nameof(UnregisteredMatrixStruct), exBuffer.Message);

            var exBytes = Assert.Throws<NotSupportedException>(() =>
                serializer.SerializeToBytes(unregistered));
            Assert.Contains(nameof(UnregisteredMatrixStruct), exBytes.Message);
        }
        #endregion
    }
}
