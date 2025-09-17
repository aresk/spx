using Microsoft.EntityFrameworkCore;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Repositories.Interfaces;
using Task = SpreeXp.API.Models.Domain.Task;

namespace SpreeXp.API.Repositories
{
    public class UnitTaskRepository : IUnitTaskRepository
    {
        private readonly SpreeXpDbContext dbContext;
        private readonly IUnitRepository unitRepository;
        private readonly ITaskRepository taskRepository;

        public UnitTaskRepository(SpreeXpDbContext dbContext)
        {
            this.dbContext = dbContext;
        }


        public async Task<UnitTask> CreateAsync(UnitTask p)
        {
            await dbContext.UnitTask.AddAsync(p);
            await dbContext.SaveChangesAsync();
            return p;
        }

        public async Task<bool> DeleteAsync(UnitTask p)
        {
            var curr = await dbContext.UnitTask.FirstOrDefaultAsync(x => x.Id == p.Id);

            if (curr == null)
            {
                return false;
            }
            //curr.isActive = false;
            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<UnitTask> SetUnitTask(Unit u, Task b)
        {
            UnitTask bp = new UnitTask();
            bp.Unit = u;
            bp.Task = b;
            //bp.IsActive = true;

            await dbContext.UnitTask.AddAsync(bp);
            await dbContext.SaveChangesAsync();
            return bp;
        }

        public async Task<UnitTask> SetUnitTask(int unitId, int taskId)
        {
            // Create a new UnitTask instance with the foreign keys
            var unitTask = new UnitTask
            {
                UnitId = unitId,
                TaskId = taskId
            };

            // Add the UnitTask instance to the context
            await dbContext.UnitTask.AddAsync(unitTask);

            // Save changes to the database
            await dbContext.SaveChangesAsync();

            // Access related entities, which will be loaded lazily if not already loaded
            var unit = unitTask.Unit; // This triggers lazy loading if needed
            var task = unitTask.Task; 

            return unitTask;
        }

        public async Task<bool> RemoveTaskFromUnit(Unit u, Task b)
        {
            // Find the record to delete
            var UnitTask = await dbContext.UnitTask
                .Where(bp => bp.Unit.Id == u.Id && bp.Task.Id == b.Id)
                .FirstOrDefaultAsync();

            if (UnitTask == null)
            {
                // Record not found
                return false;
            }

            // Remove the record
            dbContext.UnitTask.Remove(UnitTask);

            await dbContext.SaveChangesAsync();

            return true;
        }
    }
}
