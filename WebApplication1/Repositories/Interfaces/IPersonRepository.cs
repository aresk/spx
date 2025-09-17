using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Models.DTO;

namespace SpreeXp.API.Repositories.Interfaces
{
    public interface IPersonRepository
    {
        Task<List<Person>> GetAllAsync();
        Task<Person> GetByIdAsync(int id);
        Task<Person> CreateAsync(Person p);
        Task<Person?> GetByEmailAsync(string email);
        Task<Person?> UpdateAsync(Person p);
        Task<bool> DeleteAsync(int id);
        Task<bool> DeleteAsync(Person id);
        Task<List<Person>> GetByIdsAsync(int[] ids);
        Task<List<PersonDto>> GetAllStudents(int schoolId);
        Task<Person?> GetByUsernameAsync(string username);
    }
}
