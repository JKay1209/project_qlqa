using System.Diagnostics;
using System.Net.Sockets;
using System.Text;
using Shared.Protocol;

namespace ServerMonitor;

internal class Program
{
    private static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        string host = "127.0.0.1";
        int port = 9000;

        Console.Write("Nhap SocketServer:AesKey (trong Server/appsettings.json): ");
        string aesKey = Console.ReadLine()?.Trim() ?? "";
        var codec = PacketCodec.FromBase64(aesKey);

        int okCount = 0;
        int failCount = 0;
        var startedAt = DateTime.Now;

        Console.WriteLine();
        Console.WriteLine("=== ServerMonitor (Task 36) - Nhan Ctrl+C de dung ===");
        Console.WriteLine($"Target: {host}:{port}");
        Console.WriteLine();

        while (true)
        {
            var sw = Stopwatch.StartNew();
            bool online = false;
            long latencyMs = 0;
            string statusNote = "";

            try
            {
                using var tcp = new TcpClient();
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
                await tcp.ConnectAsync(host, port, cts.Token);

                using var stream = tcp.GetStream();
                using var reader = new StreamReader(stream, new UTF8Encoding(false), leaveOpen: true);
                using var writer = new StreamWriter(stream, new UTF8Encoding(false), leaveOpen: true) { AutoFlush = true };

                await writer.WriteLineAsync(codec.Encode("PING"));
                string? line = await reader.ReadLineAsync(cts.Token);
                sw.Stop();
                latencyMs = sw.ElapsedMilliseconds;

                if (line != null && codec.TryDecode(line, out var plain, out string? _) && plain == "PONG")
                {
                    online = true;
                    okCount++;
                }
                else
                {
                    failCount++;
                    statusNote = "Phan hoi khong hop le";
                }
            }
            catch (Exception ex)
            {
                sw.Stop();
                failCount++;
                statusNote = ex.Message;
            }

            string ramInfo = GetServerProcessRam();
            string time = DateTime.Now.ToString("HH:mm:ss");
            TimeSpan uptime = DateTime.Now - startedAt;

            Console.ForegroundColor = online ? ConsoleColor.Green : ConsoleColor.Red;
            Console.Write(online ? $"[{time}] ONLINE " : $"[{time}] OFFLINE");
            Console.ResetColor();

            if (online)
            {
                Console.WriteLine($" | Latency: {latencyMs,3} ms | OK: {okCount} | Fail: {failCount} | {ramInfo} | Monitor Uptime: {uptime:hh\\:mm\\:ss}");
            }
            else
            {
                Console.WriteLine($" | Fail: {failCount} | Loi: {statusNote}");
            }

            await Task.Delay(2000);
        }
    }

    private static string GetServerProcessRam()
    {
        var proc = Process.GetProcessesByName("Server").FirstOrDefault();
        if (proc == null) return "Server RAM: N/A";
        double mb = proc.WorkingSet64 / (1024.0 * 1024.0);
        return $"Server RAM: {mb:F1} MB";
    }
}