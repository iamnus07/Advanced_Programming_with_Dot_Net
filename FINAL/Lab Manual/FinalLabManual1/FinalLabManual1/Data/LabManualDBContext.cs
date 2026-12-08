using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace FinalLabManual1.Data
{
    public class LabManualDBContext:DbContext
        {
        public LabManualDBContext(DbContextOptions<LabManualDBContext> options)
            :base(options)
        {
        }
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Employee> Employees { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>().HasData(
                new Department { DepartmentId = 1, DepartmentName = "CSE" },
                new Department { DepartmentId = 2, DepartmentName = "EEE" },
                new Department { DepartmentId = 3, DepartmentName = "BBA" }
            );
            modelBuilder.Entity<Employee>().HasData(
                new Employee { EmployeeID = 1, FullName = "Nizam Uddin Shuvo", DepartmentId = 1, Salary = 60000, Designation = "Manager" },
                new Employee { EmployeeID = 2, FullName = "Umme Habiba Islam Rupa", DepartmentId = 2, Salary = 70000, Designation = "Accountant" },
                new Employee { EmployeeID = 3, FullName = "Rupayda Islam", DepartmentId = 3, Salary = 80000, Designation = "Developer" }
                );

        }

    }
}
