namespace Server;

// TCP có một worker. HTTP thanh toán cần tham gia cùng vùng cập nhật bàn và đơn.
internal static class RestaurantGate
{
    private static readonly SemaphoreSlim Gate = new(1, 1);

    public static async Task<IDisposable> EnterAsync(CancellationToken ct)
    {
        await Gate.WaitAsync(ct);
        return new Lease();
    }

    private sealed class Lease : IDisposable
    {
        public void Dispose() => Gate.Release();
    }
}
