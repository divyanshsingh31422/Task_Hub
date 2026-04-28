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
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
        {
            try
            {
                var result = await _authService.RegisterAsync(request);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                Log.Warning("Registration failed: {Message}", ex.Message);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Registration error occurred");
                return StatusCode(500, new { message = "Registration failed. Please try again." });
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
        {
            try
            {
                var clientIp = GetClientIpAddress();
                var result = await _authService.LoginAsync(request, clientIp);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                Log.Warning("Login failed: {Message}", ex.Message);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Login error occurred");
                return StatusCode(500, new { message = "Login failed. Please try again." });
            }
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            try
            {
                var isValid = await _authService.ValidateRefreshToken(request.RefreshToken);
                if (!isValid)
                {
                    return Unauthorized(new { message = "Invalid refresh token" });
                }

                // In a real implementation, you would extract user info from the refresh token
                // For simplicity, we'll just return a success message
                return Ok(new { message = "Token refreshed successfully" });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Token refresh error occurred");
                return StatusCode(500, new { message = "Token refresh failed. Please try again." });
            }
        }

        [HttpGet("me")]
        [Authorize]
        public ActionResult<UserDto> GetCurrentUser()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var username = User.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;
                var role = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

                var userDto = new UserDto
                {
                    Id = userId,
                    Username = username,
                    Email = User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty,
                    Role = role,
                    CreatedAt = DateTime.UtcNow, // This would come from database in real implementation
                    LastLoginAt = DateTime.UtcNow
                };

                return Ok(userDto);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error getting current user");
                return StatusCode(500, new { message = "Failed to get user information" });
            }
        }

        private string GetClientIpAddress()
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            
            if (Request.Headers.ContainsKey("X-Forwarded-For"))
            {
                ipAddress = Request.Headers["X-Forwarded-For"].FirstOrDefault()?.Split(',')[0].Trim();
            }
            
            return ipAddress ?? "unknown";
        }
    }

    public class RefreshTokenRequest
    {
        public string RefreshToken { get; set; } = string.Empty;
    }
}
