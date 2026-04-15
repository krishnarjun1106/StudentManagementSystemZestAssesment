using StudentManagementSystemZest.DTOs;

namespace StudentManagementSystemZest.Services.Interfaces
{
    public interface IAuthService
    {
       

        // Takes the DTO, validates the password against the database, and generates a JWT token
        Task<string> LoginAsync(UserLoginDto request);
    }
}
