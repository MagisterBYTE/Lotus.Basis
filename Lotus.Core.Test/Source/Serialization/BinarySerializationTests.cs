using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using Lotus.Core;
using Lotus.Core.Serialization;
using Xunit;
using ThreadingTask = System.Threading.Tasks.Task;

namespace Lotus.Core.Serialization
{
    public class BinarySerializationTests : IDisposable
    {
        private readonly string _tempDirectory;

        public BinarySerializationTests()
        {
            _tempDirectory = Path.Combine(Path.GetTempPath(), "LotusBinaryTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDirectory);
        }

        public void Dispose()
        {
            if (Directory.Exists(_tempDirectory))
            {
                Directory.Delete(_tempDirectory, recursive: true);
            }
        }

        #region Test Models
        public sealed class NetworkFactionDto : ILotusSerializableObject, ILotusBinarySerializable
        {
            public long SerializationId { get; set; }
            public string Title { get; set; } = string.Empty;
            public int ColorCode { get; set; }

            public void WriteToBuffer(IBufferWriter<byte> writer, SerializationContext? context = null)
            {
                writer.WriteStringUtf8(Title);
                writer.WriteInt32(ColorCode);
            }

            public void ReadFromSpan(ReadOnlySpan<byte> source, out int bytesRead, SerializationContext? context = null)
            {
                var offset = 0;
                Title = source.ReadStringUtf8(ref offset) ?? string.Empty;
                ColorCode = source.ReadInt32(ref offset);
                bytesRead = offset;
            }
        }

        public sealed class NetworkPlayerPacket : ILotusSerializableObject, ILotusBinarySerializable, ILotusBeforeSave, ILotusAfterLoad
        {
            public long SerializationId { get; set; }
            public string PlayerName { get; set; } = string.Empty;
            public float Health { get; set; }
            public bool IsAlive { get; set; }
            public NetworkFactionDto? Faction { get; set; }
            public List<NetworkPlayerPacket> Allies { get; set; } = new();

            public int BeforeSaveCalls { get; private set; }
            public int AfterLoadCalls { get; private set; }

            public void OnBeforeSave(CParameters? parameters) => BeforeSaveCalls++;
            public void OnAfterLoad(CParameters? parameters) => AfterLoadCalls++;

            public void WriteToBuffer(IBufferWriter<byte> writer, SerializationContext? context = null)
            {
                writer.WriteStringUtf8(PlayerName);
                writer.WriteSingle(Health);
                writer.WriteBoolean(IsAlive);
                writer.WriteObjectReference(Faction, context);

                writer.WriteInt32(Allies.Count);
                for (var i = 0; i < Allies.Count; i++)
                {
                    writer.WriteObjectReference(Allies[i], context);
                }
            }

            public void ReadFromSpan(ReadOnlySpan<byte> source, out int bytesRead, SerializationContext? context = null)
            {
                var offset = 0;
                PlayerName = source.ReadStringUtf8(ref offset) ?? string.Empty;
                Health = source.ReadSingle(ref offset);
                IsAlive = source.ReadBoolean(ref offset);
                Faction = source.ReadObjectReference(ref offset, () => new NetworkFactionDto(), context);

                var alliesCount = source.ReadInt32(ref offset);
                Allies.Clear();
                for (var i = 0; i < alliesCount; i++)
                {
                    var ally = source.ReadObjectReference(ref offset, () => new NetworkPlayerPacket(), context);
                    if (ally != null)
                    {
                        Allies.Add(ally);
                    }
                }

                bytesRead = offset;
            }
        }
        #endregion

        #region Buffer Helpers Tests
        [Fact]
        public void BinaryBufferHelpers_AllPrimitives_RoundTripLittleEndian()
        {
            var writer = new ArrayBufferWriter<byte>(256);

            writer.WriteByte(0xAB);
            writer.WriteBoolean(true);
            writer.WriteBoolean(false);
            writer.WriteInt16(-12345);
            writer.WriteUInt16(54321);
            writer.WriteInt32(-987654321);
            writer.WriteUInt32(3123456789u);
            writer.WriteInt64(-1234567890123456789L);
            writer.WriteUInt64(12345678901234567890UL);
            writer.WriteSingle(3.1415927f);
            writer.WriteDouble(2.718281828459045);
            writer.WriteStringUtf8("Привет, мир! 🌍");
            writer.WriteStringUtf8(string.Empty);
            writer.WriteStringUtf8(null);
            writer.WriteBytes(new byte[] { 10, 20, 30, 40 });

            var span = writer.WrittenSpan;
            var offset = 0;

            Assert.Equal(0xAB, span.ReadByte(ref offset));
            Assert.True(span.ReadBoolean(ref offset));
            Assert.False(span.ReadBoolean(ref offset));
            Assert.Equal((short)-12345, span.ReadInt16(ref offset));
            Assert.Equal((ushort)54321, span.ReadUInt16(ref offset));
            Assert.Equal(-987654321, span.ReadInt32(ref offset));
            Assert.Equal(3123456789u, span.ReadUInt32(ref offset));
            Assert.Equal(-1234567890123456789L, span.ReadInt64(ref offset));
            Assert.Equal(12345678901234567890UL, span.ReadUInt64(ref offset));
            Assert.Equal(3.1415927f, span.ReadSingle(ref offset));
            Assert.Equal(2.718281828459045, span.ReadDouble(ref offset));
            Assert.Equal("Привет, мир! 🌍", span.ReadStringUtf8(ref offset));
            Assert.Equal(string.Empty, span.ReadStringUtf8(ref offset));
            Assert.Null(span.ReadStringUtf8(ref offset));
            Assert.Equal(new byte[] { 10, 20, 30, 40 }, span.ReadBytesSlice(ref offset).ToArray());
            Assert.Equal(writer.WrittenCount, offset);
        }

        [Fact]
        public void BinaryBufferHelpers_TruncatedBuffer_ThrowsArgumentOutOfRangeException()
        {
            var smallBuffer = new byte[] { 1, 2 };
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var offset = 0;
                smallBuffer.AsSpan().ReadInt32(ref offset);
            });
        }
        #endregion

