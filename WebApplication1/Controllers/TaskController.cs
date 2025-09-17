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
    public class TaskController : ControllerBase
    {
        private readonly ITaskService TaskService;
        //private readonly ILogger<> logger;

        public TaskController(SpreeXpDbContext dbContext,
            //ILogger<RegionsController> logger
            ITaskService TaskService
            )
        {
            this.TaskService = TaskService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await TaskService.GetAllAsync());
        }

        [HttpPost]
        [ValidateModel]
        public async Task<IActionResult> Create([FromBody] TaskDto c)
        {
            return Ok(await TaskService.CreateTask(c));
        }

        [HttpGet]
        [Route("{id:int}")] 
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            return Ok(await TaskService.GetById(id));
        }

   
        [HttpPut]
        [ValidateModel]
        public async Task<IActionResult> Update([FromBody] TaskDto c)

        {
            return Ok(await TaskService.UpdateTask(c));
        }

        [HttpGet("RepOne")]
        public async Task<IActionResult> RepOne()
        {
            return Ok(await TaskService.GetStudentUnitClassTotalXp());
        }

        [HttpGet("RepTwo")]
        public async Task<IActionResult> RepTwo()
        {
            return Ok(await TaskService.GetCompletedTaskReportForStudent());
        }

        


    }
}
