using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SellPoint.Core.Interfaces;
using SellPoint.Shared.DTOs;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]

public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // 🔹 Add to Cart
    [HttpPost("add")]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartDto model)
    {
        var userId = GetUserId();
        await _cartService.AddToCartAsync(userId, model);
        return Ok("Item added to cart successfully");
    }

    // 🔹 Get Cart with Customer + Product Info
    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var userId = GetUserId();
        var cart = await _cartService.GetCartAsync(userId);
        return Ok(cart);
    }

    // 🔹 Checkout
    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout([FromBody] CheckoutDto model)
    {
        var userId = GetUserId();
        var order = await _cartService.CheckoutAsync(userId, model);
        return Ok(order);
    }

    // 🔹 Update Cart Item Quantity
    [HttpPut("update/{productId}")]
    public async Task<IActionResult> UpdateCartItem(int productId, [FromBody] UpdateCartItemDto model)
    {
        var userId = GetUserId();
        await _cartService.UpdateCartItemAsync(userId, productId, model);
        return Ok("Cart updated successfully");
    }

    // 🔹 Remove Item from Cart
    [HttpDelete("remove/{productId}")]
    public async Task<IActionResult> RemoveFromCart(int productId)
    {
        var userId = GetUserId();
        await _cartService.RemoveFromCartAsync(userId, productId);
        return Ok("Item removed from cart");
    }

    // 🔹 Clear Cart
    [HttpDelete("clear")]
    public async Task<IActionResult> ClearCart()
    {
        var userId = GetUserId();
        await _cartService.ClearCartAsync(userId);
        return Ok("Cart cleared successfully");
    }
}
