using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SellPoint.Infrastructure.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

[Route("api/admin/sales")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminSalesReportingController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AdminSalesReportingController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/admin/sales/total-revenue
    [HttpGet("total-revenue")]
    public async Task<IActionResult> GetTotalRevenue()
    {
        var totalRevenue = await _context.Orders
            .Where(o => !o.IsDeleted)
            .SumAsync(o => o.TotalAmount);

        return Ok(new { TotalRevenue = totalRevenue });
    }

    // GET: api/admin/sales/top-vendors
    [HttpGet("top-vendors")]
    public async Task<IActionResult> GetTopVendors(int top = 5)
    {
        var topVendors = await _context.Products
            .Where(p => !p.IsDeleted)
            .GroupBy(p => p.VendorId)
            .Select(g => new
            {
                VendorId = g.Key,
                VendorName = g.FirstOrDefault().Vendor.OwnerName,
                TotalRevenue = g.Sum(p => p.Price * p.StockQuantity)
            })
            .OrderByDescending(v => v.TotalRevenue)
            .Take(top)
            .ToListAsync();

        return Ok(topVendors);
    }

    // GET: api/admin/sales/best-products
    [HttpGet("best-products")]
    public async Task<IActionResult> GetBestSellingProducts(int top = 5)
    {
        var bestProducts = await _context.OrderItems
            .Include(oi => oi.Product)
            .Where(oi => !oi.IsDeleted)
            .GroupBy(oi => new { oi.ProductId, oi.Product.Name })
            .Select(g => new
            {
                ProductId = g.Key.ProductId,
                ProductName = g.Key.Name,
                QuantitySold = g.Sum(x => x.Quantity),
                TotalRevenue = g.Sum(x => x.TotalPrice)
            })
            .OrderByDescending(p => p.QuantitySold)
            .Take(top)
            .ToListAsync();

        return Ok(bestProducts);
    }

    [HttpGet("report")]
    public async Task<IActionResult> GetSalesReport(
     string period = "daily",
     DateTime? date = null,       // for daily
     DateTime? weekStart = null,  // for weekly
     int? month = null,           // for monthly
     int? year = null)            // for monthly
    {
        period = period.ToLower();
        DateTime utcNow = DateTime.UtcNow;

        // ---------------- START / END DATE ----------------
        DateTime startDate;
        DateTime endDate;

        if (period == "daily")
        {
            var targetDate = date ?? utcNow.Date;
            startDate = targetDate.Date;
            endDate = startDate.AddDays(1);
        }
        else if (period == "weekly")
        {
            var monday = weekStart ?? utcNow.AddDays(-7);
            // Ensure monday is Monday
            int dayOffset = ((int)monday.DayOfWeek + 6) % 7; // Monday=0, Sunday=6
            monday = monday.AddDays(-dayOffset);
            startDate = monday.Date;
            endDate = startDate.AddDays(7);
        }
        else if (period == "monthly")
        {
            int y = year ?? utcNow.Year;
            int m = month ?? utcNow.Month;
            startDate = new DateTime(y, m, 1);
            endDate = startDate.AddMonths(1);
        }
        else
        {
            // fallback to daily
            startDate = utcNow.Date;
            endDate = startDate.AddDays(1);
        }

        // ---------------- FETCH ORDERS ----------------
        var orders = await _context.Orders
            .Where(o => !o.IsDeleted && o.CreatedAt >= startDate && o.CreatedAt < endDate)
            .ToListAsync();

        // ---------------- WEEKLY ----------------
        if (period == "weekly")
        {
            var days = new[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

            var report = days.Select((day, index) => new
            {
                Period = day,
                TotalOrders = orders.Count(o => ((int)o.CreatedAt.DayOfWeek + 6) % 7 == index),
                TotalRevenue = orders.Where(o => ((int)o.CreatedAt.DayOfWeek + 6) % 7 == index)
                                     .Sum(o => o.TotalAmount)
            }).ToList();

            return Ok(report);
        }

        // ---------------- MONTHLY ----------------
        if (period == "monthly")
        {
            int daysInMonth = DateTime.DaysInMonth(startDate.Year, startDate.Month);
            var report = Enumerable.Range(1, daysInMonth).Select(d => new
            {
                Period = d.ToString(),
                TotalOrders = orders.Count(o => o.CreatedAt.Day == d),
                TotalRevenue = orders.Where(o => o.CreatedAt.Day == d)
                                     .Sum(o => o.TotalAmount)
            }).ToList();

            return Ok(report);
        }

        // ---------------- DAILY ----------------
        var reportDaily = Enumerable.Range(0, 24).Select(hour => new
        {
            Period = DateTime.Today.AddHours(hour).ToString("hh tt"),
            TotalOrders = orders.Count(o => o.CreatedAt.Hour == hour),
            TotalRevenue = orders.Where(o => o.CreatedAt.Hour == hour).Sum(o => o.TotalAmount)
        }).ToList();

        return Ok(reportDaily);
    }



}
