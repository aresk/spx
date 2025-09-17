using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SpreeXp.API.Business.Interfaces;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Models.DTO;
using SpreeXp.API.Repositories.Interfaces;

namespace SpreeXp.API.Business.Services
{
    internal class ClassPersonService : IClassPersonService
    {
        private readonly SpreeXpDbContext dbContext;
        private readonly IClassRepository classRepository;
        private readonly IPersonRepository personRepository;
        private readonly IClassPersonRepository classPersonRepository;
        private readonly IMapper mapper;

        public ClassPersonService(SpreeXpDbContext dbContext,
            IClassRepository classRepository,
            IPersonRepository personRepository,
            IClassPersonRepository classPersonRepository,
        IMapper mapper//,
            //ILogger<RegionsController> logger

            )
        {
            this.dbContext = dbContext;
            this.classRepository = classRepository;
            this.personRepository = personRepository;
            this.classPersonRepository = classPersonRepository;
            this.mapper = mapper;
            //this.logger = logger;
        }

        public async Task<List<ClassPersonDto>> GetAllAsync()
        {
            var pList = await classPersonRepository.GetAllAsync();

            return mapper.Map<List<ClassPersonDto>>(pList);
        }

        public async Task<ClassPersonDto> CreateClassPerson(ClassPersonDto ClassModel)
        {
            // Map or Convert DTO to Domain Model
            var pDomainModel = mapper.Map<ClassPerson>(ClassModel);

            // Use Domain Model to create Region
            pDomainModel = await classPersonRepository.CreateAsync(pDomainModel);

            // Map Domain model back to DTO
            var ClassDto = mapper.Map<ClassPersonDto>(pDomainModel);

            return ClassDto;
        }

        public async Task<ClassPersonDto> GetById(int id)
        {
            var pDomain = await classPersonRepository.GetByIdAsync(id);

            if (pDomain == null)
            {
                return null;
            }
            return mapper.Map<ClassPersonDto>(pDomain);
        }

        public async Task<ClassPersonDto> UpdateClass(ClassPersonDto updateClassModel)
        {
            // Map DTO to Domain Model
            var ClassDomainModel = mapper.Map<ClassPerson>(updateClassModel);

            ClassDomainModel = await classPersonRepository.UpdateAsync(ClassDomainModel);


            if (ClassDomainModel == null)
            {
                return null;
            }

            // Map Domain Model to DTO
            return mapper.Map<ClassPersonDto>(ClassDomainModel);
        }

        public async Task<ClassPersonDto> AddPersonToClass(int personId, int classId)
        {
            ClassPersonDto cdto = new ClassPersonDto();
            cdto.PersonId = personId;
            cdto.ClassId = classId;

            return await CreateClassPerson(cdto);
        }

        public async Task<bool> RemovePersonFromClass(int personId, int classId)
        {
            return false;
        }
    }

}
