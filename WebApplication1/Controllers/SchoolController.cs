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
    public class SchoolController : ControllerBase
    {
        private readonly ISchoolService schoolService;

        public SchoolController(ISchoolService schoolService)
        {
            this.schoolService = schoolService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await schoolService.GetAllAsync());
        }

        [HttpPut]
        [ValidateModel]
        public async Task<IActionResult> Update([FromBody] SchoolDto s)

        {
            return Ok(await schoolService.UpdateSchool(s));
        }

        [HttpPost]
        [ValidateModel]
        public async Task<IActionResult> Create([FromBody] SchoolDto s)
        {
            return Ok(await schoolService.CreateSchool(s));
        }

        [HttpGet]
        [Route("{id:int}")] // Specify that id is an integer
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            return Ok(await schoolService.GetById(id));
        }

    }
}
