using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SellPoint.Core.Interfaces;
using SellPoint.Shared.DTOs;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class OrderHistoryController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderHistoryController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // 🔹 Get past orders with invoice info
    [HttpGet("my-orders")]
    public async Task<IActionResult> GetOrderHistory()
    {
        var userId = GetUserId();
        var orders = await _orderService.GetOrderHistoryAsync(userId);
        return Ok(orders);
    }

    // 🔹 Download invoice
    [HttpGet("{orderId}/invoice")]
    public async Task<IActionResult> DownloadInvoice(int orderId)
    {
        var userId = GetUserId();
        var fileBytes = await _orderService.DownloadInvoiceAsync(userId, orderId);

        if (fileBytes == null)
            return NotFound("Invoice not found");

        return File(fileBytes, "application/pdf", $"invoice-{orderId}.pdf");
    }
}
