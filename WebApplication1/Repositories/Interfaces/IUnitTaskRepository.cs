using Microsoft.EntityFrameworkCore;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using Task = SpreeXp.API.Models.Domain.Task;

namespace SpreeXp.API.Repositories.Interfaces
{
    public interface IUnitTaskRepository
    {
        Task<UnitTask> CreateAsync(UnitTask p);
        Task<bool> DeleteAsync(UnitTask p);
        Task<bool> RemoveTaskFromUnit(Unit u, Task b);
        Task<UnitTask> SetUnitTask(Unit u, Task b);
        Task<UnitTask> SetUnitTask(int unitId, int taskId);

    }
}
