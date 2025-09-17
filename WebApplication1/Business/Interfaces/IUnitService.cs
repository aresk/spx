using SpreeXp.API.Models.DTO;

namespace SpreeXp.API.Business.Interfaces
{
    public interface IUnitService
    {
        Task<List<UnitDto>> GetAllAsync();
        Task<UnitDto> CreateUnit(UnitDto model);
        Task<UnitDto> UpdateUnit(UnitDto model);
        Task<UnitDto> GetById(int id);
        Task<UnitDto[]> GetAll();
        Task<bool> DeleteUnit(int id);

    }
}

