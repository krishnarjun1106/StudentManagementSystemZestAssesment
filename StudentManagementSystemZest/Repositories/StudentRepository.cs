using Microsoft.EntityFrameworkCore;
using StudentManagementSystemZest.Data;
using StudentManagementSystemZest.Models;
using StudentManagementSystemZest.Repositories.Interfaces;

namespace StudentManagementSystemZest.Repositories
{
    public class StudentRepository : IStudentRepository
    {
       private readonly ApplicationDbContext _context;

        // Dependency Injection Injecting the database context via the constructor
        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// Retrieves all students from the database.
        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            // AsNoTracking() is used here to improve read performance. 
            return await _context.Students.AsNoTracking().ToListAsync(); 
        }

        /// Retrieves a single student by their unique ID.
        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            return await _context.Students.FindAsync(id);
        }

        /// Adds a new student record to the database.
        
        public async Task<Student> AddStudentAsync(Student student)
        {
            await _context.Students.AddAsync(student);
            
            // Commits the transaction to the actual SQL database
            await _context.SaveChangesAsync();
            return student;
        }

        /// Updates an existing student's record in the database.
        public async Task UpdateStudentAsync(Student student)
        {
            _context.Students.Update(student);
            
            // Commits the update to the database
            await _context.SaveChangesAsync();
        }

        /// Removes a student record from the database.
        public async Task DeleteStudentAsync(Student student)
        {
            _context.Students.Remove(student);
            
            // Commits the deletion to the database
            await _context.SaveChangesAsync();
        }
    }
}
