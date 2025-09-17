using SpreeXp.API.Models.Domain;

namespace SpreeXp.API.Repositories.Interfaces
{
    public interface IPersonUnitRepository
    {
        Task<StudentUnit?> SerPersonUnit(Person p, Unit u);

    }
}
