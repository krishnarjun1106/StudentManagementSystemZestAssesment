using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystemZest.DTOs;
using StudentManagementSystemZest.Models;
using StudentManagementSystemZest.Repositories.Interfaces;
using StudentManagementSystemZest.Services.Interfaces;

namespace StudentManagementSystemZest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IAuthRepository _authRepo;

        // Temporarily injecting the Repo just to seed the database
        public AuthController(IAuthService authService, IAuthRepository authRepo)
        {
            _authService = authService;
            _authRepo = authRepo;
        }



        
        [HttpPost("register-temp")]
        public async Task<IActionResult> RegisterTemp(UserLoginDto request)
        {
            var user = new User
            {
                Username = request.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };
            await _authRepo.AddUserAsync(user);
            return Ok("User created successfully ");
        }

       

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginDto request)
        {
            // This will check the password and hand you back the JWT Token
            var token = await _authService.LoginAsync(request);
            return Ok(new { token = token });
        }
    }
}
