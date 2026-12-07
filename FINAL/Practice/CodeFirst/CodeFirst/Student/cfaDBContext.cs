using CodeFirst.Student.Entity;
using Microsoft.EntityFrameworkCore;

namespace CodeFirst.Student
{
    public class cfaDBContext:DbContext
    {
        public cfaDBContext(DbContextOptions<cfaDBContext> options)
            :base(options)
        { 
        }
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>().HasData(
                new Department { ID = 1, Title = "Computer Science", CourseCount = 10 },
                new Department() { ID=2, Title = "Mathematics", CourseCount = 8 });



        }
    }
}
