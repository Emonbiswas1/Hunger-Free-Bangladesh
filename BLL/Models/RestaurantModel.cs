using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Models
{
    public class RestaurantModel
    {
        public int RestaurantId { get; set; }

        public string RestaurantName { get; set; } = null!;

        public int Phone { get; set; }

        public string Address { get; set; } = null!;
    }
}
