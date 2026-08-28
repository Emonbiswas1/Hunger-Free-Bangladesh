using System;
using System.Collections.Generic;

namespace DAL.EF.Tables;

public partial class Distribution
{
    public int DistributionId { get; set; }

    public int RequestId { get; set; }

    public int EmployeeId { get; set; }

    public DateTime DistributionDate { get; set; }

    public string Location { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;

    public virtual CollectRequest Request { get; set; } = null!;
}
