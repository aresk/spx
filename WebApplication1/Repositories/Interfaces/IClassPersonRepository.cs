using SpreeXp.API.Models.Domain;

namespace SpreeXp.API.Repositories.Interfaces
{
    public interface IClassPersonRepository
    {
        Task<List<ClassPerson>> GetAllAsync();
        Task<ClassPerson> GetByIdAsync(int id);
        Task<ClassPerson> CreateAsync(ClassPerson classPerson);
        Task<ClassPerson?> UpdateAsync(ClassPerson classPerson);
        Task<bool> DeleteAsync(int id);
        Task<bool> DeleteAsync(ClassPerson id);
    }
}
