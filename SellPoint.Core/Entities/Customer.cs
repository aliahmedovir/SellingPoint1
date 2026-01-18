using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SellPoint.Core.Entities
{
    public class Customer : BaseEntity
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        public string Address { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string PostalCode { get; set; }

        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }

        public string UserId { get; set; }

        public ICollection<Order> Orders { get; set; }
    }
}
