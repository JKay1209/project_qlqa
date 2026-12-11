using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server.Services.IncomeReport;
using Shared.DTOs.Common;
using Shared.DTOs.IncomeReport;
using Shared.Enums;

namespace Server.Controllers;

// GET /api/reports/revenue?from=2026-12-01&to=2026-12-31&groupBy=Day|Month
// GET /api/reports/items?from=...&to=...&top=5
[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Admin,Manager")]
public class ReportController(ReportService reports) : ControllerBase
{
    [HttpGet("revenue")]
    public Task<ActionResult<RevenueReportDto>> GetRevenue(
        [FromQuery] DateOnly from, [FromQuery] DateOnly to,
        [FromQuery] IncomeReportPeriod groupBy = IncomeReportPeriod.Day, CancellationToken ct = default)
        => Run(() => reports.GetRevenueAsync(from, to, groupBy, ct));

    [HttpGet("items")]
    public Task<ActionResult<ItemSalesReportDto>> GetItems(
        [FromQuery] DateOnly from, [FromQuery] DateOnly to,
        [FromQuery] int top = 5, CancellationToken ct = default)
        => Run(() => reports.GetItemSalesAsync(from, to, top, ct));

    private async Task<ActionResult<T>> Run<T>(Func<Task<T>> action)
    {
        try { return Ok(await action()); }
        catch (ReportException ex)
        {
            return ex.Code == ErrorCode.NotFound
                ? NotFound(new ErrorResponse(ex.Message))
                : BadRequest(new ErrorResponse(ex.Message));
        }
    }
}