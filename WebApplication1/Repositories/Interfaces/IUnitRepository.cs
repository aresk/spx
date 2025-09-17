using SpreeXp.API.Models.Domain;

namespace SpreeXp.API.Repositories.Interfaces
{
    public interface IUnitRepository
    {
        Task<List<Unit>> GetAllAsync();
        Task<Unit> GetByIdAsync(int id);
        Task<Unit> CreateAsync(Unit p);
        Task<Unit?> UpdateAsync(Unit p);
        Task<bool> DeleteAsync(int id);
        Task<bool> DeleteAsync(Unit id);
    }
}
