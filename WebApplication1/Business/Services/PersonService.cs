using AutoMapper;
using SpreeXp.API.Business.Interfaces;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Models.DTO;
using SpreeXp.API.Repositories.Interfaces;

using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Newtonsoft.Json;
using System.Xml;

namespace SpreeXp.API.Business.Services
{
    internal class PersonService : IPersonService
    {
        private readonly SpreeXpDbContext dbContext;
        private readonly IPersonRepository personRepository;
        private readonly IMapper mapper;
        private readonly IPersonSchoolService personSchoolService;
        private readonly IDistributedCache _cache;

        public PersonService(SpreeXpDbContext dbContext,
            IPersonRepository personRepository,
                        IPersonSchoolService personSchoolService, IDistributedCache _cache,

            IMapper mapper//,
            //ILogger<RegionsController> logger

            )
        {
            this.dbContext = dbContext;
            this.personRepository = personRepository;
            this.personSchoolService = personSchoolService;
            this.mapper = mapper;
            this._cache = _cache;
            //this.logger = logger;
        }

        //Cache test
        public async Task<List<PersonDto>> GetAllAsync()
        {
            //Cache test
            /*    string cacheKey = $"Entity:Person.GetAll";
                var cachedEntity = await _cache.GetStringAsync(cacheKey);

                if (!string.IsNullOrEmpty(cachedEntity))
                {
                    return JsonConvert.DeserializeObject<List<PersonDto>>(cachedEntity);
                }

                var pList = await personRepository.GetAllAsync();


                if (pList != null)
                {
                    var serializedEntity = JsonConvert.SerializeObject(pList);
                    await _cache.SetStringAsync(cacheKey, serializedEntity, new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) 
                    });
                }
            */
            var pList = await personRepository.GetAllAsync();

            return mapper.Map<List<PersonDto>>(pList);
        }

        public async Task<PersonDto> CreatePerson(PersonDto personModel)
        {
            return mapper.Map<PersonDto>(
                  await personRepository.CreateAsync(mapper.Map<Person>(personModel))
              );
        }


        public async Task<bool> DeletePerson(int id)
        {
            var person = await personRepository.GetByIdAsync(id);
            if (person == null) return false;

            person.IsActive = false; 
            return (await personRepository.UpdateAsync(person)) != null;
        }

        public async Task<List<PersonDto>> GetAll()
        {
            var people = await personRepository.GetAllAsync();

            var personDtoList = mapper.Map<List<PersonDto>>(people);

            return personDtoList;
        }


        public async Task<List<PersonDto>> GetByIds(int[] ids)
        {
             var people = await personRepository.GetByIdsAsync(ids); 
             return mapper.Map<List<PersonDto>>(people);
        }

        public async Task<PersonDto> GetByEmail(string email)
        {
            var person = await personRepository.GetByEmailAsync(email);
            return mapper.Map<PersonDto>(person);
        }

        public async Task<PersonDto> GetById(int id)
        {
            var pDomain = await personRepository.GetByIdAsync(id);

            if (pDomain == null)
            {
                return null;
            }
            return mapper.Map<PersonDto>(pDomain);
        }

        public async Task<PersonDto> GetByName(string name)
        {
            throw new NotImplementedException();
        }

        public async Task<PersonDto> GetByPhone(string phone)
        {
            throw new NotImplementedException();
        }

        public async Task<PersonDto> UpdatePerson(PersonDto updatePersonModel)
        {
            // Map DTO to Domain Model
            var personDomainModel = mapper.Map<Person>(updatePersonModel);

            //personDomainModel = await personRepository.UpdateAsync(updatePersonModel.Id, personDomainModel);
            personDomainModel = await personRepository.UpdateAsync(personDomainModel);


            if (personDomainModel == null)
            {
                return null;
            }

            // Map Domain Model to DTO
            return mapper.Map<PersonDto>(personDomainModel);
        }

        public async Task<bool> SetPersonSchool(int personId, int schoolId)
        {
            return await personSchoolService.SetPersonSchool(personId, schoolId);
        }

        public async Task<List<PersonDto>> GetAllStudents(int schoolId)
        {

            var pList = await personRepository.GetAllStudents(schoolId);

            return mapper.Map<List<PersonDto>>(pList);
        }

    }

}
