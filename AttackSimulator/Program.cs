using System.Net.Sockets;
using System.Text;

namespace AttackSimulator;

internal class Program
{
    private static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        string host = "127.0.0.1";
        int port = 9000;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== AttackSimulator (Task 37) ===");
            Console.WriteLine($"Target: {host}:{port}");
            Console.WriteLine("1. Connection Flood (test MaxClientsPerIp / ConnectionLimiter)");
            Console.WriteLine("2. Bad Packet Flood (test sai Magic/version 5/5 -> IpBanList)");
            Console.WriteLine("3. Zombie / Slowloris (mo ket noi giu im -> test don sau 15s)");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon che do: ");

            string? choice = Console.ReadLine()?.Trim();
            if (choice == "0" || string.IsNullOrEmpty(choice)) break;

            switch (choice)
            {
                case "1":
                    await RunConnectionFloodAsync(host, port, count: 60);
                    break;
                case "2":
                    await RunBadPacketFloodAsync(host, port, packets: 8);
                    break;
                case "3":
                    await RunZombieAttackAsync(host, port, count: 15, holdSeconds: 18);
                    break;
                default:
                    Console.WriteLine("Lua chon khong hop le.");
                    break;
            }
        }
    }

    private static async Task RunConnectionFloodAsync(string host, int port, int count)
    {
        Console.WriteLine($"[1] Dang mo {count} ket noi dong thoi toi {host}:{port}...");
        int accepted = 0;
        int rejected = 0;
        var clients = new List<TcpClient>();

        var tasks = Enumerable.Range(0, count).Select(async _ =>
        {
            var tcp = new TcpClient();
            try
            {
                await tcp.ConnectAsync(host, port);
                lock (clients) clients.Add(tcp);
                Interlocked.Increment(ref accepted);
            }
            catch
            {
                tcp.Dispose();
                Interlocked.Increment(ref rejected);
            }
        });

        await Task.WhenAll(tasks);
        Console.WriteLine($"Ket qua: Accepted = {accepted} | Rejected/Failed = {rejected}");
        Console.WriteLine("Nhan Enter de dong tat ca ket noi...");
        Console.ReadLine();

        foreach (var c in clients) c.Dispose();
    }

    private static async Task RunBadPacketFloodAsync(string host, int port, int packets)
    {
        Console.WriteLine($"[2] Dang gui {packets} goi rac lien tiep toi {host}:{port}...");
        try
        {
            using var tcp = new TcpClient();
            await tcp.ConnectAsync(host, port);
            using var stream = tcp.GetStream();
            using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

            for (int i = 1; i <= packets; i++)
            {
                try
                {
                    await writer.WriteLineAsync($"FAKE_PACKET_{i}_INVALID_MAGIC");
                    Console.WriteLine($"  -> Da gui goi rac #{i}");
                    await Task.Delay(150);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  [!] Bi ngat ket noi o goi #{i}: {ex.Message}");
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[!] Khong ket noi duoc (co the IP da bi ban): {ex.Message}");
        }
    }

    private static async Task RunZombieAttackAsync(string host, int port, int count, int holdSeconds)
    {
        Console.WriteLine($"[3] Mo {count} ket noi zombie va giu im trong {holdSeconds}s...");
        var clients = new List<TcpClient>();

        for (int i = 0; i < count; i++)
        {
            try
            {
                var tcp = new TcpClient();
                await tcp.ConnectAsync(host, port);
                clients.Add(tcp);
            }
            catch
            {
                break;
            }
        }

        Console.WriteLine($"Da mo {clients.Count} zombie. Cho {holdSeconds}s de xem Server tu don...");
        await Task.Delay(TimeSpan.FromSeconds(holdSeconds));

        foreach (var c in clients) c.Dispose();
        Console.WriteLine("Hoan tat Zombie test.");
    }
}