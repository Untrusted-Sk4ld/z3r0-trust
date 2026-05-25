using System;
using System.IO;

namespace ZeroTrustPanic
{
    /// <summary>
    /// Public API of the library. CLI and other developers can use this class to
    /// generate identities, perform secure file deletion, and start network discovery.
    /// </summary>
    public static class ZeroTrustPanicEngine
    {
        /// <summary>
        /// Yeni bir Ed25519 kimlik çifti üretir ve belirtilen klasöre kaydeder.
        /// </summary>
        public static void Init(string keysDirectory)
        {
            var node = new NodeIdentity();
            node.Save(keysDirectory);
            node.Dispose();
        }

        /// <summary>
        /// Tek dosyayı ya da bir klasörü güvenli şekilde siler.
        /// </summary>
        public static void Shred(string path)
        {
            if (File.Exists(path))
            {
                Shredder.SecureDelete(path);
            }
            else if (Directory.Exists(path))
            {
                foreach (var file in Directory.GetFiles(path, "*", SearchOption.AllDirectories))
                {
                    Shredder.SecureDelete(file);
                }
            }
            else
            {
                throw new FileNotFoundException($"Path not found: {path}");
            }
        }

        /// <summary>
        /// Ağ keşfi daemon'ını başlatır ve geri döndürür. Kullanıcı istediği zaman Dispose eder.
        /// </summary>
        public static NetworkDaemon StartNetwork(NodeIdentity identity)
        {
            var daemon = new NetworkDaemon(identity);
            daemon.BroadcastPresence();
            return daemon;
        }
    }
}
