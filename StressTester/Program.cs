using System.Diagnostics;
using System.Net.Sockets;
using System.Text;
using Shared.Protocol;

namespace StressTester;

internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        var host = GetArg(args, "--host", "127.0.0.1");
        var port = int.Parse(GetArg(args, "--port", "9000"));
        var clientsPerRound = int.Parse(GetArg(args, "--clients", "50"));
        var rounds = int.Parse(GetArg(args, "--rounds", "5"));
        var messagesPerClient = int.Parse(GetArg(args, "--msgs", "10"));

        // Lấy AES key từ --key, biến môi trường QLQA_AES_KEY, hoặc nhập tay từ Server/appsettings.json (SocketServer:AesKey)
        var aesKey = GetArg(args, "--key", Environment.GetEnvironmentVariable("QLQA_AES_KEY") ?? "");
        if (string.IsNullOrWhiteSpace(aesKey))
        {
            Console.Write("Nhap SocketServer:AesKey (trong Server/appsettings.json): ");
            aesKey = Console.ReadLine()?.Trim() ?? "";
        }

        var codec = PacketCodec.FromBase64(aesKey);

        Console.WriteLine();
        Console.WriteLine($"=== StressTester (Task 28 - PacketCodec) ===");
        Console.WriteLine($"Target: {host}:{port} | Clients/round: {clientsPerRound} | Rounds: {rounds} | Msgs/client: {messagesPerClient}");
        Console.WriteLine();

        for (int round = 1; round <= rounds; round++)
        {
            var sw = Stopwatch.StartNew();
            int connected = 0;
            int failed = 0;
            int pongs = 0;
            long totalLatencyMs = 0;
            long maxLatencyMs = 0;

            var tasks = Enumerable.Range(0, clientsPerRound).Select(async _ =>
            {
                try
                {
                    using var tcp = new TcpClient();
                    await tcp.ConnectAsync(host, port);
                    Interlocked.Increment(ref connected);

                    using var stream = tcp.GetStream();
                    using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
                    using var writer = new StreamWriter(stream, Encoding.UTF8, leaveOpen: true) { AutoFlush = true };

                    for (int m = 0; m < messagesPerClient; m++)
                    {
                        var msgSw = Stopwatch.StartNew();
                        await writer.WriteLineAsync(codec.Encode("PING"));
                        string? line = await reader.ReadLineAsync();
                        msgSw.Stop();

                        if (line != null && codec.TryDecode(line, out var plain, out string? _) && plain == "PONG")
                        {
                            Interlocked.Increment(ref pongs);
                            long ms = msgSw.ElapsedMilliseconds;
                            Interlocked.Add(ref totalLatencyMs, ms);
                            UpdateMax(ref maxLatencyMs, ms);
                        }
                    }
                }
                catch
                {
                    Interlocked.Increment(ref failed);
                }
            });

            await Task.WhenAll(tasks);
            sw.Stop();

            double avgLatency = pongs > 0 ? (double)totalLatencyMs / pongs : 0;
            Console.WriteLine(
                $"[Round {round}/{rounds}] Connected: {connected}, Rejected/Failed: {failed}, " +
                $"PONGs: {pongs}, Avg: {avgLatency:F1} ms, Max: {maxLatencyMs} ms, Time: {sw.ElapsedMilliseconds} ms");

            await Task.Delay(500);
        }

        Console.WriteLine();
        Console.WriteLine("Hoan tat! Kiem tra RAM cua tien trinh Server trong Diagnostic Tools / Task Manager.");
        return 0;
    }

    private static string GetArg(string[] args, string name, string defaultValue)
    {
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
                return args[i + 1];
        }
        return defaultValue;
    }

    private static void UpdateMax(ref long target, long value)
    {
        long current;
        do
        {
            current = Volatile.Read(ref target);
            if (value <= current) return;
        } while (Interlocked.CompareExchange(ref target, value, current) != current);
    }
}