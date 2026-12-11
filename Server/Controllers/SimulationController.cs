using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server.Services.IncomeReport;
using Server.Services.Simulation;
using Shared.DTOs.Common;
using Shared.DTOs.Simulation;

namespace Server.Controllers;

// GET /api/simulation/baseline                           
// GET /api/simulation/baseline?from=2026-11-01&to=2026-11-30   khoảng ngày tùy chọn
[ApiController]
[Route("api/simulation")]
[Authorize(Roles = "Admin,Manager")]
public class SimulationController(SimulationService simulation) : ControllerBase
{
    [HttpGet("baseline")]
    public async Task<ActionResult<SimulationBaselineDto>> GetBaseline(
        [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct = default)
    {
        try { return Ok(await simulation.GetBaselineAsync(from, to, ct)); }
        catch (ReportException ex) { return BadRequest(new ErrorResponse(ex.Message)); }
    }
}