using AutoMapper;
using SpreeXp.API.Business.Interfaces;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Models.DTO;
using SpreeXp.API.Repositories.Interfaces;

namespace SpreeXp.API.Business.Services
{
    internal class SchoolService : ISchoolService
    {
        private readonly SpreeXpDbContext dbContext;
        private readonly ISchoolRepository schoolRepository;
        private readonly IMapper mapper;

        public SchoolService(SpreeXpDbContext dbContext,
            ISchoolRepository SchoolRepository,
            IMapper mapper//,
            //ILogger<RegionsController> logger

            )
        {
            this.dbContext = dbContext;
            this.schoolRepository = SchoolRepository;
            this.mapper = mapper;
            //this.logger = logger;
        }

        public async Task<List<SchoolDto>> GetAllAsync()
        {

            var pList = await schoolRepository.GetAllAsync();

            return mapper.Map<List<SchoolDto>>(pList);
        }

        public async Task<SchoolDto> CreateSchool(SchoolDto schoolModel)
        {
            // Map or Convert DTO to Domain Model
            var sDomainModel = mapper.Map<School>(schoolModel);

            // Use Domain Model to create Region
            sDomainModel = await schoolRepository.CreateAsync(sDomainModel);

            // Map Domain model back to DTO
            var schoolDto = mapper.Map<SchoolDto>(sDomainModel);

            return schoolDto;
        }

        public async Task<bool> DeleteSchool(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<SchoolDto[]> GetAll()
        {
            throw new NotImplementedException();
        }

        public async Task<SchoolDto> GetById(int id)
        {
             return  mapper.Map<SchoolDto>(await schoolRepository.GetByIdAsync(id)); 
        }

        public async Task<SchoolDto> GetById(string id)
        {
            return mapper.Map<SchoolDto>(await schoolRepository.GetByIdAsync(int.Parse(id)));
        }

        public async Task<SchoolDto> GetByName(string name)
        {
            throw new NotImplementedException();
        }

        public async Task<SchoolDto> UpdateSchool(SchoolDto model)
        {
            var sDomainModel = mapper.Map<School>(model);

            sDomainModel = await schoolRepository.UpdateAsync(sDomainModel);

            if (sDomainModel == null)
            {
                return null;
            }
      
            return mapper.Map<SchoolDto>(sDomainModel);
        }
    }

}
