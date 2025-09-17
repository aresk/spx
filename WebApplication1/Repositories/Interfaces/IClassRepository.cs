using SpreeXp.API.Models.Domain;

namespace SpreeXp.API.Repositories.Interfaces
{
    public interface IClassRepository
    {
        Task<List<Class>> GetAllAsync();
        Task<Class> GetByIdAsync(int id);
        Task<Class> CreateAsync(Class p);
        Task<Class?> UpdateAsync(Class p);
        Task<bool> DeleteAsync(int id);
        Task<bool> DeleteAsync(Class id);
    }
}
