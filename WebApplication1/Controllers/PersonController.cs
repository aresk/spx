using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SpreeXp.API.Data;
using SpreeXp.API.Models.DTO;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Repositories;
using SpreeXp.API.CustomActionFilters;
using Microsoft.AspNetCore.Authorization;
using SpreeXp.API.Business.Interfaces;
using System.Security.Claims;

namespace SpreeXp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly IPersonService personService;
        private readonly IPersonSchoolService personSchoolService;
        private readonly IClassPersonService classPersonService;

        //private readonly ILogger<> logger;

        public PersonController(SpreeXpDbContext dbContext,
            //IPersonRepository personRepository,
            //IMapper mapper//,
            //ILogger<RegionsController> logger
            IPersonService personService, IPersonSchoolService personSchoolService, IClassPersonService classPersonService
            )
        {
            this.personService = personService;
            this.personSchoolService = personSchoolService;
            this.classPersonService = classPersonService;
        }

        //[Authorize(Roles = "Admin")]
       // [Authorize(Policy = "DynamicRolePolicy2")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value);
            bool hasAdminRole = roles.Any(role => string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase));

            //bool hasAdminRole = roles.Contains("Admin");
            foreach (var role in roles)
            {
                Console.WriteLine($"Role Claim: {role}");
            }
            return Ok(await personService.GetAllAsync()); 
        }


        [HttpPost]
        [ValidateModel]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> Create([FromBody] PersonDto p)
        {
            return Ok(await personService.CreatePerson(p));
        }

        [HttpGet]
        [Route("{id:int}")] // Specify that id is an integer
        //[Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            return Ok(await personService.GetById(id));
        }


        [HttpPut]
        //[Route("{id:Guid}")]
        [ValidateModel]
        //public async Task<IActionResult> Update([FromRoute] int id, PersonDto p)
        public async Task<IActionResult> Update([FromBody] PersonDto p)

        {
            return Ok(await personService.UpdatePerson(p));
        }

        [HttpPost("createWithSchool")]
        public async Task<IActionResult> CreatePersonWithSchool([FromBody] PersonWithSchoolDto dto)
        {

            var person = await personService.CreatePerson(dto.Person);
            
            if (dto.SchoolId != null)
                await personService.SetPersonSchool(person.Id, dto.SchoolId.Value);

            return Ok(person);
        }

        [HttpPost]
        [Route("AddPersonToSchool")]
        public async Task<IActionResult> AddPersonToSchool([FromBody] PersonSchoolDto ps)
        {
            return Ok(await personService.SetPersonSchool(ps.PersonId, ps.SchoolId));
        }

        [HttpDelete]
        [Route("RemovePersonFromSchool")]
        public async Task<IActionResult> RemovePersonFromSchool([FromBody] PersonSchoolDto ps)
        {
            return Ok(await personSchoolService.RemovePersonFromSchool(ps.PersonId, ps.SchoolId));
        }

        [HttpGet]
        [Route("GetAllStudents")]

        public async Task<IActionResult> GetAllStudents(int schoolId)
        {
            return Ok(await personService.GetAllStudents(schoolId));
        }


        [HttpPost]
        [Route("AddPersonToClass")]
        public async Task<IActionResult> AddPersonToClass([FromBody] ClassPersonDto ps)
        {
            return Ok(await classPersonService.AddPersonToClass(ps.PersonId, ps.ClassId));

        }

        [HttpDelete]
        [Route("RemovePersonFromClass")]
        public async Task<IActionResult> RemovePersonFromClass([FromBody] ClassPersonDto ps)
        {
            return Ok(await classPersonService.RemovePersonFromClass(ps.PersonId, ps.ClassId));

        }

    }
}
