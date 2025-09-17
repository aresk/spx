using SpreeXp.API.Models.DTO;

namespace SpreeXp.API.Business.Interfaces
{
    public interface ITaskService
    {
        Task<List<TaskDto>> GetAllAsync();
        Task<TaskDto> CreateTask(TaskDto model);
        Task<TaskDto> UpdateTask(TaskDto model);
        Task<TaskDto> GetById(int id);
        Task<TaskDto[]> GetAll();
        Task<bool> DeleteTask(int id);
        Task<bool> GetStudentUnitClassTotalXp();
        Task<bool> GetCompletedTaskReportForStudent();

    }
}

