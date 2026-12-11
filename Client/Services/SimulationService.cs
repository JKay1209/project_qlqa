using Shared.Constants;
using Shared.DTOs.Simulation;

namespace Client.Services
{
    // Gọi API dữ liệu kỳ gốc cho what-if.
    internal class SimulationService : ApiService
    {
        public Task<SimulationBaselineDto> GetBaselineAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
            => GetAsync<SimulationBaselineDto>(
                $"{ApiRoutes.SimulationBaseline.TrimStart('/')}?from={from:yyyy-MM-dd}&to={to:yyyy-MM-dd}", ct);
    }
}