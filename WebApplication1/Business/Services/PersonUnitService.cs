using AutoMapper;
using SpreeXp.API.Business.Interfaces;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Models.DTO;
using SpreeXp.API.Repositories.Interfaces;

namespace SpreeXp.API.Business.Services
{
    internal class PersonUnitService : IPersonUnitService
    {
        private readonly SpreeXpDbContext dbContext;
        private readonly IPersonRepository personRepository;
        private readonly IUnitRepository schoolRepository;
        private readonly IPersonUnitRepository personUnitRepository;

        private readonly IMapper mapper;

        public PersonUnitService(SpreeXpDbContext dbContext,
            IPersonRepository personRepository, IUnitRepository schoolRepository, IPersonUnitRepository personUnitRepository,
            IMapper mapper//,
                          //ILogger<RegionsController> logger

            )
        {
            this.dbContext = dbContext;
            this.personRepository = personRepository;
            this.schoolRepository = schoolRepository;
            this.personUnitRepository = personUnitRepository;
            this.mapper = mapper;
            //this.logger = logger;
        }

        public async Task<bool> SetPersonUnit(PersonDto p, UnitDto s)
        {
            return await SetPersonUnit(p.Id, s.Id);
        }

        public async Task<bool> SetPersonUnit(int personId, int schoolId)
        {
            var p = await personRepository.GetByIdAsync(personId);
            var s = await schoolRepository.GetByIdAsync(schoolId);

            var ps = await personUnitRepository.SerPersonUnit(p, s);

            if (ps != null)
            {
                return true;
            }
            return false;
        }
    }

}
