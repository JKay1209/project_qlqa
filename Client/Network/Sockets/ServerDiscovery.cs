using System.Net;
using System.Net.Sockets;
using System.Text;
using Shared.Protocol;

namespace Client.Network.Socket;

// Task 14: gửi UDP broadcast để tự tìm Server trong mạng LAN.
// Gói hỏi và gói trả lời đều mã hóa AES; gói sai khóa bị bỏ qua.
internal static class ServerDiscovery
{
    // Trả (IP, cổng TCP) của Server, hoặc null nếu không ai trả lời.
    public static async Task<(string Host, int Port)?> FindAsync(
        PacketCodec codec,
        int attempts = 3,
        TimeSpan? waitPerAttempt = null,
        CancellationToken ct = default)
    {
        var wait = waitPerAttempt ?? TimeSpan.FromSeconds(1.5);
        byte[] request = Encoding.UTF8.GetBytes(codec.Encode(Protocol.Discover));

        using var udp = new UdpClient(AddressFamily.InterNetwork) { EnableBroadcast = true };

        for (int i = 0; i < attempts && !ct.IsCancellationRequested; i++)
        {
            try
            {
                // Broadcast cho cả LAN + gửi thẳng vào máy này (Server chạy cùng máy)
                await udp.SendAsync(request.AsMemory(), new IPEndPoint(IPAddress.Broadcast, Protocol.DiscoveryPort), ct);
                await udp.SendAsync(request.AsMemory(), new IPEndPoint(IPAddress.Loopback, Protocol.DiscoveryPort), ct);
            }
            catch (SocketException)
            {
                continue;   // chưa có mạng: thử lại lượt sau
            }

            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(wait);

            try
            {
                while (true)
                {
                    UdpReceiveResult r;
                    try
                    {
                        r = await udp.ReceiveAsync(cts.Token);
                    }
                    catch (SocketException)
                    {
                        continue;   // Windows báo lỗi khi gói gửi tới cổng không ai nghe; vẫn chờ phản hồi thật
                    }

                    string text = Encoding.UTF8.GetString(r.Buffer);
                    if (!codec.TryDecode(text, out string plain, out _)) continue;

                    string[] parts = plain.Split(Protocol.Separator, 2);
                    if (parts.Length == 2
                        && parts[0] == Protocol.DiscoverOk
                        && int.TryParse(parts[1], out int port)
                        && port is > 0 and <= 65535)
                    {
                        return (r.RemoteEndPoint.Address.ToString(), port);
                    }
                }
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested)
            {
                // hết thời gian chờ lượt này, thử lượt tiếp
            }
        }

        return null;
    }
}