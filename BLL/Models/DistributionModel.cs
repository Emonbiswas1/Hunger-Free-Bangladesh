using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Models
{
    public class DistributionModel
    {
        public int DistributionId { get; set; }

        public int RequestId { get; set; }

        public int EmployeeId { get; set; }

        public DateTime DistributionDate { get; set; }

        public string Location { get; set; } = null!;
    }
}
