namespace Shared.Protocol;

// Giao thức dạng dòng trên TCP (UTF-8, kết thúc bằng '\n'):  LỆNH|tham số|...
public static class Protocol
{
    public const char Separator = '|';

    // ---- Client -> Server ----
    public const string Auth = "AUTH";          // AUTH|{jwt}
    public const string Ping = "PING";          // heartbeat
    public const string Sync = "SYNC";          // xin lại toàn bộ bàn + order đang mở
    public const string Order = "ORDER";        // ORDER|{orderId:N}|{CreateOrderRequest}
    public const string Item = "ITEM";          // ITEM|{requestId:N}|{ItemStatusChangedEvent}
    public const string Table = "TABLE";        // TABLE|{requestId:N}|{TableChangedEvent}

    // ---- Server -> Client ----
    public const string Pong = "PONG";
    public const string AuthOk = "AUTH_OK";         // AUTH_OK|{role}
    public const string AuthFail = "AUTH_FAIL";     // AUTH_FAIL|{ErrorResponse}
    public const string Ack = "ACK";                // ACK|{id:N}
    public const string Nak = "NAK";                // NAK|{id:N}|{ErrorResponse}
    public const string Retry = "RETRY";            // RETRY|{id:N}
    public const string Error = "ERROR";            // ERROR|{ErrorResponse}
    public const string OrderNew = "ORDER_NEW";
    public const string ItemStatus = "ITEM_STATUS";
    public const string TableStatus = "TABLE_STATUS";
    public const string Tables = "TABLES";
    public const string Orders = "ORDERS";

    // ---- Tự tìm Server bằng UDP Broadcast (Task 14) ----
    public const int DiscoveryPort = 9001;
    public const string Discover = "DISCOVER";
    public const string DiscoverOk = "DISCOVER_OK";     // DISCOVER_OK|{tcpPort}

    // =========================== split/merge table (task21) ====================================
    public const string MergeTables = "MERGE";    // MERGE|{requestId:N}|{MergeTablesRequest}
    public const string SplitTable = "SPLIT";     // SPLIT|{requestId:N}|{SplitTableRequest}
    public const string LockTables = "LOCK";      // LOCK|{requestId:N}|{TableLockRequest}
    public const string UnlockTables = "UNLOCK";  // UNLOCK|{requestId:N}|{TableLockRequest}
    public const string Locks = "LOCKS";          // LOCKS|[TableLockDto]
    public const string Refresh = "REFRESH";      // REFRESH
    public const string PaymentDone = "PAYMENT_DONE";   // PAYMENT_DONE|{PaymentCompletedEvent}


    // =========================== Thực đơn / danh mục / khuyến mãi ====================================
    // Mọi lệnh có dạng  LỆNH|{requestId:N}|{json}.
    // Đọc (mọi nhân viên):  MENU_GET, PROMO_GET  -> DATA|{id:N}|{json}
    // Ghi (Admin/Manager):  còn lại             -> ACK|{id:N} hoặc NAK|{id:N}|{ErrorResponse}
    //                       ghi xong Server broadcast MENU_CHANGED để các máy tự tải lại.
    public const string MenuGet = "MENU_GET";               // {MenuQueryRequest}       -> DATA {MenuDto}
    public const string MenuItemAdd = "MENU_ITEM_ADD";      // {SaveMenuItemRequest}
    public const string MenuItemUpdate = "MENU_ITEM_UPDATE";// {SaveMenuItemRequest}
    public const string MenuItemDelete = "MENU_ITEM_DEL";   // {EntityIdRequest}
    public const string MenuCatAdd = "MENU_CAT_ADD";        // {SaveCategoryRequest}
    public const string MenuCatUpdate = "MENU_CAT_UPDATE";  // {SaveCategoryRequest}
    public const string MenuCatDelete = "MENU_CAT_DEL";     // {EntityIdRequest}
    public const string PromoGet = "PROMO_GET";             // {}                       -> DATA [PromotionDto]
    public const string PromoAdd = "PROMO_ADD";             // {PromotionDto}
    public const string PromoUpdate = "PROMO_UPDATE";       // {PromotionDto}
    public const string PromoDelete = "PROMO_DEL";          // {EntityIdRequest}

    public const string Data = "DATA";                      // DATA|{id:N}|{json}  (Server -> Client)
    public const string MenuChanged = "MENU_CHANGED";       // MENU_CHANGED (broadcast: thực đơn/khuyến mãi vừa đổi)

    // =================================== Quản lý kho ==========================
    public const string InventoryAlert = "STOCK_ALERT";   // STOCK_ALERT|{InventoryAlertEvent}

    public static readonly IReadOnlySet<string> MenuCommands = new HashSet<string>
    {
        MenuGet, MenuItemAdd, MenuItemUpdate, MenuItemDelete,
        MenuCatAdd, MenuCatUpdate, MenuCatDelete,
        PromoGet, PromoAdd, PromoUpdate, PromoDelete
    };

    // Lệnh Server chấp nhận từ Client (khai báo SAU MenuCommands vì dùng giá trị của nó)
    public static readonly IReadOnlySet<string> ClientCommands =
        new HashSet<string>(MenuCommands)
        {
            Auth, Ping, Sync, Order, Item, Table,
            MergeTables, SplitTable, LockTables, UnlockTables
        };
}