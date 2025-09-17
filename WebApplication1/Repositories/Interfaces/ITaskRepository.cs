using SpreeXp.API.Models.Domain;

namespace SpreeXp.API.Repositories.Interfaces
{
    public interface ITaskRepository
    {
        Task<List<Models.Domain.Task>> GetAllAsync();
        Task<Models.Domain.Task> GetByIdAsync(int id);
        Task<Models.Domain.Task> CreateAsync(Models.Domain.Task p);
        Task<Models.Domain.Task?> UpdateAsync(Models.Domain.Task p);
        Task<bool> DeleteAsync(int id);
        Task<bool> DeleteAsync(Models.Domain.Task id);
    }
}
