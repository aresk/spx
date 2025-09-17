using Microsoft.EntityFrameworkCore;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Repositories.Interfaces;

namespace SpreeXp.API.Repositories
{
    public class ClassPersonRepository : IClassPersonRepository
    {
        private readonly SpreeXpDbContext dbContext;

        public ClassPersonRepository(SpreeXpDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<ClassPerson>> GetAllAsync()
        {
            return await dbContext.ClassPerson.ToListAsync();
        }

        public async Task<ClassPerson> GetByIdAsync(int id)
        {
            return await dbContext.ClassPerson.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<ClassPerson> CreateAsync(ClassPerson c)
        {
            await dbContext.ClassPerson.AddAsync(c);
            await dbContext.SaveChangesAsync();
            return c;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await DeleteAsync(await GetByIdAsync(id));
        }

        public async Task<bool> DeleteAsync(ClassPerson c)
        {
            var currentClass = await dbContext.Class.FirstOrDefaultAsync(x => x.Id == c.Id);

            if (currentClass == null)
            {
                return false;
            }

            //currentClass.isActive = false;
            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<ClassPerson?> UpdateAsync(ClassPerson c)
        {
            var currentClass = await dbContext.ClassPerson.FirstOrDefaultAsync(x => x.Id == c.Id);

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
