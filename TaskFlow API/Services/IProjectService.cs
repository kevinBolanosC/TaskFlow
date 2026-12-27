using TaskFlow_API.Models;

namespace TaskFlow_API.Services
{
    public interface IProjectService
    {

        Task<Project?> AddProject(string name, string description, List<int>? taskIds, string userId);
        Task<(List<Project> Projects, int TotalCount)>  GetprojectsPagedAsync(string userId, int pageNumber = 1, int pageSize = 5);
        Task<Project?> GetProjectAsync(int id, string userId);
        Task<(Project?, int TotalCount)> GetProjectPagedAsync(int id, string userId, int pageNumber = 1, int pageSize = 5);
        Task<List<Project>> GetAllProjectsAsync(string userId);
        Task<bool> DeleteProjectAsync(int id, string userId);
        Task<bool> UpdateProjectAsync(int id, string name, string description, List<int>? taskIds, string userId);
    }
}
