using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystemZest.Models
{
    public class Student
    {
        // Primary Key in the SQL table
        [Key]
        public int Id { get; set; }

        //  NOT NULL constraint and limits string length to optimize DB storage
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        // Ensures the input matches a valid email format to prevent junk data
        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        // Prevents Wrong age values from being saved to the database
        [Required]
        [Range(5, 100, ErrorMessage = "Age must be between 5 and 100.")]
        public int Age { get; set; }

        [Required]
        [MaxLength(100)]
        public string Course { get; set; } = string.Empty;

        // Automatically sets the creation timestamp to UTC for global consistency
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
