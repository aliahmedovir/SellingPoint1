using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SellPoint.Core.Enums;
using SellPoint.Infrastructure.Data;
using SellPoint.Shared.DTOs;
using System.Security.Claims;

[ApiController]
[Route("api/vendor/orders")]
[Authorize(Roles = "Vendor")]
public class VendorOrdersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public VendorOrdersController(ApplicationDbContext context)
    {
        _context = context;
    }

    private async Task<int?> GetVendorId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return null;

        var vendor = await _context.Vendors.FirstOrDefaultAsync(v => v.UserId == userId);
        return vendor?.Id;
    }

    // Get Orders (only containing vendor's products)
    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        var vendorId = await GetVendorId();
        if (vendorId == null) return Unauthorized();

        try
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .Where(o => o.IsActive && !o.IsDeleted
                    && o.OrderItems.Any(oi => oi.Product.VendorId == vendorId))
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new VendorOrderDto
                {
                    OrderId = o.Id,
                    OrderNumber = o.OrderNumber,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status.ToString(),
                    CustomerName = o.Customer.FullName,
                    CreatedAt = o.CreatedAt,
                    ItemCount = o.OrderItems.Count(oi => oi.Product.VendorId == vendorId)
                })
                .ToListAsync();

            return Ok(orders);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    // Get Order Details (with customer and vendor products only)
    [HttpGet("{orderId}")]
    public async Task<IActionResult> GetOrderDetail(int orderId)
    {
        var vendorId = await GetVendorId();
        if (vendorId == null) return Unauthorized();

        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order == null)
            return NotFound("Order not found");

        var result = new VendorOrderDetailDto
        {
            OrderId = order.Id,
            OrderNumber = order.OrderNumber,
            CustomerName = order.Customer?.FullName ?? "",
            CustomerEmail = order.Customer?.Email ?? "",
            ShippingAddress = order.ShippingAddress,
            Status = order.Status.ToString(),
            CreatedAt = order.CreatedAt,
            Items = order.OrderItems
                .Where(i => i.Product != null && i.Product.VendorId == vendorId)
                .Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    TotalPrice = i.TotalPrice
                })
                .ToList(),
            Subtotal = order.OrderItems
                .Where(i => i.Product != null && i.Product.VendorId == vendorId)
                .Sum(i => i.TotalPrice)
        };

        return Ok(result);
    }

    // Update Order Status
    [HttpPut("{orderId}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int orderId, [FromBody] UpdateOrderStatusDto model)
    {
        var vendorId = await GetVendorId();
        if (vendorId == null) return Unauthorized();

        var order = await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.IsActive);

        if (order == null)
            return NotFound("Order not found");

        // Ensure vendor has at least one product in this order
        if (!order.OrderItems.Any(oi => oi.Product.VendorId == vendorId))
            return BadRequest("This order does not contain your products");

        // Prevent updating delivered orders
        if (order.Status == OrderStatus.Delivered)
            return BadRequest("Delivered order cannot be updated");

        // Update status
        var newStatus = Enum.Parse<OrderStatus>(model.Status);
        order.Status = newStatus;
        if (newStatus == OrderStatus.Delivered)
            order.DeliveredAt = DateTime.UtcNow;

        order.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Order status updated",
            orderId,
            status = order.Status
        });
    }
}