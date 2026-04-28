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
    public class AnalyticsController : ControllerBase
    {
        private readonly IAnalyticsService _analyticsService;

        public AnalyticsController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        [HttpGet("dashboard")]
        public async Task<ActionResult<AnalyticsDto>> GetDashboardAnalytics()
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _analyticsService.GetUserAnalyticsAsync(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error getting dashboard analytics");
                return StatusCode(500, new { message = "Failed to get analytics data" });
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
