using Microsoft.EntityFrameworkCore;
using TaskFlow_API.Data;
using TaskFlow_API.Models;
namespace TaskFlow_API.Repository
{
    public class TaskRepository : ITaskRepository
    {
        private readonly TaskFlowDbContext _context;


        public TaskRepository(TaskFlowDbContext context)
        {
            _context = context;
        }

        public async Task<List<TaskItem>> GetAllTasksAsync(string userId)
        {
            return await _context.TaskItems.AsNoTracking().Where(t => t.UserId == userId).ToListAsync();
        }

        public async Task<List<TaskItem>> GetTasksPagedAsync(string userId, int pageNumber, int pageSize, int? projectId)
        {

            return await _context.TaskItems
                .AsNoTracking()
                .Where(t => t.UserId == userId && t.ProjectId == projectId)
                .OrderBy(t => t.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<TaskItem?> GetTaskByIdAsync(int id, string userId, bool tracking = false)
        {
            var query = _context.TaskItems.AsQueryable();
            if (!tracking)
            {
                query = query.AsNoTracking();
            }

            return await query
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        }

        public async Task AddTaskAsync(TaskItem task)
        {
             _context.TaskItems.Add(task);
            await _context.SaveChangesAsync();
        }
        //public async Task<bool> UpdateTaskAsync(TaskItem task)
        //{
        //    var existingTask = await _context.TaskItems
        //        .FirstOrDefaultAsync(t => t.Id == task.Id && t.UserId == task.UserId);

        //    if (existingTask == null)
        //    {
        //        return false;
        //    }

        //    existingTask.Title = task.Title;
        //    existingTask.Description = task.Description;
        //    existingTask.IsCompleted = task.IsCompleted;

        //    await _context.SaveChangesAsync();

        //    return true;
        //}

        public async Task<bool> DeleteTaskAsync(int id, string userId)
        {
            var task = await _context.TaskItems.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (task != null) 
            { 
                _context.TaskItems.Remove(task); 
                await _context.SaveChangesAsync(); 
                return true;
            }
            else return false;
        }

        public async Task<List<TaskItem>> GetTasksByIdAsync(List<int> taskIds, string userId)
        {
            return await _context.TaskItems
                .Where(t => taskIds.Contains(t.Id) && t.UserId == userId)
                .ToListAsync();
        }


        public async Task<int> GetTotalTaskAsync(string userId, int? projectId)
        {
            return await _context.TaskItems.CountAsync(t => t.UserId == userId && t.ProjectId == projectId);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
