using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SellPoint.Infrastructure.Data;
using SellPoint.Infrastructure.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;

[Route("api/admin/orders")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminOrdersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AdminOrdersController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/admin/orders
    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        var orders = await _context.Orders
            .Include(o => o.Customer)
            .Where(o => !o.IsDeleted)
            .Select(o => new
            {
                o.Id,
                o.OrderNumber,
                CustomerName = o.Customer.FullName,
                o.SubTotal,
                o.TaxAmount,
                o.ShippingCharges,
                o.TotalAmount,
                o.ShippingAddress,
                o.DeliveredAt,
                o.Status,
                o.PaymentStatus,
                o.IsActive,
                o.IsDeleted,
                o.CreatedAt
            })
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return Ok(orders);
    }

    // GET: api/admin/orders/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(int id)
    {
        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Where(o => o.Id == id && !o.IsDeleted)
            .FirstOrDefaultAsync();

        if (order == null)
            return NotFound("Order not found");


        return Ok(order);
    }

    // PUT: api/admin/orders/{id}/status
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] OrderStatusUpdateDto dto)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null || order.IsDeleted)
            return NotFound("Order not found");

        order.Status = (SellPoint.Core.Enums.OrderStatus)dto.Status;
        order.UpdatedAt = DateTime.UtcNow;
        order.UpdatedBy = User.Identity.Name ?? "Admin";

        await _context.SaveChangesAsync();
        return Ok(order);
    }

    // PUT: api/admin/orders/{id}/resolve-dispute
    [HttpPut("{id}/resolve-dispute")]
    public async Task<IActionResult> ResolveDispute(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null || order.IsDeleted)
            return NotFound("Order not found");

        // Custom logic for dispute resolution
        order.Status = (SellPoint.Core.Enums.OrderStatus)3; // e.g., 3 = Resolved
        order.UpdatedAt = DateTime.UtcNow;
        order.UpdatedBy = User.Identity.Name ?? "Admin";

        await _context.SaveChangesAsync();
        return Ok(order);
    }

    // DELETE: api/admin/orders/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null || order.IsDeleted)
            return NotFound("Order not found");

        order.IsDeleted = true;
        order.UpdatedAt = DateTime.UtcNow;
        order.UpdatedBy = User.Identity.Name ?? "Admin";

        await _context.SaveChangesAsync();
        return Ok("Order deleted successfully");
    }

    // PUT: api/admin/orders/{id}/unresolve-dispute
    [HttpPut("{id}/unresolve-dispute")]
    public async Task<IActionResult> UnresolveDispute(int id, [FromBody] OrderStatusUpdateDto request)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null || order.IsDeleted)
            return NotFound("Order not found");

        // Validate status
        if (!Enum.IsDefined(typeof(SellPoint.Core.Enums.OrderStatus), request.Status))
            return BadRequest("Invalid status for reopening");

        // Update order status
        order.Status = (SellPoint.Core.Enums.OrderStatus)request.Status;
        order.UpdatedAt = DateTime.UtcNow;
        order.UpdatedBy = User.Identity.Name ?? "Admin";

        await _context.SaveChangesAsync();

        return Ok(order);
    }

  

}

// DTO for updating order status
public class OrderStatusUpdateDto
{
    public int Status { get; set; }
}
