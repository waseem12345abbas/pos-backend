using pos_backend.DTOs;

namespace pos_backend.Services
{
    public interface IDashboardService
    {
        Task<DashboardStatsDto> GetDashboardStatsAsync();
        Task<(decimal todaySales, int todayOrders)> GetSalesSummaryAsync();
        Task<(decimal monthlySales, int monthlyOrders)> GetMonthlySalesSummaryAsync();
        Task<List<RecentSaleDto>> GetRecentSalesAsync(int take = 10);
        Task<List<MonthlySalesChartDto>> GetMonthlyChartAsync();
        Task<(int count, List<LowStockAlertDto> alerts)> GetLowStockAsync(int threshold = 10);
        Task<(int expiredCount, int expiringSoonCount, List<ExpiryAlertDto> alerts)> GetExpiryAlertsAsync(int days = 30, int take = 10);
    }
}
