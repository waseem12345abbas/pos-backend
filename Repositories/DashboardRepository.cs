using Microsoft.EntityFrameworkCore;
using pos_backend.Data;
using pos_backend.DTOs;

namespace pos_backend.Repositories
{
public class DashboardRepository
    {
        private readonly AppDbContext _context;


        public DashboardRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(decimal todaySales, int todayOrderCount)> GetSalesSummaryAsync()
        {
            var now = DateTime.UtcNow;
            var todayStart = now.Date;
            var todayEnd = todayStart.AddDays(1);

            var todayAgg = await _context.Orders
                .AsNoTracking()
                .Where(o => o.OrderDate >= todayStart && o.OrderDate < todayEnd && o.Status == "Completed")
                .GroupBy(_ => 1)
                .Select(g => new { TotalSales = g.Sum(x => x.GrandTotal), OrderCount = g.Count() })
                .FirstOrDefaultAsync();

            return (
                todayAgg?.TotalSales ?? 0m,
                todayAgg?.OrderCount ?? 0
            );
        }

        public async Task<(decimal monthlySales, int monthlyOrderCount)> GetMonthlySalesSummaryAsync()
        {
            var now = DateTime.UtcNow;
            var monthStart = new DateTime(now.Year, now.Month, 1);
            var monthEnd = monthStart.AddMonths(1);

            var monthAgg = await _context.Orders
                .AsNoTracking()
                .Where(o => o.OrderDate >= monthStart && o.OrderDate < monthEnd && o.Status == "Completed")
                .GroupBy(_ => 1)
                .Select(g => new { TotalSales = g.Sum(x => x.GrandTotal), OrderCount = g.Count() })
                .FirstOrDefaultAsync();

            return (
                monthAgg?.TotalSales ?? 0m,
                monthAgg?.OrderCount ?? 0
            );
        }

        public async Task<List<RecentSaleDto>> GetRecentSalesAsync(int take = 10)
        {
            var recentOrders = await _context.Orders
                .AsNoTracking()
                .Where(o => o.Status == "Completed")
                .OrderByDescending(o => o.OrderDate)
                .Take(take)
                .Select(o => new
                {
                    o.Id,
                    o.InvoiceNumber,
                    o.OrderDate,
                    o.GrandTotal,
                    ItemCount = o.OrderItems.Count
                })
                .ToListAsync();

            return recentOrders.Select(o => new RecentSaleDto
            {
                OrderId = o.Id,
                InvoiceNumber = o.InvoiceNumber,
                OrderDate = o.OrderDate,
                GrandTotal = o.GrandTotal,
                ItemCount = o.ItemCount
            }).ToList();
        }

        // Backward compatible composite method used by /api/dashboard/stats
        public async Task<(decimal todaySales, int todayOrderCount, decimal monthlySales, int monthlyOrderCount, List<RecentSaleDto> recentSales)> GetSalesSummaryAndRecentSalesAsync()
        {
            var today = await GetSalesSummaryAsync();
            var monthly = await GetMonthlySalesSummaryAsync();
            var recent = await GetRecentSalesAsync();

            return (
                today.todaySales,
                today.todayOrderCount,
                monthly.monthlySales,
                monthly.monthlyOrderCount,
                recent
            );
        }


        public async Task<List<MonthlySalesChartDto>> GetMonthlyChartAsync()
        {
            var now = DateTime.UtcNow;
            var monthStart = new DateTime(now.Year, now.Month, 1);
            var sixMonthsAgo = monthStart.AddMonths(-5);

            var chartRows = await _context.Orders
                .AsNoTracking()
                .Where(o => o.OrderDate >= sixMonthsAgo && o.Status == "Completed")
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    TotalSales = g.Sum(x => x.GrandTotal),
                    OrderCount = g.Count()
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToListAsync();

            return chartRows.Select(r => new MonthlySalesChartDto
            {
                Year = r.Year,
                Month = r.Month,
                MonthName = new DateTime(r.Year, r.Month, 1).ToString("MMM yyyy"),
                TotalSales = r.TotalSales,
                OrderCount = r.OrderCount
            }).ToList();
        }
    }
}


