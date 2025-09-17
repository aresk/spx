using AutoMapper;
using Newtonsoft.Json.Linq;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Models.DTO;

namespace SpreeXp.API.Mappings
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<School, SchoolDto>().ReverseMap();
            CreateMap<Class, ClassDto>().ReverseMap();
            CreateMap<Unit, UnitDto>().ReverseMap();

            //CreateMap<ItemInventory, ItemInventoryDto>().ReverseMap();
            CreateMap<SpreeXp.API.Models.Domain.Task, TaskDto>().ReverseMap();
            CreateMap<ClassPerson, ClassPersonDto > ().ReverseMap();
            CreateMap<Person, PersonDto>().ForMember(x => x.Fullname, opt => opt.MapFrom(x => x.Firstname + " " + x.Lastname)).ReverseMap();

            //CreateMap<Person, PersonDto>(); // Mapping from Person to PersonDto
            //CreateMap<PersonDto, Person>(); // Mapping from PersonDto to Person (if needed)

            CreateMap<CreatePersonDto, Person>()
         .ForMember(dest => dest.Id, opt => opt.Ignore())
         .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
         .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
               .ForMember(dest => dest.IsActive, opt => opt.Ignore());
        }
    }
}
