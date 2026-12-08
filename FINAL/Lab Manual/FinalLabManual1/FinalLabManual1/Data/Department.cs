using System.ComponentModel.DataAnnotations;

namespace FinalLabManual1.Data
{
    public class Department
    {
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Department Name is required.")]
        [StringLength(250, ErrorMessage = "Department Name cannot exceed 250 characters.")]
        public string DepartmentName { get; set; }

        public virtual List<Employee> Employees { get; set; }
    }
}
