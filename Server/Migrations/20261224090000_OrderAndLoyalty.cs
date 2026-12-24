using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Server.Models.Database;

namespace Server.Migrations;

[DbContext(typeof(RestaurantDbContext))]
[Migration("20261224090000_OrderAndLoyalty")]
public sealed class OrderAndLoyalty : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        IF EXISTS (SELECT TableId FROM Orders WHERE Status IN (0,1,2) GROUP BY TableId HAVING COUNT(*) > 1)
            THROW 50001, N'Có bàn với nhiều đơn mở. Cần đối soát trước khi nâng cấp.', 1;
        CREATE UNIQUE INDEX UX_Orders_OpenTable ON Orders(TableId) WHERE Status IN (0,1,2);
        CREATE TABLE LoyaltyEntries (
            Id bigint IDENTITY PRIMARY KEY,
            Phone varchar(12) NOT NULL,
            PaymentId int NULL REFERENCES Payments(PaymentId),
            Points bigint NOT NULL,
            RewardId int NULL,
            RequestId uniqueidentifier NULL,
            CreatedAt datetime2 NOT NULL DEFAULT SYSUTCDATETIME()
        );
        CREATE INDEX IX_Loyalty_Phone ON LoyaltyEntries(Phone);
        CREATE UNIQUE INDEX UX_Loyalty_Payment ON LoyaltyEntries(PaymentId) WHERE PaymentId IS NOT NULL;
        CREATE UNIQUE INDEX UX_Loyalty_Request ON LoyaltyEntries(RequestId) WHERE RequestId IS NOT NULL;
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP TABLE LoyaltyEntries;
        DROP INDEX UX_Orders_OpenTable ON Orders;
        """);
}
