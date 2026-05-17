using pos_backend.DTOs;
using pos_backend.Repositories;

namespace pos_backend.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly DashboardRepository _dashboardRepo;
        private readonly IMedicineRepository _medicineRepo;
        private readonly InventoryRepository _inventoryRepo;

        public DashboardService(
            DashboardRepository dashboardRepo,
            IMedicineRepository medicineRepo,
            InventoryRepository inventoryRepo)
        {
            _dashboardRepo = dashboardRepo;
            _medicineRepo = medicineRepo;
            _inventoryRepo = inventoryRepo;
        }


        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            var (todaySales, todayOrders) = await _dashboardRepo.GetSalesSummaryAsync();
            var (monthlySales, monthlyOrders) = await _dashboardRepo.GetMonthlySalesSummaryAsync();
            var recentSales = await _dashboardRepo.GetRecentSalesAsync();
            var chart = await _dashboardRepo.GetMonthlyChartAsync();

            var lowStock = await GetLowStockAsync();
            var expiry = await GetExpiryAlertsAsync();

            var medicines = await _medicineRepo.GetAll();

            return new DashboardStatsDto
            {
                TotalMedicines = medicines.Count,
                TotalStockUnits = medicines.Sum(m => m.QuantityInUnits),
                TotalStockPieces = medicines.Sum(m => (long)m.QuantityInUnits * m.PiecesPerUnit),

                LowStockCount = lowStock.count,
                LowStockAlerts = lowStock.alerts,

                ExpiredCount = expiry.expiredCount,
                ExpiringSoonCount = expiry.expiringSoonCount,
                ExpiryAlerts = expiry.alerts,

                TodaySales = todaySales,
                TodayOrderCount = todayOrders,
                MonthlySales = monthlySales,
                MonthlyOrderCount = monthlyOrders,

                RecentSales = recentSales,
                MonthlySalesChart = chart
            };
        }

        public async Task<(decimal todaySales, int todayOrders)> GetSalesSummaryAsync()
            => await _dashboardRepo.GetSalesSummaryAsync();

        public async Task<(decimal monthlySales, int monthlyOrders)> GetMonthlySalesSummaryAsync()
            => await _dashboardRepo.GetMonthlySalesSummaryAsync();

        public async Task<List<RecentSaleDto>> GetRecentSalesAsync(int take = 10)
            => await _dashboardRepo.GetRecentSalesAsync(take);

        public async Task<List<MonthlySalesChartDto>> GetMonthlyChartAsync()
            => await _dashboardRepo.GetMonthlyChartAsync();

        public async Task<(int count, List<LowStockAlertDto> alerts)> GetLowStockAsync(int threshold = 10)
            => await _inventoryRepo.GetLowStockAsync(threshold);

        public async Task<(int expiredCount, int expiringSoonCount, List<ExpiryAlertDto> alerts)> GetExpiryAlertsAsync(int days = 30, int take = 10)
            => await _inventoryRepo.GetExpiryAlertsAsync(days, take);
    }
}

