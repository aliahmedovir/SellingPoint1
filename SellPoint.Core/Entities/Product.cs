using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SellPoint.Core.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }

        public int StockQuantity { get; set; }
        public int ReorderLevel { get; set; }

        public string SKU { get; set; }
        public string? ImageUrl { get; set; }

        public bool IsFeatured { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public int VendorId { get; set; }
        public Vendor Vendor { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }
    }

}
