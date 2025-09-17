using AutoMapper;
using SpreeXp.API.Business.Interfaces;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Models.DTO;
using SpreeXp.API.Repositories.Interfaces;
using System.Reflection.Metadata.Ecma335;

namespace SpreeXp.API.Business.Services
{
    internal class PersonSchoolService : IPersonSchoolService
    {
        private readonly SpreeXpDbContext dbContext;
        private readonly IPersonRepository personRepository;
        private readonly ISchoolRepository schoolRepository;
        private readonly IPersonSchoolRepository personSchoolRepository;

        private readonly IMapper mapper;

        public PersonSchoolService(SpreeXpDbContext dbContext,
            IPersonRepository personRepository, ISchoolRepository schoolRepository, IPersonSchoolRepository personSchoolRepository,
            IMapper mapper//,
                          //ILogger<RegionsController> logger

            )
        {
            this.dbContext = dbContext;
            this.personRepository = personRepository;
            this.schoolRepository = schoolRepository;
            this.personSchoolRepository = personSchoolRepository;
            this.mapper = mapper;
            //this.logger = logger;
        }

        public async Task<bool> SetPersonSchool(PersonDto p, SchoolDto s)
        {
            return await SetPersonSchool(p.Id, s.Id);
        }
        public async Task<bool> SetPersonSchool(int personId, int schoolId)
        {
            try
            {
                var person = await personRepository.GetByIdAsync(personId);
                var school = await schoolRepository.GetByIdAsync(schoolId);

                if (person == null || school == null)
                {
                    return false; 
                }

                var ps = await personSchoolRepository.SetPersonSchool(person, school);

                return ps != null; 
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while setting the person's school.", ex);
            }
        }

        public async Task<bool> RemovePersonFromSchool(int personId, int schoolId)
        {
            var p = await personRepository.GetByIdAsync(personId);
            var s = await schoolRepository.GetByIdAsync(schoolId);
            await personSchoolRepository.RemovePersonFromSchool(p, s);

            return true;
        }

        public async Task<bool> RemovePersonFromSchool(PersonDto p, SchoolDto s)
        {
            return await this.RemovePersonFromSchool(p.Id, s.Id);
        }
    }

}
