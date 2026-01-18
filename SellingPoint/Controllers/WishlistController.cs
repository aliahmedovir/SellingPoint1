using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SellPoint.Core.Interfaces;
using SellPoint.Shared.DTOs;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]

public class WishlistController : ControllerBase
{
    private readonly IWishlistService _wishlistService;

    public WishlistController(IWishlistService wishlistService)
    {
        _wishlistService = wishlistService;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Get user's wishlist
    [HttpGet]
    public async Task<IActionResult> GetWishlist()
    {
        var userId = GetUserId();
        var wishlist = await _wishlistService.GetUserWishlistAsync(userId);
        return Ok(wishlist);
    }

    // Add product to wishlist
    [HttpPost("add")]
    public async Task<IActionResult> AddToWishlist([FromBody] AddToWishlistDto dto)
    {
        var userId = GetUserId();
        await _wishlistService.AddToWishlistAsync(userId, dto);
        return Ok("Product added to wishlist");
    }

    // Remove product from wishlist
    [HttpDelete("remove/{productId}")]
    public async Task<IActionResult> RemoveFromWishlist(int productId)
    {
        var userId = GetUserId();
        await _wishlistService.RemoveFromWishlistAsync(userId, productId);
        return Ok("Product removed from wishlist");
    }

    // Check if product is in wishlist
    [HttpGet("check/{productId}")]
    public async Task<IActionResult> IsInWishlist(int productId)
    {
        var userId = GetUserId();
        var isInWishlist = await _wishlistService.IsInWishlistAsync(userId, productId);
        return Ok(new { isInWishlist });
    }

    // Get wishlist count
    [HttpGet("count")]
    public async Task<IActionResult> GetWishlistCount()
    {
        var userId = GetUserId();
        var count = await _wishlistService.GetWishlistCountAsync(userId);
        return Ok(new { count });
    }
}