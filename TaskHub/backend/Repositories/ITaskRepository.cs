using SecureTaskDashboard.API.Models;

namespace SecureTaskDashboard.API.Repositories
{
    public interface ITaskRepository
    {
        System.Threading.Tasks.Task<SecureTaskDashboard.API.Models.Task?> GetByIdAsync(int id);
        System.Threading.Tasks.Task<IEnumerable<SecureTaskDashboard.API.Models.Task>> GetByUserIdAsync(int userId);
        System.Threading.Tasks.Task<IEnumerable<SecureTaskDashboard.API.Models.Task>> GetByStatusAsync(int userId, SecureTaskDashboard.API.Models.TaskStatus status);
        System.Threading.Tasks.Task<IEnumerable<SecureTaskDashboard.API.Models.Task>> GetByDateRangeAsync(int userId, DateTime startDate, DateTime endDate);
        System.Threading.Tasks.Task<SecureTaskDashboard.API.Models.Task> CreateAsync(SecureTaskDashboard.API.Models.Task task);
        System.Threading.Tasks.Task<SecureTaskDashboard.API.Models.Task> UpdateAsync(SecureTaskDashboard.API.Models.Task task);
        System.Threading.Tasks.Task<bool> DeleteAsync(int id, int userId);
        System.Threading.Tasks.Task<int> GetCompletedTasksCountAsync(int userId, DateTime? startDate = null, DateTime? endDate = null);
        System.Threading.Tasks.Task<int> GetActiveTasksCountAsync(int userId);
    }
}
