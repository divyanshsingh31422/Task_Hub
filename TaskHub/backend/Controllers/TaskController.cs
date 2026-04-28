using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskHub.API.DTOs;
using TaskHub.API.Services;
using System.Security.Claims;
using Serilog;

namespace TaskHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpPost]
        public async Task<ActionResult<TaskDto>> CreateTask([FromBody] TaskCreateRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _taskService.CreateTaskAsync(request, userId);
                return CreatedAtAction(nameof(GetTask), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error creating task");
                return StatusCode(500, new { message = "Failed to create task" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskDto>> GetTask(int id)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _taskService.GetTaskByIdAsync(id, userId);
                
                if (result == null)
                {
                    return NotFound(new { message = "Task not found" });
                }
                
                return Ok(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error getting task {TaskId}", id);
                return StatusCode(500, new { message = "Failed to get task" });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskDto>>> GetUserTasks()
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _taskService.GetUserTasksAsync(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error getting user tasks");
                return StatusCode(500, new { message = "Failed to get tasks" });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TaskDto>> UpdateTask(int id, [FromBody] TaskUpdateRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _taskService.UpdateTaskAsync(id, request, userId);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                Log.Warning("Task update failed: {Message}", ex.Message);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error updating task {TaskId}", id);
                return StatusCode(500, new { message = "Failed to update task" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _taskService.DeleteTaskAsync(id, userId);
                
                if (!result)
                {
                    return NotFound(new { message = "Task not found" });
                }
                
                return NoContent();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error deleting task {TaskId}", id);
                return StatusCode(500, new { message = "Failed to delete task" });
            }
        }

        [HttpPost("{id}/start")]
        public async Task<ActionResult<TaskDto>> StartTask(int id)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _taskService.StartTaskAsync(id, userId);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                Log.Warning("Task start failed: {Message}", ex.Message);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error starting task {TaskId}", id);
                return StatusCode(500, new { message = "Failed to start task" });
            }
        }

        [HttpPost("{id}/complete")]
        public async Task<ActionResult<TaskDto>> CompleteTask(int id)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _taskService.CompleteTaskAsync(id, userId);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                Log.Warning("Task completion failed: {Message}", ex.Message);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error completing task {TaskId}", id);
                return StatusCode(500, new { message = "Failed to complete task" });
            }
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                throw new UnauthorizedAccessException("User ID not found in token");
            }
            
            return int.Parse(userIdClaim.Value);
        }
    }
}
