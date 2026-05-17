using pos_backend.DTOs;

namespace pos_backend.Services
{
    public interface IOrderService
    {
        Task<OrderResponseDto> CreateOrder(CreateOrderDto dto);
        Task<OrderResponseDto?> GetById(int id);
        Task<List<OrderResponseDto>> GetAll();
        Task<DashboardStatsDto> GetDashboardStats();
        Task<SalesReportDto> GetSalesReport(DateTime from, DateTime to);
    }
}
