using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystemZest.DTOs
{
    public class CreateStudentDto
    {
        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Age is required.")]
        [Range(5, 100, ErrorMessage = "Age must be between 5 and 100.")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Course is required.")]
        [MaxLength(100)]
        public string Course { get; set; } = string.Empty;
    }
}
