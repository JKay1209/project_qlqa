using Shared.DTOs.Inventory;

namespace Client.Network.Sockets;

// Phần kho nguyên liệu của RealtimeConnection.
internal sealed partial class RealtimeConnection
{
    // Server báo nguyên liệu vừa xuống mức tối thiểu. Gọi từ luồng nền: UI phải dùng BeginInvoke.
    public event Action<InventoryAlertEvent>? InventoryAlert;
}