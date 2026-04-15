using Microsoft.IdentityModel.Tokens;
using StudentManagementSystemZest.DTOs;
using StudentManagementSystemZest.Models;
using StudentManagementSystemZest.Repositories.Interfaces;
using StudentManagementSystemZest.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudentManagementSystemZest.Services
{
    public class AuthService:IAuthService
    {
        private readonly IAuthRepository _authRepo;
        private readonly IConfiguration _config;
        private readonly ILogger<AuthService> _logger;

        public AuthService(IAuthRepository authRepo, IConfiguration config, ILogger<AuthService> logger)
        {
            _authRepo = authRepo;
            _config = config;
            _logger = logger;
        }

      

        public async Task<string> LoginAsync(UserLoginDto request)
        {
            // 1. Get the user from the database
            var user = await _authRepo.GetUserByUsernameAsync(request.Username);

            // 2. Simple check: Does user exist, and does the password exactly match?
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                _logger.LogWarning($"Authentication failed for user: {request.Username}");
                throw new UnauthorizedAccessException("Invalid username or password.");
            }

            _logger.LogInformation($"User {request.Username} successfully authenticated.");
            
            // 3. Generate and return the JWT token
            return GenerateJwtToken(user);
        }

        // This is the exact same token logic you had in your demo, 
        // just moved here to keep the Controller clean!
        private string GenerateJwtToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username)
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
