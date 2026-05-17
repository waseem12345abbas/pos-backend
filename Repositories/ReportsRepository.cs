using Microsoft.EntityFrameworkCore;
using pos_backend.Data;
using pos_backend.DTOs;

namespace pos_backend.Repositories
{
    public class ReportsRepository
    {
        private readonly AppDbContext _context;

        public ReportsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(decimal totalRevenue, int totalOrders, int totalPiecesSold)> GetRevenueSummaryAsync(DateTime from, DateTime to)
        {
            var baseQuery = _context.Orders.AsNoTracking()
                .Where(o => o.Status == "Completed" && o.OrderDate >= from && o.OrderDate <= to);

            var totalRevenue = await baseQuery.SumAsync(o => (decimal?)o.GrandTotal) ?? 0m;
            var totalOrders = await baseQuery.CountAsync();

            var totalPiecesSold = await _context.OrderItems.AsNoTracking()
                .Where(oi => oi.Order.Status == "Completed" && oi.Order.OrderDate >= from && oi.Order.OrderDate <= to)
                .SumAsync(oi => (int?)oi.QuantitySoldInPieces) ?? 0;

            return (totalRevenue, totalOrders, totalPiecesSold);
        }

        public async Task<List<TopMedicineDto>> GetTopMedicinesAsync(DateTime from, DateTime to, int take = 20)
        {
            return await _context.OrderItems.AsNoTracking()
                .Where(oi => oi.Order.Status == "Completed" && oi.Order.OrderDate >= from && oi.Order.OrderDate <= to)
                .GroupBy(oi => new { oi.MedicineId, oi.MedicineName })
                .Select(g => new TopMedicineDto
                {
                    MedicineId = g.Key.MedicineId,
                    MedicineName = g.Key.MedicineName,
                    TotalPiecesSold = g.Sum(x => x.QuantitySoldInPieces),
                    TotalRevenue = g.Sum(x => x.QuantitySoldInPieces * x.UnitPricePerPiece)
                })
                .OrderByDescending(t => t.TotalPiecesSold)
                .Take(take)
                .ToListAsync();
        }

        public async Task<List<OrderResponseDto>> GetOrdersForReportAsync(DateTime from, DateTime to)
        {
            // Keeping existing DTO shape, but we isolate the heavy load here.
            var orders = await _context.Orders
                .AsNoTracking()
                .Where(o => o.Status == "Completed" && o.OrderDate >= from && o.OrderDate <= to)
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return orders.Select(o => new OrderResponseDto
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
            }).ToList();
        }

        public async Task<SalesReportDto> GetSalesReportAsync(DateTime from, DateTime to)
        {
            var summary = await GetRevenueSummaryAsync(from, to);
            var topMedicines = await GetTopMedicinesAsync(from, to);
            var orders = await GetOrdersForReportAsync(from, to);

            return new SalesReportDto
            {
                From = from,
                To = to,
                TotalRevenue = summary.totalRevenue,
                TotalCost = 0,
                TotalProfit = 0,
                TotalOrders = summary.totalOrders,
                TotalPiecesSold = summary.totalPiecesSold,
                Orders = orders,
                TopMedicines = topMedicines
            };
        }
    }
}

