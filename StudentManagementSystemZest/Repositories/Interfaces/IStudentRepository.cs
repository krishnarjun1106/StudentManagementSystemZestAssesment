using StudentManagementSystemZest.Models;

namespace StudentManagementSystemZest.Repositories.Interfaces
{
    public interface IStudentRepository
    {
           // Retrieve all students
          Task<IEnumerable<Student>> GetAllStudentsAsync();

          // Retrieve a student by ID
          Task<Student?> GetStudentByIdAsync(int id);

          // Add a new student
          Task<Student> AddStudentAsync(Student student);

          // Update an existing student
          Task UpdateStudentAsync(Student student);

          // Delete a student
          Task DeleteStudentAsync(Student student);
    }
}
