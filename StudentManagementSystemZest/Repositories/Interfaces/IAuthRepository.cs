using StudentManagementSystemZest.Models;

namespace StudentManagementSystemZest.Repositories.Interfaces
{
    public interface IAuthRepository
    {
        // Fetches a user from the database using their username
        Task<User?> GetUserByUsernameAsync(string username);


        Task<User> AddUserAsync(User user);

    }
}
