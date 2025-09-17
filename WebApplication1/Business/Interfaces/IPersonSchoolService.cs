using SpreeXp.API.Models.DTO;

namespace SpreeXp.API.Business.Interfaces
{
    public interface IPersonSchoolService
    {
        Task<bool> SetPersonSchool(PersonDto p, SchoolDto s);
        Task<bool> SetPersonSchool(int personId, int schoolId);
        Task<bool> RemovePersonFromSchool(int personId, int schoolId);
        Task<bool> RemovePersonFromSchool(PersonDto p, SchoolDto s);
    }
}