        #region Reference Resolution & Cyclic Graph Tests
        [Fact]
        public void BinarySerializerService_SharedAndCyclicReferences_ResolvedWithoutDuplication()
        {
            var serializer = new BinarySerializerService();
            var sharedFaction = new NetworkFactionDto
            {
                SerializationId = 500,
                Title = "Стражи Севера",
                ColorCode = 0x00FFAA
            };

            var player1 = new NetworkPlayerPacket
            {
                SerializationId = 10,
                PlayerName = "PlayerOne",
                Health = 95.5f,
                IsAlive = true,
                Faction = sharedFaction
            };

            var player2 = new NetworkPlayerPacket
            {
                SerializationId = 20,
                PlayerName = "PlayerTwo",
                Health = 40.0f,
                IsAlive = true,
                Faction = sharedFaction
            };

            // Взаимная ссылка (циклический граф)
            player1.Allies.Add(player2);
            player2.Allies.Add(player1);

            var bufferWriter = new ArrayBufferWriter<byte>(512);
            serializer.SerializeToBuffer(bufferWriter, player1);

            Assert.Equal(1, player1.BeforeSaveCalls);

            var restoredPlayer1 = serializer.DeserializeFromSpan<NetworkPlayerPacket>(
                bufferWriter.WrittenSpan,
                out var bytesRead, null);

            Assert.Equal(bufferWriter.WrittenCount, bytesRead);
            Assert.NotNull(restoredPlayer1);
            Assert.Equal("PlayerOne", restoredPlayer1!.PlayerName);
            Assert.Equal(95.5f, restoredPlayer1.Health);
            Assert.True(restoredPlayer1.IsAlive);
            Assert.Equal(1, restoredPlayer1.AfterLoadCalls);

            Assert.Single(restoredPlayer1.Allies);
            var restoredPlayer2 = restoredPlayer1.Allies[0];
            Assert.Equal("PlayerTwo", restoredPlayer2.PlayerName);

            // Проверка циклической ссылки: союзник player2 указывает на тот же экземпляр restoredPlayer1
            Assert.Single(restoredPlayer2.Allies);
            Assert.Same(restoredPlayer1, restoredPlayer2.Allies[0]);

            // Проверка общей ссылки: фракция не дублировалась, а указывает на один экземпляр
            Assert.NotNull(restoredPlayer1.Faction);
            Assert.Same(restoredPlayer1.Faction, restoredPlayer2.Faction);
            Assert.Equal("Стражи Севера", restoredPlayer1.Faction!.Title);
        }

