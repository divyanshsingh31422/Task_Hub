using System.ComponentModel.DataAnnotations;
using TaskHub.API.Models;

namespace TaskHub.API.DTOs
{
    public class TaskCreateRequest
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [MaxLength(1000)]
        public string? Description { get; set; }
        
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    }

    public class TaskUpdateRequest
    {
        [MaxLength(200)]
        public string? Title { get; set; }
        
        [MaxLength(1000)]
        public string? Description { get; set; }
        
        public SecureTaskDashboard.API.Models.TaskStatus? Status { get; set; }
        
        public TaskPriority? Priority { get; set; }
    }

    public class TaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public SecureTaskDashboard.API.Models.TaskStatus Status { get; set; }
        public TaskPriority Priority { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public TimeSpan? Duration { get; set; }
        public int UserId { get; set; }
    }

    public class AnalyticsDto
    {
        public int TasksCompletedToday { get; set; }
        public int TotalActiveTasks { get; set; }
        public WeeklyProductivityData WeeklyProductivity { get; set; } = null!;
        public MostProductiveDay MostProductiveDay { get; set; } = null!;
        public List<TaskCompletionTrend> CompletionTrends { get; set; } = new();
    }

    public class WeeklyProductivityData
    {
        public List<DayProductivity> Days { get; set; } = new();
    }

    public class DayProductivity
    {
        public string DayName { get; set; } = string.Empty;
        public int TasksCompleted { get; set; }
        public TimeSpan TotalTimeSpent { get; set; }
    }

    public class MostProductiveDay
    {
        public string DayName { get; set; } = string.Empty;
        public int TasksCompleted { get; set; }
        public double AverageCompletionTime { get; set; }
    }

    public class TaskCompletionTrend
    {
        public string Period { get; set; } = string.Empty;
        public int TasksCompleted { get; set; }
        public TimeSpan AverageCompletionTime { get; set; }
    }
}
