using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpreeXp.API.Business.Interfaces;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Models.DTO;
using SpreeXp.API.Repositories.Interfaces;
using TaskStatus = SpreeXp.API.Models.Domain.TaskStatus;
//using DomainTask = SpreeXp.API.Models.Domain.Task;

namespace SpreeXp.API.Business.Services
{
    internal class TaskService : ITaskService
    {
        private readonly SpreeXpDbContext dbContext;
        private readonly ITaskRepository taskRepository;
        private readonly IUnitTaskRepository unitTaskRepository;
        private readonly IMapper mapper;

        public TaskService(SpreeXpDbContext dbContext,
            ITaskRepository taskRepository, IUnitTaskRepository unitTaskRepository,
            IMapper mapper//,
                          //ILogger<RegionsController> logger

            )
        {
            this.dbContext = dbContext;
            this.taskRepository = taskRepository;
            this.mapper = mapper;
            this.unitTaskRepository = unitTaskRepository;
            //this.logger = logger;
        }

        public async Task<List<TaskDto>> GetAllAsync()
        {

            var pList = await taskRepository.GetAllAsync();

            return mapper.Map<List<TaskDto>>(pList);
        }

        public async Task<TaskDto> CreateTask(TaskDto ClassModel)
        {
            // Map or Convert DTO to Domain Model
            var pDomainModel = mapper.Map<SpreeXp.API.Models.Domain.Task>(ClassModel);

            // Use Domain Model to create Region
            pDomainModel = await taskRepository.CreateAsync(pDomainModel);

            // Map Domain model back to DTO
            var TaskDto = mapper.Map<TaskDto>(pDomainModel);

            if (ClassModel.LinkToUnitId != null)
            {
                await unitTaskRepository.SetUnitTask(ClassModel.LinkToUnitId.Value, pDomainModel.Id);
            }

            return TaskDto;
        }

