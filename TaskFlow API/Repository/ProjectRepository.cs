using Microsoft.EntityFrameworkCore;
using TaskFlow_API.Data;
using TaskFlow_API.Models;

namespace TaskFlow_API.Repository
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly TaskFlowDbContext _context;

        public ProjectRepository(TaskFlowDbContext context)
        {
            _context = context;
        }
        public async Task AddProjectAsync(Project project)
        {
             _context.Projects.Add(project);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteProjectAsync(int id, string userId)
        {
            var project = await _context.Projects.FirstOrDefaultAsync(p => p.ProjectId == id && p.UserId == userId);

            if (project == null)
                return false;

            _context.Projects.Remove(project);

            await _context.SaveChangesAsync();

            return true;

        }

        public async Task<Project?> GetProjectAsync(int id, string userId, bool tracking = false)
        {
            if(tracking)
            {
                return await _context.Projects
                .Include(p => p.TaskItems)
                .FirstOrDefaultAsync(p => p.ProjectId == id && p.UserId == userId);
            }
            else
            {
                return await _context.Projects
                .Include(p => p.TaskItems)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProjectId == id && p.UserId == userId);
            }
        }

        public async Task<Project?> GetProjectPagedAsync(int id, string userId, bool tracking = false, int pageNumber = 1, int pageSize = 5)
        {
            if (tracking)
            {
                return await _context.Projects
                .Include(p => p.TaskItems)
                .FirstOrDefaultAsync(p => p.ProjectId == id && p.UserId == userId);
            }
            else
            {
                return await _context.Projects
                .Include(p => p.TaskItems
                .OrderBy(t => t.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize))
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProjectId == id && p.UserId == userId);
            }
        }




        public async Task<List<Project>> GetAllProjectsAsync(string userId)
        {
            return await _context.Projects
                .Include(p => p.TaskItems)
                .AsNoTracking()
                .Where(p => p.UserId == userId)
                .ToListAsync();
        }

        public async Task<List<Project>> GetprojectsPagedAsync(string userId, int pageNumber, int pageSize)
        {
            return await _context.Projects
                .AsNoTracking()
                .Include(p => p.TaskItems)
                .Where(p => p.UserId == userId)
                .OrderBy(p => p.ProjectId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        //public async Task<bool> UpdateProjectAsync(Project project)
        //{
        //    var existingProject = await _context.Projects.FirstOrDefaultAsync(p => p.ProjectId == project.ProjectId && p.UserId == project.UserId);
        //    if(existingProject != null)
        //    {
        //        existingProject.Name = project.Name;
        //        existingProject.Description = project.Description;
        //        existingProject.TaskItems = project.TaskItems;
        //        await _context.SaveChangesAsync();
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}

        public async Task<bool> HasTasksAsync(int projectId, string userId)
        {
            return await _context.Projects
                .AnyAsync(p => p.ProjectId == projectId && p.UserId == userId && p.TaskItems.Any());
        }

        public async Task<Project?> FindTasksByIdAsync(int id, string userId)
        {
            return await _context.Projects
                .Include(p => p.TaskItems)
                .FirstOrDefaultAsync(p => p.ProjectId == id && p.UserId == userId);
        }


        public async Task<bool> ExistsForUserAsync(int id, string userId)
        {
            return await _context.Projects.AnyAsync(p => p.ProjectId == id && p.UserId == userId);
        }

        public async Task<int> GetTotalProjectsAsync(string userId)
        {
            return await _context.Projects.CountAsync(p => p.UserId == userId);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
