namespace Shared.Constants;

public static class ApiRoutes
{
    public const string Me = Auth + "/me";

    // ==================== Auth =======================
    public const string Auth = "/api/auth";
    public const string Login = Auth + "/login";
    public const string Register = Auth + "/register";
    public const string ForgotPassword = Auth + "/forgot-password";
    public const string VerifyOtp = Auth + "/verify-otp";
    public const string ResetPassword = Auth + "/reset-password";
    

    public const string Tables = "/api/tables";
    public const string Menu = "/api/menu";
    public const string Orders = "/api/orders";
    public const string Payments = "/api/payments";
    public const string Employees = "/api/employees";

    // ==================== Giám sát Socket Server ====================
    public const string SocketServer = "/api/server";
    public const string SocketServerStatus = SocketServer + "/status";
    public const string SocketServerClients = SocketServer + "/clients";

    // ==================== Báo cáo doanh thu ====================
    public const string Reports = "/api/reports";
    public const string ReportRevenue = Reports + "/revenue";
    public const string ReportItems = Reports + "/items";

    // =================== Quản lý kho =====================
    public const string Inventory = "/api/inventory";
    public const string InventoryIngredients = Inventory + "/ingredients";
    public const string InventorySuppliers = Inventory + "/suppliers";
    public const string InventoryMovements = Inventory + "/movements";

    // ==================== Mô phỏng what-if ====================
    public const string Simulation = "/api/simulation";
    public const string SimulationBaseline = Simulation + "/baseline";

}
