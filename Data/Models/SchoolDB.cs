using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Session2.Data.Models
{
    internal class SchoolDB:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=SchoolDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<Instructor> Instructors { get; set; }


        override protected void OnModelCreating(ModelBuilder modelBuilder)
        { 

            modelBuilder.Entity<Department>().HasIndex(d => d.Name)           
            .IsUnique();

            modelBuilder.Entity<Department>().Property(d => d.HiringDate).HasDefaultValueSql("GETDATE()");


            modelBuilder.Entity<Course>().HasIndex(c => c.Name)
            .IsUnique();

            modelBuilder.Entity<Topic>().HasIndex(t => t.Name)
            .IsUnique();
        }
    }
}
