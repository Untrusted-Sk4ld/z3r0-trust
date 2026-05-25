using System;
using System.IO;
using Xunit;
using ZeroTrustPanic;

namespace ZeroTrustPanic.Tests
{
    public class ShredderTests : IDisposable
    {
        private readonly string _tempDir;
        private readonly string _testFile;

        public ShredderTests()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(_tempDir);
            _testFile = Path.Combine(_tempDir, "test.txt");
            File.WriteAllText(_testFile, new string('A', 1024)); // 1KB file
        }

        [Fact]
        public void SecureDeleteFile_RemovesFile()
        {
            Assert.True(File.Exists(_testFile));
            Shredder.SecureDelete(_testFile);
            Assert.False(File.Exists(_testFile));
        }

        public void Dispose()
        {
            try { Directory.Delete(_tempDir, true); } catch { }
        }
    }
}
