using Microsoft.EntityFrameworkCore;
using pos_backend.Data;
using pos_backend.Models;

namespace pos_backend.Repositories
{
    public class MedicineRepository : IMedicineRepository
    {
        private readonly AppDbContext _context;

        public MedicineRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Medicine>> GetAll()
        {
            return await _context.Medicines
                .OrderBy(m => m.Name)
                .ToListAsync();
        }

        public async Task<Medicine?> GetById(int id)
        {
            return await _context.Medicines.FindAsync(id);
        }

        public async Task<List<Medicine>> Search(string? searchTerm, string? category)
        {
            var query = _context.Medicines.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.ToLower();
                query = query.Where(m =>
                    m.Name.ToLower().Contains(term) ||
                    (m.GenericName != null && m.GenericName.ToLower().Contains(term)) ||
                    (m.Barcode != null && m.Barcode.Contains(searchTerm)) ||
                    (m.Manufacturer != null && m.Manufacturer.ToLower().Contains(term))
                );
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(m => m.Category == category);
            }

            return await query.OrderBy(m => m.Name).ToListAsync();
        }

        public async Task<Medicine> Add(Medicine medicine)
        {
            medicine.CreatedAt = DateTime.UtcNow;
            medicine.UpdatedAt = DateTime.UtcNow;
            _context.Medicines.Add(medicine);
            await _context.SaveChangesAsync();
            return medicine;
        }

        public async Task<Medicine?> Update(int id, Medicine updated)
        {
            var existing = await _context.Medicines.FindAsync(id);
            if (existing == null) return null;

            existing.Name = updated.Name;
            existing.GenericName = updated.GenericName;
            existing.Category = updated.Category;
            existing.Manufacturer = updated.Manufacturer;
            existing.Description = updated.Description;
            existing.Barcode = updated.Barcode;
            existing.PurchasePrice = updated.PurchasePrice;
            existing.SellingPrice = updated.SellingPrice;
            existing.UnitType = updated.UnitType;
            existing.PiecesPerUnit = updated.PiecesPerUnit;
            existing.QuantityInUnits = updated.QuantityInUnits;
            existing.MinStockLevel = updated.MinStockLevel;
            existing.ExpireDate = updated.ExpireDate;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> Delete(int id)
        {
            var medicine = await _context.Medicines.FindAsync(id);
            if (medicine == null) return false;

            _context.Medicines.Remove(medicine);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Medicine>> GetLowStock()
        {
            return await _context.Medicines
                .Where(m => m.QuantityInUnits <= m.MinStockLevel)
                .OrderBy(m => m.QuantityInUnits)
                .ToListAsync();
        }

        public async Task<List<Medicine>> GetExpiringSoon(int days = 30)
        {
            var threshold = DateTime.UtcNow.AddDays(days);
            return await _context.Medicines
                .Where(m => m.ExpireDate <= threshold)
                .OrderBy(m => m.ExpireDate)
                .ToListAsync();
        }

        public async Task<List<string>> GetCategories()
        {
            return await _context.Medicines
                .Where(m => m.Category != null)
                .Select(m => m.Category!)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }
    }
}
