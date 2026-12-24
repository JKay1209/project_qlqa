using Microsoft.EntityFrameworkCore;
using Server.Services.Payment;
using Microsoft.Extensions.Options;
using Server.Config.Extensions;
using Server.Config.Options;
using Server.Middleware;
using Server.Models.Database;
using Server.Network;
using Server.Network.Discovery;
using Server.Network.Routing;
using Server.Network.Tcp;
using Server.Repositories;
using Server.Security;
using Server.Services.Auth;
using Server.Services.IncomeReport;
using Server.Services.Inventory;
using Server.Services.Menu;
using Server.Services.Restaurant;
using Server.Services.Simulation;
using System.Text.Json.Serialization;
using Server.Network.Menu;


var builder = WebApplication.CreateBuilder(args);

// Controllers + enum dạng chữ (khớp JsonDefaults bên Client)
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Database, JWT
builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);

// DI
builder.Services.AddSingleton<PasswordHasher>();
builder.Services.AddSingleton<JwtService>();
builder.Services.AddScoped<EmployeeRepository>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<MenuRepository>();       // Task 15: thực đơn
builder.Services.AddScoped<MenuService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.Configure<VietQROptions>(builder.Configuration.GetSection(VietQROptions.SectionName));
builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection(EmailOptions.SectionName));
builder.Services.AddSingleton<EmailService>();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<TokenBlacklist>();
builder.Services.AddSingleton<LoginThrottle>();
builder.Services.AddScoped<ReportService>();        // Task 25: Báo cáo doanh thu
builder.Services.AddScoped<InventoryService>();     // Task 32: Kho nguyên liệu
builder.Services.AddScoped<SimulationService>();    // What-if Simulation

// Chuẩn bị cho real-time
builder.Services.AddSignalR();

// Socket server TCP
builder.Services.Configure<SocketServerOptions>(builder.Configuration.GetSection(SocketServerOptions.SectionName));
builder.Services.AddSingleton<ClientRegistry>();

builder.Services.AddSingleton(sp =>
    Shared.Protocol.PacketCodec.FromBase64(
        sp.GetRequiredService<IOptions<SocketServerOptions>>().Value.AesKey));

// Định tuyến order / trạng thái bàn
builder.Services.AddSingleton<IBackendRouting, RestaurantBackend>();
builder.Services.AddSingleton(sp => new ProcessedOrderLog(Path.Combine(
    builder.Environment.ContentRootPath,
    sp.GetRequiredService<IOptions<SocketServerOptions>>().Value.ProcessedOrderLogPath)));
builder.Services.AddSingleton<TableLockManager>();
builder.Services.AddSingleton<IMenuBackend, MenuBackend>();
builder.Services.AddSingleton<MenuCommandHandler>();
builder.Services.AddSingleton<MessageRouter>();
builder.Services.AddSingleton<TcpSocketServer>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<TcpSocketServer>());
if (!builder.Configuration.GetValue<bool>("SocketServer:LoopbackOnly"))
    builder.Services.AddHostedService<DiscoveryResponder>();

var app = builder.Build();

if (args.Contains("--migrate-only"))
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<RestaurantDbContext>().Database.MigrateAsync();
    return;
}

await DbSeeder.SeedAsync(app.Services);

app.UseMiddleware<ExceptionMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
