using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SellPoint.Core.Entities
{
    public class Wishlist : BaseEntity
    {
        public string UserId { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public DateTime AddedAt { get; set; }
    }
}