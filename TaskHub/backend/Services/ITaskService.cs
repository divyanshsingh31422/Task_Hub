using SecureTaskDashboard.API.DTOs;
using SecureTaskDashboard.API.Models;

namespace SecureTaskDashboard.API.Services
{
    public interface ITaskService
    {
        Task<TaskDto> CreateTaskAsync(TaskCreateRequest request, int userId);
        Task<TaskDto> UpdateTaskAsync(int taskId, TaskUpdateRequest request, int userId);
        Task<bool> DeleteTaskAsync(int taskId, int userId);
        Task<TaskDto?> GetTaskByIdAsync(int taskId, int userId);
        Task<IEnumerable<TaskDto>> GetUserTasksAsync(int userId);
        Task<TaskDto> StartTaskAsync(int taskId, int userId);
        Task<TaskDto> CompleteTaskAsync(int taskId, int userId);
    }
}
