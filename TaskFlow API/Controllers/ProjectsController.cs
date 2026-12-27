using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskFlow_API.DTOs;
using TaskFlow_API.Services;

namespace TaskFlow_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProjectsController(IProjectService projectService) : BaseApiController
    {
        private readonly IProjectService _projectService = projectService;


        [HttpGet]
        public async Task<IActionResult> GetAllProjectAsync()
        {
            if (CurrentUserId == null) return Unauthorized();

            var projects = await _projectService.GetAllProjectsAsync(CurrentUserId);

            var projectResponses = projects.Select(p => new ProjectResponse(
                p.ProjectId,
                p.Name,
                p.Description,
                p.TaskItems.Select(t => new TaskResponse(
                    t.Id,
                    t.Title,
                    t.Description,
                    t.IsCompleted,
                    t.ProjectId
                )).ToList()
            )).ToList();


            return Ok(projectResponses);
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetAllProjectPagedAsync([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 5)
        {
            if (CurrentUserId == null) return Unauthorized();
            try 
            { 

            var (projects, totalCount) = await _projectService.GetprojectsPagedAsync(CurrentUserId, pageNumber, pageSize);

            var projectResponses = projects.Select(p => new ProjectResponse(
                p.ProjectId,
                p.Name,
                p.Description,
                p.TaskItems.Select(t => new TaskResponse(
                    t.Id,
                    t.Title,
                    t.Description,
                    t.IsCompleted,
                    t.ProjectId
                )).ToList()
            )).ToList();

            var pagedResult = new PageResult<ProjectResponse>
            {
                Items = projectResponses,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };  
            return Ok(pagedResult);

            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }   
        }



        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProjectAsync(int id)
        {
            try
            {
                if (CurrentUserId == null) return Unauthorized();
                var project = await _projectService.GetProjectAsync(id, CurrentUserId);
                if (project == null)
                {
                    return NotFound(new { message = "Project not found" });
                }

                var projectResponse = new ProjectResponse(
                    project.ProjectId,
                    project.Name,
                    project.Description,
                    project.TaskItems.Select(t => new TaskResponse(
                        t.Id,
                        t.Title,
                        t.Description,
                        t.IsCompleted,
                        t.ProjectId
                    )).ToList()
                );
                return Ok(projectResponse);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpGet("{id:int}/paged")]
        public async Task<IActionResult> GetProjectPagedAsync(int id, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 5)
        {
            try
            {
                if (CurrentUserId == null) return Unauthorized();
                var (project, totalCount) = await _projectService.GetProjectPagedAsync(id, CurrentUserId, pageNumber, pageSize);
                if (project == null)
                {
                    return NotFound(new { message = "Project not found" });
                }

                var projectResponse = new ProjectResponse(
                    project.ProjectId,
                    project.Name,
                    project.Description,
                    project.TaskItems.Select(t => new TaskResponse(
                        t.Id,
                        t.Title,
                        t.Description,
                        t.IsCompleted,
                        t.ProjectId
                    )).ToList()
                );

                var pagedResult = new PageResult<ProjectResponse>
                {
                    Items = new List<ProjectResponse> { projectResponse },
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };

                return Ok(pagedResult);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddProjectAsync(CreateProjectRequest createProjectRequest)
        {
            try
            {
                if (CurrentUserId == null) return Unauthorized();
                // Create a ProjectResponse to return
                var project = await _projectService.AddProject(createProjectRequest.Name, 
                    createProjectRequest.Description,
                    createProjectRequest.TaskItems, 
                    CurrentUserId);

                var projectResponse = new ProjectResponse(
                    project.ProjectId,
                    project.Name,
                    project.Description,
                    project.TaskItems.Select(t => new TaskResponse(
                        t.Id,
                        t.Title,
                        t.Description,
                        t.IsCompleted,
                        t.ProjectId
                    )).ToList()
                );

                return CreatedAtAction("GetProject", new { id = projectResponse.ProjectId }, projectResponse);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }


        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProjectAync(int id, [FromBody] UpdateProjectRequest updateProjectRequest)
        {
            try
            {
                if (CurrentUserId == null) return Unauthorized();
                if (await _projectService.UpdateProjectAsync(id, 
                 updateProjectRequest.Name, 
                 updateProjectRequest.Description, 
                 updateProjectRequest.TaskItems, 
                 CurrentUserId))    
                    return NoContent();
                
              else
                    return NotFound(new { message = "Project not found." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }

        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            try
            {
                if (CurrentUserId == null) return Unauthorized();
                if (await _projectService.DeleteProjectAsync(id, CurrentUserId)) return NoContent();
                return NotFound();
            }catch(InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
              
        }

        //[HttpGet("me")]
        //public IActionResult GetCurrentUser()
        //{
        //    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        //    var userName = User.Identity?.Name;

        //    return Ok(new
        //    {
        //        UserId = userId,
        //        UserName = userName
        //    });
        //}
    }
}