        public async Task<bool> DeleteTask(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<TaskDto[]> GetAll()
        {
            throw new NotImplementedException();
        }

        public async Task<TaskDto> GetByEmail(string email)
        {
            throw new NotImplementedException();
        }

        public async Task<TaskDto> GetById(int id)
        {
            var pDomain = await taskRepository.GetByIdAsync(id);

            if (pDomain == null)
            {
                return null;
            }
            return mapper.Map<TaskDto>(pDomain);
        }

        public async Task<TaskDto> UpdateTask(TaskDto updateTaskModel)
        {
            // Map DTO to Domain Model
            var TaskDomainModel = mapper.Map<SpreeXp.API.Models.Domain.Task>(updateTaskModel);

            TaskDomainModel = await taskRepository.UpdateAsync(TaskDomainModel);


            if (TaskDomainModel == null)
            {
                return null;
            }

            // Map Domain Model to DTO
            return mapper.Map<TaskDto>(TaskDomainModel);
        }



        Task<bool> ITaskService.DeleteTask(int id)
        {
            throw new NotImplementedException();
        }


        public async Task<bool> GetStudentUnitClassTotalXp()
        {
            int? classId = null;
            int? personId = null;
            int? unitId = null;

            var classUnitXPQuery = dbContext.StudentTask
                .Where(st => st.Status == TaskStatus.Completed)  
                .Join(dbContext.Unit,  
                      st => st.UnitId,  
                      unit => unit.Id, 
                      (st, unit) => new { st, unit })  

                .Join(dbContext.ClassUnit, 
                      su => su.unit.Id, 
                      cu => cu.UnitId,  
                      (su, cu) => new { su.st, su.unit, cu })  

                .Join(dbContext.Class,  
                      suc => suc.cu.ClassId, 
                      c => c.Id,  
                      (suc, c) => new { suc.st, suc.unit, suc.cu, ClassId = c.Id }) 

                .Join(dbContext.Task,  
                      suc => suc.st.TaskId,  
                      t => t.Id,  
                      (suc, t) => new { suc.st, suc.unit, suc.cu, suc.ClassId, Task = t }) 

                .Join(dbContext.XpSizeDescription,  
                      st => st.Task.XpSizeId,  
                      xp => xp.Id, 
                      (st, xp) => new { st.st, st.unit, st.cu, st.ClassId, st.Task, XpSize = xp.XpSize });  // Project the result with XpSize

            // Apply filters if the values are provided
            if (personId.HasValue)  // Optional filter for specific Person (student)
            {
                classUnitXPQuery = classUnitXPQuery.Where(st => st.st.PersonId == personId.Value);
            }

            if (classId.HasValue)  // Optional filter for specific Class
            {
                classUnitXPQuery = classUnitXPQuery.Where(st => st.ClassId == classId.Value);
            }

            if (unitId.HasValue)  // Optional filter for specific Unit
            {
                classUnitXPQuery = classUnitXPQuery.Where(st => st.unit.Id == unitId.Value);
            }

            //group by ClassId and UnitId and calculate the total XP
            var classUnitXP = await classUnitXPQuery
                .GroupBy(g => new { g.ClassId, g.unit.Id })  // Group by ClassId and UnitId
                .Select(g => new
                {
                    ClassId = g.Key.ClassId,
                    UnitId = g.Key.Id,
                    TotalXP = g.Sum(st => st.XpSize * st.st.Grade)  // Sum XP for all completed tasks in each unit/class
                })
                .ToListAsync();


            return false;
        }

        public async Task<bool> GetCompletedTaskReportForStudent()
        {
            var studentTasksReport = await dbContext.StudentTask
         .Where(st => st.Status == TaskStatus.Completed)
         .Join(dbContext.Person,
               st => st.PersonId,
               p => p.Id,
               (st, p) => new { st, p })  

         .Join(dbContext.Unit,
               sp => sp.st.UnitId,
               u => u.Id,
               (sp, u) => new { sp.st, sp.p, u })  

         .Join(dbContext.ClassUnit,
               spu => spu.u.Id,
               cu => cu.UnitId,
               (spu, cu) => new { spu.st, spu.p, spu.u, cu })  

         .Join(dbContext.Class,
               spcu => spcu.cu.ClassId,
               c => c.Id,
               (spcu, c) => new { spcu.st, spcu.p, spcu.u, spcu.cu, Class = c })  

         .Join(dbContext.Task,
               spcuc => spcuc.st.TaskId,
               t => t.Id,
               (spcuc, t) => new { spcuc.st, spcuc.p, spcuc.u, spcuc.cu, spcuc.Class, Task = t }) 

         .Join(dbContext.XpSizeDescription,
               st => st.Task.XpSizeId,
               xp => xp.Id,
               (st, xp) => new { st.st, st.p, st.u, st.cu, st.Class, st.Task, XpSize = xp.XpSize }) 

         // Group by StudentId, ClassId, and UnitId, and include the full Student and Class info for later reference
         .GroupBy(g => new { StudentId = g.p.Id, ClassId = g.Class.Id, UnitId = g.u.Id, FullName = g.p.Firstname, g.Class.Name, UnitName = g.u.Name })

         .Select(g => new
         {
             StudentId = g.Key.StudentId, 
             StudentName = g.Key.FullName, 
             ClassId = g.Key.ClassId, 
             ClassName = g.Key.Name,  
             UnitId = g.Key.UnitId,  
             UnitName = g.Key.Name,  
             CompletedTasks = g.Select(st => new
             {
                 TaskId = st.Task.Id,
                 TaskName = st.Task.Name,
                 TaskDescription = st.Task.Description,
                 TaskXPSize = st.XpSize,
                 Grade = st.st.Grade,
                 TotalXP = st.XpSize * st.st.Grade  // Total XP for the completed task
             }).ToList()
         })
         .ToListAsync();


            return false;
        }
    }

}
