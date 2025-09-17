using SpreeXp.API.Models.DTO;

namespace SpreeXp.API.Business.Interfaces
{
    public interface IPersonUnitService
    {
        Task<bool> SetPersonUnit(PersonDto p, UnitDto u);
        Task<bool> SetPersonUnit(int personId, int unitId);

    }
}

