using SecureTaskDashboard.API.DTOs;

namespace SecureTaskDashboard.API.Services
{
    public interface IAnalyticsService
    {
        Task<AnalyticsDto> GetUserAnalyticsAsync(int userId);
    }
}
