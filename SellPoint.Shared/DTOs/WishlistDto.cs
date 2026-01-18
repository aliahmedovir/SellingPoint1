using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SellPoint.Shared.DTOs
{
    public class WishlistDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public decimal? ProductDiscountPrice { get; set; }
        public string ProductImageUrl { get; set; }
        public string CategoryName { get; set; }
        public string VendorName { get; set; }
        public DateTime AddedAt { get; set; }
    }

    public class AddToWishlistDto
    {
        public int ProductId { get; set; }
    }
}