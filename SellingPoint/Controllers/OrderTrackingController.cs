using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SellPoint.Core.Entities;
using SellPoint.Infrastructure.Data;
using SellPoint.Shared.DTOs;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
[Authorize]

public class OrderTrackingController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public OrderTrackingController(ApplicationDbContext context)
    {
        _context = context;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // 🔹 Get all orders of logged-in user
    [HttpGet("my-orders")]
    public async Task<IActionResult> GetMyOrders()
    {
        var userId = GetUserId();
        var custtable = _context.Customers.FirstOrDefault(v => v.UserId == userId);
        var orders = await _context.Orders
            .Where(o => o.CustomerId == custtable.Id && o.IsActive)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderTrackingDto
            {
                OrderId = o.Id,
                OrderNumber = o.OrderNumber,
                Status = o.Status.ToString(),
                CreatedAt = o.CreatedAt,
                DeliveredAt = o.DeliveredAt
            })
            .ToListAsync();

        return Ok(orders);
    }

    // 🔹 Get single order status
    [HttpGet("{orderId}")]
    public async Task<IActionResult> GetOrderStatus(int orderId)
    {
        var userId = GetUserId();
        var custtable = _context.Customers.FirstOrDefault(v => v.UserId == userId);
        var order = await _context.Orders
            .Where(o => o.Id == orderId && o.CustomerId == custtable.Id && o.IsActive)
            .Select(o => new OrderTrackingDto
            {
                OrderId = o.Id,
                OrderNumber = o.OrderNumber,
                Status = o.Status.ToString(),
                CreatedAt = o.CreatedAt,
                DeliveredAt = o.DeliveredAt
            })
            .FirstOrDefaultAsync();

        if (order == null)
            return NotFound("Order not found");

        return Ok(order);
    }
}
