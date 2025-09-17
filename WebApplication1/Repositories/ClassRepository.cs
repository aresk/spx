using Microsoft.EntityFrameworkCore;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Repositories.Interfaces;

namespace SpreeXp.API.Repositories
{
    public class ClassRepository : IClassRepository
    {
        private readonly SpreeXpDbContext dbContext;

        public ClassRepository(SpreeXpDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<Class>> GetAllAsync()
        {
            return await dbContext.Class.ToListAsync();

        }
        public async Task<Class> GetByIdAsync(int id)
        {
            return await dbContext.Class.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Class> CreateAsync(Class c)
        {
            await dbContext.Class.AddAsync(c);
            await dbContext.SaveChangesAsync();
            return c;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await DeleteAsync(await GetByIdAsync(id));
        }

        public async Task<bool> DeleteAsync(Class c)
        {
            var currentClass = await dbContext.Class.FirstOrDefaultAsync(x => x.Id == c.Id);

            if (currentClass == null)
            {
                return false;
            }
            currentClass.Status = 1;

            //currentClass.isActive = false;
            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<Class?> UpdateAsync(Class c)
        {
            var currentClass = await dbContext.Class.FirstOrDefaultAsync(x => x.Id == c.Id);

            if (currentClass == null)
            {
                return null;
            }

            dbContext.Entry(currentClass).CurrentValues.SetValues(c);

            await dbContext.SaveChangesAsync();
            return currentClass;
        }


        private void CopyProperties<T>(T source, T destination)
        {
            var properties = typeof(T).GetProperties()
                .Where(p => p.CanRead && p.CanWrite);

            foreach (var property in properties)
            {
                var value = property.GetValue(source);
                property.SetValue(destination, value);
            }
        }


    }
}
