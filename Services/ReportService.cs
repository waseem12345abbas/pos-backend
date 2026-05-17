using pos_backend.DTOs;
using pos_backend.Repositories;

namespace pos_backend.Services
{
    public class ReportService : IReportService
    {
        private readonly OrderRepository _orderRepo;

        public ReportService(OrderRepository orderRepo)
        {
            _orderRepo = orderRepo;
        }

        public async Task<SalesReportDto> GetSalesReportAsync(DateTime from, DateTime to)
        {
            return await _orderRepo.GetSalesReport(from, to);
        }

        public async Task<SalesReportDto> GetTodayReportAsync()
        {
            // Orders are stored in UTC (OrderDate is DateTime.UtcNow).
            // Use a UTC half-open interval: [start, endExclusive)
            var start = DateTime.UtcNow.Date;
            var endExclusive = start.AddDays(1);

            return await _orderRepo.GetSalesReport(start, endExclusive);
        }

        public async Task<SalesReportDto> GetMonthlyReportAsync(int? year, int? month)
        {
            // UTC half-open interval for reliability across boundaries.
            var now = DateTime.UtcNow;
            var y = year ?? now.Year;
            var m = month ?? now.Month;

            var start = new DateTime(y, m, 1, 0, 0, 0, DateTimeKind.Utc);
            var endExclusive = start.AddMonths(1);

            return await _orderRepo.GetSalesReport(start, endExclusive);
        }
    }
}
