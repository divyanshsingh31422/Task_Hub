using SecureTaskDashboard.API.DTOs;
using SecureTaskDashboard.API.Models;
using SecureTaskDashboard.API.Repositories;
using Serilog;

namespace SecureTaskDashboard.API.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<TaskDto> CreateTaskAsync(TaskCreateRequest request, int userId)
        {
            var task = new SecureTaskDashboard.API.Models.Task
            {
                Title = request.Title,
                Description = request.Description,
                Priority = request.Priority,
                Status = SecureTaskDashboard.API.Models.TaskStatus.Pending,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            var createdTask = await _taskRepository.CreateAsync(task);
            
            Log.Information("Task created: {TaskTitle} (ID: {TaskId}) for User: {UserId}", createdTask.Title, createdTask.Id, userId);

            return MapToTaskDto(createdTask);
        }

        public async Task<TaskDto> UpdateTaskAsync(int taskId, TaskUpdateRequest request, int userId)
        {
            var task = await _taskRepository.GetByIdAsync(taskId);
            if (task == null || task.UserId != userId)
            {
                throw new InvalidOperationException("Task not found or access denied");
            }

            if (request.Title != null) task.Title = request.Title;
            if (request.Description != null) task.Description = request.Description;
            if (request.Status.HasValue) 
            {
                var oldStatus = task.Status;
                task.Status = request.Status.Value;
                
                // Handle status transitions
                if (request.Status.Value == SecureTaskDashboard.API.Models.TaskStatus.InProgress && oldStatus != SecureTaskDashboard.API.Models.TaskStatus.InProgress)
                {
                    task.StartedAt = DateTime.UtcNow;
                    Log.Information("Task started: {TaskTitle} (ID: {TaskId})", task.Title, task.Id);
                }
                else if (request.Status.Value == SecureTaskDashboard.API.Models.TaskStatus.Completed && oldStatus != SecureTaskDashboard.API.Models.TaskStatus.Completed)
                {
                    task.CompletedAt = DateTime.UtcNow;
                    if (task.StartedAt.HasValue)
                    {
                        task.Duration = task.CompletedAt.Value - task.StartedAt.Value;
                    }
                    Log.Information("Task completed: {TaskTitle} (ID: {TaskId}) in {Duration}", task.Title, task.Id, task.Duration);
                }
            }
            if (request.Priority.HasValue) task.Priority = request.Priority.Value;

            var updatedTask = await _taskRepository.UpdateAsync(task);
            return MapToTaskDto(updatedTask);
        }

        public async Task<bool> DeleteTaskAsync(int taskId, int userId)
        {
            var result = await _taskRepository.DeleteAsync(taskId, userId);
            if (result)
            {
                Log.Information("Task deleted: ID: {TaskId} by User: {UserId}", taskId, userId);
            }
            return result;
        }

        public async Task<TaskDto?> GetTaskByIdAsync(int taskId, int userId)
        {
            var task = await _taskRepository.GetByIdAsync(taskId);
            if (task == null || task.UserId != userId)
            {
                return null;
            }

            return MapToTaskDto(task);
        }

        public async Task<IEnumerable<TaskDto>> GetUserTasksAsync(int userId)
        {
            var tasks = await _taskRepository.GetByUserIdAsync(userId);
            return tasks.Select(MapToTaskDto);
        }

        public async Task<TaskDto> StartTaskAsync(int taskId, int userId)
        {
            return await UpdateTaskAsync(taskId, new TaskUpdateRequest { Status = SecureTaskDashboard.API.Models.TaskStatus.InProgress }, userId);
        }

        public async Task<TaskDto> CompleteTaskAsync(int taskId, int userId)
        {
            return await UpdateTaskAsync(taskId, new TaskUpdateRequest { Status = SecureTaskDashboard.API.Models.TaskStatus.Completed }, userId);
        }

        private static TaskDto MapToTaskDto(SecureTaskDashboard.API.Models.Task task)
        {
            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                Priority = task.Priority,
                CreatedAt = task.CreatedAt,
                StartedAt = task.StartedAt,
                CompletedAt = task.CompletedAt,
                Duration = task.Duration,
                UserId = task.UserId
            };
        }
    }
}
