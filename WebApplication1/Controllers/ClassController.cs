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
using SpreeXp.API.Business.Services;

namespace SpreeXp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassController : ControllerBase
    {
        private readonly IClassService classService;
        //private readonly ILogger<> logger;

        public ClassController(SpreeXpDbContext dbContext,
            //ILogger<RegionsController> logger
            IClassService classService
            )
        {
            this.classService = classService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await classService.GetAllAsync());
        }
        [HttpPost]
        [ValidateModel]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> Create([FromBody] ClassDto c)
        {
            return Ok(await classService.CreateClass(c));
        }

        [HttpGet]
        [Route("{id:int}")] 
        //[Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            return Ok(await classService.GetById(id));
        }


        [HttpPut]
        [ValidateModel]
        public async Task<IActionResult> Update([FromBody] ClassDto c)

        {
            return Ok(await classService.UpdateClass(c));
        }

        [HttpPost("AddPeopleToClassroom")]
        public async Task<IActionResult> AddPeopleToClassroom([FromBody] AddPersonListToClassDto dto)
        {
            if (dto == null)
            {
                return BadRequest("Request body cannot be null");
            }

            // Validate the DTO if necessary
            if (dto.ClassId <= 0 || dto.PersonIds == null || dto.PersonIds.Count == 0)
            {
                return BadRequest("Invalid input data");
            }

            try
            {
                await classService.AddPeopleToClassroom(dto);
                return Ok("People added successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

    }
}
