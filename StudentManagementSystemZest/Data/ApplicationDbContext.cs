using Microsoft.EntityFrameworkCore;
using StudentManagementSystemZest.Models;

namespace StudentManagementSystemZest.Data
{
    public class ApplicationDbContext:DbContext
    {
        // Injects the database  ( connection strings) from Program.cs
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets represent the actual tables that will be created in SQL Server.
        // The property name ( 'Students') becomes the table name.
        public DbSet<Student> Students { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
