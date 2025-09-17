using SpreeXp.API.Models.DTO;

namespace SpreeXp.API.Business.Interfaces
{
    public interface ISchoolService
    {
        Task<List<SchoolDto>> GetAllAsync();
        Task<SchoolDto> CreateSchool(SchoolDto model);
        Task<SchoolDto> UpdateSchool(SchoolDto model);
        Task<SchoolDto> GetById(int id);
        Task<SchoolDto> GetByName(string name);
        Task<SchoolDto> GetById(string id);
        Task<SchoolDto[]> GetAll();
        Task<bool> DeleteSchool(int id);
    }
}

