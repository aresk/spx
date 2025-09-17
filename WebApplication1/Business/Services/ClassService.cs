using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SpreeXp.API.Business.Interfaces;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Models.DTO;
using SpreeXp.API.Repositories;
using SpreeXp.API.Repositories.Interfaces;
using Task = SpreeXp.API.Models.Domain.Task;

namespace SpreeXp.API.Business.Services
{
    internal class ClassService : IClassService
    {
        private readonly SpreeXpDbContext dbContext;
        private readonly IClassRepository classRepository;
        private readonly IPersonService personService;
        private readonly IClassPersonService classPersonService;
        private readonly IMapper mapper;

        public ClassService(SpreeXpDbContext dbContext,
            IClassRepository classRepository, IPersonService personService, IClassPersonService classPersonService,
        IMapper mapper//,
            //ILogger<RegionsController> logger

            )
        {
            this.dbContext = dbContext;
            this.classRepository = classRepository;
            this.mapper = mapper;
            this.personService = personService;
            this.classPersonService = classPersonService;
            //this.logger = logger;
        }

        public async Task<ClassDto> CreateClass(ClassDto classModel)
        {
            return mapper.Map<ClassDto>( await classRepository.CreateAsync(mapper.Map<Class>(classModel)));
        }

        public async Task<bool> DeleteClass(int id)
        {
            try
            {
                await classRepository.DeleteAsync(id);
                return true; 
            }
            catch (Exception)
            {
                return false; 
            }
        }

        public async Task<List<ClassDto>> GetAllAsync()
        {
            var pList = await classRepository.GetAllAsync();

            return mapper.Map<List<ClassDto>>(pList);
        }

        public async Task<List<ClassDto>> GetAll()
        {
            try
            {
                var pList = await classRepository.GetAllAsync();
                return mapper.Map<List<ClassDto>>(pList);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while retrieving classes.", ex);
            }
        }

        public async Task<ClassDto> GetById(int id)
        {
            var pDomain = await classRepository.GetByIdAsync(id);

            if (pDomain == null)
            {
                return null;
            }
            return mapper.Map<ClassDto>(pDomain);
        }

        public async Task<ClassDto> UpdateClass(ClassDto updateClassModel)
        {
            var classDomainModel = mapper.Map<Class>(updateClassModel);
            classDomainModel = await classRepository.UpdateAsync(classDomainModel);

            return classDomainModel == null ? null : mapper.Map<ClassDto>(classDomainModel);
        }

        public async System.Threading.Tasks.Task AddPeopleToClassroom(AddPersonListToClassDto dto)
        {
            // Find the classroom
              var classroom = await classRepository.GetByIdAsync(dto.ClassId);

              if (classroom == null)
              {
                  throw new ArgumentException("Classroom not found");
              }

            // Find the people
            var people = await personService.GetByIds(dto.PersonIds.ToArray());

              if (people.Count != dto.PersonIds.Count)
              {
                  throw new ArgumentException("One or more people not found");
              }

              // Add people to the classroom
              foreach (var person in people)
              {
                    await classPersonService.AddPersonToClass(person.Id,classroom.Id);
              }
        }
    }

}
