using System;
using System.IO;

namespace Lotus.Core.FileSystem
{
    /// <summary>
    /// Тесты для критических участков FileSystem.
    /// </summary>
    public class FileSystemCriticalTests
    {
        /// <summary>
        /// Рекурсивная синхронная загрузка существующей директории заполняет дочерние элементы.
        /// </summary>
        [Fact]
        public void LoadRecursiveSync_WithValidPath_WorksCorrectly()
        {
            var tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            var tempDir = new DirectoryInfo(tempPath);
            tempDir.Create();

            try
            {
                tempDir.CreateSubdirectory("SubDir");
                var testFile = new FileInfo(Path.Combine(tempPath, "test.txt"));
                File.WriteAllText(testFile.FullName, "test");

                var directory = new FileSystemDirectory(tempDir);
                directory.LoadRecursiveSync();

                Assert.True(directory.Entities.Count > 0, "Directory should contain entities");
            }
            finally
            {
                if (tempDir.Exists)
                {
                    tempDir.Delete(true);
                }
            }
        }

        /// <summary>
        /// Рекурсивная синхронная загрузка пустой директории завершается без ошибки.
        /// </summary>
        [Fact]
        public void LoadRecursiveSync_WithEmptyDirectory_WorksCorrectly()
        {
            var tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            var tempDir = new DirectoryInfo(tempPath);
            tempDir.Create();

            try
            {
                var directory = new FileSystemDirectory(tempDir);
                directory.LoadRecursiveSync();

                Assert.NotNull(directory.Entities);
                Assert.Empty(directory.Entities);
            }
            finally
            {
                if (tempDir.Exists)
                {
                    tempDir.Delete(true);
                }
            }
        }

        /// <summary>
        /// Рекурсивная синхронная загрузка несуществующей директории обрабатывается без исключения.
        /// </summary>
        [Fact]
        public void LoadRecursiveSync_WithNonExistentDirectory_HandlesGracefully()
        {
            var nonExistentPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            var nonExistentDir = new DirectoryInfo(nonExistentPath);

            var directory = new FileSystemDirectory(nonExistentDir);
            directory.LoadRecursiveSync();

            Assert.False(directory.Exists);
            Assert.Empty(directory.Entities);
        }

        /// <summary>
        /// Рекурсивная загрузка двух уровней заполняет дочерние элементы вложенных директорий.
        /// </summary>
        [Fact]
        public void LoadRecursiveSync_WithNestedDirectories_WorksCorrectly()
        {
            var tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            var tempDir = new DirectoryInfo(tempPath);
            tempDir.Create();

            try
            {
                var subDir1 = tempDir.CreateSubdirectory("Level1");
                var subDir2 = subDir1.CreateSubdirectory("Level2");
                File.WriteAllText(Path.Combine(subDir2.FullName, "test.txt"), "test");

                var directory = new FileSystemDirectory(tempDir);
                directory.LoadRecursiveSync();

                Assert.True(directory.Entities.Count > 0, "Directory should contain entities");
                var level1 = Assert.IsType<FileSystemDirectory>(directory.Entities[0]);
                Assert.True(level1.Entities.Count > 0, "First nested directory should be loaded");
                var level2 = Assert.IsType<FileSystemDirectory>(level1.Entities[0]);
                Assert.True(level2.Entities.Count > 0, "Second nested directory should be loaded");
            }
            finally
            {
                if (tempDir.Exists)
                {
                    tempDir.Delete(true);
                }
            }
        }
    }
}
