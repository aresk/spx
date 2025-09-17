using Microsoft.EntityFrameworkCore;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Models.DTO;
using SpreeXp.API.Repositories.Interfaces;

namespace SpreeXp.API.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        private readonly SpreeXpDbContext dbContext;

        public PersonRepository(SpreeXpDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<Person>> GetAllAsync()
        {
            return await dbContext.Person.ToListAsync();

        }
        public async Task<Person> GetByIdAsync(int id)
        {
            return await dbContext.Person.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Person> CreateAsync(Person p)
        {
            await dbContext.Person.AddAsync(p);
            await dbContext.SaveChangesAsync();
            return p;
        }

        public async Task<Person?> GetByEmailAsync(string email)
        {
            return await dbContext.Set<Person>().FirstOrDefaultAsync(p => p.Email == email);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await DeleteAsync(await GetByIdAsync(id));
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

        public async Task<Person?> GetByUsernameAsync(string username)
        {
            return await dbContext.Set<Person>().FirstOrDefaultAsync(p => p.Username == username);
        }

        public async Task<Person?> UpdateAsync(Person p)
        {
            try
            {

                //var currentPerson = await dbContext.Person.FirstOrDefaultAsync(x => x.Id == p.Id);
                var currentPerson = await this.GetByIdAsync(p.Id);

                if (currentPerson == null)
                {
                    return null;
                }

                dbContext.Entry(currentPerson).CurrentValues.SetValues(p);

                await dbContext.SaveChangesAsync();
                return currentPerson;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public async Task<List<Person>> GetByIdsAsync(int[] ids)
        {
            return await dbContext.Person
                                 .Where(person => ids.Contains(person.Id))
                                 .ToListAsync();
        }

        public async Task<List<PersonDto>> GetAllStudents(int schoolId)
        {
            var students = await (from ps in dbContext.PersonSchool
                                  join p in dbContext.Person on ps.Person.Id equals p.Id
                                  where ps.School.Id == schoolId && ps.IsActive
                                  select new PersonDto
                                  {
                                      Id = p.Id,
                                      Firstname = p.Firstname,
                                      Lastname = p.Lastname,
                                      Username = p.Username,
                                      Password = p.Password, // Consider not including passwords in DTOs
                                      Email = p.Email,
                                      PersonTypeId = p.PersonTypeId
                                  }).ToListAsync();

            return students;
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
