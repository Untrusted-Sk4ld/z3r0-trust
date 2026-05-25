using System;
using System.IO;
using Xunit;
using ZeroTrustPanic;

namespace ZeroTrustPanic.Tests
{
    public class NodeIdentityTests : IDisposable
    {
        private readonly string _tempDir;

        public NodeIdentityTests()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(_tempDir);
        }

        [Fact]
        public void GenerateAndSaveLoadIdentity()
        {
            var identity = new NodeIdentity();
            identity.Save(_tempDir);

            string privPath = Path.Combine(_tempDir, "private.key");
            string pubPath = Path.Combine(_tempDir, "public.key");
            Assert.True(File.Exists(privPath));
            Assert.True(File.Exists(pubPath));

            var loaded = NodeIdentity.LoadFromFiles(privPath, pubPath);
            Assert.Equal(identity.PublicKeyBase64, loaded.PublicKeyBase64);
            Assert.Equal(identity.PrivateKeyBase64, loaded.PrivateKeyBase64);
        }

        public void Dispose()
        {
            try { Directory.Delete(_tempDir, true); } catch { }
        }
    }
}
