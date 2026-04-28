using SecureTaskDashboard.API.DTOs;

namespace SecureTaskDashboard.API.Services
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request, string ipAddress);
        Task<string> GenerateJwtToken(int userId, string username, string role);
        Task<string> GenerateRefreshToken();
        Task<bool> ValidateRefreshToken(string refreshToken);
    }
}
