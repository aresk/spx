using Microsoft.EntityFrameworkCore;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Repositories.Interfaces;

namespace SpreeXp.API.Repositories
{
    public class UnitRepository : IUnitRepository
    {
        private readonly SpreeXpDbContext dbContext;

        public UnitRepository(SpreeXpDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<Unit>> GetAllAsync()
        {
            return await dbContext.Unit.ToListAsync();

        }
        public async Task<Unit> GetByIdAsync(int id)
        {
            return await dbContext.Unit.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Unit> CreateAsync(Unit p)
        {
            await dbContext.Unit.AddAsync(p);
            await dbContext.SaveChangesAsync();
            return p;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await DeleteAsync(await GetByIdAsync(id));
        }

        public async Task<bool> DeleteAsync(Unit p)
        {
            var currentUnit = await dbContext.Unit.FirstOrDefaultAsync(x => x.Id == p.Id);

            if (currentUnit == null)
            {
                return false;
            }
            //currentUnit.isActive = false;
            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<Unit?> UpdateAsync(Unit p)
        {
            try
            {
                //var currentUnit = await dbContext.Unit.FirstOrDefaultAsync(x => x.Id == p.Id);
                var currentUnit = await this.GetByIdAsync(p.Id);

                if (currentUnit == null)
                {
                    return null;
                }
                 dbContext.Entry(currentUnit).CurrentValues.SetValues(p);
                //CopyProperties(p, currentUnit);

                await dbContext.SaveChangesAsync();
                return currentUnit;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
