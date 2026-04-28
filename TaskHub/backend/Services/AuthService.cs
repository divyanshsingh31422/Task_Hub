using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using SecureTaskDashboard.API.DTOs;
using SecureTaskDashboard.API.Models;
using SecureTaskDashboard.API.Repositories;
using Serilog;

namespace SecureTaskDashboard.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public AuthService(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            // Check if user already exists
            var existingUser = await _userRepository.ExistsAsync(request.Username, request.Email);
            if (existingUser)
            {
                Log.Warning("Registration attempt with existing username/email: {Username}/{Email}", request.Username, request.Email);
                throw new InvalidOperationException("Username or email already exists");
            }

            // Create new user
            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = "User",
                CreatedAt = DateTime.UtcNow
            };

            var createdUser = await _userRepository.CreateAsync(user);
            
            Log.Information("New user registered: {Username} (ID: {UserId})", createdUser.Username, createdUser.Id);

            // Generate tokens
            var token = await GenerateJwtToken(createdUser.Id, createdUser.Username, createdUser.Role);
            var refreshToken = await GenerateRefreshToken();

            return new AuthResponse
            {
                Token = token,
                RefreshToken = refreshToken,
                Expiration = DateTime.UtcNow.AddMinutes(_configuration.GetValue<int>("JwtSettings:ExpiryMinutes", 60)),
                User = new UserDto
                {
                    Id = createdUser.Id,
                    Username = createdUser.Username,
                    Email = createdUser.Email,
                    Role = createdUser.Role,
                    CreatedAt = createdUser.CreatedAt,
                    LastLoginAt = createdUser.LastLoginAt
                }
            };
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request, string ipAddress)
        {
            // Find user
            var user = await _userRepository.GetByUsernameAsync(request.Username);
            if (user == null)
            {
                Log.Warning("Login attempt with non-existent username: {Username} from IP: {IP}", request.Username, ipAddress);
                throw new InvalidOperationException("Invalid credentials");
            }

            // Verify password
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                Log.Warning("Failed login attempt for user: {Username} from IP: {IP}", request.Username, ipAddress);
                throw new InvalidOperationException("Invalid credentials");
            }

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);

            Log.Information("User logged in successfully: {Username} (ID: {UserId}) from IP: {IP}", user.Username, user.Id, ipAddress);

            // Generate tokens
            var token = await GenerateJwtToken(user.Id, user.Username, user.Role);
            var refreshToken = await GenerateRefreshToken();

            return new AuthResponse
            {
                Token = token,
                RefreshToken = refreshToken,
                Expiration = DateTime.UtcNow.AddMinutes(_configuration.GetValue<int>("JwtSettings:ExpiryMinutes", 60)),
                User = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Role = user.Role,
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt
                }
            };
        }

        public System.Threading.Tasks.Task<string> GenerateJwtToken(int userId, string username, string role)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT Secret Key not configured");
            var key = Encoding.UTF8.GetBytes(secretKey);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(jwtSettings.GetValue<int>("ExpiryMinutes", 60)),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return System.Threading.Tasks.Task.FromResult(tokenHandler.WriteToken(token));
        }

        public System.Threading.Tasks.Task<string> GenerateRefreshToken()
        {
            return System.Threading.Tasks.Task.FromResult(Guid.NewGuid().ToString() + "-" + Guid.NewGuid().ToString());
        }

        public Task<bool> ValidateRefreshToken(string refreshToken)
        {
            // In a real implementation, you would store refresh tokens in the database
            // For simplicity, we'll just validate the format
            return System.Threading.Tasks.Task.FromResult(!string.IsNullOrEmpty(refreshToken) && refreshToken.Contains('-'));
        }
    }
}
