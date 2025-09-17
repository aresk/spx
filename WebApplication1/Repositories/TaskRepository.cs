using Microsoft.EntityFrameworkCore;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Repositories.Interfaces;
using DomainTask = SpreeXp.API.Models.Domain.Task;

namespace SpreeXp.API.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly SpreeXpDbContext dbContext;

        public TaskRepository(SpreeXpDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<DomainTask>> GetAllAsync()
        {
            return await dbContext.Task.ToListAsync();
        }

        public async Task<DomainTask> GetByIdAsync(int id)
        {
            return await dbContext.Task.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<DomainTask> CreateAsync(DomainTask p)
        {
            await dbContext.Task.AddAsync(p);
            await dbContext.SaveChangesAsync();
            return p;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await DeleteAsync(await GetByIdAsync(id));
        }

        public async Task<bool> DeleteAsync(DomainTask p)
        {
            var currentTask = await dbContext.Task.FirstOrDefaultAsync(x => x.Id == p.Id);

            if (currentTask == null)
            {
                return false;
            }
            //currentTask.isActive = false;
            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<DomainTask?> UpdateAsync(DomainTask p)
        {
            try
            {

                //var currentTask = await dbContext.Task.FirstOrDefaultAsync(x => x.Id == p.Id);
                var currentTask = await this.GetByIdAsync(p.Id);

                if (currentTask == null)
                {
                    return null;
                }
                dbContext.Entry(currentTask).CurrentValues.SetValues(p);
                //CopyProperties(p, currentTask);

                await dbContext.SaveChangesAsync();
                return currentTask;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