        [Fact]
        public void BinarySerializerService_NullReference_SerializesAsSingleByte()
        {
            var serializer = new BinarySerializerService();
            var bufferWriter = new ArrayBufferWriter<byte>(16);

            serializer.SerializeToBuffer<NetworkFactionDto>(bufferWriter, null);

            Assert.Equal(1, bufferWriter.WrittenCount);
            Assert.Equal((byte)BinaryReferenceTag.Null, bufferWriter.WrittenSpan[0]);

            var restored = serializer.DeserializeFromSpan<NetworkFactionDto>(bufferWriter.WrittenSpan, out var bytesRead, null);
            Assert.Null(restored);
            Assert.Equal(1, bytesRead);
        }
        #endregion

        #region Populate & Stream/Dispatcher Tests
        [Fact]
        public void BinarySerializerService_PopulateFromSpan_UpdatesExistingInstancesInPlace()
        {
            var serializer = new BinarySerializerService();

            var liveFaction = new NetworkFactionDto
            {
                SerializationId = 777,
                Title = "Старое название фракции",
                ColorCode = 0x111111
            };

            var livePlayer = new NetworkPlayerPacket
            {
                SerializationId = 100,
                PlayerName = "Hero",
                Health = 100f,
                IsAlive = true,
                Faction = liveFaction
            };

            // Сетевой пакет с обновленным состоянием тех же сущностей
            var incomingPacket = new NetworkPlayerPacket
            {
                SerializationId = 100,
                PlayerName = "Hero [Veteran]",
                Health = 62.5f,
                IsAlive = true,
                Faction = new NetworkFactionDto
                {
                    SerializationId = 777,
                    Title = "Новая империя",
                    ColorCode = 0xFFFFFF
                }
            };

            var bufferWriter = new ArrayBufferWriter<byte>(256);
            serializer.SerializeToBuffer(bufferWriter, incomingPacket);

            using (var syncContext = new SerializationContext())
            {
                syncContext.Register(liveFaction);
                serializer.PopulateFromSpan(livePlayer, bufferWriter.WrittenSpan, out var bytesRead, syncContext);
                Assert.Equal(bufferWriter.WrittenCount, bytesRead);
            }

            Assert.Equal("Hero [Veteran]", livePlayer.PlayerName);
            Assert.Equal(62.5f, livePlayer.Health);
            Assert.Same(liveFaction, livePlayer.Faction);
            Assert.Equal("Новая империя", liveFaction.Title);
            Assert.Equal(0xFFFFFF, liveFaction.ColorCode);
        }

        [Fact]
        public async ThreadingTask BinarySerializerService_StreamAndDispatcherIntegration_WorksEndToEnd()
        {
            var binaryService = new BinarySerializerService();
            SerializationDispatcher.Register(binaryService);

            var faction = new NetworkFactionDto
            {
                SerializationId = 303,
                Title = "Торговая гильдия",
                ColorCode = 0xFFD700
            };

            var filePath = Path.Combine(_tempDirectory, "network_state.bin");
            await SerializationDispatcher.SaveToFileAsync(filePath, faction);

            var loaded = await SerializationDispatcher.LoadFromFileAsync<NetworkFactionDto>(filePath);

            Assert.NotNull(loaded);
            Assert.Equal(303, loaded!.SerializationId);
            Assert.Equal("Торговая гильдия", loaded.Title);
            Assert.Equal(0xFFD700, loaded.ColorCode);
        }
        #endregion
    }
}
