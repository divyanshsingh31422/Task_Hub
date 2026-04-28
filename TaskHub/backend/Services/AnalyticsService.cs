using SecureTaskDashboard.API.DTOs;
using SecureTaskDashboard.API.Models;
using SecureTaskDashboard.API.Repositories;
using Serilog;

namespace SecureTaskDashboard.API.Services
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly ITaskRepository _taskRepository;

        public AnalyticsService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<AnalyticsDto> GetUserAnalyticsAsync(int userId)
        {
            Log.Information("Generating analytics for User: {UserId}", userId);

            var today = DateTime.Today;
            var weekStart = today.AddDays(-(int)today.DayOfWeek);
            var weekEnd = weekStart.AddDays(7);

            // Get tasks for different time periods
            var completedTodayCount = await _taskRepository.GetCompletedTasksCountAsync(userId, today, today.AddDays(1));
            var activeTasksCount = await _taskRepository.GetActiveTasksCountAsync(userId);
            var weeklyTasks = await _taskRepository.GetByDateRangeAsync(userId, weekStart, weekEnd);
            var completedTasks = weeklyTasks.Where(t => t.Status == SecureTaskDashboard.API.Models.TaskStatus.Completed && t.CompletedAt.HasValue).ToList();

            // Calculate weekly productivity
            var weeklyProductivity = CalculateWeeklyProductivity(completedTasks);

            // Find most productive day
            var mostProductiveDay = FindMostProductiveDay(completedTasks);

            // Calculate completion trends
            var completionTrends = CalculateCompletionTrends(userId);

            return new AnalyticsDto
            {
                TasksCompletedToday = completedTodayCount,
                TotalActiveTasks = activeTasksCount,
                WeeklyProductivity = weeklyProductivity,
                MostProductiveDay = mostProductiveDay,
                CompletionTrends = completionTrends
            };
        }

        private WeeklyProductivityData CalculateWeeklyProductivity(List<SecureTaskDashboard.API.Models.Task> completedTasks)
        {
            var dayNames = new[] { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
            var weeklyData = new WeeklyProductivityData();

            for (int i = 0; i < 7; i++)
            {
                var dayDate = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + i);
                var dayTasks = completedTasks.Where(t => t.CompletedAt.HasValue && 
                                                        t.CompletedAt.Value.Date == dayDate.Date).ToList();

                weeklyData.Days.Add(new DayProductivity
                {
                    DayName = dayNames[i],
                    TasksCompleted = dayTasks.Count,
                    TotalTimeSpent = TimeSpan.FromTicks(dayTasks.Sum(t => t.Duration?.Ticks ?? 0))
                });
            }

            return weeklyData;
        }

        private MostProductiveDay FindMostProductiveDay(List<SecureTaskDashboard.API.Models.Task> completedTasks)
        {
            if (!completedTasks.Any())
            {
                return new MostProductiveDay
                {
                    DayName = "No data",
                    TasksCompleted = 0,
                    AverageCompletionTime = 0
                };
            }

            var dayGroups = completedTasks
                .Where(t => t.CompletedAt.HasValue)
                .GroupBy(t => t.CompletedAt!.Value.DayOfWeek)
                .Select(g => new
                {
                    DayOfWeek = g.Key,
                    TasksCompleted = g.Count(),
                    AverageTime = g.Average(t => t.Duration?.TotalMinutes ?? 0)
                })
                .OrderByDescending(g => g.TasksCompleted)
                .FirstOrDefault();

            var dayNames = new Dictionary<DayOfWeek, string>
            {
                { DayOfWeek.Sunday, "Sunday" },
                { DayOfWeek.Monday, "Monday" },
                { DayOfWeek.Tuesday, "Tuesday" },
                { DayOfWeek.Wednesday, "Wednesday" },
                { DayOfWeek.Thursday, "Thursday" },
                { DayOfWeek.Friday, "Friday" },
                { DayOfWeek.Saturday, "Saturday" }
            };

            return new MostProductiveDay
            {
                DayName = dayNames.GetValueOrDefault(dayGroups?.DayOfWeek ?? DayOfWeek.Monday, "Unknown"),
                TasksCompleted = dayGroups?.TasksCompleted ?? 0,
                AverageCompletionTime = dayGroups?.AverageTime ?? 0
            };
        }

        private List<TaskCompletionTrend> CalculateCompletionTrends(int userId)
        {
            var trends = new List<TaskCompletionTrend>();
            var today = DateTime.Today;

            // Calculate trends for the last 7 days
            for (int i = 6; i >= 0; i--)
            {
                var date = today.AddDays(-i);
                var dateStart = date;
                var dateEnd = date.AddDays(1);

                // This would need to be implemented in the repository
                // For now, we'll return sample data
                trends.Add(new TaskCompletionTrend
                {
                    Period = date.ToString("MMM dd"),
                    TasksCompleted = i % 3, // Sample data
                    AverageCompletionTime = TimeSpan.FromMinutes(15 + (i * 5)) // Sample data
                });
            }

            return trends;
        }
    }
}
