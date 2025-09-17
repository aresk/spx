using SpreeXp.API.Models.Domain;

namespace SpreeXp.API.Repositories.Interfaces
{
    public interface IPersonSchoolRepository
    {
        Task<PersonSchool?> SetPersonSchool(Person p, School s);

        Task<bool> RemovePersonFromSchool(Person p, School s);

    }
}
