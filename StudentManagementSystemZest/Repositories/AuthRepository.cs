using Microsoft.EntityFrameworkCore;
using StudentManagementSystemZest.Data;
using StudentManagementSystemZest.Models;
using StudentManagementSystemZest.Repositories.Interfaces;

namespace StudentManagementSystemZest.Repositories
{
    public class AuthRepository:IAuthRepository
    {
        private readonly ApplicationDbContext _context;

        // Inject the database context so we can talk to SQL Server
        public AuthRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            // Query the database to find the first user that matches the provided username.
            // If no user is found, it will safely return null.
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }


        public async Task<User> AddUserAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        
    }
}
