using Microsoft.EntityFrameworkCore;
using pos_backend.Data;
using pos_backend.DTOs;

namespace pos_backend.Repositories
{
    public class InventoryRepository
    {
        private readonly AppDbContext _context;

        public InventoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(int lowStockCount, List<LowStockAlertDto> lowStockAlerts)> GetLowStockAsync(int take = 10)
        {
            var now = DateTime.UtcNow;

            var alerts = await _context.Medicines
                .AsNoTracking()
                .Where(m => m.QuantityInUnits <= m.MinStockLevel)
                .OrderBy(m => m.QuantityInUnits)
                .Take(take)
                .Select(m => new LowStockAlertDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    QuantityInUnits = m.QuantityInUnits,
                    MinStockLevel = m.MinStockLevel,
                    UnitType = m.UnitType.ToString()
                })
                .ToListAsync();

            var count = await _context.Medicines
                .AsNoTracking()
                .CountAsync(m => m.QuantityInUnits <= m.MinStockLevel);

            return (count, alerts);
        }

        public async Task<(int expiredCount, int expiringSoonCount, List<ExpiryAlertDto> alerts)> GetExpiryAlertsAsync(int days = 30, int take = 10)
        {
            var now = DateTime.Now;
            var threshold = now.AddDays(days);

            var countExpired = await _context.Medicines
                .AsNoTracking()
                .CountAsync(m => m.ExpireDate < now);

            var countSoon = await _context.Medicines
                .AsNoTracking()
                .CountAsync(m => m.ExpireDate >= now && m.ExpireDate <= threshold);


            var alerts = await _context.Medicines
                .AsNoTracking()
                .Where(m => m.ExpireDate <= threshold)
                .OrderBy(m => m.ExpireDate)
                .Take(take)
                .Select(m => new ExpiryAlertDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    ExpireDate = m.ExpireDate,
                    IsExpired = m.ExpireDate < now
                })
                .ToListAsync();

            return (countExpired, countSoon, alerts);
        }
    }
}

