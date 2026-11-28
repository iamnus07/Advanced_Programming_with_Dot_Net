using System;
using System.Collections.Generic;

namespace UniversityManagement.Data.Entities;

public partial class Student
{
    public int StudentId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;
}
