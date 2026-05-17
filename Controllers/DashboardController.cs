using Microsoft.AspNetCore.Mvc;
using pos_backend.DTOs;
using pos_backend.Services;


namespace pos_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _service;

        public DashboardController(IDashboardService service)
        {
            _service = service;
        }


        // 1) Sales summary (today + month totals)
        [HttpGet("sales-summary")]
        public async Task<IActionResult> GetSalesSummary()
        {
            var (todaySales, todayOrderCount) = await _service.GetSalesSummaryAsync();
            var (monthlySales, monthlyOrderCount) = await _service.GetMonthlySalesSummaryAsync();

            return Ok(new
            {
                TodaySales = todaySales,
                TodayOrderCount = todayOrderCount,
                MonthlySales = monthlySales,
                MonthlyOrderCount = monthlyOrderCount
            });
        }

        // 2) Recent sales
        [HttpGet("recent-sales")]
        public async Task<IActionResult> GetRecentSales()
        {
            var recentSales = await _service.GetRecentSalesAsync();
            return Ok(recentSales);
        }

        // 3) Low stock
        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStock()
        {
            var (count, alerts) = await _service.GetLowStockAsync(10);
            return Ok(new
            {
                LowStockCount = count,
                LowStockAlerts = alerts
            });
        }

        // 4) Expiry alerts
        [HttpGet("expiry-alerts")]
        public async Task<IActionResult> GetExpiryAlerts([FromQuery] int days = 30)
        {
            var (expiredCount, expiringSoonCount, alerts) = await _service.GetExpiryAlertsAsync(days, 10);
            return Ok(new
            {
                ExpiredCount = expiredCount,
                ExpiringSoonCount = expiringSoonCount,
                ExpiryAlerts = alerts
            });
        }

        // 5) Monthly chart
        [HttpGet("monthly-chart")]
        public async Task<IActionResult> GetMonthlyChart()
        {
            var chart = await _service.GetMonthlyChartAsync();
            return Ok(chart);
        }

        // Backward compatible endpoint: returns the full DTO by assembling from smaller methods.
        // For now we keep behavior close to the original DashboardStatsDto.

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var stats = await _service.GetDashboardStatsAsync();
            return Ok(stats);
        }


    }
}

