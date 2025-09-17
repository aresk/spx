using SpreeXp.API.Models.DTO;

namespace SpreeXp.API.Business.Interfaces
{
    public interface IPersonService
    {
        Task<List<PersonDto>> GetAllAsync();
        Task<PersonDto> CreatePerson(PersonDto model);
        Task<PersonDto> UpdatePerson(PersonDto model);
        Task<PersonDto> GetById(int id);
        Task<PersonDto> GetByName(string name); 
        Task<PersonDto> GetByEmail(string email);   
        Task<PersonDto> GetByPhone(string phone);
        Task<List<PersonDto>> GetAll();
        Task<bool> DeletePerson(int id);
        Task<bool> SetPersonSchool(int personId, int schoolId);
        Task<List<PersonDto>> GetByIds(int[] ids);
        Task<List<PersonDto>> GetAllStudents(int schoolId);

    }
}

