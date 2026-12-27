using TaskFlow_API.Models;

namespace TaskFlow_API.Repository
{
    public interface ITaskRepository
    {
        Task<List<TaskItem>> GetAllTasksAsync(string userId);
        Task<List<TaskItem>> GetTasksPagedAsync(string userId, int pageNumber, int pageSize, int? projectId);
        Task<TaskItem?> GetTaskByIdAsync(int id, string userId, bool tracking = false);
        Task AddTaskAsync(TaskItem task);
        //Task<bool> UpdateTaskAsync(TaskItem task);
        Task<bool> DeleteTaskAsync(int id, string userId);
        Task<List<TaskItem>> GetTasksByIdAsync(List<int> taskIds, string userId);
        Task<int> GetTotalTaskAsync(string userId, int? projectId);
        Task SaveChangesAsync();

    }
}
