using System;
using System.Collections.Generic;

namespace PracticeHome.Data.Entities;

public partial class Department
{
    public int RiderId { get; set; }

    public string RiderName { get; set; } = null!;

    public int TotalWorkingDays { get; set; }

    public int TotalRidesCompleted { get; set; }

    public int TotalDistanceCompleted { get; set; }
}
