using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json.Serialization;
using Lotus.Core;
using Lotus.Core.Serialization;
using Xunit;
using ThreadingTask = System.Threading.Tasks.Task;

namespace Lotus.Core.Serialization
{
    public class CoreSerializationTests : IDisposable
    {
        private readonly string _tempDirectory;

        public CoreSerializationTests()
        {
            _tempDirectory = Path.Combine(Path.GetTempPath(), "LotusSerializationTests_" + Guid.NewGuid().ToString("N"));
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
        [JsonDerivedType(typeof(WorkItemDto), "work")]
        [JsonDerivedType(typeof(MaterialItemDto), "material")]
        public abstract class EstimateElementBase : ILotusSerializableObject
        {
            public long SerializationId { get; set; }
            public string Title { get; set; } = string.Empty;
        }

        public sealed class WorkItemDto : EstimateElementBase
        {
            public int Hours { get; set; }
            public MaterialItemDto? LinkedMaterial { get; set; }
        }

        public sealed class MaterialItemDto : EstimateElementBase
        {
            public decimal UnitPrice { get; set; }
        }

        public sealed class TestEstimateProject : ILotusProject, ILotusBeforeSave, ILotusAfterSave, ILotusBeforeLoad, ILotusAfterLoad
        {
            public long SerializationId { get; set; }
            public string Name { get; set; } = string.Empty;
            public int FormatVersion { get; set; } = 1;

            public List<EstimateElementBase> Elements { get; set; } = new();
            public MaterialItemDto? PrimaryMaterial { get; set; }

            [JsonIgnore]
            public int BeforeSaveCallCount { get; private set; }

            [JsonIgnore]
            public int AfterSaveCallCount { get; private set; }

            [JsonIgnore]
            public int BeforeLoadCallCount { get; private set; }

            [JsonIgnore]
            public int AfterLoadCallCount { get; private set; }

            public void OnBeforeSave(CParameters? parameters) => BeforeSaveCallCount++;
            public void OnAfterSave(CParameters? parameters) => AfterSaveCallCount++;
            public void OnBeforeLoad(CParameters? parameters) => BeforeLoadCallCount++;
            public void OnAfterLoad(CParameters? parameters) => AfterLoadCallCount++;
        }

        public sealed class LifecycleNode : ILotusSerializableObject, ILotusBeforeSave, ILotusAfterLoad
        {
            public long SerializationId { get; set; }
            public string Value { get; set; } = string.Empty;

            [JsonIgnore]
            public bool BeforeSaveInvoked { get; private set; }

            [JsonIgnore]
            public bool AfterLoadInvoked { get; private set; }

            public void OnBeforeSave(CParameters? parameters) => BeforeSaveInvoked = true;
            public void OnAfterLoad(CParameters? parameters) => AfterLoadInvoked = true;
        }
        #endregion

        #region SerializationContext Tests
        [Fact]
        public void SerializationContext_Register_AssignsAutoIdsAndResolvesBidirectionally()
        {
            using var context = new SerializationContext();
            var node1 = new LifecycleNode { Value = "First" };
            var node2 = new LifecycleNode { SerializationId = 42, Value = "Explicit" };
            var node3 = new LifecycleNode { Value = "Third" };

            context.Register(node1);
            context.Register(node2);
            context.Register(node3);

            Assert.Equal(1, node1.SerializationId);
            Assert.Equal(42, node2.SerializationId);
            Assert.Equal(2, node3.SerializationId);

            Assert.True(context.TryGetObject(42, out var resolved));
            Assert.Same(node2, resolved);

            Assert.True(context.TryGetId(node1, out var resolvedId));
            Assert.Equal(1, resolvedId);
        }

        [Fact]
        public void SerializationContext_LifecycleHooks_InvokedOncePerUniqueObject()
        {
            using var context = new SerializationContext();
            var root = new TestEstimateProject { Name = "Project A" };
            var child = new LifecycleNode { Value = "Child" };

            context.Register(root);
            context.Register(child);

            context.NotifyBeforeSave(root);
            context.NotifyAfterSave(root);
            context.NotifyBeforeLoad(root);
            context.NotifyAfterLoad(root);

            Assert.Equal(1, root.BeforeSaveCallCount);
            Assert.Equal(1, root.AfterSaveCallCount);
            Assert.Equal(1, root.BeforeLoadCallCount);
            Assert.Equal(1, root.AfterLoadCallCount);
            Assert.True(child.BeforeSaveInvoked);
            Assert.True(child.AfterLoadInvoked);
        }
        #endregion

        #region JsonSerializerService Tests
        [Fact]
        public void JsonSerializerService_PolymorphicAndSharedReferences_PreservedAcrossRoundTrip()
        {
            var serializer = new JsonSerializerService();
            var sharedConcrete = new MaterialItemDto
            {
                SerializationId = 100,
                Title = "Бетон М300",
                UnitPrice = 5500m
            };

            var project = new TestEstimateProject
            {
                SerializationId = 1,
                Name = "Смета фундамента",
                PrimaryMaterial = sharedConcrete,
                Elements = new List<EstimateElementBase>
                {
                    sharedConcrete,
                    new WorkItemDto
                    {
                        SerializationId = 200,
                        Title = "Заливка плиты",
                        Hours = 16,
                        LinkedMaterial = sharedConcrete
                    }
                }
            };

            string json;
            using (var saveContext = new SerializationContext())
            {
                json = serializer.SerializeToString(project, saveContext);
            }

            TestEstimateProject? restored;
            using (var loadContext = new SerializationContext())
            {
                restored = serializer.DeserializeFromString<TestEstimateProject>(json, loadContext);
            }

            Assert.NotNull(restored);
            Assert.Equal("Смета фундамента", restored!.Name);
            Assert.Equal(2, restored.Elements.Count);

            var restoredMaterial = Assert.IsType<MaterialItemDto>(restored.Elements[0]);
            var restoredWork = Assert.IsType<WorkItemDto>(restored.Elements[1]);

            Assert.Same(restored.PrimaryMaterial, restoredMaterial);
            Assert.Same(restored.PrimaryMaterial, restoredWork.LinkedMaterial);
            Assert.Equal(5500m, restoredMaterial.UnitPrice);
            Assert.Equal(1, restored.AfterLoadCallCount);
        }

        [Fact]
        public void JsonSerializerService_PopulateFromString_UpdatesExistingInstanceInPlace()
        {
            var serializer = new JsonSerializerService();
            var existingProject = new TestEstimateProject
            {
                SerializationId = 10,
                Name = "Старое название",
                Elements = new List<EstimateElementBase>()
            };

            var updatedSource = new TestEstimateProject
            {
                SerializationId = 10,
                Name = "Новое название",
                Elements = new List<EstimateElementBase>
                {
                    new MaterialItemDto { SerializationId = 50, Title = "Арматура", UnitPrice = 1200m }
                }
            };

            var json = serializer.SerializeToString(updatedSource);

            using (var populateContext = new SerializationContext())
            {
                serializer.PopulateFromString(existingProject, json, populateContext);
            }

            Assert.Equal("Новое название", existingProject.Name);
            Assert.Single(existingProject.Elements);
            Assert.Equal("Арматура", existingProject.Elements[0].Title);
            Assert.Equal(1, existingProject.BeforeLoadCallCount);
            Assert.Equal(1, existingProject.AfterLoadCallCount);
        }

        [Fact]
        public async ThreadingTask JsonSerializerService_AsyncStreamOperations_WorkCorrectly()
        {
            var serializer = new JsonSerializerService();
            var original = new MaterialItemDto
            {
                SerializationId = 77,
                Title = "Кирпич облицовочный",
                UnitPrice = 45.5m
            };

            using var stream = new MemoryStream();
            await serializer.SerializeAsync(stream, original);

            stream.Position = 0;
            var deserialized = await serializer.DeserializeAsync<MaterialItemDto>(stream);

            Assert.NotNull(deserialized);
            Assert.Equal(original.SerializationId, deserialized!.SerializationId);
            Assert.Equal(original.Title, deserialized.Title);
            Assert.Equal(original.UnitPrice, deserialized.UnitPrice);
        }
        #endregion

        #region ProjectSerializer Tests
        [Fact]
        public void ProjectSerializer_SaveAndLoadFile_WithBackupAndAtomicCommit()
        {
            var filePath = Path.Combine(_tempDirectory, "estimate.json");
            var projectSerializer = new ProjectSerializer<TestEstimateProject>(currentFormatVersion: 2);

            var v1Project = new TestEstimateProject
            {
                SerializationId = 1,
                Name = "Версия 1",
                FormatVersion = 2
            };

            projectSerializer.SaveToFile(filePath, v1Project, createBackup: true);
            Assert.True(File.Exists(filePath));
            Assert.False(File.Exists(filePath + ".bak"));

            v1Project.Name = "Версия 2";
            projectSerializer.SaveToFile(filePath, v1Project, createBackup: true);

            Assert.True(File.Exists(filePath + ".bak"));
            var loaded = projectSerializer.LoadFromFile(filePath);
            Assert.Equal("Версия 2", loaded.Name);
        }

        [Fact]
        public void ProjectSerializer_LoadOlderVersion_ExecutesMigrationHandler()
        {
            var filePath = Path.Combine(_tempDirectory, "legacy_project.json");

            var writerV1 = new ProjectSerializer<TestEstimateProject>(currentFormatVersion: 1);
            writerV1.SaveToFile(filePath, new TestEstimateProject
            {
                SerializationId = 5,
                Name = "Legacy Estimate",
                FormatVersion = 1
            });

            var readerV2 = new ProjectSerializer<TestEstimateProject>(
                currentFormatVersion: 2,
                migrationHandler: (oldVersion, envelope) =>
                {
                    Assert.Equal(1, oldVersion);
                    var migrated = envelope.Data!;
                    migrated.Name += " [Migrated to v2]";
                    migrated.FormatVersion = 2;
                    return migrated;
                });

            var loaded = readerV2.LoadFromFile(filePath);
            Assert.Equal("Legacy Estimate [Migrated to v2]", loaded.Name);
            Assert.Equal(2, loaded.FormatVersion);
        }

        [Fact]
        public void ProjectSerializer_LoadNewerVersion_ThrowsInvalidDataException()
        {
            var filePath = Path.Combine(_tempDirectory, "future_project.json");

            var writerV3 = new ProjectSerializer<TestEstimateProject>(currentFormatVersion: 3);
            writerV3.SaveToFile(filePath, new TestEstimateProject
            {
                SerializationId = 9,
                Name = "Future Project",
                FormatVersion = 3
            });

            var readerV2 = new ProjectSerializer<TestEstimateProject>(currentFormatVersion: 2);

            Assert.Throws<InvalidDataException>(() => readerV2.LoadFromFile(filePath));
        }

        [Fact]
        public async ThreadingTask ProjectSerializer_PopulateFromFile_UpdatesOpenProject()
        {
            var filePath = Path.Combine(_tempDirectory, "populate_project.json");
            var projectSerializer = new ProjectSerializer<TestEstimateProject>(currentFormatVersion: 1);

            var savedProject = new TestEstimateProject
            {
                SerializationId = 1,
                Name = "Обновленный из файла проект",
                Elements = new List<EstimateElementBase>
                {
                    new WorkItemDto { SerializationId = 11, Title = "Монтаж кровли", Hours = 40 }
                }
            };
            await projectSerializer.SaveToFileAsync(filePath, savedProject);

            var openProject = new TestEstimateProject
            {
                SerializationId = 1,
                Name = "Текущий открытый проект"
            };

            projectSerializer.PopulateFromFile(openProject, filePath);

            Assert.Equal("Обновленный из файла проект", openProject.Name);
            Assert.Single(openProject.Elements);
            Assert.Equal("Монтаж кровли", openProject.Elements[0].Title);
        }
        #endregion

        #region SerializationDispatcher Tests
        [Fact]
        public void SerializationDispatcher_UnregisteredBinaryFormat_ThrowsNotSupportedException()
        {
            var binPath = Path.Combine(_tempDirectory, "packet.bin");
            Assert.Throws<NotSupportedException>(() => SerializationDispatcher.SaveToFile(binPath, new LifecycleNode()));
        }
        #endregion
    }
}
