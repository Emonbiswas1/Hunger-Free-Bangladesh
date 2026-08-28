using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Models
{
    public  class CollectRequestModel
    {
        public int RequestId { get; set; }

        public int RestaurantId { get; set; }

        public int EmployeeId { get; set; }

        public DateTime RequestDate { get; set; }

        public DateTime MaximumPreserveTime { get; set; }

        public string Status { get; set; } = null!;

        public DateTime CollectedAt { get; set; }

        public DateTime CompletedAt { get; set; }
    }
}
