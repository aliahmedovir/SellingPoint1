using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using SellPoint.Shared.DTOs;
using SellPoint.Infrastructure.Data;

namespace SellingPoint.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VendorDashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public VendorDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🔹 Helper: Get logged-in vendor Id
        private async Task<int> GetVendorId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var vendor = await _context.Vendors
                .FirstOrDefaultAsync(v => v.UserId == userId);

            if (vendor == null)
                throw new Exception("Vendor not found");

            return vendor.Id;
        }

        // 🔹 1. Revenue Dashboard
        [HttpGet("revenue")]
        public async Task<IActionResult> GetRevenueDashboard()
        {
            var vendorId = await GetVendorId();

            // 1️⃣ Get all order items of vendor
            var vendorOrders = await _context.OrderItems
                .Where(oi => oi.Product.VendorId == vendorId && oi.IsActive && !oi.IsDeleted)
                .Include(oi => oi.Order) // include parent order
                .ToListAsync();

            var orderIds = vendorOrders.Select(oi => oi.OrderId).Distinct().ToList();

            // 2️⃣ Get payments for these orders
            var payments = await _context.Payments
                .Where(p => orderIds.Contains(p.OrderId) && p.IsActive && !p.IsDeleted)
                .ToListAsync();

            // 3️⃣ Total sales
            var totalSales = vendorOrders.Sum(oi => oi.TotalPrice);

            // 4️⃣ Received payments
            var receivedPayments = payments
                .Where(p => p.Status.ToLower() == "completed")
                .Sum(p => p.Amount);

            // 5️⃣ Pending payments
            var pendingPayments = totalSales - receivedPayments;

            // 6️⃣ Revenue history (monthly)
            var monthlyRevenue = vendorOrders
                .Where(oi => oi.Order.CreatedAt >= DateTime.UtcNow.AddMonths(-1))
                .Sum(x => x.TotalPrice);

            var result = new VendorRevenueDto
            {
                TotalSales = totalSales,
                PendingPayments = pendingPayments,
                ReceivedPayments = receivedPayments,
                MonthlyRevenue = new List<RevenueHistoryDto>
                {
                    new RevenueHistoryDto
                    {
                        TotalRevenue = totalSales,
                        MonthlyRevenue = monthlyRevenue,
                        Period = "Last 30 days"
                    }
                }
            };

            return Ok(result);
        }
    }
}
