using TaskFlow_API.Models;
using TaskFlow_API.Repository;
namespace TaskFlow_API.Services
{
    public class TaskService: ITaskService
    {

        private readonly ITaskRepository _taskRepository;
        private readonly IProjectRepository _projectRepository;
        public TaskService(ITaskRepository taskRepository, IProjectRepository projectRepository)
        {
            _taskRepository = taskRepository;
            _projectRepository = projectRepository;
        }
        public async Task<List<TaskItem>> GetAllTasks(string userId)
        {
            return await _taskRepository.GetAllTasksAsync(userId);
        }

        public async Task<(List<TaskItem> tasks, int TotalCount)> GetTasksPaged(string userId, int pageNumber, int pageSize, int? projectId)
        {
            if (pageNumber <= 0 || pageSize <= 0 || pageSize > 50)
                throw new ArgumentException("Page number and page size must be greater than zero.");
            if (projectId.HasValue && projectId.Value <= 0)
                throw new ArgumentException("Invalid project ID.");
            else if (projectId.HasValue)
            {
                var projectExists = await _projectRepository.ExistsForUserAsync(projectId.Value, userId);
                if (!projectExists)
                    throw new ArgumentException("Project not found.");
            }

            var tasks = await _taskRepository.GetTasksPagedAsync(userId, pageNumber, pageSize, projectId);
            var totalCount = await _taskRepository.GetTotalTaskAsync(userId, projectId);
            return (tasks, totalCount);
        }

        public async Task<TaskItem?> GetTaskById(int id, string userId)
        {
            return await _taskRepository.GetTaskByIdAsync(id, userId);
        }

        public async Task<TaskItem> AddTask(string title, string description, int? projectId, string userId)
        {
            var task = new TaskItem(title, description, false, userId);
            if (string.IsNullOrWhiteSpace(task.Title))
                throw new ArgumentException("Task title cannot be empty.");
            if(string.IsNullOrWhiteSpace(task.Description))
                throw new ArgumentException("Task description cannot be empty.");

            if (projectId.HasValue)
            {
                if (projectId.Value <= 0)
                    throw new ArgumentException("Invalid project ID.");

                var projectExists = await _projectRepository.ExistsForUserAsync(
                    projectId.Value,
                    userId
                );

                if (!projectExists)
                    throw new ArgumentException("Project not found.");

                task.AssignToProject(projectId.Value);
            }

            await _taskRepository.AddTaskAsync(task);
            return task;
        }

        public async Task<bool> UpdateTask(int id, string title, string description, bool isCompleted, string userId)
        {
            if(id <= 0)
                throw new ArgumentException("Invalid task ID.");
            if(string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Task title cannot be empty.");
            if(string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Task description cannot be empty.");
            var existingTask = await _taskRepository.GetTaskByIdAsync(id, userId,true);

            if (existingTask == null) return false;

            existingTask.Title = title;
            existingTask.Description = description;
            existingTask.IsCompleted = isCompleted;

           await _taskRepository.SaveChangesAsync();
            return true;
        }


        public async Task<bool> DeleteTask(int id, string userId)
        {
            return await _taskRepository.DeleteTaskAsync(id, userId);
        }
    }
}
