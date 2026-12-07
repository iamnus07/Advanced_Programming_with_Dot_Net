using System;
using System.Collections.Generic;

namespace DepartmentMangement.Data.Entities;

public partial class Major
{
    public int MajorId { get; set; }

    public string MajorName { get; set; } = null!;

    public decimal TotalCredit { get; set; }

    public decimal TotalTuitionFee { get; set; }

    public int DepartmentId { get; set; }

    public virtual Department Department { get; set; } = null!;
}
