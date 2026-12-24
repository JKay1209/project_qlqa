using Microsoft.EntityFrameworkCore;
using Server.Models.Entities;
using Server.Models.Entities.Inventory;
using Server.Security;
using Shared.Enums;

namespace Server.Models.Database;

// Tạo dữ liệu mẫu nếu bảng còn trống. Chạy khi server khởi động.
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<PasswordHasher>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        await SeedAdminAsync(db, hasher, config, logger);
        if (config.GetValue<bool>("Seed:DemoStaff"))
            await SeedStaffAccountsAsync(db, hasher, logger);   // Manager, Cashier, Kitchen, Waiter
        await SeedTablesAsync(db);
        await SeedMenuAsync(db);
        await SeedInventoryAsync(db);
        if (config.GetValue<bool>("Seed:DemoInvoices"))
            await SeedOldInvoicesAsync(db, logger);             // phải chạy SAU Tables + Menu + Staff
    }

    // Tạo tài khoản admin đầu tiên nếu bảng Users còn trống.
    private static async Task SeedAdminAsync(
        RestaurantDbContext db, PasswordHasher hasher, IConfiguration config, ILogger logger)
    {
        if (await db.Users.AnyAsync()) return;

        string password = config["Seed:AdminPassword"] ?? "Admin@123";
        db.Users.Add(new User
        {
            Username = "admin",
            PasswordHash = hasher.Hash(password),
            DisplayName = "Quản trị viên",
            Email = config["Seed:AdminEmail"],
            RoleId = (int)UserRole.Admin,
            IsActive = true
        });
        await db.SaveChangesAsync();
        logger.LogWarning("Đã tạo tài khoản mặc định 'admin'. Hãy đổi mật khẩu ngay.");
    }

    // ===================== Tạo tài khoản mẫu =====================
    // Mỗi vai trò 1 tài khoản mẫu: Quản lý, Thu ngân, Bếp, Phục vụ.
    // Mật khẩu tuân thủ AuthController.IsStrongPassword()
    private static async Task SeedStaffAccountsAsync(RestaurantDbContext db, PasswordHasher hasher, ILogger logger)
    {
        // Idempotent: nếu đã có manager1 thì coi như đã seed xong nhóm này.
        if (await db.Users.AnyAsync(u => u.Username == "manager1")) 
                return;

        var accounts = new[]
        {
            new { Username = "manager1", DisplayName = "Quản lý",  Role = UserRole.Manager, Password = "Manager@123"},
            new { Username = "cashier1", DisplayName = "Thu ngân",     Role = UserRole.Cashier, Password = "Cashier@123"},
            new { Username = "kitchen1", DisplayName = "Bếp", Role = UserRole.Kitchen, Password = "Kitchen@123" },
            new { Username = "waiter1",  DisplayName = "Phục vụ", Role = UserRole.Waiter,  Password = "Waiter@123"},
        };

        foreach (var a in accounts)
        {
            db.Users.Add(new User
            {
                Username = a.Username,
                PasswordHash = hasher.Hash(a.Password),
                DisplayName = a.DisplayName,
                RoleId = (int)a.Role,
                IsActive = true
            });
        }

        await db.SaveChangesAsync();
        logger.LogWarning("Đã tạo tài khoản nhân viên mẫu cho môi trường thử nghiệm.");
    }

    // Tạo 10 bàn mẫu nếu bảng Tables còn trống.
    private static async Task SeedTablesAsync(RestaurantDbContext db)
    {
        if (await db.Tables.AnyAsync()) return;

        for (int i = 1; i <= 10; i++)
        {
            db.Tables.Add(new Table
            {
                TableName = $"Bàn {i:00}",
                Capacity = i <= 6 ? 4 : 6,
                Status = TableStatus.Free
            });
        }
        await db.SaveChangesAsync();
    }

    // Tạo danh mục và món mẫu nếu bảng Categories còn trống.
    private static async Task SeedMenuAsync(RestaurantDbContext db)
    {
        if (await db.Categories.AnyAsync()) return;

        db.Categories.AddRange(
            new Category
            {
                Name = "Khai vị",
                MenuItems =
                {
                    new MenuItem { Name = "Gỏi cuốn", Price = 45000m },
                    new MenuItem { Name = "Chả giò", Price = 55000m }
                }
            },
            new Category
            {
                Name = "Món chính",
                MenuItems =
                {
                    new MenuItem { Name = "Cơm gà xối mỡ", Price = 65000m },
                    new MenuItem { Name = "Bò lúc lắc", Price = 120000m },
                    new MenuItem { Name = "Mì xào hải sản", Price = 85000m }
                }
            },
            new Category
            {
                Name = "Đồ uống",
                MenuItems =
                {
                    new MenuItem { Name = "Trà đá", Price = 10000m },
                    new MenuItem { Name = "Nước cam", Price = 35000m },
                    new MenuItem { Name = "Cà phê sữa", Price = 30000m }
                }
            },
            new Category
            {
                Name = "Tráng miệng",
                MenuItems =
                {
                    new MenuItem { Name = "Chè khúc bạch", Price = 35000m },
                    new MenuItem { Name = "Flan", Price = 25000m }
                }
            });
        await db.SaveChangesAsync();
    }

    // Tạo nhà cung cấp và nguyên liệu mẫu nếu bảng Suppliers còn trống (tồn đầu kỳ, không có dòng nhập/xuất).
    private static async Task SeedInventoryAsync(RestaurantDbContext db)
    {
        if (await db.Suppliers.AnyAsync()) return;

        var meat = new Supplier { Name = "Công ty Thực phẩm Sài Gòn", Phone = "0281234567" };
        var veg = new Supplier { Name = "Nông sản Đà Lạt", Phone = "0263123456" };
        db.Suppliers.AddRange(meat, veg);

        db.Ingredients.AddRange(
            new Ingredient { Name = "Thịt bò", Unit = "kg", QuantityOnHand = 3, MinQuantity = 10, Supplier = meat },  // thấp
            new Ingredient { Name = "Gà", Unit = "kg", QuantityOnHand = 12, MinQuantity = 10, Supplier = meat },  // sắp hết
            new Ingredient { Name = "Tôm", Unit = "kg", QuantityOnHand = 0, MinQuantity = 5, Supplier = meat },  // hết
            new Ingredient { Name = "Gạo", Unit = "kg", QuantityOnHand = 80, MinQuantity = 30, Supplier = veg },
            new Ingredient { Name = "Rau xà lách", Unit = "kg", QuantityOnHand = 9, MinQuantity = 8, Supplier = veg },
            new Ingredient { Name = "Trứng", Unit = "quả", QuantityOnHand = 200, MinQuantity = 60, Supplier = veg },
            new Ingredient { Name = "Cam", Unit = "kg", QuantityOnHand = 25, MinQuantity = 10, Supplier = veg },
            new Ingredient { Name = "Dầu ăn", Unit = "lít", QuantityOnHand = 40, MinQuantity = 15, Supplier = veg });
        await db.SaveChangesAsync();
    }

    // ===================== Tạo các hóa đơn =====================
    // Dữ liệu lịch sử phục vụ demo Báo cáo doanh thu / món bán chạy / mô phỏng what-if.
    // KHÔNG đổi Table.Status (bàn vẫn Free) và KHÔNG bắn socket event vì đây là dữ liệu quá khứ.
    private static async Task SeedOldInvoicesAsync(RestaurantDbContext db, ILogger logger)
    {
        if (await db.Orders.AnyAsync(o => o.Status == OrderStatus.Paid)) 
            return;

        var tables = await db.Tables.OrderBy(t => t.TableId).Take(3).ToListAsync();
        var items = await db.MenuItems.OrderBy(m => m.MenuItemId).ToListAsync();
        var waiter = await db.Users.FirstOrDefaultAsync(u => u.RoleId == (int)UserRole.Waiter);

        if (tables.Count < 3 || items.Count < 8 || waiter is null)
        {
            logger.LogWarning("Bỏ qua seed hóa đơn cũ: thiếu dữ liệu Tables/MenuItems/Waiter làm nền.");
            return;
        }

        // Mỗi hóa đơn: (ngày cách hiện tại bao lâu, bàn, nhân viên, danh sách (món, số lượng), phương thức TT)
        var invoices = new[]
        {
            new { DaysAgo = 7, Table = tables[0], Items = new[] { (items[0], 2), (items[2], 1), (items[5], 2) }, Method = PaymentMethod.Cash },
            new { DaysAgo = 5, Table = tables[1], Items = new[] { (items[3], 1), (items[6], 3), (items[7], 1) }, Method = PaymentMethod.Transfer },
            new { DaysAgo = 3, Table = tables[2], Items = new[] { (items[1], 2), (items[4], 1) },               Method = PaymentMethod.Cash },
            new { DaysAgo = 1, Table = tables[0], Items = new[] { (items[2], 1), (items[6], 2), (items[8 % items.Count], 1) }, Method = PaymentMethod.Transfer },
        };

        int count = 0;
        foreach (var inv in invoices)
        {
            count++;

            DateTime createdAt = DateTime.UtcNow.AddDays(-inv.DaysAgo).AddHours(-2);
            DateTime paidAt = DateTime.UtcNow.AddDays(-inv.DaysAgo);

            var order = new Order
            {
                TableId = inv.Table.TableId,
                UserId = waiter.UserId,
                Status = OrderStatus.Paid,
                CreatedAt = createdAt,
                PaidAt = paidAt,
                Note = "Hóa đơn mẫu (dữ liệu khởi tạo)"
            };

            decimal total = 0;
            foreach (var (item, qty) in inv.Items)
            {
                var detail = new OrderDetail
                {
                    MenuItemId = item.MenuItemId,
                    Quantity = qty,
                    UnitPrice = item.Price,          // chốt giá tại thời điểm bán, không phụ thuộc giá hiện tại
                    Status = ItemStatus.Served,
                    SentAt = createdAt
                };
                order.OrderDetails.Add(detail);
                total += item.Price * qty;
            }

            order.Payments.Add(new Payment
            {
                Amount = total,
                Method = inv.Method,
                PaidAt = paidAt,
                Reference = inv.Method == PaymentMethod.Transfer ? $"VIETQR_SEED_{inv.DaysAgo}" : null
            });

            db.Orders.Add(order);
        }

        await db.SaveChangesAsync();
        logger.LogInformation($"Đã tạo {count} hóa đơn mẫu (đã thanh toán) để demo báo cáo.", invoices.Length);
    }
}
