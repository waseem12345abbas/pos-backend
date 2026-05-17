using pos_backend.DTOs;
using pos_backend.Models;
using pos_backend.Repositories;

namespace pos_backend.Services
{
    public class MedicineService : IMedicineService
    {
        private readonly IMedicineRepository _repo;

        public MedicineService(IMedicineRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<MedicineResponseDto>> GetAll()
        {
            var list = await _repo.GetAll();
            return list.Select(MedicineResponseDto.FromMedicine).ToList();
        }

        public async Task<MedicineResponseDto?> GetById(int id)
        {
            var m = await _repo.GetById(id);
            return m == null ? null : MedicineResponseDto.FromMedicine(m);
        }

        public async Task<List<MedicineResponseDto>> Search(string? searchTerm, string? category)
        {
            var list = await _repo.Search(searchTerm, category);
            return list.Select(MedicineResponseDto.FromMedicine).ToList();
        }

        public async Task<MedicineResponseDto> Add(MedicineDto dto)
        {
            var medicine = MapDtoToMedicine(dto);
            var added = await _repo.Add(medicine);
            return MedicineResponseDto.FromMedicine(added);
        }

        public async Task<MedicineResponseDto?> Update(int id, MedicineDto dto)
        {
            var medicine = MapDtoToMedicine(dto);
            var updated = await _repo.Update(id, medicine);
            return updated == null ? null : MedicineResponseDto.FromMedicine(updated);
        }

        public async Task<bool> Delete(int id) => await _repo.Delete(id);

        public async Task<List<MedicineResponseDto>> GetLowStock()
        {
            var list = await _repo.GetLowStock();
            return list.Select(MedicineResponseDto.FromMedicine).ToList();
        }

        public async Task<List<MedicineResponseDto>> GetExpiringSoon(int days = 30)
        {
            var list = await _repo.GetExpiringSoon(days);
            return list.Select(MedicineResponseDto.FromMedicine).ToList();
        }

        public async Task<List<string>> GetCategories() => await _repo.GetCategories();

        // ── Private helpers ──────────────────────────────────────────────────

        private static Medicine MapDtoToMedicine(MedicineDto dto) => new()
        {
            Name = dto.Name.Trim(),
            GenericName = dto.GenericName?.Trim(),
            Category = dto.Category?.Trim(),
            Manufacturer = dto.Manufacturer?.Trim(),
            Description = dto.Description?.Trim(),
            Barcode = dto.Barcode?.Trim(),
            PurchasePrice = dto.PurchasePrice,
            SellingPrice = dto.SellingPrice,
            UnitType = dto.UnitType,
            PiecesPerUnit = Math.Max(1, dto.PiecesPerUnit),
            QuantityInUnits = dto.QuantityInUnits,
            MinStockLevel = dto.MinStockLevel,
            ExpireDate = dto.ExpireDate
        };
    }
}
