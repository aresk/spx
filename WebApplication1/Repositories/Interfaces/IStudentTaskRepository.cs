using Microsoft.EntityFrameworkCore;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using Task = SpreeXp.API.Models.Domain.Task;

namespace SpreeXp.API.Repositories.Interfaces
{
    public interface IStudentTaskRepository
    {
        Task<StudentTask> CreateAsync(StudentTask p);
        Task<bool> DeleteAsync(StudentTask p);
        Task<bool> RemoveTaskFromPerson(Person u, Task b);
        Task<StudentTask> SetStudentTask(Person u, Task b);
        Task<StudentTask> SetStudentTask(int studenId, int taskId);
    }
}
