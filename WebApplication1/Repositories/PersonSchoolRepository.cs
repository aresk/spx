using Microsoft.EntityFrameworkCore;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Repositories.Interfaces;

namespace SpreeXp.API.Repositories
{
    public class PersonSchoolRepository : IPersonSchoolRepository
    {
        private readonly SpreeXpDbContext dbContext;

        public PersonSchoolRepository(SpreeXpDbContext dbContext)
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
        public async Task<PersonSchool> SetPersonSchool(Person p, School s)
        {
            try
            {
                var ps = new PersonSchool
                {
                    Person = p,
                    School = s,
                    IsActive = true
                };

                await dbContext.PersonSchool.AddAsync(ps);
                await dbContext.SaveChangesAsync();
                return ps;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while setting the person-school relationship.", ex);
            }
        }

        public async Task<bool> RemovePersonFromSchool(Person p, School s)
        {
            // Find the record to delete
            var personSchool = await dbContext.PersonSchool
                .Where(ps => ps.Person.Id == p.Id && ps.School.Id == s.Id)
                .FirstOrDefaultAsync();

            if (personSchool == null)
            {
                // Record not found
                return false;
            }

            // Remove the record
            dbContext.PersonSchool.Remove(personSchool);

            // Save changes to the database
            await dbContext.SaveChangesAsync();

            return true;
        }
    }
}
