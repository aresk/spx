using SpreeXp.API.Models.DTO;

namespace SpreeXp.API.Business.Interfaces
{
    public interface IClassService
    {
        Task<List<ClassDto>> GetAllAsync();
        Task<ClassDto> CreateClass(ClassDto model);
        Task<ClassDto> UpdateClass(ClassDto model);
        Task<ClassDto> GetById(int id);
        Task<List<ClassDto>> GetAll();
        Task<bool> DeleteClass(int id);
        Task AddPeopleToClassroom(AddPersonListToClassDto dto);

    }
}

