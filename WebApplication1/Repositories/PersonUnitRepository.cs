using Microsoft.EntityFrameworkCore;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Repositories.Interfaces;

namespace SpreeXp.API.Repositories
{
    public class PersonUnitRepository : IPersonUnitRepository
    {
        private readonly SpreeXpDbContext dbContext;

        public PersonUnitRepository(SpreeXpDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Person> CreateAsync(Person p)
        {
            await dbContext.Person.AddAsync(p);
            await dbContext.SaveChangesAsync();
            return p;
        }

        public async Task<bool> DeleteAsync(Person p)
        {
            var currentPerson = await dbContext.Person.FirstOrDefaultAsync(x => x.Id == p.Id);

            if (currentPerson == null)
            {
                return false;
            }
            currentPerson.IsActive = false;
            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<StudentUnit> SerPersonUnit(Person p, Unit u)
        {
            StudentUnit ps = new StudentUnit();
            ps.Person = p;
            ps.Unit = u;

            await dbContext.StudentUnit.AddAsync(ps);
            await dbContext.SaveChangesAsync();
            return ps;
        }
    }
}
