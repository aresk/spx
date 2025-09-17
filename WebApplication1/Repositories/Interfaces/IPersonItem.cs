using SpreeXp.API.Models.Domain;

namespace SpreeXp.API.Repositories.Interfaces
{
    public interface IPersonItemRepository
    {
        Task<List<PersonItem>> GetAllAsync();
        Task<PersonItem> GetByIdAsync(int id);
        Task<PersonItem> CreateAsync(PersonItem h);
        Task<PersonItem?> UpdateAsync(PersonItem h);
        Task<bool> DeleteAsync(int id);
        Task<bool> DeleteAsync(PersonItem id);
    }
}
