using TaskFlow_API.Models;
namespace TaskFlow_API.Services

{
    public interface ITaskService
    {
        Task<List<TaskItem>> GetAllTasks(string userId);
        Task<(List<TaskItem> tasks, int TotalCount)> GetTasksPaged(string userId, int pageNumber, int pageSize, int? projectId);
        Task<TaskItem?> GetTaskById(int id, string userId);
        Task<TaskItem> AddTask(string title, string description, int? projectId, string userId);
        Task<bool> UpdateTask(int id, string title, string description, bool isCompleted, string userId);
        Task<bool> DeleteTask(int id, string userId);
    }
}
