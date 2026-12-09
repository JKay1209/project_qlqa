using System.Net;
using System.Net.Sockets;
using System.Text;
using Microsoft.Extensions.Options;
using Server.Config.Options;
using Shared.Protocol;

namespace Server.Network.Discovery;

// Task 14: trả lời gói UDP broadcast để Client tự tìm ra địa chỉ Server.
// Gói hỏi phải mã hóa đúng khóa AES; gói lạ thì im lặng, không phản hồi.
public class DiscoveryResponder(
    ILogger<DiscoveryResponder> logger,
    IOptions<SocketServerOptions> options,
    PacketCodec codec) : BackgroundService
{
    private const int MaxPacketBytes = 512;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        int tcpPort = options.Value.Port;

        UdpClient udp;
        try
        {
            udp = new UdpClient(new IPEndPoint(IPAddress.Any, Protocol.DiscoveryPort));
        }
        catch (SocketException ex)
        {
            logger.LogError(ex, "Không mở được cổng UDP {Port} để Client tự tìm Server.", Protocol.DiscoveryPort);
            return;
        }

        using (udp)
        {
            logger.LogInformation("Discovery: đang nghe UDP cổng {Port}.", Protocol.DiscoveryPort);

            while (!stoppingToken.IsCancellationRequested)
            {
                UdpReceiveResult packet;
                try
                {
                    packet = await udp.ReceiveAsync(stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (SocketException ex)
                {
                    // Windows báo lỗi này khi gói trả lời tới máy đã tắt; bỏ qua, nghe tiếp
                    if (ex.SocketErrorCode != SocketError.ConnectionReset)
                    {
                        logger.LogWarning("Lỗi UDP discovery: {Message}", ex.Message);
                        await Task.Delay(500, CancellationToken.None);
                    }
                    continue;
                }

                if (packet.Buffer.Length > MaxPacketBytes) continue;

                string text = Encoding.UTF8.GetString(packet.Buffer);
                if (!codec.TryDecode(text, out string plain, out _) || plain != Protocol.Discover)
                    continue;

                byte[] reply = Encoding.UTF8.GetBytes(codec.Encode($"{Protocol.DiscoverOk}|{tcpPort}"));
                try
                {
                    await udp.SendAsync(reply.AsMemory(), packet.RemoteEndPoint, stoppingToken);
                    logger.LogInformation("Discovery: đã trả lời {Endpoint}.", packet.RemoteEndPoint);
                }
                catch (SocketException ex)
                {
                    logger.LogDebug("Không gửi được phản hồi discovery: {Message}", ex.Message);
                }
            }
        }
    }
}