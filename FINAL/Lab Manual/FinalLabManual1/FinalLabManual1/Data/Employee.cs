using System.ComponentModel.DataAnnotations;

namespace FinalLabManual1.Data
{
    public class Employee
    {
        public int EmployeeID { get; set; }

        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(250, MinimumLength =2, ErrorMessage = "Full Name cannot exceed 250 characters and must be at least 2 characters long.")]
        public string FullName{ get; set; }

        [Required(ErrorMessage = "Designation is required.")]
        [StringLength(50,ErrorMessage = "Designation cannot exceed 50 characters")]
        public string Designation { get; set; }

        [Required(ErrorMessage = "Salary is required.")]
        [Range(50000, 100000, ErrorMessage = "Salary must be between 50000 and 100000.")]



        public decimal Salary { get; set; }

        public int DepartmentId { get; set; }
        public virtual Department Department { get; set; }
    }
}
