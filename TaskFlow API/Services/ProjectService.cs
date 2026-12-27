using TaskFlow_API.Models;
using TaskFlow_API.Repository;

namespace TaskFlow_API.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly ITaskRepository _taskRepository;

        public ProjectService(IProjectRepository projectRepository, ITaskRepository taskRepository)
        {
            _projectRepository = projectRepository;
            _taskRepository = taskRepository;
        }
        public async Task<Project?> AddProject(string name, string description, List<int>? taskIds, string userId)
        {
            var newProject = new Project(name, description, userId);

            if (string.IsNullOrWhiteSpace(newProject.Description))
            {
                throw new ArgumentException("The description cannot be empty");
            }
            if (string.IsNullOrWhiteSpace(newProject.Name))
            {
                throw new ArgumentException("The name cannot be empty");
            }

                if (taskIds != null)
                {
                    var requestedIds = taskIds.Distinct().ToList();
                    var Tasks = await _taskRepository.GetTasksByIdAsync(requestedIds, userId);
                    if (Tasks.Count != requestedIds.Count)
                    {
                        throw new ArgumentException(
                            "Some tasks do not exist or do not belong to the user.");
                    }
                    foreach (TaskItem task in Tasks)
                    {
                        if (task.ProjectId != null)
                        {
                            throw new InvalidOperationException("Some tasks are associated with another project");
                        }
                    }
                    newProject.TaskItems = Tasks;
                }
                else { newProject.TaskItems = new List<TaskItem>(); }

                await _projectRepository.AddProjectAsync(newProject);
            return newProject;
        }

        public async Task<bool> DeleteProjectAsync(int id, string userId)
        {
            if (await _projectRepository.HasTasksAsync(id, userId))
            {
                throw new InvalidOperationException(
                    "Cannot delete a project with associated tasks.");
            }

            return await _projectRepository.DeleteProjectAsync(id, userId);
        }

        public async Task<List<Project>> GetAllProjectsAsync(string userId)
        {
            return await _projectRepository.GetAllProjectsAsync(userId);
        }

        public async Task<(List<Project> Projects, int TotalCount)> GetprojectsPagedAsync(string userId, int pageNumber, int pageSize)
        {
            if (pageNumber <= 0 || pageSize <= 0 || pageSize > 50)
                throw new ArgumentException("Page number and page size must be greater than zero.");


            var projects = await _projectRepository.GetprojectsPagedAsync(userId, pageNumber, pageSize);

            var totalCount = await _projectRepository.GetTotalProjectsAsync(userId);

            return (projects, totalCount);
        }

        public async Task<Project?> GetProjectAsync(int id, string userId)
        {
            return await _projectRepository.GetProjectAsync(id, userId);
        
        }


        public async Task<(Project?, int TotalCount)> GetProjectPagedAsync(int id, string userId, int pageNumber, int pageSize)
        {
            if (pageNumber <= 0 || pageSize <= 0 || pageSize > 50)
                throw new ArgumentException("Page number and page size must be greater than zero.");
            var totalCount = await _taskRepository.GetTotalTaskAsync(userId, id);
            var project = await _projectRepository.GetProjectPagedAsync(id, userId, false, pageNumber, pageSize);
            return (project, totalCount);
        }

        public async Task<bool> UpdateProjectAsync(int id, string name, string description, List<int>? taskIds, string userId)
        {
                if (id <= 0) throw new ArgumentException("Invalid project ID.");

                if (string.IsNullOrWhiteSpace(description))
                {
                    throw new ArgumentException("The description cannot be empty");
                }
                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new ArgumentException("The name cannot be empty");
                }
                var existendProject = await _projectRepository.GetProjectAsync(id, userId, true);

                if (existendProject == null) return false;

                existendProject.Name = name;
                existendProject.Description = description;

                if (taskIds != null)
                {

                    var requestedIds = taskIds.Distinct().ToList();
                    if(taskIds.Any(id => id <= 0))
                    {
                        throw new ArgumentException("Invalid task IDs.");
                    }

                    var newTasks = await _taskRepository.GetTasksByIdAsync(requestedIds, userId);
                    if (newTasks.Count != requestedIds.Count)
                    {
                        throw new ArgumentException(
                            "Some tasks do not exist or do not belong to the user.");
                    }


                foreach (TaskItem task in newTasks)
                    {
                        if (task.ProjectId != null && task.ProjectId != id)
                        {
                            throw new InvalidOperationException("Some tasks are associated with another project");
                        }
                    }

                var requestedIdSet = requestedIds.ToHashSet();


                    var tasksToRemove = existendProject.TaskItems
                    .Where(t => !requestedIdSet.Contains(t.Id))
                    .ToList();

                    foreach (var task in tasksToRemove)
                    {
                        existendProject.TaskItems.Remove(task);
                    }
                    var existingTaskIds = existendProject.TaskItems.Select(t => t.Id).ToHashSet();

                    var tasksToAdd = newTasks.Where(t => !existingTaskIds.Contains(t.Id)).ToList();

                    foreach (var task in tasksToAdd)
                    {
                        existendProject.TaskItems.Add(task);
                    }


                }
                    await _projectRepository.SaveChangesAsync();
                    return true;
        }
    }
}
