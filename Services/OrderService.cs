using pos_backend.DTOs;
using pos_backend.Models;
using pos_backend.Repositories;

namespace pos_backend.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IMedicineRepository _medicineRepo;

        public OrderService(IOrderRepository orderRepo, IMedicineRepository medicineRepo)
        {
            _orderRepo = orderRepo;
            _medicineRepo = medicineRepo;
        }

        public async Task<OrderResponseDto> CreateOrder(CreateOrderDto dto)
        {
            if (dto.Items == null || dto.Items.Count == 0)
                throw new ArgumentException("Order must have at least one item.");

            // Build order items with price snapshots
            var orderItems = new List<OrderItem>();
            decimal subTotal = 0;

            foreach (var itemDto in dto.Items)
            {
                if (itemDto.QuantityInPieces <= 0)
                    throw new ArgumentException($"Quantity must be positive for medicine ID {itemDto.MedicineId}.");

                var medicine = await _medicineRepo.GetById(itemDto.MedicineId)
                    ?? throw new ArgumentException($"Medicine ID {itemDto.MedicineId} does not exist.");

                var lineTotal = itemDto.QuantityInPieces * medicine.SellingPrice;
                subTotal += lineTotal;

                orderItems.Add(new OrderItem
                {
                    MedicineId = itemDto.MedicineId,
                    MedicineName = medicine.Name,
                    QuantitySoldInPieces = itemDto.QuantityInPieces,
                    UnitPricePerPiece = medicine.SellingPrice
                });
            }

            var grandTotal = subTotal - dto.Discount;
            if (grandTotal < 0) grandTotal = 0;

            var order = new Order
            {
                InvoiceNumber = await _orderRepo.GenerateInvoiceNumber(),
                OrderDate = DateTime.UtcNow,
                SubTotal = subTotal,
                Discount = dto.Discount,
                GrandTotal = grandTotal,
                AmountPaid = dto.AmountPaid,
                Notes = dto.Notes,
                Status = "Completed",
                OrderItems = orderItems
            };

            var created = await _orderRepo.CreateOrder(order);
            return MapToDto(created);
        }

        public async Task<OrderResponseDto?> GetById(int id)
        {
            var order = await _orderRepo.GetById(id);
            return order == null ? null : MapToDto(order);
        }

        public async Task<List<OrderResponseDto>> GetAll()
        {
            var orders = await _orderRepo.GetAll();
            return orders.Select(MapToDto).ToList();
        }

        public async Task<DashboardStatsDto> GetDashboardStats()
            => await _orderRepo.GetDashboardStats();

        public async Task<SalesReportDto> GetSalesReport(DateTime from, DateTime to)
            => await _orderRepo.GetSalesReport(from, to);

        // ── Mapper ────────────────────────────────────────────────────────────

        private static OrderResponseDto MapToDto(Order o) => new()
        {
            Id = o.Id,
            InvoiceNumber = o.InvoiceNumber,
            OrderDate = o.OrderDate,
            SubTotal = o.SubTotal,
            Discount = o.Discount,
            GrandTotal = o.GrandTotal,
            AmountPaid = o.AmountPaid,
            Change = o.AmountPaid - o.GrandTotal,
            Status = o.Status,
            Notes = o.Notes,
            Items = o.OrderItems.Select(oi => new OrderItemResponseDto
            {
                Id = oi.Id,
                MedicineId = oi.MedicineId,
                MedicineName = oi.MedicineName,
                QuantitySoldInPieces = oi.QuantitySoldInPieces,
                UnitPricePerPiece = oi.UnitPricePerPiece,
                LineTotal = oi.QuantitySoldInPieces * oi.UnitPricePerPiece
            }).ToList()
        };
    }
}
