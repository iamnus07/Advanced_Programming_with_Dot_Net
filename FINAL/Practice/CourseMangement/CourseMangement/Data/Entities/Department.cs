using System;
using System.Collections.Generic;

namespace DepartmentMangement.Data.Entities;

public partial class Department
{
    public int DepartmentId { get; set; }

    public string DepartmentName { get; set; } = null!;
}
