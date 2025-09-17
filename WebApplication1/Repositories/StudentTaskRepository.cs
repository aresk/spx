using Microsoft.EntityFrameworkCore;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Repositories.Interfaces;
using Task = SpreeXp.API.Models.Domain.Task;

namespace SpreeXp.API.Repositories
{
    public class StudentTaskRepository : IStudentTaskRepository
    {
        private readonly SpreeXpDbContext dbContext;
        private readonly IUnitRepository unitRepository;
        private readonly ITaskRepository taskRepository;

        public StudentTaskRepository(SpreeXpDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<StudentTask> CreateAsync(StudentTask p)
        {
            await dbContext.StudentTask.AddAsync(p);
            await dbContext.SaveChangesAsync();
            return p;
        }


        public async Task<bool> DeleteAsync(StudentTask p)
        {
            var curr = await dbContext.StudentTask.FirstOrDefaultAsync(x => x.Id == p.Id);

            if (curr == null)
            {
                return false;
            }
            //curr.isActive = false;
            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<StudentTask> SetStudentTask(Person u, Task b)
        {
            StudentTask bp = new StudentTask();
            bp.Person = u;
            bp.Task = b;
            //bp.IsActive = true;

            await dbContext.StudentTask.AddAsync(bp);
            await dbContext.SaveChangesAsync();
            return bp;
        }

        public async Task<StudentTask> SetStudentTask(int personId, int taskId)
        {
            // Create a new StudentTask instance with the foreign keys
            var StudentTask = new StudentTask
            {
                PersonId = personId,
                TaskId = taskId
            };

            // Add the StudentTask instance to the context
            await dbContext.StudentTask.AddAsync(StudentTask);

            // Save changes to the database
            await dbContext.SaveChangesAsync();

            // Access related entities, which will be loaded lazily if not already loaded
            //var unit = StudentTask.Unit; // This triggers lazy loading if needed
            var task = StudentTask.Task; // This triggers lazy loading if needed

            return StudentTask;
        }

        public async Task<bool> RemoveTaskFromPerson(Person p, Task b)
        {
            // Find the record to delete
            var StudentTask = await dbContext.StudentTask
                .Where(bp => bp.Person.Id == p.Id && bp.Task.Id == b.Id)
                .FirstOrDefaultAsync();

            if (StudentTask == null)
            {
                // Record not found
                return false;
            }

            // Remove the record
            dbContext.StudentTask.Remove(StudentTask);

            // Save changes to the database
            await dbContext.SaveChangesAsync();

            return true;
        }
    }
}
