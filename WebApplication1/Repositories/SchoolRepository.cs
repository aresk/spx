using Microsoft.EntityFrameworkCore;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Repositories.Interfaces;

namespace SpreeXp.API.Repositories
{
    public class SchoolRepository : ISchoolRepository
    {
        private readonly SpreeXpDbContext dbContext;

        public SchoolRepository(SpreeXpDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<School>> GetAllAsync()
        {
            return await dbContext.School.ToListAsync();

        }

        public async Task<School> GetByIdAsync(int id)
        {
            return await dbContext.School.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<School> CreateAsync(School s)
        {
            await dbContext.School.AddAsync(s);
            await dbContext.SaveChangesAsync();
            return s;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await DeleteAsync(await GetByIdAsync(id));
        }

        public async Task<bool> DeleteAsync(School s)
        {
            var currentSchool = await dbContext.School.FirstOrDefaultAsync(x => x.Id == s.Id);

            if (currentSchool == null)
            {
                return false;
            }

            //currentSchool.isActive = false;
            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<School?> UpdateAsync(School s)
        {
            var currentSchool = await dbContext.School.FirstOrDefaultAsync(x => x.Id == s.Id);

            if (currentSchool == null)
            {
                return null;
            }

            dbContext.Entry(currentSchool).CurrentValues.SetValues(s);

            await dbContext.SaveChangesAsync();
            return currentSchool;
        }

        Task<School?> ISchoolRepository.UpdateAsync(int id, School s)
        {
            throw new NotImplementedException();
        }
    }
}
