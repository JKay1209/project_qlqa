using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.Models.Database;
using Shared.DTOs.Common;
using Shared.DTOs.Payment;

namespace Server.Controllers;

[ApiController, Route("api/loyalty"), Authorize(Roles = "Admin,Manager,Cashier")]
public class LoyaltyController(RestaurantDbContext db) : ControllerBase
{
    private Task<long> Balance(string phone, CancellationToken ct) =>
        db.Database.SqlQuery<long>($"SELECT COALESCE(SUM(Points),0) AS [Value] FROM LoyaltyEntries WHERE Phone={phone}")
            .SingleAsync(ct);

    [HttpPost("balance")]
    public async Task<ActionResult<LoyaltyBalance>> Get([FromBody] string phone, CancellationToken ct)
    {
        if (!Rewards.ValidPhone(phone)) return BadRequest(new ErrorResponse("Số điện thoại không hợp lệ."));
        return new LoyaltyBalance(await Balance(phone, ct));
    }

    [HttpPost("redeem")]
    public async Task<ActionResult<LoyaltyBalance>> Redeem(RewardRequest r, CancellationToken ct)
    {
        if (!Rewards.ValidPhone(r.Phone) || r.RewardId < 0 || r.RewardId >= Rewards.Catalog.Length || r.RequestId == Guid.Empty)
            return BadRequest(new ErrorResponse("Thông tin đổi quà không hợp lệ."));
        long cost = Rewards.Catalog[r.RewardId].Cost;
        using var lease = await RestaurantGate.EnterAsync(ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO LoyaltyEntries (Phone, Points, RewardId, RequestId)
            SELECT {r.Phone}, {-cost}, {r.RewardId}, {r.RequestId}
            WHERE NOT EXISTS (SELECT 1 FROM LoyaltyEntries WITH (UPDLOCK, HOLDLOCK) WHERE RequestId={r.RequestId})
              AND (SELECT SUM(Points) FROM LoyaltyEntries WITH (UPDLOCK, HOLDLOCK) WHERE Phone={r.Phone}) >= {cost}
            """, ct);
        var ok = await db.Database.SqlQuery<int>($"""
            SELECT COUNT(*) AS [Value] FROM LoyaltyEntries
            WHERE RequestId={r.RequestId} AND Phone={r.Phone} AND RewardId={r.RewardId}
            """).SingleAsync(ct);
        if (ok == 0) return Conflict(new ErrorResponse("Điểm không đủ hoặc yêu cầu không hợp lệ."));
        return new LoyaltyBalance(await Balance(r.Phone, ct));
    }
}
