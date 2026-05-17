using pos_backend.DTOs;

namespace pos_backend.Services
{
    public interface IReportService
    {
        Task<SalesReportDto> GetSalesReportAsync(DateTime from, DateTime to);
        Task<SalesReportDto> GetTodayReportAsync();
        Task<SalesReportDto> GetMonthlyReportAsync(int? year, int? month);
    }
}
