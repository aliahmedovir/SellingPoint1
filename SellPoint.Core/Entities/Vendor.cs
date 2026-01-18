using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SellPoint.Core.Entities
{
    public class Vendor : BaseEntity
    {
        public string StoreName { get; set; }
        public string StoreDescription { get; set; }

        public string OwnerName { get; set; }
        public string ContactEmail { get; set; }
        public string ContactPhone { get; set; }

        public bool IsApproved { get; set; }
        public DateTime? ApprovedAt { get; set; }

        public bool IsSuspended { get; set; } = false;

        public decimal TotalRevenue { get; set; }

        public string UserId { get; set; }
       

        public ICollection<Product> Products { get; set; }
    }

}
