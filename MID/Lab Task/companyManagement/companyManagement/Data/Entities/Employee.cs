using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace companyManagement.Data.Entities;

public partial class Employee
{
    [Key]

    public int EmployeeId { get; set; }
    [Required (ErrorMessage = "Employee Name is required")]
    public string EmployeeName { get; set; } = null!;

    [Required (ErrorMessage = "Department is required")]
    public string Department { get; set; } = null!;
}
