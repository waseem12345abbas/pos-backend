using pos_backend.Models;

namespace pos_backend.Repositories
{
    public interface IMedicineRepository
    {
        Task<List<Medicine>> GetAll();
        Task<Medicine?> GetById(int id);
        Task<List<Medicine>> Search(string? searchTerm, string? category);
        Task<Medicine> Add(Medicine medicine);
        Task<Medicine?> Update(int id, Medicine medicine);
        Task<bool> Delete(int id);
        Task<List<Medicine>> GetLowStock();
        Task<List<Medicine>> GetExpiringSoon(int days = 30);
        Task<List<string>> GetCategories();
    }
}
