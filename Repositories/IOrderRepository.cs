using pos_backend.DTOs;
using pos_backend.Models;

namespace pos_backend.Repositories
{
    public interface IOrderRepository
    {
        Task<Order> CreateOrder(Order order);
        Task<Order?> GetById(int id);
        Task<List<Order>> GetAll();
        Task<List<Order>> GetByDateRange(DateTime from, DateTime to);
        Task<DashboardStatsDto> GetDashboardStats();
        Task<SalesReportDto> GetSalesReport(DateTime from, DateTime to);
        Task<string> GenerateInvoiceNumber();
    }
}
