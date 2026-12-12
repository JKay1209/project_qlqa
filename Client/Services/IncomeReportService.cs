using Shared.Constants;
using Shared.DTOs.IncomeReport;
using Shared.Enums;

namespace Client.Services
{
    internal class ReportService : ApiService
    {
        public Task<RevenueReportDto> GetRevenueAsync(
            DateOnly from, DateOnly to, IncomeReportPeriod groupBy, CancellationToken ct = default)
            => GetAsync<RevenueReportDto>(
                $"{ApiRoutes.ReportRevenue.TrimStart('/')}?from={from:yyyy-MM-dd}&to={to:yyyy-MM-dd}&groupBy={groupBy}", ct);

        public Task<ItemSalesReportDto> GetItemsAsync(
            DateOnly from, DateOnly to, int top, CancellationToken ct = default)
            => GetAsync<ItemSalesReportDto>(
                $"{ApiRoutes.ReportItems.TrimStart('/')}?from={from:yyyy-MM-dd}&to={to:yyyy-MM-dd}&top={top}", ct);
    }
}