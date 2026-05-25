using System;
using System.IO;
using NSec.Cryptography;

namespace ZeroTrustPanic
{
    public class NodeIdentity : IDisposable
    {
        private Key _key;
        private byte[] _privateKeyBytes; // keep a copy for export without requiring key export policy

        public Key Key => _key; // Exposes the private key (holds both private and public parts)
        public PublicKey PublicKey => _key.PublicKey;
        public string PublicKeyBase64 => Convert.ToBase64String(PublicKey.Export(KeyBlobFormat.RawPublicKey));
        public string PrivateKeyBase64 => Convert.ToBase64String(_privateKeyBytes);

        public NodeIdentity()
        {
            // Generate Ed25519 key pair with exportable private key (needed for serialization)
            var algorithm = SignatureAlgorithm.Ed25519;
            var creationParams = new KeyCreationParameters
            {
                ExportPolicy = KeyExportPolicies.AllowPlaintextExport
            };
            _key = Key.Create(algorithm, creationParams);
            // Store the private key bytes for later export without invoking Key.Export
            _privateKeyBytes = _key.Export(KeyBlobFormat.RawPrivateKey);
        }

        // Load from existing key files (private.key and public.key).
        public static NodeIdentity LoadFromFiles(string privateKeyPath, string publicKeyPath)
        {
            var privateKeyBytes = File.ReadAllBytes(privateKeyPath);
            var algorithm = SignatureAlgorithm.Ed25519;
            // Import the private key; it will have default export policy (no export needed for tests)
            var key = Key.Import(algorithm, privateKeyBytes, KeyBlobFormat.RawPrivateKey);
            return new NodeIdentity { _key = key, _privateKeyBytes = privateKeyBytes };
        }

        // Save keys to the specified directory.
        public void Save(string directory)
        {
            Directory.CreateDirectory(directory);
            // Write the stored private key bytes
            File.WriteAllBytes(Path.Combine(directory, "private.key"), _privateKeyBytes);
            File.WriteAllBytes(Path.Combine(directory, "public.key"), PublicKey.Export(KeyBlobFormat.RawPublicKey));
        }

        public void Dispose()
        {
            _key?.Dispose();
        }
    }
}
