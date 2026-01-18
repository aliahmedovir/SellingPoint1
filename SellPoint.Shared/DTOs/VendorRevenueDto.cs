using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SellPoint.Shared.DTOs
{
    public class VendorRevenueDto
    {
        public decimal TotalSales { get; set; }
        public decimal PendingPayments { get; set; }
        public decimal ReceivedPayments { get; set; }
        public List<RevenueHistoryDto> MonthlyRevenue { get; set; } = new();
    }
}
