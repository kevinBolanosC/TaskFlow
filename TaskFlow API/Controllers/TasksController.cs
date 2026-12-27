using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow_API.DTOs;
using TaskFlow_API.Models;
using TaskFlow_API.Services;
namespace TaskFlow_API.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    [Authorize]
    public class TasksController(ITaskService taskService) : BaseApiController
    {
        private readonly ITaskService _taskService = taskService;
        
        [HttpGet]
        public async Task<IActionResult> GetTasks()
        {

            if (CurrentUserId == null) return Unauthorized();
            var Tasks = await _taskService.GetAllTasks(CurrentUserId);
            var taskResponses = Tasks.Select(t => new TaskResponse(
                t.Id,
                t.Title,
                t.Description,
                t.IsCompleted,
                t.ProjectId
            )).ToList();
            return Ok(taskResponses);
        }


        [HttpGet("paged")]
        public async Task<IActionResult> GetTasksPaged( [FromQuery]  int pageNumber = 1, [FromQuery] int pageSize = 5, [FromQuery] int? projectId = null)
        {

            if (CurrentUserId == null) return Unauthorized();

            try
            {

            var (tasks, totalCount) = await _taskService.GetTasksPaged(CurrentUserId, pageNumber, pageSize, projectId);
            var taskResponses = tasks.Select(t => new TaskResponse(
                t.Id,
                t.Title,
                t.Description,
                t.IsCompleted,
                t.ProjectId
            )).ToList();

            var pagedResult = new PageResult<TaskResponse>
            {
                Items = taskResponses,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            return Ok(pagedResult);
            }
            catch(ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }



        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetTask(int id)
        {
            if (CurrentUserId == null) return Unauthorized();
            var task = await taskService.GetTaskById(id, CurrentUserId);
            if (task == null)
            {
                return NotFound(new { message = "Task not found" });
            }

            var taskResponse = new TaskResponse(
                task.Id,
                task.Title,
                task.Description,
                task.IsCompleted,
                task.ProjectId
            );
            return Ok(taskResponse);
        }

        [HttpPost]
        public async Task<IActionResult> AddTask(CreateTaskRequest taskRequest)
        {
            try
            {
                if (CurrentUserId == null) return Unauthorized();
              //  var task = new TaskItem(taskRequest.Title, taskRequest.Description, false, CurrentUserId);
              var task = await _taskService.AddTask(taskRequest.Title, taskRequest.Description, taskRequest.ProjectId, CurrentUserId);

                var taskResponse = new TaskResponse(
                    task.Id,
                    task.Title,
                    task.Description,
                    task.IsCompleted,
                    task.ProjectId
                );

                return CreatedAtAction(nameof(GetTask), new { id = taskResponse.Id }, taskResponse);
            }
            catch (ArgumentException ex)
            {
                return BadRequest($"No se logro ingresar la tarea, {ex.Message}");
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateTask( int id, [FromBody] UpdateTaskRequest taskRequest)
        {

            try
            {
                if (CurrentUserId == null) return Unauthorized();
                bool updated = await _taskService.UpdateTask(id, 
                    taskRequest.Title, 
                    taskRequest.Description, 
                    taskRequest.IsCompleted, 
                    CurrentUserId);

                if (!updated)
                {
                    return NotFound(new { message = "Task not found" });
                }
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            if (CurrentUserId == null) return Unauthorized();
            if (!await _taskService.DeleteTask(id, CurrentUserId))
            {
                return NotFound();
            }

            return NoContent();

        }
    }
}