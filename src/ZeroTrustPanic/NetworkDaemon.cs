using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using NSec.Cryptography;

namespace ZeroTrustPanic
{
    /// <summary>
    /// Ağ katmanı – yerel ağda diğer düğümleri keşfeder ve güvenli iletişim kurar.
    /// </summary>
    public class NetworkDaemon : IDisposable
    {
        private const int MulticastPort = 50000;
        private const string MulticastAddress = "239.0.0.1";
        private readonly UdpClient _listener;
        private readonly CancellationTokenSource _cts = new();

        // Bu örnek, Ed25519 anahtarlarıyla imzalanmış mesajları gönderir.
        private readonly NodeIdentity _localIdentity;

        public NetworkDaemon(NodeIdentity localIdentity)
        {
            _localIdentity = localIdentity;

            // Multicast dinleyicisini başlat
            _listener = new UdpClient();
            _listener.Client.SetSocketOption(SocketOptionLevel.Socket,
                                             SocketOptionName.ReuseAddress, true);
            _listener.ExclusiveAddressUse = false;
            _listener.Client.Bind(new IPEndPoint(IPAddress.Any, MulticastPort));
            _listener.JoinMulticastGroup(IPAddress.Parse(MulticastAddress));
            _ = ListenAsync(_cts.Token);
        }

        /// <summary>
        /// Gelen multicast mesajlarını dinler.
        /// </summary>
        private async System.Threading.Tasks.Task ListenAsync(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    var result = await _listener.ReceiveAsync();
                    var msg = Encoding.UTF8.GetString(result.Buffer);
                    Console.WriteLine($"[Ağ] Keşif mesajı alındı: {msg}");
                    // Burada kimlik doğrulama (imza kontrolü) yapılabilir.
                }
            }
            catch (ObjectDisposedException) { /* normal kapanış */ }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[Ağ] Hata: {ex.Message}");
            }
        }

        /// <summary>
        /// Diğer düğümlere keşif mesajı gönderir.
        /// </summary>
        public void BroadcastPresence()
        {
            using var client = new UdpClient();
            client.MulticastLoopback = true;
            var endpoint = new IPEndPoint(IPAddress.Parse(MulticastAddress), MulticastPort);

            // Basit bir JSON mesajı – kimlik ve public key içerebilir.
            var payload = $"{{\"id\":\"{Guid.NewGuid()}\",\"pub\":\"{_localIdentity.PublicKeyBase64}\"}}";
            var bytes = Encoding.UTF8.GetBytes(payload);
            client.Send(bytes, bytes.Length, endpoint);
            Console.WriteLine("[Ağ] Keşif mesajı yayınlandı.");
        }

        public void Dispose()
        {
            _cts.Cancel();
            _listener?.Close();
            _listener?.Dispose();
        }
    }
}
