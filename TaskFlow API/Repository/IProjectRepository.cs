using TaskFlow_API.Models;

namespace TaskFlow_API.Repository
{
    public interface IProjectRepository
    {
        Task<List<Project>> GetAllProjectsAsync(string userId);
        Task<List<Project>> GetprojectsPagedAsync(string userId, int pageNumber = 1, int pageSize = 5);
        Task<Project?> GetProjectAsync(int id, string userId, bool tracking = false);
        Task<Project?> GetProjectPagedAsync(int id, string userId, bool tracking = false, int pageNumber = 1, int pageSize = 5);
        Task AddProjectAsync(Project project);
       // Task<bool> UpdateProjectAsync(Project project);
        Task<bool> DeleteProjectAsync(int id, string userId);
        Task<bool> HasTasksAsync(int projectId, string userId);
        Task<bool> ExistsForUserAsync(int id, string userId);
        Task<int> GetTotalProjectsAsync(string userId);
        Task SaveChangesAsync();
    }
}
