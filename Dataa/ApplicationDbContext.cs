using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Model;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Dataa
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed default user (username: admin, password: admin123)
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Username = "admin",
                PasswordHash = "$2a$11$8Hk7kHk7kHk7kHk7kHk7uO8Hk7kHk7kHk7kHk7kHk7kHk7kHk7" // "admin123"
            });
        }
    }
}