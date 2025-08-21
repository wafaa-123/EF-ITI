using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EF_ITI.Models;

namespace EF_ITI
{
    
        public class  ITIDbContext : DbContext
        {
            public DbSet<Student> Students { get; set; }
            public DbSet<Department> Departments { get; set; }
            public DbSet<Course> Courses { get; set; }
            public DbSet<Instructor> Instructors { get; set; }
            public DbSet<Topic> Topics { get; set; }

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseSqlServer("Server=.;Database=ITIDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<Department>()
                    .HasIndex(d => d.Name)
                    .IsUnique();

                modelBuilder.Entity<Course>()
                    .HasIndex(c => c.Name)
                    .IsUnique();

                modelBuilder.Entity<Topic>()
                    .HasIndex(t => t.Name)
                    .IsUnique();
            }
        }
}
