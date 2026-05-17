using pos_backend.DTOs;
using pos_backend.Models;

namespace pos_backend.Services
{
    public interface IMedicineService
    {
        Task<List<MedicineResponseDto>> GetAll();
        Task<MedicineResponseDto?> GetById(int id);
        Task<List<MedicineResponseDto>> Search(string? searchTerm, string? category);
        Task<MedicineResponseDto> Add(MedicineDto dto);
        Task<MedicineResponseDto?> Update(int id, MedicineDto dto);
        Task<bool> Delete(int id);
        Task<List<MedicineResponseDto>> GetLowStock();
        Task<List<MedicineResponseDto>> GetExpiringSoon(int days = 30);
        Task<List<string>> GetCategories();
    }
}
