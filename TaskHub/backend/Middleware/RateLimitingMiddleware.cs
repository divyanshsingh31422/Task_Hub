using System.Collections.Concurrent;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Serilog;

namespace SecureTaskDashboard.API.Middleware
{
    public class RateLimitingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private static readonly ConcurrentDictionary<string, List<DateTime>> _loginAttempts = new();

        public RateLimitingMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Only apply rate limiting to login endpoint
            if (context.Request.Path.StartsWithSegments("/api/auth/login"))
            {
                var clientIp = GetClientIpAddress(context);
                var maxAttempts = _configuration.GetValue<int>("RateLimiting:LoginAttemptsPerMinute", 5);
                
                if (IsRateLimited(clientIp, maxAttempts))
                {
                    Log.Warning("Rate limit exceeded for IP: {IP} on login endpoint", clientIp);
                    
                    context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    await context.Response.WriteAsync("Too many login attempts. Please try again later.");
                    return;
                }

                // Record this attempt
                RecordLoginAttempt(clientIp);
            }

            await _next(context);
        }

        private string GetClientIpAddress(HttpContext context)
        {
            var ipAddress = context.Connection.RemoteIpAddress?.ToString();
            
            // Check for forwarded headers (common in production environments)
            if (context.Request.Headers.ContainsKey("X-Forwarded-For"))
            {
                ipAddress = context.Request.Headers["X-Forwarded-For"].FirstOrDefault()?.Split(',')[0].Trim();
            }
            
            return ipAddress ?? "unknown";
        }

        private bool IsRateLimited(string clientIp, int maxAttempts)
        {
            if (!_loginAttempts.TryGetValue(clientIp, out var attempts))
            {
                return false;
            }

            // Remove attempts older than 1 minute
            var cutoffTime = DateTime.UtcNow.AddMinutes(-1);
            attempts.RemoveAll(attempt => attempt < cutoffTime);

            return attempts.Count >= maxAttempts;
        }

        private void RecordLoginAttempt(string clientIp)
        {
            var attempts = _loginAttempts.GetOrAdd(clientIp, _ => new List<DateTime>());
            attempts.Add(DateTime.UtcNow);

            // Clean up old entries periodically
            if (attempts.Count > 100)
            {
                var cutoffTime = DateTime.UtcNow.AddMinutes(-5);
                attempts.RemoveAll(attempt => attempt < cutoffTime);
            }
        }
    }
}
