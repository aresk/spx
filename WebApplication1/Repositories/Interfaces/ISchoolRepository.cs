using SpreeXp.API.Models.Domain;

namespace SpreeXp.API.Repositories.Interfaces
{
    public interface ISchoolRepository
    {
        Task<List<School>> GetAllAsync();
        Task<School> GetByIdAsync(int id);
        Task<School> CreateAsync(School s);
        Task<School?> UpdateAsync(int id, School s);
        Task<School?> UpdateAsync(School s);
        Task<bool> DeleteAsync(int id);
        Task<bool> DeleteAsync(School s);
    }
}
