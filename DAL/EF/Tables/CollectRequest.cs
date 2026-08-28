using System;
using System.Collections.Generic;

namespace DAL.EF.Tables;

public partial class CollectRequest
{
    public int RequestId { get; set; }

    public int RestaurantId { get; set; }

    public int EmployeeId { get; set; }

    public DateTime RequestDate { get; set; }

    public DateTime MaximumPreserveTime { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CollectedAt { get; set; }

    public DateTime CompletedAt { get; set; }

    public virtual ICollection<Distribution> Distributions { get; set; } = new List<Distribution>();

    public virtual Employee Employee { get; set; } = null!;

    public virtual Restaurant Restaurant { get; set; } = null!;
}
