using StudentManagementSystemZest.Models;
using StudentManagementSystemZest.Repositories.Interfaces;
using StudentManagementSystemZest.Services.Interfaces;

namespace StudentManagementSystemZest.Services
{
   
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        // Dependency Injection
        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        // retrieval of all student records.
        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
           
            return await _repository.GetAllStudentsAsync();
        }

        /// Retrieves a specific student by ID.
        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            return await _repository.GetStudentByIdAsync(id);
        }

        // creation of a new student.
        public async Task<Student> CreateStudentAsync(Student student)
        {
            // Passes the validated student object to the repository for database insertion.
            return await _repository.AddStudentAsync(student);
        }

        /// Handles the business logic for updating an existing student.
        public async Task UpdateStudentAsync(int id, Student updatedStudent)
        {
            // Step 1: Verify the student actually exists in the database first
            var existingStudent = await _repository.GetStudentByIdAsync(id);
            if (existingStudent == null)
            {
               
                throw new KeyNotFoundException($"Student with ID {id} not found.");
            }

            // Step 2: Map the allowed updated properties to the existing tracked entity.
            existingStudent.Name = updatedStudent.Name;
            existingStudent.Age = updatedStudent.Age;
            existingStudent.Course = updatedStudent.Course;
            existingStudent.Email = updatedStudent.Email; 

            // Step 3: Send the updated entity back to the repository to save changes
            await _repository.UpdateStudentAsync(existingStudent);
        }

        /// Handles the business logic for deleting a student.
        public async Task DeleteStudentAsync(int id)
        {
            // Step 1: Verify the student exists before attempting deletion
            var student = await _repository.GetStudentByIdAsync(id);
            if (student == null)
            {
                throw new KeyNotFoundException($"Student with ID {id} not found.");
            }

            // Step 2: Proceed with deletion
            await _repository.DeleteStudentAsync(student);
        }
    }
}
    

