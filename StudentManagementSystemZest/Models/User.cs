using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystemZest.Models
{

    /// Represents an application user for JWT Authentication purposes.
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;
    }
}
