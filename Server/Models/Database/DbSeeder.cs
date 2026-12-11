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
        await SeedTablesAsync(db);
        await SeedMenuAsync(db);
        await SeedInventoryAsync(db);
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
}