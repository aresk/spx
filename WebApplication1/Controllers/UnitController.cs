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
    public class UnitController : ControllerBase
    {
        private readonly IUnitService unitService;
        //private readonly ILogger<> logger;

        public UnitController(SpreeXpDbContext dbContext,
            //ILogger<RegionsController> logger
            IUnitService unitService
            )
        {
            this.unitService = unitService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await unitService.GetAllAsync());
        }

        [HttpPost]
        [ValidateModel]
        public async Task<IActionResult> Create([FromBody] UnitDto c)
        {
            return Ok(await unitService.CreateUnit(c));
        }

        [HttpGet]
        [Route("{id:int}")] 
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            return Ok(await unitService.GetById(id));
        }


        [HttpPut]
        [ValidateModel]
        public async Task<IActionResult> Update([FromBody] UnitDto c)
        {
            return Ok(await unitService.UpdateUnit(c));
        }

    }
}
