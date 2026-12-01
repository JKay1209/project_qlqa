namespace Shared.Protocol;

// Giao thức dạng dòng trên TCP (UTF-8, kết thúc bằng '\n'):  LỆNH|tham số|...
public static class Protocol
{
    public const char Separator = '|';

    // ---- Client -> Server ----
    public const string Auth = "AUTH";          // AUTH|{jwt}
    public const string Ping = "PING";          // PING  (heartbeat: Client gửi mỗi 5s; Server im lặng > 15s thì Client nối lại,
                                                //        Client im lặng > IdleTimeoutSeconds thì Server ngắt)
    public const string Sync = "SYNC";          // SYNC  (xin lại toàn bộ bàn + order đang mở)
    public const string Order = "ORDER";        // ORDER|{orderId:N}|{CreateOrderRequest}
    public const string Item = "ITEM";          // ITEM|{requestId:N}|{ItemStatusChangedEvent}
    public const string Table = "TABLE";        // TABLE|{requestId:N}|{TableChangedEvent}

    // ---- Server -> Client ----
    public const string Pong = "PONG";          // PONG  (trả lời PING ngay, không qua worker; Client xử lý nội bộ, không phát lên tầng trên)
    public const string AuthOk = "AUTH_OK";         // AUTH_OK|{role}
    public const string AuthFail = "AUTH_FAIL";     // AUTH_FAIL|{ErrorResponse}
    public const string Ack = "ACK";                // ACK|{id:N}                  đã xử lý
    public const string Nak = "NAK";                // NAK|{id:N}|{ErrorResponse}  từ chối hẳn
    public const string Retry = "RETRY";            // RETRY|{id:N}                lỗi tạm thời, gửi lại sau
    public const string Error = "ERROR";            // ERROR|{ErrorResponse}
    public const string OrderNew = "ORDER_NEW";     // ORDER_NEW|{OrderDto}  (Items = các món VỪA gửi)
    public const string ItemStatus = "ITEM_STATUS"; // ITEM_STATUS|{ItemStatusChangedEvent}
    public const string TableStatus = "TABLE_STATUS"; // TABLE_STATUS|{TableChangedEvent}
    public const string Tables = "TABLES";          // TABLES|[TableDto]
    public const string Orders = "ORDERS";          // ORDERS|[OrderDto]
  
    // ---- Tự tìm Server bằng UDP Broadcast (Task 14) ----
    // Cả hai gói đều được mã hóa bằng PacketCodec.
    public const int DiscoveryPort = 9001;
    public const string Discover = "DISCOVER";          // Client -> broadcast: DISCOVER
    public const string DiscoverOk = "DISCOVER_OK";     // Server -> Client:    DISCOVER_OK|{tcpPort}

    // Lệnh Server chấp nhận từ Client (Task 18: kiểm tra kiểu lệnh)
    public static readonly IReadOnlySet<string> ClientCommands =
        new HashSet<string> { Auth, Ping, Sync, Order, Item, Table };
}

    // =========================== split/merge table (task21) ====================================
    // ---- Client -> Server ----
    public const string MergeTables = "MERGE";    // MERGE|{requestId:N}|{MergeTablesRequest}
    public const string SplitTable = "SPLIT";    // SPLIT|{requestId:N}|{SplitTableRequest}
    public const string LockTables = "LOCK";     // LOCK|{requestId:N}|{TableLockRequest}
    public const string UnlockTables = "UNLOCK";   // UNLOCK|{requestId:N}|{TableLockRequest}

    // ---- Server -> Client ----
    public const string Locks = "LOCKS";         // LOCKS|[TableLockDto]  (toàn bộ khóa hiện có)
    public const string Refresh = "REFRESH";       // REFRESH  (bàn/order đã đổi, hãy SYNC lại)

    public static readonly IReadOnlySet<string> ClientCommands =
        new HashSet<string> { Auth, Ping, Sync, Order, Item, Table,
                            MergeTables, SplitTable, LockTables, UnlockTables };