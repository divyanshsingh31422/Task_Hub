using Microsoft.EntityFrameworkCore;
using SecureTaskDashboard.API.Data;
using SecureTaskDashboard.API.Models;

namespace SecureTaskDashboard.API.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ApplicationDbContext _context;

        public TaskRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<SecureTaskDashboard.API.Models.Task?> GetByIdAsync(int id)
        {
            return await _context.Tasks
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<SecureTaskDashboard.API.Models.Task>> GetByUserIdAsync(int userId)
        {
            return await _context.Tasks
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<SecureTaskDashboard.API.Models.Task>> GetByStatusAsync(int userId, SecureTaskDashboard.API.Models.TaskStatus status)
        {
            return await _context.Tasks
                .Where(t => t.UserId == userId && t.Status == status)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<SecureTaskDashboard.API.Models.Task>> GetByDateRangeAsync(int userId, DateTime startDate, DateTime endDate)
        {
            return await _context.Tasks
                .Where(t => t.UserId == userId && 
                           t.CreatedAt >= startDate && 
                           t.CreatedAt <= endDate)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<SecureTaskDashboard.API.Models.Task> CreateAsync(SecureTaskDashboard.API.Models.Task task)
        {
            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<SecureTaskDashboard.API.Models.Task> UpdateAsync(SecureTaskDashboard.API.Models.Task task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<bool> DeleteAsync(int id, int userId)
        {
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (task == null) return false;

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetCompletedTasksCountAsync(int userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.Tasks.Where(t => t.UserId == userId && t.Status == SecureTaskDashboard.API.Models.TaskStatus.Completed);
            
            if (startDate.HasValue)
                query = query.Where(t => t.CompletedAt >= startDate.Value);
            
            if (endDate.HasValue)
                query = query.Where(t => t.CompletedAt <= endDate.Value);

            return await query.CountAsync();
        }

        public async Task<int> GetActiveTasksCountAsync(int userId)
        {
            return await _context.Tasks
                .CountAsync(t => t.UserId == userId && 
                               (t.Status == SecureTaskDashboard.API.Models.TaskStatus.Pending || t.Status == SecureTaskDashboard.API.Models.TaskStatus.InProgress));
        }
    }
}
