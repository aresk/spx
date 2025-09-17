using AutoMapper;
using SpreeXp.API.Business.Interfaces;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Models.DTO;
using SpreeXp.API.Repositories.Interfaces;

namespace SpreeXp.API.Business.Services
{
    internal class UnitService : IUnitService
    {
        private readonly SpreeXpDbContext dbContext;
        private readonly IUnitRepository unitRepository;
        private readonly IMapper mapper;

        public UnitService(SpreeXpDbContext dbContext,
            IUnitRepository unitRepository,
            IMapper mapper//,
                          //ILogger<RegionsController> logger

            )
        {
            this.dbContext = dbContext;
            this.unitRepository = unitRepository;
            this.mapper = mapper;
            //this.logger = logger;
        }

        public async Task<List<UnitDto>> GetAllAsync()
        {

            var pList = await unitRepository.GetAllAsync();

            return mapper.Map<List<UnitDto>>(pList);
        }

        public async Task<UnitDto> CreateUnit(UnitDto ClassModel)
        {
            // Map or Convert DTO to Domain Model
            var pDomainModel = mapper.Map<Unit>(ClassModel);

            // Use Domain Model to create Region
            pDomainModel = await unitRepository.CreateAsync(pDomainModel);

            // Map Domain model back to DTO
            var UnitDto = mapper.Map<UnitDto>(pDomainModel);

            return UnitDto;
        }

        public async Task<bool> DeleteUnit(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<UnitDto[]> GetAll()
        {
            throw new NotImplementedException();
        }

        public async Task<UnitDto> GetByEmail(string email)
        {
            throw new NotImplementedException();
        }

        public async Task<UnitDto> GetById(int id)
        {
            var pDomain = await unitRepository.GetByIdAsync(id);

            if (pDomain == null)
            {
                return null;
            }
            return mapper.Map<UnitDto>(pDomain);
        }


        public async Task<UnitDto> UpdateUnit(UnitDto updateUnitModel)
        {
            // Map DTO to Domain Model
            var unitDomainModel = mapper.Map<Unit>(updateUnitModel);

            unitDomainModel = await unitRepository.UpdateAsync(unitDomainModel);


            if (unitDomainModel == null)
            {
                return null;
            }

            // Map Domain Model to DTO
            return mapper.Map<UnitDto>(unitDomainModel);
        }

        Task<bool> IUnitService.DeleteUnit(int id)
        {
            throw new NotImplementedException();
        }
    }

}
