using Microsoft.EntityFrameworkCore;
using pos_backend.Data;
using pos_backend.DTOs;
using pos_backend.Models;

namespace pos_backend.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;

        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateInvoiceNumber()
        {
            // Format: INV-YYYYMMDD-XXXX (e.g. INV-20260513-0001)
            var today = DateTime.UtcNow.ToString("yyyyMMdd");
            var todayPrefix = $"INV-{today}-";

            var lastOrder = await _context.Orders
                .Where(o => o.InvoiceNumber.StartsWith(todayPrefix))
                .OrderByDescending(o => o.InvoiceNumber)
                .FirstOrDefaultAsync();

            int nextSeq = 1;
            if (lastOrder != null)
            {
                var parts = lastOrder.InvoiceNumber.Split('-');
                if (parts.Length == 3 && int.TryParse(parts[2], out int seq))
                    nextSeq = seq + 1;
            }

            return $"{todayPrefix}{nextSeq:D4}";
        }

        public async Task<Order> CreateOrder(Order order)
        {
            // Validate stock and deduct — done inside a transaction for safety
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                foreach (var item in order.OrderItems)
                {
                    var medicine = await _context.Medicines.FindAsync(item.MedicineId)
                        ?? throw new InvalidOperationException($"Medicine ID {item.MedicineId} not found.");

                    // Convert pieces sold → units consumed
                    // e.g. sold 5 tablets, PiecesPerUnit=10 → consumed 0.5 units
                    // We work in pieces; stock stored in units, so we must convert
                    int totalPiecesInStock = medicine.QuantityInUnits * medicine.PiecesPerUnit;

                    if (item.QuantitySoldInPieces > totalPiecesInStock)
                        throw new InvalidOperationException(
                            $"Insufficient stock for '{medicine.Name}'. " +
                            $"Available: {totalPiecesInStock} pieces, Requested: {item.QuantitySoldInPieces} pieces.");

                    // Deduct pieces from stock (converting back to units)
                    int remainingPieces = totalPiecesInStock - item.QuantitySoldInPieces;
                    // Round up: even if 0.5 units remain we count 1 unit (partial unit in stock)
                    medicine.QuantityInUnits = (int)Math.Ceiling((double)remainingPieces / medicine.PiecesPerUnit);
                    medicine.UpdatedAt = DateTime.UtcNow;

                    // Snapshot name at time of sale
                    item.MedicineName = medicine.Name;
                    item.UnitPricePerPiece = medicine.SellingPrice;
                }

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return order;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<Order?> GetById(int id)
        {
            // Read-only: avoid EF tracking overhead.
            // Medicine navigation is not required for the current DTO mapping because
            // OrderItem snapshots (MedicineName, UnitPricePerPiece, etc.) are stored on OrderItem.
            return await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<List<Order>> GetAll()
        {
            return await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<List<Order>> GetByDateRange(DateTime from, DateTime to)
        {
            // Lightweight read: no need to load Medicine navigation here.
            // OrderItem snapshot fields (MedicineName, UnitPricePerPiece, etc.) are already stored on OrderItem.
            return await _context.Orders
                .AsNoTracking()
                .Where(o => o.OrderDate >= from && o.OrderDate < to)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<DashboardStatsDto> GetDashboardStats()
        {
            var now = DateTime.UtcNow;
            var todayStart = now.Date;
            var todayEnd = todayStart.AddDays(1);
            var monthStart = new DateTime(now.Year, now.Month, 1);
            var monthEnd = monthStart.AddMonths(1);
            var expirySoon = now.AddDays(30);

            // Medicine stats (keep in-memory but make it no-tracking)
            // This avoids EF tracking overhead; medicines table is typically smaller than orders.
            var medicines = await _context.Medicines
                .AsNoTracking()
                .ToListAsync();

            int totalMedicines = medicines.Count;
            int totalStockUnits = medicines.Sum(m => m.QuantityInUnits);
            long totalStockPieces = medicines.Sum(m => (long)m.QuantityInUnits * m.PiecesPerUnit);
            int lowStockCount = medicines.Count(m => m.QuantityInUnits <= m.MinStockLevel);
            int expiredCount = medicines.Count(m => m.ExpireDate < now);
            int expiringSoonCount = medicines.Count(m => m.ExpireDate >= now && m.ExpireDate <= expirySoon);

            // Sales stats: aggregate in SQL (avoid loading all orders)
            var todayAgg = await _context.Orders
                .AsNoTracking()
                .Where(o => o.OrderDate >= todayStart && o.OrderDate < todayEnd && o.Status == "Completed")
                .GroupBy(_ => 1)
                .Select(g => new { TotalSales = g.Sum(x => x.GrandTotal), OrderCount = g.Count() })
                .FirstOrDefaultAsync();

            var monthAgg = await _context.Orders
                .AsNoTracking()
                .Where(o => o.OrderDate >= monthStart && o.OrderDate < monthEnd && o.Status == "Completed")
                .GroupBy(_ => 1)
                .Select(g => new { TotalSales = g.Sum(x => x.GrandTotal), OrderCount = g.Count() })
                .FirstOrDefaultAsync();

            decimal todaySales = todayAgg?.TotalSales ?? 0m;
            int todayOrderCount = todayAgg?.OrderCount ?? 0;
            decimal monthlySales = monthAgg?.TotalSales ?? 0m;
            int monthlyOrderCount = monthAgg?.OrderCount ?? 0;

            // Recent 10 orders: only load what we need, and no EF tracking.
            // We still need OrderItems.Count => load OrderItems ids (no Medicine include).
            var recentOrders = await _context.Orders
                .AsNoTracking()
                .Where(o => o.Status == "Completed")
                .OrderByDescending(o => o.OrderDate)
                .Take(10)
                .Select(o => new
                {
                    o.Id,
                    o.InvoiceNumber,
                    o.OrderDate,
                    o.GrandTotal,
                    ItemCount = o.OrderItems.Count
                })
                .ToListAsync();

            // Monthly chart — last 6 months: aggregate in SQL and project directly.
            // Note: SQL translation for DateTime formatting can be provider-specific,
            // so we only compute Year/Month in SQL and compute MonthName in memory.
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

            var chartData = chartRows
                .Select(r => new MonthlySalesChartDto
                {
                    Year = r.Year,
                    Month = r.Month,
                    MonthName = new DateTime(r.Year, r.Month, 1).ToString("MMM yyyy"),
                    TotalSales = r.TotalSales,
                    OrderCount = r.OrderCount
                })
                .ToList();

            // Low stock alerts
            var lowStockAlerts = await _context.Medicines
                .AsNoTracking()
                .Where(m => m.QuantityInUnits <= m.MinStockLevel)
                .OrderBy(m => m.QuantityInUnits)
                .Take(10)
                .Select(m => new LowStockAlertDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    QuantityInUnits = m.QuantityInUnits,
                    MinStockLevel = m.MinStockLevel,
                    UnitType = m.UnitType.ToString()
                })
                .ToListAsync();

            // Expiry alerts
            var expiryAlerts = await _context.Medicines
                .AsNoTracking()
                .Where(m => m.ExpireDate <= expirySoon)
                .OrderBy(m => m.ExpireDate)
                .Take(10)
                .Select(m => new ExpiryAlertDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    ExpireDate = m.ExpireDate,
                    IsExpired = m.ExpireDate < now
                })
                .ToListAsync();

            return new DashboardStatsDto
            {
                TotalMedicines = totalMedicines,
                TotalStockUnits = totalStockUnits,
                TotalStockPieces = totalStockPieces,
                LowStockCount = lowStockCount,
                ExpiredCount = expiredCount,
                ExpiringSoonCount = expiringSoonCount,
                TodaySales = todaySales,
                TodayOrderCount = todayOrderCount,
                MonthlySales = monthlySales,
                MonthlyOrderCount = monthlyOrderCount,
                RecentSales = recentOrders.Select(o => new RecentSaleDto
                {
                    OrderId = o.Id,
                    InvoiceNumber = o.InvoiceNumber,
                    OrderDate = o.OrderDate,
                    GrandTotal = o.GrandTotal,
                    ItemCount = o.ItemCount
                }).ToList(),
                LowStockAlerts = lowStockAlerts,
                ExpiryAlerts = expiryAlerts,
                MonthlySalesChart = chartData
            };
        }

        public async Task<SalesReportDto> GetSalesReport(DateTime from, DateTime to)
        {
            // Optimized report generation:
            // - Avoid Include(OrderItems).ToListAsync() (big graphs cause slowdowns).
            // - Use SQL aggregates for totals & top medicines.
            // - Fetch orders (light projection) first, then fetch only OrderItems for those order IDs.

            // 1) Lightweight order list (no OrderItems loaded yet)
            // NOTE: `to` is treated as an exclusive upper bound: [from, to)
            var completedOrders = await _context.Orders
                .AsNoTracking()
                .Where(o => o.Status == "Completed" && o.OrderDate >= from && o.OrderDate < to)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.Id,
                    o.InvoiceNumber,
                    o.OrderDate,
                    o.SubTotal,
                    o.Discount,
                    o.GrandTotal,
                    o.AmountPaid,
                    o.Notes,
                    o.Status
                })
                .ToListAsync();

            var orderIds = completedOrders.Select(o => o.Id).ToList();

            // 2) Aggregates (done fully in SQL)
            var totalRevenue = await _context.Orders
                .AsNoTracking()
                .Where(o => o.Status == "Completed" && o.OrderDate >= from && o.OrderDate < to)
                .SumAsync(o => (decimal?)o.GrandTotal) ?? 0m;

            var totalOrders = completedOrders.Count;

            var totalPiecesSold = await _context.OrderItems
                .AsNoTracking()
                .Where(oi => oi.Order.Status == "Completed" &&
                             oi.Order.OrderDate >= from &&
                             oi.Order.OrderDate < to)
                .SumAsync(oi => (int?)oi.QuantitySoldInPieces) ?? 0;

            // 3) Top medicines (SQL aggregation)
            var topMedicines = await _context.OrderItems
                .AsNoTracking()
                .Where(oi => oi.Order.Status == "Completed" && oi.Order.OrderDate >= from && oi.Order.OrderDate < to)
                .GroupBy(oi => new { oi.MedicineId, oi.MedicineName })
                .Select(g => new TopMedicineDto
                {
                    MedicineId = g.Key.MedicineId,
                    MedicineName = g.Key.MedicineName,
                    TotalPiecesSold = g.Sum(x => x.QuantitySoldInPieces),
                    TotalRevenue = g.Sum(x => x.QuantitySoldInPieces * x.UnitPricePerPiece)
                })
                .OrderByDescending(t => t.TotalPiecesSold)
                .Take(20)
                .ToListAsync();

            // 4) Load only order items for the selected orders (second query)
            // Avoids returning the full Orders×Items graph in one request.
            var itemsByOrderId = await _context.OrderItems
                .AsNoTracking()
                .Where(oi => orderIds.Contains(oi.OrderId))
                .Select(oi => new
                {
                    oi.OrderId,
                    oi.Id,
                    oi.MedicineId,
                    oi.MedicineName,
                    oi.QuantitySoldInPieces,
                    oi.UnitPricePerPiece,
                    LineTotal = oi.QuantitySoldInPieces * oi.UnitPricePerPiece
                })
                .ToListAsync();

            var groupedItems = itemsByOrderId
                .GroupBy(i => i.OrderId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => new OrderItemResponseDto
                    {
                        Id = x.Id,
                        MedicineId = x.MedicineId,
                        MedicineName = x.MedicineName,
                        QuantitySoldInPieces = x.QuantitySoldInPieces,
                        UnitPricePerPiece = x.UnitPricePerPiece,
                        LineTotal = x.LineTotal
                    }).ToList()
                );

            // 5) Build DTOs in memory (response shape preserved)
            var orderDtos = completedOrders.Select(o => new OrderResponseDto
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
                Items = groupedItems.TryGetValue(o.Id, out var items)
                    ? items
                    : new List<OrderItemResponseDto>()
            }).ToList();

            return new SalesReportDto
            {
                From = from,
                To = to,
                TotalRevenue = totalRevenue,
                TotalCost = 0,
                TotalProfit = 0,
                TotalOrders = totalOrders,
                TotalPiecesSold = totalPiecesSold,
                Orders = orderDtos,
                TopMedicines = topMedicines
            };
        }
    }
}
